using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using MessagePack;
using Newtonsoft.Json;
using UnityEngine;

namespace Sekai
{
	public class MasterDataManager : global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>
	{
		/// <summary>
		/// The tables of one server. SekaiVL can have several: Japan's and those of the other server a live is played from;
		/// the getters answer from the one in use (<see cref="Use"/>).
		/// </summary>
		public sealed class Tables
		{
			internal string version;
			internal Dictionary<int, MasterVirtualLive> virtualLives = new Dictionary<int, MasterVirtualLive>();
			internal Dictionary<int, MasterCharacter3D> character3ds = new Dictionary<int, MasterCharacter3D>();
			internal Dictionary<int, MasterCostume3D> costume3ds = new Dictionary<int, MasterCostume3D>();
			internal Dictionary<(int, UnitType), MasterCostume3DModel> costume3dModels = new Dictionary<(int, UnitType), MasterCostume3DModel>();
			internal Dictionary<int, MasterGameCharacter> gameCharacters = new Dictionary<int, MasterGameCharacter>();
			internal Dictionary<int, MasterGameCharacterUnit> gameCharacterUnits = new Dictionary<int, MasterGameCharacterUnit>();
			internal Dictionary<int, MasterOutsideCharacter> outsideCharacters = new Dictionary<int, MasterOutsideCharacter>();
			internal Dictionary<int, MasterMusic> musics = new Dictionary<int, MasterMusic>();
			internal Dictionary<int, MasterMusicVocal> musicVocals = new Dictionary<int, MasterMusicVocal>();
			internal Dictionary<int, MasterMusicAll> musicAlls = new Dictionary<int, MasterMusicAll>();
			internal Dictionary<int, MasterPenlight> penlights = new Dictionary<int, MasterPenlight>();
			internal Dictionary<int, MasterPenlightColor> penlightColors = new Dictionary<int, MasterPenlightColor>();
			internal Dictionary<int, MasterPenlightColorModel> penlightColorModels = new Dictionary<int, MasterPenlightColorModel>();
			internal Dictionary<int, List<MasterSubGameCharacterPenlightColorModel>> subPenlightColorsByGroup = new Dictionary<int, List<MasterSubGameCharacterPenlightColorModel>>();
			internal Dictionary<int, MasterSubGameCharacterPenlightColorModel> subPenlightColorsById = new Dictionary<int, MasterSubGameCharacterPenlightColorModel>();
			internal Dictionary<int, MasterAvatarMotion> avatarMotions = new Dictionary<int, MasterAvatarMotion>();
			internal Dictionary<int, MasterVirtualItem> virtualItems = new Dictionary<int, MasterVirtualItem>();
			internal Dictionary<string, string> configs = new Dictionary<string, string>();
			internal Dictionary<int, MasterVirtualLiveBackgroundMusic> vlBackgroundMusics = new Dictionary<int, MasterVirtualLiveBackgroundMusic>();
		}

		private Tables now = new Tables();

		private Dictionary<int, MasterVirtualLive> virtualLives => now.virtualLives;
		private Dictionary<int, MasterCharacter3D> character3ds => now.character3ds;
		private Dictionary<int, MasterCostume3D> costume3ds => now.costume3ds;
		private Dictionary<(int, UnitType), MasterCostume3DModel> costume3dModels => now.costume3dModels;
		private Dictionary<int, MasterGameCharacter> gameCharacters => now.gameCharacters;
		private Dictionary<int, MasterGameCharacterUnit> gameCharacterUnits => now.gameCharacterUnits;
		private Dictionary<int, MasterOutsideCharacter> outsideCharacters => now.outsideCharacters;
		private Dictionary<int, MasterMusic> musics => now.musics;
		private Dictionary<int, MasterMusicVocal> musicVocals => now.musicVocals;
		private Dictionary<int, MasterMusicAll> musicAlls => now.musicAlls;
		private Dictionary<int, MasterPenlight> penlights => now.penlights;
		private Dictionary<int, MasterPenlightColor> penlightColors => now.penlightColors;
		private Dictionary<int, MasterPenlightColorModel> penlightColorModels => now.penlightColorModels;
		private Dictionary<int, List<MasterSubGameCharacterPenlightColorModel>> subPenlightColorsByGroup => now.subPenlightColorsByGroup;
		private Dictionary<int, MasterSubGameCharacterPenlightColorModel> subPenlightColorsById => now.subPenlightColorsById;
		private Dictionary<int, MasterAvatarMotion> avatarMotions => now.avatarMotions;
		private Dictionary<int, MasterVirtualItem> virtualItems => now.virtualItems;
		private Dictionary<string, string> configs => now.configs;
		private Dictionary<int, MasterVirtualLiveBackgroundMusic> vlBackgroundMusics => now.vlBackgroundMusics;

