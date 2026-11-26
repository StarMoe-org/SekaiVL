using UnityEngine;

namespace Sekai
{
	public class MasterSubGameCharacterPenlightColor
	{
		public int id;
		public int groupId;
		public string penlightColorDisplayPositionType;
		public int penlightColorDisplayPositionTypeId;
		public int seq;
		public string uiColorCode;
		public string penlightColorCode;
		public int character2dId;
		public string assetbundleName;
	}

	public class MasterSubGameCharacterPenlightColorModel
	{
		private MasterSubGameCharacterPenlightColor master;

		public int Id => master?.id ?? 0;
		public int GroupId => master?.groupId ?? 0;
		public string PenlightColorDisplayPositionType => master?.penlightColorDisplayPositionType ?? string.Empty;
		public int PenlightColorDisplayPositionTypeId => master?.penlightColorDisplayPositionTypeId ?? 0;
		public int Seq => master?.seq ?? 0;
		public string uiColorCode => master?.uiColorCode ?? "#FFFFFF";
		public string penlightColorCode => master?.penlightColorCode ?? "#FFFFFF";
		public int Character2dId => master?.character2dId ?? 0;
		public string AssetbundleName => master?.assetbundleName ?? string.Empty;
		public Color UIColor { get; }
		public Color PenlightColor { get; }
		public string SmallIconName => string.Empty;
		public string PenlightIconName => string.Empty;
		public bool IsExist => master != null;

		public MasterSubGameCharacterPenlightColorModel(MasterSubGameCharacterPenlightColor master)
		{
			this.master = master;
			if (master != null)
			{
				UIColor = ColorUtility.Create(master.uiColorCode);
				PenlightColor = ColorUtility.Create(master.penlightColorCode);
			}
		}

		public static MasterSubGameCharacterPenlightColorModel CreateDummyModel(int id, string colorCode)
		{
			return new MasterSubGameCharacterPenlightColorModel(new MasterSubGameCharacterPenlightColor
			{
				id = id,
				uiColorCode = colorCode,
				penlightColorCode = colorCode
			});
		}
	}
}
