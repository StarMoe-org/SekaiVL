using System;
using CP;

namespace Sekai
{
	public class AssetBundleNames
	{
		/// <summary>
		/// SekaiVL: whose files the names mean. Empty: Japan's. Another server's bundles are in the one list under the same
		/// names with its key in front ("cn|live_pv/…"), so that nothing takes the two for one (VLServers.Use).
		/// </summary>
		internal static string Side { get; set; } = string.Empty;

		/// <summary>Between a server's key and the name.</summary>
		internal const char SideMark = '|';

		/// <summary>The game's own name of a bundle, whoever's file it is.</summary>
		internal static string Plain(string bundleName)
		{
			int end = bundleName?.IndexOf(SideMark) ?? -1;
			return end < 0 ? bundleName : bundleName.Substring(end + 1);
		}

		private static readonly HeadCostume3dAssetbundleType[] specialHeadAssetTypes = new HeadCostume3dAssetbundleType[3]
		{
			HeadCostume3dAssetbundleType.head_all,
			HeadCostume3dAssetbundleType.head_front,
			HeadCostume3dAssetbundleType.head_back
		};

		public static string GetSystemVoiceBundleName(string bundleName) => $"{Side}sound/system/voice/{bundleName}";
		public static string GetShaderGroupName(string bundleName) => $"{Side}shader/{bundleName}";
		public static string GetLiveMusicName(string bundleName) => $"{Side}music/long/{bundleName}";
		public static string GetLiveNoteSeAssetPathName(string bundleName) => Side + "live/tap_se/" + bundleName;
		public static string GetLiveMusicScoreName(string bundleName) => $"{Side}music/music_score/{bundleName}";
		public static string GetMusicVideoDataBundleName(int musicId, bool isCutIn = false)
			=> string.Format(Side + "live_pv/mv_data/{0}", musicId.ToString(isCutIn ? "D6" : "0000"));

		public static string GetLiveTimelinelName(int musicId, string bundleName, bool isConvertNotExistFileToDefaultFile = true)
		{
			string text = $"{Side}live_pv/timeline/{musicId:0000}/{bundleName}";
			if (isConvertNotExistFileToDefaultFile && !CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				text = $"{Side}live_pv/timeline/0001/{bundleName}";
			}
			return text;
		}

		public static string GetVirtualLiveTimelinelName(int musicId, string bundleName)
			=> $"{Side}live_pv/virtual_live/timeline/{musicId:0000}/{bundleName}";

		public static string GetLiveStageModelName(string bundleName)
		{
			string text = $"{Side}live_pv/model/stage/{bundleName}";
			if (CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ExistsBundleFile(text)) return text;
			return Side + "live_pv/model/stage/0001";
		}

		public static string GetLiveStageOverrideTextureName(int id, bool isCutIn = false)
			=> string.Format(Side + "live_pv/model/stage_override_texture/{0}", id.ToString(isCutIn ? "D6" : "0000"));

		public static string GetLiveStageDecorationModelName(int id, bool isCutIn = false)
			=> string.Format(Side + "live_pv/model/stage_decoration/{0}", id.ToString(isCutIn ? "D6" : "0000"));

		public static string GetLivePenlightModelName(int id)
			=> $"{Side}live_pv/model/penlight/{id:0000}";

		public static string GetLiveCameraDecorationModelName(int id, bool isCutIn = false)
			=> string.Format(Side + "live_pv/model/camera_decoration/{0}", id.ToString(isCutIn ? "D6" : "D4"));

		private static bool IsSpecialHeadAsset(string bundleName, HeadCostume3dAssetbundleType headType)
		{
			if (string.IsNullOrEmpty(bundleName) || (!bundleName.Contains("0000") && !bundleName.Contains("0001")))
				return false;
			for (int i = 0; i < specialHeadAssetTypes.Length; i++)
			{
				if (specialHeadAssetTypes[i] == headType) return true;
			}
			return false;
		}

