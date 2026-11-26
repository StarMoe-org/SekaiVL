using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterHeelOffsetOffClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 0.2f)]
	public class CharacterHeelOffsetOffTrack : CharacterTrackAsset<CharacterHeelOffsetOffClip>
	{
		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterHeelOffsetOffBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterHeelOffsetOffBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			CharacterHeelOffsetOffClip characterHeelOffsetOffClip = ((asset is null) ? null : (asset as CharacterHeelOffsetOffClip));
			if (characterHeelOffsetOffClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(characterHeelOffsetOffClip, state);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::Sekai.Core.CharacterModel characterModel = GetCharacterModel(gameObject);
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterHeelOffsetOffMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterHeelOffsetOffMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(state, characterModel);
			return scriptPlayable;
		}
	}
}
