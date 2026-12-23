using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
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

    // Runtime-created materials have no scene/material asset reference. Android
    // shader stripping can therefore remove Standard and render every surface pink.
    // Keep the fallback shaders in the player build before BuildPipeline runs.
    static void EnsureRuntimeShadersIncluded()
    {
        var included = new List<Shader>(GraphicsSettings.alwaysIncludedShaders);
        string[] required = { "Standard", "Unlit/Color" };
        foreach (string shaderName in required)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null)
                throw new System.Exception("Required runtime shader not found: " + shaderName);
            if (!included.Contains(shader)) included.Add(shader);
        }
        GraphicsSettings.alwaysIncludedShaders = included.ToArray();
        AssetDatabase.SaveAssets();
        Debug.Log("Runtime fallback shaders added to Always Included Shaders.");
    }

    [MenuItem("NIRMAL STRIKE 3D/Build Android APK")]
    public static void BuildAPK()
    {
        // Explicitly target a modern Android SDK so recent Android versions
        // do not reject the APK as being built for an obsolete Android release.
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
                throw new System.Exception("Scene generation failed.");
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
            throw new System.Exception("Android APK build failed: " + report.summary.result);

        Debug.Log("APK created successfully with Android target API 35!");
    }
}
