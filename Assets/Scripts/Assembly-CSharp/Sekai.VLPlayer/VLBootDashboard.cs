using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ReSekai;

namespace Sekai.VLPlayer
{
	/// <summary>Start screen (VLBoot.unity): sync, pick a virtual live, download it and enter Core.unity.</summary>
	public class VLBootDashboard : MonoBehaviour
	{
		private const float RowHeight = 46f;
		private const string PrefAudience = "INCLUDE_AUDIENCE";
		private const string PrefSelected = "SELECTED_LIVE";

		// Survives the trip into a live and back.
		private static string searchFilter = string.Empty;
		private static Vector2 listScroll;

		private readonly List<MasterVirtualLive> lives = new List<MasterVirtualLive>();
		private MasterVirtualLive selected;
		private Vector2 detailScroll;
		private Vector2 settingsScroll;
		private string masterUrlInput = string.Empty;
		private string statusLog = string.Empty;
		private float progress01;
		private bool isBusy;
		private bool showSettings;
		private bool confirmQuit;
		private bool confirmClear;
		private bool includeAudience;
		private CancellationTokenSource cts;

		private static MasterDataManager Master => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		internal bool IsBusy => isBusy;
		internal string StatusLine => statusLog;
		internal float Progress => progress01;
		internal static bool IsMasterLoaded => Master != null && Master.IsLoaded;

		/// <summary>Lives that can be played, filtered by part of the name or number.</summary>
		internal static IEnumerable<MasterVirtualLive> FindLives(string query)
		{
			if (!IsMasterLoaded) return Enumerable.Empty<MasterVirtualLive>();
			string q = (query ?? string.Empty).Trim();
			return Master.GetAllMasterVirtualLives().Where(vl => vl != null
				&& !string.Equals(vl.virtualLiveType, "streaming", StringComparison.OrdinalIgnoreCase)
				&& vl.virtualLiveSetlists != null && vl.virtualLiveSetlists.Length > 0
				&& (q.Length == 0 || (vl.name != null && vl.name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) || vl.id.ToString().Contains(q)));
		}

		/// <summary>Remote control: download and enter like the button does. Returns why it cannot, or null.</summary>
		internal string RemoteEnter(int id, bool audience)
		{
			if (isBusy) return "正在忙：" + statusLog;
			MasterVirtualLive vl = FindLives(id.ToString()).FirstOrDefault(x => x.id == id);
			if (vl == null) return $"没有可播放的演出 {id}";
			selected = vl;
			includeAudience = audience;
			PrepareAndEnterAsync(vl, true).Forget();
			return null;
		}

		private void Start()
		{
			Screen.sleepTimeout = SleepTimeout.NeverSleep;
			masterUrlInput = EnvironmentConfig.MasterDataBaseUrl;
			includeAudience = PlayerPrefs.GetInt(PrefAudience, 1) != 0;
			StartupAsync().Forget();
		}

		private void OnDestroy()
		{
			cts?.Cancel();
			cts?.Dispose();
			cts = null;
		}

		private void Update()
		{
			if (!Input.GetKeyDown(KeyCode.Escape)) return;
			if (confirmClear) confirmClear = false;
			else if (confirmQuit) confirmQuit = false;
			else if (showSettings) showSettings = false;
			else if (isBusy) cts?.Cancel();
			else confirmQuit = true;
		}

		private async UniTaskVoid StartupAsync()
		{
			if (Master.IsLoaded && VLCdnClient.IsOfflineReady)
			{
				RebuildList();
				statusLog = VLCdnClient.IsCdnReady ? "已同步" : "离线（本地数据）";
				return;
			}
			// As SekaiMV and SekaiCP: sync at every start; offline, the data of the last sync.
			await RunBusy(async ct =>
			{
				bool online = await VLCdnClient.SyncAllAsync(false, SetStatus, ct);
				if (!online)
				{
					ct.ThrowIfCancellationRequested();
					string why = statusLog;
					bool cached = await VLCdnClient.LoadCachedAsync(SetStatus);
					statusLog = cached ? "离线：只能播放已下载的演出。" + why : why + "（第一次使用需要联网）";
				}
				RebuildList();
			});
		}

		private void SetStatus(string text)
		{
			statusLog = text;
		}

