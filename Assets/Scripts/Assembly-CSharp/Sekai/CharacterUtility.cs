using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CriWare;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public class CharacterUtility
	{
		public const int MIKU_CHARACTER_ID = 21;

		public static void PlaySystemVoice(string voiceFileName, global::System.Action onFinished, global::System.Action<global::CriWare.CriAtomExOutputAnalyzer> onPlay = null)
		{
			if (ApplicationLocalSettings.LoadFromStorage().IsAdditionalVoice)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice(voiceFileName, 1f, onPlay, onFinished);
			}
			else
			{
				onFinished?.Invoke();
			}
		}

		public static MasterGameCharacter GetMasterGameCharacter(int charaId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(charaId);
		}

		public static (int gameCharacterId, UnitType unitType) ParseGameCharacterUnitIdOf(int gameCharacterUnitId)
		{
			int item = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GameCharacterUnitId2GameCharacterId(gameCharacterUnitId);
			UnitType item2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GameCharacterUnitId2UnitType(gameCharacterUnitId);
			return (gameCharacterId: item, unitType: item2);
		}

		public static global::UnityEngine.Color GetCharacterUnitColor(int gameCharacterUnitId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(gameCharacterUnitId).Color;
		}

		public static UnitType GetCharacterUnitType(int gameCharacterUnitId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(gameCharacterUnitId).UnitType;
		}

		public static global::System.Collections.Generic.List<int> GetAllCharacterIds()
		{
			var list = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterList();
			var result = new global::System.Collections.Generic.List<int>(list.Count);
			for (int i = 0; i < list.Count; i++) result.Add(list[i].id);
			result.Sort((a, b) => a - b);
			return result;
		}

		public static global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> GetUnitCharacters(UnitType unitType)
		{
			return (from character in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterList()
				where character.UnitType == unitType
				orderby character.id
				select character).ToList();
		}

		public static MasterGameCharacterUnit GetMasterCharacterUnitId(int characterId, UnitType unitType)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(characterId, unitType);
		}

		public static int GetMasterCharacterId(int characterUnitId)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(characterUnitId)?.gameCharacterId ?? 0;
		}

		public static bool IsMiku(int characterId)
		{
			return characterId == MIKU_CHARACTER_ID;
		}

		public static string GetMikuCharacterIconSuffix(UnitType unitType)
		{
			return unitType switch
			{
				UnitType.theme_park => "_5",
				UnitType.idol => "_3",
				UnitType.street => "_4",
				UnitType.light_sound => "_2",
				UnitType.school_refusal => "_6",
				_ => ""
			};
		}

		public static string GetCharacterFullName(int gameCharacterId)
		{
			var ch = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(gameCharacterId);
			return ch != null ? ch.FullName : $"Chara {gameCharacterId}";
		}

		public static string GetCharacterName(int gameCharacterUnitId)
		{
			var tuple = ParseGameCharacterUnitIdOf(gameCharacterUnitId);
			return GetCharacterName(tuple.gameCharacterId, tuple.unitType);
		}

		public static string GetCharacterName(int gameCharacterId, UnitType unitType)
		{
			string fullName = GetCharacterFullName(gameCharacterId);
			return IsSekaiVirtualSinger(gameCharacterId, unitType) ? $"{fullName}[{unitType}]" : fullName;
		}

		public static bool IsSekaiVirtualSinger(int gameCharacterId, UnitType unitType)
		{
			MasterGameCharacterUnit u = GetMasterCharacterUnitId(gameCharacterId, unitType);
			if (u == null) return false;
			MasterGameCharacter c = GetMasterGameCharacter(u.gameCharacterId);
			if (c == null || c.UnitType != UnitType.piapro) return false;
			return (uint)(u.UnitType - 2) < 5u;
		}
	}
}
