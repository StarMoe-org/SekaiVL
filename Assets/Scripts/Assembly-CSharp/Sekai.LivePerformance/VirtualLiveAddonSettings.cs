using UnityEngine;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "VirtualLiveAddonSettings", menuName = "Sekai/Live Performance VirtualLiveAddonSettings")]
	public class VirtualLiveAddonSettings : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private bool _useStagePerformance = true;

		[global::UnityEngine.SerializeField]
		private string _musicExtensionModelName = string.Empty;

		[global::UnityEngine.SerializeField]
		private bool _skipBaseStageLoad;

		public bool UseStagePerformance => _useStagePerformance;

		public string MusicExtensionModelName => _musicExtensionModelName;

		public bool SkipBaseStageLoad => _skipBaseStageLoad;
	}
}
