using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// Route A zero-account CDN bootstrapper:
	/// 1. Fetches versions/current_version.json from configurable MasterData repo (default: StarMoe-org/moesekai-masterdata-jp)
	/// 2. Signs CloudFront cookies via official POST https://issue.sekai.colorfulpalette.org/api/signature
	/// 3. Fetches & decrypts AppInfoResponse from https://game-version.sekai.colorfulpalette.org/{appVersion}/{appHash}
	/// 4. Initializes AssetBundleManager and fetches AssetBundleInfo manifest from official CDN
	/// 5. Downloads & disk-caches the 14 required MasterData JSON tables and loads MasterDataManager
	/// In the browser 2-4 are one step: the bundle index of the mirror the files come from (ReSekaiWeb).
	/// </summary>
	public static class VLCdnClient
	{
		private const string PREF_CACHED_COOKIE = "CDN_COOKIE";
		private const string PREF_CACHED_COOKIE_UTC = "CDN_COOKIE_UTC";
		private const double COOKIE_TTL_HOURS = 3.0;

		[Serializable]
		public class ExternalVersionInfo
		{
			public string appVersion;
			public string appHash;
			public string dataVersion;
			public string assetVersion;
			public string assetHash;
			public string systemProfile;
			public string multiPlayVersion;
		}

		public static bool IsCdnReady { get; private set; }
		public static ExternalVersionInfo LastVersionInfo { get; private set; }

		public static string GetMasterCacheDir(string dataVersion)
		{
			string safeVer = string.IsNullOrEmpty(dataVersion) ? "local" : dataVersion;
			return Path.Combine(ReSekai.ReSekaiPaths.Master, safeVer);
		}

		/// <summary>Manifest and masterdata of the last sync are loaded: cached lives can be opened without network.</summary>
		public static bool IsOfflineReady { get; private set; }

		/// <summary>Loads everything the last sync left on disk. No network involved.</summary>
		public static async UniTask<bool> LoadCachedAsync(Action<string> onStatus = null)
		{
			var ver = global::Sekai.EnvironmentConfig.VersionData;
			if (ver == null || string.IsNullOrEmpty(ver.DataVersion)) return false;
			string dir = GetMasterCacheDir(ver.DataVersion);
			foreach (string file in global::Sekai.MasterDataManager.RequiredMasterJsonFiles)
			{
				if (!File.Exists(Path.Combine(dir, file))) return false;
			}
			onStatus?.Invoke("读取本地数据…");
			var master = CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			try
			{
				if (!master.IsLoaded) await master.LoadFromCacheDirectoryAsync(dir, ver.DataVersion);
				if (ReSekai.ReSekaiSource.Mirror)
				{
					// The page keeps no manifest (the browser revalidates the index); elsewhere the last sync left a copy.
					onStatus?.Invoke("获取资源清单…");
					global::Sekai.AssetBundleInfo index = ReSekai.ReSekaiWeb.Active
						? await ReSekai.ReSekaiSource.LoadMirrorIndexAsync(CancellationToken.None)
						: await ReSekai.ReSekaiSource.LoadCachedMirrorIndexAsync();
					if (index != null)
					{
						InitializeWebBundles(index);
						IsOfflineReady = true;
						return master.IsLoaded;
					}
					// No copy of the mirror's index yet: the official manifest from an earlier sync, if there is one.
					if (!ReSekai.ReSekaiSource.FallBack("no saved index")) return false;
				}
				InitializeBundleManager(localOnly: true);
				IsOfflineReady = await CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.LoadCachedResourceListAsync(ver.AssetVersion);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				onStatus?.Invoke("本地数据读取失败，请重新同步");
				return false;
			}
			return master.IsLoaded;
		}

		public static async UniTask<bool> SyncAllAsync(bool forceRefreshCookie = false, Action<string> onStatus = null, CancellationToken ct = default)
		{
			var version = global::Sekai.EnvironmentConfig.VersionData;
			string oldData = version.DataVersion, oldAsset = version.AssetVersion, oldHash = version.AssetHash;
			try
			{
				onStatus?.Invoke("1/5 获取版本信息…");
				(ExternalVersionInfo info, string baseUrl) = await FetchVersionInfoAsync(onStatus, ct);

				global::Sekai.EnvironmentConfig.ClientVersionAPI = info.appVersion;
				global::Sekai.EnvironmentConfig.ClientAppHash = info.appHash;
				if (!string.IsNullOrEmpty(info.systemProfile))
				{
					global::Sekai.EnvironmentConfig.EnvironmentProfile = info.systemProfile;
				}
				version.DataVersion = info.dataVersion;
				version.AssetVersion = info.assetVersion;
				version.AssetHash = info.assetHash;

				ReSekai.ReSekaiSource.ResetFallBack();
				global::Sekai.AssetBundleInfo mirrorIndex = null;
				if (ReSekai.ReSekaiSource.Mirror)
				{
					onStatus?.Invoke("2/5 获取镜像资源清单…");
					try
					{
						mirrorIndex = await ReSekai.ReSekaiSource.LoadMirrorIndexAsync(ct);
					}
					catch (Exception ex) when (!(ex is OperationCanceledException) && ReSekai.ReSekaiSource.FallBack(ex.Message))
					{
						onStatus?.Invoke("镜像资源清单获取失败，改用官方…");
					}
				}
				if (mirrorIndex != null)
				{
					if (mirrorIndex.version != info.assetVersion)
					{
						Debug.LogWarning($"[VLCdn] mirror has assets {mirrorIndex.version}, master data says {info.assetVersion}");
					}
					InitializeWebBundles(mirrorIndex);
				}
				else
				{
					onStatus?.Invoke("2/5 获取下载签名…");
					await EnsureSignedCookieAsync(forceRefreshCookie, ct: ct);

					onStatus?.Invoke($"3/5 获取应用信息 {info.appVersion}…");
					await FetchAppInfoAsync(info.appVersion, info.appHash, ct);

					onStatus?.Invoke($"4/5 获取资源清单 {info.assetVersion}…");
					try
					{
						await RefreshAssetBundleManifestAsync(ct);
					}
					catch (Exception ex) when (!forceRefreshCookie && !(ex is OperationCanceledException))
					{
						// Most likely the saved signature expired early.
						await EnsureSignedCookieAsync(true, ct: ct);
						await RefreshAssetBundleManifestAsync(ct);
					}
				}

				string cacheDir = GetMasterCacheDir(info.dataVersion);
				await DownloadMasterAsync(baseUrl, cacheDir, onStatus, ct);
				onStatus?.Invoke("5/5 解析主数据…");
				try
				{
					await CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.LoadFromCacheDirectoryAsync(cacheDir, info.dataVersion);
				}
				catch (JsonException)
				{
					// Cut off or an error page saved as data: start over next time instead of failing forever.
					// Only the tables this app reads; the folder is shared with the other apps.
					foreach (string file in global::Sekai.MasterDataManager.RequiredMasterJsonFiles) ReSekai.ReSekaiCache.TryDelete(Path.Combine(cacheDir, file));
					throw new Exception("主数据文件损坏，已清除，请重试");
				}

				// Only now is the new version usable; until here the previous one stays valid on disk.
				global::Sekai.ApplicationLocalVersionData.SaveToStorage(version);
				DeleteOtherMasterVersions(cacheDir);
				ReSekai.ReSekaiWeb.SyncFiles();
				LastVersionInfo = info;
				IsCdnReady = true;
				IsOfflineReady = true;
				onStatus?.Invoke($"已同步  游戏 {info.appVersion}  数据 {info.dataVersion}");
				return true;
			}
			catch (Exception ex)
			{
				version.DataVersion = oldData;
				version.AssetVersion = oldAsset;
				version.AssetHash = oldHash;
				if (ex is OperationCanceledException)
				{
					onStatus?.Invoke("已取消");
				}
				else
				{
					Debug.LogException(ex);
					onStatus?.Invoke("同步失败：" + ex.Message);
				}
				return false;
			}
		}

		private static async UniTask<(ExternalVersionInfo, string)> FetchVersionInfoAsync(Action<string> onStatus, CancellationToken ct)
		{
			string configured = global::Sekai.EnvironmentConfig.MasterDataBaseUrl;
			var candidates = new List<string> { configured };
			foreach (string mirror in new[]
			{
				global::Sekai.EnvironmentConfig.DEFAULT_MASTER_DATA_BASE_URL,
				global::Sekai.EnvironmentConfig.MIRROR_GHFAST_MASTER_DATA_BASE_URL,
				global::Sekai.EnvironmentConfig.MIRROR_GHPROXY_MASTER_DATA_BASE_URL
			})
			{
				// A custom source is the user's choice and is not replaced behind their back.
				bool known = configured == global::Sekai.EnvironmentConfig.DEFAULT_MASTER_DATA_BASE_URL
					|| configured == global::Sekai.EnvironmentConfig.MIRROR_GHFAST_MASTER_DATA_BASE_URL
					|| configured == global::Sekai.EnvironmentConfig.MIRROR_GHPROXY_MASTER_DATA_BASE_URL;
				if (known && !candidates.Contains(mirror)) candidates.Add(mirror);
			}
			Exception lastError = null;
			for (int i = 0; i < candidates.Count; i++)
			{
				try
				{
					if (i > 0) onStatus?.Invoke($"1/5 换用镜像 {i}/{candidates.Count - 1}…");
					string json = await GetTextAsync(candidates[i] + "versions/current_version.json", ct, 12);
					var info = JsonConvert.DeserializeObject<ExternalVersionInfo>(json);
					if (info == null || string.IsNullOrEmpty(info.appVersion) || string.IsNullOrEmpty(info.assetVersion) || string.IsNullOrEmpty(info.dataVersion))
					{
						throw new Exception("版本信息格式不对");
					}
					return (info, candidates[i]);
				}
				catch (Exception ex) when (!(ex is OperationCanceledException))
				{
					lastError = ex;
				}
			}
			throw lastError;
		}

		private static async UniTask DownloadMasterAsync(string baseUrl, string cacheDir, Action<string> onStatus, CancellationToken ct)
		{
			Directory.CreateDirectory(cacheDir);
			var missing = global::Sekai.MasterDataManager.RequiredMasterJsonFiles
				.Where(f => !File.Exists(Path.Combine(cacheDir, f)) || new FileInfo(Path.Combine(cacheDir, f)).Length == 0L).ToList();
			int done = 0;
			onStatus?.Invoke($"5/5 下载主数据 0/{missing.Count}");
			var queue = new Queue<string>(missing);
			async UniTask Worker()
			{
				while (queue.Count > 0)
				{
					ct.ThrowIfCancellationRequested();
					string file = queue.Dequeue();
					byte[] data = null;
					for (int attempt = 1; data == null; attempt++)
					{
						try
						{
							data = await GetBytesAsync(baseUrl + "master/" + file, ct);
						}
						catch (Exception ex) when (!(ex is OperationCanceledException) && attempt < 3)
						{
							await UniTask.Delay(1000 * attempt, DelayType.Realtime, cancellationToken: ct);
						}
					}
					string path = Path.Combine(cacheDir, file);
					// Shared by all apps; another one may store the same table meanwhile.
					await ReSekai.ReSekaiWeb.Run(() => ReSekai.ReSekaiCache.WriteAllBytes(path, data, replace: true), ct);
					done++;
					onStatus?.Invoke($"5/5 下载主数据 {done}/{missing.Count}");
				}
			}
			await UniTask.WhenAll(Worker(), Worker(), Worker(), Worker());
		}

		/// <summary>Other apps may still be on an older version of the shared master data: keep the newest two.</summary>
		private static void DeleteOtherMasterVersions(string keep)
		{
			ReSekai.ReSekaiCache.KeepNewest(Path.GetDirectoryName(keep), 2, keep, folders: true);
		}

		public static async UniTask<bool> EnsureSignedCookieAsync(bool forceRefresh = false, Action<string> onStatus = null, CancellationToken ct = default)
		{
			if (!forceRefresh)
			{
				string cached = PlayerPrefs.GetString(PREF_CACHED_COOKIE, string.Empty);
				string utcStr = PlayerPrefs.GetString(PREF_CACHED_COOKIE_UTC, string.Empty);
				if (!string.IsNullOrEmpty(cached) && long.TryParse(utcStr, out long ticks))
				{
					var age = DateTime.UtcNow - new DateTime(ticks, DateTimeKind.Utc);
					if (age.TotalHours < COOKIE_TTL_HOURS)
					{
						CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.SignedCookieSignature = cached;
												return true;
					}
				}
			}

			string url = global::Sekai.EnvironmentConfig.SignedCookieAPIUrlBase + "api/signature";
			using (var req = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
			{
				req.uploadHandler = new UploadHandlerRaw(Array.Empty<byte>());
				req.downloadHandler = new DownloadHandlerBuffer();
				req.SetRequestHeader("Accept", "application/octet-stream");
				req.SetRequestHeader("Content-Type", "application/octet-stream");
				req.SetRequestHeader("X-App-Version", global::Sekai.EnvironmentConfig.ClientVersionAPI);
				req.SetRequestHeader("X-App-Hash", global::Sekai.EnvironmentConfig.ClientAppHash);
				req.SetRequestHeader("X-OS", "android");
				req.SetRequestHeader("X-Platform", "Android");
				req.SetRequestHeader("User-Agent", "UnityPlayer/2022.3.62f2 (UnityWebRequest/1.0, libcurl/8.5.0-DEV)");
				req.timeout = 20;

				await req.SendWebRequest().ToUniTask(cancellationToken: ct);
				if (req.result != UnityWebRequest.Result.Success)
				{
					throw new Exception($"下载签名失败 {req.responseCode} {req.error}" + ReSekai.ReSekaiSource.OfficialHint(req.url, req.responseCode));
				}

				string setCookie = req.GetResponseHeader("Set-Cookie");
				if (string.IsNullOrEmpty(setCookie)) setCookie = req.GetResponseHeader("set-cookie");
				if (string.IsNullOrEmpty(setCookie))
				{
					throw new Exception("CDN signature response contained no Set-Cookie header.");
				}

				string cookieHeader = ExtractCookiePairs(setCookie);
				CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.SignedCookieSignature = cookieHeader;
				PlayerPrefs.SetString(PREF_CACHED_COOKIE, cookieHeader);
				PlayerPrefs.SetString(PREF_CACHED_COOKIE_UTC, DateTime.UtcNow.Ticks.ToString());
				PlayerPrefs.Save();
				return true;
			}
		}

		private static string ExtractCookiePairs(string rawSetCookie)
		{
			// Unity collapses multiple Set-Cookie headers with ", " — keep CloudFront-* name=value pairs.
			var pairs = new List<string>();
			string[] segments = rawSetCookie.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string seg in segments)
			{
				string t = seg.Trim();
				if (t.StartsWith("CloudFront-", StringComparison.OrdinalIgnoreCase))
				{
					pairs.Add(t);
				}
			}
			if (pairs.Count > 0) return string.Join("; ", pairs);
			return rawSetCookie;
		}

		private static async UniTask FetchAppInfoAsync(string appVersion, string appHash, CancellationToken ct)
		{
			string url = string.Format(global::Sekai.EnvironmentConfig.VERSION_API_URL_BASE_FORMAT, appVersion, appHash);
			using (var req = UnityWebRequest.Get(url))
			{
				req.SetRequestHeader("Accept", "application/octet-stream");
				req.SetRequestHeader("X-App-Version", appVersion);
				req.SetRequestHeader("X-App-Hash", appHash);
				req.SetRequestHeader("X-OS", "android");
				req.SetRequestHeader("X-Platform", "Android");
				req.timeout = 20;

				await req.SendWebRequest().ToUniTask(cancellationToken: ct);
				if (req.result != UnityWebRequest.Result.Success)
				{
					throw new Exception($"应用信息获取失败 {req.responseCode} {req.error}" + ReSekai.ReSekaiSource.OfficialHint(req.url, req.responseCode));
				}

				byte[] encrypted = req.downloadHandler.data;
				byte[] plain = CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.Crypt.DecryptBytes(encrypted);
				var appInfo = CP.BinarySerializer.Deserialize<global::Sekai.AppInfoResponse>(plain);
				if (appInfo == null || string.IsNullOrEmpty(appInfo.assetbundleHostHash))
				{
					throw new Exception("Failed to deserialize AppInfoResponse.");
				}
				global::Sekai.EnvironmentConfig.SetAppInfo(appInfo);
			}
		}

		/// <summary>The mirror's index as the manifest (the page has no bundle meta to set up).</summary>
		private static void InitializeWebBundles(global::Sekai.AssetBundleInfo index)
		{
			var metaMgr = ReSekai.ReSekaiWeb.Active ? null : CP.SingletonMonoBehaviour<global::Sekai.AssetBundleMetaManager>.Instance;
			if (metaMgr != null)
			{
				metaMgr.Initialize();
				metaMgr.SetAssetBundleMeta();
			}
			CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitializeWeb(index);
		}

		private static global::Sekai.AssetBundleManager InitializeBundleManager(bool localOnly = false)
		{
			var metaMgr = CP.SingletonMonoBehaviour<global::Sekai.AssetBundleMetaManager>.Instance;
			if (metaMgr != null)
			{
				metaMgr.Initialize();
				metaMgr.SetAssetBundleMeta();
			}
			var abm = CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;
			if (localOnly)
			{
				// The download addresses are only known after a sync.
				abm.InitializeForLocalCache();
			}
			else
			{
				abm.Initialize();
			}
			return abm;
		}

		private static async UniTask RefreshAssetBundleManifestAsync(CancellationToken ct)
		{
			var abm = InitializeBundleManager();
			bool finished = false;
			bool success = false;
			string errorMsg = string.Empty;

			abm.DownloadResourceList(httpResult =>
			{
				finished = true;
				success = (httpResult != null && httpResult.HttpStatus == global::CP.HttpResult.Status.Success);
				if (!success)
				{
					errorMsg = httpResult != null
						? $"Manifest HTTP {httpResult.StatusCode} ({httpResult.HttpStatus}): {httpResult.ErrorMessage}"
						: "Manifest download returned null HttpResult";
				}
			});

			await UniTask.WaitUntil(() => finished, PlayerLoopTiming.Update, ct);
			if (!success)
			{
				throw new Exception(string.IsNullOrEmpty(errorMsg) ? "AssetBundle manifest download failed." : errorMsg);
			}
		}

		/// <summary>Names from the list that still have to be downloaded.</summary>
		public static List<string> GetMissingBundles(List<string> bundleNames)
		{
			var abm = CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;
			var wanted = bundleNames.Where(b => !string.IsNullOrEmpty(b)).Distinct().ToList();
			var unknown = wanted.Where(b => !abm.ExistsBundleFile(b)).ToList();
			if (unknown.Count > 0)
			{
				Debug.LogWarning($"[VLCdnClient] not in the manifest: {string.Join(", ", unknown)}");
			}
			// Dependencies count too: they are what the models actually load their materials from.
			var all = new HashSet<string>(wanted.Where(abm.ExistsBundleFile));
			foreach (string name in all.ToList())
			{
				foreach (string dependency in abm.GetDependencies(name) ?? Array.Empty<string>()) all.Add(dependency);
			}
			foreach (string name in all) abm.ForgetMissingBundle(name);
			return all.Where(b => abm.ExistsBundleFile(b) && abm.CheckNeedsDownload(b)).ToList();
		}

		public static async UniTask DownloadBundlesAsync(List<string> needed, Action<string, float> onProgress, CancellationToken ct)
		{
			if (needed.Count == 0) return;
			const int maxFailuresInARow = 6;
			var abm = CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;
			bool done = false;
			int failures = 0, lastCompleted = 0;
			string error = null;

			async UniTaskVoid HandleError(global::Sekai.AssetBundleManager.DownloadInfo info)
			{
				if (info.CompletedNumber > lastCompleted)
				{
					lastCompleted = info.CompletedNumber;
					failures = 0;
				}
				failures++;
				int code = info.HttpResult != null ? info.HttpResult.StatusCode : 0;
				error = code > 0 ? $"HTTP {code}" : info.ResultCode.ToString();
				if (ct.IsCancellationRequested || failures > maxFailuresInARow)
				{
					info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Cancel;
					return;
				}
				try
				{
					onProgress?.Invoke($"{error}，第 {failures} 次重试…", info.AllProgress);
					if (code == 403 && !ReSekai.ReSekaiSource.Mirror)
					{
						await EnsureSignedCookieAsync(true, ct: ct);
						abm.RefreshSignedCookie();
					}
					await UniTask.Delay(Math.Min(8000, 500 * failures * failures), DelayType.Realtime, cancellationToken: ct);
					info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Retry;
				}
				catch (OperationCanceledException)
				{
					info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Cancel;
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
					info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Retry;
				}
			}

			abm.StartBundleListDownload(
				needed,
				info =>
				{
					if (ct.IsCancellationRequested)
					{
						// Finishes the files in flight, so nothing half-written is left behind.
						info.ErrorAction = global::Sekai.AssetBundleManager.DownloadErrorAction.Cancel;
						onProgress?.Invoke("正在取消…", info.AllProgress);
						return;
					}
					double total = info.TotalFileSize / (1024.0 * 1024.0);
					onProgress?.Invoke($"下载 {info.CompletedNumber}/{info.FileNumber}（{total * info.AllProgress:F0}/{total:F0} MB）", Mathf.Clamp01(info.AllProgress));
				},
				info => done = true,
				info => HandleError(info).Forget(),
				parallelDLSize: 4);

			await UniTask.WaitUntil(() => done);
			ct.ThrowIfCancellationRequested();
			int left = needed.Count(abm.CheckNeedsDownload);
			if (left > 0)
			{
				throw new Exception($"还有 {left} 个文件没下载完（{error ?? "未知错误"}），再点一次会接着下");
			}
		}

		/// <summary>Files of the given bundles and their dependencies that are on disk.</summary>
		public static List<string> GetStoragePaths(List<string> bundleNames)
		{
			var abm = CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance;
			var all = new HashSet<string>(bundleNames.Where(b => !string.IsNullOrEmpty(b) && abm.ExistsBundleFile(b)));
			foreach (string name in all.ToList())
			{
				foreach (string dependency in abm.GetDependencies(name) ?? Array.Empty<string>()) all.Add(dependency);
			}
			return all.Select(abm.GetDownloadedBundlePath).Where(p => p != null).Distinct().ToList();
		}

		private static async UniTask<string> GetTextAsync(string url, CancellationToken ct, int timeoutSec = 25)
		{
			using (var req = UnityWebRequest.Get(url))
			{
				req.timeout = timeoutSec;
				await req.SendWebRequest().ToUniTask(cancellationToken: ct);
				if (req.result != UnityWebRequest.Result.Success)
				{
					throw new Exception($"{new Uri(url).Host} 返回 {req.responseCode} {req.error}" + ReSekai.ReSekaiSource.OfficialHint(url, req.responseCode));
				}
				return req.downloadHandler.text;
			}
		}

		private static async UniTask<byte[]> GetBytesAsync(string url, CancellationToken ct)
		{
			using (var req = UnityWebRequest.Get(url))
			{
				req.timeout = 60;
				await req.SendWebRequest().ToUniTask(cancellationToken: ct);
				if (req.result != UnityWebRequest.Result.Success)
				{
					throw new Exception($"{new Uri(url).Host} 返回 {req.responseCode} {req.error}" + ReSekai.ReSekaiSource.OfficialHint(url, req.responseCode));
				}
				return req.downloadHandler.data;
			}
		}
	}
}
