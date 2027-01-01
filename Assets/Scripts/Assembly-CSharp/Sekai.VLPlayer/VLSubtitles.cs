using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using ReSekai;
using Sekai.Core.VirtualLive;
using Sekai.MCTimeline;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Timeline;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// What is said in a live's MCs and messages, as the open servers that have it wrote it. When a line is said is the
	/// playing data's; its text is found in the other servers' data of the same MC by its voice, which has one name
	/// everywhere. A server whose data cannot be had is only missing among the languages.
	/// </summary>
	public sealed class VLSubtitles
	{
		/// <summary>What a language is called, by the server's key.</summary>
		public static readonly Dictionary<string, string> LanguageNames = new Dictionary<string, string> { { "jp", "日文" }, { "cn", "简中" }, { "tw", "繁中" }, { "en", "英文" }, { "kr", "韩文" } };

		private const string PrefOn = "SUBTITLES_ON", PrefLanguage = "SUBTITLES_LANGUAGE";

		public static bool On
		{
			get => PlayerPrefs.GetInt(PrefOn, 0) != 0;
			set => PlayerPrefs.SetInt(PrefOn, value ? 1 : 0);
		}

		/// <summary>The server whose words are shown; empty: 主区服's.</summary>
		private static string Wanted
		{
			get => PlayerPrefs.GetString(PrefLanguage, string.Empty);
			set => PlayerPrefs.SetString(PrefLanguage, value);
		}

		private struct Line
		{
			public float Start, End;
			public string Voice, Text;
			public int Character3dId;
		}

		/// <summary>By the setlist entry's bundle.</summary>
		private readonly Dictionary<ReSekaiServer, Dictionary<string, List<Line>>> texts = new Dictionary<ReSekaiServer, Dictionary<string, List<Line>>>();

		/// <summary>The server the live is played from: its data says when.</summary>
		private readonly ReSekaiServer side;

		private VLSubtitles(ReSekaiServer side)
		{
			this.side = side;
		}

		/// <summary>The servers whose words there are, in the usual order.</summary>
		public ReSekaiServer[] Languages { get; private set; } = Array.Empty<ReSekaiServer>();

		public ReSekaiServer Language
		{
			get => Languages.FirstOrDefault(s => s.Key == Wanted) ?? Languages.FirstOrDefault(s => s == VLServers.Main) ?? (Languages.Contains(side) ? side : Languages.FirstOrDefault());
			set => Wanted = value.Key;
		}

		// ---------------------------------------------------------------- loading

		private static bool IsSpoken(MasterVirtualLiveSetlist part) => part.VirtualLiveSetlistType != VirtualLiveSetlistType.music;

		private static string BundleOf(MasterVirtualLiveSetlist part) => part.VirtualLiveSetlistType == VirtualLiveSetlistType.mc
			? AssetBundleNames.GetVirtualLivePerformerScenarioBundleName(part.assetbundleName)
			: AssetBundleNames.GetVirtualLivePerformerTimelineBundleName(part.assetbundleName);

		/// <summary>No longer than this for the other servers' words when a live is entered; hardly at all while nobody reads them.</summary>
		private static int WaitSeconds => On ? 8 : 2;

		/// <summary>
		/// The first bundles of the live are here. Fetches the same MCs of the other servers (some 25 KB each) and reads them
		/// all; each is closed at once, two servers' cannot be open together. Null when nobody speaks.
		/// </summary>
		internal static async UniTask<VLSubtitles> LoadAsync(VLLive live, ReSekaiServer side, VirtualLiveBootData boot, bool online, CancellationToken ct)
		{
			MasterVirtualLiveSetlist[] spoken = boot.Setlists.Where(p => IsSpoken(p) && !string.IsNullOrEmpty(p.assetbundleName)).GroupBy(p => p.assetbundleName).Select(g => g.First()).ToArray();
			if (spoken.Length == 0 || ReSekaiWeb.Active) return null;
			var made = new VLSubtitles(side);
			using (var limit = CancellationTokenSource.CreateLinkedTokenSource(ct))
			using (limit.CancelAfterSlim(TimeSpan.FromSeconds(WaitSeconds), DelayType.Realtime))
			{
				await UniTask.WhenAll(live.Owners.Where(s => s != side).Select(s => FetchAsync(s, spoken, online, limit.Token)).ToArray());
			}
			ct.ThrowIfCancellationRequested();
			AssetBundleManager bundles = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			foreach (ReSekaiServer server in live.Owners)
			{
				var lines = new Dictionary<string, List<Line>>();
				using (VLServers.As(server))
				{
					foreach (MasterVirtualLiveSetlist part in spoken)
					{
						string name = BundleOf(part);
						if (!bundles.ExistsBundleFile(name) || !ReSekaiDownloads.IsHere(name) || bundles.CheckNeedsDownload(name)) continue;
						try
						{
							List<Line> read = Read(part, name);
							if (read.Count > 0) lines[part.assetbundleName] = read;
						}
						catch (Exception ex)
						{
							Debug.LogWarning($"[VLSubtitles] {name}: {ex.Message}");
						}
					}
				}
				if (lines.Count > 0) made.texts[server] = lines;
			}
			if (!made.texts.ContainsKey(side)) return null;
			made.Languages = live.Owners.Where(made.texts.ContainsKey).ToArray();
			Debug.Log($"[VLSubtitles] {live.Key}: " + string.Join(", ", made.Languages.Select(s => $"{s.Key} {made.texts[s].Values.Sum(l => l.Count)}")));
			return made;
		}

		private static List<Line> Read(MasterVirtualLiveSetlist part, string bundle)
		{
			var lines = new List<Line>();
			if (part.VirtualLiveSetlistType == VirtualLiveSetlistType.mc)
			{
				MasterOfCeremonyData data = AssetBundleUtility.LoadAsset<MasterOfCeremonyData>(bundle, part.assetbundleName, disposeAssetBundle: true);
				foreach (CharacterTalkEvent e in data?.characterTalkEvents ?? Array.Empty<CharacterTalkEvent>())
				{
					lines.Add(new Line { Start = e.Time, End = e.Time + e.Duration, Voice = e.VoiceKey, Text = Clean(e.Serif), Character3dId = e.Character3dId });
				}
			}
			else
			{
				TimelineAsset data = AssetBundleUtility.LoadAsset<TimelineAsset>(bundle, part.assetbundleName, disposeAssetBundle: true);
				if (data == null) return lines;
				foreach (MCTimelineCharacterTalkTrack track in data.GetOutputTracks().OfType<MCTimelineCharacterTalkTrack>())
				{
					foreach (TimelineClip clip in track.GetClips())
					{
						if (clip.asset is CharacterTalkClip talk) lines.Add(new Line { Start = (float)clip.start, End = (float)clip.end, Voice = talk.CueName, Text = Clean(talk.Serif), Character3dId = track.CharacterId });
					}
				}
			}
			lines.Sort((a, b) => a.Start.CompareTo(b.Start));
			return lines;
		}

		/// <summary>Line ends as they are meant, wherever they were typed.</summary>
		private static string Clean(string text) => (text ?? string.Empty).Replace("\r", string.Empty).Replace("\\n", "\n").Trim();

		private static async UniTask FetchAsync(ReSekaiServer server, MasterVirtualLiveSetlist[] spoken, bool online, CancellationToken ct)
		{
			try
			{
				if (!await VLServers.LinesReadyAsync(server, ct)) return;
				AssetBundleManager bundles = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
				string[] names;
				using (VLServers.As(server)) names = spoken.Select(BundleOf).Where(bundles.ExistsBundleFile).ToArray();
				names = names.Concat(names.SelectMany(n => bundles.GetDependencies(n) ?? Array.Empty<string>())).Where(bundles.ExistsBundleFile).Distinct().ToArray();
				if (online) await UniTask.WhenAll(names.Where(n => !ReSekaiDownloads.IsHere(n)).Select(n => FetchOneAsync(bundles, server, n, ct)).ToArray());
			}
			catch (OperationCanceledException)
			{
				Debug.Log($"[VLSubtitles] {server.Key}: not in time");
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[VLSubtitles] {server.Key}: {ex.Message}");
			}
		}

		private static async UniTask FetchOneAsync(AssetBundleManager bundles, ReSekaiServer server, string name, CancellationToken ct)
		{
			if (server == VLServers.Japan && !ReSekaiSource.Mirror) await ReSekaiSync.EnsureCookieAsync(false, ct);
			string path = bundles.GetServerBundlePath(name), url = bundles.GetDownloadRequest(name, out string cookie);
			using (UnityWebRequest request = UnityWebRequest.Get(url))
			{
				if (!string.IsNullOrEmpty(cookie)) request.SetRequestHeader("Cookie", cookie);
				await request.SendWebRequest().ToUniTask(cancellationToken: ct);
				ReSekaiCache.WriteAllBytes(path, request.downloadHandler.data);
				bundles.ForgetMissingBundle(name);
			}
		}

		// ---------------------------------------------------------------- playing

		/// <summary>
		/// What is said at a time of a part of the show (seconds from its start) and who says it; false while nobody does. A
		/// line the chosen language does not have is shown as the playing data has it.
		/// </summary>
		public bool TryGet(BaseVirtualLiveData part, float time, out string words, out int character3dId)
		{
			words = null;
			character3dId = -1;
			string key = part?.Setlist?.assetbundleName;
			if (key == null || !texts[side].TryGetValue(key, out List<Line> cues)) return false;
			// The one that began last: they may overlap by a little.
			int at = -1;
			for (int i = 0; i < cues.Count && cues[i].Start <= time; i++)
			{
				if (time < cues[i].End && cues[i].Text.Length > 0) at = i;
			}
			if (at < 0) return false;
			Line cue = cues[at];
			words = cue.Text;
			character3dId = cue.Character3dId;
			ReSekaiServer language = Language;
			if (language == side || !texts[language].TryGetValue(key, out List<Line> lines)) return true;
			int same = string.IsNullOrEmpty(cue.Voice) ? -1 : lines.FindIndex(l => l.Voice == cue.Voice);
			if (same < 0 && lines.Count == cues.Count) same = at;
			if (same >= 0 && lines[same].Text.Length > 0) words = lines[same].Text;
			return true;
		}
	}
}
