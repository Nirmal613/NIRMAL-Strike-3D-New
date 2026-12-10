
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

public static class NirmalProjectSetup
{
    [MenuItem("NIRMAL STRIKE 3D/Create Complete Prototype Scenes")]
    public static void CreateScenes()
    {
        Directory.CreateDirectory("Assets/Scenes");

        CreateMenuScene();
        CreateGameScene();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/GameScene.unity", true)
        };

        Debug.Log("NIRMAL STRIKE 3D prototype scenes created.");
    }

    static void CreateMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        SetupCamera();

        GameObject canvasGO = new GameObject("Menu Canvas");

        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        GameObject title = new GameObject(
            "Title",
            typeof(RectTransform),
            typeof(Text)
        );

        title.transform.SetParent(canvasGO.transform, false);

        Text text = title.GetComponent<Text>();
        text.text = "NIRMAL STRIKE 3D";
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 42;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;

        RectTransform rect = title.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.05f, 0.55f);
        rect.anchorMax = new Vector2(0.95f, 0.8f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        GameObject start = new GameObject(
            "Start Instructions",
            typeof(RectTransform),
            typeof(Text)
        );

        start.transform.SetParent(canvasGO.transform, false);

        Text startText = start.GetComponent<Text>();
        startText.text = "Open GameScene to play prototype";
        startText.font = text.font;
        startText.fontSize = 22;
        startText.alignment = TextAnchor.MiddleCenter;
        startText.color = Color.yellow;

        RectTransform sr = start.GetComponent<RectTransform>();
        sr.anchorMin = new Vector2(0.05f, 0.35f);
        sr.anchorMax = new Vector2(0.95f, 0.5f);
        sr.offsetMin = Vector2.zero;
        sr.offsetMax = Vector2.zero;

        EditorSceneManager.SaveScene(
            scene,
            "Assets/Scenes/MainMenu.unity"
        );
    }

    static void CreateGameScene()
    {
        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        SetupCamera();

        GameObject light = new GameObject("Directional Light");

        Light l = light.AddComponent<Light>();
        l.type = LightType.Directional;

        light.transform.rotation =
            Quaternion.Euler(50, -30, 0);

        GameObject floor = GameObject.CreatePrimitive(
            PrimitiveType.Plane
        );

        floor.name = "Arena Floor";
        floor.transform.localScale = new Vector3(5, 1, 5);

        GameObject player = GameObject.CreatePrimitive(
            PrimitiveType.Capsule
        );

        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0, 1, -6);
        player.AddComponent<NirmalPrototypePlayer>();

        for (int i = 0; i < 3; i++)
        {
            GameObject enemy = GameObject.CreatePrimitive(
                PrimitiveType.Capsule
            );

            enemy.name = "Enemy_" + (i + 1);

            enemy.transform.position =
                new Vector3((i - 1) * 4, 1, 5);

            enemy.GetComponent<Renderer>().sharedMaterial =
                MakeMaterial(new Color(0.7f, 0.12f, 0.12f));

            enemy.AddComponent<NirmalPrototypeEnemy>();
        }

        GameObject manager = new GameObject("Game Manager");
        manager.AddComponent<NirmalPrototypeGameManager>();

        Camera.main.transform.position =
            new Vector3(0, 8, -13);

        Camera.main.transform.rotation =
            Quaternion.Euler(25, 0, 0);

        EditorSceneManager.SaveScene(
            scene,
            "Assets/Scenes/GameScene.unity"
        );
    }

    static void SetupCamera()
    {
        GameObject camera = new GameObject("Main Camera");

        camera.tag = "MainCamera";

        Camera cam = camera.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.08f, 0.12f, 0.18f);

        camera.AddComponent<AudioListener>();

        camera.transform.position = new Vector3(0, 7, -12);
        camera.transform.rotation = Quaternion.Euler(25, 0, 0);
    }

    static Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Standard");

        Material material = new Material(shader);
        material.color = color;

        return material;
    }
}
