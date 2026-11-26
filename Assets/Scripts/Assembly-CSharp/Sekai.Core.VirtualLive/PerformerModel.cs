using System;
using System.Collections.Generic;
using CP;
using CriWare;
using DG.Tweening;
using Sekai.Core.Model;
using Sekai.Ik;
using Sekai.VirtualLive;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class PerformerModel : global::UnityEngine.MonoBehaviour, PerformerMixin
	{
		public struct SetupDescription
		{
			public global::Sekai.Core.CharacterModel model;

			public UniqueControlFaceData uniqueControlFaceData;
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform modelRoot;

		private global::CP.PlayableAnimator playableAnimator;

		private global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData performerBundleBuildData;

		private string outMotionBundleName;

		private global::DG.Tweening.Tweener rotationTween;

		private global::DG.Tweening.Tweener moveTween;

		private global::DG.Tweening.Tweener[] weightTween = new global::DG.Tweening.Tweener[global::System.Enum.GetNames(typeof(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER)).Length];

		private global::DG.Tweening.Tweener alphaFadeTween;

		private global::Sekai.Core.Model.LipSyncExcludeShape lipSyncExcludeShape;

		private uint? playbackId;

		public global::System.Collections.Generic.List<global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerLookAt>> lookAtWatcherList = new global::System.Collections.Generic.List<global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerLookAt>>();

		public global::System.Action MotionCallback { get; set; }

		public global::Sekai.Core.CharacterModel Character { get; private set; }

		public global::Sekai.Core.Model.MotionController MotionController { get; private set; }

		public PerformerLookAt LookAt { get; private set; }

		public global::UnityEngine.GameObject HeadJoint { get; private set; }

		private void Awake()
		{
			performerBundleBuildData = global::UnityEngine.Resources.Load<global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData>("VirtualLive/Config/VirtualLivePerformerBundleBuildData");
		}

		public void SetUp(SetupDescription setupDesc)
		{
			setupDesc.model.transform.SetParent(modelRoot, worldPositionStays: false);
			global::Sekai.Core.Model.MotionController motionController = gameObject.GetComponent<global::Sekai.Core.Model.MotionController>();
			if (motionController is null)
			{
				motionController = gameObject.AddComponent<global::Sekai.Core.Model.MotionController>();
			}
			MotionController = motionController;
			bool isEyeMoveEnabled = VirtualLiveConfig.IsEyeMoveEnabled;
			global::UnityEngine.GameObject objCharacterModelTop = setupDesc.model.transform.gameObject;
			MotionController.Setup(new global::Sekai.Core.Model.MotionController.SetupDescription
			{
				isSetupBlinkAnimation = true,
				isAutoBlinkEnable = true,
				objCharacterModelTop = objCharacterModelTop,
				isSetupEyeMove = isEyeMoveEnabled
			});
			if (setupDesc.uniqueControlFaceData == null)
			{
				global::CP.LogUtility.LogError("uniqueControlFaceDataが無いです");
				return;
			}
			MotionController.SetBlinkDisableFaceList(setupDesc.uniqueControlFaceData.GetAnimationNameBlinkDisableFaceList());
			MotionController.BlinkFacialControllSettingList = setupDesc.uniqueControlFaceData.GetAnimationNameBlinkFacialControllDict();
			MotionController.eyeMoveParam.FacialSettingList = setupDesc.uniqueControlFaceData.GetAnimationNameEyeMoveFacialControllDict();
			MotionController.SetEyeballControlFaceList(setupDesc.uniqueControlFaceData.EyeballControlFaceList);
			global::UnityEngine.AvatarMask mask = global::UnityEngine.Resources.Load<global::UnityEngine.AvatarMask>("VirtualLive/AvatarMask/performer_foot_mask");
			MotionController.SetLayerMask(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, mask);
			MotionController.SetLayerWeight(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, 0f);
			Character = setupDesc.model;
			lipSyncExcludeShape = global::UnityEngine.Resources.Load<global::Sekai.Core.Model.LipSyncExcludeShape>("Core/Common/Character/LipSyncExclude").CreateInstance();
			lipSyncExcludeShape.SetupShapeMap(setupDesc.model.FaceRenderer);
			MotionController.OnUpdateLipSync = lipSyncExcludeShape.UpdateExclude;
			LookAt = base.transform.gameObject.AddComponent<PerformerLookAt>();
			global::Sekai.Ik.LookAtCore component = setupDesc.model.gameObject.GetComponent<global::Sekai.Ik.LookAtCore>();
			global::Sekai.Core.Model.MotionController motionController2 = MotionController;
			LookAt.Setup(new PerformerLookAt.SetupDescription
			{
				lookAtCore = component,
				motionController = motionController2
			});
			if (VirtualLiveConfig.IsEyeMoveEnabled)
			{
				component.SetupEyeMove(MotionController);
				component.EyeMoveEnabled = true;
			}
			global::UnityEngine.Transform transform = setupDesc.model.transform.Find("Body");
			if (!transform)
			{
				return;
			}
			global::UnityEngine.SkinnedMeshRenderer component2 = transform.GetComponent<global::UnityEngine.SkinnedMeshRenderer>();
			if ((bool)component2)
			{
				global::UnityEngine.Transform transform2 = global::System.Array.Find(component2.bones, (global::UnityEngine.Transform p) => p.name == "Head");
				HeadJoint = ((!(transform2 == null)) ? transform2.gameObject : null);
			}
		}

		public void SetCharacterParent(global::UnityEngine.Transform character)
		{
			character.SetParent(modelRoot, worldPositionStays: false);
		}

		public void SetupMotion(string motionName)
		{
			if (!string.IsNullOrEmpty(motionName))
			{
				string virtualLivePerformerMotionBundleName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName(motionName);
				MotionController.CreateMotion(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION, virtualLivePerformerMotionBundleName, "motion_in", isAddMixer: false);
				MotionController.CreateMotion(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION, virtualLivePerformerMotionBundleName, "motion_out", isAddMixer: false);
				MotionController.CreateMotion(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION, virtualLivePerformerMotionBundleName, "motion_loop", isAddMixer: false);
			}
		}

		public void SetupFacial(string motionName)
		{
			if (!string.IsNullOrEmpty(motionName))
			{
				string virtualLivePerformerFacialBundleName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerFacialBundleName(motionName);
				MotionController.CreateMotion(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.FACIAL, virtualLivePerformerFacialBundleName, motionName, isAddMixer: false);
			}
		}

		public void SetupFootMotion(string motionName)
		{
			if (!string.IsNullOrEmpty(motionName))
			{
				string virtualLivePerformerMotionBundleName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName(motionName);
				MotionController.CreateMotion(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, virtualLivePerformerMotionBundleName, "motion_in", isAddMixer: false);
				MotionController.CreateMotion(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, virtualLivePerformerMotionBundleName, "motion_out", isAddMixer: false);
				MotionController.CreateMotion(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, virtualLivePerformerMotionBundleName, "motion_loop", isAddMixer: false);
			}
		}

		public void ChangeMotion(string motionName, float fade = 0.5f, float startTime = 0f)
		{
			if (!string.IsNullOrEmpty(motionName))
			{
				string virtualLivePerformerMotionBundleName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName(motionName);
				bool flag = string.IsNullOrEmpty(outMotionBundleName);
				global::Sekai.Core.Model.MotionController motionController = MotionController;
				float startTime2;
				if (flag)
				{
					startTime2 = startTime;
				}
				else
				{
					string bundleName = outMotionBundleName;
					global::Sekai.Core.Model.MotionController motionController2 = motionController;
					float num = fade - startTime;
					float num2 = 0f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					global::Sekai.Core.Model.MotionController.ChangeMotionResult changeMotionResult = motionController2.ChangeMotion(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION, bundleName, "motion_out", (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3))))));
					motionController = MotionController;
					float num6 = fade - startTime;
					float num7 = 0f;
					float num8 = num6;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					startTime2 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 > num7)) ? num7 : num8)))))) * 0.2f + startTime;
				}
				global::Sekai.Core.Model.MotionController motionController3 = motionController;
				float num11 = fade - startTime;
				float num12 = 0f;
				float num13 = num11;
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				motionController3.ChangeMotion(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION, virtualLivePerformerMotionBundleName, "motion_in", "motion_loop", (num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 & num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 > num12)) ? num12 : num13))))), startTime2);
				outMotionBundleName = virtualLivePerformerMotionBundleName;
			}
		}

		public void ChangeFootMotion(string motionName, float fade = 0.5f, float startTime = 0f)
		{
			if (!string.IsNullOrEmpty(motionName))
			{
				string virtualLivePerformerMotionBundleName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerMotionBundleName(motionName);
				global::Sekai.Core.Model.MotionController motionController = MotionController;
				float num = fade - startTime;
				float num2 = 0f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				motionController.ChangeMotion(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, virtualLivePerformerMotionBundleName, "motion_in", "motion_loop", (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3))))), startTime);
			}
		}

		public void SetLayerWeight(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER layer, float weight, float duration = 0f, float startTime = 0f)
		{
			global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER layer2 = layer;
			weightTween[(int)layer]?.Kill(complete: true);
			float layerWeight = MotionController.GetLayerWeight(layer2);
			global::DG.Tweening.Tweener[] array = weightTween;
			global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER pLAYABLE_LAYER = layer2;
			global::DG.Tweening.Tweener tweener = global::DG.Tweening.DOVirtual.Float(layerWeight, weight, duration, (float value) =>
			{
				MotionController?.SetLayerWeight(layer2, value);
			});
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (tweener != null)
			{
				object obj = tweener;
				if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array[(int)pLAYABLE_LAYER] = tweener;
			weightTween[(int)layer2].Goto(startTime, andPlay: true);
		}

		public void SetSpeed(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER layer, float speed)
		{
			MotionController.SetSpeed(layer, speed);
		}

		public void ChangeFacial(string motionName, float fade = 0.5f, float startTime = 0f)
		{
			if (!string.IsNullOrEmpty(motionName))
			{
				string virtualLivePerformerFacialBundleName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerFacialBundleName(motionName);
				MotionController.ChangeMotion(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.FACIAL, virtualLivePerformerFacialBundleName, motionName, fade, startTime);
			}
		}

		public void PlayVoice(string cueName, float startTime)
		{
			if (((uint?)playbackId).HasValue)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Stop(playbackId.Value, requireCallBack: false);
			}
			if (!((float)global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCueLength(cueName) / 1000f <= startTime))
			{
				uint value = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoiceForVirtualLive(cueName, startTime, (global::CriWare.CriAtomExOutputAnalyzer analyzer) =>
				{
					MotionController?.SetLipSync(analyzer);
				}, OnFinishVoice);
				uint? num = null;
				playbackId = value;
			}
		}

		public bool IsPlayingVoice()
		{
			return ((uint?)playbackId).HasValue;
		}

		private void OnFinishVoice()
		{
			MotionController?.SetLipSync(null);
			playbackId = null;
		}

		public void SetPosition(global::UnityEngine.Vector3 position)
		{
			transform.position = position;
		}

		public void Rotation(float rotationY, float duration = 0f, float startTime = 0f)
		{
			rotationTween?.Kill(complete: true);
			global::UnityEngine.Transform target = transform;
			float x = global::UnityEngine.Vector3.up.x;
			float y = global::UnityEngine.Vector3.up.y;
			float z = global::UnityEngine.Vector3.up.z;
			rotationTween = target.DOLocalRotate(new global::UnityEngine.Vector3
			{
				x = x * rotationY,
				y = y * rotationY,
				z = z * rotationY
			}, duration).SetEase(global::DG.Tweening.Ease.InOutQuad);
			rotationTween.Goto(startTime, andPlay: true);
		}

		private float MoveTween(float time, float duration, float fadeTime = 0.1f)
		{
			if (time >= duration)
			{
				return 1f;
			}
			if (time <= 0f)
			{
				return 0f;
			}
			if (!(time / duration <= ((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration))
			{
				if (!(time / duration <= 1f - ((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration))
				{
					return 1f / (1f - ((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration) * (1f - ((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration + (1f - (((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration + ((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration))) * 0.5f + 0f + (time / duration - (1f - ((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration)) * (1f / (1f - ((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration) + 1f / (1f - ((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration) - (time / duration - (1f - ((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration)) * (1f / (1f - ((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration) / (((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration))) * 0.5f;
				}
				return (time / duration + (time / duration - ((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration)) * (1f / (1f - ((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration)) * 0.5f + 0f;
			}
			return time / duration * (time / duration * (1f / (1f - ((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration) / (((fadeTime < 0f) ? 0f : ((!(duration * 0.5f < fadeTime)) ? fadeTime : (duration * 0.5f))) / duration))) * 0.5f + 0f;
		}

		public void PlayAlphaTween(float from, float to, float fadeTime, global::System.Action onFinished = null)
		{
			alphaFadeTween?.Kill();
			Character.UpdateDitherAlpha(from);
			alphaFadeTween = global::DG.Tweening.DOVirtual.Float(from, to, fadeTime, (float x) =>
			{
				Character.UpdateDitherAlpha(x);
			}).OnComplete(() =>
			{
				onFinished?.Invoke();
			});
		}

		public void Rotation(global::UnityEngine.Vector3 position, float duration = 0f, float startTime = 0f)
		{
			global::UnityEngine.Vector3 position2 = transform.position;
			Rotation(global::UnityEngine.Vector3.SignedAngle(global::UnityEngine.Vector3.forward, axis: global::UnityEngine.Vector3.up, to: new global::UnityEngine.Vector3
			{
				x = position.x - position2.x,
				y = position.y - position2.y,
				z = position.z - position2.z
			}), duration, startTime);
		}

		public void Move(global::UnityEngine.Vector3 position, float duration, float startTime = 0f)
		{
			moveTween?.Kill(complete: true);
			global::UnityEngine.Vector3 startPosition = transform.position;
			global::UnityEngine.Vector3 targetPosition = position;
			float num = duration;
			moveTween = global::DG.Tweening.DOVirtual.Float(0f, num, num, (float time) =>
			{
				PerformerModel performerModel = this;
				float num2 = performerModel.MoveTween(time, duration, 0.1f);
				global::UnityEngine.Transform transform = performerModel.transform;
				if (transform is null)
				{
					throw new global::System.NullReferenceException();
				}
				float x = startPosition.x;
				float y = startPosition.y;
				float z = startPosition.z;
				float z2 = targetPosition.z;
				float x2 = targetPosition.x;
				float y2 = targetPosition.y;
				global::UnityEngine.Vector3 position2 = default;
				float num3 = x2 - x;
				float num8;
				if (!(num2 < 0f))
				{
					float num4 = 1f;
					float num5 = num2;
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
				}
				else
				{
					num8 = 0f;
				}
				position2.x = x + num3 * num8;
				float num9 = y2 - y;
				float num14;
				if (!(num2 < 0f))
				{
					float num10 = 1f;
					float num11 = num2;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
				else
				{
					num14 = 0f;
				}
				position2.y = y + num9 * num14;
				float num19;
				if (!(num2 < 0f))
				{
					float num15 = 1f;
					float num16 = num2;
					uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
					num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
				}
				else
				{
					num19 = 0f;
				}
				position2.z = z + num19 * (z2 - z);
				transform.position = position2;
			}).SetEase(global::DG.Tweening.Ease.Linear);
			moveTween.Goto(startTime, andPlay: true);
		}

		public void ResetSpringBone()
		{
			Character.CalmDownSpringBone();
		}

		private void OnDestroy()
		{
			rotationTween?.Kill();
			moveTween?.Kill();
			alphaFadeTween?.Kill();
			global::DG.Tweening.Tweener[] array = weightTween;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				array[(nint)num]?.Kill();
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		public void OnUnspawn(float addTime)
		{
			global::UnityEngine.Vector3 pos = HeadJoint.transform.position;
			foreach (global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerLookAt> lookAtWatcher in lookAtWatcherList)
			{
				if (lookAtWatcher.TryGetTarget(out var target) && (bool)target)
				{
					target.StartLookAtByUnspawn(in pos, addTime);
				}
			}
			global::System.Collections.Generic.List<global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerLookAt>> list = lookAtWatcherList;
			int count = list.Count;
			list.Clear();
		}

		public void AddLookAtWatcher(global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerLookAt> peformer)
		{
			lookAtWatcherList.Add(peformer);
		}

		public void RemoveLookAtWatcher(global::System.WeakReference<global::Sekai.Core.VirtualLive.PerformerLookAt> peformer)
		{
			lookAtWatcherList.Remove(peformer);
		}

		public void StopVoice()
		{
			if (((uint?)playbackId).HasValue)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Stop(playbackId.Value, requireCallBack: false);
			}
		}
	}
}
