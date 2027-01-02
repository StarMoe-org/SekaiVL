using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ReSekai;
using G = ReSekai.ReSekaiGui;

namespace Sekai.VLPlayer
{
	/// <summary>Start screen (VLBoot.unity): sync, pick a virtual live, download it and enter Core.unity. The list is in VLBootDashboard.List.</summary>
	public partial class VLBootDashboard : MonoBehaviour
	{
		private const float RowHeight = 58f;
		private const string PrefAudience = "INCLUDE_AUDIENCE";
		private const string PrefSelected = "SELECTED_LIVE";
		private static readonly string[] EnterSteps = { "下载资源", "转换贴图", "进入演出" };
		private static readonly string[] DownloadSteps = { "下载资源", "转换贴图" };

		/// <summary>The kinds of virtual live, in the order of the filter.</summary>
		private static readonly string[] TypeOrder = { "normal", "cheerful_carnival", "solo_virtual_live", "virtual_message", "beginner", "archive", "paid" };
		private static readonly string[] TypeNames = { "普通", "嘉年华", "单人", "留言", "新手", "回放", "付费" };

		private enum PartKind
		{
			Talk,
			Song,
			Message,
			Other
		}

		private struct Part
		{
			public PartKind Kind;
			public string Text;
		}

		// 继续观看: where the selected live was left, read when the selection changes.
		private int resumeOf = int.MinValue;
		private bool hasResume;
		private VLResume.Spot resume;

		private readonly List<Part> parts = new List<Part>();
		/// <summary>The live and the state of the servers the parts are of.</summary>
		private (int live, int version) partsOf;

		// The size of the faint number behind the header, worked out once per live and width.
		private int numberOf = int.MinValue, numberSize;
		private float numberAt;
		private ReSekaiLauncher launcher;
		private VLLive selected;
		private Vector2 detailScroll;
		private bool includeAudience;

		internal bool IsBusy => launcher.Busy;
		internal string StatusLine => launcher.Status;
		internal float Progress => launcher.Progress;
		/// <summary>The lives of at least one server are here.</summary>
		internal static bool IsLoaded => VLServers.Open.Length > 0;

		/// <summary>Remote control: download and enter like the button does. Returns why it cannot, or null.</summary>
		internal string RemoteEnter(int id, bool audience)
		{
			if (launcher.Busy) return "正在处理其他任务，请稍后再试";
			VLLive vl = VLCatalog.Of(id);
			if (vl == null) return $"没有可播放的演出 {id}";
			selected = vl;
			includeAudience = audience;
			PrepareAndEnterAsync(vl, true).Forget();
			return null;
		}

		private void Awake()
		{
			EnsureListPrefsLoaded();
			launcher = new ReSekaiLauncher(new ReSekaiLauncher.Host
			{
				Page = "演出",
				Sync = force => SyncAsync(force).Forget(),
				CacheCleaned = () =>
				{
					CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ClearCache();
					ReSekaiServers.LookAgain();
					if (ReSekaiServers.IsOn(VLServers.Japan)) VLCdnClient.LoadCachedAsync().Forget();
				},
				DataCard = s => servers.Draw(s), FailedCard = ReSekaiServersCard.Key,
				OtherSync = () => VLServers.Progress,
				RemoteCan = "进入演出、截图、设置机位、编辑关键帧、录制",
				// The player's settings (画质, 帧率, HDR, 声音, 手柄按键 …) under 显示: the same drawing code as the player's
				// 设置 drawer, so a setting has one place and one look whether a live runs or not.
				LeftCards = s => ReSekai.ReSekaiPlayerSettings.DrawSettingsPageCards(s),
				Downloads = new ReSekaiDownloadsPage.App
				{
					Unit = "场", Noun = "演出", Playing = "观看演出时", Verb = "进入演出",
					Shares = "和其他演出共用的服装、舞台会保留。", Keeps = "收藏和观看进度不变，进入时会重新下载。", LooseNote = "播放和取消的下载留下的",
					Queue = new ReSekaiDownloads.Host { List = VLDownloads.List, ListKey = VLDownloads.ListKey, Version = VLDownloads.Version, Elsewhere = VLDownloads.IsElsewhere },
					Make = (kind, key) => VLDownloads.Make(kind, key, includeAudience), Covers = VLDownloads.Covers,
					CanPlay = item => VLCatalog.Of(item.key) != null,
					Play = item =>
					{
						VLLive vl = VLCatalog.Of(item.key);
						if (vl == null || launcher.Busy) return;
						launcher.Page = 0;
						Select(vl);
						locateSelected = true;
						PrepareAndEnterAsync(vl, true).Forget();
					},
					Batches = VLDownloads.Batches(() => lives, () => typeFilter == null ? string.Empty : $"（{(typeFilter == TypeFavorites ? "收藏" : TypeName(typeFilter))}）")
				}
			});
			download = new ReSekaiDownloadButton(launcher);
			servers = new ReSekaiServersCard(launcher, ServersApp());
		}