		private readonly Dictionary<string, Tables> loaded = new Dictionary<string, Tables>();

		/// <summary>The tables in use are there.</summary>
		public bool IsLoaded => now.version != null;
		public string LoadedDataVersion => now.version ?? string.Empty;

		/// <summary>
		/// The tables of a server (its key) from now on; false when they are not loaded (<see cref="Put"/>). Nothing of the
		/// game may be at work with the ones before.
		/// </summary>
		public bool Use(string server)
		{
			now = loaded.TryGetValue(server, out Tables tables) ? tables : new Tables();
			return now.version != null;
		}

		/// <summary>The version that is loaded of a server; null when there is none.</summary>
		public string VersionOf(string server) => loaded.TryGetValue(server, out Tables tables) ? tables.version : null;

		public Tables TablesOf(string server) => loaded.TryGetValue(server, out Tables tables) ? tables : null;

		public void Put(string server, Tables tables)
		{
			bool inUse = loaded.TryGetValue(server, out Tables before) && before == now;
			loaded[server] = tables;
			if (inUse) now = tables;
		}

		/// <summary>Frees a server's tables; those in use stay.</summary>
		public void Drop(string server)
		{
			if (loaded.TryGetValue(server, out Tables tables) && tables != now) loaded.Remove(server);
		}

		public TimeSpan BaseUtcOffset => TimeSpan.FromHours(9);
		public DateTime LoginServerDate => DateTime.UtcNow + BaseUtcOffset;
		public DateTime LastGotServerDate => DateTime.UtcNow + BaseUtcOffset;
		public DateTime LastGotServerDateForNews => LastGotServerDate;
		public float ApplicationTimeAtLastGotServerDate => Time.realtimeSinceStartup;

		public static readonly string[] RequiredMasterJsonFiles = new string[]
		{
			"virtualLives.json",
			"character3ds.json",
			"costume3dModels.json",
			"gameCharacters.json",
			"gameCharacterUnits.json",
			"outsideCharacters.json",
			"musics.json",
			"musicVocals.json",
			"penlights.json",
			"penlightColors.json",
			"subGameCharacterPenlightColors.json",
			"avatarMotions.json",
			"virtualItems.json",
			"configs.json"
		};

		public override void OnInitialize()
		{
		}

