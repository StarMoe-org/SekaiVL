using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterReflectionOffClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 0.2f)]
	public class CharacterReflectionOffTrack : CharacterTrackAsset<CharacterReflectionOffClip>
	{
		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterReflectionOffBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterReflectionOffBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			CharacterReflectionOffClip characterReflectionOffClip = ((asset is null) ? null : (asset as CharacterReflectionOffClip));
			if (characterReflectionOffClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(characterReflectionOffClip, state);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::Sekai.Core.CharacterModel characterModel = GetCharacterModel(gameObject);
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterReflectionOffMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterReflectionOffMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(state, characterModel);
			return scriptPlayable;
		}
	}
}
