using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System;
using System.IO;
using UnityEngine.Rendering;

public static class AndroidBuildSettings
{
    // GitHub Actions entry point
    public static void BuildAndroidWithScenes()
    {
        NirmalProjectSetup.CreateScenes();
        EnsureRuntimeShadersIncluded();
        BuildAPK();
    }

    // Runtime-created materials have no scene/material asset reference. Preserve
    // fallback shaders in GraphicsSettings so Android shader stripping keeps them.
    static void EnsureRuntimeShadersIncluded()
    {
        UnityEngine.Object[] settingsAssets =
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
        if (settingsAssets == null || settingsAssets.Length == 0)
            throw new Exception("Could not load ProjectSettings/GraphicsSettings.asset.");

        SerializedObject graphicsSettings = new SerializedObject(settingsAssets[0]);
        SerializedProperty includedShaders =
            graphicsSettings.FindProperty("m_AlwaysIncludedShaders");
        if (includedShaders == null || !includedShaders.isArray)
            throw new Exception("Always Included Shaders setting was not found.");

        string[] required = { "Standard", "Unlit/Color" };
        foreach (string shaderName in required)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null)
                throw new Exception("Required runtime shader not found: " + shaderName);

            bool alreadyIncluded = false;
            for (int i = 0; i < includedShaders.arraySize; i++)
            {
                if (includedShaders.GetArrayElementAtIndex(i).objectReferenceValue == shader)
                {
                    alreadyIncluded = true;
                    break;
                }
            }

            if (!alreadyIncluded)
            {
                int index = includedShaders.arraySize;
                includedShaders.InsertArrayElementAtIndex(index);
                includedShaders.GetArrayElementAtIndex(index).objectReferenceValue = shader;
            }
        }

        graphicsSettings.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        Debug.Log("Runtime fallback shaders preserved in GraphicsSettings.");
    }

    [MenuItem("NIRMAL STRIKE 3D/Build Android APK")]
    public static void BuildAPK()
    {
        // A third-person shooter uses a proper landscape layout on phones.
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;

        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel35;

        string[] scenes =
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/GameScene.unity"
        };

        foreach (string scene in scenes)
        {
            if (!File.Exists(scene))
            {
                Debug.LogError("Missing scene: " + scene);
                throw new Exception("Scene generation failed.");
            }
        }

        Directory.CreateDirectory("Build");

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Build/NIRMAL-Strike-3D.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);

        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Android APK build failed: " + report.summary.result);

        Debug.Log("APK created successfully with Android target API 35!");
    }
}