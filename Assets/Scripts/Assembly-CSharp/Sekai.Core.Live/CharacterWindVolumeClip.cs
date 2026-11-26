using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class CharacterWindVolumeClip : CharacterClip, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		[global::UnityEngine.SerializeField]
		private CharacterWindVolumeParams _params = new CharacterWindVolumeParams
		{
			weight = 1f,
			rootBoneInfluence = 1f,
			strength = 100f,
			period = 2.8f,
			spinPeriod = 0.4f,
			amplitude = 0.4f,
			peakDistance = 0.4f,
			additionalWindStrength = 40.6f,
			additionalWindAngle = 75f
		};

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Blending;

		public CharacterWindVolumeParams Params => _params;
	}
}
