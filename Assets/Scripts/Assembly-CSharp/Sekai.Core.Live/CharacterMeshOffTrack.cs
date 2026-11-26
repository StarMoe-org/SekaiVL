using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 0.2f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterMeshOffClip))]
	public class CharacterMeshOffTrack : CharacterTrackAsset<CharacterMeshOffClip>
	{
		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterMeshOffBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterMeshOffBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			CharacterMeshOffClip characterMeshOffClip = ((asset is null) ? null : (asset as CharacterMeshOffClip));
			if (characterMeshOffClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(characterMeshOffClip, state);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::Sekai.Core.CharacterModel characterModel = GetCharacterModel(gameObject);
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterMeshOffMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterMeshOffMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(state, characterModel);
			return scriptPlayable;
		}
	}
}
