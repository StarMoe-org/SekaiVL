using System;
using System.Linq;
using UTJ;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.2f, 0.8f, 0.8f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(SpringBoneControlClip))]
	public class SpringBoneControlTrack : CharacterTrackAsset<SpringBoneControlClip>
	{
		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.SpringBoneControlBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.SpringBoneControlBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			SpringBoneControlClip springBoneControlClip = ((asset is null) ? null : (asset as SpringBoneControlClip));
			if (springBoneControlClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(springBoneControlClip, state);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.SpringBoneControlMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.SpringBoneControlMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			global::Sekai.Core.CharacterModel characterModel = GetCharacterModel(gameObject);
			if (characterModel == null)
			{
				scriptPlayable.GetBehaviour().UnbindInitialize(state);
			}
			else
			{
				global::UTJ.SpringManager hipSpringManager = characterModel.Hip?.GetComponent<global::UTJ.SpringManager>();
				global::UTJ.SpringManager neckSpringManager = characterModel.Neck?.GetComponent<global::UTJ.SpringManager>();
				OriginalSpringParams[] originalHipSpringParams = characterModel.originalHipSpringParams;
				OriginalSpringParams[] originalNeckSpringParams = characterModel.originalNeckSpringParams;
				scriptPlayable.GetBehaviour().Initialize(state, hipSpringManager, originalHipSpringParams, neckSpringManager, originalNeckSpringParams, array, component);
			}
			return scriptPlayable;
		}
	}
}