		private ReSekaiDownloadButton download;

		/// <summary>The settings page's card 区服.</summary>
		private ReSekaiServersCard servers;

		private ReSekaiServersCard.App ServersApp() => new ReSekaiServersCard.App
		{
			Note = "已开启区服的演出合并显示，未开启的区服不会连接。开启时下载主数据（演出、歌曲等数据表）和资源清单（文件列表）；模型、歌曲和语音在进入演出时下载。",
			MainNote = "演出名称、开演时间、歌名和默认字幕语言以主区服为准。", TablesNote = "演出、歌曲等数据表", FilesNote = "资源清单、模型、歌曲和语音",
			Idle = () => !launcher.Busy, Online = () => net == ReSekaiLauncher.NetState.Online, Open = () => VLServers.Open, Main = () => VLServers.Main,
			SetMain = server =>
			{
				ReSekaiServers.MainKey = server.Key;
				ApplyServersAsync().Forget();
			},
			Switch = SwitchServer,
			Sync = server =>
			{
				if (server is ReSekaiOtherServer other) ReSekaiServers.Update(other);
				else SyncAsync(true).Forget();
			}
		};

		/// <summary>
		/// On: what is on the disk shows at once and is updated; off: what only that server has goes, nothing more is asked of
		/// it, its files stay. Japan is no different, but its sync is the page's own.
		/// </summary>
		private void SwitchServer(ReSekaiServer server, bool on)
		{
			if (!ReSekaiServers.Set(server, on)) return;
			if (server is ReSekaiOtherServer other)
			{
				ApplyServersAsync().Forget();
				if (on) ReSekaiServers.Update(other);
				return;
			}
			if (on)
			{
				SyncAsync(false).Forget();
				return;
			}
			VLCdnClient.BeginWithoutJapan();
			ApplyServersAsync().Forget();
		}

		private async UniTask ApplyServersAsync()
		{
			await VLServers.ApplyAsync();
			if (this == null) return;
			RebuildList();
			await ReSekaiDownloads.CheckAsync();
		}

		private void Start()
		{
			Screen.sleepTimeout = SleepTimeout.NeverSleep;
			includeAudience = PlayerPrefs.GetInt(PrefAudience, 1) != 0;
			StartupAsync().Forget();
		}

		private void OnDestroy()
		{
			launcher.Dispose();
			// The search is written to disk here (not at every key) and with each selection.
			PlayerPrefs.Save();
			// The focus ring's state is static (ReSekaiGui): left showing, the list's ring could be drawn at its old place
			// over the live's loading panel and the player (DrawTooltip draws the last registered controls while nobody
			// feeds) until Menu took the pad. The list goes with VLBoot.unity when a live starts; back on the list the
			// first push shows the ring again.
			G.NavClear();
		}

		private void Update()
		{
			TickServers();
			// The settings page's 手柄按键 waits for a pad control only while its rows are drawn: ticked here too, so leaving
			// the page by mouse or touch cancels the wait instead of leaving the pad silenced (ReSekaiGamepad.Capturing).
			ReSekaiPlayerSettings.Tick();
			// A gamepad moves the focus ring through the list and the panels (south presses); east goes back like Escape.
			bool pad = ReSekaiGamepad.Connected;
			if (pad)
			{
				ReSekaiGamepad.InterfaceMode = true;
				ReSekaiPadNav.Feed();
			}
			// Esc, the mouse's back button (and a test's Back) through ReSekaiInput, as SekaiMV's list; the pad's east as the
			// player maps it (nothing while the settings page waits for a pad control: ReSekaiGamepad.Capturing).
			bool back = ReSekaiInput.PressedOnKeyboard(ReSekaiAction.Back) || (pad && ReSekaiGamepad.RawPressed(ReSekaiGamepad.Control.East));
			if (!back) return;
			// A text field with the keyboard (the search) takes the press: it only leaves the field.
			if (ReSekaiInput.Typing)
			{
				ReSekaiInput.LeaveField();
				return;
			}
			// The settings page's 手柄按键 waiting for a control: Esc cancels that, and goes no further back.
			if (ReSekaiPlayerSettings.TakeBack()) return;
			if (servers.IsOpen && !launcher.Asking) servers.Close();
			else if (filterOpen && !launcher.Asking && launcher.Page == 0) filterOpen = false;
			else launcher.Back();
		}

		/// <summary>How the servers answered in this run; kept over a live.</summary>
		private static ReSekaiLauncher.NetState net;
		private static bool started;

		private void SetNet(ReSekaiLauncher.NetState state) => launcher.Net = net = state;

