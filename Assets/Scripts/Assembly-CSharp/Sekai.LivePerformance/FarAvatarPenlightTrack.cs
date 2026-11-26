using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(FarAvatarPenlightClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.855f, 0.5f, 0.87f)]
	public class FarAvatarPenlightTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public global::Sekai.Core.VirtualLive.FarAvatarGroup FarAvatarGroup { get; set; }

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.FarAvatarPenlightMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.FarAvatarPenlightMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(m_Clips, this);
			return scriptPlayable;
		}
	}
}
