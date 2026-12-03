using System;
using System.IO;
using System.Linq;
using ReSekai;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Windows x64 build: <c>-executeMethod ReSekaiWindowsBuild.Run [-out Build/Windows/SekaiVL.exe] [-release]</c>.</summary>
public static class ReSekaiWindowsBuild
{
	public static void Run()
	{
		ReSekaiApp.Info app = ReSekaiBuild.App();
		string destination = Path.GetFullPath(ReSekaiBuild.Arg("-out") ?? $"Build/Windows/{app.Product}.exe");
		Directory.CreateDirectory(Path.GetDirectoryName(destination));

		// Mono + OpenGLCore, which the converted GLES3 shaders of the official bundles need.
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

		ReSekaiBuild.Build(destination, BuildTarget.StandaloneWindows64);
	}
}

/// <summary>Android arm64 APK: <c>-executeMethod ReSekaiAndroidBuild.Run [-out Build/Android/SekaiVL.apk] [-release]</c>.</summary>
public static class ReSekaiAndroidBuild
{
	public static void Run()
	{
		ReSekaiApp.Info app = ReSekaiBuild.App();
		string destination = Path.GetFullPath(ReSekaiBuild.Arg("-out") ?? $"Build/Android/{app.Product}.apk");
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
		PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, app.AndroidId);
		PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
		PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
		PlayerSettings.stripEngineCode = false;
		EditorUserBuildSettings.buildAppBundle = false;

		// Release key from the environment (RESEKAI_ANDROID_KEYSTORE, _KEYSTORE_PASS, _KEY_ALIAS, _KEY_PASS), never from the
		// repository; without it the APK gets the debug key. The path is cleared again so it is not saved in ProjectSettings.
		string keystore = Environment.GetEnvironmentVariable("RESEKAI_ANDROID_KEYSTORE");
		bool signed = !string.IsNullOrEmpty(keystore);
		PlayerSettings.Android.useCustomKeystore = signed;
		if (signed)
		{
			PlayerSettings.Android.keystoreName = keystore;
			PlayerSettings.Android.keystorePass = Environment.GetEnvironmentVariable("RESEKAI_ANDROID_KEYSTORE_PASS");
			PlayerSettings.Android.keyaliasName = Environment.GetEnvironmentVariable("RESEKAI_ANDROID_KEY_ALIAS");
			PlayerSettings.Android.keyaliasPass = Environment.GetEnvironmentVariable("RESEKAI_ANDROID_KEY_PASS");
		}
		Debug.Log("[ReSekaiAndroidBuild] signing: " + (signed ? "release key " + PlayerSettings.Android.keyaliasName : "debug key"));
		try
		{
			ReSekaiBuild.Build(destination, BuildTarget.Android);
		}
		finally
		{
			PlayerSettings.Android.useCustomKeystore = false;
			PlayerSettings.Android.keystoreName = PlayerSettings.Android.keystorePass = string.Empty;
			PlayerSettings.Android.keyaliasName = PlayerSettings.Android.keyaliasPass = string.Empty;
		}
	}
}

internal static class ReSekaiBuild
{
	/// <summary>The app this project builds; company and product name must match <see cref="ReSekaiApp.All"/>.</summary>
	public static ReSekaiApp.Info App()
	{
		ReSekaiApp.Info app = ReSekaiApp.Find(PlayerSettings.productName);
		if (app == null || PlayerSettings.companyName != ReSekaiApp.Company)
		{
			throw new InvalidOperationException(
				$"ProjectSettings 的公司名/产品名 '{PlayerSettings.companyName}' / '{PlayerSettings.productName}' 不是 ReSekai 的程序");
		}
		return app;
	}

	public static string Arg(string name)
	{
		string[] arguments = Environment.GetCommandLineArgs();
		int index = Array.IndexOf(arguments, name);
		return index >= 0 && index + 1 < arguments.Length ? arguments[index + 1] : null;
	}

	public static void Build(string destination, BuildTarget target)
	{
		bool isRelease = Array.IndexOf(Environment.GetCommandLineArgs(), "-release") >= 0;
		BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
		{
			scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
			locationPathName = destination,
			target = target,
			options = isRelease ? BuildOptions.None : BuildOptions.Development
		});
		if (report.summary.result != BuildResult.Succeeded)
		{
			throw new InvalidOperationException($"{target} 构建失败：{report.summary.result}");
		}
	}
}
