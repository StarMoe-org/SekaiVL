using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.2f, 0.8f, 0.6f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterHeightOverrideClip))]
	public class CharacterHeightOverrideTrack : CharacterTrackAsset<CharacterHeightOverrideClip>
	{
		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterHeightOverrideBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterHeightOverrideBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			CharacterHeightOverrideClip characterHeightOverrideClip = ((asset is null) ? null : (asset as CharacterHeightOverrideClip));
			if (characterHeightOverrideClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(characterHeightOverrideClip, state);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::Sekai.Core.CharacterModel characterModel = GetCharacterModel(gameObject);
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterHeightOverrideMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterHeightOverrideMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			scriptPlayable.GetBehaviour().Initialize(state, characterModel, array);
			return scriptPlayable;
		}
	}
}
