
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CreateMainMenuScene
{
    [MenuItem("NIRMAL STRIKE 3D/Create Main Menu")]
    public static void CreateScene()
    {
        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        GameObject camera = new GameObject("Main Camera");
        Camera cam = camera.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.08f, 0.15f);
        camera.transform.position = new Vector3(0, 0, -10);

        GameObject light = new GameObject("Main Light");
        light.AddComponent<Light>().type = LightType.Directional;

        GameObject canvasObject = new GameObject("Main Menu Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject title = new GameObject("Game Title");
        title.transform.SetParent(canvasObject.transform, false);

        Text titleText = title.AddComponent<Text>();
        titleText.text = "NIRMAL STRIKE 3D";
        titleText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        titleText.fontSize = 48;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.color = Color.white;

        RectTransform rect = title.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.1f, 0.65f);
        rect.anchorMax = new Vector2(0.9f, 0.85f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        EditorSceneManager.SaveScene(
            scene,
            "Assets/Scenes/MainMenu.unity"
        );

        Debug.Log("NIRMAL STRIKE 3D Main Menu Created!");
    }
}
