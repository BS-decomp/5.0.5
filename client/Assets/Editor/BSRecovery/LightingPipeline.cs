// E8 orchestration: Android graphics API, shader compilation, the full pass.
//
//   BSRecovery.LightingPipeline.Audit    - read-only: verify bindings/import,
//                                          probe the GPU decode, compile shaders
//   BSRecovery.LightingPipeline.ApplyAll - Audit plus import settings, binding
//                                          and API change (writes scenes/metas)
//   BSRecovery.LightingPipeline.Shaders  - compile every material pass only
//
// The Android graphics API is set through PlayerSettings (not by editing the
// YAML), then read back from PlayerSettings and from ProjectSettings.asset.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace BSRecovery
{
    public static class LightingPipeline
    {
        public const string ReportRel = "exports/e8-pipeline.json";

        [Serializable]
        public class ApiReport
        {
            public string buildTarget;
            public string[] apis;
            public bool useDefault;
            public bool vulkanPresent;
            public bool gles3Only;
        }

        [Serializable]
        public class ShaderReport
        {
            public int shaders;
            public int materials;
            public int passesCompiled;
            public int shadersWithErrors;
            public string[] errors;
        }

        [Serializable]
        public class PipelineReport
        {
            public string generated;
            public string unityVersion;
            public string colorSpace;
            public string graphicsDevice;
            public ApiReport api;
            public ShaderReport shaders;
            public bool ok;
        }

        static string RepoRoot
        {
            get { return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..")); }
        }

        public static void ApplyGraphicsApi()
        {
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,
                new[] { GraphicsDeviceType.OpenGLES3 });
            AssetDatabase.SaveAssets();
            var apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
            Debug.Log("[E8] Android graphics API = " + string.Join(",", Array.ConvertAll(
                apis, a => a.ToString())) + " useDefault="
                + PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.Android));
        }

        static ApiReport ReadApi()
        {
            var apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.Android);
            bool vulkan = false, gles3 = false, only = apis.Length == 1;
            foreach (var a in apis)
            {
                if (a == GraphicsDeviceType.Vulkan) vulkan = true;
                if (a == GraphicsDeviceType.OpenGLES3) gles3 = true;
            }
            return new ApiReport
            {
                buildTarget = EditorUserBuildSettings.activeBuildTarget.ToString(),
                apis = Array.ConvertAll(apis, a => a.ToString()),
                useDefault = PlayerSettings.GetUseDefaultGraphicsAPIs(BuildTarget.Android),
                vulkanPresent = vulkan,
                gles3Only = only && gles3,
            };
        }

        public static ShaderReport CompileShaders()
        {
            var byShader = new Dictionary<Shader, List<Material>>();
            int materials = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null || mat.shader == null) continue;
                materials++;
                List<Material> list;
                if (!byShader.TryGetValue(mat.shader, out list))
                    byShader[mat.shader] = list = new List<Material>();
                list.Add(mat);
            }
            var shaderPaths = AssetDatabase.FindAssets("t:Shader", new[] { "Assets" });
            var shaders = new HashSet<Shader>();
            foreach (var guid in shaderPaths)
            {
                var sh = AssetDatabase.LoadAssetAtPath<Shader>(AssetDatabase.GUIDToAssetPath(guid));
                if (sh != null) shaders.Add(sh);
            }
            foreach (var sh in byShader.Keys) shaders.Add(sh);

            var errors = new List<string>();
            int passes = 0;
            foreach (var sh in shaders)
            {
                List<Material> list;
                Material temp = null;
                if (!byShader.TryGetValue(sh, out list))
                {
                    temp = new Material(sh);
                    list = new List<Material> { temp };
                }
                foreach (var mat in list)
                {
                    try
                    {
                        for (int p = 0; p < mat.passCount; p++)
                        {
                            ShaderUtil.CompilePass(mat, p, true);
                            passes++;
                        }
                    }
                    catch (Exception exc)
                    {
                        errors.Add(sh.name + ": CompilePass " + exc.Message);
                    }
                }
                if (temp != null) UnityEngine.Object.DestroyImmediate(temp);
                if (ShaderUtil.ShaderHasError(sh))
                    errors.Add(sh.name + ": ShaderHasError");
            }
            var rec = new ShaderReport
            {
                shaders = shaders.Count,
                materials = materials,
                passesCompiled = passes,
                shadersWithErrors = errors.Count,
                errors = errors.ToArray(),
            };
            Debug.Log(string.Format(
                "[E8] shaders: {0} shaders, {1} materials, {2} passes, errors={3}",
                rec.shaders, rec.materials, rec.passesCompiled, rec.shadersWithErrors));
            foreach (var e in errors) Debug.LogError("[E8] shader error: " + e);
            return rec;
        }

        static void WriteReport(ApiReport api, ShaderReport shaders, bool ok)
        {
            var report = new PipelineReport
            {
                generated = "LightingPipeline " + DateTime.UtcNow.ToString("o"),
                unityVersion = Application.unityVersion,
                colorSpace = PlayerSettings.colorSpace.ToString(),
                graphicsDevice = SystemInfo.graphicsDeviceType.ToString(),
                api = api,
                shaders = shaders,
                ok = ok,
            };
            string path = Path.Combine(RepoRoot, ReportRel);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
        }

        public static void Shaders()
        {
            var api = ReadApi();
            var shaders = CompileShaders();
            WriteReport(api, shaders, shaders.shadersWithErrors == 0);
            EditorApplication.Exit(shaders.shadersWithErrors == 0 ? 0 : 1);
        }

        public static void Audit()
        {
            var api = ReadApi();
            BindLightmaps.Verify();
            LightmapImport.Verify();
            LightmapProbe.Run();
            var shaders = CompileShaders();
            bool ok = api.gles3Only && !api.vulkanPresent && shaders.shadersWithErrors == 0;
            WriteReport(api, shaders, ok);
            EditorApplication.Exit(ok ? 0 : 1);
        }

        public static void ApplyAll()
        {
            ApplyGraphicsApi();
            LightmapImport.Apply();
            BindLightmaps.Apply();
            var api = ReadApi();
            BindLightmaps.Verify();
            LightmapImport.Verify();
            LightmapProbe.Run();
            var shaders = CompileShaders();
            bool ok = api.gles3Only && !api.vulkanPresent && shaders.shadersWithErrors == 0;
            WriteReport(api, shaders, ok);
            Debug.Log("[E8] ApplyAll ok=" + ok);
            EditorApplication.Exit(ok ? 0 : 1);
        }
    }
}
