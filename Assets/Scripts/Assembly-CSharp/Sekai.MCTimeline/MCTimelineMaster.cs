using System.Collections.Generic;
using System.Linq;
using MessagePack;
using UnityEngine;

namespace Sekai.MCTimeline
{
	public class MCTimelineMaster
	{
		[global::MessagePack.KeyAttribute("gameCharacters")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter> gameCharacters;

		[global::MessagePack.KeyAttribute("gameCharacterUnits")]
		public global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterGameCharacterUnit> gameCharacterUnits;

		[global::MessagePack.KeyAttribute("costume3ds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D> costume3ds;

		[global::MessagePack.KeyAttribute("costume3dModels")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]> costume3dModels;

		[global::MessagePack.KeyAttribute("character3ds")]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D> character3ds;

		[global::MessagePack.KeyAttribute("effectDatas")]
		public global::System.Collections.Generic.List<global::Sekai.MCTimeline.MCEffect> effectDatas;

		public MCTimelineMaster(MCTimelineUseDataPack masterDataAll)
		{
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			CreateFromDataPack(masterDataAll);
			_ = global::UnityEngine.Time.realtimeSinceStartup;
		}

		public MCTimelineMaster(MCTimelineMasterData masterDataAll)
		{
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			CreateFromData(masterDataAll);
			_ = global::UnityEngine.Time.realtimeSinceStartup;
		}

		public void CreateFromDataPack(MCTimelineUseDataPack masterDataAll)
		{
			Create(masterDataAll.gameCharacters, masterDataAll.gameCharacterUnits, masterDataAll.costume3ds, masterDataAll.costume3dModels, masterDataAll.character3ds);
			MCEffect[] mcEffects = masterDataAll.mcEffects;
			if (mcEffects != null)
			{
				effectDatas = mcEffects.ToList();
			}
		}

		public void CreateFromData(MCTimelineMasterData masterDataAll)
		{
			Create(masterDataAll.gameCharacters, masterDataAll.gameCharacterUnits, masterDataAll.costume3ds, masterDataAll.costume3dModels, masterDataAll.character3ds);
		}

		public void Create(global::Sekai.MasterGameCharacter[] masterGameCharacters, global::Sekai.MasterGameCharacterUnit[] masterGameCharacterUnits, global::Sekai.MasterCostume3D[] masterCostume3Ds, global::Sekai.MasterCostume3DModel[] masterCostume3DModels, global::Sekai.MasterCharacter3D[] masterCharacter3Ds)
		{
			gameCharacters = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter>();
			if (masterGameCharacters != null && masterGameCharacters.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.MasterGameCharacter masterGameCharacter = masterGameCharacters[(nint)num];
					gameCharacters.Add(masterGameCharacter.id, masterGameCharacter);
					if (num2 + 1 >= masterGameCharacters.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			gameCharacterUnits = new global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterGameCharacterUnit>();
			if (masterGameCharacterUnits != null && masterGameCharacterUnits.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					global::Sekai.MasterGameCharacterUnit masterGameCharacterUnit = masterGameCharacterUnits[(nint)num3];
					gameCharacterUnits.Add(masterGameCharacterUnit.gameCharacterId + "_" + masterGameCharacterUnit.unit, masterGameCharacterUnit);
					if (num4 + 1 >= masterGameCharacterUnits.Length)
					{
						break;
					}
					num3++;
					num4++;
				}
			}
			costume3ds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3D>();
			if (masterCostume3Ds != null && masterCostume3Ds.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					global::Sekai.MasterCostume3D masterCostume3D = masterCostume3Ds[(nint)num5];
					costume3ds.Add(masterCostume3D.id, masterCostume3D);
					if (num6 + 1 >= masterCostume3Ds.Length)
					{
						break;
					}
					num5++;
					num6++;
				}
			}
			costume3dModels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCostume3DModel[]>();
			if (masterCostume3DModels != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCostume3DModel>> dictionary = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.MasterCostume3DModel>>();
				if (masterCostume3DModels.Length >= 1)
				{
					long num7 = 0L;
					int num8 = 0;
					while (true)
					{
						global::Sekai.MasterCostume3DModel masterCostume3DModel = masterCostume3DModels[(nint)num7];
						if (!dictionary.ContainsKey(masterCostume3DModel.costume3dId))
						{
							dictionary.Add(masterCostume3DModel.costume3dId, new global::System.Collections.Generic.List<global::Sekai.MasterCostume3DModel>());
						}
						dictionary[masterCostume3DModel.costume3dId].Add(masterCostume3DModel);
						if (num8 + 1 >= masterCostume3DModels.Length)
						{
							break;
						}
						num7++;
						num8++;
					}
				}
				foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::Sekai.MasterCostume3DModel>> item in dictionary)
				{
					costume3dModels.Add(value: item.Value.ToArray(), key: item.Key);
				}
			}
			character3ds = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterCharacter3D>();
			if (masterCharacter3Ds == null || masterCharacter3Ds.Length < 1)
			{
				return;
			}
			long num9 = 0L;
			int num10 = 0;
			while (true)
			{
				global::Sekai.MasterCharacter3D masterCharacter3D = masterCharacter3Ds[(nint)num9];
				character3ds[masterCharacter3D.id] = masterCharacter3D;
				if (num10 + 1 >= masterCharacter3Ds.Length)
				{
					break;
				}
				num9++;
				num10++;
			}
		}
	}
}
