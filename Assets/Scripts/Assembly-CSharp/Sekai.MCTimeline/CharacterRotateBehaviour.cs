using System;
using DG.Tweening;
using Sekai.Core.Model;
using Sekai.Core.VirtualLive;
using Sekai.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class CharacterRotateBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::Sekai.Core.VirtualLive.PerformerModel Character { get; set; }

		public string Direction { get; set; }

		public global::UnityEngine.Vector3 DirectionPos { get; set; }

		public float Duration { get; set; }

		public float Offset { get; set; }

		public global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData BuiledData { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			RotateCharacter();
		}

		public void RotateCharacter()
		{
			float num = global::Sekai.Core.VirtualLive.MCTimelineUtil.GetRotation(Direction, DirectionPos, Character.transform.position, BuiledData);
			float num2 = Duration;
			float fadeTime = num2 * 0.3f;
			Character.Rotation(num, num2, Offset);
			Character.SetLayerWeight(startTime: Offset, layer: global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, weight: 1f, duration: fadeTime);
			Character.SetSpeed(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, 1f / Duration);
			global::Sekai.Core.VirtualLive.PerformerModel performerModel = Character;
			performerModel.ChangeFootMotion(GetRotationKey(performerModel.transform.eulerAngles.y, num), 0f, Offset);
			float num3 = fadeTime;
			float num4 = Duration;
			float num5 = Offset;
			float delay = num4 - num3 - num5;
			global::DG.Tweening.Tween tween = global::DG.Tweening.DOVirtual.DelayedCall(num4 - num3 - num5, () =>
			{
				global::Sekai.Core.VirtualLive.PerformerModel performerModel2 = Character;
				if (performerModel2 is not null)
				{
					float duration = fadeTime;
					float num6 = delay;
					float num7 = -num6;
					float num8 = 0f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					performerModel2.SetLayerWeight(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, 0f, duration, (num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9))))));
				}
			});
			global::DG.Tweening.DOVirtual.DelayedCall(Duration - Offset, () =>
			{
				Character?.SetSpeed(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, 1f);
			});
		}

		private string GetRotationKey(float start, float end)
		{
			float num = global::UnityEngine.Vector3.SignedAngle(global::UnityEngine.Quaternion.Euler(0f, start, 0f) * global::UnityEngine.Vector3.forward, global::UnityEngine.Quaternion.Euler(0f, end, 0f) * global::UnityEngine.Vector3.forward, global::UnityEngine.Vector3.up);
			return (num < 0f) ? ((!(global::System.Math.Abs(num) > 90f)) ? "w_lookleft_01" : "w_lookleft_02") : ((!(global::System.Math.Abs(num) > 90f)) ? "w_lookright_01" : "w_lookright_02");
		}
	}
}
