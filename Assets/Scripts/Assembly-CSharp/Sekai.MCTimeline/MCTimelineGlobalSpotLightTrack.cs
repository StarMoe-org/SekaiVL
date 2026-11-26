using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(GlobalSpotLightClip))]
	public class MCTimelineGlobalSpotLightTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.IStageManager StageManager;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				GlobalSpotLightClip globalSpotLightClip = clip.asset as GlobalSpotLightClip;
				globalSpotLightClip.StageManager = StageManager;
				globalSpotLightClip.Duration = (float)clip.duration;
			}
			return base.CreateTrackMixer(graph, go, inputCount);
		}
	}
}
