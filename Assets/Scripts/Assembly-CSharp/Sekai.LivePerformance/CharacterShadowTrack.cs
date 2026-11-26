using System.Linq;
using Sekai.Core;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.2f, 0.2f, 0.8f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterShadowClip))]
	public class CharacterShadowTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private bool needUpdateTrackName = true;

		[global::UnityEngine.SerializeField]
		[CustomLabel("足の高さで透明度を調整する")]
		private bool isAdjustShadowAlpha;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.CharacterShadowMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.CharacterShadowMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Object genericBinding = component.GetGenericBinding(this);
			scriptPlayable.GetBehaviour().Setup((genericBinding is null) ? null : (genericBinding as global::Sekai.Core.CharacterShadowController), component, isAdjustShadowAlpha, array);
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
				(int, int) tuple = this.FindIndex();
				if ((uint)tuple.Item2 >> 31 << 31 == 0)
				{
					name = "CharacterShadow" + (int)tuple.Item2;
					needUpdateTrackName = false;
				}
			}
		}
	}
}
