using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

public static class ObservatoryWeb
{
    const string Folder = "Builds/WebGL";
    const string Scene = "Assets/Scenes/Astral Observatory.unity";

    [MenuItem("Build/Astral Observatory/Build WebGL")]
    public static void Build() => Export(BuildOptions.None);

    [MenuItem("Build/Astral Observatory/Build and Play in Browser")]
    static void Play() => Export(BuildOptions.AutoRunPlayer);

    static void Export(BuildOptions options)
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            throw new UnityEditor.Build.BuildFailedException("Install Web Build Support in Unity Hub.");
        if (!Application.isBatchMode && !UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL &&
            !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            throw new UnityEditor.Build.BuildFailedException("Switch to Web in File > Build Profiles and try again.");

        PlayerSettings.WebGL.template = "PROJECT:Observatory";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.initialMemorySize = 128;
        Directory.CreateDirectory(Folder);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes = new[] { Scene },
            target = BuildTarget.WebGL,
            locationPathName = Folder,
            options = options
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new UnityEditor.Build.BuildFailedException("WebGL export failed. See the Console for details.");
        Debug.Log("Astral Observatory exported to " + Path.GetFullPath(Folder));
    }
}
