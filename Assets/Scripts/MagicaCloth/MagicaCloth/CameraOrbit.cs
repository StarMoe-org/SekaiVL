using System;
using UnityEngine;
using UnityEngine.Events;

namespace MagicaCloth
{
	public class CameraOrbit : global::UnityEngine.MonoBehaviour
	{
		public enum MoveMode
		{
			None,
			UpDown,
			Free
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform cameraTransform;

		[global::UnityEngine.HeaderAttribute("Camera Target")]
		public global::UnityEngine.Transform cameraTarget;

		public global::UnityEngine.Vector3 cameraTargetPos;

		public global::UnityEngine.Vector3 cameraTargetOffset;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("Now Position")]
		private float cameraDist = 1.5f;

		[global::UnityEngine.SerializeField]
		private float cameraPitch = 21f;

		[global::UnityEngine.SerializeField]
		private float cameraYaw = 180f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("Parameter")]
		private float cameraDistHokanTime = 0.1f;

		[global::UnityEngine.SerializeField]
		private float cameraAngleHokanTime = 0.1f;

		[global::UnityEngine.SerializeField]
		private float cameraDistSpeed = 0.02f;

		[global::UnityEngine.SerializeField]
		private float cameraDistMax = 8f;

		[global::UnityEngine.SerializeField]
		private float cameraDistMin = 0.1f;

		[global::UnityEngine.SerializeField]
		private float cameraYawSpeed = 0.3f;

		[global::UnityEngine.SerializeField]
		private float cameraPitchSpeed = 0.3f;

		[global::UnityEngine.SerializeField]
		private float cameraMaxAngleSpeed = 100f;

		[global::UnityEngine.SerializeField]
		private float cameraPitchMax = 89f;

		[global::UnityEngine.SerializeField]
		private float cameraPitchMin = -89f;

		[global::UnityEngine.SerializeField]
		private MoveMode moveMode = MoveMode.Free;

		[global::UnityEngine.SerializeField]
		private float moveSpeed = 0.002f;

		private float setCameraDist;

		private float setCameraPitch;

		private float setCameraYaw;

		private float cameraDistVelocity;

		private float cameraPitchVelocity;

		private float cameraYawVelocity;

		private void Start()
		{
			if (cameraTransform == null)
			{
				global::UnityEngine.Camera component = GetComponent<global::UnityEngine.Camera>();
				if ((bool)component)
				{
					cameraTransform = component.transform;
				}
			}
			if (cameraTransform == null)
			{
				enabled = false;
			}
			float num = cameraDist;
			float num2 = cameraPitch;
			float num3 = cameraYaw;
			setCameraDist = num;
			setCameraPitch = num2;
			setCameraYaw = num3;
		}

		private void OnEnable()
		{
			global::System.Delegate obj = global::System.Delegate.Combine(SimpleInputManager.OnTouchMove, new global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2>(OnTouchMove));
			if (obj is not null)
			{
				if (!(obj is global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2> onTouchMove))
				{
					throw new global::System.InvalidCastException();
				}
				SimpleInputManager.OnTouchMove = onTouchMove;
				if (!(obj is global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2>))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				SimpleInputManager.OnTouchMove = null;
			}
			global::System.Delegate obj2 = global::System.Delegate.Combine(SimpleInputManager.OnDoubleTouchMove, new global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2>(OnDoubleTouchMove));
			if (obj2 is not null)
			{
				if (!(obj2 is global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2> onDoubleTouchMove))
				{
					throw new global::System.InvalidCastException();
				}
				SimpleInputManager.OnDoubleTouchMove = onDoubleTouchMove;
				if (!(obj2 is global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2>))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				SimpleInputManager.OnDoubleTouchMove = null;
			}
			global::System.Delegate obj3 = global::System.Delegate.Combine(SimpleInputManager.OnTouchPinch, new global::UnityEngine.Events.UnityAction<float, float>(OnTouchPinch));
			if (obj3 is not null)
			{
				if (!(obj3 is global::UnityEngine.Events.UnityAction<float, float> onTouchPinch))
				{
					throw new global::System.InvalidCastException();
				}
				SimpleInputManager.OnTouchPinch = onTouchPinch;
				if (obj3 is global::UnityEngine.Events.UnityAction<float, float>)
				{
					return;
				}
				throw new global::System.InvalidCastException();
			}
			SimpleInputManager.OnTouchPinch = null;
			return;
		}

