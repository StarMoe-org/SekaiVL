using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(FadeClip))]
	public class MCTimelineFadeTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.BaseFrontView FrontView;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				global::UnityEngine.Object asset = clip.asset;
				(asset as FadeClip).FrontView = FrontView;
				if (!(asset is FadeClip))
				{
				}
			}
			return base.CreateTrackMixer(graph, go, inputCount);
		}
	}
}
