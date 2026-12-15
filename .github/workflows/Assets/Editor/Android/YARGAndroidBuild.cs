#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class YARGAndroidBuild
{
    public static void BuildArm64()
    {
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApi24;
        PlayerSettings.runInBackground = true;

        string[] scenes = Array.ConvertAll(EditorBuildSettings.scenes, s => s.path);
        if (scenes.Length == 0) throw new Exception("Tidak ada scene aktif di Build Settings.");

        string output = "Build/Android/YARG-POCO-X3-Pro.apk";
        Directory.CreateDirectory(Path.GetDirectoryName(output));

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = output,
            target = BuildTarget.Android,
            options = BuildOptions.None
        });

        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Build gagal: " + report.summary.result);
    }
}
#endif