		private async UniTaskVoid StartupAsync()
		{
			VLServers.Leave();
			if (started && IsLoaded && VLCdnClient.IsOfflineReady)
			{
				// Back from a live: everything is still loaded.
				RebuildList();
				launcher.Net = net;
				ReSekaiDownloads.CheckAsync().Forget();
				ReSekaiSongNames.RefreshAsync(net == ReSekaiLauncher.NetState.Online).Forget();
				EnterAgainAfterFailure();
				return;
			}
			started = true;
			// As SekaiMV and SekaiCP: sync at every start; offline, the data of the last sync.
			await launcher.Run("正在同步", true, ct => SyncCore(false, ct));
			ReSekaiSongNames.RefreshAsync(net == ReSekaiLauncher.NetState.Online).Forget();
			EnterAgainAfterFailure();
		}

		/// <summary>
		/// Japan first, when it is on; then the lives of the other servers as their last sync left them, and what is new there
		/// is downloaded behind the page. Only when there is nothing at all to show does the page wait for them.
		/// </summary>
		private async UniTask SyncCore(bool force, CancellationToken ct)
		{
			string why = null;
			bool online = true;
			if (ReSekaiServers.IsOn(VLServers.Japan))
			{
				online = await VLCdnClient.SyncAllAsync(force, SetStatus, ct);
				ct.ThrowIfCancellationRequested();
				if (!online)
				{
					why = launcher.Status;
					// Another server's lives need nothing of Japan's.
					if (!await VLCdnClient.LoadCachedAsync(SetStatus)) VLCdnClient.BeginWithoutJapan();
				}
			}
			else VLCdnClient.BeginWithoutJapan();
			await VLServers.ApplyAsync(ct);
			ReSekaiServers.Update();
			if (!IsLoaded && ReSekaiServers.Progress.running)
			{
				while (!IsLoaded && ReSekaiServers.Progress.running)
				{
					ReSekaiOtherServer now = ReSekaiServers.Others.FirstOrDefault(s => s.State.Running);
					if (now != null) SetStatus($"正在下载{now.Name}的{now.State.Current.Name}，{now.State.Current.Amount}");
					await UniTask.Yield(ct);
					if (!ReSekaiServers.Others.Any(s => ReSekaiServers.IsOn(s) && ReSekaiServers.IsHere(s))) continue;
					await VLServers.ApplyAsync(ct);
				}
				online = IsLoaded;
				if (!online) why = ReSekaiServers.Others.FirstOrDefault(s => s.State.Failed)?.State.Current.Error ?? "数据下载失败";
			}
			SetNet(online ? ReSekaiLauncher.NetState.Online : IsLoaded ? ReSekaiLauncher.NetState.Offline : ReSekaiLauncher.NetState.Failed);
			if (!online) launcher.Status = IsLoaded ? "离线：仅可播放已下载的演出。" + why : why + "（首次使用需要联网）";
			RebuildList();
			await ReSekaiDownloads.CheckAsync();
		}

		/// <summary>Every frame: what the syncs behind the page brought, and without Japan how they went.</summary>
		private void TickServers()
		{
			if (launcher.Busy) return;
			VLServers.Tick(names =>
			{
				if (this == null) return;
				RebuildList();
				ReSekaiDownloads.CheckAsync().Forget();
				if (names.Length > 0) launcher.Say(names + "的演出已更新", ReSekaiToastKind.Success);
			});
			if (searchFilter.Trim().Length > 0 && listedNames != ReSekaiSongNames.Version) RebuildList();
			if (!started || ReSekaiServers.IsOn(VLServers.Japan) || ReSekaiServers.Progress.running) return;
			bool failed = ReSekaiServers.Progress.failed && !ReSekaiServers.Others.Any(s => ReSekaiServers.IsOn(s) && s.State.Current != null && !s.State.Failed);
			ReSekaiLauncher.NetState state = !failed ? ReSekaiLauncher.NetState.Online : IsLoaded ? ReSekaiLauncher.NetState.Offline : ReSekaiLauncher.NetState.Failed;
			if (state != net) SetNet(state);
		}

		/// <summary>重试 on the player's failure panel came back here: download, prepare and enter the same live again.</summary>
		private void EnterAgainAfterFailure()
		{
			if (!VLResume.TakeRetry(out int id, out bool audience, out long at)) return;
			if (launcher.Busy) return;
			VLLive vl = VLCatalog.Of(id);
			if (vl == null)
			{
				launcher.Say($"无法重试：没有可播放的演出 {id}", ReSekaiToastKind.Error);
				return;
			}
			Select(vl);
			locateSelected = true;
			includeAudience = audience;
			PrepareAndEnterAsync(vl, true, at).Forget();
		}

		private void SetStatus(string text)
		{
			launcher.Status = text;
		}

		private static int TypeRank(string type)
		{
			int i = Array.IndexOf(TypeOrder, type);
			return i >= 0 ? i : TypeOrder.Length;
		}

		private static string TypeName(string type)
		{
			int i = Array.IndexOf(TypeOrder, type);
			return i >= 0 ? TypeNames[i] : string.IsNullOrEmpty(type) ? "其他" : type;
		}

