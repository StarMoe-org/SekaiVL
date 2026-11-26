using NaughtyAttributes;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	public class GlobalSpotLightClip : MCTimelineBaseClip
	{
		[global::NaughtyAttributes.LabelAttribute("中心座標")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 centerPosition;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("Fade開始半径")]
		private float fadeStartRadius;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("Fade終わり半径")]
		private float fadeEndRadius;

		[global::UnityEngine.HideInInspector]
		public float Duration;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.IStageManager StageManager;

		public new global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public global::UnityEngine.Vector3 CenterPosition => centerPosition;

		public float FadeStartRadius => fadeStartRadius;

		public float FadeEndRadius => fadeEndRadius;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.GlobalSpotLightBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.GlobalSpotLightBehaviour>.Create(graph);
			GlobalSpotLightBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.CenterPosition = centerPosition;
			float num = fadeStartRadius;
			float num2 = fadeEndRadius;
			behaviour.FadeStartRadius = num;
			behaviour.FadeEndRadius = num2;
			behaviour.Duration = Duration;
			behaviour.StageManager = StageManager;
			behaviour.Offset = Offset;
			return scriptPlayable;
		}
	}
}
