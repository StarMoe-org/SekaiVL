using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterPartsAmbientLightClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 0.2f)]
	public class CharacterPartsAmbientLightTrack : CharacterTrackAsset<CharacterPartsAmbientLightClip>
	{
		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterPartsAmbientLightBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterPartsAmbientLightBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			CharacterPartsAmbientLightClip characterPartsAmbientLightClip = ((asset is null) ? null : (asset as CharacterPartsAmbientLightClip));
			if (characterPartsAmbientLightClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(characterPartsAmbientLightClip, state);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::Sekai.Core.CharacterModel characterModel = GetCharacterModel(gameObject);
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
			if (enumerable != null)
			{
				global::UnityEngine.Timeline.TimelineClip[] array = enumerable.ToArray();
				global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterPartsAmbientLightMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterPartsAmbientLightMixerBehaviour>.Create(graph, inputCount);
				global::UnityEngine.Playables.PlayableDirector component = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
				scriptPlayable.GetBehaviour().Initialize(component, array, state, characterModel);
				return scriptPlayable;
			}
			throw new global::System.ArgumentNullException("clips");
		}
	}
}
