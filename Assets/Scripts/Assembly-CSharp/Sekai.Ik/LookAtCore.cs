using System;
using CP;
using ReSekai.Decompiler;
using Sekai.Core.Model;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.UIElements.Experimental;

namespace Sekai.Ik
{
	public class LookAtCore : global::UnityEngine.MonoBehaviour
	{
		private enum LOOK_STATE
		{
			IDLE,
			LOOK,
			LOOK_END
		}

		public enum LOOK_TARGET_TYPE
		{
			POS,
			ANGLE,
			GAME_OBJECT
		}

		private enum LOOK_GAME_OBJECT_STATE
		{
			FIRST_UPDATE,
			LOOK,
			LOOK_OVER
		}

		private enum LOOK_CONTROL_MODE
		{
			GLOBAL,
			PARENT_RELATIVE
		}

		public struct SetupDescription
		{
			public global::UnityEngine.GameObject lookSrcObject;

			public global::UnityEngine.GameObject headObject;

			public global::UnityEngine.GameObject chestObject;

			public global::UnityEngine.GameObject parentObject;

			public global::UnityEngine.Animations.Rigging.MultiAimConstraint multiAimConstraint;
		}

		private bool isEnableEyeMove;

		private global::UnityEngine.Quaternion eyeMoveRotation;

		private global::UnityEngine.Quaternion endStartEyeMoveRotation;

		private const float LOOK_OFFSET = 2f;

		private const float LOOK_GAME_OBJECT_BUFFER = 0.3f;

		private const float LOOK_GAME_OBJECT_KEEP_LENGTH = 0.2f;

		private const float LOOK_GAME_OBJECT_SPEED_RESET_TIME_BY_KEEP = 5f;

		private const float LOOK_GAME_OBJECT_UPDATE_DELAY = 0.1f;

		private const float LOOK_BREAK_START_DIFF_DEG = 30f;

		private const float LOOK_BREAK_MAX_LATE = 0.1f;

		private const float EYE_MOVE_ANGLE_SPEED = 150f;

		private const float EYE_MAX_VALUE_ANGLE = 45f;

		private LOOK_STATE lookState;

		private LOOK_GAME_OBJECT_STATE lookGameObjectState;

		private LOOK_CONTROL_MODE lookControlMode;

		private LOOK_TARGET_TYPE lookTargetType;

		private global::UnityEngine.Vector3 lookTargetPos;

		private global::UnityEngine.Vector2 lookTargetAngle;

		private global::System.WeakReference<global::UnityEngine.GameObject> lookTargetGameObject;

		private float reqAddTime;

		private global::UnityEngine.GameObject lookSrcObject;

		public global::UnityEngine.GameObject chestObject;

		private global::UnityEngine.GameObject headObject;

		private global::UnityEngine.GameObject parentObject;

		private global::UnityEngine.Animations.Rigging.MultiAimConstraint multiAimConstraint;

		private global::Sekai.Core.Model.MotionController motionController;

		[global::UnityEngine.SerializeField]
		private float maxLookAngularVelocityPerSec = 180f;

		[global::UnityEngine.SerializeField]
		private float initialLookAngularVelocityPerSec = 10f;

		[global::UnityEngine.SerializeField]
		private float lookAngularVelocityAccelerationMaxTimeSec = 0.5f;

		private float lookAngularVelocityAccelerationNowTimeSec;

		private float lookGameObjectKeepTimeSec;

		[global::UnityEngine.SerializeField]
		private float lookEndBaseTimeSec = 0.6f;

		private float lookEndStartWeight = 1f;

		[global::UnityEngine.SerializeField]
		private float lookEndTimeSec = 0.65f;

		private float lookSpeedLate = 1f;

		private global::UnityEngine.Vector3 prevLookVec;

		private bool isFirstLookUpdated;

		private float lookEndNowTime;

		public bool EyeMoveEnabled
		{
			get
			{
				return isEnableEyeMove;
			}
			set
			{
				if (((bool)motionController || !value) && isEnableEyeMove != value)
				{
					motionController.MoveEye(global::UnityEngine.Vector2.zero);
					eyeMoveRotation = global::UnityEngine.Quaternion.identity;
					global::UnityEngine.Quaternion identity = global::UnityEngine.Quaternion.identity;
					isEnableEyeMove = value;
					endStartEyeMoveRotation = identity;
				}
			}
		}

		public float LookSpeedLate
		{
			get
			{
				return lookSpeedLate;
			}
			private set
			{
				lookSpeedLate = value;
			}
		}

		public LOOK_TARGET_TYPE LookTargetType => lookTargetType;

		public global::UnityEngine.Vector3 LookTargetPos => lookTargetPos;

		public global::UnityEngine.Vector2 LookTargetAngle => lookTargetAngle;

		public global::System.WeakReference<global::UnityEngine.GameObject> LookTargetGameObject => lookTargetGameObject;

		public void Setup(in SetupDescription desc)
		{
			lookSrcObject = desc.lookSrcObject;
			headObject = desc.headObject;
			parentObject = desc.parentObject;
			chestObject = desc.chestObject;
			multiAimConstraint = desc.multiAimConstraint;
			multiAimConstraint.weight = 0f;
		}

		public void SetupEyeMove(global::Sekai.Core.Model.MotionController motionController)
		{
			this.motionController = motionController;
		}

		public void StartLookAt(in global::UnityEngine.Vector3 pos, float speedLate = 1f, bool isContinue = false, float addTime = 0f)
		{
			global::UnityEngine.Vector3 vector = pos;
			lookSpeedLate = speedLate;
			lookState = LOOK_STATE.LOOK;
			lookTargetPos = vector;
			lookTargetType = LOOK_TARGET_TYPE.POS;
			if (!isContinue)
			{
				lookAngularVelocityAccelerationNowTimeSec = 0f;
			}
			reqAddTime = addTime;
		}

