using Sekai.Core.VirtualLive;
using Sekai.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	public class CharacterRotateClip : MCTimelineBaseClip
	{
		public enum Speed
		{
			Low,
			Middle,
			High,
			Extreme
		}

		[global::UnityEngine.SerializeField]
		private Speed speed;

		[global::UnityEngine.SerializeField]
		private string direction;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 directionPos;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.PerformerModel Character;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData BuiledData;

		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Timeline.TimelineClip Clip;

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

		public Speed SpeedType
		{
			get
			{
				return speed;
			}
			set
			{
				speed = value;
			}
		}

		public string Direction
		{
			get
			{
				return direction;
			}
			set
			{
				direction = value;
			}
		}

		public global::UnityEngine.Vector3 DirectionPos
		{
			get
			{
				return directionPos;
			}
			set
			{
				directionPos = value;
			}
		}

		public new global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterRotateBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterRotateBehaviour>.Create(graph);
			CharacterRotateBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.Character = Character;
			behaviour.Direction = direction;
			behaviour.DirectionPos = directionPos;
			behaviour.Duration = speed switch
			{
				Speed.Low => 0.8f, 
				Speed.High => 0.4f, 
				_ => 0.6f, 
			};
			behaviour.Offset = Offset;
			behaviour.BuiledData = BuiledData;
			return scriptPlayable;
		}

		private float GetRotationDuration()
		{
			Speed speed = this.speed;
			if (speed != Speed.Low)
			{
				return (speed == Speed.High) ? 0.4f : 0.6f;
			}
			return 0.8f;
		}
	}
}
