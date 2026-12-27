using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

public static class ActionSetup
{
    [MenuItem("Dhaka/Build PC Action Mission")]
    public static void CreateAndBuild()
    {
        BreakoutAssetImport.EnsureOcclusionMaterial();
        string folder="Assets/Materials/Action";if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Materials","Action");
        var colors=new[]{new Color(.55f,.49f,.36f),new Color(.065f,.1f,.12f),new Color(.08f,.34f,.38f),new Color(.65f,.15f,.08f),new Color(1,.63f,.16f),new Color(.64f,.4f,.23f),new Color(.07f,.38f,.55f),new Color(.16f,.95f,.9f),new Color(.18f,.55f,.3f)};
        var materials=new Material[colors.Length];
        for(int i=0;i<colors.Length;i++)
        {
            string path=folder+"/Palette"+i+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(mat==null){mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(mat,path);}
            mat.color=colors[i];mat.SetFloat("_Smoothness",i==6?.8f:.25f);
            if(i==4||i==7){mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",colors[i]*1.4f);}EditorUtility.SetDirty(mat);materials[i]=mat;
        }
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Adventure.unity");
        var city=UnityEngine.Object.FindAnyObjectByType<DhakaAdventure>();
        var bridge=UnityEngine.Object.FindAnyObjectByType<DhakaActionBridge>();
        if(bridge==null)bridge=new GameObject("City combat integration").AddComponent<DhakaActionBridge>();
        bridge.city=city;city.action=bridge;bridge.palette=materials;
        bridge.panel=AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/UI/DhakaPanel.asset");
        bridge.font=AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/HindSiliguri-Regular.ttf");
        if(bridge.panel==null||bridge.font==null)throw new Exception("Action UI assets missing");
        var wall=GameObject.Find("North wall");
        if(wall!=null){wall.transform.position=new Vector3(-20,1,59);wall.transform.localScale=new Vector3(22,2,.5f);}
        if(GameObject.Find("North opening right")==null)
        {
            CreateBlock("North opening right",new Vector3(20,1,59),new Vector3(22,2,.5f),materials[2]);
            CreateBlock("Airfield access road",new Vector3(0,-.3f,89),new Vector3(18,.6f,64),materials[1]);
            for(int z=62;z<120;z+=5)CreateBlock("Access road marking",new Vector3(0,.025f,z),new Vector3(.15f,.03f,2),materials[7],false);
            for(int side=-1;side<=1;side+=2)CreateBlock("Access road rail",new Vector3(side*9, .6f,89),new Vector3(.25f,1.2f,64),materials[2]);
        }
        if(GameObject.Find("Airfield mission contact")==null)
        {
            var contact=CreateBlock("Airfield mission contact",new Vector3(-8,.05f,-36),new Vector3(1.2f,.1f,1.2f),materials[7],false);
            var place=contact.AddComponent<DhakaPlace>();place.id="action_contact";place.title="Airfield অভিযান";place.kind=DhakaPlaceKind.Action;
            var entrance=new GameObject("Airfield entry");entrance.transform.position=new Vector3(0,0,108);
            var entry=entrance.AddComponent<DhakaPlace>();entry.id="action_entry";entry.title="উত্তরের গলি";entry.kind=DhakaPlaceKind.Action;
        }
        // Slightly recess the connector so its overlap with both districts cannot flicker.
        var connector=GameObject.Find("Airfield access road");
        if(connector!=null)connector.transform.position=new Vector3(0,-.32f,89);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Adventure.unity");
        PlayerSettings.productName="Breakout";PlayerSettings.bundleVersion="0.11.1";
        PlayerSettings.Android.bundleVersionCode=14;
        PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scene.path,true)};
        AssetDatabase.SaveAssets();Build();
    }
    private static GameObject CreateBlock(string name,Vector3 position,Vector3 scale,Material material,bool solid=true)
    {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.position=position;go.transform.localScale=scale;go.GetComponent<Renderer>().sharedMaterial=material;
        if(!solid)UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());return go;
    }
    public static void Build()
    {
        string output=Environment.GetEnvironmentVariable("DHAKA_ACTION_BUILD");
        if(string.IsNullOrEmpty(output))output=Path.GetFullPath("../Builds/Windows/A Day in Dhaka.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        var result=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/Adventure.unity"},target=BuildTarget.StandaloneWindows64,locationPathName=output,options=Environment.GetEnvironmentVariable("BREAKOUT_RELEASE")=="1"?BuildOptions.None:BuildOptions.Development});
        if(result.summary.result!=BuildResult.Succeeded)throw new Exception("Action build failed: "+result.summary.result);
        Debug.Log("DHAKA_ACTION_BUILD_PASSED");
    }
}
