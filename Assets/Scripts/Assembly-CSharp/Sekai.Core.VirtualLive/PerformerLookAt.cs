using System;
using System.Collections.Generic;
using Sekai.Core.Model;
using Sekai.Ik;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class PerformerLookAt : global::UnityEngine.MonoBehaviour
	{
		public struct SetupDescription
		{
			public global::Sekai.Ik.LookAtCore lookAtCore;

			public global::Sekai.Core.Model.MotionController motionController;
		}

		public struct LookAtDescription
		{
			public bool isEnable;

			public bool isLookStop;

			public bool isApplied;

			public global::Sekai.Ik.LookAtCore.LOOK_TARGET_TYPE targetType;

			public global::UnityEngine.Vector3 targetPos;

			public global::UnityEngine.Vector2 targetAngle;

			public global::System.WeakReference<global::UnityEngine.GameObject> targetGameObject;

			public float speedLate;

			public float addTime;

			public bool isForceContinue;

			public bool isDisabled;
		}

		public enum LOOK_AT_DISABLE_BIT_FLAG
		{
			MOTION = 1
		}

		public static readonly global::System.Collections.Generic.List<string> lookAtDisableFaceList = new global::System.Collections.Generic.List<string>
		{
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_normal_greeting_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_normal_shout_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_normal_thanks_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_normal_warmup_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_normal_watch_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_cool_jump_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_cool_sad_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_cool_shakehead_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_cool_shy_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_cool_turn_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_cute_mojimoji_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_cute_sad_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_cute_shakehead_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_cute_shy_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_cute_shy_02"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_cute_turn_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_happy_cloth_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_happy_sad_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_happy_sad_02"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_happy_shakehead_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_happy_sigh_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_happy_turn_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_happy_turnaround_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_happy_wandahoi_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_adult_sad_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_adult_shakehead_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_adult_shy_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_adult_worried_01"),
			global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName("w_pure_shakehead_01")
		};

		public static float LookDisableSpeedLate = 1.25f;

		public static float LookDisableResumeSpeedLate = 1.25f;

		private global::Sekai.Ik.LookAtCore lookAtCore;

		private global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerModel> lookTargetPefomer;

		private LookAtDescription lookAtRequest;

		public global::Sekai.Core.Model.MotionController motionController;

		private LOOK_AT_DISABLE_BIT_FLAG lookAtDisableBitFlag;

		private global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerLookAt> wrPerformerLookAt;

		public void Setup(in SetupDescription desc)
		{
			lookAtCore = desc.lookAtCore;
			motionController = desc.motionController;
			wrPerformerLookAt = new global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerLookAt>(this);
		}

		public void Update()
		{
			if (!lookAtRequest.isEnable)
			{
				return;
			}
			global::Sekai.Core.Model.MotionController motionController = this.motionController;
			bool flag = lookAtDisableFaceList.Contains(motionController.GetCurrentMotionBundleName(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION));
			LOOK_AT_DISABLE_BIT_FLAG lOOK_AT_DISABLE_BIT_FLAG = lookAtDisableBitFlag;
			lookAtDisableBitFlag = (LOOK_AT_DISABLE_BIT_FLAG)((byte)((flag ? 1 : 0) & 1) | ((uint)lOOK_AT_DISABLE_BIT_FLAG >> 1 << 1));
			if ((int)((byte)((flag ? 1 : 0) & 1) | ((uint)lOOK_AT_DISABLE_BIT_FLAG >> 1 << 1)) >= 1)
			{
				lookAtCore.EndLookAt(LookDisableSpeedLate);
				lookAtRequest.isDisabled = true;
				return;
			}
			float addTime = ((!lookAtRequest.isApplied) ? lookAtRequest.addTime : 0f);
			if (lookAtRequest.isLookStop)
			{
				lookAtCore.EndLookAt(lookAtRequest.speedLate, addTime);
				lookAtRequest.isDisabled = false;
			}
			else
			{
				bool flag2 = IsSameTarget(in lookAtRequest);
				float speedLate;
				if (flag2)
				{
					speedLate = (lookAtRequest.isDisabled ? LookDisableResumeSpeedLate : lookAtRequest.speedLate);
				}
				else
				{
					lookAtRequest.isDisabled = false;
					speedLate = lookAtRequest.speedLate;
				}
				bool isContinue;
				if (!lookAtRequest.isApplied)
				{
					if (!lookAtRequest.isForceContinue)
					{
						bool flag3 = lookAtCore.IsLooking();
						isContinue = flag2 && flag3;
					}
					else
					{
						isContinue = true;
					}
				}
				else
				{
					bool flag3 = lookAtCore.IsLooking();
					isContinue = flag2 && flag3;
				}
				switch (lookAtRequest.targetType)
				{
				case global::Sekai.Ik.LookAtCore.LOOK_TARGET_TYPE.POS:
					lookAtCore.StartLookAt(in lookAtRequest.targetPos, speedLate, isContinue, addTime);
					break;
				case global::Sekai.Ik.LookAtCore.LOOK_TARGET_TYPE.ANGLE:
					lookAtCore.StartLookAtByAngle(in lookAtRequest.targetAngle, speedLate, isContinue, addTime);
					break;
				case global::Sekai.Ik.LookAtCore.LOOK_TARGET_TYPE.GAME_OBJECT:
					lookAtCore.StartLookAtByGameObject(lookAtRequest.targetGameObject, speedLate, isContinue, addTime);
					break;
				}
			}
			if (lookAtRequest.isLookStop)
			{
				if (!lookAtCore.IsIdle())
				{
					lookAtRequest.isApplied = true;
					return;
				}
				lookAtRequest.isEnable = false;
				lookAtRequest.isApplied = true;
			}
			else
			{
				lookAtRequest.isApplied = true;
			}
		}

		public void StartLookAt(in global::UnityEngine.Vector3 pos, float speedLate = 1f, bool isForceContinue = false, float addTime = 0f)
		{
			lookAtRequest.targetType = global::Sekai.Ik.LookAtCore.LOOK_TARGET_TYPE.POS;
			lookAtRequest.isEnable = true;
			lookAtRequest.isLookStop = false;
			global::UnityEngine.Vector3 targetPos = pos;
			lookAtRequest.isApplied = false;
			lookAtRequest.isDisabled = false;
			lookAtRequest.isForceContinue = isForceContinue;
			lookAtRequest.targetPos = targetPos;
			lookAtRequest.speedLate = speedLate;
			lookAtRequest.addTime = addTime;
			RemoveWatcher();
		}

		public void StartLookAtByAngle(in global::UnityEngine.Vector2 angle, float speedLate = 1f, bool isForceContinue = false, float addTime = 0f)
		{
			lookAtRequest.isEnable = true;
			lookAtRequest.isLookStop = false;
			lookAtRequest.targetType = global::Sekai.Ik.LookAtCore.LOOK_TARGET_TYPE.ANGLE;
			global::UnityEngine.Vector2 targetAngle = angle;
			lookAtRequest.isApplied = false;
			lookAtRequest.isDisabled = false;
			lookAtRequest.isForceContinue = isForceContinue;
			lookAtRequest.targetAngle = targetAngle;
			lookAtRequest.speedLate = speedLate;
			lookAtRequest.addTime = addTime;
			RemoveWatcher();
		}

		public void StartLookAtByUnspawn(in global::UnityEngine.Vector3 pos, float addTime = 0f)
		{
			lookAtRequest.targetType = global::Sekai.Ik.LookAtCore.LOOK_TARGET_TYPE.POS;
			lookAtRequest.isEnable = true;
			lookAtRequest.isLookStop = false;
			global::Sekai.Ik.LookAtCore lookAtCore = this.lookAtCore;
			global::UnityEngine.Vector3 targetPos = pos;
			lookAtRequest.targetPos = targetPos;
			float lookSpeedLate = lookAtCore.LookSpeedLate;
			lookAtRequest.isApplied = false;
			lookAtRequest.isForceContinue = true;
			lookAtRequest.isDisabled = false;
			lookAtRequest.speedLate = lookSpeedLate;
			lookAtRequest.addTime = addTime;
		}

		public void StartLookAtByGameObject(global::System.WeakReference<global::UnityEngine.GameObject> gameObject, float speedLate = 1f, bool isForceContinue = false, float addTime = 0f)
		{
			lookAtRequest.isEnable = true;
			lookAtRequest.isLookStop = false;
			lookAtRequest.targetType = global::Sekai.Ik.LookAtCore.LOOK_TARGET_TYPE.GAME_OBJECT;
			lookAtRequest.targetGameObject = gameObject;
			lookAtRequest.isApplied = false;
			lookAtRequest.isDisabled = false;
			lookAtRequest.isForceContinue = isForceContinue;
			lookAtRequest.speedLate = speedLate;
			lookAtRequest.addTime = addTime;
			RemoveWatcher();
		}

		public void StartLookAtByPerformer(PerformerModel performer, float speedLate = 1f, bool isForceContinue = false, float addTime = 0f)
		{
			lookAtRequest.isEnable = true;
			lookAtRequest.isLookStop = false;
			lookAtRequest.targetType = global::Sekai.Ik.LookAtCore.LOOK_TARGET_TYPE.GAME_OBJECT;
			global::System.WeakReference<global::UnityEngine.GameObject> targetGameObject = new global::System.WeakReference<global::UnityEngine.GameObject>(performer.HeadJoint);
			lookAtRequest.targetGameObject = targetGameObject;
			lookAtRequest.isApplied = false;
			lookAtRequest.isDisabled = false;
			lookAtRequest.isForceContinue = isForceContinue;
			lookAtRequest.speedLate = speedLate;
			lookAtRequest.addTime = addTime;
			AddWatcher(performer);
		}

		public void EndLookAt(float speedLate = 1f, float addTime = 0f)
		{
			lookAtRequest.isApplied = false;
			lookAtRequest.isForceContinue = false;
			lookAtRequest.isDisabled = false;
			lookAtRequest.isEnable = true;
			lookAtRequest.isLookStop = true;
			lookAtRequest.speedLate = speedLate;
			lookAtRequest.addTime = addTime;
			RemoveWatcher();
		}

		public bool IsSameTarget(in LookAtDescription next)
		{
			global::Sekai.Ik.LookAtCore lookAtCore = this.lookAtCore;
			global::Sekai.Ik.LookAtCore.LOOK_TARGET_TYPE lookTargetType = lookAtCore.LookTargetType;
			if (lookTargetType == next.targetType)
			{
				if (lookTargetType != global::Sekai.Ik.LookAtCore.LOOK_TARGET_TYPE.POS)
				{
					if (lookTargetType != global::Sekai.Ik.LookAtCore.LOOK_TARGET_TYPE.ANGLE)
					{
						if (lookTargetType == global::Sekai.Ik.LookAtCore.LOOK_TARGET_TYPE.GAME_OBJECT)
						{
							global::System.WeakReference<global::UnityEngine.GameObject> lookTargetGameObject = lookAtCore.LookTargetGameObject;
							if (lookTargetGameObject != null && next.targetGameObject != null && lookTargetGameObject.TryGetTarget(out var target) && (bool)target && next.targetGameObject.TryGetTarget(out var target2) && (bool)target2 && target == target2)
							{
								return true;
							}
						}
					}
					else
					{
						global::UnityEngine.Vector2 lookTargetAngle = lookAtCore.LookTargetAngle;
						global::UnityEngine.Vector2 targetAngle = next.targetAngle;
						if ((lookTargetAngle.x - targetAngle.x) * (lookTargetAngle.x - targetAngle.x) + (lookTargetAngle.y - targetAngle.y) * (lookTargetAngle.y - targetAngle.y) < 9.9999994E-11f)
						{
							return true;
						}
					}
				}
				else
				{
					float x = lookAtCore.LookTargetPos.x;
					float y = lookAtCore.LookTargetPos.y;
					float z = lookAtCore.LookTargetPos.z;
					float x2 = next.targetPos.x;
					float y2 = next.targetPos.y;
					float z2 = next.targetPos.z;
					if ((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)) < 9.9999994E-11f)
					{
						return true;
					}
				}
			}
			return false;
		}

		private void ChangeLookAtDisableFlagImpl(LOOK_AT_DISABLE_BIT_FLAG type, bool flag)
		{
			LOOK_AT_DISABLE_BIT_FLAG lOOK_AT_DISABLE_BIT_FLAG = lookAtDisableBitFlag;
			lookAtDisableBitFlag = ((!flag) ? (lOOK_AT_DISABLE_BIT_FLAG & ~type) : (lOOK_AT_DISABLE_BIT_FLAG | type));
		}

		private void RemoveWatcher()
		{
			global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerModel> weakReference = lookTargetPefomer;
			if (weakReference == null)
			{
				return;
			}
			if (weakReference.TryGetTarget(out var target))
			{
				if (!target)
				{
					lookTargetPefomer = null;
					return;
				}
				global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerLookAt> peformer = wrPerformerLookAt;
				target.RemoveLookAtWatcher(peformer);
				lookTargetPefomer = null;
			}
			else
			{
				lookTargetPefomer = null;
			}
		}

		private void AddWatcher(PerformerModel newPerformer)
		{
			global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerModel> weakReference = lookTargetPefomer;
			if (weakReference != null && weakReference.TryGetTarget(out var target) && (bool)target)
			{
				if (target == newPerformer)
				{
					return;
				}
				global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerLookAt> peformer = wrPerformerLookAt;
				target.RemoveLookAtWatcher(peformer);
			}
			lookTargetPefomer = new global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerModel>(newPerformer);
			newPerformer.AddLookAtWatcher(wrPerformerLookAt);
		}
	}
}
