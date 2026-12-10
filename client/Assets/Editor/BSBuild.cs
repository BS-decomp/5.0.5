using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

public static class BSBuild
{
    public const string Version = "0.0.1";
    public const string ProductName = "vlalStrike 5.0.5";
    public const string CompanyName = "byvlal";
    public const string BundleIdentifier = "com.byvlal.vlalstrike505";

    const string IconAsset = "Assets/AppIcon.jpg";
    const string KeyAlias = "byvlal";
    const string EnvKeystore = "BS505_KEYSTORE";
    const string EnvKeyPass = "BS505_KEY_PASS";

    static string Home { get { return Environment.GetEnvironmentVariable("HOME"); } }

    static string ProjectRoot { get { return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..")); } }

    static string BuildRoot { get { return Path.Combine(ProjectRoot, "build"); } }

    static string AndroidApk { get { return Path.Combine(BuildRoot, "android", "vlalStrike-" + Version + ".apk"); } }

    static void ConfigureAndroidSdk()
    {
        EditorPrefs.SetString("AndroidSdkRoot", Home + "/android/sdk");
        EditorPrefs.SetString("AndroidNdkRootR21D", Home + "/android/sdk/ndk/21.4.7075529");
        EditorPrefs.SetString("Jdk11Path", Home + "/android/jdk11");
        EditorPrefs.SetBool("JdkUseEmbedded", true);
        EditorPrefs.SetBool("SdkUseEmbedded", false);
        EditorPrefs.SetBool("NdkUseEmbedded", false);
        EditorPrefs.SetBool("NdkDisableSettingValidation", true);
        EditorPrefs.SetInt("AndroidJVMMaxHeapSize", 2048);
    }

    // Icon is optional: a missing asset must not break the build.
    static void ApplyIcon()
    {
        string iconPath = Path.Combine(Application.dataPath, "AppIcon.jpg");
        if (!File.Exists(iconPath))
        {
            Debug.Log("BSCONFIG icon=skipped (no asset " + IconAsset + ")");
            return;
        }

        try
        {
            AssetDatabase.ImportAsset(IconAsset, ImportAssetOptions.ForceSynchronousImport);
            TextureImporter importer = AssetImporter.GetAtPath(IconAsset) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning("BSCONFIG icon=failed (no TextureImporter for " + IconAsset + ")");
                return;
            }
            importer.textureType = TextureImporterType.Default;
            importer.textureShape = TextureImporterShape.Texture2D;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = false;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();

            Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconAsset);
            if (icon == null)
            {
                Debug.LogWarning("BSCONFIG icon=failed (cannot load " + IconAsset + ")");
                return;
            }

            int[] sizes = PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Standalone, IconKind.Application);
            Texture2D[] textures = new Texture2D[sizes.Length];
            for (int i = 0; i < textures.Length; i++)
            {
                textures[i] = icon;
            }
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Standalone, textures, IconKind.Application);

