using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace BSRecovery
{
    /// <summary>
    /// Rebuilds the 5.0.5 Unity 4.7 static batches as ordinary per-renderer
    /// meshes. Source positions are in world/batch space; this tool converts
    /// them back to each Transform's local space before assigning the mesh.
    /// Source manifests and meshes remain the authority for subset contents.
    /// </summary>
    public static class StaticBatchGeometryRecovery505
    {
        const string BackupRoot = "backups/20261211-localspace";
        const string ManifestRoot = "tools/geometry";
        const string ReportPath = "exports/geometry-recovery-20261211.json";

        [Serializable]
        sealed class Manifest
        {
            public string scene;
            public string scenePath;
            public string token;
            public RendererRecord[] renderers;
        }

        [Serializable]
        sealed class RendererRecord
        {
            public int rendererId, filterId, transformId, gameObjectId;
            public string objectName, meshGuid, meshAssetPath;
            public int vertexCount, subMeshCount, materialCount, lightmapIndex, batchRootId;
            public int[] subsets;
            public float[] localPosition, localRotation, localScale, lightmapScaleOffset;
            public string positionsHash, uv2Hash;
            public string[] indexHash;
            public string outputPath, outputName, outputGuid;
        }

        [Serializable]
        sealed class SceneReport
        {
            public string scene, scenePath, status, message;
            public int renderers, vertices;
        }

        [Serializable]
        sealed class RunReport
        {
            public string tool = "BSRecovery.StaticBatchGeometryRecovery505";
            public string finishedUtc;
            public int scenes, renderers, vertices, errors;
            public List<SceneReport> results = new List<SceneReport>();
        }

        sealed class Pending
        {
            public RendererRecord record;
            public MeshFilter filter;
            public MeshRenderer renderer;
            public MeshAtlas atlas;
            public Transform transform;
            public Mesh target;
            public Vector3[] vertices, normals;
            public Vector4[] tangents;
            public Color32[] colors;
            public Vector2[] uv0, uv1, uv2, uv3;
            public Vector4[][] uvHigher;
            public int[][] triangles;
        }

        static string ProjectRoot
        {
            get
            {
                // This Unity project lives in repo/client; manifests, backups and
                // exports are siblings of client, so walk up from Assets twice.
                return Directory.GetParent(Directory.GetParent(Application.dataPath).FullName).FullName;
            }
        }
        static string Full(string path) { return Path.Combine(ProjectRoot, path); }
        static string ClientFile(string assetPath)
        {
            return Path.Combine(ProjectRoot, "client", assetPath.Replace('/', Path.DirectorySeparatorChar));
        }

        static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        static long LocalId(Object obj)
        {
            var serialized = new SerializedObject(obj);
            var mode = typeof(SerializedObject).GetProperty(
                "inspectorMode", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            Require(mode != null, "Unity does not expose serialized local IDs.");
            mode.SetValue(serialized, Enum.ToObject(mode.PropertyType, 1), null);
            var property = serialized.FindProperty("m_LocalIdentfierInFile");
            if (property == null) property = serialized.FindProperty("m_LocalIdentifierInFile");
            Require(property != null, "Cannot read local ID for " + obj.name);
            return property.longValue;
        }

        static Vector3 V3(float[] v)
        {
            Require(v != null && v.Length == 3, "Invalid three-component transform in manifest.");
            return new Vector3(v[0], v[1], v[2]);
        }

        static bool Close(float a, float b)
        {
            return Mathf.Abs(a - b) <= 1e-4f * Mathf.Max(1f, Mathf.Abs(a), Mathf.Abs(b));
        }

        static bool Close(Vector3 a, Vector3 b)
        {
            return Close(a.x, b.x) && Close(a.y, b.y) && Close(a.z, b.z);
        }

        static void CheckTransform(Transform tr, RendererRecord r)
        {
            Require(Close(tr.localPosition, V3(r.localPosition)),
                "Local position differs from APK manifest: " + r.objectName);
            Require(Close(tr.localScale, V3(r.localScale)),
                "Local scale differs from APK manifest: " + r.objectName);
            var q = r.localRotation;
            Require(q != null && q.Length == 4 &&
                    Quaternion.Angle(tr.localRotation, new Quaternion(q[0], q[1], q[2], q[3])) < 0.05f,
                "Local rotation differs from APK manifest: " + r.objectName);
        }

        static T Get<T>(Dictionary<long, Object> objects, int id) where T : Object
        {
            Object value;
            Require(objects.TryGetValue(id, out value) && value is T,
                "Missing or wrong component ID " + id + " (" + typeof(T).Name + ").");
            return (T)value;
        }

        static Dictionary<long, Object> IndexScene(UnityEngine.SceneManagement.Scene scene,
            Manifest manifest)
        {
            var wanted = new HashSet<long>();
            foreach (var r in manifest.renderers)
            {
                wanted.Add(r.rendererId);
                wanted.Add(r.filterId);
                wanted.Add(r.transformId);
            }
            var objects = new Dictionary<long, Object>();
            foreach (GameObject root in scene.GetRootGameObjects())
            foreach (Transform tr in root.GetComponentsInChildren<Transform>(true))
            {
                Add(objects, wanted, tr);
                var filter = tr.GetComponent<MeshFilter>();
                var renderer = tr.GetComponent<MeshRenderer>();
                if (filter != null) Add(objects, wanted, filter);
                if (renderer != null) Add(objects, wanted, renderer);
            }
            return objects;
        }

        static void Add(Dictionary<long, Object> objects, HashSet<long> wanted, Object obj)
        {
            long id = LocalId(obj);
            if (!wanted.Contains(id)) return;
            Require(id != 0 && !objects.ContainsKey(id), "Invalid or duplicate local ID: " + obj.name);
            objects.Add(id, obj);
        }

        static void ValidateIdentity(Dictionary<long, Object> objects, RendererRecord r,
            out MeshRenderer renderer, out MeshFilter filter, out Transform tr)
        {
            renderer = Get<MeshRenderer>(objects, r.rendererId);
            filter = Get<MeshFilter>(objects, r.filterId);
            tr = Get<Transform>(objects, r.transformId);
            Require(renderer.gameObject == filter.gameObject && tr.gameObject == renderer.gameObject,
                "MeshFilter, MeshRenderer and Transform are not on the same GameObject: " + r.objectName);
            Require(tr.gameObject.GetInstanceID() != 0 && tr.name == r.objectName,
                "Object name differs from manifest for local ID " + r.transformId);
            Require(LocalId(tr.gameObject) == r.gameObjectId,
                "GameObject local ID differs from manifest: " + r.objectName);
            CheckTransform(tr, r);
            Require(r.batchRootId == 0,
                "Non-world static batch root needs a separate coordinate conversion: " + r.objectName);
        }

        static string Sha(byte[] data)
        {
            using (var hash = SHA256.Create())
            {
                var bytes = hash.ComputeHash(data);
                var result = new StringBuilder(bytes.Length * 2);
                foreach (byte value in bytes) result.Append(value.ToString("x2"));
                return result.ToString();
            }
        }

        static byte[] FloatBytes(Vector3[] values)
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                foreach (var v in values) { writer.Write(v.x); writer.Write(v.y); writer.Write(v.z); }
                writer.Flush();
                return stream.ToArray();
            }
        }

        static byte[] FloatBytes(Vector2[] values)
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                foreach (var v in values) { writer.Write(v.x); writer.Write(v.y); }
                writer.Flush();
                return stream.ToArray();
            }
        }

        static byte[] IndexBytes(int[] indices, int firstVertex, bool wide)
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream))
            {
                foreach (int index in indices)
                {
                    int local = index - firstVertex;
                    Require(local >= 0, "Index precedes submesh firstVertex.");
                    if (wide) writer.Write((uint)local);
                    else
                    {
                        Require(local <= UInt16.MaxValue, "Index does not fit the source 16-bit format.");
                        writer.Write((ushort)local);
                    }
                }
                writer.Flush();
                return stream.ToArray();
            }
        }

        static T[] Select<T>(T[] source, List<int> indices, int sourceCount, string label)
        {
            if (source.Length == 0) return new T[0];
            Require(source.Length == sourceCount, "Unexpected " + label + " array length.");
            var output = new T[indices.Count];
            for (int i = 0; i < indices.Count; i++) output[i] = source[indices[i]];
            return output;
        }

        static Vector4[][] ReadHigherUV(Mesh mesh, List<int> used)
        {
            var result = new Vector4[4][];
            for (int channel = 4; channel < 8; channel++)
            {
                var source = new List<Vector4>();
                mesh.GetUVs(channel, source);
                if (source.Count == 0) { result[channel - 4] = new Vector4[0]; continue; }
                Require(source.Count == mesh.vertexCount, "Unexpected UV channel length: " + channel);
                var output = new Vector4[used.Count];
                for (int i = 0; i < used.Count; i++) output[i] = source[used[i]];
                result[channel - 4] = output;
            }
            return result;
        }

        static Pending BuildPending(RendererRecord r, MeshFilter filter,
            MeshRenderer renderer, Transform tr)
        {
            string sourcePath = AssetDatabase.GUIDToAssetPath(r.meshGuid);
            Require(!String.IsNullOrEmpty(sourcePath), "Combined source mesh GUID is missing: " + r.meshGuid);
            if (!String.IsNullOrEmpty(r.meshAssetPath))
                Require(sourcePath == r.meshAssetPath,
                    "Manifest path/GUID mismatch for source mesh " + r.meshGuid + ": " + sourcePath);
            var source = AssetDatabase.LoadAssetAtPath<Mesh>(sourcePath);
            Require(source != null, "Cannot load combined mesh: " + sourcePath);
            Require(r.subsets != null && r.subsets.Length > 0 &&
                    r.indexHash != null && r.indexHash.Length == r.subsets.Length,
                "Invalid subset/index manifest for " + r.objectName);
            Require(renderer.sharedMaterials.Length == r.materialCount,
                "Material count differs from APK for " + r.objectName);
            Require(source.blendShapeCount == 0 && source.bindposes.Length == 0,
                "Skinned or blendshape source is not a static mesh: " + r.objectName);

            var sourceVertices = source.vertices;
            var sourceNormals = source.normals;
            var sourceTangents = source.tangents;
            var sourceColors = source.colors32;
            var sourceUv0 = source.uv;
            var sourceUv1 = source.uv2;
            var sourceUv2 = source.uv3;
            var sourceUv3 = source.uv4;
            var used = new List<int>();
            var triangles = new int[r.subsets.Length][];
            var rawIndices = new List<byte[]>();
            bool wide = source.indexFormat == IndexFormat.UInt32;
            var posParts = new List<Vector3>();
            var uv1Parts = new List<Vector2>();

            for (int i = 0; i < r.subsets.Length; i++)
            {
                int subset = r.subsets[i];
                Require(subset >= 0 && subset < source.subMeshCount,
                    "Subset index out of range for " + r.objectName + ": " + subset);
                var descriptor = source.GetSubMesh(subset);
                Require(descriptor.topology == MeshTopology.Triangles,
                    "Non-triangle subset is unsupported: " + r.objectName);
                Require(descriptor.firstVertex >= 0 && descriptor.vertexCount > 0 &&
                        descriptor.firstVertex + descriptor.vertexCount <= source.vertexCount,
                    "Invalid vertex range for " + r.objectName + ", subset " + subset);

                int outputBase = used.Count;
                for (int v = 0; v < descriptor.vertexCount; v++)
                {
                    int sourceIndex = descriptor.firstVertex + v;
                    used.Add(sourceIndex);
                    posParts.Add(sourceVertices[sourceIndex]);
                    if (sourceUv1.Length > 0) uv1Parts.Add(sourceUv1[sourceIndex]);
                }

                int[] input = source.GetIndices(subset, true);
                var outputIndices = new int[input.Length];
                for (int j = 0; j < input.Length; j++)
                {
                    int local = input[j] - descriptor.firstVertex;
                    Require(local >= 0 && local < descriptor.vertexCount,
                        "Index outside source subset for " + r.objectName + ", subset " + subset);
                    outputIndices[j] = outputBase + local;
                }
                triangles[i] = outputIndices;
                rawIndices.Add(IndexBytes(input, descriptor.firstVertex, wide));
                Require(Sha(rawIndices[i]) == r.indexHash[i],
                    "Source triangle hash differs from APK for " + r.objectName + ", subset " + subset);
            }

            Require(used.Count == r.vertexCount,
                "Vertex count differs from manifest for " + r.objectName +
                " (got " + used.Count + ", expected " + r.vertexCount + ")");
            Require(Sha(FloatBytes(posParts.ToArray())) == r.positionsHash,
                "Source position hash differs from APK for " + r.objectName);
            if (!String.IsNullOrEmpty(r.uv2Hash))
                Require(sourceUv1.Length == source.vertexCount &&
                        Sha(FloatBytes(uv1Parts.ToArray())) == r.uv2Hash,
                    "Source UV2 hash differs from APK for " + r.objectName);

            string outputPath = r.outputPath.Replace('\\', '/');
            Require(!String.IsNullOrEmpty(outputPath) &&
                    AssetDatabase.AssetPathToGUID(outputPath) == r.outputGuid,
                "Recovered mesh asset is absent or has the wrong GUID: " + outputPath);
            var target = AssetDatabase.LoadAssetAtPath<Mesh>(outputPath);
            Require(target != null, "Cannot load recovered mesh asset: " + outputPath);

            var toLocal = tr.worldToLocalMatrix;
            Require(!Single.IsNaN(toLocal.determinant) && !Single.IsInfinity(toLocal.determinant) &&
                    Mathf.Abs(toLocal.determinant) > 1e-10f,
                "Singular world transform: " + r.objectName);
            var vertices = Select(sourceVertices, used, source.vertexCount, "vertices");
            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 world = vertices[i];
                vertices[i] = toLocal.MultiplyPoint3x4(world);
                Vector3 roundtrip = tr.localToWorldMatrix.MultiplyPoint3x4(vertices[i]);
                Require(!Single.IsNaN(vertices[i].x) && !Single.IsInfinity(vertices[i].x) &&
                        (roundtrip - world).sqrMagnitude < 0.0001f,
                    "World/local roundtrip failed: " + r.objectName);
            }

            var normals = Select(sourceNormals, used, source.vertexCount, "normals");
            var normalMatrix = toLocal.inverse.transpose;
            for (int i = 0; i < normals.Length; i++)
                normals[i] = normalMatrix.MultiplyVector(normals[i]).normalized;
            var tangents = Select(sourceTangents, used, source.vertexCount, "tangents");
            float determinantSign = toLocal.determinant < 0 ? -1f : 1f;
            for (int i = 0; i < tangents.Length; i++)
            {
                Vector3 xyz = toLocal.MultiplyVector(
                    new Vector3(tangents[i].x, tangents[i].y, tangents[i].z)).normalized;
                tangents[i] = new Vector4(xyz.x, xyz.y, xyz.z, tangents[i].w * determinantSign);
            }

            return new Pending
            {
                record = r, filter = filter, renderer = renderer,
                atlas = filter.GetComponent<MeshAtlas>(), transform = tr,
                target = target, vertices = vertices, normals = normals, tangents = tangents,
                colors = Select(sourceColors, used, source.vertexCount, "colors"),
                uv0 = Select(sourceUv0, used, source.vertexCount, "UV0"),
                uv1 = Select(sourceUv1, used, source.vertexCount, "UV2"),
                uv2 = Select(sourceUv2, used, source.vertexCount, "UV3"),
                uv3 = Select(sourceUv3, used, source.vertexCount, "UV4"),
                uvHigher = ReadHigherUV(source, used), triangles = triangles
            };
        }

        static void ClearBatchFields(MeshRenderer renderer)
        {
            var serialized = new SerializedObject(renderer);
            var batch = serialized.FindProperty("m_StaticBatchInfo");
            if (batch != null)
            {
                var first = batch.FindPropertyRelative("firstSubMesh");
                var count = batch.FindPropertyRelative("subMeshCount");
                Require(first != null && count != null, "Unknown Unity static-batch metadata layout.");
                first.intValue = 0;
                count.intValue = 0;
            }
            var subsets = serialized.FindProperty("m_SubsetIndices");
            if (subsets != null && subsets.isArray) subsets.ClearArray();
            var root = serialized.FindProperty("m_StaticBatchRoot");
            if (root != null) root.objectReferenceValue = null;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        static void ValidateBatchFields(MeshRenderer renderer)
        {
            var serialized = new SerializedObject(renderer);
            var batch = serialized.FindProperty("m_StaticBatchInfo");
            if (batch != null)
            {
                var first = batch.FindPropertyRelative("firstSubMesh");
                var count = batch.FindPropertyRelative("subMeshCount");
                Require(first != null && count != null && first.intValue == 0 && count.intValue == 0,
                    "Static batch range remains on " + renderer.name);
            }
            var subsets = serialized.FindProperty("m_SubsetIndices");
            Require(subsets == null || !subsets.isArray || subsets.arraySize == 0,
                "Legacy static subset indices remain on " + renderer.name);
            var root = serialized.FindProperty("m_StaticBatchRoot");
            Require(root == null || root.objectReferenceValue == null,
                "Static batch root remains on " + renderer.name);
        }

        static void ValidateRecoveredMesh(Pending p)
        {
            var mesh = p.target;
            var r = p.record;
            Require(mesh != null && mesh.name == r.outputName,
                "Recovered mesh name differs from its manifest asset: " + r.objectName);
            Require(mesh.vertexCount == r.vertexCount && mesh.subMeshCount == r.subMeshCount,
                "Recovered mesh layout differs from APK manifest: " + r.objectName);
            var atlas = p.filter.GetComponent<MeshAtlas>();
            bool linked = p.filter.sharedMesh == mesh || (atlas != null && atlas.originalMesh == mesh);
            Require(linked,
                "Scene does not reference its recovered mesh asset: " + r.objectName);

            var actualVertices = mesh.vertices;
            Require(actualVertices.Length == p.vertices.Length, "Recovered vertex array length changed.");
            for (int i = 0; i < actualVertices.Length; i++)
                Require((actualVertices[i] - p.vertices[i]).sqrMagnitude < 1e-8f,
                    "Recovered local vertex differs from inverse-transform result: " + r.objectName);

            if (!String.IsNullOrEmpty(r.uv2Hash))
                Require(Sha(FloatBytes(mesh.uv2)) == r.uv2Hash,
                    "Recovered UV2 differs from APK atlas data: " + r.objectName);
            for (int i = 0; i < mesh.subMeshCount; i++)
            {
                int[] actual = mesh.GetIndices(i, true);
                int[] expected = p.triangles[i];
                Require(actual.Length == expected.Length, "Recovered triangle count changed: " + r.objectName);
                for (int j = 0; j < actual.Length; j++)
                    Require(actual[j] == expected[j], "Recovered triangle order changed: " + r.objectName);
            }
            ValidateBatchFields(p.renderer);
        }

        static void WriteMesh(Pending p)
        {
            Mesh mesh = p.target;
            mesh.Clear(false);
            mesh.name = p.record.outputName;
            mesh.indexFormat = p.vertices.Length > UInt16.MaxValue ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.vertices = p.vertices;
            if (p.normals.Length > 0) mesh.normals = p.normals;
            if (p.tangents.Length > 0) mesh.tangents = p.tangents;
            if (p.colors.Length > 0) mesh.colors32 = p.colors;
            if (p.uv0.Length > 0) mesh.uv = p.uv0;
            if (p.uv1.Length > 0) mesh.uv2 = p.uv1;
            if (p.uv2.Length > 0) mesh.uv3 = p.uv2;
            if (p.uv3.Length > 0) mesh.uv4 = p.uv3;
            for (int channel = 4; channel < 8; channel++)
                if (p.uvHigher[channel - 4].Length > 0)
                    mesh.SetUVs(channel, new List<Vector4>(p.uvHigher[channel - 4]));
            mesh.subMeshCount = p.triangles.Length;
            for (int i = 0; i < p.triangles.Length; i++)
                mesh.SetIndices(p.triangles[i], MeshTopology.Triangles, i, false);
            mesh.RecalculateBounds();
            EditorUtility.SetDirty(mesh);
        }

        static void BackupFile(string source, string backup)
        {
            if (!File.Exists(source) || File.Exists(backup)) return;
            Directory.CreateDirectory(Path.GetDirectoryName(backup));
            File.Copy(source, backup, false);
        }

        static string BackupPath(string projectRelative)
        {
            return Path.Combine(Full(BackupRoot), projectRelative.Replace('/', Path.DirectorySeparatorChar));
        }

        static bool AlreadyRecovered(Manifest manifest, Dictionary<long, Object> objects)
        {
            int count = 0;
            foreach (var r in manifest.renderers)
            {
                MeshRenderer renderer; MeshFilter filter; Transform tr;
                ValidateIdentity(objects, r, out renderer, out filter, out tr);
                var target = AssetDatabase.LoadAssetAtPath<Mesh>(r.outputPath.Replace('\\', '/'));
                var atlas = filter.GetComponent<MeshAtlas>();
                bool linked = filter.sharedMesh == target || (atlas != null && atlas.originalMesh == target);
                bool recovered = target != null && target.name == r.outputName && linked;
                if (recovered) count++;
                else Debug.LogWarning("[BS505 Geometry] recovery link check failed for " + r.objectName +
                    " (renderer " + r.rendererId + "): target=" + (target == null ? "<null>" : target.name) +
                    " targetPath=" + AssetDatabase.GetAssetPath(target) +
                    " filter=" + (filter.sharedMesh == null ? "<null>" : filter.sharedMesh.name) +
                    " filterPath=" + AssetDatabase.GetAssetPath(filter.sharedMesh) +
                    " atlas=" + (atlas == null ? "<none>" : atlas.name) +
                    " atlasOriginal=" + (atlas == null || atlas.originalMesh == null ? "<null>" : atlas.originalMesh.name) +
                    " expectedGuid=" + r.outputGuid);
            }
            return count == manifest.renderers.Length;
        }

        static SceneReport RecoverOne(string manifestFile, bool apply)
        {
            var manifest = JsonUtility.FromJson<Manifest>(File.ReadAllText(manifestFile));
            Require(manifest != null && manifest.renderers != null && manifest.renderers.Length > 0,
                "Invalid geometry manifest: " + manifestFile);
            string scenePath = manifest.scenePath.Replace('\\', '/');
            Require(File.Exists(ClientFile(scenePath)), "Scene path does not exist: " + scenePath);
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            var objects = IndexScene(scene, manifest);
            bool alreadyRecovered = AlreadyRecovered(manifest, objects);
            if (alreadyRecovered && apply)
                return new SceneReport { scene = manifest.scene, scenePath = scenePath,
                    status = "skipped", message = "already recovered", renderers = manifest.renderers.Length };

            var pending = new List<Pending>(manifest.renderers.Length);
            foreach (var r in manifest.renderers)
            {
                MeshRenderer renderer; MeshFilter filter; Transform tr;
                ValidateIdentity(objects, r, out renderer, out filter, out tr);
                var item = BuildPending(r, filter, renderer, tr);
                if (alreadyRecovered) ValidateRecoveredMesh(item);
                pending.Add(item);
            }
            int vertexTotal = 0;
            foreach (var p in pending) vertexTotal += p.vertices.Length;
            if (!apply)
                return new SceneReport { scene = manifest.scene, scenePath = scenePath,
                    status = "validated", message = "source hashes and local-space conversion validated",
                    renderers = pending.Count, vertices = vertexTotal };

            string sceneFile = ClientFile(scenePath);
            BackupFile(sceneFile, BackupPath(scenePath));
            BackupFile(sceneFile + ".meta", BackupPath(scenePath + ".meta"));
            foreach (var p in pending)
            {
                string output = p.record.outputPath.Replace('/', Path.DirectorySeparatorChar);
                BackupFile(ClientFile(output), BackupPath(output));
                BackupFile(ClientFile(output + ".meta"), BackupPath(output + ".meta"));
            }

            try
            {
                foreach (var p in pending) WriteMesh(p);
                AssetDatabase.SaveAssets();
                foreach (var p in pending)
                {
                    ClearBatchFields(p.renderer);
                    if (p.atlas != null)
                    {
                        // MeshAtlas runs in edit mode and can replace sharedMesh
                        // with an in-memory *_Atlas clone. Make its persistent
                        // source point at the corrected asset, then leave that
                        // asset in the scene file; OnEnable rebuilds the clone.
                        p.atlas.DisableMesh();
                        p.atlas.originalMesh = p.target;
                        EditorUtility.SetDirty(p.atlas);
                    }
                    p.filter.sharedMesh = p.target;
                    if (p.record.lightmapIndex < 255)
                        p.renderer.lightmapScaleOffset = new Vector4(1, 1, 0, 0);
                    EditorUtility.SetDirty(p.filter);
                    EditorUtility.SetDirty(p.renderer);
                }
                EditorSceneManager.MarkSceneDirty(scene);
                Require(EditorSceneManager.SaveScene(scene), "Could not save scene " + scenePath);
            }
            catch
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                File.Copy(BackupPath(scenePath), sceneFile, true);
                foreach (var p in pending)
                {
                    string output = p.record.outputPath.Replace('/', Path.DirectorySeparatorChar);
                    File.Copy(BackupPath(output), ClientFile(output), true);
                }
                AssetDatabase.Refresh();
                AssetDatabase.ImportAsset(scenePath, ImportAssetOptions.ForceUpdate);
                throw;
            }

            return new SceneReport { scene = manifest.scene, scenePath = scenePath,
                status = "recovered", message = "local-space geometry restored",
                renderers = pending.Count, vertices = vertexTotal };
        }

        static void Run(bool apply)
        {
            Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Stop Play mode first.");
            string root = Full(ManifestRoot);
            var files = Directory.GetFiles(root, "level*.json");
            Array.Sort(files, StringComparer.Ordinal);
            string only = Environment.GetEnvironmentVariable("BS_GEOMETRY_SCENE");
            if (!String.IsNullOrEmpty(only))
                files = Array.FindAll(files, f => Path.GetFileNameWithoutExtension(f) == only);
            Require(files.Length > 0, "No matching scene geometry manifests found.");

            var report = new RunReport();
            foreach (string file in files)
            {
                try
                {
                    var result = RecoverOne(file, apply);
                    report.results.Add(result);
                    report.scenes++;
                    report.renderers += result.renderers;
                    report.vertices += result.vertices;
                    Debug.Log("[BS505 Geometry] " + result.status + " " + result.scene +
                        " renderers=" + result.renderers + " vertices=" + result.vertices);
                }
                catch (Exception ex)
                {
                    report.errors++;
                    report.results.Add(new SceneReport { scene = Path.GetFileNameWithoutExtension(file),
                        status = "failed", message = ex.ToString() });
                    Debug.LogException(ex);
                    if (!String.IsNullOrEmpty(only)) break;
                }
            }
            report.finishedUtc = DateTime.UtcNow.ToString("o");
            string reportFull = Full(ReportPath);
            Directory.CreateDirectory(Path.GetDirectoryName(reportFull));
            File.WriteAllText(reportFull, JsonUtility.ToJson(report, true));
            AssetDatabase.Refresh();
            Require(report.errors == 0, "Geometry recovery had " + report.errors +
                " errors. See " + ReportPath);
        }

        [MenuItem("Tools/BS Recovery/Static Batch Geometry/Validate All Maps")]
        public static void ValidateAll() { Run(false); }

        [MenuItem("Tools/BS Recovery/Static Batch Geometry/Recover All Maps")]
        public static void RecoverAll() { Run(true); }

        // Unity -executeMethod entry points; set BS_GEOMETRY_SCENE=level15 for a pilot.
        public static void ValidateAllHeadless() { Run(false); }
        public static void RecoverAllHeadless() { Run(true); }
    }
}
