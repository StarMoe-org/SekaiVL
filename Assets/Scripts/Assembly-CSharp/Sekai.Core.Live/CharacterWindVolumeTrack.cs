using System;
using System.Linq;
using UTJ;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterWindVolumeClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.3f, 0.9f, 0.4f)]
	public class CharacterWindVolumeTrack : CharacterTrackAsset<CharacterWindVolumeClip>
	{
		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterWindVolumeBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterWindVolumeBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			CharacterWindVolumeClip characterWindVolumeClip = ((asset is null) ? null : (asset as CharacterWindVolumeClip));
			if (characterWindVolumeClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(characterWindVolumeClip, state);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterWindVolumeMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterWindVolumeMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			global::Sekai.Core.CharacterModel characterModel = GetCharacterModel(gameObject);
			if (!(characterModel == null))
			{
				global::UTJ.SpringManager hipSpringManager = characterModel.Hip?.GetComponent<global::UTJ.SpringManager>();
				global::UTJ.SpringManager neckSpringManager = characterModel.Neck?.GetComponent<global::UTJ.SpringManager>();
				scriptPlayable.GetBehaviour().Initialize(state, characterModel, hipSpringManager, neckSpringManager, array);
			}
			return scriptPlayable;
		}
	}
}
