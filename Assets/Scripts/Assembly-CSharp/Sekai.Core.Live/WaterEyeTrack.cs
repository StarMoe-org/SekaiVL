using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Core.CharacterModel))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(WaterEyeClip))]
	public class WaterEyeTrack : CharacterTrackAsset<WaterEyeClip>
	{
		private global::UnityEngine.Playables.PlayableDirector playableDirector;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.WaterEyeBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.WaterEyeBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			WaterEyeClip waterEyeClip = ((asset is null) ? null : (asset as WaterEyeClip));
			if (waterEyeClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(waterEyeClip, state);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			playableDirector = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.WaterEyeMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.WaterEyeMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(state, this);
			return scriptPlayable;
		}

		public global::Sekai.Core.CharacterModel GetBindingCharacter()
		{
			if (playableDirector == null)
			{
				return null;
			}
			UnityEngine.Object genericBinding = playableDirector.GetGenericBinding(this);
			if (genericBinding is null)
			{
				return null;
			}
			if (!(genericBinding is global::Sekai.Core.CharacterModel))
			{
				return null;
			}
			return genericBinding as global::Sekai.Core.CharacterModel;
		}
	}
}
