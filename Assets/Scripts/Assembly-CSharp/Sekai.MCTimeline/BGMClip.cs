using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	public class BGMClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		[global::UnityEngine.SerializeField]
		private string bgmKey;

		[global::UnityEngine.SerializeField]
		private float fadeInTime;

		[global::UnityEngine.SerializeField]
		private float fadeOutTime;

		public string BGMKey
		{
			get
			{
				return bgmKey;
			}
			set
			{
				bgmKey = value;
			}
		}

		public float FadeInTime
		{
			get
			{
				return fadeInTime;
			}
			set
			{
				fadeInTime = value;
			}
		}

		public float FadeOutTime
		{
			get
			{
				return fadeOutTime;
			}
			set
			{
				fadeOutTime = value;
			}
		}

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Blending;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.BGMBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.BGMBehaviour>.Create(graph);
			BGMBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.BGMKey = bgmKey;
			float num = fadeInTime;
			float num2 = fadeOutTime;
			behaviour.FadeInTime = num;
			behaviour.FadeOutTime = num2;
			return scriptPlayable;
		}
	}
}
