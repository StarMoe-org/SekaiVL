using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(SekaiManaClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.15f, 0.5f, 1f)]
	public class SekaiManaTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public readonly global::System.Guid guid = global::System.Guid.NewGuid();

		[global::UnityEngine.SerializeField]
		private SekaiManaTrackSettings settings;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.SekaiManaMixerBehaviour>.Create(graph, inputCount);
		}

		public void RequestSeekReset() { }
		public void SetResolver(IManaResolver resolver) { }
		public void UnbindMovieMaterial() { }
		public void SetUpManaMaterial() { }
	}
}
