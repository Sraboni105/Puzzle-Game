using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.IO;

public static class GeneratePuzzleLevels
{
    const string Folder = "Assets/Scenes/";
    const string CaptureFolder = "Assets/Art/Level Captures/";
    static readonly Color DoorColor = new Color(.9f, .7f, .1f);
    static readonly Color HazardColor = new Color(1f, .43f, .06f);
    static readonly Color NeonColor = new Color(.65f, .12f, 1f);
    static readonly Color GoalColor = new Color(.06f, .8f, 1f);

    [MenuItem("Tools/Puzzle/Generate All Levels")]
    public static void Generate()
    {
        Level(1, new[] {
            "#############", "#P....#.....#", "#####D#.#####", "#..N#.#R.R..#",
            "#.###.#.###.#", "#.#...#.#...#", "#.#D#####.###", "#.#.#...#R..#",
            "#.#.#D#.#.#.#", "#.#N..#.#N#.#", "#.#####.###.#", "#..........G#", "#############"
        }, 75);
        Level(2, new[] {
            "#############", "#P#.........#", "#D#.#####.#.#", "#.#.....#R#.#",
            "#D#####.#.#.#", "#.....#.#.#.#", "#####D#.#.#.#", "#..N#N#R#.#.#",
            "#.#.#.#.#.###", "#.#N#.#R#...#", "#.#.#.#####.#", "#.#........G#", "#############"
        }, 65);
        Level(3, new[] {
            "#############", "#P#.......#.#", "#D#####D#.#.#", "#...#...#.#.#",
            "###.#.###.#.#", "#.#...#R#..N#", "#.#####.###D#", "#..R#.......#",
            "#.###.#######", "#.#...#R.N..#", "#.#.#######.#", "#..........G#", "#############"
        }, 90);
        Winner();
        EditorBuildSettings.scenes = new[] {
            new EditorBuildSettingsScene(Folder + "Level_1.unity", true),
            new EditorBuildSettingsScene(Folder + "Level_2.unity", true),
            new EditorBuildSettingsScene(Folder + "Level_3.unity", true),
            new EditorBuildSettingsScene(Folder + "Winner.unity", true)
        };
        AssetDatabase.SaveAssets();
        Debug.Log("Generated Level 1, Level 2, Level 3 and Winner.");
    }