		private async UniTaskVoid SyncAsync(bool force)
		{
			if (!ReSekaiServers.IsOn(VLServers.Japan) && IsLoaded)
			{
				ReSekaiServers.Update();   // each server says on the settings page how far it is
				return;
			}
			await launcher.Run("正在同步", true, ct => SyncCore(force, ct));
		}

		/// <summary><paramref name="resumeAt"/>: the position to continue from (继续观看), -1 from the top.</summary>
		private async UniTaskVoid PrepareAndEnterAsync(VLLive vl, bool enterAfterDownload, long resumeAt = -1L)
		{
			if (vl == null) return;
			string title = (enterAfterDownload ? "正在准备" : "正在下载") + $"「{vl.Name}」";
			bool entering = false;
			await launcher.Run(title, false, async ct =>
			{
				ReSekaiServer side = vl.Side;
				if (side == VLServers.Japan && !VLCdnClient.IsCdnReady && !VLCdnClient.IsOfflineReady) await SyncOrThrow(ct);
				await VLServers.ReadyAsync(side, ct);
				VLServers.Enter(side);

				var bootData = new VirtualLiveBootData { IncludeAudienceAvatars = includeAudience, Listed = vl };
				if (!bootData.PrepareSetlists(vl.IdIn(side))) throw new Exception($"演出 {vl.Key} 的节目单读取失败");

				// The first bundles say which characters, stages and songs the rest consists of.
				await EnsureDownloaded(bootData.GetPreDownloadAssetBundleNameList(), "1/2 ", 0f, 0.2f, ct);
				launcher.Status = "正在解析演出内容…";
				await UniTask.Yield();
				bootData.Subtitles = await VLSubtitles.LoadAsync(vl, side, bootData, net == ReSekaiLauncher.NetState.Online, ct);
				bootData.FinalizeAfterPreDownload();
				List<string> bundles = bootData.GetDownloadAssetBundleNameList();
				await EnsureDownloaded(bundles, "2/2 ", 0.2f, 0.9f, ct);

				launcher.Step = 1;
				await ReSekaiBundlePatcher.PrepareAsync(VLCdnClient.GetStoragePaths(bundles), (done, total) =>
				{
					launcher.Status = $"转换贴图 {done}/{total}（每个文件仅需转换一次）";
					launcher.Progress = 0.9f + 0.1f * done / Mathf.Max(1, total);
				}, ct);

				ReSekaiDownloads.Record(VLDownloads.LiveItem(vl, bootData.IncludeAudienceAvatars), bundles.Concat(bootData.GetPreDownloadAssetBundleNameList()));
				launcher.Status = $"「{vl.Name}」已就绪";
				if (!enterAfterDownload) return;
				launcher.Step = 2;
				launcher.Progress = 1f;
				VirtualLiveBootData.ActiveBootData = bootData;
				// Set just before the scene changes, so a cancelled download leaves nothing behind.
				VLResume.SetStart(vl.Key, resumeAt);
				PlayerPrefs.Save();
				Sekai.Core.EntryPoint.PlayMode = Sekai.Core.PlayMode.SuperVirtualLive;
				CP.SingletonMonoBehaviour<SceneManager>.Instance.RequestScene(SceneManager.Scene.Core);
				entering = true;
			}, enterAfterDownload ? EnterSteps : DownloadSteps);
			if (!entering) VLServers.Leave();
		}

		private async UniTask SyncOrThrow(CancellationToken ct)
		{
			bool ok = await VLCdnClient.SyncAllAsync(false, SetStatus, ct);
			ct.ThrowIfCancellationRequested();
			if (!ok) throw new Exception(launcher.Status);
			SetNet(ReSekaiLauncher.NetState.Online);
		}

		private async UniTask EnsureDownloaded(List<string> bundles, string prefix, float from, float to, CancellationToken ct)
		{
			List<string> missing = VLCdnClient.GetMissingBundles(bundles);
			if (missing.Count > 0 && VLServers.Side == VLServers.Japan && !VLCdnClient.IsCdnReady)
			{
				// Everything cached plays offline; only a download needs the network.
				await SyncOrThrow(ct);
				missing = VLCdnClient.GetMissingBundles(bundles);
			}
			await VLCdnClient.DownloadBundlesAsync(missing, (text, p) =>
			{
				launcher.Status = prefix + text;
				launcher.Progress = Mathf.Lerp(from, to, p);
			}, ct);
			launcher.Progress = to;
		}

		// ------------------------------------------------------------------ setlist

