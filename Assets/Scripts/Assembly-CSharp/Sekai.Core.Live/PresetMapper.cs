using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class PresetMapper
	{
		private readonly global::System.Collections.Generic.Dictionary<string, int> idIndexMap = new global::System.Collections.Generic.Dictionary<string, int>();

		public PresetMapper(WaterEyePresetTable table)
		{
			idIndexMap.Clear();
			if (table != null)
			{
				WaterEyePresetTable.TableItem[] array = (WaterEyePresetTable.TableItem[])table.Items;
				for (int num = 0; num < ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Core.Live.WaterEyePresetTable.TableItem>)array).Count; num++)
				{
					WaterEyePresetTable.TableItem tableItem = ((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Core.Live.WaterEyePresetTable.TableItem>)(WaterEyePresetTable.TableItem[])table.Items)[num];
					idIndexMap.Add(tableItem.PresetId, num);
					array = (WaterEyePresetTable.TableItem[])table.Items;
				}
			}
		}

		public int GetIndex(string presetId)
		{
			if (idIndexMap != null)
			{
				if (string.IsNullOrEmpty(presetId))
				{
					global::UnityEngine.Debug.LogError("preset not found : presetId=" + presetId);
					return -1;
				}
				if (!idIndexMap.ContainsKey(presetId))
				{
					global::UnityEngine.Debug.LogError("preset not found : presetId=" + presetId);
					return -1;
				}
				return idIndexMap[presetId];
			}
			global::UnityEngine.Debug.LogError("preset not found : presetId=" + presetId);
			return -1;
		}
	}
}
