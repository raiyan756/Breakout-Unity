using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class AdventureWorldSetup
{
    private static Material Material(string name, Color color)
    {
        const string folder = "Assets/Materials/Adventure";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets/Materials", "Adventure");
        string path = folder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        return material;
    }

    private static GameObject Shape(string name, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat, Transform parent = null, bool solid = true)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!solid)
            Object.DestroyImmediate(go.GetComponent<Collider>());
        return go;
    }

    private static void Sign(string text, Vector3 position, int size = 48)
    {
        var go = new GameObject(text);
        go.transform.position = position;
        go.transform.rotation = Quaternion.Euler(65, 0, 0);
        var mesh = go.AddComponent<TextMesh>();
        mesh.text = text;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.characterSize = 0.12f;
        mesh.fontSize = size;
        mesh.color = new Color(0.95f, 0.9f, 0.7f);
    }

    private static void Place(string id, string title, DhakaPlaceKind kind, Vector3 pos, Material mat)
    {
        var marker = Shape(title, PrimitiveType.Cylinder, pos + Vector3.up * 0.06f,
            new Vector3(2.3f, 0.04f, 2.3f), mat, solid: false);
        var place = marker.AddComponent<DhakaPlace>();
        place.id = id;
        place.title = title;
        place.kind = kind;
        Sign(title.ToUpperInvariant(), pos + new Vector3(0, 2.5f, 0));
    }

    public static void CreateWorld()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Foundation.unity");
        var player = Object.FindAnyObjectByType<DhakaMovement>();
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root == player.gameObject || root.GetComponent<Camera>() != null || root.GetComponent<Light>() != null)
                continue;
            Object.DestroyImmediate(root);
        }
        Object.DestroyImmediate(player.GetComponent<DhakaMovementHud>());
        Object.DestroyImmediate(player.GetComponent<DhakaDeliveryObjective>());
        player.transform.position = new Vector3(-5, 1.05f, -39);
        player.name = "Traveller";
        var camera = Camera.main;
        camera.orthographicSize = 12;
        camera.GetComponent<DhakaFollowCamera>().offset = new Vector3(8, 18, -14);
        camera.backgroundColor = new Color(0.73f, 0.79f, 0.73f);
        RenderSettings.ambientLight = new Color(0.65f, 0.67f, 0.58f);
        var sun = Object.FindAnyObjectByType<Light>();
        sun.transform.rotation = Quaternion.Euler(55, -30, 0);
        sun.color = new Color(1, 0.93f, 0.77f);

        var sand = Material("Pavement", new Color(0.64f, 0.61f, 0.48f));
        var road = Material("Road", new Color(0.18f, 0.23f, 0.23f));
        var cream = Material("Cream", new Color(0.87f, 0.8f, 0.62f));
        var green = Material("Green", new Color(0.12f, 0.36f, 0.27f));
        var red = Material("Terracotta", new Color(0.65f, 0.3f, 0.19f));
        var blue = Material("Blue", new Color(0.24f, 0.42f, 0.48f));
        var yellow = Material("Yellow", new Color(1, 0.7f, 0.18f));
        var dark = Material("Ink", new Color(0.08f, 0.13f, 0.16f));
        Shape("District", PrimitiveType.Cube, new Vector3(0, -0.3f, 5), new Vector3(62, 0.6f, 108), sand);
        Shape("Main Road", PrimitiveType.Cube, new Vector3(0, 0.015f, 5), new Vector3(12, 0.025f, 108), road, solid: false);
        for (int z = -44; z < 55; z += 7)
            Shape("Lane marking", PrimitiveType.Cube, new Vector3(0, 0.04f, z), new Vector3(0.15f, 0.02f, 2.5f), cream, solid: false);

        Material[] facades = { red, blue, green, cream };
        for (int side = -1; side <= 1; side += 2)
        {
            for (int row = 0; row < 8; row++)
            {
                float z = -39 + row * 12;
                float height = 4 + row % 3 * 1.4f;
                var building = Shape("Shop building", PrimitiveType.Cube, new Vector3(side * 19, height / 2, z),
                    new Vector3(13, height, 8), facades[(row + (side + 1)) % 4]);
                Shape("Canopy", PrimitiveType.Cube, new Vector3(side * 10.5f, 2.7f, z),
                    new Vector3(4, 0.25f, 7.5f), facades[(row + 1) % 4], solid: false);
                for (int w = -1; w <= 1; w++)
                    Shape("Shop shutters", PrimitiveType.Cube, new Vector3(side * 12.45f, 1.4f, z + w * 2.4f),
                        new Vector3(0.08f, 2.4f, 1.8f), dark, solid: false);
                Shape("Roof tank", PrimitiveType.Cylinder, new Vector3(side * 20, height + 0.7f, z),
                    new Vector3(1.5f, 0.7f, 1.5f), dark, solid: false);
            }
        }
        Shape("North wall", PrimitiveType.Cube, new Vector3(0, 1, 59), new Vector3(62, 2, 0.5f), green);
        Shape("South wall", PrimitiveType.Cube, new Vector3(0, 1, -49), new Vector3(62, 2, 0.5f), green);
        Shape("East wall", PrimitiveType.Cube, new Vector3(31, 1, 5), new Vector3(0.5f, 2, 108), green);
        Shape("West wall", PrimitiveType.Cube, new Vector3(-31, 1, 5), new Vector3(0.5f, 2, 108), green);

        // An alternate alley is accessible around the ends of each shop row.
        for (int z = -38; z <= 46; z += 14)
        {
            Shape("Lamp pole", PrimitiveType.Cylinder, new Vector3(7, 3, z), new Vector3(0.14f, 3, 0.14f), dark);
            Shape("Lamp", PrimitiveType.Cube, new Vector3(6.5f, 5.9f, z), new Vector3(1, 0.18f, 0.4f), yellow, solid: false);
        }
        for (int i = 0; i < 3; i++)
        {
            Vector3 pos = new Vector3(i == 1 ? 3 : -3, 1.3f, -26 + i * 27);
            var bus = Shape("Local bus", PrimitiveType.Cube, pos, new Vector3(3, 2.6f, 8), i == 1 ? red : green);
            Shape("Bus roof", PrimitiveType.Cube, pos + Vector3.up * 1.35f, new Vector3(3.1f, 0.2f, 8.1f), cream, solid: false);
            for (int side = -1; side <= 1; side += 2)
            {
                Shape("Bus windows", PrimitiveType.Cube, pos + new Vector3(side * 1.51f, 0.45f, 0),
                    new Vector3(0.03f, 0.8f, 6.6f), blue, solid: false);
                for (int axle = -1; axle <= 1; axle += 2)
                    Shape("Bus wheel", PrimitiveType.Sphere, pos + new Vector3(side * 1.5f, -0.8f, axle * 2.5f),
                        new Vector3(0.35f, 1, 1), dark, solid: false);
            }
        }
        // Small road obstructions leave two walkable choices.
        Shape("Roadworks", PrimitiveType.Cube, new Vector3(1, 0.5f, 16), new Vector3(6, 1, 2), yellow);
        for (int i = 0; i < 15; i++)
        {
            float z = -35 + i * 6;
            float x = i % 2 == 0 ? -7.5f : 7.5f;
            var npc = Shape("Pedestrian", PrimitiveType.Capsule, new Vector3(x, 0.85f, z),
                new Vector3(0.6f, 0.85f, 0.6f), facades[i % 4], solid: false);
            var motion = npc.AddComponent<DhakaStreetMotion>();
            motion.offset = new Vector3(0, 0, 1.2f);
            motion.speed = 0.4f + i % 3 * 0.15f;
        }
        // A visible backpack makes the traveller readable from above.
        Shape("Backpack", PrimitiveType.Cube, new Vector3(0, 0.15f, -0.42f), new Vector3(0.65f, 0.8f, 0.3f), red, player.transform, false);

        Sign("GABTOLI  /  ARRIVAL", new Vector3(0, 0.08f, -43));
        Sign("BAZAR  /  MARKET", new Vector3(0, 0.08f, -3));
        Sign("OFFICE PARA", new Vector3(0, 0.08f, 38));
        Place("bus_terminal", "Local bus", DhakaPlaceKind.Bus, new Vector3(-8, 0, -32), yellow);
        Place("rickshaw_terminal", "Rickshaw", DhakaPlaceKind.Rickshaw, new Vector3(8, 0, -32), yellow);
        Place("tea", "Cha er dokan", DhakaPlaceKind.Tea, new Vector3(-8, 0, -15), cream);
        Place("job", "Parcel job", DhakaPlaceKind.Job, new Vector3(-8, 0, -19), yellow);
        Place("charge", "Phone charge", DhakaPlaceKind.Charge, new Vector3(8, 0, -14), blue);
        Place("stamp", "Document desk", DhakaPlaceKind.Stamp, new Vector3(8, 0, 3), yellow);
        Place("drop", "Pharmacy delivery", DhakaPlaceKind.JobDrop, new Vector3(-8, 0, 9), yellow);
        Place("bus_market", "Office bus", DhakaPlaceKind.Bus, new Vector3(-8, 0, 15), yellow);
        Place("rickshaw_market", "Office rickshaw", DhakaPlaceKind.Rickshaw, new Vector3(8, 0, 15), yellow);
        Place("office", "Submit documents", DhakaPlaceKind.Office, new Vector3(8, 0, 45), yellow);
        Place("safe_terminal", "Arrival checkpoint", DhakaPlaceKind.SafeSpot, new Vector3(-8, 0, -43), green);
        Place("safe_market", "Market checkpoint", DhakaPlaceKind.SafeSpot, new Vector3(-8, 0, 2), green);
        Place("safe_office", "Office checkpoint", DhakaPlaceKind.SafeSpot, new Vector3(-8, 0, 43), green);
        Place("crowd", "Crowded crossing", DhakaPlaceKind.Encounter, new Vector3(-5, 0, -6), red);
        Place("rain", "Monsoon clouds", DhakaPlaceKind.Encounter, new Vector3(5, 0, 24), blue);
        Place("shortcut", "Shortcut offer", DhakaPlaceKind.Encounter, new Vector3(-8, 0, 28), yellow);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Adventure.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("DHAKA_ADVENTURE_WORLD_PASSED");
    }
}
