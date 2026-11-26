using System.Linq;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CheerClip))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CheerStopClip))]
	public class MCTimelineCheerTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.AvatarManager AvatarManager;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				if (clip.asset == null)
				{
					continue;
				}
				global::UnityEngine.Object asset = clip.asset;
				if (asset is not null)
				{
					if (asset is CheerClip)
					{
						(asset as CheerClip).AvatarManager = AvatarManager;
					}
					else if (asset is CheerStopClip)
					{
						CheerStopClip cheerStopClip = asset as CheerStopClip;
						cheerStopClip.duration = (float)clip.duration;
						cheerStopClip.AvatarManager = AvatarManager;
					}
				}
			}
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CheerMixer> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CheerMixer>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Clips = GetClips().ToArray();
			scriptPlayable.GetBehaviour().Director = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return scriptPlayable;
		}
	}
}
