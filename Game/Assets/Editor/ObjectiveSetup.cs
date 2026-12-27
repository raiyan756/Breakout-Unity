using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ObjectiveSetup
{
    public static void ConfigureAndBuild()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Foundation.unity");
        var player = UnityEngine.Object.FindAnyObjectByType<DhakaMovement>();
        var point = GameObject.Find("Office Entrance");
        if (point == null)
        {
            point = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            point.name = "Office Entrance";
            UnityEngine.Object.DestroyImmediate(point.GetComponent<Collider>());
        }
        point.transform.position = new Vector3(0, 0.04f, 4.3f);
        point.transform.localScale = new Vector3(2, 0.035f, 2);
        point.GetComponent<Renderer>().sharedMaterial =
            AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Player.mat");

        var objective = player.GetComponent<DhakaDeliveryObjective>();
        if (objective == null)
            objective = player.gameObject.AddComponent<DhakaDeliveryObjective>();
        objective.player = player;
        objective.deliveryPoint = point.transform;
        player.GetComponent<DhakaMovementHud>().objective = objective;

        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { scene.path },
            locationPathName = Path.GetFullPath("../Builds/Windows/A Day in Dhaka.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.Development
        });
        if (result.summary.result != BuildResult.Succeeded)
            throw new Exception("Objective build failed.");
        Debug.Log("DHAKA_OBJECTIVE_BUILD_PASSED");
    }
}
