using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

public static class MovementSetup
{
    public static void ConfigureAndBuild()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Foundation.unity");
        var player = GameObject.Find("Player Placeholder");
        var oldCollider = player.GetComponent<CapsuleCollider>();
        if (oldCollider != null)
            UnityEngine.Object.DestroyImmediate(oldCollider);
        var controller = player.GetComponent<CharacterController>();
        if (controller == null)
            controller = player.AddComponent<CharacterController>();
        controller.height = 2;
        controller.radius = 0.5f;
        controller.stepOffset = 0.25f;
        controller.skinWidth = 0.05f;
        controller.minMoveDistance = 0;
        player.transform.position = new Vector3(0, 1.05f, -4);

        var movement = player.GetComponent<DhakaMovement>();
        if (movement == null)
            movement = player.AddComponent<DhakaMovement>();
        movement.controls = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Input/DhakaControls.inputactions");
        var camera = Camera.main;
        movement.view = camera.transform;
        camera.orthographicSize = 9;
        var follow = camera.GetComponent<DhakaFollowCamera>();
        if (follow == null)
            follow = camera.gameObject.AddComponent<DhakaFollowCamera>();
        follow.target = player.transform;

        var hud = player.GetComponent<DhakaMovementHud>();
        if (hud == null)
            hud = player.AddComponent<DhakaMovementHud>();
        hud.player = movement;

        Paint(player, "Player", new Color(0.93f, 0.64f, 0.14f));
        Paint(GameObject.Find("Ground"), "Ground", new Color(0.32f, 0.42f, 0.38f));
        Paint(GameObject.Find("Office Placeholder"), "Office", new Color(0.17f, 0.38f, 0.47f));
        Boundary("North Boundary", new Vector3(0, 1, 12), new Vector3(25, 2, 0.5f));
        Boundary("South Boundary", new Vector3(0, 1, -12), new Vector3(25, 2, 0.5f));
        Boundary("East Boundary", new Vector3(12, 1, 0), new Vector3(0.5f, 2, 24));
        Boundary("West Boundary", new Vector3(-12, 1, 0), new Vector3(0.5f, 2, 24));
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Foundation.unity" },
            locationPathName = Path.GetFullPath("../Builds/Windows/A Day in Dhaka.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.Development
        });
        if (result.summary.result != BuildResult.Succeeded)
            throw new Exception("Movement build failed.");
        Debug.Log("DHAKA_MOVEMENT_BUILD_PASSED");
    }

    private static void Boundary(string name, Vector3 position, Vector3 size)
    {
        var wall = GameObject.Find(name);
        if (wall == null)
            wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = name;
        wall.transform.position = position;
        wall.transform.localScale = size;
        Paint(wall, "Boundary", new Color(0.25f, 0.29f, 0.28f));
    }

    private static void Paint(GameObject target, string name, Color color)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials"))
            AssetDatabase.CreateFolder("Assets", "Materials");
        string path = "Assets/Materials/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        target.GetComponent<Renderer>().sharedMaterial = material;
        EditorUtility.SetDirty(material);
    }
}
