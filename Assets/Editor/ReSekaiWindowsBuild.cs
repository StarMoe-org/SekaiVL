using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

public static class ReSekaiWindowsBuild
{
    public static void Run()
    {
        var arguments = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(arguments, "-resekaiExe");
        string destination = Path.GetFullPath(index >= 0 && index + 1 < arguments.Length
            ? arguments[index + 1] : "Build/Windows/ReSekaiVL.exe");
        bool isRelease = Array.IndexOf(arguments, "-release") >= 0;

        Directory.CreateDirectory(Path.GetDirectoryName(destination));

        // Standalone Windows x64 — Mono backend + OpenGLCore (required for GLES3-reconstructed Sekai shaders)
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.Mono2x);
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64, new[] { GraphicsDeviceType.OpenGLCore });
        PlayerSettings.defaultIsNativeResolution = false;
        PlayerSettings.defaultScreenWidth = 1600;
        PlayerSettings.defaultScreenHeight = 900;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = true;
        PlayerSettings.stripEngineCode = false;

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
            locationPathName = destination,
            target = BuildTarget.StandaloneWindows64,
            options = isRelease ? BuildOptions.None : BuildOptions.Development
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException("Windows 构建失败：" + report.summary.result);
    }
}
