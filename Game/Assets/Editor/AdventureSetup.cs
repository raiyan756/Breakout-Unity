using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AdventureSetup
{
    public static void Build()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Adventure.unity");
        var report = UnityEditor.BuildPipeline.BuildPlayer(new UnityEditor.BuildPlayerOptions
        {
            scenes = new[] { scene.path },
            locationPathName = System.IO.Path.GetFullPath("../Builds/Windows/A Day in Dhaka.exe"),
            target = UnityEditor.BuildTarget.StandaloneWindows64,
            options = UnityEditor.BuildOptions.Development
        });
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            throw new Exception("Adventure Windows build failed.");
        Debug.Log("DHAKA_ADVENTURE_BUILD_PASSED");
    }

    public static void ConfigureCore()
    {
        AdventureWorldSetup.CreateWorld();
        var scene = EditorSceneManager.GetActiveScene();
        var player = UnityEngine.Object.FindAnyObjectByType<DhakaMovement>();
        var game = player.gameObject.AddComponent<DhakaAdventure>();
        game.player = player;
        player.gameObject.AddComponent<DhakaAdventureHud>().game = game;
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scene.path, true) };
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        if (UnityEngine.Object.FindObjectsByType<DhakaPlace>(FindObjectsSortMode.None).Length < 16)
            throw new Exception("Adventure places missing.");
        if (player.controls.FindAction("Gameplay/Phone") == null)
            throw new Exception("Phone input missing.");
        Debug.Log("DHAKA_ADVENTURE_CORE_PASSED");
    }
}

