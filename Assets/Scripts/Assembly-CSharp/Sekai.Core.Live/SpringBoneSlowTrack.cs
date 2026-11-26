using System;
using System.Collections.Generic;
using UTJ;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 0.2f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(SpringBoneSlowClip))]
	public class SpringBoneSlowTrack : CharacterTrackAsset<SpringBoneSlowClip>
	{
		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.SpringBoneSlowBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.SpringBoneSlowBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			SpringBoneSlowClip springBoneSlowClip = ((asset is null) ? null : (asset as SpringBoneSlowClip));
			if (springBoneSlowClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(springBoneSlowClip, state);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::UTJ.SpringManager component = GetCharacterModel(gameObject).Hip.GetComponent<global::UTJ.SpringManager>();
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.SpringBoneSlowMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.SpringBoneSlowMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(state, component);
			return scriptPlayable;
		}
	}
}
