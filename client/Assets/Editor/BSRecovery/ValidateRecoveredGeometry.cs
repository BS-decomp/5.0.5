using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BSRecovery
{
    // Validates the sliced static-batch meshes against the manifests that
    // tools/build_geometry_manifests.py produced from the APK.  Read-only:
    // scenes are opened but never saved.
    //
    // Two things are checked separately:
    //   * the asset itself: it imports, and vertex/index/UV2 hashes match the
    //     manifest (i.e. the APK bytes);
    //   * the scene link: some objects carry a MonoBehaviour (the custom sprite
    //     component) that replaces MeshFilter.sharedMesh with a generated
    //     "<name>_Atlas" mesh as soon as the scene is opened.  For those the
    //     serialized reference is checked by tools/verify_static_batching.py;
    //     here they are counted, not treated as errors.
    public static class ValidateRecoveredGeometry
    {
        [Serializable]
        public class RendererRec
        {
            public int rendererId;
            public int filterId;
            public int transformId;
            public string objectName;
            public string meshGuid;
            public string meshAssetPath;
            public int vertexCount;
            public int subMeshCount;
            public int[] subsets;
            public int materialCount;
            public int lightmapIndex;
            public float[] lightmapScaleOffset;
            public string positionsHash;
            public string uv2Hash;
            public string[] indexHash;
            public string outputPath;
            public string outputName;
            public string outputGuid;
        }

        [Serializable]
        public class Manifest
        {
            public string scene;
            public string scenePath;
            public string token;
            public RendererRec[] renderers;
        }

        [Serializable]
        public class SceneResult
        {
            public string scene;
            public string path;
            public int assets;
            public int linked;
            public int scriptReplaced;
            public int nullMeshes;
            public int subsetRenderersLeft;
            public List<string> errors = new List<string>();
        }

        [Serializable]
        public class Totals
        {
            public int scenes;
            public int assets;
            public int linked;
            public int scriptReplaced;
            public int nullMeshes;
            public int errors;
        }

        [Serializable]
        public class Report
        {
            public string tool = "BSRecovery.ValidateRecoveredGeometry";
            public string finishedUtc;
            public string token;
            public Totals totals = new Totals();
            public List<SceneResult> scenes = new List<SceneResult>();
        }

        [MenuItem("BSRecovery/Validate Recovered Geometry")]
        public static void RunFromMenu()
        {
            Run();
        }

        static string Sha(byte[] b)
        {
            using (var h = SHA256.Create())
            {
                var d = h.ComputeHash(b);
                var sb = new StringBuilder(64);
                foreach (var x in d) sb.Append(x.ToString("x2"));
                return sb.ToString();
            }
        }

        static byte[] Positions(Vector3[] v)
        {
            var b = new byte[v.Length * 12];
            for (int i = 0; i < v.Length; i++)
            {
                Buffer.BlockCopy(BitConverter.GetBytes(v[i].x), 0, b, i * 12, 4);
                Buffer.BlockCopy(BitConverter.GetBytes(v[i].y), 0, b, i * 12 + 4, 4);
                Buffer.BlockCopy(BitConverter.GetBytes(v[i].z), 0, b, i * 12 + 8, 4);
            }
            return b;
        }

        static byte[] UVs(Vector2[] v)
        {
            var b = new byte[v.Length * 8];
            for (int i = 0; i < v.Length; i++)
            {
                Buffer.BlockCopy(BitConverter.GetBytes(v[i].x), 0, b, i * 8, 4);
                Buffer.BlockCopy(BitConverter.GetBytes(v[i].y), 0, b, i * 8 + 4, 4);
            }
            return b;
        }

        static byte[] IndexBytes(int[] v)
        {
            var b = new byte[v.Length * 2];
            for (int i = 0; i < v.Length; i++)
            {
                b[i * 2] = (byte)(v[i] & 0xff);
                b[i * 2 + 1] = (byte)((v[i] >> 8) & 0xff);
            }
            return b;
        }

        public static void Run()
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."));
            string manDir = Path.Combine(root, "tools", "geometry");
            string[] files = Directory.GetFiles(manDir, "*.json");
            Array.Sort(files, StringComparer.Ordinal);

            string only = Environment.GetEnvironmentVariable("E5_VALIDATE_SCENES");
            var filter = new HashSet<string>();
            if (!string.IsNullOrEmpty(only))
                foreach (var s in only.Split(',')) filter.Add(s.Trim());

            var report = new Report();
            string token = null;
            var totals = report.totals;

            foreach (var file in files)
            {
                string stem = Path.GetFileNameWithoutExtension(file);
                if (stem.StartsWith("_")) continue;
                if (filter.Count > 0 && !filter.Contains(stem)) continue;
                var man = JsonUtility.FromJson<Manifest>(File.ReadAllText(file));
                if (man == null || man.renderers == null || man.renderers.Length == 0)
                    continue;
                token = man.token;
                string scenePath = Path.Combine(root, "client", man.scenePath);
                var res = new SceneResult { scene = man.scene, path = man.scenePath };

                try
                {
                    EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
                }
                catch (Exception e)
                {
                    res.errors.Add("open failed: " + e.Message);
                    report.scenes.Add(res);
                    continue;
                }

                var linkedPaths = new HashSet<string>();
                var generatedNames = new HashSet<string>();
                int nulls = 0;
                foreach (var mf in UnityEngine.Object.FindObjectsOfType<MeshFilter>(true))
                {
                    if (mf.sharedMesh == null) { nulls++; continue; }
                    string ap = AssetDatabase.GetAssetPath(mf.sharedMesh);
                    if (string.IsNullOrEmpty(ap))
                    {
                        // generated by a scene script at load time
                        generatedNames.Add(mf.gameObject.name);
                        continue;
                    }
                    linkedPaths.Add(ap);
                }
                res.nullMeshes = nulls;
                totals.nullMeshes += nulls;

                int left = 0;
                foreach (var mr in UnityEngine.Object.FindObjectsOfType<MeshRenderer>(true))
                {
                    var so = new SerializedObject(mr);
                    var p = so.FindProperty("m_SubsetIndices");
                    if (p != null && p.isArray && p.arraySize > 0) left++;
                }
                res.subsetRenderersLeft = left;
                if (left > 0) res.errors.Add("renderers with non-empty m_SubsetIndices: " + left);

                foreach (var r in man.renderers)
                {
                    totals.assets++;
                    res.assets++;
                    string tag = r.outputName;

                    // 1. the asset itself must import and match the APK hashes
                    var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(r.outputPath);
                    if (mesh == null)
                    {
                        res.errors.Add(tag + ": asset did not import: " + r.outputPath);
                        continue;
                    }
                    if (mesh.vertexCount != r.vertexCount)
                        res.errors.Add(tag + ": vertexCount " + mesh.vertexCount + " != " + r.vertexCount);
                    if (mesh.subMeshCount != r.subMeshCount)
                        res.errors.Add(tag + ": subMeshCount " + mesh.subMeshCount + " != " + r.subMeshCount);
                    if (Sha(Positions(mesh.vertices)) != r.positionsHash)
                        res.errors.Add(tag + ": positions hash mismatch");
                    if (r.uv2Hash != null)
                    {
                        var uv2 = mesh.uv2;
                        if (uv2 == null || uv2.Length != mesh.vertexCount)
                            res.errors.Add(tag + ": uv2 missing");
                        else if (Sha(UVs(uv2)) != r.uv2Hash)
                            res.errors.Add(tag + ": uv2 hash mismatch");
                    }
                    if (r.indexHash != null && r.indexHash.Length == mesh.subMeshCount)
                    {
                        for (int i = 0; i < mesh.subMeshCount; i++)
                        {
                            if (Sha(IndexBytes(mesh.GetIndices(i))) != r.indexHash[i])
                            {
                                res.errors.Add(tag + ": index hash mismatch, submesh " + i);
                                break;
                            }
                        }
                    }
                    else
                    {
                        res.errors.Add(tag + ": manifest indexHash does not match submesh count");
                    }

                    // 2. the scene link; a script-generated replacement is expected
                    if (linkedPaths.Contains(r.outputPath))
                    {
                        totals.linked++;
                        res.linked++;
                    }
                    else if (generatedNames.Contains(r.objectName))
                    {
                        totals.scriptReplaced++;
                        res.scriptReplaced++;
                    }
                    else
                    {
                        res.errors.Add(tag + ": neither linked in scene nor replaced by a scene script");
                    }
                }

                totals.errors += res.errors.Count;
                report.scenes.Add(res);
                Debug.Log(string.Format(
                    "[E5Validate] {0}: assets={1} linked={2} scriptReplaced={3} nullMeshes={4} subsetLeft={5} errors={6}",
                    res.scene, res.assets, res.linked, res.scriptReplaced, res.nullMeshes,
                    res.subsetRenderersLeft, res.errors.Count));
            }

            report.token = token ?? "";
            report.finishedUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ");
            totals.scenes = report.scenes.Count;

            Directory.CreateDirectory(Path.Combine(root, "exports"));
            File.WriteAllText(Path.Combine(root, "exports", "unity-geometry-validation.json"),
                JsonUtility.ToJson(report, true));

            Debug.Log(string.Format(
                "[E5Validate] DONE scenes={0} assets={1} linked={2} scriptReplaced={3} nullMeshes={4} errors={5}",
                totals.scenes, totals.assets, totals.linked, totals.scriptReplaced,
                totals.nullMeshes, totals.errors));
            if (totals.errors > 0)
                EditorApplication.Exit(1);
        }
    }
}
