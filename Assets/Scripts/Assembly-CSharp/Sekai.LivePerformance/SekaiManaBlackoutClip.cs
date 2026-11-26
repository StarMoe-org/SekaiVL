using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class SekaiManaBlackoutClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("暗転の強度 (0: 暗転なし, 1: 完全に黒)")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float blackoutIntensity = 1f;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Blending;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.SekaiManaBlackoutBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.SekaiManaBlackoutBehaviour>.Create(graph);
			scriptPlayable.GetBehaviour().blackoutIntensity = blackoutIntensity;
			return scriptPlayable;
		}
	}
}
