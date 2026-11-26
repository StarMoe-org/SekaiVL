using System.Linq;
using Sekai.Core;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 0.2f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterReflectionOffClip))]
	public class CharacterReflectionOffTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private bool needUpdateTrackName = true;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.CharacterReflectionOffMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.CharacterReflectionOffMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Object genericBinding = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>().GetGenericBinding(this);
			scriptPlayable.GetBehaviour().Setup((genericBinding is null) ? null : (genericBinding as global::Sekai.Core.CharacterModel), array);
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
				name = $"Character{this.FindIndex().indexOnTargetTracks:0}_ReflectionOff";
				needUpdateTrackName = false;
			}
		}
	}
}
