// The value the fragment shader actually samples from an imported lightmap.
//
// For each lightmap PNG the probe reads the same four texels twice:
//   cpu - Texture2D.GetPixel on the imported asset (post-import CPU data)
//   gpu - tex2Dlod(level 0) of the imported texture inside a fragment shader,
//         rendered to a 1x1 linear RenderTexture and read back
// and the Unity decoder of the same PNG file (ImageConversion.LoadImage) is
// recorded as `png`.  tools/sample_lightmaps.py samples the same texels with
// Pillow; tools/compare_lightmap_probe.py compares the three.
//
// Output: exports/lightmap-probe.json

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BSRecovery
{
    public static class LightmapProbe
    {
        public const string ReportRel = "exports/lightmap-probe.json";
        public static readonly int[] PX = { 1, 512, 1023, 700 };
        public static readonly int[] PY = { 1, 256, 1023, 300 };

        [Serializable]
        class ProbeTexture
        {
            public string path;
            public int width;
            public int height;
            public int[] gpu;   // 4 texels x 4 channels, straight RGBA
            public int[] cpu;
            public int[] png;
        }

        [Serializable]
        class ProbeReport
        {
            public string generated;
            public string colorSpace;
            public string graphicsDevice;
            public int[] pointsX;
            public int[] pointsY;
            public int textures;
            public ProbeTexture[] entries;
        }

        static string RepoRoot
        {
            get { return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..")); }
        }

        static int Byte255(float v)
        {
            return Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255);
        }

        static void Put(int[] dst, int texel, Color c)
        {
            int o = texel * 4;
            dst[o + 0] = Byte255(c.r);
            dst[o + 1] = Byte255(c.g);
            dst[o + 2] = Byte255(c.b);
            dst[o + 3] = Byte255(c.a);
        }

        public static void Run()
        {
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(
                "Assets/Editor/BSRecovery/LightmapProbe.shader");
            if (shader == null)
                throw new Exception("LightmapProbe.shader not found");
            var man = LightmapImport.Load();
            var mat = new Material(shader);
            var rt = RenderTexture.GetTemporary(1, 1, 0, RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.Linear);
            var readback = new Texture2D(1, 1, TextureFormat.RGBA32, false, true);
            var report = new ProbeReport
            {
                generated = "LightmapProbe.Run " + DateTime.UtcNow.ToString("o"),
                colorSpace = PlayerSettings.colorSpace.ToString(),
                graphicsDevice = SystemInfo.graphicsDeviceType.ToString(),
                pointsX = PX,
                pointsY = PY,
            };
            var entries = new List<ProbeTexture>();
            var seen = new HashSet<string>();
            foreach (var sc in man.scenes)
            {
                if (sc.lightmaps == null) continue;
                foreach (var lm in sc.lightmaps)
                {
                    if (lm.png == null || string.IsNullOrEmpty(lm.png.path)) continue;
                    if (!seen.Add(lm.png.path)) continue;
                    var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(lm.png.path);
                    if (tex == null)
                    {
                        Debug.LogError("[E8] probe: no texture at " + lm.png.path);
                        continue;
                    }
                    var rec = new ProbeTexture
                    {
                        path = lm.png.path,
                        width = tex.width,
                        height = tex.height,
                        gpu = new int[PX.Length * 4],
                        cpu = new int[PX.Length * 4],
                        png = new int[PX.Length * 4],
                    };
                    var pngBytes = File.ReadAllBytes(Path.GetFullPath(
                        Path.Combine(Application.dataPath, "..", lm.png.path)));
                    var pngTex = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
                    if (!ImageConversion.LoadImage(pngTex, pngBytes, false))
                    {
                        Debug.LogError("[E8] probe: PNG decode failed " + lm.png.path);
                        UnityEngine.Object.DestroyImmediate(pngTex);
                        continue;
                    }
                    mat.SetTexture("_MainTex", tex);
                    mat.SetFloat("_Size", tex.width);
                    for (int i = 0; i < PX.Length; i++)
                    {
                        int x = PX[i];
                        int y = tex.height - 1 - PY[i]; // PNG origin top-left
                        mat.SetVector("_Texel", new Vector4(x + 0.5f, y + 0.5f, 0, 0));
                        Graphics.Blit(null, rt, mat);
                        RenderTexture.active = rt;
                        readback.ReadPixels(new Rect(0, 0, 1, 1), 0, 0);
                        readback.Apply();
                        RenderTexture.active = null;
                        Put(rec.gpu, i, readback.GetPixel(0, 0));
                        Put(rec.cpu, i, tex.GetPixel(x, y));
                        Put(rec.png, i, pngTex.GetPixel(x, y));
                    }
                    UnityEngine.Object.DestroyImmediate(pngTex);
                    entries.Add(rec);
                }
            }
            report.textures = entries.Count;
            report.entries = entries.ToArray();
            EditorUtility.SetDirty(mat);
            UnityEngine.Object.DestroyImmediate(mat);
            RenderTexture.ReleaseTemporary(rt);
            UnityEngine.Object.DestroyImmediate(readback);

            string path = Path.Combine(RepoRoot, ReportRel);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
            Debug.Log("[E8] probe: " + report.textures + " lightmaps sampled at 4 texels, "
                + "colorSpace=" + report.colorSpace + " api=" + report.graphicsDevice);
        }
    }
}