		public static string GetLiveCharacterFaceModelName(string bundleName, HeadCostume3dAssetbundleType headCostume3dAssetbundleType = HeadCostume3dAssetbundleType.none)
		{
			var abm = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			string v1 = $"{Side}live_pv/model/character/face/{bundleName}";
			string v2 = v1.Replace("character", "characterv2");
			if (IsSpecialHeadAsset(bundleName, headCostume3dAssetbundleType))
			{
				string suffix = "_" + headCostume3dAssetbundleType;
				v1 += suffix;
				v2 += suffix;
			}
			if (abm.ExistsBundleFile(v2)) return v2;
			if (abm.ExistsBundleFile(v1)) return v1;
			v1 = v1.Replace("0000", "0001");
			v2 = v2.Replace("0000", "0001");
			if (abm.ExistsBundleFile(v2)) return v2;
			if (abm.ExistsBundleFile(v1)) return v1;
			return Side + "live_pv/model/character/face/21/0001";
		}

		public static string GetLiveCharacterBodyModelName(MasterGameCharacter character, string bundleName)
		{
			var abm = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			string fig = character.figure;
			if (!string.Equals(character.breastSize, "none", StringComparison.Ordinal))
			{
				fig = fig + "_" + character.breastSize;
			}
			string v1 = $"{Side}live_pv/model/character/body/{bundleName}/{fig}";
			string v2 = v1.Replace("character", "characterv2");
			if (abm.ExistsBundleFile(v2)) return v2;
			if (abm.ExistsBundleFile(v1)) return v1;
			string fallback = string.Format(Side + "live_pv/model/character/body/{0}/{1}", character.IsFigureMan ? "99/0002" : "99/0001", fig);
			string fallbackV2 = fallback.Replace("character", "characterv2");
			return abm.ExistsBundleFile(fallbackV2) ? fallbackV2 : fallback;
		}

		public static string GetLiveCharacterColorTextureName(MasterGameCharacter character, string bodyBundleName, string bundleName)
		{
			var abm = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			string fig = character.figure;
			if (!string.Equals(character.breastSize, "none", StringComparison.Ordinal))
			{
				fig = fig + "_" + character.breastSize;
			}
			string v1 = $"{Side}live_pv/model/character/color_variation/body/{bodyBundleName}/{fig}/{bundleName}";
			string v2 = v1.Replace("character", "characterv2");
			if (abm.ExistsBundleFile(v2)) return v2;
			if (abm.ExistsBundleFile(v1)) return v1;
			return string.Empty;
		}

		public static string GetLiveHeadOptionalModelName(string bundleName)
		{
			var abm = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			string v1 = $"{Side}live_pv/model/character/head_optional/{bundleName}";
			string v2 = v1.Replace("character", "characterv2");
			if (abm.ExistsBundleFile(v2)) return v2;
			if (abm.ExistsBundleFile(v1)) return v1;
			return string.Empty;
		}

		public static string GetLiveHeadOptionalColorTextureName(string optionalBundleName, string bundleName)
		{
			var abm = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;
			string v1 = $"{Side}live_pv/model/character/color_variation/head_optional/{optionalBundleName}/{bundleName}";
			string v2 = v1.Replace("character", "characterv2");
			if (abm.ExistsBundleFile(v2)) return v2;
			if (abm.ExistsBundleFile(v1)) return v1;
			return string.Empty;
		}

		public static string GetLiveCharacterWaterEyePresetTableName()
		{
			string p = Side + "live_pv/model/character_settings/water_eye_preset";
			return CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ExistsBundleFile(p) ? p : string.Empty;
		}

		public static string GetLiveMeshFlareParaTexDataFolderPath(int mvId)
		{
			string p = $"{Side}live_pv/model/mesh_flare_para/textures/{mvId:0000}";
			return CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ExistsBundleFile(p) ? p : string.Empty;
		}

		public static string GetLiveMeshFlareParaControllerFolderPath()
		{
			string p = Side + "live_pv/model/mesh_flare_para/common";
			return CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ExistsBundleFile(p) ? p : string.Empty;
		}

		public static string GetLiveSekaiLensFlareMegaPresetsPath()
		{
			string p = Side + "live_pv/model/sekai_lens_flare/presets/mega_presets/mega_atlas";
			return CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ExistsBundleFile(p) ? p : string.Empty;
		}

		public static string GetLiveHeightFogPath(int id, bool isCutIn = false)
		{
			string p = string.Format(Side + "live_pv/model/height_fog/{0}", id.ToString(isCutIn ? "D6" : "D4"));
			return CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ExistsBundleFile(p) ? p : string.Empty;
		}

