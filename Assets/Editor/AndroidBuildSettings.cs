using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

public static class AndroidBuildSettings
{
    // GitHub Actions entry point
    public static void BuildAndroidWithScenes()
    {
        NirmalProjectSetup.CreateScenes();
        BuildAPK();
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
