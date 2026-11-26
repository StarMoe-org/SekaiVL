using UnityEngine;

namespace Sekai.Core.Setup3DUtility
{
	public static class TimelineTrackNames
	{
		public static string GetCharacterAmbientLightName(int characterNumber, bool isInsert)
		{
			if (isInsert)
			{
				return $"Character{characterNumber}AmbientLight_insert";
			}
			return $"Character{characterNumber}AmbientLight";
		}

		public static string GetCharacterRimLightName(int characterNumber, bool isInsert)
		{
			if (isInsert)
			{
				return $"Character{characterNumber}RimLight_insert";
			}
			return $"Character{characterNumber}RimLight";
		}

		public static string GetCharacterTrackName(int trackCharacterIndex, bool isInsert)
		{
			string text = ((int)trackCharacterIndex).ToString("0");
			if (isInsert)
			{
				return "Character" + text + "_insert";
			}
			return "Character" + text;
		}

		public static string GetWaterEyeTrackName(int characterIndex, bool isInsert)
		{
			if (isInsert)
			{
				return $"Water Eye Track {characterIndex}_insert";
			}
			return $"Water Eye Track {characterIndex}";
		}

		public static string GetEyeFlipbookTrackName(int characterIndex, bool isInsert)
		{
			if (isInsert)
			{
				return $"Eye Flipbook Track {characterIndex}_insert";
			}
			return $"Eye Flipbook Track {characterIndex}";
		}

		public static string GetCharaterOverrideTrackName(int characterIndex, bool isInsert)
		{
			if (isInsert)
			{
				return $"Character{characterIndex} Override (Insert)";
			}
			return $"Character{characterIndex} Override";
		}

		public static string GetCharacterPartsAmbientLight(int trackCharacterIndex, bool isInsert)
		{
			return "Character" + ((int)trackCharacterIndex).ToString("0") + ((!isInsert) ? "_PartsAmbientLight" : "_PartsAmbientLight_insert");
		}

		public static string GetSpringBoneSlowTrackName(int trackCharacterIndex, bool isInsert)
		{
			string text = ((int)trackCharacterIndex).ToString("0");
			if (isInsert)
			{
				return "Spring Bone Slow Track " + text + "_insert";
			}
			return "Spring Bone Slow Track " + text;
		}

		public static string GetSpringBoneControlTrackName(int trackCharacterIndex, bool isInsert)
		{
			string text = ((int)trackCharacterIndex).ToString("0");
			if (isInsert)
			{
				return "Spring Bone Control Track " + text + "_insert";
			}
			return "Spring Bone Control Track " + text;
		}

		public static string GetCharacterWindVolumeTrackName(int trackCharacterIndex, bool isInsert)
		{
			string text = ((int)trackCharacterIndex).ToString("0");
			if (isInsert)
			{
				return "Wind Volume Track " + text + "_insert";
			}
			return "Wind Volume Track " + text;
		}

		public static string GetPositionUpdateTrackName(int trackCharacterIndex, bool isInsert)
		{
			return "Character" + ((int)trackCharacterIndex).ToString("0") + ((!isInsert) ? "_PositionUpdate" : "_PositionUpdate_insert");
		}

		public static string GetReflectionOffTrackName(int trackCharacterIndex, bool isInsert)
		{
			return "Character" + ((int)trackCharacterIndex).ToString("0") + ((!isInsert) ? "_ReflectionOff" : "_ReflectionOff_insert");
		}

		public static string GetMeshOffTrackName(int trackCharacterIndex, bool isInsert)
		{
			return "Character" + ((int)trackCharacterIndex).ToString("0") + ((!isInsert) ? "_MeshOff" : "_MeshOff_insert");
		}

		public static string GetHeelOffsetOffTrackName(int trackCharacterIndex, bool isInsert)
		{
			return "Character" + ((int)trackCharacterIndex).ToString("0") + ((!isInsert) ? "_HeelOffsetOff" : "_HeelOffsetOff_insert");
		}

		public static string GetHeightOverrideTrackName(int trackCharacterIndex, bool isInsert)
		{
			return "Character" + ((int)trackCharacterIndex).ToString("0") + ((!isInsert) ? "_HeightOverride" : "_HeightOverride_insert");
		}

		public static string GetDrawCameraSelectTrackName(int trackCharacterIndex, bool isInsert)
		{
			return "Character" + ((int)trackCharacterIndex).ToString("0") + ((!isInsert) ? "_DrawCameraSelect" : "_DrawCameraSelect_insert");
		}

		public static string GetCharacterTrackNameForMV(global::UnityEngine.GameObject characterObj, bool isInsert)
		{
			return characterObj.name + ((!isInsert) ? "_MV" : "_MV_insert");
		}

		public static string GetMusicItemUVScrollTrackName(int characterNumber, int musicItemIndex, bool isInsert)
		{
			return string.Format((!isInsert) ? "MusicItem{0:0}_{1}_UvScroll" : "MusicItem{0:0}_{1}_UvScroll_insert", characterNumber, musicItemIndex);
		}

		public static string GetMusicItemOpacityTrackName(int characterNumber, int musicItemIndex, bool isInsert)
		{
			return string.Format((!isInsert) ? "MusicItem{0:0}_{1}_Opacity" : "MusicItem{0:0}_{1}_Opacity_insert", characterNumber, musicItemIndex);
		}

		public static string GetMusicItemScaleOverrideTrackName(int characterNumber, int musicItemIndex)
		{
			return $"MusicItem{characterNumber:0}_{musicItemIndex}_ScaleOverride";
		}
	}
}
