using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterReflectionColorBlendClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 0.2f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::UnityEngine.GameObject))]
	public class CharacterReflectionColorBlendTrack : CharacterTrackAsset<CharacterReflectionColorBlendClip>
	{
		private bool _needUpdateTrackName = true;

		protected override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterReflectionColorBlendBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterReflectionColorBlendBehaviour>.Create(graph);
			UnityEngine.Object asset = clip.asset;
			CharacterReflectionColorBlendClip characterReflectionColorBlendClip = ((asset is null) ? null : (asset as CharacterReflectionColorBlendClip));
			if (characterReflectionColorBlendClip != null)
			{
				scriptPlayable.GetBehaviour().Initialize(characterReflectionColorBlendClip, state);
			}
			return scriptPlayable;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			UnityEngine.Object genericBinding = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>().GetGenericBinding(this);
			int childCount = (genericBinding as global::UnityEngine.GameObject).transform.childCount;
			global::System.Collections.Generic.List<global::Sekai.Core.CharacterModel> list = new global::System.Collections.Generic.List<global::Sekai.Core.CharacterModel>();
			global::System.Collections.Generic.List<global::Sekai.Core.MusicItemModel> list2 = new global::System.Collections.Generic.List<global::Sekai.Core.MusicItemModel>();
			if (childCount >= 1)
			{
				int num = 0;
				while (true)
				{
					global::UnityEngine.Transform child = ((global::UnityEngine.GameObject)genericBinding).transform.GetChild(num);
					if (child != null)
					{
						global::Sekai.Core.MusicItemModel component2;
						if (child.TryGetComponent<global::Sekai.Core.CharacterModel>(out var component))
						{
							list.Add(component);
						}
						else if (child.TryGetComponent<global::Sekai.Core.MusicItemModel>(out component2))
						{
							list2.Add(component2);
						}
					}
					if (childCount == num + 1)
					{
						break;
					}
					num++;
				}
			}
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterReflectionColorBlendMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterReflectionColorBlendMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Initialize(state, list, list2);
			return scriptPlayable;
		}

		private void OnValidate()
		{
			_needUpdateTrackName = true;
		}

		protected override void OnBeforeTrackSerialize()
		{
			base.OnBeforeTrackSerialize();
			if (_needUpdateTrackName)
			{
				name = "ReflectionColorBlend";
				_needUpdateTrackName = false;
			}
		}
	}
}
