using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

public static class AndroidBuildSettings
{
    [MenuItem("NIRMAL STRIKE 3D/Build Android APK")]
    public static void BuildAPK()
    {
        string[] scenes =
        {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/GameScene.unity"
        };

        foreach (string scene in scenes)
        {
            if (!File.Exists(scene))
            {
                Debug.LogError("Missing scene: " + scene + ". Run Create Complete Prototype Scenes first.");
                return;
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
        if (report.summary.result == BuildResult.Succeeded)
            Debug.Log("APK created: Build/NIRMAL-Strike-3D.apk");
        else
            Debug.LogError("APK build failed: " + report.summary.result);
    }
}
