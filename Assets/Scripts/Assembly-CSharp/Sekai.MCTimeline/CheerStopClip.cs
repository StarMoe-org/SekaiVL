using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	public class CheerStopClip : MCTimelineBaseClip
	{
		[global::UnityEngine.SerializeField]
		private string aisacKey;

		[global::UnityEngine.HideInInspector]
		public new float duration;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.AvatarManager AvatarManager;

		public new global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public string AisacKey
		{
			get
			{
				return aisacKey;
			}
			set
			{
				aisacKey = value;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CheerStopBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CheerStopBehaviour>.Create(graph);
			CheerStopBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.AisacKey = aisacKey;
			behaviour.AvatarManager = AvatarManager;
			behaviour.Duration = duration - Offset;
			return scriptPlayable;
		}
	}
}
