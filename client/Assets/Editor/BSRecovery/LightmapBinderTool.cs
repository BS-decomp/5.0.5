// E8: runtime lightmap binding. Unity 2021 rejects lighting data rebuilt outside
// its own baker (isValid=False for every route, see docs/lightmap-binding.md),
// so the recovered APK lightmaps are applied at runtime instead:
//
//   Tools/BS Recovery/Lightmaps/Build Runtime Binding   - per-scene ScriptableObject
//                                                        (atlases + renderer paths)
//                                                        and a LightmapBinder in the scene
//   Tools/BS Recovery/Lightmaps/Verify Runtime Binding  - manifest <-> scene check
//
// Source of truth is tools/lightmaps/manifest.json, i.e. the APK data, never guesses.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BSRecovery.Runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BSRecovery
{
    public static class LightmapBinderTool
    {
        public const string AssetName = "LightmapBinding.asset";
        public const string ReportRel = "exports/lightmap-bind-verify.json";

        [Serializable]
        public class SceneReport
        {
            public string scenePath;
            public string bindingPath;
            public bool hasBinding;
            public int atlases;
            public int atlasesExpected;
            public int renderers;
            public int found;
            public int missing;
            public int indexBad;
            public int offsetBad;
            public int atlasUvBad;
            public int runtimeIndexBad;
            public int runtimeOffsetBad;
            public List<string> problems = new List<string>();
        }

        [Serializable]
        public class Report
        {
            public string generated;
            public int scenes;
            public int scenesWithBinding;
            public int scenesWithoutBinding;
            public int atlases;
            public int atlasesExpected;
            public int renderers;
            public int found;
            public int missing;
            public int indexBad;
            public int offsetBad;
            public int atlasUvBad;
            public int runtimeIndexBad;
            public int runtimeOffsetBad;
            public bool ok;
            public List<SceneReport> perScene = new List<SceneReport>();
        }

        // ---------- menu ----------

        [MenuItem("Tools/BS Recovery/Lightmaps/Build Runtime Binding", false, 45)]
        public static void BuildAll() { Build(null); }

        [MenuItem("Tools/BS Recovery/Lightmaps/Build Runtime Binding (selected scene)", false, 46)]
        public static void BuildSelected()
        {
            string p = Selection.activeObject == null
                ? null : AssetDatabase.GetAssetPath(Selection.activeObject);
            Build(p);
        }

        [MenuItem("Tools/BS Recovery/Lightmaps/Verify Runtime Binding", false, 47)]
        public static void VerifyAll() { Verify(); }

        public static void HeadlessBuildAll() { EditorApplication.Exit(Build(null) ? 0 : 8); }
        public static void HeadlessBuildOne() { EditorApplication.Exit(Build("Assets/Levels/Menu.unity") ? 0 : 8); }
        public static void HeadlessVerify() { EditorApplication.Exit(Verify() ? 0 : 9); }

        // The recovered batch mesh keeps the atlas-space UV2 from the Unity 4
        // combined mesh. Such renderers must use identity ST; untouched meshes
        // still need the original APK scale/offset.
        static bool HasAtlasUvInMesh(Renderer renderer)
        {
            Mesh mesh = null;
            var filter = renderer.GetComponent<MeshFilter>();
            if (filter != null) mesh = filter.sharedMesh;
            var atlas = renderer.GetComponent<MeshAtlas>();
            if (atlas != null && atlas.originalMesh != null) mesh = atlas.originalMesh;
            string path = mesh == null ? null : AssetDatabase.GetAssetPath(mesh);
            return !String.IsNullOrEmpty(path)
                && path.Replace('\\', '/').StartsWith("Assets/RecoveredGeometry/", StringComparison.Ordinal);
        }

        static bool Same(Vector4 a, Vector4 b)
        {
            return Math.Abs(a.x - b.x) < 1e-5f && Math.Abs(a.y - b.y) < 1e-5f
                && Math.Abs(a.z - b.z) < 1e-5f && Math.Abs(a.w - b.w) < 1e-5f;
        }

        // ---------- build ----------

        public static bool Build(string onlyScenePath)
        {
            var man = BindLightmaps.LoadManifest();
            int scenes = 0, atlases = 0, renderers = 0;
            var errors = new List<string>();
            foreach (var sc in man.scenes)
            {
                if (onlyScenePath != null && sc.scenePath != onlyScenePath) continue;
                if (sc.lightmaps == null || sc.lightmaps.Length == 0)
                {
                    Debug.Log("[E8B] skip (no lightmaps): " + sc.scenePath);
                    continue;
                }
                try
                {
                    var scene = EditorSceneManager.OpenScene(sc.scenePath, OpenSceneMode.Single);
                    string bindingPath = BindingPathFor(sc.scenePath);
                    var binding = LoadOrCreate(bindingPath);

                    var sorted = new List<BindLightmaps.LightmapEntry>(sc.lightmaps);
                    sorted.Sort((a, b) => a.slot.CompareTo(b.slot));
                    var textures = new Texture2D[sorted.Count];
                    for (int i = 0; i < sorted.Count; i++)
                    {
                        string p = sorted[i].png != null ? sorted[i].png.path : null;
                        textures[i] = string.IsNullOrEmpty(p)
                            ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(p);
                        if (textures[i] == null)
                            errors.Add(sc.scenePath + ": atlas " + i + " missing: " + p);
                    }

                    var byId = new Dictionary<long, Renderer>();
                    foreach (var root in scene.GetRootGameObjects())
                        foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                        {
                            long id = (long)GlobalObjectId.GetGlobalObjectIdSlow(r).targetObjectId;
                            if (!byId.ContainsKey(id)) byId[id] = r;
                        }

                    var entries = new List<LightmapBinding.Entry>();
                    int missing = 0;
                    foreach (var e in sc.renderers)
                    {
                        Renderer r;
                        if (!byId.TryGetValue(e.id, out r))
                        {
                            missing++;
                            errors.Add(sc.scenePath + ": renderer " + e.id + " not in scene");
                            continue;
                        }
                        var st = e.scaleOffset ?? new[] { 1f, 1f, 0f, 0f };
                        entries.Add(new LightmapBinding.Entry
                        {
                            path = HierarchyPath(r.transform),
                            rendererType = r.GetType().Name,
                            lightmapIndex = e.slot,
                            atlasUvEncoded = HasAtlasUvInMesh(r),
                            scaleOffset = new Vector4(st[0], st[1], st[2], st[3]),
                        });
                    }

                    binding.scenePath = sc.scenePath;
                    binding.lightmapsMode = sc.lightmapsMode;
                    binding.atlases = textures;
                    binding.entries = entries.ToArray();
                    EditorUtility.SetDirty(binding);
                    AssetDatabase.SaveAssets();

                    EnsureBinder(scene, binding, bindingPath);

                    Debug.Log("[E8B] " + sc.scenePath + " atlases=" + textures.Length
                        + " renderers=" + entries.Count + " missing=" + missing
                        + " binding=" + bindingPath);
                    scenes++;
                    atlases += textures.Length;
                    renderers += entries.Count;
                }
                catch (Exception ex)
                {
                    errors.Add(sc.scenePath + ": " + ex.GetType().Name + " " + ex.Message);
                    Debug.LogError("[E8B] FAIL " + sc.scenePath + " " + ex);
                }
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[E8B] BUILD scenes=" + scenes + " atlases=" + atlases
                + " renderers=" + renderers + " errors=" + errors.Count);
            foreach (var e in errors) Debug.LogError("[E8B] " + e);
            return errors.Count == 0;
        }

        static string BindingPathFor(string scenePath)
        {
            // next to the scene: the per-scene folder Unity already uses for its assets
            string folder = scenePath.Substring(0, scenePath.Length - ".unity".Length);
            if (!AssetDatabase.IsValidFolder(folder))
            {
                string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
                AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
            }
            return folder + "/" + AssetName;
        }

        static LightmapBinding LoadOrCreate(string path)
        {
            var b = AssetDatabase.LoadAssetAtPath<LightmapBinding>(path);
            if (b != null) return b;
            b = ScriptableObject.CreateInstance<LightmapBinding>();
            AssetDatabase.CreateAsset(b, path);
            return b;
        }

        static void EnsureBinder(UnityEngine.SceneManagement.Scene scene,
            LightmapBinding binding, string bindingPath)
        {
            LightmapBinding binderAsset = binding;
            LightmapBinder manager = null;
            foreach (var root in scene.GetRootGameObjects())
            {
                var found = root.GetComponentsInChildren<LightmapBinder>(true);
                if (found.Length > 0) { manager = found[0]; break; }
            }
            if (manager == null)
            {
                var go = new GameObject("LightmapBinder");
                manager = go.AddComponent<LightmapBinder>();
            }
            var so = new SerializedObject(manager);
            var prop = so.FindProperty("binding");
            if (prop != null && prop.objectReferenceValue != binderAsset)
            {
                prop.objectReferenceValue = binderAsset;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.MarkSceneDirty(scene);
                if (!EditorSceneManager.SaveScene(scene))
                    throw new Exception("SaveScene failed: " + scene.path);
            }
        }

        // "Root/Child/Leaf"; "[n]" when siblings share a name
        public static string HierarchyPath(Transform t)
        {
            var parts = new List<string>();
            while (t != null)
            {
                string name = t.name;
                int seen = 0, index = 0;
                var siblings = t.parent == null ? null : t.parent;
                if (siblings != null)
                {
                    for (int i = 0; i < siblings.childCount; i++)
                    {
                        var c = siblings.GetChild(i);
                        if (c.name != name) continue;
                        if (c == t) index = seen;
                        seen++;
                    }
                }
                else
                {
                    foreach (var r in t.gameObject.scene.GetRootGameObjects())
                    {
                        if (r.name != name) continue;
                        if (r.transform == t) index = seen;
                        seen++;
                    }
                }
                if (seen > 1) name += "[" + index + "]";
                parts.Add(name);
                t = t.parent;
            }
            parts.Reverse();
            return string.Join("/", parts);
        }

        // ---------- verify ----------

        public static bool Verify()
        {
            var man = BindLightmaps.LoadManifest();
            var report = new Report { generated = "LightmapBinderTool.Verify " + DateTime.UtcNow.ToString("o") };
            foreach (var sc in man.scenes)
            {
                if (sc.lightmaps == null || sc.lightmaps.Length == 0) continue;
                report.scenes++;
                var rec = new SceneReport { scenePath = sc.scenePath };
                try
                {
                    var scene = EditorSceneManager.OpenScene(sc.scenePath, OpenSceneMode.Single);
                    string bindingPath = BindingPathFor(sc.scenePath);
                    var binding = AssetDatabase.LoadAssetAtPath<LightmapBinding>(bindingPath);
                    rec.bindingPath = bindingPath;
                    rec.hasBinding = binding != null;
                    if (binding == null)
                    {
                        report.scenesWithoutBinding++;
                        rec.problems.Add("no binding asset");
                        report.perScene.Add(rec);
                        continue;
                    }
                    report.scenesWithBinding++;

                    LightmapBinder sceneBinder = null;
                    foreach (var root in scene.GetRootGameObjects())
                    {
                        sceneBinder = root.GetComponentInChildren<LightmapBinder>(true);
                        if (sceneBinder != null) break;
                    }
                    if (sceneBinder == null || sceneBinder.binding != binding)
                    {
                        rec.problems.Add("scene binder missing or points to a different asset");
                        rec.runtimeIndexBad++;
                    }
                    else
                    {
                        // Exercise the same Apply method used by Awake and the
                        // editor preview, then inspect the live renderer state.
                        sceneBinder.Apply();
                    }

                    var sorted = new List<BindLightmaps.LightmapEntry>(sc.lightmaps);
                    sorted.Sort((a, b) => a.slot.CompareTo(b.slot));
                    rec.atlasesExpected = sorted.Count;
                    rec.atlases = binding.atlases == null ? 0 : binding.atlases.Length;
                    report.atlasesExpected += rec.atlasesExpected;
                    report.atlases += rec.atlases;
                    if (rec.atlases != rec.atlasesExpected) rec.problems.Add("atlas count");
                    for (int i = 0; i < Math.Min(rec.atlases, rec.atlasesExpected); i++)
                    {
                        string want = sorted[i].png != null ? sorted[i].png.path : null;
                        string got = binding.atlases[i] == null ? null
                            : AssetDatabase.GetAssetPath(binding.atlases[i]);
                        if (got != want)
                        {
                            rec.problems.Add("atlas " + i + " " + got + " != " + want);
                            if (rec.atlases == rec.atlasesExpected) rec.atlases--;
                        }
                    }

                    var byPath = new Dictionary<string, LightmapBinding.Entry>();
                    foreach (var e in binding.entries) byPath[e.path] = e;

                    var byId = new Dictionary<long, Renderer>();
                    foreach (var root in scene.GetRootGameObjects())
                        foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                        {
                            long id = (long)GlobalObjectId.GetGlobalObjectIdSlow(r).targetObjectId;
                            if (!byId.ContainsKey(id)) byId[id] = r;
                        }

                    rec.renderers = sc.renderers.Length;
                    foreach (var e in sc.renderers)
                    {
                        Renderer r;
                        if (!byId.TryGetValue(e.id, out r))
                        {
                            rec.missing++;
                            rec.problems.Add("renderer " + e.id + " not in scene");
                            continue;
                        }
                        LightmapBinding.Entry got;
                        if (!byPath.TryGetValue(HierarchyPath(r.transform), out got))
                        {
                            rec.missing++;
                            rec.problems.Add("renderer " + e.id + " not in binding");
                            continue;
                        }
                        rec.found++;
                        if (got.lightmapIndex != e.slot) rec.indexBad++;
                        if (got.atlasUvEncoded != HasAtlasUvInMesh(r)) rec.atlasUvBad++;
                        Vector4 expectedRuntimeSt = got.atlasUvEncoded
                            ? new Vector4(1f, 1f, 0f, 0f) : got.scaleOffset;
                        if (sceneBinder != null && sceneBinder.binding == binding)
                        {
                            if (r.lightmapIndex != got.lightmapIndex) rec.runtimeIndexBad++;
                            if (!Same(r.lightmapScaleOffset, expectedRuntimeSt)) rec.runtimeOffsetBad++;
                        }
                        var st = e.scaleOffset ?? new[] { 1f, 1f, 0f, 0f };
                        var g = got.scaleOffset;
                        if (Math.Abs(g.x - st[0]) > 1e-5f || Math.Abs(g.y - st[1]) > 1e-5f
                            || Math.Abs(g.z - st[2]) > 1e-5f || Math.Abs(g.w - st[3]) > 1e-5f)
                            rec.offsetBad++;
                    }

                    Debug.Log("[E8B] " + sc.scenePath + " atlases=" + rec.atlases + "/" + rec.atlasesExpected
                        + " renderers=" + rec.renderers + " found=" + rec.found
                        + " missing=" + rec.missing + " indexBad=" + rec.indexBad
                        + " offsetBad=" + rec.offsetBad + " atlasUvBad=" + rec.atlasUvBad
                        + " runtimeIndexBad=" + rec.runtimeIndexBad
                        + " runtimeOffsetBad=" + rec.runtimeOffsetBad);
                }
                catch (Exception ex)
                {
                    rec.problems.Add(ex.GetType().Name + ": " + ex.Message);
                    Debug.LogError("[E8B] VERIFY FAIL " + sc.scenePath + " " + ex);
                }
                report.renderers += rec.renderers;
                report.found += rec.found;
                report.missing += rec.missing;
                report.indexBad += rec.indexBad;
                report.offsetBad += rec.offsetBad;
                report.atlasUvBad += rec.atlasUvBad;
                report.runtimeIndexBad += rec.runtimeIndexBad;
                report.runtimeOffsetBad += rec.runtimeOffsetBad;
                report.perScene.Add(rec);
            }

            report.ok = report.scenesWithoutBinding == 0 && report.missing == 0
                && report.indexBad == 0 && report.offsetBad == 0 && report.atlasUvBad == 0
                && report.runtimeIndexBad == 0 && report.runtimeOffsetBad == 0
                && report.atlases == report.atlasesExpected;
            WriteReport(report);
            Debug.Log("[E8B] VERIFY scenes=" + report.scenes
                + " withBinding=" + report.scenesWithBinding
                + " withoutBinding=" + report.scenesWithoutBinding
                + " atlases=" + report.atlases + "/" + report.atlasesExpected
                + " renderers=" + report.renderers + " found=" + report.found
                + " missing=" + report.missing + " indexBad=" + report.indexBad
                + " offsetBad=" + report.offsetBad + " atlasUvBad=" + report.atlasUvBad
                + " runtimeIndexBad=" + report.runtimeIndexBad
                + " runtimeOffsetBad=" + report.runtimeOffsetBad
                + " ok=" + report.ok);
            return report.ok;
        }

        static void WriteReport(Report report)
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
            string path = Path.Combine(root, ReportRel);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(report, true), new UTF8Encoding(false));
            Debug.Log("[E8B] report " + path);
        }
    }
}
