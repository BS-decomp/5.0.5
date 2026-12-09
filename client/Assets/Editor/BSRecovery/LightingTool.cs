// In-editor tool for the 5.0.5 lightmap recovery (stage E8).
//
// Why the data lives in a LightingDataAsset and not in the scene:
// Unity 2021 keeps per-renderer lightmap bindings in LightingDataAsset and the
// managed API cannot author that object (measured: fields=0, Activator ->
// null, ScriptableObject.CreateInstance -> null, CreateAsset -> ArgumentNull).
// Its serialized field set, however, is public knowledge through the type tree
// Unity itself wrote into a baked asset; this tool therefore emits the asset as
// text YAML (the same serializer format Unity uses for the scenes) and lets the
// editor import it.
//
// Menu: Tools/BS Recovery/Lightmaps/*
// Headless: -executeMethod BSRecovery.LightingTool.<ImportTextures|ApplyAll|Verify|Revert>
//
// Environment:
//   BS_E8_LIMIT=<n>   only the first n scenes (probe runs)
//   BS_E8_SCENE=<path> only that scene
//
// The APK manifest (tools/lightmaps/manifest.json) is authoritative for every
// lightmap slot, renderer index and lightmap scale/offset.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BSRecovery
{
    public static class LightingTool
    {
        public const string GeneratedRel = "exports/lightmap-assets.json";
        public const string ReportRel = "exports/lightmap-verify.json";

        // ---------- menu (thin wrappers) ----------
        [MenuItem("Tools/BS Recovery/Lightmaps/Import Textures")]
        static void MenuImport() { ImportTextures(); }

        [MenuItem("Tools/BS Recovery/Lightmaps/Author LightingData (all scenes)")]
        static void MenuApply() { ApplyAll(); }

        [MenuItem("Tools/BS Recovery/Lightmaps/Verify (all scenes)")]
        static void MenuVerify() { Verify(); }

        [MenuItem("Tools/BS Recovery/Lightmaps/Revert")]
        static void MenuRevert() { Revert(); }

        // ---------- headless entry points ----------
        public static void HeadlessImport() { ImportTextures(); EditorApplication.Exit(0); }
        public static void HeadlessApplyAll() { EditorApplication.Exit(ApplyAll() ? 0 : 8); }
        public static void HeadlessVerify() { EditorApplication.Exit(Verify() ? 0 : 9); }
        public static void HeadlessRevert() { EditorApplication.Exit(Revert() ? 0 : 10); }

        // ---------- shared state ----------
        [Serializable]
        public class SceneRecord
        {
            public string scenePath;
            public string assetPath;
            public string assetGuid;
            public int lightmaps;
            public int renderers;
            public int bound;
            public int bad;
            public string error;
        }

        [Serializable]
        public class GeneratedReport
        {
            public string generated;
            public string manifest;
            public int scenes;
            public SceneRecord[] records;
        }

        [Serializable]
        public class SceneCheck
        {
            public string scenePath;
            public string assetPath;
            public bool assetAssigned;
            public int lightmaps;
            public int lightmapsExpected;
            public int textureOk;
            public int textureBad;
            public int renderers;
            public int indexOk;
            public int indexBad;
            public int offsetBad;
            public int boundAfter;
            public int atlasOk;
            public int atlasMissing;
        }

        [Serializable]
        public class VerifyReport
        {
            public string generated;
            public string colorSpace;
            public int scenes;
            public int scenesWithAsset;
            public int lightmapsExpected;
            public int lightmapsPresent;
            public int textureOk;
            public int textureBad;
            public int renderers;
            public int indexOk;
            public int indexBad;
            public int offsetBad;
            public int boundAfter;
            public int atlasOk;
            public int atlasMissing;
            public bool ok;
            public SceneCheck[] perScene;
            public string[] errors;
        }

        static string RepoRoot
        {
            get { return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..")); }
        }

        static IEnumerable<BindLightmaps.SceneEntry> Scenes()
        {
            var man = BindLightmaps.LoadManifest();
            string only = Environment.GetEnvironmentVariable("BS_E8_SCENE");
            int limit = 0;
            int.TryParse(Environment.GetEnvironmentVariable("BS_E8_LIMIT"), out limit);
            int n = 0;
            foreach (var sc in man.scenes)
            {
                if (!string.IsNullOrEmpty(only) && sc.scenePath != only) continue;
                if (limit > 0 && n >= limit) break;
                n++;
                yield return sc;
            }
        }

        // ---------- 1. textures ----------
        public static void ImportTextures()
        {
            LightmapImport.Apply();
            LightmapImport.Verify();
            Debug.Log("[E8T] textures imported and verified");
        }

        // ---------- 2. author ----------
        static string Validity(UnityEngine.Object lda)
        {
            if (lda == null) return "isValid=<none>";
            var t = lda.GetType();
            const System.Reflection.BindingFlags f = System.Reflection.BindingFlags.Instance
                | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
            string valid = "?", msg = "?";
            try
            {
                var p = t.GetProperty("isValid", f);
                if (p != null) valid = p.GetValue(lda, null).ToString();
                var q = t.GetProperty("validityErrorMessage", f);
                if (q != null) msg = q.GetValue(lda, null) as string ?? "";
            }
            catch (Exception e) { return "isValid=<?> (" + e.GetType().Name + ")"; }
            return "isValid=" + valid + " msg='" + msg + "'";
        }

        public static bool ApplyAll()
        {
            var records = new List<SceneRecord>();
            int failures = 0;
            foreach (var sc in Scenes())
            {
                var rec = new SceneRecord { scenePath = sc.scenePath };
                records.Add(rec);
                try
                {
                    AuthorOne(sc, rec);
                }
                catch (Exception e)
                {
                    rec.error = e.GetType().Name + ": " + e.Message;
                    failures++;
                    Debug.LogError("[E8T] " + sc.scenePath + " failed: " + rec.error);
                }
            }
            var report = new GeneratedReport
            {
                generated = "LightingTool.ApplyAll " + DateTime.UtcNow.ToString("o"),
                manifest = BindLightmaps.ManifestRel,
                scenes = records.Count,
                records = records.ToArray(),
            };
            string path = Path.Combine(RepoRoot, GeneratedRel);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log(string.Format("[E8T] author done: scenes={0} failures={1} bound_sum={2}",
                records.Count, failures, Sum(records, r => r.bound)));
            if (failures > 0)
                foreach (var r in records)
                    if (!string.IsNullOrEmpty(r.error))
                        Debug.LogError("[E8T] " + r.scenePath + ": " + r.error);
            return failures == 0;
        }

        static int Sum(List<SceneRecord> list, Func<SceneRecord, int> f)
        {
            int s = 0;
            foreach (var r in list) s += f(r);
            return s;
        }

        static void AuthorOne(BindLightmaps.SceneEntry sc, SceneRecord rec)
        {
            if (sc.lightmaps == null || sc.lightmaps.Length == 0)
            {
                rec.error = "no lightmaps in manifest";
                return;
            }
            var scene = EditorSceneManager.OpenScene(sc.scenePath, OpenSceneMode.Single);

            string sceneDir = Path.GetDirectoryName(sc.scenePath).Replace('\\', '/');
            string assetPath = sceneDir + "/" + Path.GetFileNameWithoutExtension(sc.scenePath)
                + "/LightingData.asset";
            string fullDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", sceneDir
                + "/" + Path.GetFileNameWithoutExtension(sc.scenePath)));
            if (!AssetDatabase.IsValidFolder(sceneDir + "/" + Path.GetFileNameWithoutExtension(sc.scenePath)))
            {
                Directory.CreateDirectory(fullDir);
                AssetDatabase.Refresh();
            }
            rec.assetPath = assetPath;

            var yaml = BuildYaml(sc);
            File.WriteAllText(assetPath, yaml);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            var asset = AssetDatabase.LoadAssetAtPath<UnityEditor.LightingDataAsset>(assetPath);
            if (asset == null)
                throw new Exception("editor did not import the generated asset: " + assetPath
                    + " (" + yaml.Length + " bytes)");
            rec.assetGuid = AssetDatabase.AssetPathToGUID(assetPath);

            Lightmapping.lightingDataAsset = asset;
            Debug.Log("[E8T] asset validity: " + Validity(asset));
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
                throw new Exception("SaveScene failed");
            AssetDatabase.SaveAssets();

            int lightmaps = LightmapSettings.lightmaps == null ? 0 : LightmapSettings.lightmaps.Length;
            rec.lightmaps = lightmaps;
            rec.renderers = sc.renderers.Length;
            int bound = 0, bad = 0;
            var map = BindLightmapsMap(scene);
            foreach (var e in sc.renderers)
            {
                MeshRenderer mr;
                if (!map.TryGetValue((ulong)e.id, out mr)) { bad++; continue; }
                if (mr.lightmapIndex == e.slot
                    && BindSameOffset(mr.lightmapScaleOffset, e.scaleOffset)) bound++;
                else bad++;
            }
            rec.bound = bound;
            rec.bad = bad;
            Debug.Log(string.Format("[E8T] {0}: lightmaps={1} renderers={2} ok={3} bad={4} asset={5}",
                sc.scenePath, lightmaps, rec.renderers, bound, bad, rec.assetGuid));
            if (lightmaps != sc.lightmaps.Length || bad > 0)
                throw new Exception(string.Format("bind check failed: lightmaps {0}/{1} ok={2} bad={3}",
                    lightmaps, sc.lightmaps.Length, bound, bad));
        }

        static Dictionary<ulong, MeshRenderer> BindLightmapsMap(Scene scene)
        {
            var map = new Dictionary<ulong, MeshRenderer>();
            foreach (var root in scene.GetRootGameObjects())
                foreach (var mr in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    ulong id = 0;
                    try { id = GlobalObjectId.GetGlobalObjectIdSlow(mr).targetObjectId; }
                    catch { }
                    if (id != 0 && !map.ContainsKey(id)) map[id] = mr;
                }
            return map;
        }

        static bool BindSameOffset(Vector4 a, float[] b)
        {
            if (b == null || b.Length != 4) return b == null;
            return Mathf.Abs(a.x - b[0]) < 1e-5f && Mathf.Abs(a.y - b[1]) < 1e-5f
                && Mathf.Abs(a.z - b[2]) < 1e-5f && Mathf.Abs(a.w - b[3]) < 1e-5f;
        }

        // ---------- YAML ----------
        static string GuidOf(string assetPath)
        {
            string meta = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath + ".meta"));
            if (!File.Exists(meta))
                throw new FileNotFoundException("no .meta for " + assetPath);
            foreach (var line in File.ReadAllLines(meta))
            {
                var t = line.Trim();
                if (t.StartsWith("guid:")) return t.Substring(5).Trim();
            }
            throw new Exception("no guid in " + meta);
        }

        static string F(float v)
        {
            return v.ToString("0.######", CultureInfo.InvariantCulture);
        }

        static string BuildYaml(BindLightmaps.SceneEntry sc)
        {
            var sb = new StringBuilder();
            sb.Append("%YAML 1.1\n");
            sb.Append("%TAG !u! tag:unity3d.com,2011:\n");
            sb.Append("--- !u!1120 &112000000\n");
            sb.Append("LightingDataAsset:\n");
            sb.Append("  m_ObjectHideFlags: 0\n");
            sb.Append("  m_CorrespondingSourceObject: {fileID: 0}\n");
            sb.Append("  m_PrefabInstance: {fileID: 0}\n");
            sb.Append("  m_PrefabAsset: {fileID: 0}\n");
            sb.Append("  m_Scene: {fileID: 102900000, guid: ").Append(GuidOf(sc.scenePath))
                .Append(", type: 3}\n");
            sb.Append("  m_Lightmaps:\n");
            foreach (var lm in sc.lightmaps)
            {
                if (lm.png == null || string.IsNullOrEmpty(lm.png.path))
                    throw new Exception("manifest lightmap without png: " + lm.name);
                var guid = GuidOf(lm.png.path);
                sb.Append("  - m_Lightmap: {fileID: 2800000, guid: ").Append(guid)
                    .Append(", type: 3}\n");
                sb.Append("    m_DirLightmap: {fileID: 0}\n");
                sb.Append("    m_ShadowMask: {fileID: 0}\n");
            }
            sb.Append("  m_AOTextures: []\n");
            sb.Append("  m_LightmapsCacheFiles: []\n");
            sb.Append("  m_LightProbes: {fileID: 0}\n");
            sb.Append("  m_LightmapsMode: 0\n");
            sb.Append("  m_BakedAmbientProbeInLinear:\n");
            for (int i = 0; i < 27; i++)
                sb.Append("    sh[").Append(i.ToString().PadLeft(2)).Append("]: 0\n");
            sb.Append("  m_LightmappedRendererData:\n");
            foreach (var r in sc.renderers)
            {
                var o = r.scaleOffset ?? new[] { 1f, 1f, 0f, 0f };
                sb.Append("  - uvMesh: {fileID: 0}\n");
                sb.Append("    terrainDynamicUVST: {x: 0, y: 0, z: 0, w: 0}\n");
                sb.Append("    terrainChunkDynamicUVST: {x: 0, y: 0, z: 0, w: 0}\n");
                sb.Append("    lightmapIndex: ").Append(r.slot).Append('\n');
                sb.Append("    lightmapIndexDynamic: 0\n");
                sb.Append("    lightmapST: {x: ").Append(F(o[0])).Append(", y: ").Append(F(o[1]))
                    .Append(", z: ").Append(F(o[2])).Append(", w: ").Append(F(o[3])).Append("}\n");
                sb.Append("    lightmapSTDynamic: {x: 0, y: 0, z: 0, w: 0}\n");
                sb.Append("    explicitProbeSetHash:\n");
                for (int i = 0; i < 16; i++)
                    sb.Append("      bytes[").Append(i).Append("]: 0\n");
            }
            sb.Append("  m_LightmappedRendererDataIDs:\n");
            foreach (var r in sc.renderers)
            {
                sb.Append("  - targetObject: ").Append(r.id).Append('\n');
                sb.Append("    targetPrefab: 0\n");
            }
            sb.Append("  m_BakedLightOcclusion: []\n");
            return sb.ToString();
        }

        // ---------- 3. verify ----------
        public static bool Verify()
        {
            var report = new VerifyReport
            {
                generated = "LightingTool.Verify " + DateTime.UtcNow.ToString("o"),
                colorSpace = PlayerSettings.colorSpace.ToString(),
            };
            var checks = new List<SceneCheck>();
            var errors = new List<string>();
            foreach (var sc in Scenes())
            {
                var scene = EditorSceneManager.OpenScene(sc.scenePath, OpenSceneMode.Single);
                var lda = Lightmapping.lightingDataAsset;
                var lms = LightmapSettings.lightmaps;
                var rec = new SceneCheck
                {
                    scenePath = sc.scenePath,
                    assetPath = lda == null ? null : AssetDatabase.GetAssetPath(lda),
                    assetAssigned = lda != null,
                    lightmaps = lms == null ? 0 : lms.Length,
                    lightmapsExpected = sc.lightmaps == null ? 0 : sc.lightmaps.Length,
                    renderers = sc.renderers.Length,
                };
                var typed = lda as UnityEditor.LightingDataAsset;
                if (lda == null)
                    errors.Add(sc.scenePath + ": no lighting data asset");
                else
                {
                    report.scenesWithAsset++;
                    Debug.Log("[E8T] " + sc.scenePath + " " + Validity(typed));
                }
                for (int i = 0; i < rec.lightmapsExpected; i++)
                {
                    Texture2D tex = lms != null && i < lms.Length ? lms[i].lightmapColor : null;
                    string want = sc.lightmaps[i].png != null ? sc.lightmaps[i].png.path : null;
                    if (tex != null && !string.IsNullOrEmpty(want)
                        && AssetDatabase.GetAssetPath(tex) == want) rec.textureOk++;
                    else
                    {
                        rec.textureBad++;
                        errors.Add(string.Format("{0}: lightmap {1} texture {2} != {3}",
                            sc.scenePath, i,
                            tex != null ? AssetDatabase.GetAssetPath(tex) : "(null)", want));
                    }
                }
                var map = BindLightmapsMap(scene);
                foreach (var e in sc.renderers)
                {
                    MeshRenderer mr;
                    if (!map.TryGetValue((ulong)e.id, out mr))
                    {
                        rec.indexBad++;
                        errors.Add(sc.scenePath + ": renderer " + e.id + " not in scene");
                        continue;
                    }
                    if (mr.lightmapIndex != e.slot)
                    {
                        rec.indexBad++;
                        errors.Add(string.Format("{0}: renderer {1} index {2} != {3}",
                            sc.scenePath, e.id, mr.lightmapIndex, e.slot));
                    }
                    else rec.indexOk++;
                    if (!BindSameOffset(mr.lightmapScaleOffset, e.scaleOffset))
                    {
                        rec.offsetBad++;
                        errors.Add(string.Format("{0}: renderer {1} st {2} != [{3}]",
                            sc.scenePath, e.id, mr.lightmapScaleOffset,
                            string.Join(",", Array.ConvertAll(e.scaleOffset, v => F(v)))));
                    }
                }
                foreach (var root in scene.GetRootGameObjects())
                    foreach (var mr in root.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        if (mr.lightmapIndex == 255 || mr.lightmapIndex == 65535
                            || mr.lightmapIndex < 0) continue;
                        rec.boundAfter++;
                        if (mr.lightmapIndex >= 0 && mr.lightmapIndex < rec.lightmaps
                            && lms[mr.lightmapIndex].lightmapColor != null) rec.atlasOk++;
                        else
                        {
                            rec.atlasMissing++;
                            errors.Add(string.Format("{0}: renderer {1} index {2} has no atlas",
                                sc.scenePath, mr.name, mr.lightmapIndex));
                        }
                    }
                report.scenes++;
                report.lightmapsExpected += rec.lightmapsExpected;
                report.lightmapsPresent += rec.lightmaps;
                report.textureOk += rec.textureOk;
                report.textureBad += rec.textureBad;
                report.renderers += rec.renderers;
                report.indexOk += rec.indexOk;
                report.indexBad += rec.indexBad;
                report.offsetBad += rec.offsetBad;
                report.boundAfter += rec.boundAfter;
                report.atlasOk += rec.atlasOk;
                report.atlasMissing += rec.atlasMissing;
                checks.Add(rec);
            }
            report.perScene = checks.ToArray();
            report.errors = errors.ToArray();
            report.ok = report.scenesWithAsset == report.scenes
                && report.textureBad == 0
                && report.indexBad == 0
                && report.offsetBad == 0
                && report.atlasMissing == 0
                && report.lightmapsPresent == report.lightmapsExpected;
            string path = Path.Combine(RepoRoot, ReportRel);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
            Debug.Log(string.Format(
                "[E8T] verify: scenes={0} withAsset={1} lightmaps={2}/{3} textures={4}/{5} "
                + "renderers={6} indexOk={7} indexBad={8} offsetBad={9} bound={10} atlasOk={11} "
                + "atlasMissing={12} ok={13}",
                report.scenes, report.scenesWithAsset, report.lightmapsPresent,
                report.lightmapsExpected, report.textureOk, report.textureOk + report.textureBad,
                report.renderers, report.indexOk, report.indexBad, report.offsetBad,
                report.boundAfter, report.atlasOk, report.atlasMissing, report.ok));
            for (int i = 0; i < Math.Min(errors.Count, 15); i++)
                Debug.LogError("[E8T] verify error: " + errors[i]);
            if (errors.Count > 15)
                Debug.LogError("[E8T] " + (errors.Count - 15) + " more errors in " + ReportRel);
            return report.ok;
        }

        // ---------- 4. revert ----------
        // Cleanup: drop generated assets, clear the scene references, remove the
        // scratch probe folder.  Used after the failed text-authoring experiment.
        public static void Cleanup()
        {
            string gen = Path.Combine(RepoRoot, GeneratedRel);
            if (File.Exists(gen))
            {
                var report = JsonUtility.FromJson<GeneratedReport>(File.ReadAllText(gen));
                foreach (var rec in report.records)
                {
                    if (string.IsNullOrEmpty(rec.scenePath)) continue;
                    var scene = EditorSceneManager.OpenScene(rec.scenePath, OpenSceneMode.Single);
                    if (Lightmapping.lightingDataAsset != null)
                    {
                        Lightmapping.lightingDataAsset = null;
                        EditorSceneManager.MarkSceneDirty(scene);
                        EditorSceneManager.SaveScene(scene);
                        Debug.Log("[E8T] cleanup: cleared lighting data asset on " + rec.scenePath);
                    }
                    if (!string.IsNullOrEmpty(rec.assetPath))
                    {
                        bool gone = AssetDatabase.DeleteAsset(rec.assetPath);
                        Debug.Log("[E8T] cleanup: delete " + rec.assetPath + " -> " + gone);
                    }
                }
            }
            AssetDatabase.DeleteAsset("Assets/_E8Probe");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[E8T] cleanup done");
        }

        public static void HeadlessCleanup() { Cleanup(); EditorApplication.Exit(0); }

        public static bool Revert()
        {
            string gen = Path.Combine(RepoRoot, GeneratedRel);
            if (!File.Exists(gen))
            {
                Debug.LogError("[E8T] nothing to revert: " + gen + " missing");
                return false;
            }
            var report = JsonUtility.FromJson<GeneratedReport>(File.ReadAllText(gen));
            int cleared = 0, removed = 0;
            foreach (var rec in report.records)
            {
                if (string.IsNullOrEmpty(rec.assetPath)) continue;
                var scene = EditorSceneManager.OpenScene(rec.scenePath, OpenSceneMode.Single);
                if (Lightmapping.lightingDataAsset != null)
                {
                    Lightmapping.lightingDataAsset = null;
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    cleared++;
                }
                if (AssetDatabase.DeleteAsset(rec.assetPath)) removed++;
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            LightmapImport.RevertMeta();
            Debug.Log("[E8T] revert done: cleared=" + cleared + " assets_removed=" + removed);
            return true;
        }
    }
}