		private void OnDisable()
		{
			global::System.Delegate obj = global::System.Delegate.Remove(SimpleInputManager.OnTouchMove, new global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2>(OnTouchMove));
			if (obj is not null)
			{
				if (!(obj is global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2> onTouchMove))
				{
					throw new global::System.InvalidCastException();
				}
				SimpleInputManager.OnTouchMove = onTouchMove;
				if (!(obj is global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2>))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				SimpleInputManager.OnTouchMove = null;
			}
			global::System.Delegate obj2 = global::System.Delegate.Remove(SimpleInputManager.OnDoubleTouchMove, new global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2>(OnDoubleTouchMove));
			if (obj2 is not null)
			{
				if (!(obj2 is global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2> onDoubleTouchMove))
				{
					throw new global::System.InvalidCastException();
				}
				SimpleInputManager.OnDoubleTouchMove = onDoubleTouchMove;
				if (!(obj2 is global::UnityEngine.Events.UnityAction<int, global::UnityEngine.Vector2, global::UnityEngine.Vector2, global::UnityEngine.Vector2>))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				SimpleInputManager.OnDoubleTouchMove = null;
			}
			global::System.Delegate obj3 = global::System.Delegate.Remove(SimpleInputManager.OnTouchPinch, new global::UnityEngine.Events.UnityAction<float, float>(OnTouchPinch));
			if (obj3 is not null)
			{
				if (!(obj3 is global::UnityEngine.Events.UnityAction<float, float> onTouchPinch))
				{
					throw new global::System.InvalidCastException();
				}
				SimpleInputManager.OnTouchPinch = onTouchPinch;
				if (obj3 is global::UnityEngine.Events.UnityAction<float, float>)
				{
					return;
				}
				throw new global::System.InvalidCastException();
			}
			SimpleInputManager.OnTouchPinch = null;
			return;
		}

		private void LateUpdate()
		{
			updateCamera();
		}

