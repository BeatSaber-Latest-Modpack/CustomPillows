using System.IO;
using UnityEditor;
using UnityEngine;

public static class BuildPillowShaders
{
    private const string ShaderPath = "Assets/Shaders/PillowLit.shader";
    private const string BundleName = "pillowshaders";
    private const string OutputDir = "../CustomPillows/Resources";

    [MenuItem("CustomPillows/Build Shader Bundle")]
    public static void Build()
    {
        XRSetup.EnsureSinglePassInstanced();

        AssetDatabase.ImportAsset(ShaderPath, ImportAssetOptions.ForceUpdate);
        var shader = AssetDatabase.LoadAssetAtPath<Shader>(ShaderPath);
        if (shader == null || ShaderUtil.ShaderHasError(shader))
        {
            Debug.LogError("Shader has compile errors, not building bundle");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var tempDir = Path.Combine("Temp", "BundleOut");
        Directory.CreateDirectory(tempDir);

        var build = new AssetBundleBuild
        {
            assetBundleName = BundleName,
            assetNames = new[] { ShaderPath }
        };

        var manifest = BuildPipeline.BuildAssetBundles(tempDir, new[] { build },
            BuildAssetBundleOptions.ChunkBasedCompression | BuildAssetBundleOptions.ForceRebuildAssetBundle,
            BuildTarget.StandaloneWindows64);

        if (manifest == null)
        {
            Debug.LogError("Asset bundle build failed");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        Directory.CreateDirectory(OutputDir);
        File.Copy(Path.Combine(tempDir, BundleName), Path.Combine(OutputDir, BundleName), true);
        Debug.Log("Built " + Path.GetFullPath(Path.Combine(OutputDir, BundleName)));
    }
}
