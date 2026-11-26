using UnityEngine;

namespace Sekai.Core.Live
{
	public class WaterEyePresetSettings
	{
		private static WaterEyePresetTable _presetTable;

		private static PresetMapper _mapper;

		public static PresetMapper Mapper => _mapper;

		public static WaterEyePresetTable PresetTable => _presetTable;

		public static void Setup(WaterEyePresetTable presetTable)
		{
			_presetTable = presetTable;
			_mapper = new PresetMapper(presetTable);
		}

		public static WaterEyePreset GetPreset(string presetId)
		{
			if (_presetTable == null)
			{
				return null;
			}
			int index = _mapper.GetIndex(presetId);
			WaterEyePresetTable.TableItem tableItem = _presetTable.ElementAt(index);
			if (tableItem != null)
			{
				return tableItem.Preset;
			}
			global::UnityEngine.Debug.LogError($"プリセットが見つかりませんでした : index={index} presetId={presetId}");
			return null;
		}
	}
}
