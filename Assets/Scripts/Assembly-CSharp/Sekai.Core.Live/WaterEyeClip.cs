using System.Diagnostics;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class WaterEyeClip : CharacterClip
	{
		[global::UnityEngine.SerializeField]
		private string displayName;

		[global::UnityEngine.SerializeField]
		private string presetId;

		private WaterEyePreset _preset;

		public WaterEyePreset Preset
		{
			get
			{
				if (_preset == null)
				{
					LoadPreset();
				}
				return _preset;
			}
		}

		public string DisplayName => displayName;

		public string PresetId => presetId;

		public void SetPreset(string displayName, string presetId)
		{
			this.displayName = displayName;
			this.presetId = presetId;
			LoadPreset();
		}

		private void LoadPreset()
		{
			_preset = WaterEyePresetSettings.GetPreset(presetId);
			if (_preset == null)
			{
				global::UnityEngine.Debug.LogError("プリセットのロードに失敗しました : presetId:" + presetId);
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("YOUR_PROJECT_NAME_NEVER_DEFINED_SYMBOL")]
		private void Log(string s)
		{
			global::UnityEngine.Debug.Log(s);
		}
	}
}