		private static IEnumerable<Part> Setlist(VLLive vl)
		{
			foreach (VLServerLives.Part part in vl.Parts)
			{
				if (part.IsTalk) yield return new Part { Kind = PartKind.Talk, Text = "MC" };
				else if (part.IsSong) yield return new Part { Kind = PartKind.Song, Text = VLCatalog.TitleOf(part.Music) ?? $"歌曲 {part.Music}" };
				else if (part.Type == "virtual_message") yield return new Part { Kind = PartKind.Message, Text = "语音留言" };
				else yield return new Part { Kind = PartKind.Other, Text = part.Type };
			}
		}

		/// <summary>The setlist as numbered lines (the remote control's list of lives).</summary>
		internal static IEnumerable<string> DescribeSetlist(VLLive vl)
		{
			int index = 1;
			foreach (Part part in Setlist(vl))
			{
				yield return $"{index++}.  {(part.Kind == PartKind.Song ? "♪ " : string.Empty)}{part.Text}";
			}
		}

		private void Select(VLLive vl)
		{
			selected = vl;
			detailScroll = Vector2.zero;
			PlayerPrefs.SetInt(PrefSelected, vl.Key);
			PlayerPrefs.Save();
		}

		/// <summary>Where the selected live was left, if it can be continued (read once per selection).</summary>
		private bool ResumeOfSelected(out VLResume.Spot spot)
		{
			if (selected == null)
			{
				spot = default;
				return false;
			}
			if (resumeOf != selected.Key)
			{
				resumeOf = selected.Key;
				hasResume = VLResume.TryGet(selected.Key, out resume);
			}
			spot = resume;
			return hasResume;
		}

		// ------------------------------------------------------------------ drawing

		/// <summary>A dialog was up at the last OnGUI.</summary>
		private bool dialogShown;

		private void OnGUI()
		{
			bool filtering = filterOpen && launcher.Page == 0, editing = servers.IsOpen;
			// The search field keeps the keyboard when a button is clicked: a dialog opening over it takes it away.
			bool dialog = filtering || editing;
			if (dialog && !dialogShown) GUIUtility.keyboardControl = 0;
			dialogShown = dialog;
			Rect body = launcher.Begin(dialog);
			if (launcher.Page != 0)
			{
				launcher.DrawPage(body);
			}
			else if (body.width < 720f)
			{
				// Portrait: list on top, details below.
				float h = Mathf.Round(body.height * 0.46f);
				DrawList(new Rect(body.x, body.y, body.width, h - 5f));
				DrawDetail(new Rect(body.x, body.y + h + 5f, body.width, body.height - h - 5f));
			}
			else
			{
				float gap = launcher.Compact ? 10f : 20f;
				float w = Mathf.Round(Mathf.Clamp(body.width * 0.405f, 300f, 620f));
				DrawList(new Rect(body.x, body.y, w, body.height));
				DrawDetail(new Rect(body.x + w + gap, body.y, body.width - w - gap, body.height));
			}
			if (filtering)
			{
				launcher.BeginModal();
				DrawFilterDialog();
			}
			else if (editing)
			{
				launcher.BeginModal();
				servers.DrawDialog();
			}
			launcher.End();
		}

