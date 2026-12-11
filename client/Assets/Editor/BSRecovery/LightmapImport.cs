// Import settings for the 69 baked lightmap PNGs, from APK evidence.
//
// APK facts (decoded from recovered/5.0.5/assets/bin/Data):
//   Texture2D "LightmapFar-0": 1024x1024, TextureFormat.RGB24 (3, 8 bit per
//   channel), mipmaps present (11 levels, completeImageSize 4,194,303),
//   readable, m_IsReadable=1.  No alpha.
//   Every scene's LightmapSettings.m_BakedColorSpace is 0 (Gamma), so the
//   stored bytes are gamma-encoded sRGB values and must reach the shader
//   unchanged: uncompressed, sRGB on, no platform override, no POT rescale.
//
// Apply/Verify write nothing outside the project's .meta files and the
// exports/ report.  RevertMeta restores the .meta copies taken by Apply.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace BSRecovery
{
    public static class LightmapImport
    {
        public const string BackupRel = "backups/e8-lightmaps/texture-metas";
        public const string ReportRel = "exports/lightmap-import.json";

        [Serializable]
        public class Manifest
        {
            public SceneEntry[] scenes;
        }

        [Serializable]
        public class SceneEntry
        {
            public string level;
            public string scenePath;
            public LightmapEntry[] lightmaps;
        }

        [Serializable]
        public class LightmapEntry
        {
            public int slot;
            public string name;
            public int width;
            public int height;
            public bool mips;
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
        class TextureCheck
        {
            public string path;
            public int width;
            public int height;
            public string textureType;
            public bool sRGB;
            public bool mipmaps;
            public string compression;
            public int maxTextureSize;
            public string wrapMode;
            public string filterMode;
            public bool readable;
            public string result;
        }

        [Serializable]
        class ImportReport
        {
            public string generated;
            public string colorSpace;
            public int textures;
            public int failures;
            public bool ok;
            public TextureCheck[] checks;
        }

        static string RepoRoot
        {
            get { return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..")); }
        }

        public static Manifest Load()
        {
            string path = Path.Combine(RepoRoot, BindLightmaps.ManifestRel);
            var man = JsonUtility.FromJson<Manifest>(File.ReadAllText(path));
            if (man == null || man.scenes == null)
                throw new Exception("lightmap manifest missing: " + path);
            return man;
        }

        static IEnumerable<LightmapEntry> UniqueLightmaps(Manifest man)
        {
            var seen = new HashSet<string>();
            foreach (var sc in man.scenes)
            {
                if (sc.lightmaps == null) continue;
                foreach (var lm in sc.lightmaps)
                {
                    if (lm.png == null || string.IsNullOrEmpty(lm.png.path)) continue;
                    if (seen.Add(lm.png.path)) yield return lm;
                }
            }
        }

        public static void Apply()
        {
            var man = Load();
            string backup = Path.Combine(RepoRoot, BackupRel);
            Directory.CreateDirectory(backup);
            string indexFile = Path.Combine(backup, "index.txt");
            var index = new List<string>();
            if (File.Exists(indexFile)) index.AddRange(File.ReadAllLines(indexFile));
            int applied = 0;
            foreach (var lm in UniqueLightmaps(man))
            {
                string assetPath = lm.png.path;
                string meta = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath + ".meta"));
                string bak = Path.Combine(backup, "m" + index.Count.ToString("000") + ".meta");
                if (!File.Exists(bak))
                {
                    File.Copy(meta, bak);
                    index.Add(bak + "\t" + assetPath + ".meta");
                    File.WriteAllLines(indexFile, index);
                }

                var ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (ti == null)
                {
                    Debug.LogError("[E8] no TextureImporter for " + assetPath);
                    continue;
                }
                // Clear platform overrides first: clearing also resets the base
                // (default platform) settings, so doing it after the property
                // assignments silently threw them away.
                foreach (var name in new[] { "Android", "Standalone" })
                {
                    try { ti.ClearPlatformTextureSettings(name); }
                    catch { /* platform entry absent */ }
                }
                ti.textureType = TextureImporterType.Default;
                ti.textureShape = TextureImporterShape.Texture2D;
                ti.sRGBTexture = true;
                ti.mipmapEnabled = lm.mips;
                ti.filterMode = FilterMode.Bilinear;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.anisoLevel = 1;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.npotScale = TextureImporterNPOTScale.None;
                ti.maxTextureSize = Mathf.NextPowerOfTwo(Mathf.Max(lm.width, lm.height));
                ti.alphaSource = TextureImporterAlphaSource.None;
                ti.alphaIsTransparency = false;
                ti.isReadable = true;
                ti.ignorePngGamma = false;
                ti.crunchedCompression = false;
                ti.SaveAndReimport();
                applied++;
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[E8] lightmap import applied to " + applied + " textures");
        }

        public static void Verify()
        {
            var man = Load();
            var report = new ImportReport
            {
                generated = "LightmapImport.Verify " + DateTime.UtcNow.ToString("o"),
                colorSpace = PlayerSettings.colorSpace.ToString(),
            };
            var checks = new List<TextureCheck>();
            int failures = 0;
            foreach (var lm in UniqueLightmaps(man))
            {
                string assetPath = lm.png.path;
                var ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
                var rec = new TextureCheck { path = assetPath };
                if (ti == null || tex == null)
                {
                    rec.result = "missing";
                    failures++;
                    checks.Add(rec);
                    continue;
                }
                rec.width = tex.width;
                rec.height = tex.height;
                rec.textureType = ti.textureType.ToString();
                rec.sRGB = ti.sRGBTexture;
                rec.mipmaps = ti.mipmapEnabled;
                rec.compression = ti.textureCompression.ToString();
                rec.maxTextureSize = ti.maxTextureSize;
                rec.wrapMode = ti.wrapMode.ToString();
                rec.filterMode = ti.filterMode.ToString();
                rec.readable = ti.isReadable;
                var problems = new List<string>();
                if (tex.width != lm.width || tex.height != lm.height)
                    problems.Add(string.Format("size {0}x{1} != {2}x{3}", tex.width, tex.height, lm.width, lm.height));
                if (ti.textureType != TextureImporterType.Default) problems.Add("textureType");
                if (!ti.sRGBTexture) problems.Add("sRGB off");
                if (ti.mipmapEnabled != lm.mips) problems.Add("mipmaps");
                if (ti.textureCompression != TextureImporterCompression.Uncompressed) problems.Add("compression");
                if (ti.wrapMode != TextureWrapMode.Clamp) problems.Add("wrap");
                if (ti.npotScale != TextureImporterNPOTScale.None) problems.Add("npot");
                if (rec.maxTextureSize < Mathf.Max(lm.width, lm.height)) problems.Add("maxSize");
                if (!ti.isReadable) problems.Add("not readable");
                rec.result = problems.Count == 0 ? "ok" : string.Join(", ", problems);
                if (problems.Count > 0) failures++;
                checks.Add(rec);
            }
            report.textures = checks.Count;
            report.failures = failures;
            report.ok = failures == 0;
            report.checks = checks.ToArray();
            string path = Path.Combine(RepoRoot, ReportRel);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
            Debug.Log(string.Format("[E8] lightmap import verify: textures={0} failures={1} ok={2}",
                report.textures, report.failures, report.ok));
            foreach (var c in checks)
                if (c.result != "ok")
                    Debug.LogError("[E8] lightmap import problem: " + c.path + " -> " + c.result);
        }

        public static void RevertMeta()
        {
            string backup = Path.Combine(RepoRoot, BackupRel);
            string indexFile = Path.Combine(backup, "index.txt");
            if (!File.Exists(indexFile))
                throw new Exception("no meta backup index: " + indexFile);
            int restored = 0;
            foreach (var line in File.ReadAllLines(indexFile))
            {
                var parts = line.Split('\t');
                if (parts.Length != 2) continue;
                string target = Path.GetFullPath(Path.Combine(Application.dataPath, "..", parts[1]));
                if (!File.Exists(target))
                    throw new Exception("meta revert target missing: " + target);
                File.Copy(parts[0], target, true);
                restored++;
            }
            AssetDatabase.Refresh();
            Debug.Log("[E8] lightmap meta revert done: " + restored);
        }
    }
}
