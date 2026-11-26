using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(SoundEffectClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.855f, 0.8623f, 0.87f)]
	public class SoundEffectTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.SoundEffectMixerBehaviour>.Create(graph, inputCount);
		}
	}
}
