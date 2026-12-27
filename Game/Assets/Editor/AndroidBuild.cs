using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class AndroidBuild
{
    [MenuItem("Dhaka/Build Android APK")]
    public static void Build()
    {
        // Pin the mobile pipeline before gathering shader variants. Cross-target builds
        // must not use the desktop renderer's stripping decisions for the Android world.
        var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
        if(pipeline==null)throw new Exception("Missing mobile render pipeline");
        GraphicsSettings.defaultRenderPipeline=pipeline;
        QualitySettings.SetQualityLevel(0,true);
        QualitySettings.renderPipeline=pipeline;
        var stripping=GraphicsSettings.GetRenderPipelineSettings<URPShaderStrippingSetting>();
        if(stripping==null)throw new Exception("Missing URP shader settings");
        // Gather lighting variants against the selected mobile renderer.
        stripping.stripUnusedVariants=true;
        EditorUtility.SetDirty(AssetDatabase.LoadAssetAtPath<UnityEngine.Object>("Assets/Settings/UniversalRenderPipelineGlobalSettings.asset"));
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.raiya.breakout");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.companyName="Raiya";
        PlayerSettings.productName = "Breakout";
        PlayerSettings.bundleVersion = "1.3.5";
        PlayerSettings.Android.bundleVersionCode = 26;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        string keyDir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"BreakoutSigning");
        string unlock=Environment.GetEnvironmentVariable("BREAKOUT_UNLOCK_FILE");
        if(string.IsNullOrEmpty(unlock)||!File.Exists(unlock))throw new InvalidOperationException("Use Build-Chapter1.ps1 to unlock the release key.");
        string secret=File.ReadAllText(unlock).Trim();File.Delete(unlock);
        PlayerSettings.Android.useCustomKeystore=true;
        PlayerSettings.Android.keystoreName=Path.Combine(keyDir,"breakout-upload.p12");
        PlayerSettings.Android.keyaliasName="breakout";
        PlayerSettings.Android.keystorePass=secret;
        PlayerSettings.Android.keyaliasPass=secret;
        EditorUserBuildSettings.development=false;
        EditorUserBuildSettings.allowDebugging=false;
        EditorUserBuildSettings.connectProfiler=false;
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
        const string iconPath="Assets/Art/App/Breakout-Icon-v010.png";
        AssetDatabase.ImportAsset(iconPath,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(iconPath);
        importer.textureType=TextureImporterType.Default;importer.maxTextureSize=2048;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>(iconPath);
        if(icon==null)throw new Exception("Missing Breakout app icon");
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{icon},IconKind.Any);
        foreach(var kind in PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android)){
            var slots=PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android,kind);
            foreach(var slot in slots){var layers=new Texture2D[slot.maxLayerCount];for(int i=0;i<layers.Length;i++)layers[i]=icon;slot.SetTextures(layers);}
            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android,kind,slots);
        }
        AssetDatabase.SaveAssets();
        string output=Environment.GetEnvironmentVariable("DHAKA_ANDROID_BUILD");
        if(string.IsNullOrEmpty(output))output=Path.GetFullPath("../Builds/Android/Breakout-v1.3.5.apk");
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        try{
            foreach(bool bundle in Environment.GetEnvironmentVariable("BREAKOUT_APK_ONLY")=="1"?new[]{false}:new[]{false,true}){
                EditorUserBuildSettings.buildAppBundle=bundle;
                string destination=Path.ChangeExtension(output,bundle?".aab":".apk");
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                    scenes=new[]{"Assets/Scenes/Adventure.unity"},
                    locationPathName=destination,target=BuildTarget.Android,options=BuildOptions.None});
                if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Android build failed: "+report.summary.result);
                Debug.Log("CHAPTER_RELEASE_PASSED "+destination);
            }
        }finally{
            PlayerSettings.Android.keystorePass="";
            PlayerSettings.Android.keyaliasPass="";
            EditorUserBuildSettings.buildAppBundle=false;
        }
    }
}

#if UNITY_ANDROID
// Unity checks for the Play Asset Delivery manager during Android startup, including standalone APKs.
internal sealed class BreakoutPlayDependency : UnityEditor.Android.IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 50;
    public void OnPostGenerateGradleAndroidProject(string path)
    {
        var gradle = Path.Combine(path, "build.gradle");
        var source = File.ReadAllText(gradle);
        if (source.Contains("com.google.android.play:asset-delivery:")) return;
        File.AppendAllText(gradle, "\ndependencies { implementation 'com.google.android.play:asset-delivery:2.3.0' }\n");
    }
}
#endif
