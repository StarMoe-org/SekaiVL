using System;
using UnityEngine;

namespace Sekai
{
	[Serializable]
	public class ApplicationLocalSettings
	{
		private const string PREF_KEY = "VL_LOCAL_SETTINGS_JSON";
		private static ApplicationLocalSettings cache;

		public VLQuality VirtualLiveQuality = VLQuality.High;
		public VLVisibleAvatar VirtualLiveVisibleAvatar = VLVisibleAvatar.Low;
		public bool VirtualLiveGyro = false;
		public bool VirtualLiveOtherPlayerItem = false;
		public bool VirtualLiveItemSE = false;
		public bool VirtualLiveOtherPlayerMessage = false;
		public bool VirtualLiveOtherRoomMessage = false;
		public bool VirtualLiveOtherPlayerStamp = false;
		public bool VirtualLiveAutoAction = false;
		public bool VirtualLiveOtherRoomItem = false;
		public bool VirtualLiveOtherPlayerName = false;
		public bool ScreenFixed = false;
		public bool IsAdditionalVoice = true;
		public bool IsMysekaiVoice = false;

		public VolumeSettingData LiveVolume = new VolumeSettingData();
		public VolumeSettingData SystemVolume = new VolumeSettingData();
		public LiveSettingData LiveSetting = new LiveSettingData();

		public VolumeSettingData SetupSystemVolume()
		{
			return new VolumeSettingData();
		}

		public static ApplicationLocalSettings LoadFromStorage()
		{
			if (cache != null) return cache;
			string raw = PlayerPrefs.GetString(PREF_KEY, string.Empty);
			if (!string.IsNullOrEmpty(raw))
			{
				try
				{
					cache = JsonUtility.FromJson<ApplicationLocalSettings>(raw);
				}
				catch
				{
					cache = null;
				}
			}
			if (cache == null)
			{
				cache = new ApplicationLocalSettings();
			}
			if (cache.LiveVolume == null) cache.LiveVolume = new VolumeSettingData();
			if (cache.SystemVolume == null) cache.SystemVolume = new VolumeSettingData();
			if (cache.LiveSetting == null) cache.LiveSetting = new LiveSettingData();
			return cache;
		}

		public static void SaveToStorage(ApplicationLocalSettings data)
		{
			cache = data ?? new ApplicationLocalSettings();
			PlayerPrefs.SetString(PREF_KEY, JsonUtility.ToJson(cache));
			PlayerPrefs.Save();
		}
	}
}
