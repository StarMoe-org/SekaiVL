using System;
using System.IO;
using UnityEngine;

namespace ReSekai
{
	/// <summary>
	/// Where the ReSekai apps keep files. Internal storage is under the company folder "ReSekai"
	/// (Windows: %USERPROFILE%\AppData\LocalLow\ReSekai\&lt;product&gt;, settings in HKCU\Software\ReSekai\&lt;product&gt;);
	/// files made for the user go to the system folders under the product name (Videos\SekaiVL; on a Mac
	/// ~/Movies/SekaiVL, ~/Documents/SekaiCP, ~/Pictures/SekaiMV).
	/// </summary>
	public static class ReSekaiPaths
	{
		private static string appData;
		private static string replaysOverride;
		private static string sandboxRoot;
		private static bool isSandbox;
		private static bool isolationRequested;
		private static string replaysError;
		private static bool replaysResolved;

		/// <summary>This app's own folder (Application.persistentDataPath). First read on the main thread (done at startup).</summary>
		public static string AppData => appData ?? (appData = Application.persistentDataPath);

		private static StringComparison PathComparison =>
			Path.DirectorySeparatorChar == '\\'
			|| Application.platform == RuntimePlatform.OSXEditor
			|| Application.platform == RuntimePlatform.OSXPlayer
				? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Init()
		{
			appData = null;
			replaysOverride = null;
			sandboxRoot = null;
			isSandbox = false;
			isolationRequested = false;
			replaysError = null;
			replaysResolved = false;
			Application.quitting -= CleanupSandbox;
			_ = AppData;
#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
			lock (macFolders) macFolders.Clear();
#endif
			ResolveReplaysOverride();
		}

		private static void CleanupSandbox()
		{
			string root = sandboxRoot;
			sandboxRoot = null;
			Application.quitting -= CleanupSandbox;
			if (string.IsNullOrEmpty(root)) return;
			try
			{
				if (Directory.Exists(root)) Directory.Delete(root, true);
				string parent = Path.GetDirectoryName(root);
				if (!string.IsNullOrEmpty(parent) && Directory.Exists(parent) && Directory.GetFileSystemEntries(parent).Length == 0)
					Directory.Delete(parent);
			}
			catch (Exception) { }
		}

		/// <summary>Validates a remote/CLI output directory: rooted full path, no embedded quotes or control characters.</summary>
		public static string ValidateOutputDirectory(string raw, out string error)
		{
			error = null;
			if (string.IsNullOrWhiteSpace(raw)) { error = "目录路径不能为空"; return null; }
			for (int i = 0; i < raw.Length; i++)
			{
				if (raw[i] == '"' || char.IsControl(raw[i])) { error = "目录路径不能包含双引号或控制字符"; return null; }
			}
			string t = raw.Trim();
			bool abs = Path.DirectorySeparatorChar == '\\'
				? (t.Length >= 3 && ((char.IsLetter(t[0]) && t[1] == ':' && (t[2] == '\\' || t[2] == '/')) || (t[0] == '\\' && t[1] == '\\' && t[2] != '\\')))
				: (t.Length > 0 && t[0] == '/');
			if (!abs) { error = $"目录路径必须是完整绝对路径：{t}"; return null; }
			try { return NormalizeDir(t); }
			catch (Exception ex) { error = $"无效的目录路径 '{t}'：{ex.Message}"; return null; }
		}

		private static void FailIsolation(string msg)
		{
			CleanupSandbox();
			isolationRequested = true;
			replaysOverride = null;
			isSandbox = false;
			replaysError = msg;
			replaysResolved = true;
			Debug.LogError($"[ReSekaiPaths] {msg}");
		}

