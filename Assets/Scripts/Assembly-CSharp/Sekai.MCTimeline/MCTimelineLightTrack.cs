using System.Collections.Generic;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(LightClip))]
	public class MCTimelineLightTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.IStageManager StageManager;

		[global::UnityEngine.HideInInspector]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.VirtualLive.PerformerModel> PerformerModels;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				LightClip lightClip = clip.asset as LightClip;
				lightClip.StageManager = StageManager;
				lightClip.Duration = (float)clip.duration;
				lightClip.PerformerModels = PerformerModels;
			}
			return base.CreateTrackMixer(graph, go, inputCount);
		}
	}
}
