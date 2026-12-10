
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class NirmalProjectSetup
{
    [MenuItem("NIRMAL STRIKE 3D/Create Complete Prototype Scenes")]
    public static void CreateScenes()
    {
        Directory.CreateDirectory("Assets/Scenes");

        CreateEmptyScene("Assets/Scenes/MainMenu.unity");
        CreateEmptyScene("Assets/Scenes/GameScene.unity");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(
                "Assets/Scenes/MainMenu.unity", true
            ),
            new EditorBuildSettingsScene(
                "Assets/Scenes/GameScene.unity", true
            )
        };

        Debug.Log("NIRMAL STRIKE 3D scenes created successfully.");
    }

    static void CreateEmptyScene(string path)
    {
        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        EditorSceneManager.SaveScene(scene, path);
    }
}
