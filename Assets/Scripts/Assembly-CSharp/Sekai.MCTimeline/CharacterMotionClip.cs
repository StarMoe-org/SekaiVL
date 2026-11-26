using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	public class CharacterMotionClip : MCTimelineCharacterBaseClip
	{
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Timeline.TimelineClip Clip;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.PerformerModel Character;

		public double Duration
		{
			get
			{
				return Clip.duration;
			}
			set
			{
				Clip.duration = value;
			}
		}

		public new global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterMotionBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterMotionBehaviour>.Create(graph);
			CharacterMotionBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.Character = Character;
			behaviour.MotionKey = motionKey;
			behaviour.FacialKey = facialKey;
			behaviour.Offset = Offset;
			return scriptPlayable;
		}
	}
}
