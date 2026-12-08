// E4 / WS-4: read-only scene audit for the Block Strike 5.0.5 reconstruction.
// Never saves a scene. Output: <repo>/exports/scene-audit.json
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

namespace BSSceneAudit
{
    public static class SceneAudit
    {
        private sealed class SceneStat
        {
            public string scenePath;
            public string sceneName;
            public int buildIndex = -1;
            public string status = "pending"; // opened | failed | not-found
            public string error;
            public int yamlDocs;
            public int yamlGameObjects;
            public int yamlMonoBehaviours;
            public int yamlNullScripts;
            public int yamlUnresolvedScripts;
            public Dictionary<string, int> unresolvedGuids = new Dictionary<string, int>();
            public int roots;
            public int gameObjects;
            public int components;
            public int renderers;
            public int monoBehaviours;
            public int missingScripts;
            public int nullComponentSlots;
            public int emptyMeshes;
            public int emptyMeshesWithRenderer;
            public double openSeconds;
        }

        private static readonly Regex ReScript = new Regex(
            @"m_Script:\s*\{fileID:\s*(-?\d+),\s*guid:\s*([0-9a-fA-F]+)",
            RegexOptions.Compiled);
        private static readonly Regex ReDocGameObject = new Regex(
            @"(?m)^--- !u!1 &", RegexOptions.Compiled);
        private static readonly Regex ReDocMonoBehaviour = new Regex(
            @"(?m)^--- !u!114 &", RegexOptions.Compiled);

        private static readonly Dictionary<string, string> GuidPathCache = new Dictionary<string, string>();
        private static readonly Dictionary<string, int> GuidUse = new Dictionary<string, int>();
        private static readonly HashSet<string> AssemblyTypeNames = new HashSet<string>(StringComparer.Ordinal);
        private static string _assemblyCSharpPath = "";

        public static void Run()
        {
            var total = Stopwatch.StartNew();
            string assetsDir = Application.dataPath;
            string clientDir = Path.GetDirectoryName(assetsDir);
            string repoDir = Path.GetDirectoryName(clientDir);
            string outPath = Path.Combine(repoDir, "exports", "scene-audit.json");
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));

            LoadAssemblyCSharpTypes();

            var buildPaths = new List<string>();
            foreach (var s in EditorBuildSettings.scenes) buildPaths.Add(NormPath(s.path));

            var diskPaths = Directory.GetFiles(assetsDir, "*.unity", SearchOption.AllDirectories)
                .Select(p => "Assets/" + p.Substring(assetsDir.Length + 1).Replace('\\', '/'))
                .ToList();
            diskPaths.Sort(StringComparer.Ordinal);

            var buildSet = new HashSet<string>(buildPaths, StringComparer.Ordinal);
            var diskSet = new HashSet<string>(diskPaths, StringComparer.Ordinal);
            var missingOnDisk = buildPaths.Where(p => !diskSet.Contains(p)).ToList();
            var notInBuild = diskPaths.Where(p => !buildSet.Contains(p)).ToList();

