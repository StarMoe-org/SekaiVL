using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Sekai.Core;
using Sekai.Core.VirtualLive;
using UnityEngine;

namespace Sekai.Live.Model
{
	public class MusicVideoCharacterModel
	{
		private readonly global::Sekai.Core.VirtualLive.IVLCharacterResource characterResource;

		private readonly global::Sekai.Core.CharacterModel[] characterModelList;

		private readonly global::Sekai.Core.CharacterInfo[] characterInfoList;

		public readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.GameObject, bool> defaultCharacterBindMap = new global::System.Collections.Generic.Dictionary<global::UnityEngine.GameObject, bool>();

		public readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.GameObject, bool> characterUnbindMap = new global::System.Collections.Generic.Dictionary<global::UnityEngine.GameObject, bool>();

		public readonly global::System.Collections.Generic.Dictionary<global::UnityEngine.GameObject, bool> characterUsedMap = new global::System.Collections.Generic.Dictionary<global::UnityEngine.GameObject, bool>();

		public readonly global::System.Collections.Generic.Dictionary<int, int> characterOverrideMap = new global::System.Collections.Generic.Dictionary<int, int>();

		[global::JetBrains.Annotations.ItemCanBeNullAttribute]
		public readonly global::Sekai.Core.CharacterModel[] trackCharacterBindArray = new global::Sekai.Core.CharacterModel[26];

		public global::Sekai.Core.CharacterModel[] CharacterModelList => characterModelList;

		public global::Sekai.Core.CharacterInfo[] CharacterInfoList => characterInfoList;

		public int CharacterCount => characterResource?.CharacterCount ?? characterModelList.Length;

		public MusicVideoCharacterModel(global::Sekai.Core.CharacterModel[] characterList, global::Sekai.Core.CharacterInfo[] characterInfos)
		{
			characterModelList = characterList;
			characterInfoList = characterInfos;
		}

		public MusicVideoCharacterModel(global::Sekai.Core.VirtualLive.IVLCharacterResource characterResource)
		{
			this.characterResource = characterResource;
		}

		public global::Sekai.Core.CharacterModel GetCharacterModelByIndex(int index)
		{
			global::Sekai.Core.VirtualLive.IVLCharacterResource iVLCharacterResource = characterResource;
			if (iVLCharacterResource != null)
			{
				return iVLCharacterResource.GetCharacterAtIndex(index);
			}
			global::Sekai.Core.CharacterModel[] array = characterModelList;
			if (array != null)
			{
				int num = array.Length;
				if (num == 0)
				{
					return null;
				}
				if (num > index)
				{
					return array[index];
				}
				global::UnityEngine.Debug.LogError($"配列外のキャラクターを取得しようとしました index={index} count={characterModelList.Length}");
				return null;
			}
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.Core.CharacterModel GetCharacter(int index)
		{
			global::Sekai.Core.CharacterModel[] array = characterModelList;
			if (array.Length > index)
			{
				return array[index];
			}
			global::UnityEngine.Debug.LogError($"配列外のキャラクターを取得しようとしました index={index} count={characterModelList.Length}");
			return null;
		}

		public bool TryGetCharacter(int characterNumber, bool isInsert, out global::Sekai.Core.CharacterInfo outCharacterInfo)
		{
			global::Sekai.Core.CharacterInfo[] array = characterInfoList;
			int num = array.Length;
			long num2;
			if (num < 1)
			{
				num2 = 0L;
				outCharacterInfo = default;
			}
			else if ((long)(uint)num == 0L)
			{
				num2 = 0L;
				outCharacterInfo = default;
			}
			else
			{
				num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if ((uint)num == num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.Core.CharacterInfo characterInfo = array[(nint)num2];
					if (((global::Sekai.Core.CharacterInfo)array[(nint)num2]).IsInsertCharacter == isInsert)
					{
						if (num3 == characterNumber)
						{
							outCharacterInfo = characterInfo;
							break;
						}
						num3++;
					}
					if ((uint)num == num2 + 1L)
					{
						num2++;
						outCharacterInfo = default;
						break;
					}
					num2++;
				}
			}
			return num2 < num;
		}
	}
}