		private void RebuildList()
		{
			lives.Clear();
			lives.AddRange(FindLives(searchFilter));
			int wanted = selected != null ? selected.id : PlayerPrefs.GetInt(PrefSelected, 0);
			selected = lives.FirstOrDefault(vl => vl.id == wanted) ?? selected ?? lives.FirstOrDefault();
		}

		/// <summary>One job at a time; errors end up in the status line and the busy flag always comes back.</summary>
		private async UniTask RunBusy(Func<CancellationToken, UniTask> job)
		{
			if (isBusy) return;
			isBusy = true;
			progress01 = 0f;
			cts?.Dispose();
			cts = new CancellationTokenSource();
			try
			{
				await job(cts.Token);
			}
			catch (OperationCanceledException)
			{
				statusLog = "已取消";
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				statusLog = "出错：" + ex.Message;
			}
			finally
			{
				isBusy = false;
				progress01 = 0f;
			}
		}

		private async UniTaskVoid SyncAsync(bool forceCookie)
		{
			await RunBusy(async ct =>
			{
				EnvironmentConfig.MasterDataBaseUrl = masterUrlInput;
				if (await VLCdnClient.SyncAllAsync(forceCookie, SetStatus, ct)) RebuildList();
			});
		}

		private async UniTaskVoid PrepareAndEnterAsync(MasterVirtualLive vl, bool enterAfterDownload)
		{
			if (vl == null) return;
			await RunBusy(async ct =>
			{
				if (!VLCdnClient.IsCdnReady && !VLCdnClient.IsOfflineReady) await SyncOrThrow(ct);

				var bootData = new VirtualLiveBootData { IncludeAudienceAvatars = includeAudience };
				if (!bootData.PrepareSetlists(vl.id)) throw new Exception($"演出 {vl.id} 的节目单读取失败");

				// The first bundles say which characters, stages and songs the rest consists of.
				await EnsureDownloaded(bootData.GetPreDownloadAssetBundleNameList(), "1/2 ", 0f, 0.2f, ct);
				statusLog = "解析演出内容…";
				await UniTask.Yield();
				bootData.FinalizeAfterPreDownload();
				List<string> bundles = bootData.GetDownloadAssetBundleNameList();
				await EnsureDownloaded(bundles, "2/2 ", 0.2f, 0.9f, ct);

				await ReSekaiBundlePatcher.PrepareAsync(VLCdnClient.GetStoragePaths(bundles), (done, total) =>
				{
					statusLog = $"转换贴图 {done}/{total}（每个文件只做一次）";
					progress01 = 0.9f + 0.1f * done / Mathf.Max(1, total);
				}, ct);

				statusLog = $"「{vl.name}」已就绪";
				if (!enterAfterDownload) return;
				VirtualLiveBootData.ActiveBootData = bootData;
				Sekai.Core.EntryPoint.PlayMode = Sekai.Core.PlayMode.SuperVirtualLive;
				CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.Core);
			});
		}

		private async UniTask SyncOrThrow(CancellationToken ct)
		{
			bool ok = await VLCdnClient.SyncAllAsync(false, SetStatus, ct);
			ct.ThrowIfCancellationRequested();
			if (!ok) throw new Exception(statusLog);
		}

		private async UniTask EnsureDownloaded(List<string> bundles, string prefix, float from, float to, CancellationToken ct)
		{
			List<string> missing = VLCdnClient.GetMissingBundles(bundles);
			if (missing.Count > 0 && !VLCdnClient.IsCdnReady)
			{
				// Everything cached plays offline; only a download needs the network.
				await SyncOrThrow(ct);
				missing = VLCdnClient.GetMissingBundles(bundles);
			}
			await VLCdnClient.DownloadBundlesAsync(missing, (text, p) =>
			{
				statusLog = prefix + text;
				progress01 = Mathf.Lerp(from, to, p);
			}, ct);
			progress01 = to;
		}

		// ------------------------------------------------------------------ drawing

