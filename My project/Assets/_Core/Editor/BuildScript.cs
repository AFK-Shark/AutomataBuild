using UnityEngine;
using UnityEditor;
using System;
using System.Linq;

public class BuildScript : MonoBehaviour
{
    [MenuItem("Build/Build All")]
    public static void BuildAll()
    {
        try
        {
            BuildWindows();

            BuildAndroid();

            BuildWebGL();
        }
        catch (Exception e)
        {
            throw;
        }
    }

    [MenuItem("Build/Windows")]
    public static void BuildWindows()
    {
        string[] scenePaths = GetEnabledScenePaths();

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenePaths,
            locationPathName = $"Builds/Windows/Game_{DateTime.Now:yyyyMMdd_HHmm}.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildPipeline.BuildPlayer(options);
    }

    [MenuItem("Build/Android")]
    public static void BuildAndroid()
    {
        string[] scenePaths = GetEnabledScenePaths();

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenePaths,
            locationPathName = $"Builds/Android/Game_{DateTime.Now:yyyyMMdd_HHmm}.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildPipeline.BuildPlayer(options);
        Debug.Log($"Building for Android completed: {options.locationPathName}");
    }
    [MenuItem("Build/WebGL")]
    public static void BuildWebGL()
    {
        string[] scenePaths = GetEnabledScenePaths();

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenePaths,
            locationPathName = $"Builds/WebGL/{DateTime.Now:yyyyMMdd_HHmm}",
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildPipeline.BuildPlayer(options);
    }
    private static string[] GetEnabledScenePaths()
    {
        return EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();
    }
}