		private void DrawDetail(Rect rect)
		{
			G.Panel(rect);
			if (selected == null)
			{
				G.Text(rect, IsLoaded ? "请在左侧选择演出" : "同步完成后将在此显示演出内容", 14, G.TextFaint, false, TextAnchor.MiddleCenter);
				if (launcher.Busy) launcher.DrawBusy(new Rect(rect.x + 24f, rect.yMax - 108f, rect.width - 48f, 84f));
				return;
			}
			if (partsOf != (selected.Key, VLServers.Version))
			{
				partsOf = (selected.Key, VLServers.Version);
				parts.Clear();
				parts.AddRange(Setlist(selected));
			}
			bool compact = launcher.Compact || rect.height < 500f;
			float pad = compact ? 14f : 32f;
			bool repaint = Event.current.type == EventType.Repaint;

			// Header of the live: number, date, name.
			float heroHeight = compact ? 84f : 198f;
			Rect hero = new Rect(rect.x, rect.y, rect.width, heroHeight);
			G.HeaderBand(hero, 20f);
			string number = selected.Key.ToString();
			string date = DateTimeOffset.FromUnixTimeMilliseconds(selected.StartAt).LocalDateTime.ToString("yyyy-MM-dd");
			int songs = parts.Count(p => p.Kind == PartKind.Song), talks = parts.Count(p => p.Kind == PartKind.Talk);
			string summary = $"{parts.Count} 段节目 · {songs} 首歌 · {talks} 段 MC";
			using (G.Slate())
			{
				if (compact)
				{
					float tagWidth = G.TagWidth("No. " + number, 12, ReSekaiFont.Mono);
					G.Tag(new Rect(hero.x + pad, hero.y + 14f, tagWidth, 22f), "No. " + number, Color.white, G.Colors.Button, 12, ReSekaiFont.Mono);
					float about = hero.x + pad + tagWidth + 10f;
					string aboutText = date + (VLServers.BadgeOf(selected.Owners) != null ? "  " + OwnersText(selected) : string.Empty) + "  " + summary;
					float button = DrawFavoriteButton(hero.xMax - pad, hero.y + 4f, 36f, about + G.Measure(aboutText, 12));
					G.Line(new Rect(about, hero.y + 14f, Mathf.Max(0f, button - 10f - about), 22f), aboutText, 12, G.TextDim);
					Rect title = new Rect(hero.x + pad, hero.y + 42f, hero.width - pad * 2f, 30f);
					G.CopyOnClick(new Rect(title.x, title.y, Mathf.Min(title.width, G.Measure(selected.Name, 19, true)), title.height), selected.Name);
					G.Line(title, selected.Name, 19, G.TextColor, true);
				}
				else
				{
					float titleWidth = Mathf.Max(260f, hero.width * 0.64f - pad);
					if (repaint)
					{
						if (numberOf != selected.Key || numberAt != hero.width)
						{
							numberOf = selected.Key;
							numberAt = hero.width;
							// Beside the title when there is room, behind its end when there is not: 30 % to 50 % of the width,
							// however many digits the number has.
							float free = hero.width - 42f - pad - G.ParagraphWidth(selected.Name, 28, titleWidth, true);
							float share = Mathf.Clamp(free, hero.width * 0.3f, hero.width * 0.5f);
							numberSize = Mathf.Clamp(Mathf.RoundToInt(share / (number.Length * 0.6f)), 72, 168);
						}
						G.Text(new Rect(hero.x, hero.y - 6f, hero.width - 22f, hero.height + 6f), number, numberSize, new Color(1f, 1f, 1f, 0.1f), false, TextAnchor.MiddleRight, true, ReSekaiFont.Display);
					}
					float tagWidth = G.TagWidth("No. " + number, 12, ReSekaiFont.Mono);
					G.Tag(new Rect(hero.x + pad, hero.y + 30f, tagWidth, 24f), "No. " + number, Color.white, G.Colors.Button, 12, ReSekaiFont.Mono);
					G.Text(new Rect(hero.x + pad + tagWidth + 12f, hero.y + 30f, 240f, 24f), date + " 开演", 12, G.TextDim, false, TextAnchor.MiddleLeft, false, ReSekaiFont.Mono);
					DrawFavoriteButton(hero.xMax - pad, hero.y + 22f, G.ControlHeight, hero.x + pad + tagWidth + 12f + 120f);
					float titleHeight = Mathf.Min(G.ParagraphHeight(selected.Name, 28, titleWidth, true), 80f);
					// On one line the name is in the game's face like the other apps' titles; a name that wraps stays Source Han Sans.
					Rect title = new Rect(hero.x + pad, hero.y + 66f, titleWidth, titleHeight);
					float nameWidth = G.Measure(selected.Name, 28, true, ReSekaiFont.Game);
					bool oneLine = nameWidth <= titleWidth;
					G.CopyOnClick(new Rect(title.x, title.y, oneLine ? nameWidth : G.ParagraphWidth(selected.Name, 28, titleWidth, true), titleHeight), selected.Name);
					if (oneLine) G.Text(title, selected.Name, 28, G.TextColor, true, TextAnchor.MiddleLeft, false, ReSekaiFont.Game);
					else G.Paragraph(title, selected.Name, 28, G.TextColor, true);
					G.Text(new Rect(hero.x + pad, hero.y + 72f + titleHeight, hero.width - pad * 2f, 22f), summary, 13, G.TextDim);
				}
			}

			// Actions at the bottom.
			float barHeight = compact ? 68f : 112f;
			Rect bar = new Rect(rect.x + pad, rect.yMax - barHeight, rect.width - pad * 2f, barHeight);
			// The bar is a shade off the panel (G.FootColor), under a hairline that runs the panel's width.
			G.RoundCorners(new Rect(rect.x, bar.y, rect.width, rect.yMax - bar.y), new Vector4(0f, 0f, 20f, 20f), G.FootColor);
			G.Fill(new Rect(rect.x, bar.y, rect.width, 1.5f), G.Hairline);
			Rect actions = compact ? new Rect(bar.x, bar.y + 10f, bar.width, 48f) : new Rect(bar.x, bar.y + 14f, bar.width, 84f);
			if (!launcher.DrawBusy(actions)) DrawActions(actions, compact);

			// The setlist between the two.
			float top = hero.yMax + (compact ? 10f : 24f);
			if (!compact)
			{
				float headingWidth = G.Measure("节目单", 15, true);
				string owners = OwnersText(selected);
				float ownersWidth = Mathf.Min(G.Measure(owners, 12) + 2f, rect.width * 0.5f);
				G.Line(new Rect(rect.xMax - pad - ownersWidth, top + 1f, ownersWidth, 24f), owners, 12, G.TextDim, false, TextAnchor.MiddleRight);
				G.Text(new Rect(rect.x + pad, top, headingWidth + 4f, 24f), "节目单", 15, G.TextColor, true);
				G.Line(new Rect(rect.x + pad + headingWidth + 12f, top + 1f, rect.width - pad * 2f - headingWidth - 24f - ownersWidth, 24f), "按演出顺序排列，进入后可按章节跳转", 12, G.TextDim);
				top += 36f;
			}
			const float pitch = 52f;
			Rect view = new Rect(rect.x + pad, top, rect.xMax - rect.x - pad - 8f, bar.y - top - (compact ? 8f : 16f));
			float width = Mathf.Min(G.BeginScroll(11, view, ref detailScroll, parts.Count * pitch - 6f), rect.width - pad * 2f);
			for (int i = 0; i < parts.Count; i++)
			{
				if (!repaint) break;
				Part part = parts[i];
				bool song = part.Kind == PartKind.Song;
				Rect row = new Rect(0f, i * pitch, width, pitch - 6f);
				G.Round(row, 12f, G.Raised);
				G.Text(new Rect(row.x + 16f, row.y, 30f, row.height), (i + 1).ToString("00"), 12, G.TextFaint, false, TextAnchor.MiddleLeft, false, ReSekaiFont.Mono);
				Rect tile = new Rect(row.x + 54f, row.center.y - 15f, 30f, 30f);
				G.Round(tile, 8f, song ? G.Accent(0.18f) : G.SelectedColor);
				ReSekaiIcons.Draw(tile, song ? ReSekaiIcon.Music : ReSekaiIcon.Mic, song ? G.AccentInk : G.TextDim, 16f);
				string kind = song ? "歌曲" : part.Kind == PartKind.Talk ? "谈话" : part.Kind == PartKind.Message ? "留言" : string.Empty;
				float kindWidth = G.Measure(kind, 12);
				G.Text(new Rect(row.xMax - 14f - kindWidth, row.y, kindWidth + 2f, row.height), kind, 12, G.TextFaint);
				G.Line(new Rect(row.x + 98f, row.y, row.width - 98f - kindWidth - 28f, row.height), part.Text, 14, G.TextColor, song);
			}
			G.EndScroll();
		}