		/// <summary>Reads a folder of tables, off the main thread.</summary>
		public static UniTask<Tables> ReadAsync(string dirPath, string dataVersion)
		{
			return ReSekai.ReSekaiWeb.Run(() =>
			{
				var vlList = ReadJsonArray<MasterVirtualLive>(Path.Combine(dirPath, "virtualLives.json"));
				var c3dList = ReadJsonArray<MasterCharacter3D>(Path.Combine(dirPath, "character3ds.json"));
				var cmList = ReadJsonArray<MasterCostume3DModel>(Path.Combine(dirPath, "costume3dModels.json"));
				var gcList = ReadJsonArray<MasterGameCharacter>(Path.Combine(dirPath, "gameCharacters.json"));
				var gcuList = ReadJsonArray<MasterGameCharacterUnit>(Path.Combine(dirPath, "gameCharacterUnits.json"));
				var ocList = ReadJsonArray<MasterOutsideCharacter>(Path.Combine(dirPath, "outsideCharacters.json"));
				var mList = ReadJsonArray<MasterMusic>(Path.Combine(dirPath, "musics.json"));
				var mvList = ReadJsonArray<MasterMusicVocal>(Path.Combine(dirPath, "musicVocals.json"));
				var plList = ReadJsonArray<MasterPenlight>(Path.Combine(dirPath, "penlights.json"));
				var plcList = ReadJsonArray<MasterPenlightColor>(Path.Combine(dirPath, "penlightColors.json"));
				var splcList = ReadJsonArray<MasterSubGameCharacterPenlightColor>(Path.Combine(dirPath, "subGameCharacterPenlightColors.json"));
				var amList = ReadJsonArray<MasterAvatarMotion>(Path.Combine(dirPath, "avatarMotions.json"));
				var viList = ReadJsonArray<MasterVirtualItem>(Path.Combine(dirPath, "virtualItems.json"));
				var cfgList = ReadJsonArray<MasterConfig>(Path.Combine(dirPath, "configs.json"));

				var newVl = new Dictionary<int, MasterVirtualLive>(vlList.Count);
				var newVlBgm = new Dictionary<int, MasterVirtualLiveBackgroundMusic>();
				foreach (var x in vlList)
				{
					((IMessagePackSerializationCallbackReceiver)x).OnAfterDeserialize();
					newVl[x.id] = x;
					if (x.virtualLiveBackgroundMusics != null)
					{
						foreach (var b in x.virtualLiveBackgroundMusics)
						{
							if (b != null) newVlBgm[b.virtualLiveId] = b;
						}
					}
				}

				var newC3d = new Dictionary<int, MasterCharacter3D>(c3dList.Count);
				foreach (var x in c3dList)
				{
					x.OnAfterDeserialize();
					newC3d[x.id] = x;
				}

				// Virtual singers share one costume3dId across units, so the unit is part of the key (first row wins, as in the original lookup).
				var newCm = new Dictionary<(int, UnitType), MasterCostume3DModel>(cmList.Count);
				foreach (var x in cmList)
				{
					x.OnAfterDeserialize();
					newCm.TryAdd((x.costume3dId, x.Unit), x);
				}

				var newGc = new Dictionary<int, MasterGameCharacter>(gcList.Count);
				foreach (var x in gcList)
				{
					if (x is IMessagePackSerializationCallbackReceiver cb) cb.OnAfterDeserialize();
					newGc[x.id] = x;
				}

				var newGcu = new Dictionary<int, MasterGameCharacterUnit>(gcuList.Count);
				foreach (var x in gcuList)
				{
					if (x is IMessagePackSerializationCallbackReceiver cb) cb.OnAfterDeserialize();
					newGcu[x.id] = x;
				}

				var newOc = new Dictionary<int, MasterOutsideCharacter>(ocList.Count);
				foreach (var x in ocList) newOc[x.id] = x;

				var newM = new Dictionary<int, MasterMusic>(mList.Count);
				foreach (var x in mList) newM[x.id] = x;

				var newMv = new Dictionary<int, MasterMusicVocal>(mvList.Count);
				var vocalsByMusic = new Dictionary<int, List<MasterMusicVocal>>();
				foreach (var x in mvList)
				{
					x.OnAfterDeserialize();
					newMv[x.id] = x;
					if (!vocalsByMusic.TryGetValue(x.musicId, out var list))
					{
						list = new List<MasterMusicVocal>();
						vocalsByMusic[x.musicId] = list;
					}
					list.Add(x);
				}

				var newMusicAll = new Dictionary<int, MasterMusicAll>(newM.Count);
				foreach (var kv in newM)
				{
					vocalsByMusic.TryGetValue(kv.Key, out var vs);
					newMusicAll[kv.Key] = new MasterMusicAll
					{
						id = kv.Key,
						music = kv.Value,
						musicVocals = vs != null ? vs.ToArray() : Array.Empty<MasterMusicVocal>(),
						musicDifficulties = Array.Empty<MasterMusicDifficulty>()
					};
				}

				var newPl = new Dictionary<int, MasterPenlight>(plList.Count);
				foreach (var x in plList) newPl[x.id] = x;

				var newPlc = new Dictionary<int, MasterPenlightColor>(plcList.Count);
				var newPlcm = new Dictionary<int, MasterPenlightColorModel>(plcList.Count);
				foreach (var x in plcList)
				{
					newPlc[x.id] = x;
					newPlcm[x.id] = new MasterPenlightColorModel(x);
				}

				var newSplcGroup = new Dictionary<int, List<MasterSubGameCharacterPenlightColorModel>>();
				var newSplcId = new Dictionary<int, MasterSubGameCharacterPenlightColorModel>();
				foreach (var x in splcList)
				{
					var model = new MasterSubGameCharacterPenlightColorModel(x);
					newSplcId[x.id] = model;
					if (!newSplcGroup.TryGetValue(x.groupId, out var list))
					{
						list = new List<MasterSubGameCharacterPenlightColorModel>();
						newSplcGroup[x.groupId] = list;
					}
					list.Add(model);
				}

				var newAm = new Dictionary<int, MasterAvatarMotion>(amList.Count);
				foreach (var x in amList) newAm[x.id] = x;

				var newVi = new Dictionary<int, MasterVirtualItem>(viList.Count);
				foreach (var x in viList)
				{
					if (x is IMessagePackSerializationCallbackReceiver cb) cb.OnAfterDeserialize();
					newVi[x.id] = x;
				}

				var newCfg = new Dictionary<string, string>(cfgList.Count);
				foreach (var x in cfgList)
				{
					if (!string.IsNullOrEmpty(x.configKey)) newCfg[x.configKey] = x.value;
				}

				return new Tables
				{
					version = dataVersion,
					virtualLives = newVl,
					vlBackgroundMusics = newVlBgm,
					character3ds = newC3d,
					costume3dModels = newCm,
					gameCharacters = newGc,
					gameCharacterUnits = newGcu,
					outsideCharacters = newOc,
					musics = newM,
					musicVocals = newMv,
					musicAlls = newMusicAll,
					penlights = newPl,
					penlightColors = newPlc,
					penlightColorModels = newPlcm,
					subPenlightColorsByGroup = newSplcGroup,
					subPenlightColorsById = newSplcId,
					avatarMotions = newAm,
					virtualItems = newVi,
					configs = newCfg
				};
			});
		}