		private static void ResolveReplaysOverride()
		{
			if (replaysResolved) return;
			string raw = null;
			bool sandbox = false, dirFlag = false;
			string[] args = ReSekaiRemote.CommandLine();
			for (int i = 0; i < args.Length; i++)
			{
				if (args[i] == "-replays-sandbox") sandbox = true;
				else if (args[i] == "-replays-dir")
				{
					dirFlag = true;
					raw = (i + 1 < args.Length && !string.IsNullOrWhiteSpace(args[i + 1]) && !args[i + 1].StartsWith("-", StringComparison.Ordinal))
						? args[++i].Trim() : null;
				}
			}
			if (sandbox)
			{
				isolationRequested = true;
				string root = Path.Combine(Cache, "remote", ReSekaiApp.Product, "sandbox", Guid.NewGuid().ToString("N").Substring(0, 8));
				sandboxRoot = root;
				try
				{
					string dir = Path.Combine(root, "replays");
					Directory.CreateDirectory(dir);
					replaysOverride = NormalizeDir(dir);
					isSandbox = true;
					replaysResolved = true;
					Application.quitting -= CleanupSandbox;
					Application.quitting += CleanupSandbox;
					Debug.Log($"[ReSekaiPaths] replays sandbox enabled: {replaysOverride}");
				}
				catch (Exception ex) { FailIsolation($"无法创建隔离沙盒目录：{ex.Message}"); }
				return;
			}
			if (dirFlag)
			{
				if (string.IsNullOrWhiteSpace(raw)) { FailIsolation("-replays-dir 缺少有效的目录路径参数"); return; }
			}
			else
			{
				string env = Environment.GetEnvironmentVariable("RESEKAI_REPLAYS_DIR");
				if (env != null && env.Length > 0)
				{
					raw = env.Trim();
					if (string.IsNullOrWhiteSpace(raw)) { FailIsolation("环境变量 RESEKAI_REPLAYS_DIR 为空白字符串"); return; }
				}
			}
			if (string.IsNullOrWhiteSpace(raw)) { replaysResolved = true; return; }

			isolationRequested = true;
			string normalized = ValidateOutputDirectory(raw, out string dirErr);
			if (normalized == null) { FailIsolation($"无效的 replays 隔离目录：{dirErr}"); return; }
			if (string.Equals(normalized, NormalizeDir(Path.Combine(AppData, "replays")), PathComparison))
			{
				FailIsolation("replays 隔离目录不能与默认用户 replays 目录相同");
				return;
			}
			try
			{
				Directory.CreateDirectory(normalized);
				replaysOverride = normalized;
				replaysResolved = true;
				Debug.Log($"[ReSekaiPaths] replays dir override: {replaysOverride}");
			}
			catch (Exception ex) { FailIsolation($"无法准备 replays 隔离目录 '{raw}'：{ex.Message}"); }
		}

		/// <summary>True whenever isolation was requested via CLI/env (even if setup failed closed), so host resume bookmarks never touch user prefs.</summary>
		public static bool IsIsolationRequested { get { ResolveReplaysOverride(); return isolationRequested; } }

		/// <summary>True when <see cref="Replays"/> points to an active isolated directory.</summary>
		public static bool IsReplaysIsolated { get { ResolveReplaysOverride(); return replaysError == null && (isSandbox || replaysOverride != null); } }

		private static string NormalizeDir(string path)
		{
			string full = Path.GetFullPath(path.Trim());
			int rootLen = Path.GetPathRoot(full)?.Length ?? 0;
			return full.Length > rootLen ? full.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) : full;
		}

		/// <summary>
		/// Folder shared by all ReSekai apps on this computer (LocalLow\ReSekai\Shared): settings.json, and by default
		/// the download cache. Android keeps it inside the app, apps there cannot share files.
		/// </summary>
		public static string Shared
		{
			get
			{
#if (UNITY_ANDROID || UNITY_WEBGL) && !UNITY_EDITOR
				return Path.Combine(AppData, "Shared");
#else
				return Path.Combine(Path.GetDirectoryName(AppData.TrimEnd('/', '\\')), "Shared");
#endif
			}
		}

		/// <summary>Root of the shared download cache: Shared, or the folder chosen in the settings.</summary>
		public static string Cache => ReSekaiCache.Root;

		/// <summary>Encrypted asset manifests, one file per asset version.</summary>
		public static string Manifest => Path.Combine(Cache, "manifest");

		/// <summary>Master data JSON (plain, as downloaded), one folder per data version.</summary>
		public static string Master => Path.Combine(Cache, "master");

		/// <summary>
		/// Downloaded bundles, one file per bundle version (see <see cref="BundleFile"/>). In the browser they only live
		/// for the session: the HTTP cache keeps them between visits (<see cref="ReSekaiWeb"/>).
		/// </summary>
		public static string Bundles => ReSekaiWeb.Active ? ReSekaiWeb.SessionFolder + "/bundles" : Path.Combine(Cache, "bundles");