		/// <summary>
		/// 收藏 at the right of the live's header; returns where it begins. Where it would run into
		/// <paramref name="leftLimit"/> it shows its icon only (the label becomes the tip).
		/// </summary>
		private float DrawFavoriteButton(float right, float y, float height, float leftLimit)
		{
			bool fav = VLFavorites.Has(selected.Key);
			// One width for both labels, so the button stays put when it is pressed.
			float width = G.ButtonWidth("已收藏", ReSekaiIcon.StarFilled, 13, height, null, ReSekaiIcon.None, null, true, 14f);
			bool iconOnly = right - width < leftLimit + 10f;
			if (iconOnly) width = height;
			if (G.Button(new Rect(right - width, y, width, height), iconOnly ? null : fav ? "已收藏" : "收藏", fav ? ReSekaiIcon.StarFilled : ReSekaiIcon.Star, fav ? G.Look.Tinted : G.Look.Accent, false,
				iconOnly ? (fav ? "已收藏（点击取消收藏）" : "收藏") : fav ? "点击取消收藏" : "加入「收藏」分类", null, 13))
			{
				VLFavorites.Toggle(selected.Key);
				RebuildList();
				// The list stays where it is, also when the live has just left 收藏.
				locateSelected = false;
			}
			return right - width;
		}

		/// <summary>
		/// A live left part-way: one primary action, 继续观看 (with the time it continues from), and 从头开始 beside it.
		/// When the row is short 仅下载 shrinks to its icon, then the time moves into the tip, so the audience switch
		/// keeps its place where it can.
		/// </summary>
		private void DrawResumeActions(ref G.Row row, VLResume.Spot spot, float h, bool compact)
		{
			string at = VLResume.FormatOffset(spot.OffsetMs);
			string where = string.IsNullOrEmpty(spot.Chapter) ? at : $"「{spot.Chapter}」{at}";
			string resumeTip = $"从上次离开的位置继续播放（{where}）";
			float room = row.Free - 64f - G.Measure("加载观众席", 14, true);
			string hint = at;
			float resumeWidth = G.ButtonWidth("继续观看", ReSekaiIcon.Play, 15, h, null, ReSekaiIcon.None, hint, true, compact ? 16f : 26f);
			float restartWidth = G.ButtonWidth("从头开始", ReSekaiIcon.ChapterPrev, 14, h, null, ReSekaiIcon.None, null, true, compact ? 14f : 22f);
			float downloadWidth = download.On ? ReSekaiDownloadButton.Width(h, compact ? 10f : 16f) : G.ButtonWidth("仅下载", ReSekaiIcon.Download, 14, h, null, ReSekaiIcon.None, null, true, compact ? 14f : 22f);
			bool downloadIcon = resumeWidth + restartWidth + downloadWidth + row.Gap * 2f > room;
			if (downloadIcon) downloadWidth = h;
			if (resumeWidth + restartWidth + downloadWidth + row.Gap * 2f > room)
			{
				hint = null;
				resumeWidth = G.ButtonWidth("继续观看", ReSekaiIcon.Play, 15, h, null, ReSekaiIcon.None, null, true, compact ? 16f : 26f);
			}
			// The switch for the audience stays: 从头开始 gives way, too.
			bool restartIcon = resumeWidth + restartWidth + downloadWidth + row.Gap * 2f > room;
			if (restartIcon) restartWidth = h;
			if (G.Button(row.FromRight(resumeWidth), "继续观看", ReSekaiIcon.Play, G.Look.Accent, false, resumeTip, null, 15, ReSekaiIcon.None, hint))
			{
				PrepareAndEnterAsync(selected, true, spot.TimeMs).Forget();
			}
			if (G.Button(row.FromRight(restartWidth), restartIcon ? null : "从头开始", ReSekaiIcon.ChapterPrev, G.Look.Panel, false, restartIcon ? "从头开始：从第一段开始播放" : "从第一段开始播放", null, 14, ReSekaiIcon.None, null, true))
			{
				PrepareAndEnterAsync(selected, true).Forget();
			}
			DrawDownload(row.FromRight(downloadWidth), downloadIcon);
		}