		private void OnGUI()
		{
			ReSekaiGui.Begin();
			ReSekaiGui.Fill(ReSekaiGui.Full, new Color(0.04f, 0.045f, 0.06f, 1f));
			Rect area = ReSekaiGui.Area;
			area = new Rect(area.x + 10f, area.y + 8f, area.width - 20f, area.height - 16f);
			bool modal = confirmQuit || confirmClear;
			GUI.enabled = !modal;

			DrawHeader(new Rect(area.x, area.y, area.width, 40f));
			DrawStatus(new Rect(area.x, area.y + 46f, area.width, 40f));
			Rect body = new Rect(area.x, area.y + 92f, area.width, area.height - 92f);
			if (showSettings)
			{
				DrawSettings(body);
			}
			else if (area.width < 620f)
			{
				// Portrait: list on top, details below.
				DrawList(new Rect(body.x, body.y, body.width, body.height * 0.52f - 4f));
				DrawDetail(new Rect(body.x, body.y + body.height * 0.52f + 4f, body.width, body.height * 0.48f - 4f));
			}
			else
			{
				float w = body.width * 0.55f;
				DrawList(new Rect(body.x, body.y, w - 4f, body.height));
				DrawDetail(new Rect(body.x + w + 4f, body.y, body.width - w - 4f, body.height));
			}

			GUI.enabled = true;
			if (confirmQuit) DrawConfirm("退出程序？", () => Application.Quit(), () => confirmQuit = false);
			if (confirmClear) DrawConfirm(ReSekaiCacheGui.ConfirmText, ClearDownloads, () => confirmClear = false);
			ReSekaiGui.End();
		}

		private void DrawHeader(Rect rect)
		{
			GUILayout.BeginArea(rect);
			GUILayout.BeginHorizontal();
			GUILayout.Label("SekaiVL 虚拟演唱会", ReSekaiGui.Title, GUILayout.Height(36f), GUILayout.ExpandWidth(true));
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && !isBusy;
			if (ReSekaiGui.Btn("同步", 76f)) SyncAsync(false).Forget();
			GUI.enabled = enabled;
			if (ReSekaiGui.Toggle("设置", showSettings, 76f)) showSettings = !showSettings;
			GUILayout.EndHorizontal();
			GUILayout.EndArea();
		}

		private void DrawStatus(Rect rect)
		{
			float buttonWidth = isBusy ? 84f : 0f;
			GUI.Label(new Rect(rect.x, rect.y, rect.width - buttonWidth, 32f), statusLog, ReSekaiGui.SmallLine);
			if (!isBusy) return;
			if (GUI.Button(new Rect(rect.xMax - 78f, rect.y - 2f, 78f, 34f), "取消", ReSekaiGui.ButtonStyle)) cts?.Cancel();
			ReSekaiGui.Fill(new Rect(rect.x, rect.yMax - 5f, rect.width, 4f), new Color(1f, 1f, 1f, 0.12f));
			ReSekaiGui.Fill(new Rect(rect.x, rect.yMax - 5f, rect.width * Mathf.Clamp01(progress01), 4f), new Color(0.2f, 0.75f, 0.75f, 1f));
		}

		private void DrawList(Rect rect)
		{
			GUI.Box(rect, GUIContent.none, ReSekaiGui.Panel);
			Rect search = new Rect(rect.x + 8f, rect.y + 8f, rect.width - 16f, 36f);
			string filter = GUI.TextField(search, searchFilter ?? string.Empty);
			if (string.IsNullOrEmpty(filter) && Event.current.type == EventType.Repaint)
			{
				GUI.Label(new Rect(search.x + 8f, search.y, search.width - 8f, search.height), "搜索名称或编号", ReSekaiGui.Small);
			}
			if (filter != searchFilter)
			{
				searchFilter = filter;
				listScroll = Vector2.zero;
				RebuildList();
			}

			Rect view = new Rect(rect.x + 8f, rect.y + 52f, rect.width - 16f, rect.height - 60f);
			Rect content = new Rect(0f, 0f, view.width - 18f, lives.Count * RowHeight);
			listScroll = ReSekaiGui.DragScroll(10, view, listScroll);
			listScroll.y = Mathf.Min(listScroll.y, Mathf.Max(0f, content.height - view.height));
			listScroll = GUI.BeginScrollView(view, listScroll, content);
			// Only what is visible: the list has several hundred rows.
			int first = Mathf.Max(0, Mathf.FloorToInt(listScroll.y / RowHeight));
			int last = Mathf.Min(lives.Count - 1, Mathf.CeilToInt((listScroll.y + view.height) / RowHeight));
			for (int i = first; i <= last; i++)
			{
				MasterVirtualLive vl = lives[i];
				bool isSelected = selected != null && selected.id == vl.id;
				if (GUI.Button(new Rect(0f, i * RowHeight, content.width, RowHeight - 2f), $"{vl.id}   {vl.name}", isSelected ? ReSekaiGui.ListItemOn : ReSekaiGui.ListItem))
				{
					selected = vl;
					detailScroll = Vector2.zero;
					PlayerPrefs.SetInt(PrefSelected, vl.id);
				}
			}
			GUI.EndScrollView();
		}

