using System;
using System.Collections;
using Beebyte.Obfuscator;
using CP.Easing;
using DG.Tweening;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class VirtualLiveGyroController
	{
		public void OnSwitch() { }
		public void OnExit() { }
		public void Update() { }
		public void Recenter(bool isKeepRotationZ = false) { }
		public global::UnityEngine.Quaternion GetRotation() => global::UnityEngine.Quaternion.identity;
	}

	public class GyroCamera : IVirtualLiveCamera
	{
		private enum State
		{
			Update,
			LockOnStartInterpolation,
			LockOnUpdate,
			LockOnEndInterpolation
		}

		public enum LockOnEndType
		{
			Lost,
			CharacterTap,
			Button,
			ChangeTarget,
			LockOnObjectDisable
		}

		public class LockOnParam
		{
			public global::UnityEngine.Quaternion interpolationStartRotation = global::UnityEngine.Quaternion.identity;

			public global::Sekai.Core.ValueController interpolationValue = new global::Sekai.Core.ValueController();

			public global::UnityEngine.Quaternion lockOnRotation;

			public float interpolationStartlockOnZoomScale;

			public global::UnityEngine.Vector2 swipeAngleDeg;

			public global::UnityEngine.Vector3 nowTargetPosition;

			public float lockOnZoomScale;

			public float lockOnStartSwipeZoomRate;

			public LockOnParam()
			{
				global::UnityEngine.Quaternion identity = global::UnityEngine.Quaternion.identity;
				interpolationStartlockOnZoomScale = 1f;
				lockOnRotation = identity;
				global::UnityEngine.Vector2 zero = global::UnityEngine.Vector2.zero;
				lockOnZoomScale = 1f;
				swipeAngleDeg = zero;
			}
		}

		private State state;

		private LockOnParam lockOnParam = new LockOnParam();

		private LockOnModule LockOnModule;

		private global::UnityEngine.Transform lockOnObject;

		private VirtualLiveGyroController gyroController = new VirtualLiveGyroController();

		public static readonly float CameraNear = 8f;

		public static readonly float CameraFar = 60f;

		private global::UnityEngine.Vector3 angle;

		private VirtualLiveCameraManager manager;

		private global::UnityEngine.Camera camera;

		private global::UnityEngine.Transform followTarget;

		private global::UnityEngine.Vector3 deltaAngle = global::UnityEngine.Vector3.zero;

		private global::UnityEngine.Vector3 cameraTargetOffset = global::UnityEngine.Vector3.zero;

		private float? prevZoomRate;

		private global::UnityEngine.Quaternion fixedRotation = global::UnityEngine.Quaternion.identity;

		private global::UnityEngine.Vector3 offsetAngle;

		private global::DG.Tweening.Sequence shakeSeq;

		private global::Sekai.Core.ValueController zoomValueInterpolationController = new global::Sekai.Core.ValueController();

		private readonly global::UnityEngine.Vector3 defaultCenterAngle = new global::UnityEngine.Vector3
		{
			y = 180f
		};

		private global::UnityEngine.Vector3 virtualMessageDefaultPosition;

		private float virtualMessageDefaultZoomRate;

		private global::System.Collections.IEnumerator recenterCoroutine;

		public bool IsEnableEyeGuidance => lockOnObject != null;

		public VirtualLiveGyroController GyroController => gyroController;

		public float SwipeZoomRate { get; private set; }

		public float ZoomRate
		{
			get
			{
				if (camera == null)
				{
					return 0f;
				}
				float fieldOfView = camera.fieldOfView;
				float cameraNear = CameraNear;
				float cameraFar = CameraFar;
				float cameraFar2 = CameraFar;
				return (fieldOfView - cameraFar) / (cameraNear / LockOnCameraConfig.CameraZoomScaleMax - cameraFar2);
			}
		}

		public global::System.Action<float> OnUpdateZoom { get; set; }

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPinchScale(float value)
		{
			zoomValueInterpolationController.Clear();
			float num = SwipeZoomRate;
			float num7;
			if (!(num + value < 0f))
			{
				float num2 = num + value;
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
			else
			{
				num7 = 0f;
			}
			SwipeZoomRate = num7;
			UpdateCameraScale();
		}

		private void UpdateCameraScale()
		{
			global::UnityEngine.Camera camera = this.camera;
			float num = SwipeZoomRate;
			float cameraNear = CameraNear;
			float cameraFar = CameraFar;
			camera.fieldOfView = cameraFar - num * (cameraFar - cameraNear);
			global::UnityEngine.Camera camera2 = this.camera;
			camera2.fieldOfView /= lockOnParam.lockOnZoomScale;
			float zoomRate = ZoomRate;
			if (!((float?)prevZoomRate).HasValue || ((float?)prevZoomRate).GetValueOrDefault() != zoomRate || !((float?)prevZoomRate).HasValue)
			{
				OnUpdateZoom?.Invoke(zoomRate);
				float? num2 = null;
				prevZoomRate = zoomRate;
			}
		}

		private float GetStartInterpolationEndZoomLate()
		{
			global::Sekai.Core.ValueController valueController = zoomValueInterpolationController;
			float cameraNear = CameraNear;
			float cameraFar = CameraFar;
			float num = ((!valueController.IsValid()) ? SwipeZoomRate : zoomValueInterpolationController.EndValue);
			float cameraZoomScaleMax = LockOnCameraConfig.CameraZoomScaleMax;
			float cameraZoomScaleMax2 = LockOnCameraConfig.CameraZoomScaleMax;
			float cameraNear2 = CameraNear;
			float cameraFar2 = CameraFar;
			return ((cameraFar - (cameraFar - cameraNear) * num) / cameraZoomScaleMax - cameraFar2) / (cameraNear2 / cameraZoomScaleMax2 - cameraFar2);
		}

		public void SetupCamera(VirtualLiveCameraManager manager)
		{
			this.manager = manager;
		}

		public void Set(LockOnModule lockOnModule)
		{
			LockOnModule = lockOnModule;
			LockOnModule lockOnModule2 = LockOnModule;
			global::System.Delegate obj = global::System.Delegate.Combine(lockOnModule2.OnChangeTarget, new global::System.Action<global::Sekai.Core.VirtualLive.LockOnModule.ChangeTargetType, int, global::Sekai.UnitType>(OnChangeTarget));
			if (obj is not null)
			{
				if (!(obj is global::System.Action<global::Sekai.Core.VirtualLive.LockOnModule.ChangeTargetType, int, global::Sekai.UnitType> onChangeTarget))
				{
					throw new global::System.InvalidCastException();
				}
				lockOnModule2.OnChangeTarget = onChangeTarget;
				if (!(obj is global::System.Action<global::Sekai.Core.VirtualLive.LockOnModule.ChangeTargetType, int, global::Sekai.UnitType>))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				lockOnModule2.OnChangeTarget = null;
			}
			LockOnModule.OnSetSameTarget = OnSetSameTarget;
			LockOnModule.OnSetTarget = OnSetTarget;
			LockOnModule.OnLostTarget = OnLostTarget;
			LockOnModule.OnForceLockOnCenter = OnForceLockOnCenter;
		}

		public void OnSwitch()
		{
			gyroController.OnSwitch();
			camera = manager.Camera;
			camera.fieldOfView = CameraFar;
			float num = virtualMessageDefaultZoomRate;
			VirtualLiveCameraManager virtualLiveCameraManager = manager;
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			SwipeZoomRate = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3))))));
			followTarget = virtualLiveCameraManager.TargetTransform;
			Recenter();
			camera.transform.localRotation = gyroController.GetRotation();
		}

		public VirtualLiveCameraType GetCameraType()
		{
			return VirtualLiveCameraType.FirstPersonGyro;
		}

		public void OnExit()
		{
			gyroController.OnExit();
		}

		public void ResetCamera()
		{
			if (LockOnModule.IsLockOnMode())
			{
				if (!LockOnModule.ForceLockOnCenter())
				{
					Recenter();
				}
			}
			else
			{
				Recenter();
			}
		}

		public void InitVirtualMessageCamera(float offsetY, float zoomRate)
		{
			virtualMessageDefaultPosition = new global::UnityEngine.Vector3
			{
				y = offsetY
			};
			virtualMessageDefaultZoomRate = zoomRate;
		}

		private float GetMaxZoomRate()
		{
			if (!(virtualMessageDefaultZoomRate > 0f))
			{
				return 1f;
			}
			return VirtualMessageConfig.VirtualMessageCameraMaxZoomRate;
		}

		public void UpdateCamera()
		{
			if (this.camera == null || followTarget == null)
			{
				return;
			}
			gyroController.Update();
			this.camera.transform.position = followTarget.position;
			global::UnityEngine.Transform transform = this.camera.transform;
			global::UnityEngine.Vector3 position = transform.position;
			float x = virtualMessageDefaultPosition.x;
			float y = virtualMessageDefaultPosition.y;
			float z = virtualMessageDefaultPosition.z;
			transform.position = new global::UnityEngine.Vector3
			{
				x = position.x + x,
				y = position.y + y,
				z = position.z + z
			};
			if (zoomValueInterpolationController.IsValid())
			{
				zoomValueInterpolationController.Update();
				global::Sekai.Core.ValueController valueController = zoomValueInterpolationController;
				SwipeZoomRate = valueController.Value;
				if (!valueController.IsInterpolation())
				{
					zoomValueInterpolationController.Clear();
				}
			}
			State state = this.state;
			if ((uint)state <= 3u)
			{
				switch (state)
				{
				case State.LockOnEndInterpolation:
				{
					global::UnityEngine.Quaternion interpolationStartRotation2 = this.lockOnParam.interpolationStartRotation;
					global::UnityEngine.Quaternion b2 = CalcCameraRotation();
					this.lockOnParam.interpolationValue.Update();
					bool flag2 = this.lockOnParam.interpolationValue.IsInterpolation();
					LockOnParam lockOnParam2 = this.lockOnParam;
					global::Sekai.Core.ValueController interpolationValue2 = lockOnParam2.interpolationValue;
					if (flag2)
					{
						float interpolationStartlockOnZoomScale3 = lockOnParam2.interpolationStartlockOnZoomScale;
						float value2 = interpolationValue2.Value;
						lockOnParam2.lockOnZoomScale = interpolationStartlockOnZoomScale3 + value2 * (1f - interpolationStartlockOnZoomScale3);
						fixedRotation = global::UnityEngine.Quaternion.Slerp(interpolationStartRotation2, b2, value2);
					}
					else
					{
						interpolationValue2.Clear();
						this.lockOnParam.lockOnZoomScale = 1f;
						this.state = State.Update;
						fixedRotation = b2;
					}
					break;
				}
				case State.LockOnUpdate:
				{
					if (!CalcTargetPosition(out var pos2))
					{
						goto IL_091b;
					}
					global::UnityEngine.Vector3 position3 = this.camera.transform.position;
					global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.LookRotation(upwards: global::UnityEngine.Vector3.up, forward: new global::UnityEngine.Vector3
					{
						x = pos2.x - position3.x,
						y = pos2.y - position3.y,
						z = pos2.z - position3.z
					});
					this.lockOnParam.lockOnRotation = quaternion2;
					this.lockOnParam.nowTargetPosition = pos2;
					global::UnityEngine.Vector3 vector3 = quaternion2.eulerAngles;
					global::UnityEngine.Vector3 vector4 = vector3;
					global::UnityEngine.Vector3 gyroEulerAngles2 = GetGyroEulerAngles();
					LockOnParam lockOnParam3 = this.lockOnParam;
					float x2 = lockOnParam3.swipeAngleDeg.x;
					float y2 = lockOnParam3.swipeAngleDeg.y;
					fixedRotation = global::UnityEngine.Quaternion.Euler(gyroEulerAngles2.x + (vector4.x + x2), gyroEulerAngles2.y + (vector4.y + y2), gyroEulerAngles2.z);
					break;
				}
				case State.LockOnStartInterpolation:
				{
					if (!CalcTargetPosition(out var pos))
					{
						goto IL_091b;
					}
					this.lockOnParam.nowTargetPosition = pos;
					global::UnityEngine.Quaternion interpolationStartRotation = this.lockOnParam.interpolationStartRotation;
					if (!LockOnCameraConfig.IsEnableStartInterpolationGyroMove)
					{
						gyroController.Recenter(isKeepRotationZ: true);
					}
					global::UnityEngine.Vector3 position2 = this.camera.transform.position;
					global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.LookRotation(upwards: global::UnityEngine.Vector3.up, forward: new global::UnityEngine.Vector3
					{
						x = pos.x - position2.x,
						y = pos.y - position2.y,
						z = pos.z - position2.z
					}).eulerAngles;
					global::UnityEngine.Vector3 vector2 = vector;
					global::UnityEngine.Vector3 gyroEulerAngles = GetGyroEulerAngles();
					global::UnityEngine.Quaternion b = global::UnityEngine.Quaternion.Euler(vector2.x + gyroEulerAngles.x, vector2.y + gyroEulerAngles.y, gyroEulerAngles.z);
					this.lockOnParam.interpolationValue.Update();
					bool flag = this.lockOnParam.interpolationValue.IsInterpolation();
					global::Sekai.Core.ValueController interpolationValue = this.lockOnParam.interpolationValue;
					if (flag)
					{
						float value = interpolationValue.Value;
						global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Slerp(interpolationStartRotation, b, value);
						LockOnParam lockOnParam = this.lockOnParam;
						fixedRotation = quaternion;
						float interpolationStartlockOnZoomScale = lockOnParam.interpolationStartlockOnZoomScale;
						float interpolationStartlockOnZoomScale2 = this.lockOnParam.interpolationStartlockOnZoomScale;
						lockOnParam.lockOnZoomScale = interpolationStartlockOnZoomScale + value * (LockOnCameraConfig.CameraZoomScaleMax - interpolationStartlockOnZoomScale2);
					}
					else
					{
						interpolationValue.Clear();
						fixedRotation = b;
						this.lockOnParam.lockOnZoomScale = LockOnCameraConfig.CameraZoomScaleMax;
						this.state = State.LockOnUpdate;
					}
					break;
				}
				default:
					{
						fixedRotation = CalcCameraRotation();
						break;
					}
					IL_091b:
					EndLockOn(LockOnEndType.Lost);
					break;
				}
			}
			this.camera.transform.localRotation = fixedRotation;
			global::UnityEngine.Vector3 localEulerAngles = this.camera.transform.localEulerAngles;
			global::UnityEngine.Camera camera = this.camera;
			float x3 = offsetAngle.x;
			float y3 = offsetAngle.y;
			float z2 = offsetAngle.z;
			camera.transform.localEulerAngles = new global::UnityEngine.Vector3
			{
				x = localEulerAngles.x + x3,
				y = localEulerAngles.y + y3,
				z = localEulerAngles.z + z2
			};
			UpdateCameraScale();
			bool CalcTargetPosition(out global::UnityEngine.Vector3 reference)
			{
				global::UnityEngine.Vector3 vector5 = global::UnityEngine.Vector3.zero;
				float num;
				float num2;
				float num3;
				bool result;
				if (!IsEnableEyeGuidance)
				{
					if (!LockOnModule.GetTargetPosition(GetStartInterpolationEndZoomLate(), out var pos3))
					{
						num = global::UnityEngine.Vector3.zero.x;
						num2 = global::UnityEngine.Vector3.zero.y;
						num3 = global::UnityEngine.Vector3.zero.z;
						result = false;
						reference = new global::UnityEngine.Vector3
						{
							x = num,
							y = num2,
							z = num3
						};
						return result;
					}
					vector5 = pos3;
				}
				if (IsEnableEyeGuidance)
				{
					vector5 = lockOnObject.position;
				}
				float followBufferNear = LockOnCameraConfig.FollowBufferNear;
				float followBufferFar = LockOnCameraConfig.FollowBufferFar;
				float zoomRate = ZoomRate;
				float cameraDelayNear = LockOnCameraConfig.CameraDelayNear;
				float cameraDelayFar = LockOnCameraConfig.CameraDelayFar;
				float zoomRate2 = ZoomRate;
				float cameraDelayLimitDistanceNear = LockOnCameraConfig.CameraDelayLimitDistanceNear;
				float cameraDelayLimitDistanceFar = LockOnCameraConfig.CameraDelayLimitDistanceFar;
				float zoomRate3 = ZoomRate;
				LockOnParam lockOnParam4 = this.lockOnParam;
				num = lockOnParam4.nowTargetPosition.x;
				num2 = lockOnParam4.nowTargetPosition.y;
				num3 = lockOnParam4.nowTargetPosition.z;
				float num7;
				float num8;
				float num9;
				float num10;
				if (!((num - vector5.x) * (num - vector5.x) + (num2 - vector5.y) * (num2 - vector5.y) + (num3 - vector5.z) * (num3 - vector5.z) >= (cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3) * (cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3)))
				{
					float num4 = (num - vector5.x) * (num - vector5.x) + (num2 - vector5.y) * (num2 - vector5.y) + (num3 - vector5.z) * (num3 - vector5.z);
					float num5 = num - vector5.x;
					float num6 = num2 - vector5.y;
					num7 = num3 - vector5.z;
					num8 = num6;
					num9 = num5;
					num10 = num4;
				}
				else
				{
					float num13;
					float num14;
					float num15;
					if ((float)global::System.Math.Sqrt((num - vector5.x) * (num - vector5.x) + (num2 - vector5.y) * (num2 - vector5.y) + (num3 - vector5.z) * (num3 - vector5.z)) > 1E-05f)
					{
						float num11 = (num - vector5.x) / (float)global::System.Math.Sqrt((num - vector5.x) * (num - vector5.x) + (num2 - vector5.y) * (num2 - vector5.y) + (num3 - vector5.z) * (num3 - vector5.z));
						float num12 = (num2 - vector5.y) / (float)global::System.Math.Sqrt((num - vector5.x) * (num - vector5.x) + (num2 - vector5.y) * (num2 - vector5.y) + (num3 - vector5.z) * (num3 - vector5.z));
						num13 = (num3 - vector5.z) / (float)global::System.Math.Sqrt((num - vector5.x) * (num - vector5.x) + (num2 - vector5.y) * (num2 - vector5.y) + (num3 - vector5.z) * (num3 - vector5.z));
						num14 = num12;
						num15 = num11;
					}
					else
					{
						num15 = global::UnityEngine.Vector3.zero.x;
						num14 = global::UnityEngine.Vector3.zero.y;
						num13 = global::UnityEngine.Vector3.zero.z;
					}
					float num16 = (num15 * (cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3) + vector5.x - vector5.x) * (num15 * (cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3) + vector5.x - vector5.x) + (num14 * (cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3) + vector5.y - vector5.y) * (num14 * (cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3) + vector5.y - vector5.y) + ((cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3) * num13 + vector5.z - vector5.z) * ((cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3) * num13 + vector5.z - vector5.z);
					float num17 = num15 * (cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3) + vector5.x;
					float num18 = num14 * (cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3) + vector5.y;
					float num19 = (cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3) * num13 + vector5.z;
					float num20 = num15 * (cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3) + vector5.x - vector5.x;
					float num21 = num14 * (cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3) + vector5.y - vector5.y;
					num7 = (cameraDelayLimitDistanceNear + (cameraDelayLimitDistanceFar - cameraDelayLimitDistanceNear) * zoomRate3) * num13 + vector5.z - vector5.z;
					num8 = num21;
					num9 = num20;
					num3 = num19;
					num2 = num18;
					num = num17;
					num10 = num16;
				}
				if (num10 >= (followBufferNear + (followBufferFar - followBufferNear) * zoomRate) * (followBufferNear + (followBufferFar - followBufferNear) * zoomRate))
				{
					float num24;
					float num25;
					float num26;
					if ((float)global::System.Math.Sqrt(num10) > 1E-05f)
					{
						float num22 = num9 / (float)global::System.Math.Sqrt(num10);
						float num23 = num8 / (float)global::System.Math.Sqrt(num10);
						num24 = num7 / (float)global::System.Math.Sqrt(num10);
						num25 = num23;
						num26 = num22;
					}
					else
					{
						num26 = global::UnityEngine.Vector3.zero.x;
						num25 = global::UnityEngine.Vector3.zero.y;
						num24 = global::UnityEngine.Vector3.zero.z;
					}
					float num27 = num + (num26 * (followBufferNear + (followBufferFar - followBufferNear) * zoomRate) + vector5.x - num) * (cameraDelayNear + (cameraDelayFar - cameraDelayNear) * zoomRate2);
					float num28 = num2 + (num25 * (followBufferNear + (followBufferFar - followBufferNear) * zoomRate) + vector5.y - num2) * (cameraDelayNear + (cameraDelayFar - cameraDelayNear) * zoomRate2);
					num3 += (cameraDelayNear + (cameraDelayFar - cameraDelayNear) * zoomRate2) * ((followBufferNear + (followBufferFar - followBufferNear) * zoomRate) * num24 + vector5.z - num3);
					num2 = num28;
					num = num27;
				}
				result = true;
				reference = new global::UnityEngine.Vector3
				{
					x = num,
					y = num2,
					z = num3
				};
				return result;
			}
		}

		private global::UnityEngine.Quaternion CalcCameraRotation()
		{
			global::UnityEngine.Vector3 vector = gyroController.GetRotation().eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			float x = deltaAngle.x;
			float y = deltaAngle.y;
			return global::UnityEngine.Quaternion.Euler(x + vector2.x, vector2.y + y, vector2.z);
		}

		private global::UnityEngine.Vector3 GetGyroEulerAngles()
		{
			float x;
			float y;
			float z;
			if (IsEnableEyeGuidance)
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			else
			{
				global::UnityEngine.Vector3 vector = gyroController.GetRotation().eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				float x2 = vector2.x;
				float y2 = vector2.y;
				z = vector2.z;
				y = y2;
				x = x2;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		private void Recenter()
		{
			global::System.Collections.IEnumerator enumerator = recenterCoroutine;
			if (enumerator != null)
			{
				manager.StopCoroutine(enumerator);
			}
			recenterCoroutine = RecenterCoroutine();
			global::UnityEngine.Coroutine coroutine = manager.StartCoroutine(recenterCoroutine);
			switch (state)
			{
			case State.Update:
				deltaAngle = GetCenterAngle();
				fixedRotation = CalcCameraRotation();
				break;
			case State.LockOnEndInterpolation:
			{
				deltaAngle = GetCenterAngle();
				global::UnityEngine.Quaternion quaternion = CalcCameraRotation();
				LockOnParam lockOnParam = this.lockOnParam;
				fixedRotation = quaternion;
				lockOnParam.interpolationValue.Clear();
				this.lockOnParam.lockOnZoomScale = 1f;
				state = State.Update;
				break;
			}
			}
		}

		public void OnForceLockOnCenter()
		{
			if (!IsEnableEyeGuidance)
			{
				global::System.Collections.IEnumerator enumerator = recenterCoroutine;
				if (enumerator != null)
				{
					manager.StopCoroutine(enumerator);
				}
				recenterCoroutine = RecenterCoroutine();
				global::UnityEngine.Coroutine coroutine = manager.StartCoroutine(recenterCoroutine);
				zoomValueInterpolationController.Clear();
				if (LockOnModule.GetTargetPosition(GetStartInterpolationEndZoomLate(), out var pos))
				{
					camera.transform.position = followTarget.position;
					global::UnityEngine.Vector3 position = camera.transform.position;
					global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.LookRotation(upwards: global::UnityEngine.Vector3.up, forward: new global::UnityEngine.Vector3
					{
						x = pos.x - position.x,
						y = pos.y - position.y,
						z = pos.z - position.z
					}).eulerAngles;
					global::UnityEngine.Vector3 vector2 = vector;
					global::UnityEngine.Vector3 vector3 = gyroController.GetRotation().eulerAngles;
					global::UnityEngine.Vector3 vector4 = vector3;
					global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(vector2.x + vector4.x, vector2.y + vector4.y, vector4.z);
					lockOnParam.interpolationValue.Clear();
					fixedRotation = quaternion;
					lockOnParam.lockOnZoomScale = LockOnCameraConfig.CameraZoomScaleMax;
					lockOnParam.swipeAngleDeg = global::UnityEngine.Vector2.zero;
					state = State.LockOnUpdate;
				}
			}
		}

		private global::System.Collections.IEnumerator RecenterCoroutine()
		{
			int i = 0;
			yield return null;
			while (true)
			{
				int num = i;
				i = num + 1;
				if (num + 1 >= 2)
				{
					break;
				}
				yield return null;
			}
			gyroController.Recenter();
			recenterCoroutine = null;
		}

		public void SetTargetOffset(global::UnityEngine.Vector3 targetOffset)
		{
			cameraTargetOffset = targetOffset;
		}

		public void RotateCamera(global::UnityEngine.Vector2 delta)
		{
			if (IsEnableEyeGuidance)
			{
				return;
			}
			switch (state)
			{
			default:
				return;
			case State.LockOnEndInterpolation:
				if (LockOnCameraConfig.IsEnableEndInterpolationCameraMove)
				{
					break;
				}
				return;
			case State.LockOnUpdate:
			{
				float zoomRate = ZoomRate;
				LockOnParam lockOnParam = this.lockOnParam;
				float x = lockOnParam.swipeAngleDeg.x;
				float y = lockOnParam.swipeAngleDeg.y;
				global::UnityEngine.Vector2 swipeAngleDeg = default;
				float y2 = delta.y;
				float num5;
				if (!(zoomRate < 0f))
				{
					float num = 1f;
					float num2 = zoomRate;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num5 = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2)))))) * -0.7f + 1f;
				}
				else
				{
					num5 = 1f;
				}
				swipeAngleDeg.x = x - y2 * num5;
				float x2 = delta.x;
				float num10;
				if (!(zoomRate < 0f))
				{
					float num6 = 1f;
					float num7 = zoomRate;
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7)))))) * -0.7f + 1f;
				}
				else
				{
					num10 = 1f;
				}
				swipeAngleDeg.y = x2 * num10 + y;
				lockOnParam.swipeAngleDeg = swipeAngleDeg;
				return;
			}
			case State.Update:
				break;
			}
			float zoomRate2 = ZoomRate;
			float x3 = deltaAngle.x;
			float y3 = deltaAngle.y;
			ref global::UnityEngine.Vector3 reference = ref deltaAngle;
			float y4 = delta.y;
			float num15;
			if (!(zoomRate2 < 0f))
			{
				float num11 = 1f;
				float num12 = zoomRate2;
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12)))))) * -0.7f + 1f;
			}
			else
			{
				num15 = 1f;
			}
			reference.x = x3 - y4 * num15;
			ref global::UnityEngine.Vector3 reference2 = ref deltaAngle;
			float x4 = delta.x;
			float num20;
			if (!(zoomRate2 < 0f))
			{
				float num16 = 1f;
				float num17 = zoomRate2;
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17)))))) * -0.7f + 1f;
			}
			else
			{
				num20 = 1f;
			}
			reference2.y = y3 + x4 * num20;
		}

		public global::UnityEngine.Transform GetRootTransform()
		{
			if (camera == null)
			{
				return null;
			}
			return camera.transform;
		}

		private global::UnityEngine.Vector3 GetCenterAngle()
		{
			global::UnityEngine.Vector3 position = camera.transform.position;
			float x = cameraTargetOffset.x;
			float y = cameraTargetOffset.y;
			float z = cameraTargetOffset.z;
			float z4;
			float y5;
			float x5;
			if (!((float)global::System.Math.Sqrt((x - position.x) * (x - position.x) + (y - position.y) * (y - position.y) + (z - position.z) * (z - position.z)) <= float.Epsilon))
			{
				float x2 = cameraTargetOffset.x;
				float y2 = cameraTargetOffset.y;
				float z2 = cameraTargetOffset.z;
				float x3 = global::UnityEngine.Vector3.up.x;
				float y3 = global::UnityEngine.Vector3.up.y;
				float z3 = global::UnityEngine.Vector3.up.z;
				global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = x3 * 1.1f + x2 - position.x,
					y = y3 * 1.1f + y2 - position.y,
					z = z3 * 1.1f + z2 - position.z
				}).eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				float x4 = vector2.x;
				float y4 = vector2.y;
				z4 = 0f;
				y5 = y4;
				x5 = x4;
			}
			else
			{
				x5 = defaultCenterAngle.x;
				y5 = defaultCenterAngle.y;
				z4 = defaultCenterAngle.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x5,
				y = y5,
				z = z4
			};
		}

		public void ShakeVertical(float amount, int count, float duration)
		{
			shakeSeq?.Kill();
			shakeSeq = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = shakeSeq;
			if (count >= 1)
			{
				int num = 1;
				while (true)
				{
					global::DG.Tweening.Sequence sequence2 = sequence.Append(global::DG.Tweening.DOTween.To(() => offsetAngle.x, (float x) =>
					{
						offsetAngle.x = x;
					}, -amount, duration * 0.5f / (float)count));
					global::DG.Tweening.Sequence sequence3 = shakeSeq.Append(global::DG.Tweening.DOTween.To(() => offsetAngle.x, (float x) =>
					{
						offsetAngle.x = x;
					}, (count != num) ? amount : 0f, duration * 0.5f / (float)count));
					sequence = shakeSeq;
					if (num + 1 > count)
					{
						break;
					}
					num++;
				}
				sequence.Play();
			}
			else
			{
				sequence.Play();
			}
		}

		public bool IsLockOnActive()
		{
			return state != State.Update;
		}

		public void StartLockOn(float time, global::CP.Easing.EasingFunction easingFunction = global::CP.Easing.EasingFunction.Sign, global::CP.Easing.EasingMode easingMode = global::CP.Easing.EasingMode.EaseInOut)
		{
			if (!IsEnableEyeGuidance)
			{
				StartLockOnPreProcess(out var isStartSwipeZoomRateSave, out var isGyroControllerReset);
				if (LockOnModule.GetTargetPosition(GetStartInterpolationEndZoomLate(), out var pos))
				{
					StartLockOn(pos, isStartSwipeZoomRateSave, isGyroControllerReset, time, easingFunction, easingMode);
				}
			}
		}

		public void StartLockOn(global::UnityEngine.Transform lockOnObjectTransform, float time, global::CP.Easing.EasingFunction easingFunction = global::CP.Easing.EasingFunction.Sign, global::CP.Easing.EasingMode easingMode = global::CP.Easing.EasingMode.EaseInOut)
		{
			StartLockOnPreProcess(out var isStartSwipeZoomRateSave, out var isGyroControllerReset);
			StartLockOn(lockOnObjectTransform.position, isStartSwipeZoomRateSave, isGyroControllerReset, time, easingFunction, easingMode);
			LockOnModule lockOnModule = LockOnModule;
			if (lockOnModule != null)
			{
				bool flag = lockOnModule.ClearTarget(LockOnModule.ClearTargetType.LockOnObject);
			}
			lockOnObject = lockOnObjectTransform;
		}

		private void StartLockOnPreProcess(out bool isStartSwipeZoomRateSave, out bool isGyroControllerReset)
		{
			zoomValueInterpolationController.Clear();
			isStartSwipeZoomRateSave = false;
			isGyroControllerReset = false;
			State state = this.state;
			if ((uint)(state + -1) >= 2u)
			{
				isGyroControllerReset = true;
				if (state != State.LockOnEndInterpolation)
				{
					isStartSwipeZoomRateSave = true;
				}
			}
			else
			{
				EndLockOn(LockOnEndType.ChangeTarget);
			}
		}

		private void StartLockOn(global::UnityEngine.Vector3 targetPosition, bool isStartSwipeZoomRateSave, bool isGyroControllerReset, float time, global::CP.Easing.EasingFunction easingFunction, global::CP.Easing.EasingMode easingMode)
		{
			this.lockOnParam.swipeAngleDeg = global::UnityEngine.Vector2.zero;
			this.lockOnParam.interpolationStartRotation = fixedRotation;
			this.lockOnParam.interpolationValue.Start(0f, 1f, time, global::CP.Easing.EasingUtils.Get(easingFunction, easingMode));
			LockOnParam lockOnParam = this.lockOnParam;
			float lockOnZoomScale = lockOnParam.lockOnZoomScale;
			lockOnParam.nowTargetPosition = targetPosition;
			lockOnParam.interpolationStartlockOnZoomScale = lockOnZoomScale;
			if (isStartSwipeZoomRateSave)
			{
				this.lockOnParam.lockOnStartSwipeZoomRate = SwipeZoomRate;
			}
			if (isGyroControllerReset)
			{
				gyroController.Recenter(isKeepRotationZ: true);
			}
			state = State.LockOnStartInterpolation;
		}

		public void OnChangeTarget(LockOnModule.ChangeTargetType changeType, int characterId, global::Sekai.UnitType unitType)
		{
			float time;
			global::CP.Easing.EasingFunction easingFunction;
			switch (changeType)
			{
			case LockOnModule.ChangeTargetType.CostumeSwitch:
				return;
			case LockOnModule.ChangeTargetType.ReSpawn:
				time = LockOnCameraConfig.StartInterpolationTimeReSpawn;
				easingFunction = global::CP.Easing.EasingFunction.Quart;
				break;
			default:
				time = LockOnCameraConfig.StartInterpolationTime;
				easingFunction = global::CP.Easing.EasingFunction.Sign;
				break;
			}
			StartLockOn(time, easingFunction);
		}

		public void OnSetSameTarget()
		{
			global::Sekai.Core.ValueController valueController;
			float start;
			float end;
			global::CP.Easing.EaseFunc easeFunc;
			float time;
			if (!(SwipeZoomRate >= 1f - LockOnCameraConfig.TapZoomMaxBorderGeta))
			{
				if (SwipeZoomRate < LockOnCameraConfig.TapZoomBorder - LockOnCameraConfig.TapZoomBorderGeta)
				{
					float tapZoomBorder = LockOnCameraConfig.TapZoomBorder;
					float num = SwipeZoomRate;
					float tapZoomInTime = LockOnCameraConfig.TapZoomInTime;
					float tapZoomInTimeGeta = LockOnCameraConfig.TapZoomInTimeGeta;
					StartLockOn(tapZoomInTimeGeta + tapZoomInTime * global::System.Math.Abs(tapZoomBorder - num));
					valueController = zoomValueInterpolationController;
					start = SwipeZoomRate;
					end = LockOnCameraConfig.TapZoomBorder;
					easeFunc = global::CP.Easing.EasingUtils.Get(global::CP.Easing.EasingFunction.Sign);
					time = tapZoomInTimeGeta + tapZoomInTime * global::System.Math.Abs(tapZoomBorder - num);
				}
				else
				{
					float maxZoomRate = GetMaxZoomRate();
					float num2 = SwipeZoomRate;
					float tapZoomInTime2 = LockOnCameraConfig.TapZoomInTime;
					float tapZoomInTimeGeta2 = LockOnCameraConfig.TapZoomInTimeGeta;
					float num3 = 1f;
					float num4 = maxZoomRate;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					StartLockOn(tapZoomInTime2 * global::System.Math.Abs(((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))))) - num2) + tapZoomInTimeGeta2);
					valueController = zoomValueInterpolationController;
					start = SwipeZoomRate;
					easeFunc = global::CP.Easing.EasingUtils.Get(global::CP.Easing.EasingFunction.Sign);
					float num7 = 1f;
					float num8 = maxZoomRate;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					float num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
					float num12 = 1f;
					float num13 = maxZoomRate;
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					time = tapZoomInTime2 * global::System.Math.Abs(((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13)))))) - num2) + tapZoomInTimeGeta2;
					end = num11;
				}
			}
			else
			{
				if (LockOnCameraConfig.IsTargetTapRelease)
				{
					LockOnModule.RequestClearTarget(LockOnModule.ClearTargetType.CharacterTap);
					return;
				}
				float num16 = SwipeZoomRate;
				float tapZoomOutTime = LockOnCameraConfig.TapZoomOutTime;
				float tapZoomOutTimeGeta = LockOnCameraConfig.TapZoomOutTimeGeta;
				StartLockOn(num16 * tapZoomOutTime + tapZoomOutTimeGeta);
				valueController = zoomValueInterpolationController;
				start = SwipeZoomRate;
				float num17 = virtualMessageDefaultZoomRate;
				easeFunc = global::CP.Easing.EasingUtils.Get(global::CP.Easing.EasingFunction.Sign);
				float num18 = 0f;
				float num19 = num17;
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				end = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 & num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 > num18)) ? num18 : num19))))));
				time = num16 * tapZoomOutTime + tapZoomOutTimeGeta;
			}
			valueController.Start(start, end, time, easeFunc);
		}

		private float GetDefaultZoomRate()
		{
			float num = virtualMessageDefaultZoomRate;
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3)))));
		}

		public void OnSetTarget()
		{
			StartLockOn(LockOnCameraConfig.StartInterpolationTime);
		}

		public void EndLockOn(LockOnEndType endType)
		{
			float time = LockOnCameraConfig.EndInterpolationTimeTap;
			if ((uint)endType <= 4u)
			{
				switch (endType)
				{
				case LockOnEndType.LockOnObjectDisable:
				{
					float lockOnStartSwipeZoomRate2 = this.lockOnParam.lockOnStartSwipeZoomRate;
					float num2 = SwipeZoomRate;
					float endInterpolationTimeLockOnObjectDisable = LockOnCameraConfig.EndInterpolationTimeLockOnObjectDisable;
					float endInterpolationTimeLockOnObjectDisableGeta = LockOnCameraConfig.EndInterpolationTimeLockOnObjectDisableGeta;
					lockOnObject = null;
					time = endInterpolationTimeLockOnObjectDisable * global::System.Math.Abs(lockOnStartSwipeZoomRate2 - num2) + endInterpolationTimeLockOnObjectDisableGeta;
					break;
				}
				case LockOnEndType.Button:
				case LockOnEndType.ChangeTarget:
					time = LockOnCameraConfig.EndInterpolationTimeTap;
					break;
				case LockOnEndType.CharacterTap:
				{
					float lockOnStartSwipeZoomRate = this.lockOnParam.lockOnStartSwipeZoomRate;
					float num = SwipeZoomRate;
					float endInterpolationTimeCharaTap = LockOnCameraConfig.EndInterpolationTimeCharaTap;
					float endInterpolationTimeCharaTapGeta = LockOnCameraConfig.EndInterpolationTimeCharaTapGeta;
					time = endInterpolationTimeCharaTap * global::System.Math.Abs(lockOnStartSwipeZoomRate - num) + endInterpolationTimeCharaTapGeta;
					break;
				}
				default:
					time = LockOnCameraConfig.EndInterpolationTimeLost;
					break;
				}
			}
			switch (state)
			{
			case State.LockOnStartInterpolation:
			{
				LockOnParam lockOnParam5 = this.lockOnParam;
				global::UnityEngine.Quaternion interpolationStartRotation2 = fixedRotation;
				state = State.LockOnEndInterpolation;
				lockOnParam5.interpolationStartRotation = interpolationStartRotation2;
				this.lockOnParam.interpolationValue.Start(0f, 1f, time, global::CP.Easing.EasingUtils.Get(global::CP.Easing.EasingFunction.Sign));
				LockOnParam lockOnParam6 = this.lockOnParam;
				lockOnParam6.interpolationStartlockOnZoomScale = lockOnParam6.lockOnZoomScale;
				global::UnityEngine.Vector3 vector5 = fixedRotation.eulerAngles;
				global::UnityEngine.Vector3 vector6 = vector5;
				VirtualLiveGyroController virtualLiveGyroController2 = gyroController;
				deltaAngle.x = vector6.x;
				deltaAngle.y = vector6.y;
				virtualLiveGyroController2.Recenter(isKeepRotationZ: true);
				this.lockOnParam.swipeAngleDeg = default;
				zoomValueInterpolationController.Clear();
				break;
			}
			case State.LockOnUpdate:
			{
				LockOnParam lockOnParam = this.lockOnParam;
				global::UnityEngine.Quaternion interpolationStartRotation = fixedRotation;
				state = State.LockOnEndInterpolation;
				lockOnParam.interpolationStartRotation = interpolationStartRotation;
				this.lockOnParam.interpolationValue.Start(0f, 1f, time, global::CP.Easing.EasingUtils.Get(global::CP.Easing.EasingFunction.Sign));
				LockOnParam lockOnParam2 = this.lockOnParam;
				lockOnParam2.interpolationStartlockOnZoomScale = lockOnParam2.lockOnZoomScale;
				global::UnityEngine.Vector3 vector = gyroController.GetRotation().eulerAngles;
				global::UnityEngine.Vector3 vector2 = vector;
				global::UnityEngine.Vector3 vector3 = this.lockOnParam.lockOnRotation.eulerAngles;
				global::UnityEngine.Vector3 vector4 = vector3;
				LockOnParam lockOnParam3 = this.lockOnParam;
				float x = lockOnParam3.swipeAngleDeg.x;
				VirtualLiveGyroController virtualLiveGyroController = gyroController;
				deltaAngle.x = vector2.x + (vector4.x + x);
				float y = lockOnParam3.swipeAngleDeg.y;
				deltaAngle.y = vector2.y + (vector4.y + y);
				virtualLiveGyroController.Recenter(isKeepRotationZ: true);
				LockOnParam lockOnParam4 = this.lockOnParam;
				lockOnParam4.swipeAngleDeg = default;
				global::Sekai.Core.ValueController valueController = zoomValueInterpolationController;
				if (endType == LockOnEndType.CharacterTap)
				{
					valueController.Start(SwipeZoomRate, lockOnParam4.lockOnStartSwipeZoomRate, time, global::CP.Easing.EasingUtils.Get(global::CP.Easing.EasingFunction.Sign));
				}
				else
				{
					valueController.Clear();
				}
				break;
			}
			}
		}

		public void OnLostTarget(LockOnModule.ClearTargetType type)
		{
			if ((uint)type <= 2u)
			{
				EndLockOn((LockOnEndType)type);
			}
		}
	}
}
