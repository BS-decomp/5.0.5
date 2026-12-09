// Reversible lightmap binder for the 5.0.5 recovery.
//
// The APK's own serialized MeshRenderer.lightmapIndex / m_LightmapTilingOffset
// values live in tools/lightmaps/manifest.json (built from
// recovered/5.0.5/assets/bin/Data by tools/build_lightmap_manifest.py).  That
// manifest is authoritative; whatever the importer left in the scene is not.
//
// Modes (call with -executeMethod):
//   BSRecovery.BindLightmaps.Apply   - write the manifest values into the scenes
//   BSRecovery.BindLightmaps.Verify  - read-only check, writes a JSON report
//   BSRecovery.BindLightmaps.Revert  - restore the .unity files saved by Apply
//
// Apply copies every scene (and its .meta) to backups/e8-lightmaps/ before the
// first write; Revert copies them back.  Nothing is deleted.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BSRecovery
{
    public static class BindLightmaps
    {
        public const string ManifestRel = "tools/lightmaps/manifest.json";
        public const string BackupRel = "backups/e8-lightmaps";
        public const string VerifyReportRel = "exports/lightmap-verify.json";

        [Serializable]
        public class Manifest
        {
            public string generated;
            public int farIndex;
            public int farSlot;
            public int noLightmapIndex;
            public SceneEntry[] scenes;
        }

        [Serializable]
        public class SceneEntry
        {
            public string level;
            public string scenePath;
            public int lightmapsMode;
            public int rendererCount;
            public int boundRenderers;
            public LightmapEntry[] lightmaps;
            public RendererEntry[] renderers;
        }

        [Serializable]
        public class LightmapEntry
        {
            public int slot;
            public string name;
            public string guid;
            public PngEntry png;
        }

        [Serializable]
        public class PngEntry
        {
            public string path;
            public int width;
            public int height;
        }

        [Serializable]
        public class RendererEntry
        {
            public long id;
            public string name;
            public int index;
            public int slot;
            public float[] scaleOffset;
        }

        [Serializable]
        class SceneVerify
        {
            public string scenePath;
            public int lightmapCount;
            public int lightmapExpected;
            public int lightmapTexturesOk;
            public int lightmapTexturesBad;
            public int renderers;
            public int found;
            public int missing;
            public int indexMismatch;
            public int offsetMismatch;
            public int noAtlas;
            public int notInManifest;
            public int boundAfter;      // renderers whose lightmapIndex != 255
            public int atlasRenderers;  // of those, how many resolve to a texture
        }

        [Serializable]
        class VerifyReport
        {
            public string generated;
            public string manifest;
            public string colorSpace;
            public int scenes;
            public int manifestRenderers;
            public int lightmapExpected;
            public int lightmapTexturesOk;
            public int lightmapTexturesBad;
            public int found;
            public int missing;
            public int indexMismatch;
            public int offsetMismatch;
            public int noAtlas;
            public int notInManifest;
            public bool ok;
            public SceneVerify[] perScene;
            public string[] errors;
        }

        static string RepoRoot
        {
            get { return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..")); }
        }

        public static Manifest LoadManifest()
        {
            string path = Path.Combine(RepoRoot, ManifestRel);
            if (!File.Exists(path))
                throw new FileNotFoundException("lightmap manifest missing: " + path);
            var man = JsonUtility.FromJson<Manifest>(File.ReadAllText(path));
            if (man == null || man.scenes == null || man.scenes.Length == 0)
                throw new Exception("lightmap manifest is empty: " + path);
            return man;
        }

        static ulong LocalId(UnityEngine.Object obj)
        {
            try
            {
                return GlobalObjectId.GetGlobalObjectIdSlow(obj).targetObjectId;
            }
            catch
            {
                return 0;
            }
        }

        static Dictionary<ulong, MeshRenderer> RendererMap(Scene scene)
        {
            var map = new Dictionary<ulong, MeshRenderer>();
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var mr in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    ulong id = LocalId(mr);
                    if (id != 0 && !map.ContainsKey(id))
                        map[id] = mr;
                }
            }
            return map;
        }

        static bool SameOffset(Vector4 a, float[] b)
        {
            if (b == null || b.Length != 4) return false;
            return Mathf.Abs(a.x - b[0]) < 1e-5f && Mathf.Abs(a.y - b[1]) < 1e-5f
                && Mathf.Abs(a.z - b[2]) < 1e-5f && Mathf.Abs(a.w - b[3]) < 1e-5f;
        }

        static bool SameLightmaps(SceneEntry sc)
        {
            var cur = LightmapSettings.lightmaps;
            if (cur == null || cur.Length != sc.lightmaps.Length) return false;
            for (int i = 0; i < cur.Length; i++)
            {
                var tex = cur[i].lightmapColor;
                string want = sc.lightmaps[i].png != null ? sc.lightmaps[i].png.path : null;
                if (tex == null || string.IsNullOrEmpty(want)) return false;
                if (AssetDatabase.GetAssetPath(tex) != want) return false;
            }
            return true;
        }

        public static void Apply()
        {
            var man = LoadManifest();
            string backupRoot = Path.Combine(RepoRoot, BackupRel);
            string backupScenes = Path.Combine(backupRoot, "scenes");
            string force = Environment.GetEnvironmentVariable("BS_LIGHTMAP_FORCE");
            if (Directory.Exists(backupScenes) && Directory.GetFiles(backupScenes, "*.unity").Length > 0
                && force != "1")
                throw new Exception("backup already exists in " + backupScenes +
                    " - run Revert first, or set BS_LIGHTMAP_FORCE=1");
            Directory.CreateDirectory(backupScenes);
            string indexFile = Path.Combine(backupRoot, "index.txt");
            var index = new List<string>();
            if (File.Exists(indexFile))
                index.AddRange(File.ReadAllLines(indexFile));

            var log = new StringBuilder();
            int written = 0, missing = 0, scenes = 0, changedScenes = 0, atlasScenes = 0;
            foreach (var sc in man.scenes)
            {
                string unityPath = Path.Combine(Application.dataPath, "..", sc.scenePath);
                unityPath = Path.GetFullPath(unityPath);
                if (!File.Exists(unityPath))
                {
                    log.AppendLine("missing scene file: " + sc.scenePath);
                    missing++;
                    continue;
                }
                string backupFile = Path.Combine(backupScenes,
                    "s" + index.Count.ToString("000") + ".unity");
                if (!File.Exists(backupFile))
                {
                    File.Copy(unityPath, backupFile);
                    index.Add(backupFile + "\t" + sc.scenePath);
                    File.WriteAllLines(indexFile, index);
                }

                var scene = EditorSceneManager.OpenScene(sc.scenePath, OpenSceneMode.Single);
                var map = RendererMap(scene);

                // Rebuild the scene's lightmap array from the APK manifest before
                // touching any renderer.  In Unity 2021 the lightmapIndex setter
                // clamps to -1 while LightmapSettings.lightmaps is empty, so the
                // array must exist first.
                bool atlasChanged = false;
                if (sc.lightmaps != null && sc.lightmaps.Length > 0)
                {
                    atlasChanged = !SameLightmaps(sc);
                    var data = new LightmapData[sc.lightmaps.Length];
                    for (int i = 0; i < sc.lightmaps.Length; i++)
                    {
                        var lm = sc.lightmaps[i];
                        if (lm.slot != i)
                            throw new Exception(string.Format(
                                "{0}: manifest lightmap slot {1} out of order (index {2})",
                                sc.scenePath, lm.slot, i));
                        string path = lm.png != null ? lm.png.path : null;
                        var tex = string.IsNullOrEmpty(path)
                            ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                        if (tex == null)
                        {
                            log.AppendLine(sc.scenePath + ": lightmap slot " + i
                                + " texture missing: " + path);
                            missing++;
                        }
                        data[i] = new LightmapData { lightmapColor = tex };
                    }
                    LightmapSettings.lightmaps = data;
                    LightmapSettings.lightmapsMode = LightmapsMode.NonDirectional;
                    atlasScenes++;
                }

                int changed = 0;
                foreach (var e in sc.renderers)
                {
                    MeshRenderer mr;
                    if (!map.TryGetValue((ulong)e.id, out mr))
                    {
                        log.AppendLine(sc.scenePath + ": renderer " + e.id + " not found");
                        missing++;
                        continue;
                    }
                    var offset = e.scaleOffset ?? new[] { 1f, 1f, 0f, 0f };
                    var want = new Vector4(offset[0], offset[1], offset[2], offset[3]);
                    if (mr.lightmapIndex != e.slot || !SameOffset(mr.lightmapScaleOffset, e.scaleOffset))
                    {
                        mr.lightmapIndex = e.slot;
                        mr.lightmapScaleOffset = want;
                        written++;
                        changed++;
                    }
                }
                scenes++;
                if (changed > 0 || atlasChanged)
                {
                    changedScenes++;
                    EditorSceneManager.MarkSceneDirty(scene);
                    if (!EditorSceneManager.SaveScene(scene))
                        throw new Exception("SaveScene failed: " + sc.scenePath);
                }
                Debug.Log(string.Format("[E8] apply {0}: {1} renderers, {2} rewritten, atlas Changed={3}",
                    sc.scenePath, sc.renderers.Length, changed, atlasChanged));
            }
            AssetDatabase.SaveAssets();
            var summary = string.Format(
                "apply done: scenes={0} changedScenes={1} bindings_written={2} lightmapScenes={3} missing={4}",
                scenes, changedScenes, written, atlasScenes, missing);
            Debug.Log("[E8] " + summary);
            File.WriteAllText(Path.Combine(RepoRoot, "exports/e8-bind-apply.log"),
                summary + Environment.NewLine + log);
        }

        public static void Verify()
        {
            var man = LoadManifest();
            var report = new VerifyReport
            {
                generated = "BindLightmaps.Verify " + DateTime.UtcNow.ToString("o"),
                manifest = ManifestRel,
                colorSpace = PlayerSettings.colorSpace.ToString(),
                scenes = man.scenes.Length,
            };
            var perScene = new List<SceneVerify>();
            var errors = new List<string>();

            foreach (var sc in man.scenes)
            {
                var scene = EditorSceneManager.OpenScene(sc.scenePath, OpenSceneMode.Single);
                var map = RendererMap(scene);
                var rec = new SceneVerify
                {
                    scenePath = sc.scenePath,
                    lightmapCount = LightmapSettings.lightmaps != null ? LightmapSettings.lightmaps.Length : 0,
                    renderers = sc.renderers.Length,
                };
                rec.lightmapExpected = sc.lightmaps != null ? sc.lightmaps.Length : 0;
                for (int i = 0; i < rec.lightmapExpected; i++)
                {
                    Texture2D tex = (LightmapSettings.lightmaps != null
                        && i < LightmapSettings.lightmaps.Length)
                        ? LightmapSettings.lightmaps[i].lightmapColor : null;
                    string want = sc.lightmaps[i].png != null ? sc.lightmaps[i].png.path : null;
                    if (tex != null && !string.IsNullOrEmpty(want)
                        && AssetDatabase.GetAssetPath(tex) == want)
                        rec.lightmapTexturesOk++;
                    else
                    {
                        rec.lightmapTexturesBad++;
                        errors.Add(string.Format("{0}: lightmap slot {1} texture {2} != {3}",
                            sc.scenePath, i,
                            tex != null ? AssetDatabase.GetAssetPath(tex) : "(null)", want));
                    }
                }
                var manifestIds = new HashSet<ulong>();
                foreach (var e in sc.renderers)
                {
                    manifestIds.Add((ulong)e.id);
                    MeshRenderer mr;
                    if (!map.TryGetValue((ulong)e.id, out mr))
                    {
                        rec.missing++;
                        errors.Add(sc.scenePath + ": renderer " + e.id + " not in scene");
                        continue;
                    }
                    rec.found++;
                    if (mr.lightmapIndex != e.slot)
                    {
                        rec.indexMismatch++;
                        errors.Add(string.Format("{0}: renderer {1} lightmapIndex {2} != {3}",
                            sc.scenePath, e.id, mr.lightmapIndex, e.slot));
                    }
                    if (!SameOffset(mr.lightmapScaleOffset, e.scaleOffset))
                    {
                        rec.offsetMismatch++;
                        errors.Add(string.Format("{0}: renderer {1} scaleOffset {2} != [{3}]",
                            sc.scenePath, e.id, mr.lightmapScaleOffset,
                            string.Join(",", Array.ConvertAll(e.scaleOffset, v => v.ToString("0.#####")))));
                    }
                    if (e.slot >= rec.lightmapCount
                        || LightmapSettings.lightmaps[e.slot].lightmapColor == null)
                    {
                        rec.noAtlas++;
                        errors.Add(string.Format("{0}: renderer {1} slot {2} has no atlas (lightmaps={3})",
                            sc.scenePath, e.id, e.slot, rec.lightmapCount));
                    }
                }
                // renderers the manifest does not cover but that claim a lightmap
                foreach (var root in scene.GetRootGameObjects())
                {
                    foreach (var mr in root.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        if (mr.lightmapIndex == 255 || mr.lightmapIndex == 65535
                            || mr.lightmapIndex < 0) continue;
                        rec.boundAfter++;
                        if (mr.lightmapIndex >= 0 && mr.lightmapIndex < rec.lightmapCount
                            && LightmapSettings.lightmaps[mr.lightmapIndex].lightmapColor != null)
                            rec.atlasRenderers++;
                        if (!manifestIds.Contains(LocalId(mr)))
                        {
                            rec.notInManifest++;
                            errors.Add(string.Format("{0}: renderer {1} lightmapIndex {2} not in manifest",
                                sc.scenePath, LocalId(mr), mr.lightmapIndex));
                        }
                    }
                }
                report.manifestRenderers += rec.renderers;
                report.lightmapExpected += rec.lightmapExpected;
                report.lightmapTexturesOk += rec.lightmapTexturesOk;
                report.lightmapTexturesBad += rec.lightmapTexturesBad;
                report.found += rec.found;
                report.missing += rec.missing;
                report.indexMismatch += rec.indexMismatch;
                report.offsetMismatch += rec.offsetMismatch;
                report.noAtlas += rec.noAtlas;
                report.notInManifest += rec.notInManifest;
                perScene.Add(rec);
            }
            report.perScene = perScene.ToArray();
            report.errors = errors.ToArray();
            report.ok = report.missing == 0 && report.indexMismatch == 0
                        && report.offsetMismatch == 0 && report.noAtlas == 0
                        && report.notInManifest == 0
                        && report.lightmapTexturesBad == 0
                        && report.lightmapTexturesOk == report.lightmapExpected;
            string path = Path.Combine(RepoRoot, VerifyReportRel);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
            Debug.Log(string.Format(
                "[E8] verify: scenes={0} manifest={1} lightmaps={2}/{3} found={4} missing={5} "
                + "indexMismatch={6} offsetMismatch={7} noAtlas={8} notInManifest={9} ok={10}",
                report.scenes, report.manifestRenderers,
                report.lightmapTexturesOk, report.lightmapExpected,
                report.found, report.missing,
                report.indexMismatch, report.offsetMismatch, report.noAtlas,
                report.notInManifest, report.ok));
            if (errors.Count > 0)
                for (int i = 0; i < Math.Min(errors.Count, 20); i++)
                    Debug.LogError("[E8] verify error: " + errors[i]);
        }

        public static void Revert()
        {
            string backupRoot = Path.Combine(RepoRoot, BackupRel);
            string indexFile = Path.Combine(backupRoot, "index.txt");
            if (!File.Exists(indexFile))
                throw new Exception("no backup index to revert from: " + indexFile);
            int restored = 0;
            foreach (var line in File.ReadAllLines(indexFile))
            {
                var parts = line.Split('\t');
                if (parts.Length != 2) continue;
                string target = Path.GetFullPath(Path.Combine(Application.dataPath, "..", parts[1]));
                if (!File.Exists(target))
                    throw new Exception("revert target missing: " + target);
                File.Copy(parts[0], target, true);
                restored++;
                Debug.Log("[E8] revert " + parts[1]);
            }
            AssetDatabase.Refresh();
            Debug.Log("[E8] revert done: " + restored + " scenes");
        }
    }
}