		/// <summary>下载 in the queue; in a browser (no queue) the job that blocks the page, as before.</summary>
		private void DrawDownload(Rect r, bool icon)
		{
			if (download.On)
			{
				VLLive vl = selected;
				download.Draw(r, launcher.Net == ReSekaiLauncher.NetState.Online, () => VLDownloads.LiveItem(vl, includeAudience), icon);
				return;
			}
			if (G.Button(r, icon ? string.Empty : "仅下载", ReSekaiIcon.Download, G.Look.Panel, false, icon ? "仅下载：提前下载，稍后观看" : "提前下载，稍后观看", null, 14, ReSekaiIcon.None, null, true))
			{
				PrepareAndEnterAsync(selected, false).Forget();
			}
		}

		private void DrawActions(Rect r, bool compact)
		{
			if (Event.current.type == EventType.Layout) download.Refresh(selected.Key + "|" + includeAudience, () => IsLoaded ? VLDownloads.LiveItem(selected, includeAudience) : null, launcher.Net == ReSekaiLauncher.NetState.Online && !launcher.Busy);
			float h = 48f;
			float y = r.center.y - h / 2f;
			var row = new G.Row(r.x, r.xMax, y, h, 12f);
			bool was = GUI.enabled;
			GUI.enabled = was && IsLoaded;
			if (ResumeOfSelected(out VLResume.Spot spot))
			{
				DrawResumeActions(ref row, spot, h, compact);
			}
			else
			{
				float enterWidth = G.ButtonWidth("进入演出", ReSekaiIcon.Play, 15, h, null, ReSekaiIcon.None, null, true, compact ? 16f : 26f);
				if (G.Button(row.FromRight(enterWidth), "进入演出", ReSekaiIcon.Play, G.Look.Accent, false, null, null, 15)) PrepareAndEnterAsync(selected, true).Forget();
				float downloadWidth = download.On ? ReSekaiDownloadButton.Width(h, compact ? 10f : 16f) : G.ButtonWidth("仅下载", ReSekaiIcon.Download, 14, h, null, ReSekaiIcon.None, null, true, compact ? 14f : 22f);
				// The audience switch keeps room for its name: then only the icon.
				bool icon = row.Free - downloadWidth - row.Gap < 60f + G.Measure("加载观众席", 14, true);
				DrawDownload(row.FromRight(icon ? h : downloadWidth), icon);
			}
			GUI.enabled = was;

			// The audience: the whole label toggles it.
			Rect toggle = row.Rest();
			if (toggle.width < 120f) return;
			if (G.Click(toggle, 0x4AD1, out _, out _))
			{
				includeAudience = !includeAudience;
				PlayerPrefs.SetInt(PrefAudience, includeAudience ? 1 : 0);
			}
			if (Event.current.type != EventType.Repaint) return;
			G.DrawSwitch(new Rect(toggle.x, toggle.center.y - 12f, 44f, 24f), includeAudience);
			float tx = toggle.x + 58f;
			if (compact || toggle.width < 250f)
			{
				G.Line(new Rect(tx, toggle.y, toggle.xMax - tx, toggle.height), "加载观众席", 14, G.TextColor, true);
			}
			else
			{
				G.Line(new Rect(tx, toggle.center.y - 20f, toggle.xMax - tx, 22f), "加载观众席", 14, G.TextColor, true);
				G.Line(new Rect(tx, toggle.center.y + 1f, toggle.xMax - tx, 18f), "关闭后下载更少，运行更流畅", 12, G.TextDim);
			}
		}
	}
}
