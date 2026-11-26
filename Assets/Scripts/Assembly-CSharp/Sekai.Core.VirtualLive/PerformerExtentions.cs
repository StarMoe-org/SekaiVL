using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public static class PerformerExtentions
	{
		private static global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.VirtualLive.AnimationSetting> motionSettings = new global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.VirtualLive.AnimationSetting>();

		public static void InitMotionAnimationSetting(this PerformerMixin self)
		{
			motionSettings.Clear();
		}

		public static bool IsMotionAnimationSetting(this PerformerMixin self, string key)
		{
			return motionSettings.ContainsKey(key);
		}

		public static void SetMotionAnimationSetting(this PerformerMixin self, string key, AnimationSetting setting)
		{
			motionSettings.Add(key, setting);
		}

		public static AnimationSetting GetMotionAnimationSetting(this PerformerMixin self, string key)
		{
			return motionSettings[key];
		}

		public static void UnLoadMotion(this PerformerMixin self)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::Sekai.Core.VirtualLive.AnimationSetting> motionSetting in motionSettings)
			{
				global::UnityEngine.Resources.UnloadAsset(motionSetting.Value.Clip);
			}
		}
	}
}