		private void DrawDetail(Rect rect)
		{
			GUI.Box(rect, GUIContent.none, ReSekaiGui.Panel);
			Rect inner = new Rect(rect.x + 12f, rect.y + 10f, rect.width - 24f, rect.height - 20f);
			if (selected == null)
			{
				GUI.Label(inner, "没有可显示的演出", ReSekaiGui.Center);
				return;
			}
			const float footer = 98f;
			Rect scrollRect = new Rect(inner.x, inner.y, inner.width, inner.height - footer);
			detailScroll = ReSekaiGui.DragScroll(11, scrollRect, detailScroll);
			GUILayout.BeginArea(scrollRect);
			detailScroll = GUILayout.BeginScrollView(detailScroll);
			GUILayout.Label(selected.name, ReSekaiGui.Title);
			foreach (string line in DescribeSetlist(selected)) GUILayout.Label(line, ReSekaiGui.Label);
			GUILayout.EndScrollView();
			GUILayout.EndArea();

			Rect options = new Rect(inner.x, inner.yMax - footer + 6f, inner.width, 36f);
			bool audience = ReSekaiGui.Check(options, "加载观众席（关掉可少下载、更流畅）", includeAudience);
			if (audience != includeAudience)
			{
				includeAudience = audience;
				PlayerPrefs.SetInt(PrefAudience, audience ? 1 : 0);
			}
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && !isBusy;
			float half = (inner.width - 8f) * 0.4f;
			if (GUI.Button(new Rect(inner.x, inner.yMax - 48f, half, 46f), "只下载", ReSekaiGui.ButtonStyle)) PrepareAndEnterAsync(selected, false).Forget();
			if (GUI.Button(new Rect(inner.x + half + 8f, inner.yMax - 48f, inner.width - half - 8f, 46f), "▶ 进入演出", ReSekaiGui.Primary)) PrepareAndEnterAsync(selected, true).Forget();
			GUI.enabled = enabled;
		}

		internal static IEnumerable<string> DescribeSetlist(MasterVirtualLive vl)
		{
			int index = 1;
			foreach (var part in vl.virtualLiveSetlists.OrderBy(x => x.seq))
			{
				string text = part.virtualLiveSetlistType;
				// MC entries can name a song too.
				if (text != null && text.StartsWith("mc", StringComparison.OrdinalIgnoreCase)) text = "MC";
				else if (part.musicId.HasValue)
				{
					var music = Master.GetMasterMusicAll(part.musicId.Value);
					text = "♪ " + (music?.music != null ? music.music.title : $"歌曲 {part.musicId.Value}");
				}
				else if (text == "virtual_message") text = "语音留言";
				yield return $"{index++}.  {text}";
			}
		}

		private void DrawSettings(Rect rect)
		{
			GUI.Box(rect, GUIContent.none, ReSekaiGui.Panel);
			Rect inner = new Rect(rect.x + 12f, rect.y + 10f, rect.width - 24f, rect.height - 20f);
			settingsScroll = ReSekaiGui.DragScroll(12, inner, settingsScroll);
			GUILayout.BeginArea(inner);
			settingsScroll = GUILayout.BeginScrollView(settingsScroll);
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && !isBusy;
			GUILayout.Label("主数据来源", ReSekaiGui.Title);
			masterUrlInput = GUILayout.TextField(masterUrlInput, GUILayout.Height(36f));
			GUILayout.BeginHorizontal();
			SourceButton("GitHub", EnvironmentConfig.DEFAULT_MASTER_DATA_BASE_URL);
			SourceButton("ghfast", EnvironmentConfig.MIRROR_GHFAST_MASTER_DATA_BASE_URL);
			SourceButton("gh-proxy", EnvironmentConfig.MIRROR_GHPROXY_MASTER_DATA_BASE_URL);
			GUILayout.EndHorizontal();
			GUILayout.Label("连不上时会依次尝试另外两个；自己填写的地址不会被替换。", ReSekaiGui.Small);

			GUILayout.Space(10f);
			GUILayout.Label("下载", ReSekaiGui.Title);
			if (ReSekaiGui.Btn("重新获取下载签名并同步")) SyncAsync(true).Forget();
			ReSekaiCacheGui.Draw(() => confirmClear = true);
			GUI.enabled = enabled;
			DrawRemoteSettings();
			GUILayout.EndScrollView();
			GUILayout.EndArea();
		}