		/// <summary>Bundles converted for desktop GPUs.</summary>
		public static string Patched => ReSekaiWeb.Active ? ReSekaiWeb.SessionFolder + "/patched" : Path.Combine(Cache, "patched");

		/// <summary>
		/// File of one bundle version: the game's cache folder and file name plus the version hash, so apps and versions
		/// never overwrite a file another app has open.
		/// </summary>
		public static string BundleFile(string cacheDirectoryName, string cacheFileName, string hash, uint crc)
		{
			string version = string.IsNullOrEmpty(hash) ? crc.ToString("x8") : hash;
			string name = cacheFileName + "." + version;
			return string.IsNullOrEmpty(cacheDirectoryName) ? Bundles + "/" + name : Bundles + "/" + cacheDirectoryName + "/" + name;
		}

		/// <summary>This app's list of the bundles it has (the game's client bundle info); per session in the browser.</summary>
		public static string BundleIndex => ReSekaiWeb.Active ? ReSekaiWeb.SessionFolder + "/data" : Path.Combine(AppData, "data");

		/// <summary>The user's own app data (CP: profile cards).</summary>
		public static string User => Path.Combine(AppData, "user");

		/// <summary>Camera keyframes and other replay settings (overridable via <c>-replays-sandbox</c>, <c>-replays-dir</c>, or <c>RESEKAI_REPLAYS_DIR</c>).</summary>
		public static string Replays
		{
			get
			{
				ResolveReplaysOverride();
				if (replaysError != null) throw new IOException(replaysError);
				return replaysOverride ?? Path.Combine(AppData, "replays");
			}
		}

		/// <summary>Remote/Camera API cache and export root (<c>Cache/remote/&lt;product&gt;</c>; sandbox uses <c>&lt;sandboxRoot&gt;/cache</c>, isolated dir uses <c>&lt;Replays&gt;/.remote_cache</c>).</summary>
		public static string CameraCache
		{
			get
			{
				ResolveReplaysOverride();
				if (replaysError != null) throw new IOException(replaysError);
				if (isSandbox && !string.IsNullOrEmpty(sandboxRoot)) return Path.Combine(sandboxRoot, "cache");
				return IsReplaysIsolated ? Path.Combine(Replays, ".remote_cache") : Path.Combine(Cache, "remote", ReSekaiApp.Product);
			}
		}

		/// <summary>Resolves a subdirectory under <see cref="CameraCache"/> (e.g. <c>audio</c>, <c>poses</c>, <c>contact_sheets</c>).</summary>
		public static string CameraCacheSubdir(params string[] parts)
		{
			string dir = CameraCache;
			if (parts != null)
			{
				for (int i = 0; i < parts.Length; i++)
				{
					if (!string.IsNullOrEmpty(parts[i])) dir = Path.Combine(dir, parts[i]);
				}
			}
			return dir;
		}

		/// <summary>Recordings when the system Videos folder is not available.</summary>
		public static string Renders => Path.Combine(AppData, "renders");

		public static string Videos => UserFolder(Environment.SpecialFolder.MyVideos) ?? Renders;

		public static string Documents => UserFolder(Environment.SpecialFolder.MyDocuments) ?? Path.Combine(AppData, "documents");

		public static string Pictures => UserFolder(Environment.SpecialFolder.MyPictures) ?? Path.Combine(AppData, "pictures");

		/// <summary>Gallery folder of recordings on Android (MediaStore relative path).</summary>
		public static string AndroidMovies => "Movies/" + ReSekaiApp.Product;

		/// <summary>Gallery folder of screenshots on Android (MediaStore relative path).</summary>
		public static string AndroidPictures => "Pictures/" + ReSekaiApp.Product;

		/// <summary>
		/// A folder as Application.OpenURL takes it. On a Mac a proper file URL: "file:///" + path, as written elsewhere,
		/// has a slash too many and leaves spaces as they are, and the system then opens nothing (every path under
		/// "Application Support", a user name with a space). Other platforms keep the form they have always had.
		/// </summary>
		public static string FolderUrl(string folder)
		{
#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
			return new Uri(folder).AbsoluteUri;
#else
			return "file:///" + folder.Replace('\\', '/');
#endif
		}

