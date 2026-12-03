
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class AndroidBuildSettings
{
    [MenuItem("NIRMAL STRIKE 3D/Build Android APK")]
    public static void BuildAPK()
    {
        string[] scenes = new string[0];

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Build/NIRMAL-Strike-3D.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);

        if (report.summary.result == BuildResult.Succeeded)
            Debug.Log("NIRMAL STRIKE 3D APK Build Successful!");
        else
            Debug.LogError("APK Build Failed!");
    }
}
