using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class PenlightColorClip : MCTimelineBaseClip
	{
		[global::UnityEngine.SerializeField]
		[CustomLabel("ペンライトカラーID")]
		public int colorID = 1;

		[CustomLabel("ランダムUnitType")]
		[global::UnityEngine.SerializeField]
		public global::Sekai.UnitType unitType;

		[global::UnityEngine.SerializeField]
		[CustomLabel("色開始箇所(0.0 - 1.0)")]
		public float start;

		[CustomLabel("色終了箇所(0.0 - 1.0)")]
		[global::UnityEngine.SerializeField]
		public float end = 1f;

		[CustomLabel("アバターごとのゆらぎ")]
		[global::UnityEngine.SerializeField]
		public float noise = 1f;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.AvatarManager AvatarManager;

		public override double duration => 1.0;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.PenlightColorBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.PenlightColorBehaviour>.Create(graph);
			PenlightColorBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.AvatarManager = AvatarManager;
			float num = start;
			float num2 = end;
			behaviour.Start = num;
			behaviour.End = num2;
			behaviour.Noise = noise;
			int num3 = colorID;
			global::Sekai.UnitType unitType = this.unitType;
			behaviour.ColorID = num3;
			behaviour.UnitType = unitType;
			return scriptPlayable;
		}
	}
}
