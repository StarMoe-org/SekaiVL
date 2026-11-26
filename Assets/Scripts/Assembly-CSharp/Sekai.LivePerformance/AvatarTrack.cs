using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(AvatarClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.855f, 0.8623f, 0.87f)]
	public class AvatarTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				RenameClipDisplayName(clip);
			}
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.AvatarMixerBehaviour>.Create(graph, inputCount);
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			AvatarBehaviour behaviour = (clip.asset as AvatarClip).Behaviour;
			if (behaviour != null)
			{
				clip.displayName = "Motion " + behaviour.eventData.motionID;
			}
		}
	}
}
