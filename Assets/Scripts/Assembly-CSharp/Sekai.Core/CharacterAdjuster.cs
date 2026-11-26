using UnityEngine;

namespace Sekai.Core
{
	public class CharacterAdjuster : global::UnityEngine.MonoBehaviour
	{
		public class CharacterAdjustData
		{
			public readonly int _characterId;

			public readonly float _characterHeight;

			public CharacterAdjustData(int characterId, float characterHeight)
			{
				_characterId = characterId;
				_characterHeight = characterHeight;
			}
		}

		[global::UnityEngine.SerializeField]
		private int _formationId;

		public void Adjust(CharacterAdjustData[] characterAdjustDatas)
		{
			int formationId = _formationId;
			if ((uint)formationId >> 31 << 31 == 0 && formationId < characterAdjustDatas.Length)
			{
				CharacterAdjustData characterAdjustData = characterAdjustDatas[formationId];
				if (characterAdjustData != null)
				{
					float characterHeight = characterAdjustData._characterHeight;
					global::UnityEngine.Transform transform = base.transform;
					float y = global::UnityEngine.Vector3.one.y;
					float z = global::UnityEngine.Vector3.one.z;
					float x = global::UnityEngine.Vector3.one.x;
					transform.localScale = new global::UnityEngine.Vector3
					{
						x = characterHeight * 0.01f * x,
						y = characterHeight * 0.01f * y,
						z = characterHeight * 0.01f * z
					};
				}
			}
		}

		public static void AdjustGameObjects(global::UnityEngine.GameObject gameObjectRoot, CharacterAdjustData[] characterAdjustDatas, bool includeInactive = true)
		{
			if (characterAdjustDatas == null || characterAdjustDatas.Length == 0)
			{
				return;
			}
			CharacterAdjuster[] componentsInChildren = gameObjectRoot.GetComponentsInChildren<CharacterAdjuster>(includeInactive);
			if (componentsInChildren == null || componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				componentsInChildren[(nint)num].Adjust(characterAdjustDatas);
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}
	}
}