		public static string GetLiveMusicItemModelName(string bundleName)
		{
			string p = $"{Side}live_pv/model/music_item/{bundleName}";
			return CP.SingletonMonoBehaviour<AssetBundleManager>.Instance.ExistsBundleFile(p) ? p : string.Empty;
		}

		public static string GetStreamingLiveMusicItemModelNameRaw(string bundleName)
			=> $"{Side}streaming_live/model/music_item/{bundleName}";

		public static string GetVirtualLiveMcExtensionBundleName(string bundleName) => Side + "virtual_live/mc_extension/" + bundleName;
		public static string GetVirtualLiveAddonSettingsBundleName(int musicId, string bundleName) => $"{Side}virtual_live/virtual_live_addon_settings/{musicId:0000}/{bundleName}";
		public static string GetVirtualLiveMusicExtensionModelBundleName(string bundleName) => $"{Side}virtual_live/live/music_extension_model/{bundleName}";
		public static string GetVirtualLiveAvatarBundleName(string bundleName) => Side + "virtual_live/avatar/model/" + bundleName;
		public static string GetVirtualLiveAvatarMotionBundleName() => Side + "virtual_live/avatar/motion";
		public static string GetVirtualLiveItemBundleName(string bundleName) => Side + "virtual_live/item/" + bundleName;
		public static string GetVirtualLivePerformerMotionBundleName(string bundleName) => Side + "virtual_live/performer/motion/" + bundleName;
		public static string GetVirtualLivePerformanceDataBundleName(string bundleName) => Side + "virtual_live/live/performance_data/" + bundleName;
		public static string GetVirtualLiveStageSettingsBundleName(string bundleName) => Side + "virtual_live/stage_settings/" + bundleName;
		public static string GetVirtualLivePerformerFacialBundleName(string bundleName) => Side + "virtual_live/performer/facial/" + bundleName;
		public static string GetVirtualLivePerformerFacialAnimationName(string bundleName) => Side + "virtual_live/performer/facial/" + bundleName + "/" + bundleName;
		public static string GetVirtualLivePerformerSeBundleName(string bundleName) => Side + "virtual_live/mc/se/" + bundleName;
		public static string GetVirtualLivePerformerVoiceBundleName(string bundleName) => Side + "virtual_live/mc/voice/" + bundleName;
		public static string GetVirtualLivePerformerScenarioBundleName(string bundleName) => Side + "virtual_live/mc/scenario/" + bundleName;
		public static string GetVirtualLivePerformerTimelineBundleName(string bundleName) => Side + "virtual_live/mc/timeline/" + bundleName;
		public static string GetVirtualLivePerformerBGMBundleName(string bundleName) => Side + "virtual_live/mc/bgm/" + bundleName;
		public static string GetVirtualLivePerformerEffectBundleName(string bundleName) => Side + "virtual_live/effect/" + bundleName;
		public static string GetModel3DCommonMotionBundleName(string bundleName) => Side + "model3d/motion/common/" + bundleName;
		public static string GetVirtualLiveEffectBundleName(string bundleName) => Side + "virtual_live/live/effect/" + bundleName;
		public static string GetVirtualLiveStageAnimationBundleName(string bundleName) => Side + "virtual_live/live/stage_animation/" + bundleName;
		public static string GetVirtualLiveExtensionModelBundleName(string bundleName) => Side + "virtual_live/live/stage_performance/" + bundleName;
		public static string GetVirtualLiveExtensionModelAnimationBundleName(string bundleName) => Side + "virtual_live/live/stage_performance_animation/" + bundleName;
		public static string GetStageObjectBundleName(string bundleName) => Side + "model3d/model/stage_object/" + bundleName;
		public static string GetVirtualLiveSEBundleName(string bundleName) => Side + "virtual_live/sound/se/" + bundleName;
		public static string GetVirtualLiveAvatarMapName(string bundleName) => $"{Side}virtual_live/avatar_map/{bundleName}";
		public static string GetVirtualLiveNavMeshName(string bundleName) => $"{Side}virtual_live/nav_mesh/{bundleName}";
		public static string GetWaterCausticsProjectorBundleName() => Side + "live_pv/model/water_caustics";
		public static string GetUIPartsCharacterIconAssetBundleName(string assetBundleName) => Side + "character_icon/" + assetBundleName;
	}
}