		public void StartLookAtByAngle(in global::UnityEngine.Vector2 angle, float speedLate = 1f, bool isContinue = false, float addTime = 0f)
		{
			global::UnityEngine.Vector2 vector = angle;
			lookSpeedLate = speedLate;
			lookState = LOOK_STATE.LOOK;
			lookTargetAngle = vector;
			lookTargetType = LOOK_TARGET_TYPE.ANGLE;
			if (!isContinue)
			{
				lookAngularVelocityAccelerationNowTimeSec = 0f;
			}
			reqAddTime = addTime;
		}

		public void StartLookAtByGameObject(global::System.WeakReference<global::UnityEngine.GameObject> gameObject, float speedLate = 1f, bool isContinue = false, float addTime = 0f)
		{
			if (((isContinue ? 1 : 0) & ((lookState == LOOK_STATE.LOOK) ? (((lookTargetType == LOOK_TARGET_TYPE.GAME_OBJECT) ? 1 : 0) & 1) : 0)) == 0)
			{
				lookGameObjectState = LOOK_GAME_OBJECT_STATE.FIRST_UPDATE;
			}
			lookTargetGameObject = gameObject;
			lookSpeedLate = speedLate;
			lookState = LOOK_STATE.LOOK;
			lookTargetType = LOOK_TARGET_TYPE.GAME_OBJECT;
			if (!isContinue)
			{
				lookAngularVelocityAccelerationNowTimeSec = 0f;
			}
			reqAddTime = addTime;
		}

		public void EndLookAt(float speedLate = 1f, float addTime = 0f)
		{
			switch (lookState)
			{
			case LOOK_STATE.LOOK:
			{
				global::UnityEngine.Animations.Rigging.MultiAimConstraint multiAimConstraint2 = this.multiAimConstraint;
				float num2 = lookEndBaseTimeSec;
				float weight2 = multiAimConstraint2.weight;
				lookEndNowTime = 0f;
				lookAngularVelocityAccelerationNowTimeSec = 0f;
				lookState = LOOK_STATE.LOOK_END;
				lookEndStartWeight = weight2;
				lookEndTimeSec = weight2 * (num2 / speedLate);
				lookSpeedLate = speedLate;
				isFirstLookUpdated = false;
				break;
			}
			case LOOK_STATE.LOOK_END:
				if (lookSpeedLate != speedLate)
				{
					global::UnityEngine.Animations.Rigging.MultiAimConstraint multiAimConstraint = this.multiAimConstraint;
					float num = lookEndBaseTimeSec;
					float weight = multiAimConstraint.weight;
					lookEndNowTime = 0f;
					lookEndStartWeight = weight;
					lookEndTimeSec = weight * (num / speedLate);
					lookSpeedLate = speedLate;
					isFirstLookUpdated = false;
				}
				break;
			}
			reqAddTime = addTime;
		}

		public bool IsLooking()
		{
			return lookState == LOOK_STATE.LOOK;
		}

		public bool IsIdle()
		{
			return lookState == LOOK_STATE.IDLE;
		}

		public void ResetLookSpeed()
		{
			lookAngularVelocityAccelerationNowTimeSec = 0f;
		}

		public void LateUpdate()
		{
			switch (lookState)
			{
			case LOOK_STATE.LOOK:
				if (lookTargetType == LOOK_TARGET_TYPE.GAME_OBJECT)
				{
					if (UpdateGameObjectMode())
					{
						LookUpdateImpl(GetLookTargetPosition());
					}
					else
					{
						EndLookAt();
					}
				}
				else
				{
					LookUpdateImpl(GetLookTargetPosition());
				}
				break;
			case LOOK_STATE.LOOK_END:
				if (LookEndImpl())
				{
					lookState = LOOK_STATE.IDLE;
				}
				break;
			}
			reqAddTime = 0f;
		}

