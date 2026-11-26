using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 0.2f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterDrawCameraSelectClip))]
	public class CharacterDrawCameraSelectTrack : CharacterTrackAsset<CharacterDrawCameraSelectClip>
	{
		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterDrawCameraSelectBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterDrawCameraSelectBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			CharacterDrawCameraSelectClip characterDrawCameraSelectClip = ((asset is null) ? null : (asset as CharacterDrawCameraSelectClip));
			if (characterDrawCameraSelectClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(characterDrawCameraSelectClip, state);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::Sekai.Core.CharacterModel characterModel = GetCharacterModel(gameObject);
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterDrawCameraSelectMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterDrawCameraSelectMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(state, characterModel);
			return scriptPlayable;
		}
	}
}
