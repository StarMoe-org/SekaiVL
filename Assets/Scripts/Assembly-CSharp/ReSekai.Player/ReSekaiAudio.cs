using CriWare;
using UnityEngine;
using Sekai;

namespace ReSekai
{
	/// <summary>
	/// Whole-mix control. The game's own pause only covers the virtual live players, so MC BGM and voices
	/// kept running; here the mixer output itself is paused or muted and nothing has to be restarted.
	/// </summary>
	public static class ReSekaiAudio
	{
		public const string MasterBusName = "MasterOut";
		private const string PrefVolume = "MASTER_VOLUME";

		private static bool paused;
		private static bool muted;
		private static float volume = -1f;

		public static float Volume
		{
			get
			{
				if (volume < 0f)
				{
					volume = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefVolume, 1f));
				}
				return volume;
			}
			set
			{
				float clamped = Mathf.Clamp01(value);
				if (Mathf.Approximately(clamped, Volume)) return;
				volume = clamped;
				PlayerPrefs.SetFloat(PrefVolume, clamped);
				Apply();
			}
		}

		public static bool IsPaused => paused;

		public static void SetPaused(bool value)
		{
			if (paused == value) return;
			paused = value;
			CriAtomExAsr.PauseOutputVoice(value);
		}

		public static void SetMuted(bool value)
		{
			muted = value;
			Apply();
		}

		public static void Apply()
		{
			CriAtomExAsr.SetBusVolume(MasterBusName, muted ? 0f : Volume);
		}

		/// <summary>Back to the state the rest of the app expects.</summary>
		public static void Reset()
		{
			SetPaused(false);
			SetMuted(false);
		}
	}
}
