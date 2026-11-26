using NaughtyAttributes;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class FadeClip : MCTimelineBaseClip
	{
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("フェードカラー")]
		private global::UnityEngine.Color color;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("フェード時間")]
		private new float duration;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.BaseFrontView FrontView;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.FadeBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.FadeBehaviour>.Create(graph);
			FadeBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.Color = color;
			behaviour.Duration = duration;
			behaviour.FrontView = FrontView;
			behaviour.Offset = Offset;
			return scriptPlayable;
		}
	}
}
