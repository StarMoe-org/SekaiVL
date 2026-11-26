using CP;
using Sekai.Core.Live;

namespace Sekai
{
	public static class WaterEyePresetLoader
	{
		public static void LoadPresetTable()
		{
			if (global::Sekai.Core.Live.WaterEyePresetSettings.PresetTable == null)
			{
				string liveCharacterWaterEyePresetTableName = AssetBundleNames.GetLiveCharacterWaterEyePresetTableName();
				global::Sekai.Core.Live.WaterEyePresetTable waterEyePresetTable = AssetBundleUtility.LoadAsset<global::Sekai.Core.Live.WaterEyePresetTable>(liveCharacterWaterEyePresetTableName, "WaterEyePresetTable");
				if (waterEyePresetTable == null)
				{
					global::CP.LogUtility.LogError("プリセットのロードに失敗しました path=" + liveCharacterWaterEyePresetTableName);
				}
				global::Sekai.Core.Live.WaterEyePresetSettings.Setup(waterEyePresetTable);
			}
		}
	}
}
