using System;
using System.Collections.Generic;
using System.Linq;
using ReSekai;

namespace Sekai.VLPlayer
{
	/// <summary>One live as the page lists it, whichever servers have it.</summary>
	public sealed class VLLive
	{
		/// <summary>The live's number: the same on every server. The few numbers that mean another live on one of them get a place of their own.</summary>
		public int Key { get; internal set; }

		/// <summary>In 主区服's words where that has it.</summary>
		public string Name { get; internal set; }

		public string Type { get; internal set; }
		public long StartAt { get; internal set; }

		/// <summary>The open servers it is out in, in the order they are always shown.</summary>
		public ReSekaiServer[] Owners { get; internal set; }

		internal VLServerLives.Part[] Parts;
		internal readonly Dictionary<ReSekaiServer, VLServerLives.Live> In = new Dictionary<ReSekaiServer, VLServerLives.Live>();

		/// <summary>Who performs (1 to 26).</summary>
		internal int[] Cast;

		/// <summary>Its number in a server's tables.</summary>
		public int IdIn(ReSekaiServer server) => In[server].Id;

		/// <summary>
		/// The server whose files it is played from: the one it was downloaded from; else Japan, 主区服 or the first that has
		/// it. The voices are the same on all of them.
		/// </summary>
		public ReSekaiServer Side
		{
			get
			{
				ReSekaiDownloads.Item saved = ReSekaiDownloads.DownloadedOf(VLDownloads.Live, Key.ToString());
				if (saved?.bundles != null && saved.bundles.Count > 0)
				{
					ReSekaiServer from = VLServers.OfBundle(saved.bundles[0]);
					if (from != null && In.ContainsKey(from)) return from;
				}
				if (In.ContainsKey(VLServers.Japan)) return VLServers.Japan;
				ReSekaiServer main = VLServers.Main;
				return In.ContainsKey(main) ? main : Owners[0];
			}
		}
	}

	/// <summary>
	/// The lives of all open servers as one list, their search and what they are filtered by. A live is the same one on two
	/// servers when it has the same number and shares a part of its setlist; names, dates and titles are 主区服's where it has
	/// them. What another server has not opened yet is left out.
	/// </summary>
	public static class VLCatalog
	{
		private static readonly Dictionary<int, VLLive> lives = new Dictionary<int, VLLive>();

		/// <summary>All lives that can be played, newest number first.</summary>
		public static IReadOnlyList<VLLive> All { get; private set; } = Array.Empty<VLLive>();

		public static VLLive Of(int key) => lives.TryGetValue(key, out VLLive live) ? live : null;

		public static VLLive Of(string key) => int.TryParse(key, out int id) ? Of(id) : null;

		private const int OwnPlace = 1000000;

		internal static void Build()
		{
			lives.Clear();
			songs.Clear();
			long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			ReSekaiServer main = VLServers.Main;
			for (int i = 0; i < VLServers.Open.Length; i++)
			{
				ReSekaiServer server = VLServers.Open[i];
				foreach (VLServerLives.Live live in VLServers.LivesOf(server).Lives)
				{
					if (server != VLServers.Japan && live.StartAt > now) continue;
					if (!lives.TryGetValue(live.Id, out VLLive have)) lives.Add(live.Id, have = new VLLive { Key = live.Id });
					else if (!Same(have.Parts, live.Parts))
					{
						// Another live under the number. Often one that is in the list under its own already.
						if (lives.Values.Any(l => l.In.ContainsKey(server) ? l.In[server].Parts.Select(p => p.Bundle).SequenceEqual(live.Parts.Select(p => p.Bundle)) : false)) continue;
						int own = live.Id + OwnPlace * (Array.IndexOf(ReSekaiServers.All, server) + 1);
						if (lives.ContainsKey(own)) continue;
						lives.Add(own, have = new VLLive { Key = own });
					}
					have.In[server] = live;
					if (have.Parts != null && server != main) continue;
					have.Name = live.Name;
					have.Type = live.Type;
					have.StartAt = live.StartAt;
					have.Parts = live.Parts;
					have.Cast = live.Cast;
				}
			}
			foreach (VLLive live in lives.Values) live.Owners = VLServers.Open.Where(live.In.ContainsKey).ToArray();
			All = lives.Values.OrderByDescending(l => l.Key).ToArray();
		}

		private static bool Same(VLServerLives.Part[] a, VLServerLives.Part[] b)
		{
			return a.Any(p => !string.IsNullOrEmpty(p.Bundle) && Array.Exists(b, q => q.Bundle == p.Bundle));
		}

		// ---------------------------------------------------------------- names

		private static IEnumerable<ReSekaiServer> MainFirst => new[] { VLServers.Main }.Concat(VLServers.Open).Distinct();

		/// <summary>A song's title in 主区服, else in the first open server that has it; null when none does.</summary>
		public static string TitleOf(int musicId)
		{
			foreach (ReSekaiServer server in MainFirst)
			{
				if (VLServers.LivesOf(server) is VLServerLives of && of.Songs.TryGetValue(musicId, out string[] names)) return names[0];
			}
			return null;
		}

		public static string CharacterName(int id) => CharacterName(id, VLServers.Main);

		/// <summary>As that server calls them.</summary>
		public static string CharacterName(int id, ReSekaiServer first)
		{
			foreach (ReSekaiServer server in new[] { first }.Concat(MainFirst))
			{
				if (VLServers.LivesOf(server) is VLServerLives of && of.Characters.TryGetValue(id, out string name) && name.Length > 0) return name;
			}
			return id + " 号角色";
		}

