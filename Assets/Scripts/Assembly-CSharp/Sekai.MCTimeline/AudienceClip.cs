using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class AudienceClip : MCTimelineBaseClip
	{
		[global::UnityEngine.SerializeField]
		private int motionId;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.AvatarManager AvatarManager;

		public int MotionId
		{
			get
			{
				return motionId;
			}
			set
			{
				motionId = value;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.AudienceBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.AudienceBehaviour>.Create(graph);
			AudienceBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.AvatarManager = AvatarManager;
			behaviour.MotionId = motionId;
			return scriptPlayable;
		}
	}
}
