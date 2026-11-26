using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(PenlightTimeClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.855f, 0.8623f, 0.87f)]
	public class PenlightTimeTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				RenameClipDisplayName(clip);
			}
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.PenlightTimeMixerBehaviour>.Create(graph, inputCount);
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			PenlightTimeBehaviour behaviour = (clip.asset as PenlightTimeClip).Behaviour;
			if (behaviour != null)
			{
				clip.displayName = "Penlight " + behaviour.eventData.colorID;
			}
		}
	}
}
