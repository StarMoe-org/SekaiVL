using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterReflectionOffAllClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 0.2f)]
	public class CharacterReflectionOffAllTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private bool needUpdateTrackName = true;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.CharacterReflectionOffAllMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.CharacterReflectionOffAllMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Setup(array);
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
				name = "ReflectionOff_All";
				needUpdateTrackName = false;
			}
		}
	}
}
