using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public static class FoundationSetup
{
    public static void CreateAndBuild()
    {
        PlayerSettings.companyName = "Dhaka Game";
        PlayerSettings.productName = "A Day in Dhaka";
        PlayerSettings.bundleVersion = "0.1.0";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.defaultIsNativeResolution = false;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.dhakagame.adayindhaka");
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        EditorSettings.serializationMode = SerializationMode.ForceText;

        CreateInput();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(24, 0.5f, 24);
        ground.transform.position = new Vector3(0, -0.25f, 0);

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player Placeholder";
        player.transform.position = Vector3.up;

        var office = GameObject.CreatePrimitive(PrimitiveType.Cube);
        office.name = "Office Placeholder";
        office.transform.position = new Vector3(0, 2, 7);
        office.transform.localScale = new Vector3(5, 4, 3);

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        var camera = cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();
        cameraObject.AddComponent<UniversalAdditionalCameraData>();
        camera.transform.position = new Vector3(12, 17, -16);
        camera.transform.LookAt(new Vector3(0, 0, 2));
        camera.orthographic = true;
        camera.orthographicSize = 13;
        camera.backgroundColor = new Color(0.5f, 0.65f, 0.75f);
        camera.clearFlags = CameraClearFlags.SolidColor;

        var light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.3f;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);
        light.shadows = LightShadows.Soft;
        light.gameObject.AddComponent<UniversalAdditionalLightData>();

        const string scenePath = "Assets/Scenes/Foundation.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
        AssetDatabase.SaveAssets();

        var buildPath = Path.GetFullPath("../Builds/Windows/A Day in Dhaka.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(buildPath));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { scenePath },
            locationPathName = buildPath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.Development
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Windows foundation build failed: " + report.summary.result);
        Debug.Log("DHAKA_FOUNDATION_BUILD_PASSED");
    }

    private static void CreateInput()
    {
        var asset = ScriptableObject.CreateInstance<InputActionAsset>();
        var gameplay = asset.AddActionMap("Gameplay");
        var move = gameplay.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        move.AddBinding("<Gamepad>/leftStick");
        gameplay.AddAction("Run", InputActionType.Button, "<Keyboard>/leftShift")
            .AddBinding("<Gamepad>/leftShoulder");
        gameplay.AddAction("Interact", InputActionType.Button, "<Keyboard>/e")
            .AddBinding("<Gamepad>/buttonSouth");
        gameplay.AddAction("Phone", InputActionType.Button, "<Keyboard>/tab")
            .AddBinding("<Gamepad>/buttonNorth");
        gameplay.AddAction("Pause", InputActionType.Button, "<Keyboard>/escape")
            .AddBinding("<Gamepad>/start");
        File.WriteAllText("Assets/Input/DhakaControls.inputactions", asset.ToJson());
        UnityEngine.Object.DestroyImmediate(asset);
        AssetDatabase.Refresh();
        var imported = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Input/DhakaControls.inputactions");
        if (imported == null || imported.FindAction("Gameplay/Move") == null)
            throw new Exception("Input actions failed validation.");
    }
}