		// ---------------------------------------------------------------- units

		public static readonly string[] UnitNames = { "VIRTUAL SINGER", "Leo/need", "MORE MORE JUMP!", "Vivid BAD SQUAD", "Wonderlands×Showtime", "25时，Nightcord见。" };

		/// <summary>The characters of a unit: 21 to 26 the virtual singers, 1 to 4 Leo/need, and so on.</summary>
		public static IEnumerable<int> MembersOf(int unit) => unit == 0 ? Enumerable.Range(21, 6) : Enumerable.Range(unit * 4 - 3, 4);

		public static readonly int[] Characters = Enumerable.Range(1, 5).SelectMany(MembersOf).Concat(MembersOf(0)).ToArray();

		/// <summary>
		/// A live is of the units whose own members perform. Virtual singers are guests of nearly every live: it is theirs
		/// when nobody else performs.
		/// </summary>
		public static bool IsOf(VLLive live, int unit) => unit == 0 ? live.Cast.Length > 0 && live.Cast.All(c => c > 20) : live.Cast.Any(c => c <= 20 && (c + 3) / 4 == unit);

		// ---------------------------------------------------------------- search

		/// <summary>The names a song is found by, folded for comparing.</summary>
		private sealed class SongNames
		{
			public readonly List<string> Names = new List<string>();
			public readonly List<(string text, string folded)> Aliases = new List<(string, string)>();
			public string Title;
		}

		private static readonly Dictionary<int, SongNames> songs = new Dictionary<int, SongNames>();
		private static int songsVersion;

		private static SongNames NamesOf(int musicId)
		{
			if (songsVersion != ReSekaiSongNames.Version)
			{
				songsVersion = ReSekaiSongNames.Version;
				songs.Clear();
			}
			if (songs.TryGetValue(musicId, out SongNames names)) return names;
			songs.Add(musicId, names = new SongNames { Title = TitleOf(musicId) ?? string.Empty });
			void Add(string text)
			{
				string folded = ReSekaiSongNames.Fold(text);
				if (folded.Length > 0 && !names.Names.Contains(folded)) names.Names.Add(folded);
			}
			foreach (ReSekaiServer server in VLServers.Open)
			{
				if (VLServers.LivesOf(server).Songs.TryGetValue(musicId, out string[] own))
				{
					Add(own[0]);
					Add(own[1]);
					// The lists know a song by its title in Japan.
					Add(ReSekaiSongNames.Chinese(own[0]));
				}
			}
			Add(ReSekaiSongNames.English(musicId).title);
			foreach (string alias in ReSekaiSongNames.Aliases(musicId))
			{
				string folded = ReSekaiSongNames.Fold(alias);
				if (folded.Length > 0) names.Aliases.Add((alias, folded));
			}
			return names;
		}

		/// <summary>
		/// Whether a live answers the search: its number, its name on any open server, or a song of its setlist by any of its
		/// names. Words separated by spaces must all be found. <paramref name="song"/>: the song that did it, null when the
		/// live's own name or number does.
		/// </summary>
		public static bool Matches(VLLive live, string query, out string song)
		{
			song = null;
			query = (query ?? string.Empty).Trim();
			if (query.Length == 0 || FindWord(live, query, out song)) return true;
			string[] words = query.Split(new[] { ' ', '　' }, StringSplitOptions.RemoveEmptyEntries);
			if (words.Length < 2) return false;
			string found = null;
			foreach (string word in words)
			{
				if (!FindWord(live, word, out string one)) return false;
				found = found ?? one;
			}
			song = found;
			return true;
		}

		private static bool FindWord(VLLive live, string word, out string song)
		{
			song = null;
			if (live.In.Values.Any(l => l.Id.ToString().Contains(word) || l.Name.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)) return true;
			string q = ReSekaiSongNames.Fold(word);
			if (q.Length > 0 && live.In.Values.Any(l => FoldedName(l).Contains(q))) return true;
			// Bare numbers are in too many aliases ("??1"): those must be the alias as it is written.
			bool number = q.Length > 0 && q.All(char.IsDigit);
			string alias = null;
			foreach (VLServerLives.Part part in live.Parts)
			{
				if (!part.IsSong) continue;
				SongNames names = NamesOf(part.Music);
				if (q.Length == 0 ? names.Title.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0 : names.Names.Any(n => n.Contains(q)))
				{
					song = names.Title;
					return true;
				}
				if (alias != null || q.Length == 0) continue;
				foreach ((string text, string folded) a in names.Aliases)
				{
					if (!(number ? a.text == word : a.folded == q || q.Length >= 2 && a.folded.Contains(q))) continue;
					alias = $"{names.Title}（别名 {a.text}）";
					break;
				}
			}
			song = alias;
			return alias != null;
		}

		private static readonly Dictionary<string, string> foldedNames = new Dictionary<string, string>();

		private static string FoldedName(VLServerLives.Live live)
		{
			if (!foldedNames.TryGetValue(live.Name, out string folded)) foldedNames[live.Name] = folded = ReSekaiSongNames.Fold(live.Name);
			return folded;
		}

		public static IEnumerable<VLLive> Find(string query) => All.Where(l => Matches(l, query, out _));
	}
}
