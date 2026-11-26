using UnityEngine;
using UnityEngine.U2D;

namespace Sekai.Core.VirtualLive
{
	public struct PenlightColorData
	{
		public static readonly PenlightColorData OffMode = new PenlightColorData(global::Sekai.MasterPenlightColorModel.CreateDummyModel(-1, "#000000"), null);
		public static readonly PenlightColorData Piapro = new PenlightColorData(global::Sekai.MasterPenlightColorModel.CreateDummyModel(1, "#33CCBB", global::Sekai.UnitType.piapro), null);

		public readonly SpriteAtlas PenlightIconAtlas;
		public readonly SpriteAtlas SpriteAtlas;

		public global::Sekai.MasterPenlightColorModel MasterPenlightColor { get; private set; }
		public global::Sekai.MasterSubGameCharacterPenlightColorModel SubGameCharacterPenlightColor { get; private set; }

		public bool ExistMasterPenlightColor => MasterPenlightColor != null && MasterPenlightColor.IsExist;
		public bool ExistSubGameCharacterPenlightColor => SubGameCharacterPenlightColor != null && SubGameCharacterPenlightColor.IsExist;

		public string IconImageName { get; }
		public string PenlightIconImageName { get; }
		public int Id { get; private set; }
		public bool IsOff { get; private set; }

		public PenlightColorData(global::Sekai.MasterPenlightColorModel masterPenlightColor, global::Sekai.MasterSubGameCharacterPenlightColorModel subGameCharacterPenlightColor)
		{
			this = default;
			IconImageName = string.Empty;
			PenlightIconImageName = string.Empty;
			PenlightIconAtlas = null;
			SpriteAtlas = null;
			if (masterPenlightColor != null && masterPenlightColor.IsExist)
			{
				Id = masterPenlightColor.Id;
				MasterPenlightColor = masterPenlightColor;
				IsOff = Id == -1;
				SubGameCharacterPenlightColor = new global::Sekai.MasterSubGameCharacterPenlightColorModel(null);
			}
			else if (subGameCharacterPenlightColor != null && subGameCharacterPenlightColor.IsExist)
			{
				Id = subGameCharacterPenlightColor.Id;
				SubGameCharacterPenlightColor = subGameCharacterPenlightColor;
				IsOff = Id == -1;
				MasterPenlightColor = new global::Sekai.MasterPenlightColorModel(null);
			}
			else
			{
				Id = -1;
				IsOff = true;
				MasterPenlightColor = new global::Sekai.MasterPenlightColorModel(null);
				SubGameCharacterPenlightColor = new global::Sekai.MasterSubGameCharacterPenlightColorModel(null);
			}
		}

		public Color GetPenlightColor()
		{
			if (ExistMasterPenlightColor) return MasterPenlightColor.Color;
			if (ExistSubGameCharacterPenlightColor) return SubGameCharacterPenlightColor.PenlightColor;
			return Color.white;
		}

		public static PenlightColorData GetRandom()
		{
			var mdm = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			var list = mdm != null ? mdm.GetMasterPenlightColors() : null;
			if (list != null && list.Count > 0)
			{
				var picked = list[global::UnityEngine.Random.Range(0, list.Count)];
				if (picked != null)
					return new PenlightColorData(new global::Sekai.MasterPenlightColorModel(picked), null);
			}
			return Piapro;
		}

		public static PenlightColorData GetRandom(global::Sekai.UnitType unitType)
		{
			var mdm = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
			var list = mdm != null ? mdm.GetMasterPenlightColors() : null;
			if (list != null && list.Count > 0)
			{
				var filtered = new global::System.Collections.Generic.List<global::Sekai.MasterPenlightColor>();
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i] != null && list[i].UnitType == unitType)
						filtered.Add(list[i]);
				}
				if (filtered.Count > 0)
					return new PenlightColorData(new global::Sekai.MasterPenlightColorModel(filtered[global::UnityEngine.Random.Range(0, filtered.Count)]), null);
				var picked = list[global::UnityEngine.Random.Range(0, list.Count)];
				if (picked != null)
					return new PenlightColorData(new global::Sekai.MasterPenlightColorModel(picked), null);
			}
			return Piapro;
		}
	}
}
