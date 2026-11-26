using CP;

namespace Sekai
{
	public class LiveCharacterModelData
	{
		public MasterCharacter3D Character3D { get; set; }
		public MasterGameCharacter Character { get; set; }
		public MasterCostume3DModel HairCostumeModel { get; set; }
		public MasterCostume3DModel BodyCostumeModel { get; set; }
		public MasterCostume3DModel AccessoryCostumeModel { get; set; }
		public bool IsSameHeight { get; set; }

		public LiveCharacterModelData(MasterCharacter3D character3D)
		{
			Character3D = character3D;
			if (character3D == null) return;
			var mdm = CP.SingletonMonoBehaviour<MasterDataManager>.Instance;
			Character = mdm.GetMasterGameCharacter(character3D.characterId);
			UnitType unitType = character3D.GetUnitType();
			BodyCostumeModel = mdm.GetMasterCostume3DModel(character3D.bodyCostume3dId, unitType);
			HairCostumeModel = mdm.GetMasterCostume3DModel(character3D.hairCostume3dId, unitType);
			AccessoryCostumeModel = mdm.GetMasterCostume3DModel(character3D.headCostume3dId, unitType);

			if (BodyCostumeModel == null)
			{
				BodyCostumeModel = new MasterCostume3DModel { assetbundleName = "0001" };
			}
			if (HairCostumeModel == null)
			{
				HairCostumeModel = new MasterCostume3DModel { assetbundleName = "0001" };
			}
			if (AccessoryCostumeModel == null)
			{
				AccessoryCostumeModel = new MasterCostume3DModel { assetbundleName = string.Empty };
			}
		}

		public LiveCharacterModelData(MasterGameCharacter character, MasterCostume3DModel body, MasterCostume3DModel hair, MasterCostume3DModel accessory = null)
		{
			Character = character;
			BodyCostumeModel = body ?? new MasterCostume3DModel { assetbundleName = "0001" };
			HairCostumeModel = hair ?? new MasterCostume3DModel { assetbundleName = "0001" };
			AccessoryCostumeModel = accessory ?? new MasterCostume3DModel { assetbundleName = string.Empty };
		}
	}
}