		/// <summary>One table of a folder; empty when it is not there.</summary>
		public static List<T> ReadTable<T>(string folder, string table) => ReadJsonArray<T>(Path.Combine(folder, table + ".json"));

		private static List<T> ReadJsonArray<T>(string path)
		{
			string folder = Path.GetDirectoryName(path), table = Path.GetFileNameWithoutExtension(path);
			if (!ReSekai.ReSekaiTables.Exists(folder, table)) return new List<T>();
			using var sr = new StreamReader(ReSekai.ReSekaiTables.Open(folder, table));
			using var jr = new JsonTextReader(sr);
			var serializer = new JsonSerializer
			{
				MissingMemberHandling = MissingMemberHandling.Ignore,
				NullValueHandling = NullValueHandling.Ignore
			};
			return serializer.Deserialize<List<T>>(jr) ?? new List<T>();
		}

		public MasterVirtualLive GetMasterVirtualLive(int id) => virtualLives.TryGetValue(id, out var v) ? v : null;
		public Dictionary<int, MasterVirtualLive> GetMasterVirtualLiveMap() => virtualLives;
		public List<MasterVirtualLive> GetAllMasterVirtualLives() => virtualLives.Values.OrderByDescending(v => v.id).ToList();

		public MasterVirtualLiveBackgroundMusic GetMasterVirtualLiveBackgroundMusic(int virtualLiveId)
			=> vlBackgroundMusics.TryGetValue(virtualLiveId, out var v) ? v : null;

		public MasterCharacter3D GetCharacter3D(int id) => character3ds.TryGetValue(id, out var v) ? v : null;
		public MasterCostume3DModel GetMasterCostume3DModel(int costume3dId, UnitType unit) => costume3dModels.TryGetValue((costume3dId, unit), out var v) ? v : null;
		public MasterCostume3D GetMasterCostume3D(int id) => costume3ds.TryGetValue(id, out var v) ? v : null;

		public MasterGameCharacter GetMasterGameCharacter(int id) => gameCharacters.TryGetValue(id, out var v) ? v : null;
		public Dictionary<int, MasterGameCharacter> GetMasterGameCharacterMap() => gameCharacters;
		public List<MasterGameCharacter> GetMasterGameCharacterList() => gameCharacters.Values.ToList();