            PlatformIconKind[] kinds = PlayerSettings.GetSupportedIconKindsForPlatform(BuildTargetGroup.Android);
            for (int k = 0; k < kinds.Length; k++)
            {
                PlatformIconKind kind = kinds[k];
                if (kind.ToString().IndexOf("Legacy", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    continue;
                }
                PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(BuildTargetGroup.Android, kind);
                for (int i = 0; i < icons.Length; i++)
                {
                    if (icons[i].layerCount < 1)
                    {
                        icons[i].layerCount = 1;
                    }
                    icons[i].SetTexture(icon, 0);
                }
                PlayerSettings.SetPlatformIcons(BuildTargetGroup.Android, kind, icons);
            }

            Debug.Log("BSCONFIG icon=" + icon.width + "x" + icon.height + " standalone=" + textures.Length);
        }
        catch (Exception e)
        {
            Debug.LogWarning("BSCONFIG icon=failed " + e.Message);
        }
    }

    public static void ConfigureProject()
    {
        ConfigureAndroidSdk();

        PlayerSettings.companyName = CompanyName;
        PlayerSettings.productName = ProductName;
        PlayerSettings.bundleVersion = Version;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, BundleIdentifier);
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, BundleIdentifier);

        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel22;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel35;
        // Lock 1: a custom keystore is mandatory, so a build without the owner key
        // fails instead of silently falling back to the Android debug keystore.
        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = Home + "/.keys/byvlal.jks";
        PlayerSettings.Android.keyaliasName = KeyAlias;
        PlayerSettings.Android.androidIsGame = true;
        PlayerSettings.Android.forceInternetPermission = true;
        EditorUserBuildSettings.buildAppBundle = false;

        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Disabled);
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Standalone, ManagedStrippingLevel.Disabled);
        PlayerSettings.SetArchitecture(BuildTargetGroup.Standalone, 1);

        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new GraphicsDeviceType[] { GraphicsDeviceType.OpenGLES3 });

        ApplyIcon();
        AssetDatabase.SaveAssets();

        Debug.Log("BSCONFIG product=" + PlayerSettings.productName
            + " version=" + PlayerSettings.bundleVersion
            + " code=" + PlayerSettings.Android.bundleVersionCode
            + " android=" + PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android)
            + " standalone=" + PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Standalone)
            + " backend_android=" + PlayerSettings.GetScriptingBackend(BuildTargetGroup.Android)
            + " backend_standalone=" + PlayerSettings.GetScriptingBackend(BuildTargetGroup.Standalone)
            + " arch=" + PlayerSettings.Android.targetArchitectures
            + " minSdk=" + PlayerSettings.Android.minSdkVersion
            + " targetSdk=" + PlayerSettings.Android.targetSdkVersion
            + " customKeystore=" + PlayerSettings.Android.useCustomKeystore
            + " keystore=" + PlayerSettings.Android.keystoreName
            + " alias=" + PlayerSettings.Android.keyaliasName);
    }

    // The password never lives in the project: build.sh exports it from ~/.keys/byvlal.pass.
    static bool ConfigureSigning()
    {
        string ks = Environment.GetEnvironmentVariable(EnvKeystore);
        string pass = Environment.GetEnvironmentVariable(EnvKeyPass);
        if (string.IsNullOrEmpty(ks) || string.IsNullOrEmpty(pass) || !File.Exists(ks))
        {
            Debug.LogError("BSSIGN no signing key: set " + EnvKeystore
                + " (default ~/.keys/byvlal.jks) and " + EnvKeyPass
                + " (value from ~/.keys/byvlal.pass), or run tools/build.sh."
                + " Refusing to build without the owner key.");
            return false;
        }

        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystoreName = ks;
        PlayerSettings.Android.keyaliasName = KeyAlias;
        PlayerSettings.Android.keystorePass = pass;
        PlayerSettings.Android.keyaliasPass = pass;
        Debug.Log("BSSIGN keystore=" + ks + " alias=" + KeyAlias + " pass=<from env>");
        return true;
    }

    static void ScrubSigningPasswords()
    {
        PlayerSettings.Android.keystorePass = "";
        PlayerSettings.Android.keyaliasPass = "";
        AssetDatabase.SaveAssets();
    }

    static string Sha256Of(string path)
    {
        using (SHA256 sha = SHA256.Create())
        using (FileStream fs = File.OpenRead(path))
        {
            byte[] hash = sha.ComputeHash(fs);
            return string.Concat(hash.Select(b => b.ToString("x2")));
        }
    }

    public static void Check()
    {
        Debug.Log("BSCHECK android=" + BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android)
            + " win64=" + BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64)
            + " linux64=" + BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneLinux64)
            + " backend_standalone=" + PlayerSettings.GetScriptingBackend(BuildTargetGroup.Standalone)
            + " version=" + Version
            + " scenes=" + EditorBuildSettings.scenes.Count(s => s.enabled));
        EditorApplication.Exit(0);
    }

    static BuildResult Build(BuildTarget target, string output)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        Debug.Log("BSBUILD target=" + target + " out=" + output + " scenes=" + scenes.Length);
        for (int i = 0; i < scenes.Length; i++)
        {
            Debug.Log("BSBUILD scene[" + i + "]=" + scenes[i]);
        }

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = output,
            target = target,
            options = BuildOptions.None
        });

        Debug.Log("BSBUILD result=" + report.summary.result
            + " errors=" + report.summary.totalErrors
            + " size=" + report.summary.totalSize
            + " time=" + report.summary.totalTime);

        if (report.summary.result == BuildResult.Succeeded && File.Exists(output))
        {
            FileInfo fi = new FileInfo(output);
            Debug.Log("BSBUILD apk=" + output + " bytes=" + fi.Length
                + " mtime=" + fi.LastWriteTimeUtc.ToString("yyyy-MM-ddTHH:mm:ssZ")
                + " sha256=" + Sha256Of(output));
        }

        return report.summary.result;
    }

    public static void Build()
    {
        BuildAndroid();
    }

    public static void ConfigureAndroid()
    {
        ConfigureProject();
        if (!ConfigureSigning())
        {
            EditorApplication.Exit(3);
            return;
        }
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        ScrubSigningPasswords();
        Debug.Log("BSCONFIG configured ok, scenes=" + EditorBuildSettings.scenes.Count(s => s.enabled));
        EditorApplication.Exit(0);
    }

    public static void BuildAndroid()
    {
        ConfigureProject();
        if (!ConfigureSigning())
        {
            EditorApplication.Exit(3);
            return;
        }
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;

        BuildResult result = Build(BuildTarget.Android, AndroidApk);

        ScrubSigningPasswords();
        EditorApplication.Exit(result == BuildResult.Succeeded ? 0 : 1);
    }

    public static void BuildAndroidMono()
    {
        ConfigureProject();
        if (!ConfigureSigning())
        {
            EditorApplication.Exit(3);
            return;
        }
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.Mono2x);

        BuildResult result = Build(BuildTarget.Android, AndroidApk);

        ScrubSigningPasswords();
        EditorApplication.Exit(result == BuildResult.Succeeded ? 0 : 1);
    }

    public static void PrepareWindows()
    {
        ConfigureProject();
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.Mono2x);
        AssetDatabase.SaveAssets();
        Debug.Log("BSPREP backend_standalone=" + PlayerSettings.GetScriptingBackend(BuildTargetGroup.Standalone));
        EditorApplication.Exit(0);
    }

    public static void BuildWindows64()
    {
        if (PlayerSettings.GetScriptingBackend(BuildTargetGroup.Standalone) != ScriptingImplementation.Mono2x)
        {
            Debug.LogError("BSBUILD Windows requires Mono. Run BSBuild.PrepareWindows first.");
            EditorApplication.Exit(2);
            return;
        }

        BuildResult result = Build(BuildTarget.StandaloneWindows64, Path.Combine(BuildRoot, "windows64", "vlalStrike.exe"));

        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.IL2CPP);
        AssetDatabase.SaveAssets();
        EditorApplication.Exit(result == BuildResult.Succeeded ? 0 : 1);
    }

    public static void BuildLinux64()
    {
        if (PlayerSettings.GetScriptingBackend(BuildTargetGroup.Standalone) != ScriptingImplementation.IL2CPP)
        {
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.IL2CPP);
            AssetDatabase.SaveAssets();
        }

        BuildResult result = Build(BuildTarget.StandaloneLinux64, Path.Combine(BuildRoot, "linux64", "vlalStrike.x86_64"));
        EditorApplication.Exit(result == BuildResult.Succeeded ? 0 : 1);
    }
}
