using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using ReSekai;
using UnityEngine;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// The five servers, all alike: the lives of those that are switched on are one list (<see cref="VLCatalog"/>). A live is
	/// played with the tables and the bundles of one server, its side: names of bundles carry the server's key
	/// (AssetBundleNames.Side) and the table manager answers from that server's tables. Japan can be switched off like any
	/// other, then nothing is asked of it. The switches and the sync are the same for all apps (<see cref="ReSekaiServers"/>).
	/// </summary>
	public static class VLServers
	{
		public static ReSekaiServer Japan => ReSekaiServer.Japan;

		/// <summary>What the last sync of a server besides Japan left.</summary>
		private sealed class Set
		{
			public string Folder, List;
			public DateTime ListTime;
			public VLServerLives Lives;

			/// <summary>Its bundles under their names in the one list; null while nothing needed them.</summary>
			public List<ReSekaiServerBundle> Bundles;
			/// <summary>All of them; else only those with the lines of the MCs.</summary>
			public bool Whole;
		}

		private static readonly Dictionary<ReSekaiServer, Set> sets = new Dictionary<ReSekaiServer, Set>();
		private static readonly Dictionary<string, string> urls = new Dictionary<string, string>(StringComparer.Ordinal);

		private static MasterDataManager Master => CP.SingletonMonoBehaviour<MasterDataManager>.Instance;

		private static AssetBundleManager Bundles => CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;

		static VLServers()
		{
			// China's, Taiwan's and Korea's tables come without "configs"; the game's defaults are in the code.
			string[] tables = MasterDataManager.RequiredMasterJsonFiles.Select(Path.GetFileNameWithoutExtension).Where(t => t != "configs").ToArray();
			ReSekaiServers.Use(_ => tables, _ => updated = true);
		}

		// ---------------------------------------------------------------- what is open

		/// <summary>The servers whose lives are on the page now: switched on, and their data is here.</summary>
		public static ReSekaiServer[] Open { get; private set; } = Array.Empty<ReSekaiServer>();

		/// <summary>Counted up whenever <see cref="Open"/>, 主区服 or what they have changes.</summary>
		public static int Version { get; private set; }

		public static bool JapanIsOpen => Open.Contains(Japan);

		/// <summary>主区服: names and dates are this one's where it has a live. The first open one while the chosen one is not open.</summary>
		public static ReSekaiServer Main
		{
			get
			{
				string key = ReSekaiServers.MainKey;
				return Open.FirstOrDefault(s => s.Key == key) ?? Open.FirstOrDefault() ?? Japan;
			}
		}

		internal static VLServerLives LivesOf(ReSekaiServer server) => server == Japan ? japanLives : sets.TryGetValue(server, out Set set) ? set.Lives : null;

		private static VLServerLives japanLives;

		/// <summary>What a badge says: the servers that have it, when not all open ones do; null when there is nothing to say.</summary>
		public static string BadgeOf(ReSekaiServer[] owners) => owners.Length == 0 || owners.Length >= Open.Length ? null : string.Join(" ", owners.Select(o => o.Code));

		// ---------------------------------------------------------------- whose bundles

		private static string Prefix(ReSekaiServer server) => server == Japan ? string.Empty : server.Key + AssetBundleNames.SideMark;

		/// <summary>The full address of another server's bundle (no signature needed), null for Japan's.</summary>
		public static string UrlOf(string bundleName) => bundleName != null && urls.TryGetValue(bundleName, out string url) ? url : null;

		/// <summary>The server a bundle is of, by its name.</summary>
		public static ReSekaiServer OfBundle(string bundleName)
		{
			int end = bundleName?.IndexOf(AssetBundleNames.SideMark) ?? -1;
			return end < 0 ? Japan : ReSekaiServers.All.FirstOrDefault(s => s.Key.Length == end && bundleName.StartsWith(s.Key, StringComparison.Ordinal));
		}

		/// <summary>The version of a server's bundles, as a download remembers it.</summary>
		public static string AssetVersionOf(ReSekaiServer server)
		{
			if (server == Japan) return EnvironmentConfig.VersionData?.AssetVersion ?? string.Empty;
			return sets.TryGetValue(server, out Set set) ? server.Key + "-" + Path.GetFileNameWithoutExtension(set.List) : string.Empty;
		}

		// ---------------------------------------------------------------- the side in use

		/// <summary>The server a live is played from now, or was last.</summary>
		public static ReSekaiServer Side { get; private set; } = ReSekaiServer.Japan;

		/// <summary>
		/// For what is worked out in one go (a list of files); puts the side in use back at the end. With another server than
		/// that, what is open is closed before and after: only while no live is being played.
		/// </summary>
		public static IDisposable As(ReSekaiServer server) => new Scope(server);

		private sealed class Scope : IDisposable
		{
			private readonly bool other;

			public Scope(ReSekaiServer server)
			{
				other = server != Side;
				if (other) CloseBundles();
				Point(server);
			}

			public void Dispose()
			{
				if (other) CloseBundles();
				Point(Side);
			}
		}

		/// <summary>The same bundle of two servers cannot be open at once, and the last live leaves its own open.</summary>
		private static void CloseBundles()
		{
			AssetManager assets = CP.SingletonMonoBehaviour<AssetManager>.Instance;
			assets.ForceDisposeAll();
			assets.ClearBundleElementCacheAll();
			assets.DeleteCacheGameObjectAll();
			Core.Live.WaterEyePresetSettings.Setup(null);
		}

		private static void Point(ReSekaiServer server)
		{
			AssetBundleNames.Side = Prefix(server);
			Master.Use(server.Key);
		}

		/// <summary>From <see cref="Enter"/> until <see cref="Leave"/>: a live is prepared or played, its bundles are open.</summary>
		private static bool entered;

		/// <summary>The side of the live that is entered.</summary>
		public static void Enter(ReSekaiServer server)
		{
			if (Side != server)
			{
				CloseBundles();
				if (Side != Japan) Master.Drop(Side.Key);
				Side = server;
			}
			entered = true;
			Point(server);
		}

		/// <summary>Back on the start page, or the live was only downloaded.</summary>
		public static void Leave() => entered = false;

		private static bool Clashes(ReSekaiServer server) => entered && Side != server;

		/// <summary>
		/// Everything it takes to work with a server's files is loaded: its whole list and its tables. Waits while a live of
		/// another server runs.
		/// </summary>
		public static async UniTask ReadyAsync(ReSekaiServer server, CancellationToken ct)
		{
			if (Clashes(server)) await UniTask.WaitUntil(() => !Clashes(server), cancellationToken: ct);
			if (server == Japan) return;
			await gate.WaitAsync(ct);
			try
			{
				if (!sets.TryGetValue(server, out Set set)) throw new Exception(server.Name + "的数据尚未下载");
				if (!set.Whole)
				{
					await ReadListAsync(server, set, true);
					PutBundles();
				}
				string version = set.Folder;
				if (Master.VersionOf(server.Key) == version) return;
				MasterDataManager.Tables tables = await MasterDataManager.ReadAsync(set.Folder, version);
				// One besides Japan's and those in use is enough.
				foreach (ReSekaiOtherServer other in ReSekaiServers.Others)
				{
					if (other != server && other != Side) Master.Drop(other.Key);
				}
				Master.Put(server.Key, tables);
			}
			catch (Exception ex) when (ex is Newtonsoft.Json.JsonException || ex is InvalidDataException || ex is EndOfStreamException)
			{
				Debug.LogException(ex);
				if (server is ReSekaiOtherServer other) ReSekaiServers.DropFiles(other, VLServerLives.Rules);
				throw new Exception(server.Name + "的数据文件损坏，已清除，请重新同步");
			}
			finally
			{
				gate.Release();
			}
		}

		// ---------------------------------------------------------------- the one list of bundles

		private const string Scenarios = "virtual_live/mc/scenario/", Timelines = "virtual_live/mc/timeline/";

		private static bool HasLines(string name) => name.StartsWith(Scenarios, StringComparison.Ordinal) || name.StartsWith(Timelines, StringComparison.Ordinal);

		private static async UniTask ReadListAsync(ReSekaiServer server, Set set, bool whole)
		{
			string prefix = Prefix(server), file = set.List;
			set.Bundles = await ReSekaiServers.WithFiles(() =>
			{
				List<ReSekaiServerBundle> all = ReSekaiServerList.Read(file);
				if (!whole)
				{
					var wanted = new HashSet<string>(all.Select(b => b.Element.bundleName).Where(HasLines));
					wanted.UnionWith(all.Where(b => wanted.Contains(b.Element.bundleName)).SelectMany(b => b.Element.dependencies).ToList());
					all = all.Where(b => wanted.Contains(b.Element.bundleName)).ToList();
				}
				foreach (ReSekaiServerBundle b in all)
				{
					b.Element.bundleName = prefix + b.Element.bundleName;
					for (int i = 0; i < b.Element.dependencies.Length; i++) b.Element.dependencies[i] = prefix + b.Element.dependencies[i];
				}
				return all;
			});
			set.Whole = whole;
		}

		private static void PutBundles()
		{
			urls.Clear();
			foreach (ReSekaiServerBundle b in sets.Values.Where(s => s.Bundles != null).SelectMany(s => s.Bundles)) urls[b.Element.bundleName] = b.Url;
			Bundles.SetOtherRegions(sets.Values.Where(s => s.Bundles != null).SelectMany(s => s.Bundles).Select(b => b.Element));
		}

		/// <summary>The bundles with the lines of the MCs of an open server are in the list; false when it has none.</summary>
		public static async UniTask<bool> LinesReadyAsync(ReSekaiServer server, CancellationToken ct)
		{
			if (server == Japan) return JapanIsOpen;
			await gate.WaitAsync(ct);
			try
			{
				if (!sets.TryGetValue(server, out Set set)) return false;
				if (set.Bundles != null) return true;
				await ReadListAsync(server, set, false);
				PutBundles();
				return true;
			}
			finally
			{
				gate.Release();
			}
		}

		// ---------------------------------------------------------------- sync

		/// <summary>One at a time changes the sets and the list of bundles.</summary>
		private static readonly SemaphoreSlim gate = new SemaphoreSlim(1);

		/// <summary>There is something new on the disk.</summary>
		private static bool updated;

		/// <summary>What a sync brought is being read, for the page to get.</summary>
		private static bool reading;

		/// <summary>How the others' syncs go, for the header.</summary>
		public static (bool running, float progress, bool failed) Progress
		{
			get
			{
				(bool running, float progress, bool failed) sync = ReSekaiServers.Progress;
				return !sync.running && reading ? (true, -1f, false) : sync;
			}
		}

		/// <summary>
		/// The switches, 主区服 or something on the disk changed: what is open, the list of lives and the list of bundles anew.
		/// Trouble with one server leaves the others as they are.
		/// </summary>
		public static async UniTask ApplyAsync(CancellationToken ct = default)
		{
			await gate.WaitAsync(ct);
			reading = true;
			try
			{
				foreach (ReSekaiOtherServer server in ReSekaiServers.Others)
				{
					if (!ReSekaiServers.IsOn(server))
					{
						sets.Remove(server);
						ReSekaiServers.DropClosed(server);
						continue;
					}
					try
					{
						await LoadSetAsync(server);
					}
					catch (Exception ex) when (!(ex is OperationCanceledException))
					{
						Debug.LogException(ex);
						ReSekaiServers.DropFiles(server, VLServerLives.Rules);
					}
				}
				bool japan = ReSekaiServers.IsOn(Japan) && !ReSekaiSync.WithoutJapan && Master.VersionOf(Japan.Key) != null;
				if (!japan) japanLives = null;
				else if (japanLives?.Data != Master.VersionOf(Japan.Key)) japanLives = VLServerLives.OfTables(Master, Japan.Key);
				Open = ReSekaiServers.All.Where(s => s == Japan ? japan : sets.ContainsKey(s)).ToArray();
				Version++;
				VLCatalog.Build();
				// Whose files are played or were downloaded: the whole list, for the sizes and for what is on the disk.
				var needed = new HashSet<ReSekaiServer>(VLCatalog.All.Select(l => l.Side));
				needed.UnionWith(ReSekaiDownloads.Downloaded.Concat(ReSekaiDownloads.Queue).Where(i => i.bundles != null && i.bundles.Count > 0).Select(i => OfBundle(i.bundles[0])));
				foreach (KeyValuePair<ReSekaiServer, Set> s in sets.ToList())
				{
					if (!needed.Contains(s.Key) || s.Value.Whole) continue;
					try
					{
						await ReadListAsync(s.Key, s.Value, true);
					}
					catch (Exception ex) when (!(ex is OperationCanceledException))
					{
						Debug.LogException(ex);
						sets.Remove(s.Key);
						ReSekaiServers.DropFiles((ReSekaiOtherServer)s.Key, VLServerLives.Rules);
						Open = Open.Where(o => o != s.Key).ToArray();
						Version++;
						VLCatalog.Build();
					}
				}
				PutBundles();
			}
			finally
			{
				reading = false;
				gate.Release();
			}
		}

		private static async UniTask LoadSetAsync(ReSekaiOtherServer server)
		{
			if (!ReSekaiServers.Current(server, out string folder, out string list)) return;
			DateTime time = File.GetLastWriteTimeUtc(list);
			if (sets.TryGetValue(server, out Set have) && have.Folder == folder && have.List == list && have.ListTime == time) return;
			VLServerLives lives = await ReSekaiServers.WithFiles(() => VLServerLives.Load(server.Key, folder));
			sets[server] = new Set { Folder = folder, List = list, ListTime = time, Lives = lives };
			ReSekaiCache.SetUsed(Path.GetDirectoryName(folder));
			ReSekaiCache.SetUsed(Path.GetDirectoryName(list));
			ReSekaiServers.Sweep(server, list);
			if (!server.State.Running)
			{
				server.State.Tables.Version = Path.GetFileName(folder);
				server.State.List.Version = ReSekaiServers.VersionOfList(list);
			}
			Debug.Log($"[VLServers] {server.Key} {Path.GetFileName(folder)} / {ReSekaiServers.VersionOfList(list)}: {lives.Lives.Length} lives");
		}

		/// <summary>Every frame of the start page while nothing runs on it: takes what a sync behind it brought.</summary>
		public static void Tick(Action<string> onAdded)
		{
			if (!updated || reading) return;
			updated = false;
			AddUpdatesAsync(onAdded).Forget();
		}

		private static async UniTaskVoid AddUpdatesAsync(Action<string> onAdded)
		{
			Dictionary<ReSekaiServer, Set> before = sets.ToDictionary(s => s.Key, s => s.Value);
			await ApplyAsync();
			onAdded(string.Join("、", sets.Where(s => !before.TryGetValue(s.Key, out Set was) || was != s.Value).Select(s => s.Key.Name)));
		}
	}
}
