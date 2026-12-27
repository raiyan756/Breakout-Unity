using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

public static class ClarityUpgrade
{
    private static Material Mat(string name, Color color, bool unlit = false)
    {
        string folder = "Assets/Materials/Adventure";
        string path = folder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find(unlit ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Transform Part(string name, PrimitiveType type, Vector3 position, Vector3 size, Material material, Transform parent = null)
    {
        var part = GameObject.CreatePrimitive(type);
        part.name = name; part.transform.SetParent(parent, false);
        part.transform.localPosition = position; part.transform.localScale = size;
        part.GetComponent<Renderer>().sharedMaterial = material;
        Object.DestroyImmediate(part.GetComponent<Collider>());
        return part.transform;
    }

    public static void ApplyAndBuild()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Adventure.unity");
        var game = Object.FindAnyObjectByType<DhakaAdventure>();
        var hud = game.GetComponent<DhakaAdventureHud>();
        if (!AssetDatabase.IsValidFolder("Assets/UI"))
            AssetDatabase.CreateFolder("Assets", "UI");
        var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/UI/DhakaPanel.asset");
        if (panel == null)
        {
            panel = ScriptableObject.CreateInstance<PanelSettings>();
            AssetDatabase.CreateAsset(panel, "Assets/UI/DhakaPanel.asset");
        }
        panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
        panel.referenceResolution = new Vector2Int(1280, 720);
        panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
        panel.match = .5f;
        panel.sortingOrder = 10;
        hud.panelSettings = panel;
        hud.banglaFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/HindSiliguri-Regular.ttf");
        EditorUtility.SetDirty(panel); EditorUtility.SetDirty(hud);

        game.GetComponent<DhakaAtmosphere>().backgroundMusic =
            AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/DhakaMorning.wav");
        EditorUtility.SetDirty(game.GetComponent<DhakaAtmosphere>());

        Mat("Pavement", new Color(.78f, .75f, .65f));
        Mat("Road", new Color(.22f, .28f, .30f));
        var cream = Mat("Cream", new Color(.91f, .85f, .7f));
        var green = Mat("Green", new Color(.28f, .49f, .4f));
        var red = Mat("Terracotta", new Color(.8f, .48f, .34f));
        var blue = Mat("Blue", new Color(.28f, .49f, .57f));
        var skin = Mat("Skin", new Color(.66f, .41f, .25f));
        var dark = Mat("Hair", new Color(.09f, .1f, .11f));
        var pants = Mat("Denim", new Color(.13f, .23f, .3f));
        var leaves = Mat("Leaves", new Color(.31f, .51f, .29f));
        var route = Mat("Route", new Color(.15f, .83f, .96f), true);

        foreach (var text in Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None))
            text.gameObject.SetActive(false);
        foreach (var place in Object.FindObjectsByType<DhakaPlace>(FindObjectsSortMode.None))
        {
            place.GetComponent<Renderer>().enabled = place.kind != DhakaPlaceKind.Encounter;
            place.transform.localScale = new Vector3(.6f, .025f, .6f);
            place.GetComponent<Renderer>().sharedMaterial = green;
        }
        var guide = game.GetComponent<DhakaRouteGuide>();
        if (guide == null) guide = game.gameObject.AddComponent<DhakaRouteGuide>();
        guide.game = game; guide.routeMaterial = route;

        var follow = Camera.main.GetComponent<DhakaFollowCamera>();
        follow.offset = new Vector3(5, 17, -16);
        Camera.main.orthographicSize = 10.5f;
        Camera.main.backgroundColor = new Color(.77f, .83f, .79f);
        RenderSettings.ambientLight = new Color(.7f, .75f, .72f);

        var player = game.player.transform;
        player.GetComponent<Renderer>().enabled = false;
        var oldBag = player.Find("Backpack");
        if (oldBag != null) oldBag.gameObject.SetActive(false);
        if (player.Find("Traveller Art") == null)
        {
            var art = new GameObject("Traveller Art").transform;
            art.SetParent(player, false);
            Part("Shirt", PrimitiveType.Cube, new Vector3(0, .05f, 0), new Vector3(.65f, .7f, .4f), blue, art);
            Part("Neck", PrimitiveType.Cylinder, new Vector3(0, .47f, 0), new Vector3(.2f, .12f, .2f), skin, art);
            Part("Face", PrimitiveType.Sphere, new Vector3(0, .7f, 0), new Vector3(.47f, .53f, .45f), skin, art);
            Part("Hair", PrimitiveType.Sphere, new Vector3(0, .87f, -.025f), new Vector3(.48f, .28f, .45f), dark, art);
            Part("Nose", PrimitiveType.Sphere, new Vector3(0, .69f, .23f), new Vector3(.1f, .12f, .1f), skin, art);
            Part("Bag", PrimitiveType.Cube, new Vector3(0, .06f, -.31f), new Vector3(.5f, .62f, .22f), red, art);
            var visual = player.gameObject.AddComponent<DhakaTravellerVisual>();
            visual.leftLeg = Part("Left leg", PrimitiveType.Capsule, new Vector3(-.18f, -.62f, 0), new Vector3(.24f, .37f, .26f), pants, art);
            visual.rightLeg = Part("Right leg", PrimitiveType.Capsule, new Vector3(.18f, -.62f, 0), new Vector3(.24f, .37f, .26f), pants, art);
            visual.leftArm = Part("Left arm", PrimitiveType.Capsule, new Vector3(-.43f, -.05f, 0), new Vector3(.18f, .37f, .2f), skin, art);
            visual.rightArm = Part("Right arm", PrimitiveType.Capsule, new Vector3(.43f, -.05f, 0), new Vector3(.18f, .37f, .2f), skin, art);
        }

        if (GameObject.Find("Street Details") == null)
        {
            var details = new GameObject("Street Details").transform;
            foreach (int side in new[] { -1, 1 })
            {
                for (int z = -42; z < 54; z += 12)
                {
                    Part("Planter", PrimitiveType.Cube, new Vector3(side * 10, .25f, z), new Vector3(1.3f, .5f, 1.3f), cream, details);
                    Part("Tree trunk", PrimitiveType.Cylinder, new Vector3(side * 10, 1.3f, z), new Vector3(.22f, 1.1f, .22f), red, details);
                    Part("Tree crown", PrimitiveType.Sphere, new Vector3(side * 10, 2.8f, z), new Vector3(2.2f, 2.3f, 2.1f), leaves, details);
                    Part("Tree crown", PrimitiveType.Sphere, new Vector3(side * 10 + .7f, 2.5f, z + .3f), new Vector3(1.5f, 1.7f, 1.6f), green, details);
                }
                for (int row = 0; row < 8; row++)
                {
                    float z = -39 + row * 12;
                    for (int stripe = 0; stripe < 7; stripe++)
                        Part("Canopy stripe", PrimitiveType.Cube, new Vector3(side * 10.5f, 2.84f, z - 3 + stripe),
                            new Vector3(4.05f, .035f, .4f), cream, details);
                    Part("Bench", PrimitiveType.Cube, new Vector3(side * 10, .65f, z + 4.5f), new Vector3(2, .18f, .65f), red, details);
                    Part("Flower pot", PrimitiveType.Cylinder, new Vector3(side * 11, .4f, z - 4.5f), new Vector3(.65f, .4f, .65f), red, details);
                    Part("Plant", PrimitiveType.Sphere, new Vector3(side * 11, 1, z - 4.5f), new Vector3(.8f, .9f, .8f), leaves, details);
                }
                // Pavement joints add scale without covering the road with labels.
                for (int z = -47; z < 58; z += 2)
                    Part("Pavement joint", PrimitiveType.Cube, new Vector3(side * 9, .025f, z), new Vector3(5.8f, .025f, .025f), cream, details);
            }
            foreach (int z in new[] { -12, 10, 37 })
                for (int x = -5; x <= 5; x += 2)
                    Part("Crosswalk", PrimitiveType.Cube, new Vector3(x, .05f, z), new Vector3(1, .025f, 3), cream, details);
            foreach (var pedestrian in Object.FindObjectsByType<DhakaStreetMotion>(FindObjectsSortMode.None))
            {
                Part("Pedestrian head", PrimitiveType.Sphere, new Vector3(0, 1, 0), new Vector3(.65f, .6f, .65f), skin, pedestrian.transform);
            }
        }
        PlayerSettings.bundleVersion = "0.3.0";
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AdventureSetup.Build();
    }
}

