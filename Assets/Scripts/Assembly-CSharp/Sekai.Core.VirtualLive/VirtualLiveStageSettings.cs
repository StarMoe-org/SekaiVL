using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "0000", menuName = "CP/VirtualLive/StageSettings")]
	public class VirtualLiveStageSettings : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public class ItemSpawnParameter
		{
			public int itemId;

			public float height;

			public float scale;

			public ItemSpawnParameter(int itemId, float height, float scale)
			{
				this.itemId = itemId;
				this.height = height;
				this.scale = scale;
			}
		}

		[global::UnityEngine.HeaderAttribute("GlobalSpotlight")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color spotLightOuterColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 spotLightPosition;

		[global::UnityEngine.SerializeField]
		private float spotLightRadiusNear;

		[global::UnityEngine.SerializeField]
		private float spotLightRadiusFar;

		[global::UnityEngine.HeaderAttribute("ItemSpawn")]
		[global::UnityEngine.SerializeField]
		private float itemSpawnOffset;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 itemSpawnAreaSize;

		[global::UnityEngine.SerializeField]
		private float itemBaseScale = 1f;

		[global::UnityEngine.SerializeField]
		private float itemBaseHeight;

		[global::UnityEngine.SerializeField]
		private ItemSpawnParameter[] itemOverrideParameters;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 messageCanvasPosition;

		[global::UnityEngine.SerializeField]
		private float messageCanvasFarScale;

		[global::UnityEngine.SerializeField]
		private float messageCanvasNearScale;

		[global::UnityEngine.SerializeField]
		private float stampBaseScale;

		[global::UnityEngine.SerializeField]
		private float stampScaleAmplification;

		[global::UnityEngine.SerializeField]
		private bool isViewFarAvatarPenlight;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 avatarActiveBoxCenter;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 avatarActiveBoxSize;

		private ItemSpawnParameter itemBaseParameter;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.VirtualLive.VirtualLiveStageSettings.ItemSpawnParameter> itemOverrideParameterDict;

		public global::UnityEngine.Color SpotLightOuterColor => spotLightOuterColor;

		public global::UnityEngine.Vector3 SpotLightPosition => spotLightPosition;

		public float SpotLightRadiusNear => spotLightRadiusNear;

		public float SpotLightRadiusFar => spotLightRadiusFar;

		public float ItemSpawnOffset => itemSpawnOffset;

		public global::UnityEngine.Vector2 ItemSpawnAreaSize => itemSpawnAreaSize;

		public global::UnityEngine.Vector3 MessageCanvasPosition => messageCanvasPosition;

		public float MessageCanvasFarScale => messageCanvasFarScale;

		public float MessageCanvasNearScale => messageCanvasNearScale;

		public float StampBaseScale => stampBaseScale;

		public float StampScaleAmplification => stampScaleAmplification;

		public bool IsViewFarAvatarPenlight => isViewFarAvatarPenlight;

		public global::UnityEngine.Vector3 AvatarActiveBoxCenter => avatarActiveBoxCenter;

		public global::UnityEngine.Vector3 AvatarActiveBoxSize => avatarActiveBoxSize;

		public void Setup()
		{
			itemBaseParameter = new ItemSpawnParameter(scale: itemBaseScale, itemId: 0, height: itemBaseHeight);
			itemOverrideParameterDict = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.VirtualLive.VirtualLiveStageSettings.ItemSpawnParameter>();
			ItemSpawnParameter[] array = itemOverrideParameters;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				ItemSpawnParameter itemSpawnParameter = array[(nint)num];
				itemOverrideParameterDict[itemSpawnParameter.itemId] = itemSpawnParameter;
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public ItemSpawnParameter GetItemSpawnParameter(int itemId)
		{
			ItemSpawnParameter value;
			return (!itemOverrideParameterDict.TryGetValue(itemId, out value)) ? itemBaseParameter : value;
		}

		public bool CheckAvatarPositionIsActive(global::UnityEngine.Vector3 avatarPosition)
		{
			float x = avatarActiveBoxSize.x;
			float x2 = avatarActiveBoxCenter.x;
			if (!(avatarPosition.x < x2 - x * 0.5f))
			{
				if (avatarPosition.x > x2 + x * 0.5f)
				{
					return false;
				}
				float y = avatarActiveBoxSize.y;
				float y2 = avatarActiveBoxCenter.y;
				if (avatarPosition.y < y2 - y * 0.5f)
				{
					return false;
				}
				if (avatarPosition.y > y2 + y * 0.5f)
				{
					return false;
				}
				float z = avatarActiveBoxSize.z;
				float z2 = avatarActiveBoxCenter.z;
				return !(avatarPosition.z < z2 - z * 0.5f) && !(avatarPosition.z > z2 + z * 0.5f);
			}
			return false;
		}

		public VirtualLiveStageSettings()
		{
			messageCanvasPosition.x = 0f;
			messageCanvasPosition.y = 4f;
			messageCanvasPosition.z = 1.5f;
			messageCanvasFarScale = 0.0065f;
			stampScaleAmplification = 4f;
			messageCanvasNearScale = 0.005f;
			stampBaseScale = 0.2f;
			isViewFarAvatarPenlight = true;
		}
	}
}
