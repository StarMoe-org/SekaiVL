using System;
using DG.Tweening;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class CharacterMoveBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::Sekai.Core.VirtualLive.PerformerModel Character { get; set; }

		public float RotationY { get; set; }

		public string MoveKey { get; set; }

		public string MotionKey { get; set; }

		public string FacialKey { get; set; }

		public global::UnityEngine.Vector3 Position { get; set; }

		public CharacterMoveClip.Speed Speed { get; set; }

		public float Offset { get; set; }

		public bool IsKeepRotate { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			MoveCharacter();
		}

		public void MoveCharacter()
		{
			float rotateSpeed = 0.3f;
			Character.Rotation(startTime: Offset, position: Position, duration: 0.3f);
			global::UnityEngine.Vector3 position = Character.transform.position;
			float x = Position.x;
			float y = Position.y;
			float z = Position.z;
			CharacterMoveClip.Speed speed = Speed;
			float num = ((speed != CharacterMoveClip.Speed.Low) ? ((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y))) * ((speed != CharacterMoveClip.Speed.High) ? 0.75f : 0.5f)) : ((float)global::System.Math.Sqrt((position.z - z) * (position.z - z) + ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y)))));
			Character.ChangeMotion(startTime: Offset, fade: rotateSpeed, motionName: MoveKey);
			Character.Move(startTime: Offset, position: Position, duration: num);
			float num2 = rotateSpeed;
			float num3 = Offset;
			float delay = num - num2 - num3;
			global::DG.Tweening.DOVirtual.DelayedCall(num - num2 - num3, () =>
			{
				CharacterMoveBehaviour characterMoveBehaviour = this;
				if (!characterMoveBehaviour.IsKeepRotate)
				{
					global::Sekai.Core.VirtualLive.PerformerModel performerModel = characterMoveBehaviour.Character;
					float duration = rotateSpeed;
					float num4 = delay;
					float rotationY = characterMoveBehaviour.RotationY;
					float num5 = -num4;
					float num6 = 0f;
					float num7 = num5;
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					performerModel.Rotation(rotationY, duration, (num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 & num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 > num6)) ? num6 : num7))))));
					characterMoveBehaviour = this;
				}
				global::Sekai.Core.VirtualLive.PerformerModel performerModel2 = characterMoveBehaviour.Character;
				float fade = rotateSpeed;
				float num10 = delay;
				string motionName = characterMoveBehaviour.MotionKey;
				float num11 = -num10;
				float num12 = 0f;
				float num13 = num11;
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				performerModel2.ChangeMotion(motionName, fade, (num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 & num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 > num12)) ? num12 : num13))))));
				CharacterMoveBehaviour characterMoveBehaviour2 = this;
				global::Sekai.Core.VirtualLive.PerformerModel performerModel3 = characterMoveBehaviour2.Character;
				float fade2 = rotateSpeed;
				float num16 = delay;
				string motionName2 = characterMoveBehaviour2.FacialKey;
				float num17 = -num16;
				float num18 = 0f;
				float num19 = num17;
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				performerModel3.ChangeFacial(motionName2, fade2, (num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 & num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 > num18)) ? num18 : num19))))));
			});
		}
	}
}
