using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AdventurePolish
{
    private static GameObject Part(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material, Transform parent)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name; go.transform.SetParent(parent, false);
        go.transform.localPosition = position; go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    public static void ApplyAndBuild()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Adventure.unity");
        var game = Object.FindAnyObjectByType<DhakaAdventure>();
        if (game.GetComponent<DhakaAtmosphere>() == null)
            game.gameObject.AddComponent<DhakaAtmosphere>().game = game;
        game.GetComponent<DhakaAtmosphere>().rainMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Adventure/Blue.mat");
        EditorUtility.SetDirty(game.GetComponent<DhakaAtmosphere>());
        var green = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Adventure/Green.mat");
        var red = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Adventure/Terracotta.mat");
        var yellow = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Adventure/Yellow.mat");
        var dark = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Adventure/Ink.mat");
        foreach (int z in new[] { -28, 19 })
        {
            string name = "Rickshaw model " + z;
            if (GameObject.Find(name) != null) continue;
            var root = new GameObject(name);
            root.transform.position = new Vector3(9, 0, z);
            Part("Cabin", PrimitiveType.Cube, new Vector3(0, 0.9f, 0.3f), new Vector3(1.2f, 0.7f, 1.3f), green, root.transform);
            Part("Seat", PrimitiveType.Cube, new Vector3(0, 1.3f, 0.3f), new Vector3(1.15f, 0.15f, 1), red, root.transform);
            Part("Canopy", PrimitiveType.Sphere, new Vector3(0, 1.9f, 0.5f), new Vector3(1.6f, 1.2f, 1.8f), yellow, root.transform);
            Part("Seat opening", PrimitiveType.Cube, new Vector3(0, 1.5f, -0.25f), new Vector3(1.1f, 0.65f, 0.05f), dark, root.transform);
            Part("Bicycle frame", PrimitiveType.Cube, new Vector3(0, 0.7f, -1), new Vector3(0.12f, 0.12f, 1.8f), green, root.transform);
            foreach (float x in new[] { -0.75f, 0.75f })
                Part("Rear wheel", PrimitiveType.Sphere, new Vector3(x, 0.45f, 0.4f), new Vector3(0.16f, 0.9f, 0.9f), dark, root.transform);
            Part("Front wheel", PrimitiveType.Sphere, new Vector3(0, 0.45f, -1.8f), new Vector3(0.16f, 0.9f, 0.9f), dark, root.transform);
            Part("Handlebar", PrimitiveType.Cube, new Vector3(0, 1.3f, -1.4f), new Vector3(0.8f, 0.08f, 0.08f), dark, root.transform);
        }
        PlayerSettings.productName = "A Day in Dhaka";
        PlayerSettings.bundleVersion = "0.2.0";
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AdventureSetup.Build();
    }
}