		private static void DrawRemoteSettings()
		{
			GUILayout.Space(10f);
			GUILayout.Label("远程控制（AI 助手）", ReSekaiGui.Title);
			GUILayout.Label("开启后，拿到下面这句提示词的 AI 助手（任何能发 HTTP 请求的都行）可以控制本程序：进入演出、截图、摆机位、编辑关键帧、录制。令牌只能操作本程序，不能执行命令。不用时请关闭。", ReSekaiGui.Small);
			bool running = ReSekaiRemote.IsRunning;
			if (ReSekaiGui.Toggle(running ? "已开启（点此关闭）" : "开启", running))
			{
				if (running) ReSekaiRemote.Stop();
				else ReSekaiRemote.Start(ReSekaiRemote.DefaultPort, null, ReSekaiRemote.LanPreference);
			}
			bool lan = ReSekaiGui.Check("允许局域网访问（手机不连 USB、用 Wi-Fi 时需要）", ReSekaiRemote.LanPreference);
			if (lan != ReSekaiRemote.LanPreference)
			{
				ReSekaiRemote.LanPreference = lan;
				if (ReSekaiRemote.IsRunning) ReSekaiRemote.Start(ReSekaiRemote.Port, null, lan);
			}
			if (!string.IsNullOrEmpty(ReSekaiRemote.LastError)) GUILayout.Label(ReSekaiRemote.LastError, ReSekaiGui.Label);
			if (!ReSekaiRemote.IsRunning) return;
			foreach (string url in ReSekaiRemote.Urls) GUILayout.Label(url + "/help", ReSekaiGui.Label);
			GUILayout.Label("令牌  " + ReSekaiRemote.Token, ReSekaiGui.Label);
			GUILayout.Label("给 AI 的提示词：" + ReSekaiRemote.AgentPrompt(), ReSekaiGui.Small);
			GUILayout.BeginHorizontal();
			if (ReSekaiGui.Btn("复制给 AI 的提示词")) GUIUtility.systemCopyBuffer = ReSekaiRemote.AgentPrompt();
			if (ReSekaiGui.Btn("换令牌")) ReSekaiRemote.NewToken();
			GUILayout.EndHorizontal();
			GUILayout.Label($"把提示词粘贴给 AI，后面接上你要它做的事。手机用 USB 时先 adb forward tcp:{ReSekaiRemote.Port} tcp:{ReSekaiRemote.Port}。", ReSekaiGui.Small);
		}

		private void SourceButton(string text, string url)
		{
			if (!ReSekaiGui.Toggle(text, masterUrlInput == url)) return;
			masterUrlInput = url;
			EnvironmentConfig.MasterDataBaseUrl = url;
		}

		private void ClearDownloads()
		{
			confirmClear = false;
			ReSekaiCacheGui.CleanNow(() =>
			{
				CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ClearCache();
				VLCdnClient.LoadCachedAsync().Forget();
			});
			statusLog = "已清理下载缓存";
		}

		private static void DrawConfirm(string text, Action yes, Action no)
		{
			ReSekaiGui.Fill(ReSekaiGui.Full, new Color(0f, 0f, 0f, 0.6f));
			float w = Mathf.Min(420f, ReSekaiGui.Area.width - 40f);
			Rect box = new Rect(ReSekaiGui.Area.center.x - w / 2f, ReSekaiGui.Area.center.y - 75f, w, 150f);
			GUI.Box(box, GUIContent.none, ReSekaiGui.Panel);
			GUI.Label(new Rect(box.x + 16f, box.y + 12f, w - 32f, 70f), text, ReSekaiGui.Center);
			float bw = (w - 48f) / 2f;
			if (GUI.Button(new Rect(box.x + 16f, box.yMax - 56f, bw, 42f), "取消", ReSekaiGui.ButtonStyle)) no();
			if (GUI.Button(new Rect(box.x + 32f + bw, box.yMax - 56f, bw, 42f), "确定", ReSekaiGui.Primary)) yes();
		}
	}
}
