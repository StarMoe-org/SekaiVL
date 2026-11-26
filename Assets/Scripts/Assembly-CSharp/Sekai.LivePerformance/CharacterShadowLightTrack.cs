using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(global::Sekai.Timeline.Common.TransformClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.2f, 0.2f)]
	public class CharacterShadowLightTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private bool needUpdateTrackName = true;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.TransformMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.TransformMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Object genericBinding = component.GetGenericBinding(this);
			scriptPlayable.GetBehaviour().Setup((genericBinding is null) ? null : (genericBinding as global::UnityEngine.Transform), component, array);
			return scriptPlayable;
		}

		private void OnValidate()
		{
			needUpdateTrackName = true;
		}

		protected override void OnBeforeTrackSerialize()
		{
			base.OnBeforeTrackSerialize();
			if (needUpdateTrackName)
			{
				name = "SekaiGlobalCharacterShadowLight";
				needUpdateTrackName = false;
			}
		}
	}
}