    [MenuItem("Tools/Puzzle/Capture Level Screenshots")]
    public static void CaptureLevelScreenshots()
    {
        Directory.CreateDirectory(CaptureFolder);
        for (int level = 1; level <= 3; level++)
        {
            string scenePath = Folder + "Level_" + level + ".unity";
            Scene captureScene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(scenePath);
            bool openedForCapture = !captureScene.IsValid() || !captureScene.isLoaded;
            if (openedForCapture)
                captureScene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            Camera camera = null;
            foreach (GameObject root in captureScene.GetRootGameObjects())
                if (root.CompareTag("MainCamera")) camera = root.GetComponent<Camera>();
            if (!camera) throw new System.Exception("Main camera missing in Level " + level);
            RenderTexture target = new RenderTexture(1280, 720, 24);
            Texture2D pixels = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            RenderTexture oldActive = RenderTexture.active;
            RenderTexture oldTarget = camera.targetTexture;
            try
            {
                camera.targetTexture = target;
                camera.Render();
                RenderTexture.active = target;
                pixels.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                pixels.Apply();
                File.WriteAllBytes(CaptureFolder + "Level_" + level + ".png", pixels.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = oldTarget;
                RenderTexture.active = oldActive;
                Object.DestroyImmediate(pixels);
                Object.DestroyImmediate(target);
                if (openedForCapture) EditorSceneManager.CloseScene(captureScene, true);
            }
        }
        AssetDatabase.Refresh();
        for (int level = 1; level <= 3; level++)
        {
            string path = CaptureFolder + "Level_" + level + ".png";
            TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.SaveAndReimport();
        }
        BuildWinnerCanvas();
        Debug.Log("Captured all three level screenshots.");
    }

    [MenuItem("Tools/Puzzle/Build Winner Canvas")]
    public static void BuildWinnerCanvas()
    {
        Winner();
        AssetDatabase.SaveAssets();
        Debug.Log("Winner canvas updated from level screenshots.");
    }

    static void Level(int number, string[] rows, float seconds)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Camera camera = CameraObject(number == 2 ? new Vector3(8, 26, -27) : new Vector3(-7, 27, -27), new Vector3(0, 0, 0));
        camera.orthographic = false;
        camera.fieldOfView = 57;
        LightObject();
        Color floorColor = number == 1 ? new Color(.025f, .045f, .09f)
            : number == 2 ? new Color(.065f, .025f, .085f) : new Color(.08f, .035f, .045f);
        Cube("Floor", new Vector3(0, -.55f, 0), new Vector3(27, 1, 27), floorColor, false);
        GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Player.prefab");
        GameObject neonPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Neon Wall.prefab");
        for (int z = 0; z < rows.Length; z++)
        for (int x = 0; x < rows[z].Length; x++)
        {
            char tile = rows[z][x];
            Vector3 p = new Vector3((x - 6) * 2, 0, (6 - z) * 2);
            if (tile == '#')
            {
                BuildWall(p, number, x, z);
            }
            else if (tile == 'D')
            {
                GameObject door = Cube("Sliding Gate", p + Vector3.up, new Vector3(2, 2, .45f), DoorColor, true);
                SlidingDoor animation = door.AddComponent<SlidingDoor>();
                animation.phaseOffset = ((x + z) % 3) * 1.4f;
            }
            else if (tile == 'P')
                Spawn(playerPrefab, p + Vector3.up * .6f, "Player");
            else if (tile == 'G') BlueBeacon(p);
            else if (tile == 'N')
            {
                GameObject hazard = Spawn(neonPrefab, p + Vector3.up, "Neon Hazard");
                foreach (Renderer renderer in hazard.GetComponentsInChildren<Renderer>()) renderer.sharedMaterial = Mat(NeonColor);
            }
            else if (tile == 'R') AmberRotor(p);
        }
        Canvas canvas = CanvasObject();
        string stageName = number == 1 ? "THE VAULT" : number == 2 ? "SHADOW ROUTE" : "THE CORE";
        TextMeshProUGUI title = Label(canvas.transform, stageName, new Vector2(0, 0), new Vector2(0, 0), new Vector2(30, 30), new Vector2(500, 70), 38, GoalColor);
        title.alignment = TextAlignmentOptions.Left;
        TimerPanel(canvas.transform);
        TextMeshProUGUI timer = Label(canvas.transform, "00:00", new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -63), new Vector2(200, 60), 40, Color.white);
        timer.alignment = TextAlignmentOptions.Center;
        LevelTimer levelTimer = canvas.gameObject.AddComponent<LevelTimer>();
        levelTimer.timeLimit = seconds;
        levelTimer.timerText = timer;
        EditorSceneManager.SaveScene(scene, Folder + "Level_" + number + ".unity");
    }

    static void Winner()
    {
        Scene previous = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
        UnityEngine.SceneManagement.SceneManager.SetActiveScene(scene);
        Camera camera = CameraObject(new Vector3(0, 0, -10), Vector3.zero);
        camera.backgroundColor = new Color(.025f, .03f, .08f);
        camera.clearFlags = CameraClearFlags.SolidColor;
        Canvas canvas = CanvasObject();
        RectTransform root = canvas.GetComponent<RectTransform>();
        Panel(root, "Midnight Backdrop", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            new Color(.018f, .025f, .075f));
        Panel(root, "Top Glow", new Vector2(.5f, 1), new Vector2(.5f, 1),
            new Vector2(0, -24), new Vector2(1150, 9), GoalColor);
        TextMeshProUGUI eyebrow = Label(root, "PUZZLE  /  COMPLETE", new Vector2(.5f, 1), new Vector2(.5f, 1),
            new Vector2(0, -72), new Vector2(900, 55), 29, new Color(.55f, .8f, 1f));
        eyebrow.alignment = TextAlignmentOptions.Center;
        TextMeshProUGUI heading = Label(root, "YOU WIN", new Vector2(.5f, 1), new Vector2(.5f, 1),
            new Vector2(0, -132), new Vector2(1100, 135), 112, GoalColor);
        heading.alignment = TextAlignmentOptions.Center;
        TextMeshProUGUI caption = Label(root, "THREE WORLDS. ONE VICTORY.", new Vector2(.5f, 1), new Vector2(.5f, 1),
            new Vector2(0, -268), new Vector2(1000, 65), 30, Color.white);
        caption.alignment = TextAlignmentOptions.Center;
        string[] names = { "THE VAULT", "SHADOW ROUTE", "THE CORE" };
        for (int i = 0; i < 3; i++) WinnerCard(root, i + 1, names[i], (i - 1) * 550);
        TextMeshProUGUI footer = Label(root, "LEVEL 01    /    LEVEL 02    /    LEVEL 03", new Vector2(.5f, 0), new Vector2(.5f, 0),
            new Vector2(0, 40), new Vector2(1200, 60), 25, new Color(.55f, .8f, 1f));
        footer.alignment = TextAlignmentOptions.Center;
        EditorSceneManager.SaveScene(scene, Folder + "Winner.unity");
        EditorSceneManager.CloseScene(scene, true);
        UnityEngine.SceneManagement.SceneManager.SetActiveScene(previous);
    }

    static void WinnerCard(RectTransform root, int level, string title, float x)
    {
        Panel(root, "Level " + level + " Card", new Vector2(.5f, .5f), new Vector2(.5f, .5f),
            new Vector2(x, -118), new Vector2(510, 450), new Color(.06f, .085f, .17f));
        Panel(root, "Card Accent", new Vector2(.5f, .5f), new Vector2(.5f, .5f),
            new Vector2(x, 109), new Vector2(510, 8), GoalColor);
        GameObject picture = new GameObject("Level " + level + " Screenshot", typeof(RectTransform), typeof(Image));
        picture.transform.SetParent(root, false);
        RectTransform rect = picture.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.anchoredPosition = new Vector2(x, -75);
        rect.sizeDelta = new Vector2(470, 265);
        Image display = picture.GetComponent<Image>();
        display.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(CaptureFolder + "Level_" + level + ".png");
        display.preserveAspect = true;
        display.color = display.sprite ? Color.white : new Color(.1f, .15f, .25f);
        TextMeshProUGUI label = Label(root, "0" + level + "  /  " + title,
            new Vector2(.5f, .5f), new Vector2(.5f, .5f),
            new Vector2(x, -293), new Vector2(470, 58), 27, Color.white);
        label.alignment = TextAlignmentOptions.Center;
    }

    static Image Panel(Transform parent, string name, Vector2 min, Vector2 max,
        Vector2 position, Vector2 size, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Image panel = obj.GetComponent<Image>();
        panel.color = color;
        return panel;
    }

    static GameObject Spawn(GameObject prefab, Vector3 position, string name)
    {
        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        obj.name = name;
        obj.transform.position = position;
        return obj;
    }

    static void BuildWall(Vector3 position, int level, int x, int z)
    {
        float height = level == 3 ? 2.6f : 2.1f;
        Color stone = level == 1 ? new Color(.08f, .18f, .27f)
            : level == 2 ? new Color(.22f, .09f, .3f) : new Color(.28f, .08f, .12f);
        Color accent = level == 1 ? new Color(.08f, .7f, 1f)
            : level == 2 ? new Color(.8f, .25f, 1f) : new Color(1f, .45f, .1f);
        Cube("Maze Wall", position + Vector3.up * height / 2f,
            new Vector3(2, height, 2), stone, true);
        if (level == 1)
            Cube("Light Rail", position + new Vector3(0, height + .07f, 0),
                new Vector3(1.85f, .12f, .18f), accent, false);
        else if (level == 2 && (x + z) % 2 == 0)
        {
            GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.name = "Violet Column Cap";
            pillar.transform.position = position + new Vector3(0, height + .12f, 0);
            pillar.transform.localScale = new Vector3(.65f, .12f, .65f);
            Object.DestroyImmediate(pillar.GetComponent<Collider>());
            pillar.GetComponent<Renderer>().sharedMaterial = Mat(accent);
        }
        else if (level == 3 && (x + z) % 2 == 0)
            Cube("Ember Battlement", position + new Vector3(0, height + .18f, 0),
                new Vector3(.7f, .36f, .7f), accent, false);
    }

    static void TimerPanel(Transform parent)
    {
        GameObject panel = new GameObject("Timer Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1f);
        rect.pivot = new Vector2(.5f, 1f);
        rect.anchoredPosition = new Vector2(0, -16);
        rect.sizeDelta = new Vector2(255, 112);
        panel.GetComponent<Image>().color = new Color(.02f, .025f, .09f, .85f);
        TextMeshProUGUI caption = Label(parent, "TIME LEFT", new Vector2(.5f, 1), new Vector2(.5f, 1),
            new Vector2(0, -25), new Vector2(200, 38), 21, GoalColor);
        caption.alignment = TextAlignmentOptions.Center;
    }

    static void AmberRotor(Vector3 position)
    {
        GameObject root = new GameObject("Amber Rotor Hazard");
        root.transform.position = position + Vector3.up;
        BoxCollider hitbox = root.AddComponent<BoxCollider>();
        hitbox.isTrigger = true;
        hitbox.size = new Vector3(1.6f, 1.8f, 1.6f);
        MovingObstacle moving = root.AddComponent<MovingObstacle>();
        moving.moveDistance = 0.7f;
        moving.moveSpeed = 1.2f;
        moving.rotationSpeed = 130f;

        for (int i = 0; i < 4; i++)
        {
            GameObject blade = Shape(PrimitiveType.Cylinder, "Rotor Arm", root.transform,
                Vector3.zero, new Vector3(.22f, .85f, .22f), HazardColor);
            blade.transform.localRotation = Quaternion.Euler(0, 0, i * 45f);
        }
        Shape(PrimitiveType.Sphere, "Amber Core", root.transform,
            Vector3.zero, new Vector3(.65f, .65f, .65f), new Color(1f, .8f, .2f));
    }

    static void BlueBeacon(Vector3 position)
    {
        GameObject root = new GameObject("Blue Beacon Exit");
        root.transform.position = position;
        BoxCollider trigger = root.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.center = Vector3.up;
        trigger.size = new Vector3(1.8f, 2f, 1.8f);
        root.AddComponent<EndObject>();
        Shape(PrimitiveType.Cylinder, "Beacon Base", root.transform,
            new Vector3(0, .25f, 0), new Vector3(1.2f, .25f, 1.2f), GoalColor);
        Shape(PrimitiveType.Cylinder, "Beacon Stem", root.transform,
            new Vector3(0, 1, 0), new Vector3(.25f, .65f, .25f), new Color(.1f, .4f, 1f));
        Shape(PrimitiveType.Sphere, "Beacon Orb", root.transform,
            new Vector3(0, 1.9f, 0), new Vector3(1.1f, 1.1f, 1.1f), GoalColor);
    }

    static GameObject Shape(PrimitiveType primitive, string name, Transform parent,
        Vector3 position, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(primitive);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.GetComponent<Renderer>().sharedMaterial = Mat(color);
        return obj;
    }

    static GameObject Cube(string name, Vector3 position, Vector3 scale, Color color, bool collider)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        if (!collider) Object.DestroyImmediate(obj.GetComponent<Collider>());
        obj.GetComponent<Renderer>().sharedMaterial = Mat(color);
        return obj;
    }

    static Material Mat(Color color)
    {
        string key = ColorUtility.ToHtmlStringRGB(color);
        string path = "Assets/Mats/Generated_" + key + ".mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat) return mat;
        mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", color * .7f);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static Camera CameraObject(Vector3 position, Vector3 target)
    {
        GameObject obj = new GameObject("Main Camera");
        obj.tag = "MainCamera";
        obj.transform.position = position;
        obj.transform.LookAt(target);
        Camera camera = obj.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(.04f, .05f, .1f);
        obj.AddComponent<AudioListener>();
        return camera;
    }

    static void LightObject()
    {
        GameObject obj = new GameObject("Directional Light");
        obj.transform.rotation = Quaternion.Euler(50, -30, 0);
        Light light = obj.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.4f;
    }

    static Canvas CanvasObject()
    {
        GameObject obj = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = obj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        obj.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        obj.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        return canvas;
    }

    static TextMeshProUGUI Label(Transform parent, string value, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, int fontSize, Color color)
    {
        GameObject obj = new GameObject(value, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = anchorMin;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        TextMeshProUGUI text = obj.GetComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = fontSize;
        text.color = color;
        return text;
    }
}