		private global::UnityEngine.Vector3 GetYawPitch(global::UnityEngine.Vector3 vec)
		{
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt(vec.z * vec.z + (vec.x * vec.x + 0f)) > 1E-05f)
			{
				float num = vec.z / (float)global::System.Math.Sqrt(vec.z * vec.z + (vec.x * vec.x + 0f));
				float num2 = vec.x / (float)global::System.Math.Sqrt(vec.z * vec.z + (vec.x * vec.x + 0f));
				num3 = 0f / (float)global::System.Math.Sqrt(vec.z * vec.z + (vec.x * vec.x + 0f));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num4 = global::UnityEngine.Vector3.zero.x;
				num3 = global::UnityEngine.Vector3.zero.y;
				num5 = global::UnityEngine.Vector3.zero.z;
			}
			float x = global::UnityEngine.Vector3.zero.x;
			float y = global::UnityEngine.Vector3.zero.y;
			float z = global::UnityEngine.Vector3.zero.z;
			float num6 = ((!((num5 - z) * (num5 - z) + ((num4 - x) * (num4 - x) + (num3 - y) * (num3 - y)) < 9.9999994E-11f)) ? (global::ReSekai.Decompiler.NativeImports.atan2f(num4, num5) * 57.29578f) : 0f);
			global::UnityEngine.Vector3 vector = global::UnityEngine.Quaternion.Euler(new global::UnityEngine.Vector3
			{
				y = num6 * (-(float)3.141592653589793 / 180f)
			} * 57.29578f) * vec;
			float num9;
			float num10;
			float num11;
			if ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.y * vector.y + 0f)) > 1E-05f)
			{
				float num7 = vector.z / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.y * vector.y + 0f));
				float num8 = 0f / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.y * vector.y + 0f));
				num9 = vector.y / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.y * vector.y + 0f));
				num10 = num8;
				num11 = num7;
			}
			else
			{
				num10 = global::UnityEngine.Vector3.zero.x;
				num9 = global::UnityEngine.Vector3.zero.y;
				num11 = global::UnityEngine.Vector3.zero.z;
			}
			float x2 = global::UnityEngine.Vector3.zero.x;
			float y2 = global::UnityEngine.Vector3.zero.y;
			float z2 = global::UnityEngine.Vector3.zero.z;
			float x3 = ((!((num11 - z2) * (num11 - z2) + ((num10 - x2) * (num10 - x2) + (num9 - y2) * (num9 - y2)) < 9.9999994E-11f)) ? (global::ReSekai.Decompiler.NativeImports.atan2f(num9, num11) * -57.29578f) : 0f);
			return new global::UnityEngine.Vector3
			{
				x = x3,
				y = num6
			};
		}

		private global::UnityEngine.Vector3 GetYawPitch(global::UnityEngine.Quaternion q)
		{
			return GetYawPitch(q * global::UnityEngine.Vector3.forward);
		}

		private global::UnityEngine.Quaternion CalcEyeRotation(global::UnityEngine.Vector3 vec)
		{
			global::UnityEngine.Vector3 yawPitch = GetYawPitch(vec);
			global::UnityEngine.Vector3 euler = default;
			float x;
			if (!(((((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f)) < -180f) ? (((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f)) + 360f) : ((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f))) < -45f))
			{
				float num = ((((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f)) < -180f) ? (((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f)) + 360f) : ((!(yawPitch.x > 180f)) ? yawPitch.x : (yawPitch.x + -360f)));
				float num2 = 45f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				x = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3)))))) * ((float)3.141592653589793 / 180f);
			}
			else
			{
				x = -(float)3.141592653589793 / 4f;
			}
			euler.x = x;
			float y;
			if (!(((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) < -45f))
			{
				float num6 = ((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)));
				float num7 = 45f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				y = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8)))))) * ((float)3.141592653589793 / 180f);
			}
			else
			{
				y = -(float)3.141592653589793 / 4f;
			}
			euler.y = y;
			return global::UnityEngine.Quaternion.Euler(euler * 57.29578f);
		}

		private void LookUpdateImpl(in global::UnityEngine.Vector3 targetPosition)
		{
			multiAimConstraint.weight = 1f;
			float num4;
			float num3;
			float num2;
			float num;
			if (isFirstLookUpdated)
			{
				switch (lookControlMode)
				{
				default:
					num4 = 0f;
					num3 = 0f;
					num2 = 0f;
					num = 0f;
					break;
				case LOOK_CONTROL_MODE.GLOBAL:
				{
					float x2 = prevLookVec.x;
					float y2 = prevLookVec.y;
					float z = prevLookVec.z;
					global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.LookRotation(upwards: global::UnityEngine.Vector3.up, forward: new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z
					});
					float x4 = quaternion.x;
					float y4 = quaternion.y;
					float z3 = quaternion.z;
					num = quaternion.w;
					num2 = z3;
					num3 = y4;
					num4 = x4;
					break;
				}
				case LOOK_CONTROL_MODE.PARENT_RELATIVE:
				{
					global::UnityEngine.Vector3 vector = headObject.transform.parent.TransformVector(prevLookVec);
					float x = vector.x;
					float y = vector.y;
					float z = vector.z;
					float y2 = y;
					float x2 = x;
					global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.LookRotation(upwards: global::UnityEngine.Vector3.up, forward: new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z
					});
					float x3 = quaternion.x;
					float y3 = quaternion.y;
					float z2 = quaternion.z;
					num = quaternion.w;
					num2 = z2;
					num3 = y3;
					num4 = x3;
					break;
				}
				}
			}
			else
			{
				global::UnityEngine.Vector3 forward = headObject.transform.forward;
				float x5 = forward.x;
				float y5 = forward.y;
				float z = forward.z;
				float y2 = y5;
				float x2 = x5;
				global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.LookRotation(upwards: global::UnityEngine.Vector3.up, forward: new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z
				});
				float x6 = quaternion.x;
				float y6 = quaternion.y;
				float z4 = quaternion.z;
				num = quaternion.w;
				num2 = z4;
				num3 = y6;
				num4 = x6;
			}
			global::UnityEngine.GameObject gameObject = headObject;
			float x7 = targetPosition.x;
			float y7 = targetPosition.y;
			float z5 = targetPosition.z;
			global::UnityEngine.Vector3 position = gameObject.transform.position;
			float z6;
			float y8;
			float x8;
			if ((float)global::System.Math.Sqrt((z5 - position.z) * (z5 - position.z) + ((x7 - position.x) * (x7 - position.x) + (y7 - position.y) * (y7 - position.y))) > 1E-05f)
			{
				float num5 = (x7 - position.x) / (float)global::System.Math.Sqrt((z5 - position.z) * (z5 - position.z) + ((x7 - position.x) * (x7 - position.x) + (y7 - position.y) * (y7 - position.y)));
				float num6 = (y7 - position.y) / (float)global::System.Math.Sqrt((z5 - position.z) * (z5 - position.z) + ((x7 - position.x) * (x7 - position.x) + (y7 - position.y) * (y7 - position.y)));
				z6 = (z5 - position.z) / (float)global::System.Math.Sqrt((z5 - position.z) * (z5 - position.z) + ((x7 - position.x) * (x7 - position.x) + (y7 - position.y) * (y7 - position.y)));
				y8 = num6;
				x8 = num5;
			}
			else
			{
				x8 = global::UnityEngine.Vector3.zero.x;
				y8 = global::UnityEngine.Vector3.zero.y;
				z6 = global::UnityEngine.Vector3.zero.z;
			}
			float num7 = CalcStepLookSpeed();
			global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.LookRotation(upwards: global::UnityEngine.Vector3.up, forward: new global::UnityEngine.Vector3
			{
				x = x8,
				y = y8,
				z = z6
			});
			global::UnityEngine.Vector3 forward2 = global::UnityEngine.Vector3.forward;
			global::UnityEngine.Vector3 vector2 = quaternion2 * forward2;
			float num10;
			float num11;
			float num12;
			if ((float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + 0f)) > 1E-05f)
			{
				float num8 = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + 0f));
				float num9 = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + 0f));
				num10 = 0f / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + 0f));
				num11 = num9;
				num12 = num8;
			}
			else
			{
				num11 = global::UnityEngine.Vector3.zero.x;
				num10 = global::UnityEngine.Vector3.zero.y;
				num12 = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Vector3 forward3 = global::UnityEngine.Vector3.forward;
			global::UnityEngine.Vector3 vector3 = new global::UnityEngine.Quaternion
			{
				x = num4,
				y = num3,
				z = num2,
				w = num
			} * forward3;
			float num15;
			float num16;
			float num17;
			if ((float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + 0f)) > 1E-05f)
			{
				float num13 = vector3.z / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + 0f));
				float num14 = vector3.x / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + 0f));
				num15 = 0f / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + 0f));
				num16 = num14;
				num17 = num13;
			}
			else
			{
				num16 = global::UnityEngine.Vector3.zero.x;
				num15 = global::UnityEngine.Vector3.zero.y;
				num17 = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Vector3 forward4 = parentObject.transform.forward;
			float num20;
			float num21;
			float num22;
			if ((float)global::System.Math.Sqrt(forward4.z * forward4.z + (forward4.x * forward4.x + 0f)) > 1E-05f)
			{
				float num18 = forward4.z / (float)global::System.Math.Sqrt(forward4.z * forward4.z + (forward4.x * forward4.x + 0f));
				float num19 = forward4.x / (float)global::System.Math.Sqrt(forward4.z * forward4.z + (forward4.x * forward4.x + 0f));
				num20 = 0f / (float)global::System.Math.Sqrt(forward4.z * forward4.z + (forward4.x * forward4.x + 0f));
				num21 = num19;
				num22 = num18;
			}
			else
			{
				num21 = global::UnityEngine.Vector3.zero.x;
				num20 = global::UnityEngine.Vector3.zero.y;
				num22 = global::UnityEngine.Vector3.zero.z;
			}
			double num23 = global::ReSekai.Decompiler.NativeImports.acos(num12 * num22 + (num11 * num21 + num10 * num20));
			double num24 = global::ReSekai.Decompiler.NativeImports.acos(num17 * num22 + (num16 * num21 + num15 * num20));
			float num27;
			float num28;
			float num29;
			float num30;
			if (global::System.Math.Abs(((!(num11 * num22 - num12 * num21 > 0f)) ? (-num23) : num23) - ((!(num16 * num22 - num17 * num21 > 0f)) ? (-num24) : num24)) > 3.141592653589793)
			{
				global::UnityEngine.Vector3 vector4 = quaternion2.eulerAngles;
				global::UnityEngine.Vector3 vector5 = vector4;
				float z7;
				float y9;
				float x9;
				if ((float)global::System.Math.Sqrt((num12 + num17) * (num12 + num17) + ((num11 + num16) * (num11 + num16) + (num10 + num15) * (num10 + num15))) > 1E-05f)
				{
					float num25 = -(num11 + num16) / (float)global::System.Math.Sqrt((num12 + num17) * (num12 + num17) + ((num11 + num16) * (num11 + num16) + (num10 + num15) * (num10 + num15)));
					float num26 = -(num10 + num15) / (float)global::System.Math.Sqrt((num12 + num17) * (num12 + num17) + ((num11 + num16) * (num11 + num16) + (num10 + num15) * (num10 + num15)));
					z7 = -(num12 + num17) / (float)global::System.Math.Sqrt((num12 + num17) * (num12 + num17) + ((num11 + num16) * (num11 + num16) + (num10 + num15) * (num10 + num15)));
					y9 = num26;
					x9 = num25;
				}
				else
				{
					x9 = global::UnityEngine.Vector3.zero.x;
					y9 = global::UnityEngine.Vector3.zero.y;
					z7 = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Vector3 vector6 = global::UnityEngine.Quaternion.LookRotation(upwards: global::UnityEngine.Vector3.up, forward: new global::UnityEngine.Vector3
				{
					x = x9,
					y = y9,
					z = z7
				}).eulerAngles;
				global::UnityEngine.Vector3 vector7 = vector6;
				quaternion2 = global::UnityEngine.Quaternion.Euler(vector5.x, vector7.y, vector5.z);
				float w = quaternion2.w;
				float z8 = quaternion2.z;
				float x10 = quaternion2.x;
				num27 = quaternion2.y;
				num28 = x10;
				num29 = z8;
				num30 = w;
			}
			else
			{
				float w2 = quaternion2.w;
				float z9 = quaternion2.z;
				float x11 = quaternion2.x;
				num27 = quaternion2.y;
				num28 = x11;
				num29 = z9;
				num30 = w2;
			}
			global::UnityEngine.Vector2 limits = multiAimConstraint.data.limits;
			global::UnityEngine.Vector3 position2 = headObject.transform.position;
			global::UnityEngine.Vector3 forward5 = global::UnityEngine.Vector3.forward;
			global::UnityEngine.Vector3 vector8 = quaternion2 * forward5;
			global::UnityEngine.Vector3 position3 = chestObject.transform.position;
			float num33;
			float num34;
			float num35;
			if ((float)global::System.Math.Sqrt((position2.z + (vector8.z + vector8.z) - position3.z) * (position2.z + (vector8.z + vector8.z) - position3.z) + ((position2.x + (vector8.x + vector8.x) - position3.x) * (position2.x + (vector8.x + vector8.x) - position3.x) + 0f)) > 1E-05f)
			{
				float num31 = (position2.z + (vector8.z + vector8.z) - position3.z) / (float)global::System.Math.Sqrt((position2.z + (vector8.z + vector8.z) - position3.z) * (position2.z + (vector8.z + vector8.z) - position3.z) + ((position2.x + (vector8.x + vector8.x) - position3.x) * (position2.x + (vector8.x + vector8.x) - position3.x) + 0f));
				float num32 = (position2.x + (vector8.x + vector8.x) - position3.x) / (float)global::System.Math.Sqrt((position2.z + (vector8.z + vector8.z) - position3.z) * (position2.z + (vector8.z + vector8.z) - position3.z) + ((position2.x + (vector8.x + vector8.x) - position3.x) * (position2.x + (vector8.x + vector8.x) - position3.x) + 0f));
				num33 = 0f / (float)global::System.Math.Sqrt((position2.z + (vector8.z + vector8.z) - position3.z) * (position2.z + (vector8.z + vector8.z) - position3.z) + ((position2.x + (vector8.x + vector8.x) - position3.x) * (position2.x + (vector8.x + vector8.x) - position3.x) + 0f));
				num34 = num32;
				num35 = num31;
			}
			else
			{
				num34 = global::UnityEngine.Vector3.zero.x;
				num33 = global::UnityEngine.Vector3.zero.y;
				num35 = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Vector3 forward6 = chestObject.transform.forward;
			float num38;
			float num39;
			float num40;
			if ((float)global::System.Math.Sqrt(forward6.z * forward6.z + (forward6.x * forward6.x + 0f)) > 1E-05f)
			{
				float num36 = forward6.z / (float)global::System.Math.Sqrt(forward6.z * forward6.z + (forward6.x * forward6.x + 0f));
				float num37 = forward6.x / (float)global::System.Math.Sqrt(forward6.z * forward6.z + (forward6.x * forward6.x + 0f));
				num38 = 0f / (float)global::System.Math.Sqrt(forward6.z * forward6.z + (forward6.x * forward6.x + 0f));
				num39 = num37;
				num40 = num36;
			}
			else
			{
				num39 = global::UnityEngine.Vector3.zero.x;
				num38 = global::UnityEngine.Vector3.zero.y;
				num40 = global::UnityEngine.Vector3.zero.z;
			}
			float x12 = global::UnityEngine.Vector3.zero.x;
			float y10 = global::UnityEngine.Vector3.zero.y;
			float z10 = global::UnityEngine.Vector3.zero.z;
			if ((num40 - z10) * (num40 - z10) + ((num39 - x12) * (num39 - x12) + (num38 - y10) * (num38 - y10)) < 9.9999994E-11f)
			{
				global::UnityEngine.Vector3 forward7 = parentObject.transform.forward;
				if ((float)global::System.Math.Sqrt(forward7.z * forward7.z + (forward7.x * forward7.x + 0f)) > 1E-05f)
				{
					float num41 = forward7.z / (float)global::System.Math.Sqrt(forward7.z * forward7.z + (forward7.x * forward7.x + 0f));
					float num42 = forward7.x / (float)global::System.Math.Sqrt(forward7.z * forward7.z + (forward7.x * forward7.x + 0f));
					num38 = 0f / (float)global::System.Math.Sqrt(forward7.z * forward7.z + (forward7.x * forward7.x + 0f));
					num39 = num42;
					num40 = num41;
				}
				else
				{
					num39 = global::UnityEngine.Vector3.zero.x;
					num38 = global::UnityEngine.Vector3.zero.y;
					num40 = global::UnityEngine.Vector3.zero.z;
				}
			}
			if (global::ReSekai.Decompiler.NativeImports.acos(num35 * num40 + (num34 * num39 + num33 * num38)) * 57.295780181884766 > (double)limits.y)
			{
				global::UnityEngine.Vector3 position4 = chestObject.transform.position;
				global::UnityEngine.Vector3 vector9 = global::UnityEngine.Quaternion.Euler(0f, (!(num34 * num40 - num35 * num39 > 0f)) ? (-limits.y) : limits.y, 0f) * new global::UnityEngine.Vector3
				{
					x = num39,
					y = num38,
					z = num40
				};
				global::UnityEngine.Vector3 position5 = headObject.transform.position;
				global::UnityEngine.Quaternion quaternion3 = global::UnityEngine.Quaternion.LookRotation(upwards: global::UnityEngine.Vector3.up, forward: new global::UnityEngine.Vector3
				{
					x = position4.x + (float)global::System.Math.Sqrt((position2.z + (vector8.z + vector8.z) - position3.z) * (position2.z + (vector8.z + vector8.z) - position3.z) + ((position2.x + (vector8.x + vector8.x) - position3.x) * (position2.x + (vector8.x + vector8.x) - position3.x) + (position2.y + (vector8.y + vector8.y) - position3.y) * (position2.y + (vector8.y + vector8.y) - position3.y))) * vector9.x - position5.x,
					y = position2.y + (vector8.y + vector8.y) - position3.y + (position4.y + (float)global::System.Math.Sqrt((position2.z + (vector8.z + vector8.z) - position3.z) * (position2.z + (vector8.z + vector8.z) - position3.z) + ((position2.x + (vector8.x + vector8.x) - position3.x) * (position2.x + (vector8.x + vector8.x) - position3.x) + (position2.y + (vector8.y + vector8.y) - position3.y) * (position2.y + (vector8.y + vector8.y) - position3.y))) * vector9.y) - position5.y,
					z = position4.z + (float)global::System.Math.Sqrt((position2.z + (vector8.z + vector8.z) - position3.z) * (position2.z + (vector8.z + vector8.z) - position3.z) + ((position2.x + (vector8.x + vector8.x) - position3.x) * (position2.x + (vector8.x + vector8.x) - position3.x) + (position2.y + (vector8.y + vector8.y) - position3.y) * (position2.y + (vector8.y + vector8.y) - position3.y))) * vector9.z - position5.z
				});
				float w3 = quaternion3.w;
				float z11 = quaternion3.z;
				float x13 = quaternion3.x;
				num27 = quaternion3.y;
				num28 = x13;
				num29 = z11;
				num30 = w3;
			}
			float num43 = global::System.Math.Abs(num * num30 + (num2 * num29 + (num4 * num28 + num3 * num27)));
			float num44 = 1f;
			float num45 = num43;
			uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
			uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
			float num48;
			if (((num45 == num44) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | num47)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num47)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num46)) : ((!(num45 < num44)) ? num44 : num45)))))) > 0.999999f)
			{
				num48 = 0f;
			}
			else
			{
				float num49 = global::System.Math.Abs(num * num30 + (num2 * num29 + (num4 * num28 + num3 * num27)));
				float num50 = 1f;
				float num51 = num49;
				uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
				uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
				float num54 = global::ReSekai.Decompiler.NativeImports.acosf((num51 == num50) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | num53)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num53)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num52)) : ((!(num51 < num50)) ? num50 : num51))))));
				num48 = (num54 + num54) * 57.29578f;
			}
			float num55 = lookSpeedLate;
			if (num48 <= num55 * 30f)
			{
				num7 *= num48 / (num55 * 30f) * 0.9f + 0.1f;
			}
			if (!(num48 < num7))
			{
				global::UnityEngine.Quaternion quaternion4 = global::UnityEngine.Quaternion.Slerp(new global::UnityEngine.Quaternion
				{
					x = num4,
					y = num3,
					z = num2,
					w = num
				}, new global::UnityEngine.Quaternion
				{
					x = num28,
					y = num27,
					z = num29,
					w = num30
				}, global::System.Math.Abs(num7 / num48));
				float x14 = quaternion4.x;
				float y11 = quaternion4.y;
				float z12 = quaternion4.z;
				num30 = quaternion4.w;
				num29 = z12;
				num27 = y11;
				num28 = x14;
			}
			global::UnityEngine.Transform transform = lookSrcObject.transform;
			global::UnityEngine.Vector3 position6 = headObject.transform.position;
			global::UnityEngine.Vector3 forward8 = global::UnityEngine.Vector3.forward;
			global::UnityEngine.Vector3 vector10 = new global::UnityEngine.Quaternion
			{
				x = num28,
				y = num27,
				z = num29,
				w = num30
			} * forward8;
			transform.position = new global::UnityEngine.Vector3
			{
				x = position6.x + (vector10.x + vector10.x),
				y = position6.y + (vector10.y + vector10.y),
				z = position6.z + (vector10.z + vector10.z)
			};
			switch (lookControlMode)
			{
			case LOOK_CONTROL_MODE.GLOBAL:
			{
				global::UnityEngine.Vector3 forward10 = global::UnityEngine.Vector3.forward;
				prevLookVec = new global::UnityEngine.Quaternion
				{
					x = num28,
					y = num27,
					z = num29,
					w = num30
				} * forward10;
				break;
			}
			case LOOK_CONTROL_MODE.PARENT_RELATIVE:
			{
				global::UnityEngine.Transform parent = headObject.transform.parent;
				global::UnityEngine.Vector3 forward9 = global::UnityEngine.Vector3.forward;
				prevLookVec = parent.InverseTransformVector(new global::UnityEngine.Quaternion
				{
					x = num28,
					y = num27,
					z = num29,
					w = num30
				} * forward9);
				break;
			}
			}
			bool flag = isEnableEyeMove;
			isFirstLookUpdated = true;
			if (!flag)
			{
				return;
			}
			global::UnityEngine.Vector3 vector11 = headObject.transform.InverseTransformPoint(targetPosition);
			global::UnityEngine.Quaternion b = CalcEyeRotation(global::UnityEngine.Quaternion.Euler(0f, 0f, -90f) * vector11);
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float num56 = eyeMoveRotation.x;
			global::UnityEngine.Quaternion a = eyeMoveRotation;
			float num57 = eyeMoveRotation.y;
			float num58 = eyeMoveRotation.z;
			float w4 = eyeMoveRotation.w;
			float num59 = global::System.Math.Abs(b.w * w4 + (b.z * num58 + (b.x * num56 + b.y * num57)));
			float num60 = 1f;
			float num61 = num59;
			uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
			uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
			if (!(((num61 == num60) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | num63)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num63)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num62)) : ((!(num61 < num60)) ? num60 : num61)))))) > 0.999999f))
			{
				float num64 = lookSpeedLate;
				float num65 = global::System.Math.Abs(b.w * w4 + (b.z * num58 + (b.x * num56 + b.y * num57)));
				float num66 = 1f;
				float num67 = num65;
				uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
				uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num66);
				float num70 = global::ReSekai.Decompiler.NativeImports.acosf((num67 == num66) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | num69)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num69)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num68)) : ((!(num67 < num66)) ? num66 : num67))))));
				if ((num70 + num70) * 57.29578f == 0f)
				{
					endStartEyeMoveRotation = eyeMoveRotation;
					SetEyeMove(new global::UnityEngine.Quaternion
					{
						x = num56,
						y = num57,
						z = num58,
						w = w4
					});
					return;
				}
				if ((num70 + num70) * 57.29578f < deltaTime * 150f * num64)
				{
					eyeMoveRotation = b;
					float x15 = b.x;
					float y12 = b.y;
					float z13 = b.z;
					w4 = b.w;
					num58 = z13;
					num57 = y12;
					num56 = x15;
				}
				else
				{
					global::UnityEngine.Quaternion quaternion5 = (eyeMoveRotation = global::UnityEngine.Quaternion.Slerp(a, b, global::System.Math.Abs(deltaTime * 150f * num64 / ((num70 + num70) * 57.29578f))));
					float x16 = quaternion5.x;
					float y13 = quaternion5.y;
					float z14 = quaternion5.z;
					w4 = quaternion5.w;
					num58 = z14;
					num57 = y13;
					num56 = x16;
				}
			}
			endStartEyeMoveRotation = eyeMoveRotation;
			SetEyeMove(new global::UnityEngine.Quaternion
			{
				x = num56,
				y = num57,
				z = num58,
				w = w4
			});
		}

		private bool LookEndImpl()
		{
			float num = lookEndNowTime;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float num2 = reqAddTime;
			float num3 = lookEndTimeSec;
			global::UnityEngine.Animations.Rigging.MultiAimConstraint multiAimConstraint = this.multiAimConstraint;
			lookEndNowTime = num + (deltaTime + num2);
			if (!(num + (deltaTime + num2) >= num3))
			{
				multiAimConstraint.weight = global::UnityEngine.UIElements.Experimental.Easing.InOutSine(1f - (num + (deltaTime + num2)) / num3) * lookEndStartWeight;
				if (isEnableEyeMove)
				{
					SetEyeMove(eyeMoveRotation = global::UnityEngine.Quaternion.Slerp(endStartEyeMoveRotation, global::UnityEngine.Quaternion.identity, global::UnityEngine.UIElements.Experimental.Easing.InOutSine(lookEndNowTime / lookEndTimeSec)));
				}
			}
			else
			{
				multiAimConstraint.weight = 0f;
				if (isEnableEyeMove)
				{
					eyeMoveRotation = global::UnityEngine.Quaternion.identity;
					motionController.MoveEye(global::UnityEngine.Vector2.zero);
				}
			}
			return num + (deltaTime + num2) >= num3;
		}

		private global::UnityEngine.Vector3 GetLookTargetPosition()
		{
			float x;
			float y;
			float z;
			switch (lookTargetType)
			{
			default:
				global::CP.LogUtility.LogError("lookTargetTypeが不正です");
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
				break;
			case LOOK_TARGET_TYPE.ANGLE:
			{
				global::UnityEngine.Vector3 forward = parentObject.transform.forward;
				float num3;
				float num4;
				float num5;
				if ((float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + 0f)) > 1E-05f)
				{
					float num = forward.x / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + 0f));
					float num2 = 0f / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + 0f));
					num3 = forward.z / (float)global::System.Math.Sqrt(forward.z * forward.z + (forward.x * forward.x + 0f));
					num4 = num2;
					num5 = num;
				}
				else
				{
					num5 = global::UnityEngine.Vector3.zero.x;
					num4 = global::UnityEngine.Vector3.zero.y;
					num3 = global::UnityEngine.Vector3.zero.z;
				}
				if ((float)global::System.Math.Sqrt(num5 * num5 + num4 * num4 + num3 * num3) == 0f)
				{
					global::UnityEngine.Vector3 position = headObject.transform.position;
					global::UnityEngine.Vector3 forward2 = headObject.transform.forward;
					float num6 = position.x + forward2.x;
					float num7 = position.y + forward2.y;
					z = position.z + forward2.z;
					y = num7;
					x = num6;
					break;
				}
				float x2 = lookTargetAngle.x;
				float y2 = lookTargetAngle.y;
				global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(new global::UnityEngine.Vector3
				{
					x = y2 * (-(float)3.141592653589793 / 180f),
					y = x2 * ((float)3.141592653589793 / 180f)
				} * 57.29578f);
				global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = num5,
					y = num4,
					z = num3
				});
				global::UnityEngine.Vector3 position2 = headObject.transform.position;
				global::UnityEngine.Vector3 forward3 = global::UnityEngine.Vector3.forward;
				global::UnityEngine.Vector3 vector = new global::UnityEngine.Quaternion
				{
					x = quaternion.z * quaternion2.y + (quaternion.x * quaternion2.w + quaternion.w * quaternion2.x) - quaternion.y * quaternion2.z,
					y = quaternion.x * quaternion2.z + (quaternion.y * quaternion2.w + quaternion.w * quaternion2.y) - quaternion.z * quaternion2.x,
					z = quaternion.y * quaternion2.x + (quaternion.z * quaternion2.w + quaternion.w * quaternion2.z) - quaternion.x * quaternion2.y,
					w = quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z
				} * forward3;
				float num8 = position2.x + vector.x;
				float num9 = position2.y + vector.y;
				z = position2.z + vector.z;
				y = num9;
				x = num8;
				break;
			}
			case LOOK_TARGET_TYPE.POS:
			case LOOK_TARGET_TYPE.GAME_OBJECT:
				x = lookTargetPos.x;
				y = lookTargetPos.y;
				z = lookTargetPos.z;
				break;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		private bool UpdateGameObjectMode()
		{
			if (lookTargetType == LOOK_TARGET_TYPE.GAME_OBJECT)
			{
				if (!lookTargetGameObject.TryGetTarget(out var target))
				{
					return false;
				}
				if (!target)
				{
					return false;
				}
				switch (lookGameObjectState)
				{
				default:
					return true;
				case LOOK_GAME_OBJECT_STATE.FIRST_UPDATE:
					lookTargetPos = target.transform.position;
					lookGameObjectState = LOOK_GAME_OBJECT_STATE.LOOK;
					lookGameObjectKeepTimeSec = 0f;
					return true;
				case LOOK_GAME_OBJECT_STATE.LOOK:
				{
					global::UnityEngine.Vector3 position = target.transform.position;
					float x = lookTargetPos.x;
					float y = lookTargetPos.y;
					float z = lookTargetPos.z;
					if ((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + (position.z - z) * (position.z - z) <= 0.040000003f)
					{
						float num = lookGameObjectKeepTimeSec;
						float deltaTime = global::UnityEngine.Time.deltaTime;
						lookGameObjectKeepTimeSec = num + deltaTime;
						if (num + deltaTime >= 5f)
						{
							lookAngularVelocityAccelerationNowTimeSec = 0f;
							lookGameObjectKeepTimeSec = 0f;
						}
					}
					else
					{
						lookGameObjectKeepTimeSec = 0f;
					}
					float z3;
					if (!((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + (position.z - z) * (position.z - z) >= 0.09f))
					{
						float x2 = lookTargetPos.x;
						float y2 = lookTargetPos.y;
						float z2 = lookTargetPos.z;
						lookTargetPos.x = (position.x - x) * 0.1f + x2;
						lookTargetPos.y = (position.y - y) * 0.1f + y2;
						z3 = (position.z - z) * 0.1f + z2;
					}
					else
					{
						float num4;
						float num5;
						float num6;
						if ((float)global::System.Math.Sqrt((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + (position.z - z) * (position.z - z)) > 1E-05f)
						{
							float num2 = (position.x - x) / (float)global::System.Math.Sqrt((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + (position.z - z) * (position.z - z));
							float num3 = (position.y - y) / (float)global::System.Math.Sqrt((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + (position.z - z) * (position.z - z));
							num4 = (position.z - z) / (float)global::System.Math.Sqrt((position.x - x) * (position.x - x) + (position.y - y) * (position.y - y) + (position.z - z) * (position.z - z));
							num5 = num3;
							num6 = num2;
						}
						else
						{
							num6 = global::UnityEngine.Vector3.zero.x;
							num5 = global::UnityEngine.Vector3.zero.y;
							num4 = global::UnityEngine.Vector3.zero.z;
						}
						global::UnityEngine.Vector3 position2 = target.transform.position;
						lookTargetPos.x = position2.x + num6 * -0.3f;
						lookTargetPos.y = position2.y + num5 * -0.3f;
						z3 = position2.z + num4 * -0.3f;
					}
					lookTargetPos.z = z3;
					return true;
				}
				}
			}
			return false;
		}

		private float CalcStepLookSpeed()
		{
			float num = lookSpeedLate;
			float num2 = maxLookAngularVelocityPerSec;
			float num3 = initialLookAngularVelocityPerSec;
			float num4 = lookAngularVelocityAccelerationMaxTimeSec;
			float num5 = lookAngularVelocityAccelerationNowTimeSec;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float num6 = reqAddTime;
			if (!(num5 >= num4 / num))
			{
				lookAngularVelocityAccelerationNowTimeSec = num5 + (deltaTime + num6);
				return num2 * num * ((!(num5 + (deltaTime + num6) > num4 / num)) ? 0f : (num5 + (deltaTime + num6) - num4 / num)) + (num * num3 * (num5 + (deltaTime + num6) - ((!(num5 + (deltaTime + num6) > num4 / num)) ? 0f : (num5 + (deltaTime + num6) - num4 / num))) + (num5 + (deltaTime + num6) - ((!(num5 + (deltaTime + num6) > num4 / num)) ? 0f : (num5 + (deltaTime + num6) - num4 / num))) * ((num2 * num - num * num3) / (num4 / num) * 0.5f * (num5 + (deltaTime + num6) - ((!(num5 + (deltaTime + num6) > num4 / num)) ? 0f : (num5 + (deltaTime + num6) - num4 / num))))) - (num * num3 * num5 + num5 * (num5 * ((num2 * num - num * num3) / (num4 / num) * 0.5f)));
			}
			return num2 * num * (deltaTime + num6);
		}

		private void SetEyeMove(global::UnityEngine.Quaternion rotation)
		{
			global::UnityEngine.Vector3 yawPitch = GetYawPitch(rotation);
			float y;
			float x;
			if (!((float)global::System.Math.Sqrt(((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f * (((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f) + ((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f * (((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f)) > 1f))
			{
				float num = ((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f;
				y = ((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f;
				x = num;
			}
			else if ((float)global::System.Math.Sqrt(((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f * (((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f) + ((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f * (((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f)) > 1E-05f)
			{
				float num2 = ((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f / (float)global::System.Math.Sqrt(((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f * (((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f) + ((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f * (((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f));
				y = ((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f / (float)global::System.Math.Sqrt(((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f * (((((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) < -180f) ? (((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f)) + 360f) : ((!(yawPitch.y > 180f)) ? yawPitch.y : (yawPitch.y + -360f))) / 45f) + ((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f * (((((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) < -180f) ? (((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x)) + 360f) : ((!(yawPitch.x < -180f)) ? (-yawPitch.x) : (-360f - yawPitch.x))) / 45f));
				x = num2;
			}
			else
			{
				x = global::UnityEngine.Vector2.zero.x;
				y = global::UnityEngine.Vector2.zero.y;
			}
			motionController.MoveEye(new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			});
		}
	}
}