		public MasterGameCharacterUnit GetMasterGameCharacterUnit(int id) => gameCharacterUnits.TryGetValue(id, out var v) ? v : null;
		public MasterGameCharacterUnit GetMasterGameCharacterUnit(int id, UnitType type)
		{
			string unitStr = type.ToString();
			foreach (var u in gameCharacterUnits.Values)
			{
				if (u.gameCharacterId == id && u.unit == unitStr) return u;
			}
			foreach (var u in gameCharacterUnits.Values)
			{
				if (u.gameCharacterId == id) return u;
			}
			return null;
		}
		public MasterGameCharacterUnit[] GetAllMasterGameCharacterUnit() => gameCharacterUnits.Values.ToArray();

		public int GameCharacterUnitId2GameCharacterId(int unitId)
			=> gameCharacterUnits.TryGetValue(unitId, out var u) ? u.gameCharacterId : unitId;

		public UnitType GameCharacterUnitId2UnitType(int unitId)
			=> gameCharacterUnits.TryGetValue(unitId, out var u) ? CP.TextUtility.StringToEnum(u.unit, UnitType.none) : UnitType.none;

		public MasterOutsideCharacter GetMasterOutsideCharacter(int id) => outsideCharacters.TryGetValue(id, out var v) ? v : null;

		public MasterMusicAll GetMasterMusicAll(int musicId) => musicAlls.TryGetValue(musicId, out var v) ? v : null;
		public MasterMusicVocal GetMasterMusicVocal(int vocalId) => musicVocals.TryGetValue(vocalId, out var v) ? v : null;

		public MasterPenlight GetMasterPenlight(int id) => penlights.TryGetValue(id, out var v) ? v : null;
		public MasterPenlightColor GetMasterPenlightColor(int id) => penlightColors.TryGetValue(id, out var v) ? v : null;
		public List<MasterPenlightColor> GetMasterPenlightColors() => penlightColors.Values.ToList();
		public MasterPenlightColorModel GetMasterPenlightColorModel(int id) => penlightColorModels.TryGetValue(id, out var v) ? v : null;
		public MasterPenlightColorModel GetRandomMasterPenlightColor(UnitType unitType)
		{
			var matches = penlightColorModels.Values.Where(x => x.UnitType == unitType).ToList();
			if (matches.Count == 0) matches = penlightColorModels.Values.ToList();
			if (matches.Count == 0) return MasterPenlightColorModel.CreateDummyModel(1, "#33CCBB", unitType);
			return matches[UnityEngine.Random.Range(0, matches.Count)];
		}

		public MasterSubGameCharacterPenlightColorModel[] GetMasterSubGameCharacterPenlightColors(int groupId)
			=> subPenlightColorsByGroup.TryGetValue(groupId, out var list) ? list.ToArray() : Array.Empty<MasterSubGameCharacterPenlightColorModel>();

		public MasterSubGameCharacterPenlightColorModel GetSubGameCharacterPenlightColor(int id)
			=> subPenlightColorsById.TryGetValue(id, out var v) ? v : null;

		public MasterAvatarMotion GetMasterAvatarMotion(int id) => avatarMotions.TryGetValue(id, out var v) ? v : null;
		public List<MasterAvatarMotion> GetAllMasterAvatarMotions() => avatarMotions.Values.ToList();

		public MasterVirtualItem GetMasterVirtualItem(int id) => virtualItems.TryGetValue(id, out var v) ? v : null;

		public int GetMasterConfigToInt(string key, int defaultValue = 0)
			=> configs.TryGetValue(key, out var s) && int.TryParse(s, out var v) ? v : defaultValue;

		public float GetMasterConfigToFloat(string key, float defaultValue = 0f)
			=> configs.TryGetValue(key, out var s) && float.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : defaultValue;

		public string GetMasterConfigToString(string key, string defaultValue = "")
			=> configs.TryGetValue(key, out var s) ? s : defaultValue;

		public MasterIngameJudgeFrame GetMasterIngameJudgeFrame(int id) => null;
		public bool IsMusicCategoriesMasterAvailable() => false;
		public List<MusicCategory> GetPublishedMusicCategoryNames(int musicId) => new List<MusicCategory>();
	}
}
