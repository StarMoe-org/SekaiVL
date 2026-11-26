using System.Linq;
using Sekai.Core;
using Sekai.Core.Setup3DUtility;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 0.2f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(MusicItemOpacityClip))]
	public class MusicItemOpacityTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.SerializeField]
		private bool _isInsertCharacter;

		private bool needUpdateTrackName = true;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.MusicItemOpacityMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.MusicItemOpacityMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Object genericBinding = component.GetGenericBinding(this);
			scriptPlayable.GetBehaviour().Setup((genericBinding is null) ? null : (genericBinding as global::Sekai.Core.MusicItemModel), component, array);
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
				name = (((uint)tuple.Item2 >> 31 << 31 != 0) ? "MusicItem0_0_Opacity" : global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetMusicItemOpacityTrackName(tuple.Item2, 0, _isInsertCharacter));
				needUpdateTrackName = false;
			}
		}
	}
}
