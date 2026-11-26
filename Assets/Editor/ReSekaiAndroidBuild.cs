using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class ReSekaiAndroidBuild
{
    public static void Run()
    {
        var arguments = Environment.GetCommandLineArgs();
        int index = Array.IndexOf(arguments, "-resekaiApk");
        string destination = Path.GetFullPath(index >= 0 && index + 1 < arguments.Length
            ? arguments[index + 1] : "Build/Android/ReSekai.apk");
        Directory.CreateDirectory(Path.GetDirectoryName(destination));

#if UNITY_ANDROID
        string sdk = Environment.GetEnvironmentVariable("RESEKAI_LOCAL_ANDROID_SDK");
        if (!string.IsNullOrEmpty(sdk))
        {
            string normalizedSdk = sdk.Replace('\\', '/');
            EditorPrefs.SetString("AndroidSdkRoot", normalizedSdk);
            EditorPrefs.SetBool("SdkUseEmbedded", false);
            UnityEditor.Android.AndroidExternalToolsSettings.sdkRootPath = normalizedSdk;
        }
#endif
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,
            Environment.GetEnvironmentVariable("RESEKAI_ANDROID_ID") ?? "com.metamiku.resekai.virtuallive");
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.stripEngineCode = false;
        PlayerSettings.Android.useCustomKeystore = false;
        EditorUserBuildSettings.buildAppBundle = false;

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
            locationPathName = destination,
            target = BuildTarget.Android,
            options = Array.IndexOf(arguments, "-release") >= 0 ? BuildOptions.None : BuildOptions.Development
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException("Android 构建失败：" + report.summary.result);
    }
}
