using UnityEditor;
using UnityEngine;

public class WebGLBuilder
{
    public static void Build()
    {
        string[] scenes = { "Assets/Scenes/InterviewScene.unity" };
        string outputPath = "../frontend/public/unity";
        
        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };

        // Set WebGL exception support
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.FullWithoutStacktrace;
        PlayerSettings.WebGL.template = "APPLICATION:Default";

        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log("[WebGLBuilder] Build succeeded! Output: " + outputPath);
        }
        else
        {
            Debug.LogError("[WebGLBuilder] Build failed: " + report.summary.result);
        }
    }
}