		private void updateCamera()
		{
			if (cameraTransform == null)
			{
				return;
			}
			if ((bool)cameraTarget)
			{
				cameraTargetPos = cameraTarget.position;
			}
			float num = global::UnityEngine.Mathf.SmoothDamp(cameraDist, setCameraDist, smoothTime: cameraDistHokanTime, deltaTime: global::UnityEngine.Time.deltaTime, currentVelocity: ref cameraDistVelocity, maxSpeed: float.PositiveInfinity);
			float num2 = cameraPitch;
			float num3 = setCameraPitch;
			float smoothTime = cameraAngleHokanTime;
			cameraDist = num;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float num9;
			if (!(num3 - num2 + (float)global::System.Math.Floor((num3 - num2) / 360f) * -360f < 0f))
			{
				float num4 = num3 - num2 + (float)global::System.Math.Floor((num3 - num2) / 360f) * -360f;
				float num5 = 360f;
				float num6 = num4;
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				num9 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
			}
			else
			{
				num9 = 0f;
			}
			float num16;
			if (num9 > 180f)
			{
				float num15;
				if (!(num3 - num2 + (float)global::System.Math.Floor((num3 - num2) / 360f) * -360f < 0f))
				{
					float num10 = num3 - num2 + (float)global::System.Math.Floor((num3 - num2) / 360f) * -360f;
					float num11 = 360f;
					float num12 = num10;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
				}
				else
				{
					num15 = 0f;
				}
				num16 = num15 + -360f;
			}
			else if (!(num3 - num2 + (float)global::System.Math.Floor((num3 - num2) / 360f) * -360f < 0f))
			{
				float num17 = num3 - num2 + (float)global::System.Math.Floor((num3 - num2) / 360f) * -360f;
				float num18 = 360f;
				float num19 = num17;
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				num16 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 < num18)) ? num18 : num19))))));
			}
			else
			{
				num16 = 0f;
			}
			float num22 = global::UnityEngine.Mathf.SmoothDamp(num2, num2 + num16, ref cameraPitchVelocity, smoothTime, float.PositiveInfinity, deltaTime);
			float num23 = cameraYaw;
			float num24 = setCameraYaw;
			float smoothTime2 = cameraAngleHokanTime;
			cameraPitch = num22;
			float deltaTime2 = global::UnityEngine.Time.deltaTime;
			float num30;
			if (!(num24 - num23 + (float)global::System.Math.Floor((num24 - num23) / 360f) * -360f < 0f))
			{
				float num25 = num24 - num23 + (float)global::System.Math.Floor((num24 - num23) / 360f) * -360f;
				float num26 = 360f;
				float num27 = num25;
				uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
				num30 = ((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(num27 < num26)) ? num26 : num27))))));
			}
			else
			{
				num30 = 0f;
			}
			float num37;
			if (num30 > 180f)
			{
				float num36;
				if (!(num24 - num23 + (float)global::System.Math.Floor((num24 - num23) / 360f) * -360f < 0f))
				{
					float num31 = num24 - num23 + (float)global::System.Math.Floor((num24 - num23) / 360f) * -360f;
					float num32 = 360f;
					float num33 = num31;
					uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
					uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
					num36 = ((num33 == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : ((!(num33 < num32)) ? num32 : num33))))));
				}
				else
				{
					num36 = 0f;
				}
				num37 = num36 + -360f;
			}
			else if (!(num24 - num23 + (float)global::System.Math.Floor((num24 - num23) / 360f) * -360f < 0f))
			{
				float num38 = num24 - num23 + (float)global::System.Math.Floor((num24 - num23) / 360f) * -360f;
				float num39 = 360f;
				float num40 = num38;
				uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
				uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
				num37 = ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : ((!(num40 < num39)) ? num39 : num40))))));
			}
			else
			{
				num37 = 0f;
			}
			float num43 = global::UnityEngine.Mathf.SmoothDamp(num23, num23 + num37, ref cameraYawVelocity, smoothTime2, float.PositiveInfinity, deltaTime2);
			float num44 = cameraPitch;
			cameraYaw = num43;
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(num44, num43, 0f);
			global::UnityEngine.Quaternion rotation = base.transform.rotation;
			float num45 = cameraDist;
			global::UnityEngine.Vector3 vector = new global::UnityEngine.Quaternion
			{
				x = quaternion.z * rotation.y + (quaternion.x * rotation.w + quaternion.w * rotation.x) - quaternion.y * rotation.z,
				y = quaternion.x * rotation.z + (quaternion.y * rotation.w + quaternion.w * rotation.y) - quaternion.z * rotation.x,
				z = quaternion.y * rotation.x + (quaternion.z * rotation.w + quaternion.w * rotation.z) - quaternion.x * rotation.y,
				w = quaternion.w * rotation.w - quaternion.x * rotation.x - quaternion.y * rotation.y - quaternion.z * rotation.z
			} * new global::UnityEngine.Vector3
			{
				z = -num45
			};
			global::UnityEngine.Transform transform = cameraTransform;
			float x = cameraTargetPos.x;
			float y = cameraTargetPos.y;
			float z = cameraTargetPos.z;
			float x2 = cameraTargetOffset.x;
			float y2 = cameraTargetOffset.y;
			float z2 = cameraTargetOffset.z;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = vector.x + (x + x2),
				y = vector.y + (y + y2),
				z = vector.z + (z + z2)
			};
			global::UnityEngine.Vector3 position = cameraTransform.position;
			global::UnityEngine.Quaternion rotation2 = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = x + x2 - position.x,
				y = y + y2 - position.y,
				z = z + z2 - position.z
			});
			cameraTransform.rotation = rotation2;
		}

		private void updatePitchYaw(global::UnityEngine.Vector2 speed)
		{
			float num = cameraYawSpeed;
			float num2 = cameraPitchSpeed;
			float num3 = setCameraPitch;
			float num4 = setCameraYaw;
			float num5 = cameraPitchMax;
			float num6 = cameraPitchMin;
			setCameraPitch = ((num3 - speed.y * num2 < num6) ? num6 : ((!(num3 - speed.y * num2 > num5)) ? (num3 - speed.y * num2) : num5));
			setCameraYaw = num4 + speed.x * num;
		}

		private void updateOffset(global::UnityEngine.Vector2 speed)
		{
			if (!(cameraTransform == null))
			{
				switch (moveMode)
				{
				case MoveMode.UpDown:
				{
					float num3 = moveSpeed;
					float y2 = cameraTargetOffset.y;
					cameraTargetOffset.y = y2 - speed.y * num3;
					break;
				}
				case MoveMode.Free:
				{
					global::UnityEngine.Vector3 up = cameraTransform.up;
					global::UnityEngine.Transform transform = cameraTransform;
					float num = moveSpeed;
					global::UnityEngine.Vector3 right = transform.right;
					float num2 = moveSpeed;
					float x = cameraTargetOffset.x;
					float y = cameraTargetOffset.y;
					float z = cameraTargetOffset.z;
					cameraTargetOffset = new global::UnityEngine.Vector3
					{
						x = x + (up.x * -speed.y * num + right.x * -speed.x * num2),
						y = y + (up.y * -speed.y * num + right.y * -speed.x * num2),
						z = z + (num * (up.z * -speed.y) - num2 * (right.z * speed.x))
					};
					break;
				}
				}
			}
		}

		private void updateZoom(float speed)
		{
			float num = cameraDistMax;
			float num2 = cameraDistMin;
			float num3 = cameraDistSpeed;
			float num4 = setCameraDist;
			float num5;
			if (num2 == num || (num4 - num2) / (num - num2) < 0f)
			{
				num5 = 0.1f;
			}
			else
			{
				if ((num4 - num2) / (num - num2) > 1f)
				{
					num5 = 1f;
				}
				else
				{
					if ((num4 - num2) / (num - num2) < 0.1f)
					{
						num5 = 0.1f;
						goto IL_0102;
					}
					num5 = (num4 - num2) / (num - num2);
				}
			}
			IL_0102:
			setCameraDist = ((num4 - num3 * speed * num5 < num2) ? num2 : ((!(num4 - num3 * speed * num5 > num)) ? (num4 - num3 * speed * num5) : num));
		}

		private void OnTouchMove(int fid, global::UnityEngine.Vector2 screenPos, global::UnityEngine.Vector2 screenVelocity, global::UnityEngine.Vector2 cmVelocity)
		{
			float deltaTime = global::UnityEngine.Time.deltaTime;
			switch (fid)
			{
			case 2:
				updateOffset(new global::UnityEngine.Vector2
				{
					x = screenVelocity.x * (deltaTime * 60f),
					y = screenVelocity.y * (deltaTime * 60f)
				});
				break;
			case 0:
			{
				float num = cameraMaxAngleSpeed;
				float num3;
				float num4;
				if (!(screenVelocity.x * (deltaTime * 60f) * (screenVelocity.x * (deltaTime * 60f)) + screenVelocity.y * (deltaTime * 60f) * (screenVelocity.y * (deltaTime * 60f)) > num * num))
				{
					float num2 = screenVelocity.y * (deltaTime * 60f);
					num3 = screenVelocity.x * (deltaTime * 60f);
					num4 = num2;
				}
				else
				{
					float num5 = screenVelocity.y * (deltaTime * 60f) / (float)global::System.Math.Sqrt(screenVelocity.x * (deltaTime * 60f) * (screenVelocity.x * (deltaTime * 60f)) + screenVelocity.y * (deltaTime * 60f) * (screenVelocity.y * (deltaTime * 60f))) * num;
					num3 = screenVelocity.x * (deltaTime * 60f) / (float)global::System.Math.Sqrt(screenVelocity.x * (deltaTime * 60f) * (screenVelocity.x * (deltaTime * 60f)) + screenVelocity.y * (deltaTime * 60f) * (screenVelocity.y * (deltaTime * 60f))) * num;
					num4 = num5;
				}
				float num6 = cameraYawSpeed;
				float num7 = cameraPitchSpeed;
				float num8 = setCameraPitch;
				float num9 = setCameraYaw;
				float num10 = cameraPitchMax;
				float num11 = cameraPitchMin;
				setCameraPitch = ((num8 - num4 * num7 < num11) ? num11 : ((!(num8 - num4 * num7 > num10)) ? (num8 - num4 * num7) : num10));
				setCameraYaw = num9 + num3 * num6;
				break;
			}
			}
		}

		private void OnDoubleTouchMove(int fid, global::UnityEngine.Vector2 screenPos, global::UnityEngine.Vector2 screenVelocity, global::UnityEngine.Vector2 cmVelocity)
		{
			if (CreateSingleton<SimpleInputManager>.Instance is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (global::UnityEngine.Input.touchCount >= 3)
			{
				updateOffset(screenVelocity);
			}
		}

		private void OnTouchPinch(float speedscr, float speedcm)
		{
			if (CreateSingleton<SimpleInputManager>.Instance is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (global::UnityEngine.Input.touchCount <= 2)
			{
				updateZoom(speedcm);
			}
		}
	}
}
