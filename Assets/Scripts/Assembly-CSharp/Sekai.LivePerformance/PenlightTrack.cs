using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.855f, 0.8623f, 0.87f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(PenlightClip))]
	public class PenlightTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				RenameClipDisplayName(clip);
			}
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.PenlightMixerBehaviour>.Create(graph, inputCount);
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			PenlightBehaviour behaviour = (clip.asset as PenlightClip)?.Behaviour;
			if (behaviour != null)
			{
				clip.displayName = "Penlight " + behaviour.eventData.colorID;
			}
		}
	}
}
