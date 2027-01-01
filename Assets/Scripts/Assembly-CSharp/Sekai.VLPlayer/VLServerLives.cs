using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using ReSekai;
using UnityEngine;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// What the list of lives needs of one server's tables: its lives, and the names of songs and characters. Kept beside
	/// the server's tables once worked out (servers/&lt;key&gt;/cache), so a start does not read those of every server.
	/// </summary>
	[JsonObject(MemberSerialization.Fields)]
	internal sealed class VLServerLives
	{
		/// <summary>Counted up when what is kept changes.</summary>
		internal const string Rules = "1";

		[JsonObject(MemberSerialization.Fields)]
		internal sealed class Live
		{
			public int Id;
			public string Name, Type;
			public long StartAt;
			public Part[] Parts;
			/// <summary>Who performs (1 to 26).</summary>
			public int[] Cast;
		}

		[JsonObject(MemberSerialization.Fields)]
		internal sealed class Part
		{
			public string Type, Bundle;
			public int Music;

			/// <summary>MC entries can name a song too.</summary>
			[JsonIgnore] public bool IsTalk => Type != null && Type.StartsWith("mc", StringComparison.OrdinalIgnoreCase);
			[JsonIgnore] public bool IsSong => !IsTalk && Music != 0;
		}

		/// <summary>The version of the tables it is from.</summary>
		public string Data;
		public Live[] Lives;
		/// <summary>Title and, in Japan's tables, its reading, by the song's number: the songs of the lives only.</summary>
		public Dictionary<int, string[]> Songs;
		public Dictionary<int, string> Characters;

		/// <summary>Not a server's live at all: 收看 of a film at a time of day, or nothing in it.</summary>
		private static bool IsPlayable(MasterVirtualLive vl) => vl != null && !string.Equals(vl.virtualLiveType, "streaming", StringComparison.OrdinalIgnoreCase)
			&& vl.virtualLiveSetlists != null && vl.virtualLiveSetlists.Length > 0;

		internal static VLServerLives OfTables(MasterDataManager master, string key)
		{
			MasterDataManager.Tables tables = master.TablesOf(key);
			return Make(tables.version, tables.virtualLives.Values, tables.musics.Values, tables.gameCharacters.Values, tables.gameCharacterUnits.Values, key);
		}

		/// <summary>From a folder of tables, or what was kept of it. Not on the main thread.</summary>
		internal static VLServerLives Load(string key, string folder)
		{
			string data = Path.GetFileName(folder), cache = ReSekaiPaths.Folder(key, "cache"), prefix = "vl-lives-";
			string file = Path.Combine(cache, prefix + Rules + "-" + ReSekaiCacheName(folder) + ".json");
			try
			{
				if (File.Exists(file))
				{
					VLServerLives kept = JsonConvert.DeserializeObject<VLServerLives>(File.ReadAllText(file));
					if (kept?.Lives != null && kept.Data == data) return kept;
				}
			}
			catch (Exception ex) when (ex is JsonException || ex is IOException || ex is UnauthorizedAccessException)
			{
				Debug.LogWarning($"[VLServerLives] {key}: {ex.Message}");   // worked out again
			}
			VLServerLives made = Make(data, Read<MasterVirtualLive>(folder, "virtualLives"), Read<MasterMusic>(folder, "musics"), Read<MasterGameCharacter>(folder, "gameCharacters"), Read<MasterGameCharacterUnit>(folder, "gameCharacterUnits"), key);
			if (made.Lives.Length == 0) throw new InvalidDataException("no lives in " + folder);
			try
			{
				ReSekaiCache.WriteAllBytes(file, new UTF8Encoding(false).GetBytes(JsonConvert.SerializeObject(made)), replace: true);
				foreach (string old in Directory.GetFiles(cache, prefix + "*.json").Where(f => !string.Equals(Path.GetFileName(f), Path.GetFileName(file), StringComparison.OrdinalIgnoreCase))) ReSekaiCache.TryDelete(old);
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				Debug.LogWarning($"[VLServerLives] {key}: not kept: {ex.Message}");   // a full disk
			}
			return made;
		}

		/// <summary>The same version number from two sources is two folders.</summary>
		private static string ReSekaiCacheName(string folder)
		{
			string parent = Path.GetFileName(Path.GetDirectoryName(folder)), name = Path.GetFileName(folder);
			return parent == "master" ? name : parent + "-" + name;
		}

		private static List<T> Read<T>(string folder, string table) => MasterDataManager.ReadTable<T>(folder, table);

		private static VLServerLives Make(string data, IEnumerable<MasterVirtualLive> lives, IEnumerable<MasterMusic> musics, IEnumerable<MasterGameCharacter> characters, IEnumerable<MasterGameCharacterUnit> units, string key)
		{
			Dictionary<int, int> people = units.ToDictionary(u => u.id, u => u.gameCharacterId);
			var made = new VLServerLives
			{
				Data = data,
				Lives = lives.Where(IsPlayable).Select(vl => new Live
				{
					Id = vl.id, Name = vl.name ?? string.Empty, Type = vl.virtualLiveType ?? string.Empty, StartAt = vl.startAt,
					Parts = vl.virtualLiveSetlists.OrderBy(p => p.seq).Select(p => new Part { Type = p.virtualLiveSetlistType, Bundle = p.assetbundleName, Music = p.musicId ?? 0 }).ToArray(),
					Cast = (vl.virtualLiveCharacters ?? Array.Empty<MasterVirtualLiveCharacter>()).Select(c => people.TryGetValue(c.gameCharacterUnitId, out int id) ? id : 0).Where(id => id > 0).Distinct().OrderBy(id => id).ToArray()
				}).ToArray(),
				Characters = characters.ToDictionary(c => c.id, c => NameOf(c, key == "en"))
			};
			var used = new HashSet<int>(made.Lives.SelectMany(l => l.Parts).Select(p => p.Music));
			made.Songs = musics.Where(m => used.Contains(m.id) && !string.IsNullOrEmpty(m.title)).GroupBy(m => m.id).ToDictionary(g => g.Key, g => new[] { g.First().title, key == "jp" ? g.First().pronunciation ?? string.Empty : string.Empty });
			return made;
		}

		/// <summary>The whole name as the server's players read it; the global version has it in English, given name first.</summary>
		private static string NameOf(MasterGameCharacter c, bool english)
		{
			string first = (c.firstName ?? string.Empty).Trim(), given = (c.givenName ?? string.Empty).Trim();
			if (first.Length == 0) return given;
			if (english) return given + " " + first;
			return first.Any(IsHangul) ? first + " " + given : first + given;
		}

		private static bool IsHangul(char c) => c >= '\uAC00' && c <= '\uD7A3';
	}
}