            var order = new List<string>();
            var buildIndex = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < buildPaths.Count; i++)
            {
                buildIndex[buildPaths[i]] = i;
                if (diskSet.Contains(buildPaths[i])) order.Add(buildPaths[i]);
            }
            order.AddRange(notInBuild);

            Debug.Log("[BSSceneAudit] build entries=" + buildPaths.Count + " scenes on disk=" + diskPaths.Count +
                      " notInBuild=" + notInBuild.Count + " missingOnDisk=" + missingOnDisk.Count +
                      " toOpen=" + order.Count);
            Debug.Log("[BSSceneAudit] project=" + clientDir + " out=" + outPath);

            var results = new List<SceneStat>();
            int n = 0;
            try
            {
                foreach (var rel in order)
                {
                    n++;
                    var st = new SceneStat { scenePath = rel, sceneName = Path.GetFileNameWithoutExtension(rel) };
                    if (buildIndex.TryGetValue(rel, out int bi)) st.buildIndex = bi;

                    string abs = Path.Combine(clientDir, rel.Replace('/', Path.DirectorySeparatorChar));
                    if (!File.Exists(abs))
                    {
                        st.status = "not-found";
                        st.error = "file does not exist on disk";
                        results.Add(st);
                        Debug.Log("[BSSceneAudit] " + n + "/" + order.Count + " NOT-FOUND " + rel);
                        continue;
                    }

                    ScanYaml(abs, st);

                    var sw = Stopwatch.StartNew();
                    try
                    {
                        var scene = EditorSceneManager.OpenScene(rel, OpenSceneMode.Single);
                        st.openSeconds = Math.Round(sw.Elapsed.TotalSeconds, 3);
                        if (scene.IsValid() && NormPath(scene.path) == rel)
                        {
                            CountScene(scene, st);
                            st.status = "opened";
                        }
                        else
                        {
                            st.status = "failed";
                            st.error = "OpenScene returned scene '" + scene.path + "' (valid=" + scene.IsValid() + ")";
                        }
                    }
                    catch (Exception ex)
                    {
                        st.openSeconds = Math.Round(sw.Elapsed.TotalSeconds, 3);
                        st.status = "failed";
                        st.error = ex.GetType().Name + ": " + Flatten(ex.Message);
                    }

                    results.Add(st);
                    Debug.Log(string.Format(CultureInfo.InvariantCulture,
                        "[BSSceneAudit] {0}/{1} {2} {3} t={4:0.00}s go={5} comp={6} rend={7} mb={8} missing={9} emptyMesh={10} yamlGO={11}{12}",
                        n, order.Count, st.status, rel, st.openSeconds, st.gameObjects, st.components, st.renderers,
                        st.monoBehaviours, st.missingScripts, st.emptyMeshes, st.yamlGameObjects,
                        string.IsNullOrEmpty(st.error) ? "" : " err=" + st.error));

                    if (n % 10 == 0)
                    {
                        try { EditorUtility.UnloadUnusedAssetsImmediate(); }
                        catch (Exception ex) { Debug.LogWarning("[BSSceneAudit] unload: " + ex.Message); }
                    }
                }
            }
            finally
            {
                total.Stop();
                try { WriteJson(outPath, buildPaths, diskPaths, missingOnDisk, notInBuild, results, total.Elapsed); }
                catch (Exception ex) { Debug.LogError("[BSSceneAudit] write failed: " + ex); }
                LogSummary(results, total.Elapsed);
            }
        }

        private static void CountScene(Scene scene, SceneStat st)
        {
            var roots = scene.GetRootGameObjects();
            st.roots = roots.Length;
            foreach (var root in roots)
            {
                if (root == null) continue;
                foreach (var tr in root.GetComponentsInChildren<Transform>(true))
                {
                    if (tr == null) continue;
                    var go = tr.gameObject;
                    st.gameObjects++;
                    st.missingScripts += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
                    var comps = go.GetComponents<Component>();
                    for (int i = 0; i < comps.Length; i++)
                    {
                        var c = comps[i];
                        if (c == null) { st.nullComponentSlots++; continue; }
                        if (c is Transform) continue;
                        st.components++;
                        if (c is MonoBehaviour) st.monoBehaviours++;
                        if (c is Renderer) st.renderers++;
                    }
                    var mf = go.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh == null)
                    {
                        st.emptyMeshes++;
                        if (go.GetComponent<MeshRenderer>() != null) st.emptyMeshesWithRenderer++;
                    }
                }
            }
        }

        private static void ScanYaml(string abs, SceneStat st)
        {
            string text;
            try { text = File.ReadAllText(abs); }
            catch (Exception ex) { st.error = "yaml read failed: " + ex.GetType().Name; return; }

            st.yamlDocs = CountDocs(text);
            st.yamlGameObjects = ReDocGameObject.Matches(text).Count;
            st.yamlMonoBehaviours = ReDocMonoBehaviour.Matches(text).Count;

            foreach (Match m in ReScript.Matches(text))
            {
                string fid = m.Groups[1].Value;
                string guid = m.Groups[2].Value.ToLowerInvariant();
                if (fid == "0" || IsZeroGuid(guid))
                {
                    st.yamlNullScripts++;
                    continue;
                }
                string path = ResolveGuid(guid);
                if (string.IsNullOrEmpty(path))
                {
                    st.yamlUnresolvedScripts++;
                    st.unresolvedGuids.TryGetValue(guid, out int c);
                    st.unresolvedGuids[guid] = c + 1;
                }
                GuidUse.TryGetValue(guid, out int u);
                GuidUse[guid] = u + 1;
            }
        }

        private static int CountDocs(string text)
        {
            int count = 0, idx = 0;
            while (true)
            {
                idx = text.IndexOf("\n--- !u!", idx, StringComparison.Ordinal);
                if (idx < 0) break;
                count++;
                idx += 8;
            }
            return count + (text.StartsWith("--- !u!", StringComparison.Ordinal) ? 1 : 0);
        }

        private static bool IsZeroGuid(string g)
        {
            if (string.IsNullOrEmpty(g)) return true;
            for (int i = 0; i < g.Length; i++) if (g[i] != '0') return false;
            return true;
        }

        private static string ResolveGuid(string guid)
        {
            if (GuidPathCache.TryGetValue(guid, out string cached)) return cached;
            string p = AssetDatabase.GUIDToAssetPath(guid);
            GuidPathCache[guid] = p;
            return p;
        }

        private static void LoadAssemblyCSharpTypes()
        {
            try
            {
                var asm = AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => a.GetName().Name == "Assembly-CSharp");
                if (asm == null) { Debug.LogWarning("[BSSceneAudit] Assembly-CSharp not loaded"); return; }
                _assemblyCSharpPath = asm.Location;
                foreach (var t in asm.GetTypes()) AssemblyTypeNames.Add(t.Name);
                Debug.Log("[BSSceneAudit] Assembly-CSharp=" + _assemblyCSharpPath + " types=" + AssemblyTypeNames.Count);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[BSSceneAudit] Assembly-CSharp type scan failed: " + ex.GetType().Name + " " + Flatten(ex.Message));
            }
        }

        private static void LogSummary(List<SceneStat> results, TimeSpan elapsed)
        {
            var opened = results.Where(r => r.status == "opened").ToList();
            var failed = results.Where(r => r.status != "opened").ToList();
            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[BSSceneAudit] DONE scenes={0} opened={1} failed={2} gameObjects={3} components={4} renderers={5} monoBehaviours={6} missingScripts={7} emptyMeshes={8} emptyMeshesWithRenderer={9} elapsed={10:0.0}s",
                results.Count, opened.Count, failed.Count, opened.Sum(r => r.gameObjects), opened.Sum(r => r.components),
                opened.Sum(r => r.renderers), opened.Sum(r => r.monoBehaviours), opened.Sum(r => r.missingScripts),
                opened.Sum(r => r.emptyMeshes), opened.Sum(r => r.emptyMeshesWithRenderer), elapsed.TotalSeconds));
            foreach (var f in failed)
                Debug.Log("[BSSceneAudit] FAILED " + f.scenePath + " :: " + f.status + " :: " + f.error);
        }

        private static void WriteJson(string outPath, List<string> buildPaths, List<string> diskPaths,
            List<string> missingOnDisk, List<string> notInBuild, List<SceneStat> results, TimeSpan elapsed)
        {
            var sb = new StringBuilder();
            sb.Append("{\n");
            sb.Append("  \"stage\": \"E4/WS-4\",\n");
            sb.Append("  \"generated_utc\": ").Append(J(DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"))).Append(",\n");
            sb.Append("  \"unity\": ").Append(J(Application.unityVersion)).Append(",\n");
            sb.Append("  \"counts\": {\n");
            sb.Append("    \"buildEntries\": ").Append(buildPaths.Count).Append(",\n");
            sb.Append("    \"scenesOnDisk\": ").Append(diskPaths.Count).Append(",\n");
            sb.Append("    \"inBuildAndOnDisk\": ").Append(buildPaths.Count(p => diskPaths.Contains(p))).Append(",\n");
            sb.Append("    \"notInBuild\": ").Append(notInBuild.Count).Append(",\n");
            sb.Append("    \"missingOnDisk\": ").Append(missingOnDisk.Count).Append(",\n");
            sb.Append("    \"audited\": ").Append(results.Count).Append(",\n");
            sb.Append("    \"opened\": ").Append(results.Count(r => r.status == "opened")).Append(",\n");
            sb.Append("    \"failed\": ").Append(results.Count(r => r.status != "opened")).Append("\n");
            sb.Append("  },\n");

            var ok = results.Where(r => r.status == "opened").ToList();
            sb.Append("  \"totals\": {\n");
            sb.Append("    \"gameObjects\": ").Append(ok.Sum(r => r.gameObjects)).Append(",\n");
            sb.Append("    \"components\": ").Append(ok.Sum(r => r.components)).Append(",\n");
            sb.Append("    \"renderers\": ").Append(ok.Sum(r => r.renderers)).Append(",\n");
            sb.Append("    \"monoBehaviours\": ").Append(ok.Sum(r => r.monoBehaviours)).Append(",\n");
            sb.Append("    \"missingScripts\": ").Append(ok.Sum(r => r.missingScripts)).Append(",\n");
            sb.Append("    \"nullComponentSlots\": ").Append(ok.Sum(r => r.nullComponentSlots)).Append(",\n");
            sb.Append("    \"emptyMeshes\": ").Append(ok.Sum(r => r.emptyMeshes)).Append(",\n");
            sb.Append("    \"emptyMeshesWithRenderer\": ").Append(ok.Sum(r => r.emptyMeshesWithRenderer)).Append(",\n");
            sb.Append("    \"yamlGameObjects\": ").Append(ok.Sum(r => r.yamlGameObjects)).Append(",\n");
            sb.Append("    \"yamlMonoBehaviours\": ").Append(ok.Sum(r => r.yamlMonoBehaviours)).Append(",\n");
            sb.Append("    \"yamlNullScripts\": ").Append(ok.Sum(r => r.yamlNullScripts)).Append(",\n");
            sb.Append("    \"yamlUnresolvedScripts\": ").Append(ok.Sum(r => r.yamlUnresolvedScripts)).Append(",\n");
            sb.Append("    \"auditSeconds\": ").Append(N(elapsed.TotalSeconds)).Append("\n");
            sb.Append("  },\n");

            sb.Append("  \"notInBuild\": ").Append(JArr(notInBuild)).Append(",\n");
            sb.Append("  \"missingOnDisk\": ").Append(JArr(missingOnDisk)).Append(",\n");

            sb.Append("  \"scriptGuids\": [\n");
            var guids = GuidUse.OrderByDescending(kv => kv.Value).ToList();
            for (int i = 0; i < guids.Count; i++)
            {
                string g = guids[i].Key;
                string path = ResolveGuid(g);
                string cls = string.IsNullOrEmpty(path) ? "" : Path.GetFileNameWithoutExtension(path);
                string inAsm = cls.Length == 0 ? "n/a" : (AssemblyTypeNames.Contains(cls) ? "yes" : "no");
                sb.Append("    {\"guid\": ").Append(J(g))
                  .Append(", \"refs\": ").Append(guids[i].Value)
                  .Append(", \"assetPath\": ").Append(J(path))
                  .Append(", \"class\": ").Append(J(cls))
                  .Append(", \"inAssemblyCSharp\": ").Append(J(inAsm)).Append("}")
                  .Append(i == guids.Count - 1 ? "\n" : ",\n");
            }
            sb.Append("  ],\n");

            sb.Append("  \"scenes\": [\n");
            for (int i = 0; i < results.Count; i++)
            {
                var r = results[i];
                sb.Append("    {\"scenePath\": ").Append(J(r.scenePath))
                  .Append(", \"sceneName\": ").Append(J(r.sceneName))
                  .Append(", \"buildIndex\": ").Append(r.buildIndex)
                  .Append(", \"status\": ").Append(J(r.status))
                  .Append(", \"error\": ").Append(J(r.error))
                  .Append(", \"roots\": ").Append(r.roots)
                  .Append(", \"gameObjects\": ").Append(r.gameObjects)
                  .Append(", \"components\": ").Append(r.components)
                  .Append(", \"renderers\": ").Append(r.renderers)
                  .Append(", \"monoBehaviours\": ").Append(r.monoBehaviours)
                  .Append(", \"missingScripts\": ").Append(r.missingScripts)
                  .Append(", \"nullComponentSlots\": ").Append(r.nullComponentSlots)
                  .Append(", \"emptyMeshes\": ").Append(r.emptyMeshes)
                  .Append(", \"emptyMeshesWithRenderer\": ").Append(r.emptyMeshesWithRenderer)
                  .Append(", \"yamlDocs\": ").Append(r.yamlDocs)
                  .Append(", \"yamlGameObjects\": ").Append(r.yamlGameObjects)
                  .Append(", \"yamlMonoBehaviours\": ").Append(r.yamlMonoBehaviours)
                  .Append(", \"yamlNullScripts\": ").Append(r.yamlNullScripts)
                  .Append(", \"yamlUnresolvedScripts\": ").Append(r.yamlUnresolvedScripts)
                  .Append(", \"unresolvedGuids\": ").Append(JMap(r.unresolvedGuids))
                  .Append(", \"openSeconds\": ").Append(N(r.openSeconds))
                  .Append("}").Append(i == results.Count - 1 ? "\n" : ",\n");
            }
            sb.Append("  ]\n}\n");

            File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));
            Debug.Log("[BSSceneAudit] wrote " + outPath + " (" + sb.Length + " bytes)");
        }

        private static string JMap(Dictionary<string, int> map)
        {
            if (map == null || map.Count == 0) return "{}";
            return "{" + string.Join(", ", map.OrderByDescending(kv => kv.Value)
                .Select(kv => J(kv.Key) + ": " + kv.Value)) + "}";
        }

        private static string JArr(IEnumerable<string> items)
        {
            var list = items.ToList();
            if (list.Count == 0) return "[]";
            return "[" + string.Join(", ", list.Select(J)) + "]";
        }

        private static string N(double v) => v.ToString("0.###", CultureInfo.InvariantCulture);
        private static string J(string s) => s == null ? "null" : "\"" + Esc(s) + "\"";

        private static string Esc(string s)
        {
            var sb = new StringBuilder(s.Length + 8);
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 32) sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        else sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }

        private static string NormPath(string p)
        {
            if (string.IsNullOrEmpty(p)) return p;
            return p.Replace('\\', '/');
        }

        private static string Flatten(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Replace('\r', ' ').Replace('\n', ' ');
            return s.Length > 300 ? s.Substring(0, 300) : s;
        }
    }
}
