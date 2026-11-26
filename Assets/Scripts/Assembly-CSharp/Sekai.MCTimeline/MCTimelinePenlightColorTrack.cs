using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(PenlightColorClip))]
	public class MCTimelinePenlightColorTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.AvatarManager AvatarManager;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				global::UnityEngine.Object asset = clip.asset;
				(asset as PenlightColorClip).AvatarManager = AvatarManager;
				if (!(asset is PenlightColorClip))
				{
				}
			}
			return base.CreateTrackMixer(graph, go, inputCount);
		}
	}
}