		private static string UserFolder(Environment.SpecialFolder folder)
		{
#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
			return MacUserFolder(folder);
#elif UNITY_STANDALONE || UNITY_EDITOR
			string root = Environment.GetFolderPath(folder);
			if (!string.IsNullOrEmpty(root)) return Path.Combine(root, ReSekaiApp.Product);
			return null;
#else
			return null;
#endif
		}

		/// <summary>
		/// The system folder itself (Documents, Videos, Pictures), without the product name; empty when there is none. On a
		/// Mac the ones the Finder shows (see <see cref="MacUserFolder"/>), elsewhere what the system reports.
		/// </summary>
		public static string SystemFolder(Environment.SpecialFolder folder)
		{
#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
			string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
			if (!string.IsNullOrEmpty(home))
			{
				if (folder == Environment.SpecialFolder.MyDocuments) return Path.Combine(home, "Documents");
				if (folder == Environment.SpecialFolder.MyVideos) return Path.Combine(home, "Movies");
			}
#endif
			return Environment.GetFolderPath(folder);
		}

#if UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX
		private static readonly System.Collections.Generic.Dictionary<Environment.SpecialFolder, string> macFolders = new System.Collections.Generic.Dictionary<Environment.SpecialFolder, string>();

		/// <summary>
		/// A Mac's folders for the user's files: Documents/&lt;product&gt;, Movies/&lt;product&gt;, Pictures/&lt;product&gt;.
		/// Unity's Mono reports the home folder itself as "My Documents" and ~/Videos as "My Videos" there, so the import
		/// folder of SekaiCP and the Studio folder of SekaiST were made right in the home folder (~/SekaiCP, ~/SekaiST)
		/// while the interface said 文档, and recordings went to a ~/Videos the Finder does not know (2026-12-16). A
		/// folder at the old place is moved over once, when nothing is at the new place yet; if that fails the old one
		/// stays in use. macOS asks the user before an app may read Documents: when the answer is no (or the folder
		/// cannot be made), null, and the caller's folder inside the app's own data is used. Found once a run.
		/// </summary>
		private static string MacUserFolder(Environment.SpecialFolder folder)
		{
			lock (macFolders)
			{
				if (macFolders.TryGetValue(folder, out string known)) return known;
				string found = FindMacUserFolder(folder);
				macFolders[folder] = found;
				return found;
			}
		}

		private static string FindMacUserFolder(Environment.SpecialFolder folder)
		{
			string product = ReSekaiApp.Product;
			string reported = Environment.GetFolderPath(folder);
			string old = string.IsNullOrEmpty(reported) ? null : Path.Combine(reported, product);
			string system = SystemFolder(folder);
			if (string.IsNullOrEmpty(system)) return null;
			string wanted = Path.Combine(system, product);
			if (old == null || string.Equals(old, wanted, StringComparison.Ordinal)) return wanted;
			try
			{
				if (Directory.Exists(old) && !Directory.Exists(wanted))
				{
					Directory.CreateDirectory(system);
					Directory.Move(old, wanted);
					Debug.Log($"[ReSekaiPaths] moved {old} to {wanted}");
				}
				else if (Directory.Exists(old) && Directory.Exists(wanted))
				{
					Debug.LogWarning($"[ReSekaiPaths] {old} is still there next to {wanted}: left alone, {wanted} is used");
				}
				if (folder == Environment.SpecialFolder.MyDocuments)
				{
					// Asks macOS for the folder now (the system's question to the user), not in the middle of a save. Movies
					// and Pictures are not guarded, and are only made when something is saved there.
					Directory.CreateDirectory(wanted);
					Directory.GetFileSystemEntries(wanted);
				}
				return wanted;
			}
			catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
			{
				if (Directory.Exists(old))
				{
					Debug.LogWarning($"[ReSekaiPaths] {wanted} cannot be used ({e.Message}): staying with {old}");
					return old;
				}
				Debug.LogWarning($"[ReSekaiPaths] {wanted} cannot be used ({e.Message}): using the app's own folder");
				return null;
			}
		}
#endif
	}
}
