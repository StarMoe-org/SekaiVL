using System;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class CharacterLookAtBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::Sekai.Core.VirtualLive.PerformerModel Character { get; set; }

		public CharacterLookAtClip.TargetType TargetType { get; set; }

		public float SpeedRate { get; set; }

		public global::UnityEngine.Vector3 Position { get; set; }

		public global::UnityEngine.Vector2 Angle { get; set; }

		public global::Sekai.Core.VirtualLive.PerformerModel TargerCharacter { get; set; }

		public global::UnityEngine.GameObject Player { get; set; }

		public bool IsContinuousLookAt { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (IsContinuousLookAt)
			{
				Character.LookAt.EndLookAt();
			}
			CharacterLookAtClip.TargetType targetType = TargetType;
			if ((uint)targetType <= 3u)
			{
				switch (targetType)
				{
				case CharacterLookAtClip.TargetType.Player:
					Character.LookAt.StartLookAtByGameObject(new global::System.WeakReference<global::UnityEngine.GameObject>(Player), SpeedRate);
					break;
				case CharacterLookAtClip.TargetType.Character:
					Character.LookAt.StartLookAtByPerformer(speedLate: SpeedRate, performer: TargerCharacter);
					break;
				case CharacterLookAtClip.TargetType.Angle:
					Character.LookAt.StartLookAtByAngle((global::UnityEngine.Vector2)Angle, SpeedRate);
					break;
				default:
					Character.LookAt.StartLookAt((global::UnityEngine.Vector3)Position, SpeedRate);
					break;
				}
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (!IsContinuousLookAt)
			{
				Character.LookAt.EndLookAt();
			}
		}
	}
}
