using System;
using ReSekai.Decompiler;
using Sekai.Core;
using Sekai.Core.Rendering;
using UnityEngine;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.ExecuteAlways]
	public class CharacterMonitorCamera : global::UnityEngine.MonoBehaviour
	{
		private const float MAX_FOV = 60f;

		private const float MIN_FOV = 5f;

		private const int DISABLE_CHARACTER_ID = -1;

		private const float PERLIN_NOISE_OFFSET = 0.5f;

		private static readonly global::UnityEngine.Vector3 CHARACTER_HEAD_OFFSET = new global::UnityEngine.Vector3
		{
			y = 0.078f
		};

		private global::UnityEngine.Vector3 _nowTargetPosition;

		private global::UnityEngine.Vector3 _cameraPositionVelocity;

		private bool _isCameraParamsChanged;

		private int _textureWidth;

		private int _textureHeight;

		private global::UnityEngine.Camera _renderCamera;

		private global::UnityEngine.RenderTexture _renderTexture;

		private global::UnityEngine.Transform _stageRoot;

		private global::UnityEngine.Transform _characterRoot;

		[global::UnityEngine.HideInInspector]
		public int CharacterId;

		public float ShakeAmount { get; set; } = 0.045f;

		public float ShakeFrequency { get; set; } = 0.3f;

		public float FollowBufferNear { get; set; } = 0.5f;

		public float FollowBufferFar { get; set; } = 1f;

		public float CameraDelayNear { get; set; } = 0.1f;

		public float CameraDelayFar { get; set; } = 0.2f;

		public float CameraDelayLimitDistanceNear { get; set; } = 0.12f;

		public float CameraDelayLimitDistanceFar { get; set; } = 5f;

		public float FollowSpeedX { get; set; } = 0.3f;

		public float FollowSpeedY { get; set; } = 0.1f;

		public float FollowSpeedZ { get; set; } = 0.2f;

		private int _previousCharacterId = -1;

		public float MaxSpeed { get; set; }

		public float Fov { get; set; }

		public float NearClipPlane { get; set; }

		public float FarClipPlane { get; set; }

		public float Aspect { get; set; }

		public bool IsDisableDelayedFollow { get; set; }

		public bool IsHeadTracking { get; set; }

		public global::UnityEngine.Transform StageRoot => _stageRoot;

		public global::UnityEngine.Texture Texture => _renderTexture;

		public global::UnityEngine.Vector3 CameraOffset { get; set; }

		public global::UnityEngine.Vector3 TargetOffset { get; set; }

		public void Setup(global::UnityEngine.Transform stageRoot, global::UnityEngine.Transform characterRoot, int width, int height)
		{
			_textureWidth = width;
			_textureHeight = height;
			_renderTexture = new global::UnityEngine.RenderTexture(width, height, 24);
			bool flag = _renderTexture.Create();
			_renderCamera = GetComponent<global::UnityEngine.Camera>();
			if (!(_renderCamera == null))
			{
				_renderCamera.targetTexture = _renderTexture;
				_stageRoot = stageRoot;
				_characterRoot = characterRoot;
				CharacterId = -1;
				transform.position = new global::UnityEngine.Vector3
				{
					y = 2.5f,
					z = 5f
				};
				transform.forward = new global::UnityEngine.Vector3
				{
					y = -0.19611613f,
					z = -0.9805807f
				};
				Fov = 60f;
				NearClipPlane = 0.5f;
				FarClipPlane = 100f;
				Aspect = 1.7777778f;
			}
		}

		public void Dispose()
		{
			if (_renderTexture != null)
			{
				_renderTexture.Release();
			}
		}

		public void UpdateCamera()
		{
			if (_renderCamera == null)
			{
				return;
			}
			int characterId = CharacterId;
			if (characterId == -1)
			{
				return;
			}
			global::UnityEngine.Vector3 characterPosition = GetCharacterPosition(characterId);
			float x = TargetOffset.x;
			float y = TargetOffset.y;
			float z = TargetOffset.z;
			if ((characterPosition.z + z) * (characterPosition.z + z) + ((characterPosition.x + x) * (characterPosition.x + x) + (characterPosition.y + y) * (characterPosition.y + y)) < 9.9999994E-11f)
			{
				return;
			}
			int characterId2 = CharacterId;
			if (_previousCharacterId == characterId2 && !_isCameraParamsChanged && !IsDisableDelayedFollow)
			{
				float num = Fov;
				float zoomRate;
				if (!(num < 5f))
				{
					float num2 = 60f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					zoomRate = (((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3)))))) + -5f) / 55f;
				}
				else
				{
					zoomRate = 0f;
				}
				global::UnityEngine.Vector3 vector = CalcTargetPosition(zoomRate, new global::UnityEngine.Vector3
				{
					x = characterPosition.x + x,
					y = characterPosition.y + y,
					z = characterPosition.z + z
				});
				float x2 = CameraOffset.x;
				float y2 = CameraOffset.y;
				_nowTargetPosition.x = vector.x;
				_nowTargetPosition.y = vector.y;
				float z2 = CameraOffset.z;
				_nowTargetPosition.z = vector.z;
				float num6 = global::UnityEngine.Mathf.PerlinNoise(global::UnityEngine.Time.time * ShakeFrequency, 0f);
				float num7 = ShakeAmount;
				float num8 = global::UnityEngine.Mathf.PerlinNoise(0f, global::UnityEngine.Time.time * ShakeFrequency);
				float num9 = ShakeAmount;
				float num10 = FollowSpeedX;
				float num11 = global::ReSekai.Decompiler.NativeImports.expf(global::UnityEngine.Time.deltaTime * -num10);
				global::UnityEngine.Vector3 position = base.transform.position;
				float num12 = FollowSpeedY;
				float num13 = global::ReSekai.Decompiler.NativeImports.expf(global::UnityEngine.Time.deltaTime * -num12);
				global::UnityEngine.Vector3 position2 = base.transform.position;
				float num14 = FollowSpeedZ;
				float num15 = global::ReSekai.Decompiler.NativeImports.expf(global::UnityEngine.Time.deltaTime * -num14);
				global::UnityEngine.Vector3 position3 = base.transform.position;
				global::UnityEngine.Vector3 position4 = base.transform.position;
				global::UnityEngine.Transform transform = base.transform;
				global::UnityEngine.Vector3 position5 = default;
				float x3 = position.x;
				float num21;
				if (!(1f - num11 < 0f))
				{
					float num16 = 1f - num11;
					float num17 = 1f;
					float num18 = num16;
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
				}
				else
				{
					num21 = 0f;
				}
				position5.x = x3 + num21 * (vector.x + x2 + (num6 + -0.5f) * num7 - position.x);
				float y3 = position2.y;
				float num27;
				if (!(1f - num13 < 0f))
				{
					float num22 = 1f - num13;
					float num23 = 1f;
					float num24 = num22;
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					num27 = ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 < num23)) ? num23 : num24))))));
				}
				else
				{
					num27 = 0f;
				}
				position5.y = y3 + num27 * (vector.y + y2 + (num8 + -0.5f) * num9 - position2.y);
				float z3 = position3.z;
				float num33;
				if (!(1f - num15 < 0f))
				{
					float num28 = 1f - num15;
					float num29 = 1f;
					float num30 = num28;
					uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
					num33 = ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 < num29)) ? num29 : num30))))));
				}
				else
				{
					num33 = 0f;
				}
				position5.z = z3 + num33 * (vector.z + z2 - position3.z);
				transform.position = position5;
				UpdateCameraRotation(new global::UnityEngine.Vector3
				{
					x = characterPosition.x + x,
					y = characterPosition.y + y,
					z = characterPosition.z + z
				});
			}
			else
			{
				_isCameraParamsChanged = false;
				_previousCharacterId = characterId2;
				_nowTargetPosition = new global::UnityEngine.Vector3
				{
					x = characterPosition.x + x,
					y = characterPosition.y + y,
					z = characterPosition.z + z
				};
				global::UnityEngine.Transform transform2 = base.transform;
				if (transform2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				float z4 = _nowTargetPosition.z;
				float z5 = CameraOffset.z;
				float x4 = _nowTargetPosition.x;
				float y4 = _nowTargetPosition.y;
				float x5 = CameraOffset.x;
				float y5 = CameraOffset.y;
				transform2.position = new global::UnityEngine.Vector3
				{
					x = x4 + x5,
					y = y4 + y5,
					z = z4 + z5
				};
				global::UnityEngine.Transform transform3 = base.transform;
				global::UnityEngine.Vector3 position6 = base.transform.position;
				float z6;
				float y6;
				float x6;
				if ((float)global::System.Math.Sqrt((characterPosition.z + z - position6.z) * (characterPosition.z + z - position6.z) + ((characterPosition.x + x - position6.x) * (characterPosition.x + x - position6.x) + (characterPosition.y + y - position6.y) * (characterPosition.y + y - position6.y))) > 1E-05f)
				{
					float num34 = (characterPosition.x + x - position6.x) / (float)global::System.Math.Sqrt((characterPosition.z + z - position6.z) * (characterPosition.z + z - position6.z) + ((characterPosition.x + x - position6.x) * (characterPosition.x + x - position6.x) + (characterPosition.y + y - position6.y) * (characterPosition.y + y - position6.y)));
					float num35 = (characterPosition.y + y - position6.y) / (float)global::System.Math.Sqrt((characterPosition.z + z - position6.z) * (characterPosition.z + z - position6.z) + ((characterPosition.x + x - position6.x) * (characterPosition.x + x - position6.x) + (characterPosition.y + y - position6.y) * (characterPosition.y + y - position6.y)));
					z6 = (characterPosition.z + z - position6.z) / (float)global::System.Math.Sqrt((characterPosition.z + z - position6.z) * (characterPosition.z + z - position6.z) + ((characterPosition.x + x - position6.x) * (characterPosition.x + x - position6.x) + (characterPosition.y + y - position6.y) * (characterPosition.y + y - position6.y)));
					y6 = num35;
					x6 = num34;
				}
				else
				{
					x6 = global::UnityEngine.Vector3.zero.x;
					y6 = global::UnityEngine.Vector3.zero.y;
					z6 = global::UnityEngine.Vector3.zero.z;
				}
				transform3.forward = new global::UnityEngine.Vector3
				{
					x = x6,
					y = y6,
					z = z6
				};
			}
			_renderCamera.fieldOfView = Fov;
			_renderCamera.nearClipPlane = NearClipPlane;
			_renderCamera.farClipPlane = FarClipPlane;
			_renderCamera.aspect = Aspect;
		}

		private global::UnityEngine.Vector3 CalcTargetPosition(float zoomRate, global::UnityEngine.Vector3 cameraTargetPosition)
		{
			float num = CameraDelayLimitDistanceNear;
			float num2 = CameraDelayLimitDistanceFar;
			float num3 = _nowTargetPosition.x;
			float num4 = _nowTargetPosition.y;
			float num5 = _nowTargetPosition.z;
			float num6 = FollowBufferNear;
			float num7 = FollowBufferFar;
			float num8 = CameraDelayNear;
			float num9 = CameraDelayFar;
			float num10 = (num3 - cameraTargetPosition.x) * (num3 - cameraTargetPosition.x) + (num4 - cameraTargetPosition.y) * (num4 - cameraTargetPosition.y) + (num5 - cameraTargetPosition.z) * (num5 - cameraTargetPosition.z);
			float num14;
			if (!(zoomRate < 0f))
			{
				float num11 = 1f;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				num14 = ((zoomRate == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(zoomRate < num11)) ? num11 : zoomRate))))));
			}
			else
			{
				num14 = 0f;
			}
			float num15 = num + num14 * (num2 - num);
			float num19;
			if (!(zoomRate < 0f))
			{
				float num16 = 1f;
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				num19 = ((zoomRate == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(zoomRate < num16)) ? num16 : zoomRate))))));
			}
			else
			{
				num19 = 0f;
			}
			float num23;
			float num24;
			float num25;
			float num26;
			if (!(num10 >= num15 * (num + num19 * (num2 - num))))
			{
				float num20 = (num3 - cameraTargetPosition.x) * (num3 - cameraTargetPosition.x) + (num4 - cameraTargetPosition.y) * (num4 - cameraTargetPosition.y) + (num5 - cameraTargetPosition.z) * (num5 - cameraTargetPosition.z);
				float num21 = num3 - cameraTargetPosition.x;
				float num22 = num4 - cameraTargetPosition.y;
				num23 = num5 - cameraTargetPosition.z;
				num24 = num22;
				num25 = num21;
				num26 = num20;
			}
			else
			{
				float num29;
				float num30;
				float num31;
				if ((float)global::System.Math.Sqrt((num3 - cameraTargetPosition.x) * (num3 - cameraTargetPosition.x) + (num4 - cameraTargetPosition.y) * (num4 - cameraTargetPosition.y) + (num5 - cameraTargetPosition.z) * (num5 - cameraTargetPosition.z)) > 1E-05f)
				{
					float num27 = (num5 - cameraTargetPosition.z) / (float)global::System.Math.Sqrt((num3 - cameraTargetPosition.x) * (num3 - cameraTargetPosition.x) + (num4 - cameraTargetPosition.y) * (num4 - cameraTargetPosition.y) + (num5 - cameraTargetPosition.z) * (num5 - cameraTargetPosition.z));
					float num28 = (num3 - cameraTargetPosition.x) / (float)global::System.Math.Sqrt((num3 - cameraTargetPosition.x) * (num3 - cameraTargetPosition.x) + (num4 - cameraTargetPosition.y) * (num4 - cameraTargetPosition.y) + (num5 - cameraTargetPosition.z) * (num5 - cameraTargetPosition.z));
					num29 = (num4 - cameraTargetPosition.y) / (float)global::System.Math.Sqrt((num3 - cameraTargetPosition.x) * (num3 - cameraTargetPosition.x) + (num4 - cameraTargetPosition.y) * (num4 - cameraTargetPosition.y) + (num5 - cameraTargetPosition.z) * (num5 - cameraTargetPosition.z));
					num30 = num28;
					num31 = num27;
				}
				else
				{
					num30 = global::UnityEngine.Vector3.zero.x;
					num29 = global::UnityEngine.Vector3.zero.y;
					num31 = global::UnityEngine.Vector3.zero.z;
				}
				float z = cameraTargetPosition.z;
				float num35;
				if (!(zoomRate < 0f))
				{
					float num32 = 1f;
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
					num35 = ((zoomRate == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(zoomRate < num32)) ? num32 : zoomRate))))));
				}
				else
				{
					num35 = 0f;
				}
				float num36 = z + (num + num35 * (num2 - num)) * num31 - cameraTargetPosition.z;
				float z2 = cameraTargetPosition.z;
				float num40;
				if (!(zoomRate < 0f))
				{
					float num37 = 1f;
					uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
					num40 = ((zoomRate == num37) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(zoomRate < num37)) ? num37 : zoomRate))))));
				}
				else
				{
					num40 = 0f;
				}
				float num41 = num36 * (z2 + (num + num40 * (num2 - num)) * num31 - cameraTargetPosition.z);
				float x = cameraTargetPosition.x;
				float num42 = num30;
				float num46;
				if (!(zoomRate < 0f))
				{
					float num43 = 1f;
					uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
					num46 = ((zoomRate == num43) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : ((!(zoomRate < num43)) ? num43 : zoomRate))))));
				}
				else
				{
					num46 = 0f;
				}
				float num47 = x + num42 * (num + num46 * (num2 - num)) - cameraTargetPosition.x;
				float x2 = cameraTargetPosition.x;
				float num48 = num30;
				float num52;
				if (!(zoomRate < 0f))
				{
					float num49 = 1f;
					uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
					num52 = ((zoomRate == num49) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | num51)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : ((!(zoomRate < num49)) ? num49 : zoomRate))))));
				}
				else
				{
					num52 = 0f;
				}
				float num53 = num47 * (x2 + num48 * (num + num52 * (num2 - num)) - cameraTargetPosition.x);
				float y = cameraTargetPosition.y;
				float num54 = num29;
				float num58;
				if (!(zoomRate < 0f))
				{
					float num55 = 1f;
					uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
					num58 = ((zoomRate == num55) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | num57)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : ((!(zoomRate < num55)) ? num55 : zoomRate))))));
				}
				else
				{
					num58 = 0f;
				}
				float num59 = y + num54 * (num + num58 * (num2 - num)) - cameraTargetPosition.y;
				float y2 = cameraTargetPosition.y;
				float num60 = num29;
				float num64;
				if (!(zoomRate < 0f))
				{
					float num61 = 1f;
					uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
					num64 = ((zoomRate == num61) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | num63)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : ((!(zoomRate < num61)) ? num61 : zoomRate))))));
				}
				else
				{
					num64 = 0f;
				}
				float num65 = num41 + (num53 + num59 * (y2 + num60 * (num + num64 * (num2 - num)) - cameraTargetPosition.y));
				float x3 = cameraTargetPosition.x;
				float num66 = num30;
				float num70;
				if (!(zoomRate < 0f))
				{
					float num67 = 1f;
					uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
					num70 = ((zoomRate == num67) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | num69)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : ((!(zoomRate < num67)) ? num67 : zoomRate))))));
				}
				else
				{
					num70 = 0f;
				}
				float num71 = x3 + num66 * (num + num70 * (num2 - num));
				float y3 = cameraTargetPosition.y;
				float num72 = num29;
				float num76;
				if (!(zoomRate < 0f))
				{
					float num73 = 1f;
					uint num74 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num75 = (uint)global::System.BitConverter.SingleToInt32Bits(num73);
					num76 = ((zoomRate == num73) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | num75)) : (((num74 & 0x7FFFFFFF) > 2139095040 && (num74 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040 && (num75 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : ((!(zoomRate < num73)) ? num73 : zoomRate))))));
				}
				else
				{
					num76 = 0f;
				}
				float num77 = y3 + num72 * (num + num76 * (num2 - num));
				float z3 = cameraTargetPosition.z;
				float num81;
				if (!(zoomRate < 0f))
				{
					float num78 = 1f;
					uint num79 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num80 = (uint)global::System.BitConverter.SingleToInt32Bits(num78);
					num81 = ((zoomRate == num78) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | num80)) : (((num79 & 0x7FFFFFFF) > 2139095040 && (num79 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : (((num80 & 0x7FFFFFFF) > 2139095040 && (num80 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : (((num79 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num79 | 0x400000)) : (((num80 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : ((!(zoomRate < num78)) ? num78 : zoomRate))))));
				}
				else
				{
					num81 = 0f;
				}
				float num82 = z3 + (num + num81 * (num2 - num)) * num31;
				float x4 = cameraTargetPosition.x;
				float num83 = num30;
				float num87;
				if (!(zoomRate < 0f))
				{
					float num84 = 1f;
					uint num85 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num86 = (uint)global::System.BitConverter.SingleToInt32Bits(num84);
					num87 = ((zoomRate == num84) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | num86)) : (((num85 & 0x7FFFFFFF) > 2139095040 && (num85 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : (((num86 & 0x7FFFFFFF) > 2139095040 && (num86 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num85 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num85 | 0x400000)) : (((num86 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : ((!(zoomRate < num84)) ? num84 : zoomRate))))));
				}
				else
				{
					num87 = 0f;
				}
				float num88 = x4 + num83 * (num + num87 * (num2 - num)) - cameraTargetPosition.x;
				float y4 = cameraTargetPosition.y;
				float num89 = num29;
				float num93;
				if (!(zoomRate < 0f))
				{
					float num90 = 1f;
					uint num91 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num92 = (uint)global::System.BitConverter.SingleToInt32Bits(num90);
					num93 = ((zoomRate == num90) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | num92)) : (((num91 & 0x7FFFFFFF) > 2139095040 && (num91 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040 && (num92 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : (((num91 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : ((!(zoomRate < num90)) ? num90 : zoomRate))))));
				}
				else
				{
					num93 = 0f;
				}
				float num94 = y4 + num89 * (num + num93 * (num2 - num)) - cameraTargetPosition.y;
				float z4 = cameraTargetPosition.z;
				float num98;
				if (!(zoomRate < 0f))
				{
					float num95 = 1f;
					uint num96 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num97 = (uint)global::System.BitConverter.SingleToInt32Bits(num95);
					num98 = ((zoomRate == num95) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | num97)) : (((num96 & 0x7FFFFFFF) > 2139095040 && (num96 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040 && (num97 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num96 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : ((!(zoomRate < num95)) ? num95 : zoomRate))))));
				}
				else
				{
					num98 = 0f;
				}
				num23 = z4 + (num + num98 * (num2 - num)) * num31 - cameraTargetPosition.z;
				num24 = num94;
				num25 = num88;
				num5 = num82;
				num4 = num77;
				num3 = num71;
				num26 = num65;
			}
			float num99 = num26;
			float num103;
			if (!(zoomRate < 0f))
			{
				float num100 = 1f;
				uint num101 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
				uint num102 = (uint)global::System.BitConverter.SingleToInt32Bits(num100);
				num103 = ((zoomRate == num100) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | num102)) : (((num101 & 0x7FFFFFFF) > 2139095040 && (num101 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : (((num102 & 0x7FFFFFFF) > 2139095040 && (num102 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num101 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : (((num102 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : ((!(zoomRate < num100)) ? num100 : zoomRate))))));
			}
			else
			{
				num103 = 0f;
			}
			float num104 = num6 + num103 * (num7 - num6);
			float num108;
			if (!(zoomRate < 0f))
			{
				float num105 = 1f;
				uint num106 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
				uint num107 = (uint)global::System.BitConverter.SingleToInt32Bits(num105);
				num108 = ((zoomRate == num105) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | num107)) : (((num106 & 0x7FFFFFFF) > 2139095040 && (num106 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num107 & 0x7FFFFFFF) > 2139095040 && (num107 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num107 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num107 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num107 | 0x400000)) : ((!(zoomRate < num105)) ? num105 : zoomRate))))));
			}
			else
			{
				num108 = 0f;
			}
			if (num99 >= num104 * (num6 + num108 * (num7 - num6)))
			{
				float num111;
				float num112;
				float num113;
				if ((float)global::System.Math.Sqrt(num26) > 1E-05f)
				{
					float num109 = num25 / (float)global::System.Math.Sqrt(num26);
					float num110 = num24 / (float)global::System.Math.Sqrt(num26);
					num111 = num23 / (float)global::System.Math.Sqrt(num26);
					num112 = num110;
					num113 = num109;
				}
				else
				{
					num113 = global::UnityEngine.Vector3.zero.x;
					num112 = global::UnityEngine.Vector3.zero.y;
					num111 = global::UnityEngine.Vector3.zero.z;
				}
				float num114 = num3;
				float x5 = cameraTargetPosition.x;
				float num115 = num113;
				float num119;
				if (!(zoomRate < 0f))
				{
					float num116 = 1f;
					uint num117 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num118 = (uint)global::System.BitConverter.SingleToInt32Bits(num116);
					num119 = ((zoomRate == num116) ? global::System.BitConverter.Int32BitsToSingle((int)(num117 | num118)) : (((num117 & 0x7FFFFFFF) > 2139095040 && (num117 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num117 | 0x400000)) : (((num118 & 0x7FFFFFFF) > 2139095040 && (num118 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num117 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num117 | 0x400000)) : (((num118 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : ((!(zoomRate < num116)) ? num116 : zoomRate))))));
				}
				else
				{
					num119 = 0f;
				}
				float num120 = x5 + num115 * (num6 + num119 * (num7 - num6)) - num3;
				float num124;
				if (!(zoomRate < 0f))
				{
					float num121 = 1f;
					uint num122 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num123 = (uint)global::System.BitConverter.SingleToInt32Bits(num121);
					num124 = ((zoomRate == num121) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | num123)) : (((num122 & 0x7FFFFFFF) > 2139095040 && (num122 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : (((num123 & 0x7FFFFFFF) > 2139095040 && (num123 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 | 0x400000)) : (((num122 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : (((num123 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 | 0x400000)) : ((!(zoomRate < num121)) ? num121 : zoomRate))))));
				}
				else
				{
					num124 = 0f;
				}
				float num134;
				if (!(num8 + num124 * (num9 - num8) < 0f))
				{
					float num128;
					if (!(zoomRate < 0f))
					{
						float num125 = 1f;
						uint num126 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
						uint num127 = (uint)global::System.BitConverter.SingleToInt32Bits(num125);
						num128 = ((zoomRate == num125) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | num127)) : (((num126 & 0x7FFFFFFF) > 2139095040 && (num126 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num127 & 0x7FFFFFFF) > 2139095040 && (num127 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num127 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : ((!(zoomRate < num125)) ? num125 : zoomRate))))));
					}
					else
					{
						num128 = 0f;
					}
					float num129 = num8 + num128 * (num9 - num8);
					float num130 = 1f;
					float num131 = num129;
					uint num132 = (uint)global::System.BitConverter.SingleToInt32Bits(num131);
					uint num133 = (uint)global::System.BitConverter.SingleToInt32Bits(num130);
					num134 = ((num131 == num130) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | num133)) : (((num132 & 0x7FFFFFFF) > 2139095040 && (num132 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num133 & 0x7FFFFFFF) > 2139095040 && (num133 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : (((num132 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num133 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : ((!(num131 < num130)) ? num130 : num131))))));
				}
				else
				{
					num134 = 0f;
				}
				float num135 = num114 + num120 * num134;
				float num136 = num4;
				float y5 = cameraTargetPosition.y;
				float num137 = num112;
				float num141;
				if (!(zoomRate < 0f))
				{
					float num138 = 1f;
					uint num139 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num140 = (uint)global::System.BitConverter.SingleToInt32Bits(num138);
					num141 = ((zoomRate == num138) ? global::System.BitConverter.Int32BitsToSingle((int)(num139 | num140)) : (((num139 & 0x7FFFFFFF) > 2139095040 && (num139 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num139 | 0x400000)) : (((num140 & 0x7FFFFFFF) > 2139095040 && (num140 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num139 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num139 | 0x400000)) : (((num140 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : ((!(zoomRate < num138)) ? num138 : zoomRate))))));
				}
				else
				{
					num141 = 0f;
				}
				float num142 = y5 + num137 * (num6 + num141 * (num7 - num6)) - num4;
				float num146;
				if (!(zoomRate < 0f))
				{
					float num143 = 1f;
					uint num144 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num145 = (uint)global::System.BitConverter.SingleToInt32Bits(num143);
					num146 = ((zoomRate == num143) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | num145)) : (((num144 & 0x7FFFFFFF) > 2139095040 && (num144 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : (((num145 & 0x7FFFFFFF) > 2139095040 && (num145 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num145 | 0x400000)) : (((num144 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : (((num145 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num145 | 0x400000)) : ((!(zoomRate < num143)) ? num143 : zoomRate))))));
				}
				else
				{
					num146 = 0f;
				}
				float num156;
				if (!(num8 + num146 * (num9 - num8) < 0f))
				{
					float num150;
					if (!(zoomRate < 0f))
					{
						float num147 = 1f;
						uint num148 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
						uint num149 = (uint)global::System.BitConverter.SingleToInt32Bits(num147);
						num150 = ((zoomRate == num147) ? global::System.BitConverter.Int32BitsToSingle((int)(num148 | num149)) : (((num148 & 0x7FFFFFFF) > 2139095040 && (num148 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num148 | 0x400000)) : (((num149 & 0x7FFFFFFF) > 2139095040 && (num149 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num149 | 0x400000)) : (((num148 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num148 | 0x400000)) : (((num149 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num149 | 0x400000)) : ((!(zoomRate < num147)) ? num147 : zoomRate))))));
					}
					else
					{
						num150 = 0f;
					}
					float num151 = num8 + num150 * (num9 - num8);
					float num152 = 1f;
					float num153 = num151;
					uint num154 = (uint)global::System.BitConverter.SingleToInt32Bits(num153);
					uint num155 = (uint)global::System.BitConverter.SingleToInt32Bits(num152);
					num156 = ((num153 == num152) ? global::System.BitConverter.Int32BitsToSingle((int)(num154 | num155)) : (((num154 & 0x7FFFFFFF) > 2139095040 && (num154 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num154 | 0x400000)) : (((num155 & 0x7FFFFFFF) > 2139095040 && (num155 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num155 | 0x400000)) : (((num154 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num154 | 0x400000)) : (((num155 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num155 | 0x400000)) : ((!(num153 < num152)) ? num152 : num153))))));
				}
				else
				{
					num156 = 0f;
				}
				float num157 = num136 + num142 * num156;
				float num158 = num5;
				float num162;
				if (!(zoomRate < 0f))
				{
					float num159 = 1f;
					uint num160 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num161 = (uint)global::System.BitConverter.SingleToInt32Bits(num159);
					num162 = ((zoomRate == num159) ? global::System.BitConverter.Int32BitsToSingle((int)(num160 | num161)) : (((num160 & 0x7FFFFFFF) > 2139095040 && (num160 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num160 | 0x400000)) : (((num161 & 0x7FFFFFFF) > 2139095040 && (num161 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num161 | 0x400000)) : (((num160 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num160 | 0x400000)) : (((num161 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num161 | 0x400000)) : ((!(zoomRate < num159)) ? num159 : zoomRate))))));
				}
				else
				{
					num162 = 0f;
				}
				float num172;
				if (!(num8 + num162 * (num9 - num8) < 0f))
				{
					float num166;
					if (!(zoomRate < 0f))
					{
						float num163 = 1f;
						uint num164 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
						uint num165 = (uint)global::System.BitConverter.SingleToInt32Bits(num163);
						num166 = ((zoomRate == num163) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 | num165)) : (((num164 & 0x7FFFFFFF) > 2139095040 && (num164 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 | 0x400000)) : (((num165 & 0x7FFFFFFF) > 2139095040 && (num165 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 | 0x400000)) : (((num164 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 | 0x400000)) : (((num165 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 | 0x400000)) : ((!(zoomRate < num163)) ? num163 : zoomRate))))));
					}
					else
					{
						num166 = 0f;
					}
					float num167 = num8 + num166 * (num9 - num8);
					float num168 = 1f;
					float num169 = num167;
					uint num170 = (uint)global::System.BitConverter.SingleToInt32Bits(num169);
					uint num171 = (uint)global::System.BitConverter.SingleToInt32Bits(num168);
					num172 = ((num169 == num168) ? global::System.BitConverter.Int32BitsToSingle((int)(num170 | num171)) : (((num170 & 0x7FFFFFFF) > 2139095040 && (num170 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num170 | 0x400000)) : (((num171 & 0x7FFFFFFF) > 2139095040 && (num171 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : (((num170 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num170 | 0x400000)) : (((num171 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : ((!(num169 < num168)) ? num168 : num169))))));
				}
				else
				{
					num172 = 0f;
				}
				float z5 = cameraTargetPosition.z;
				float num176;
				if (!(zoomRate < 0f))
				{
					float num173 = 1f;
					uint num174 = (uint)global::System.BitConverter.SingleToInt32Bits(zoomRate);
					uint num175 = (uint)global::System.BitConverter.SingleToInt32Bits(num173);
					num176 = ((zoomRate == num173) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | num175)) : (((num174 & 0x7FFFFFFF) > 2139095040 && (num174 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : (((num175 & 0x7FFFFFFF) > 2139095040 && (num175 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : (((num174 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : (((num175 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : ((!(zoomRate < num173)) ? num173 : zoomRate))))));
				}
				else
				{
					num176 = 0f;
				}
				num5 = num158 + num172 * (z5 + (num6 + num176 * (num7 - num6)) * num111 - num5);
				num4 = num157;
				num3 = num135;
			}
			return new global::UnityEngine.Vector3
			{
				x = num3,
				y = num4,
				z = num5
			};
		}

		private void UpdateCameraRotation(global::UnityEngine.Vector3 targetPosition)
		{
			global::UnityEngine.Vector3 position = transform.position;
			float z;
			float y;
			float x;
			if ((float)global::System.Math.Sqrt((targetPosition.z - position.z) * (targetPosition.z - position.z) + ((targetPosition.x - position.x) * (targetPosition.x - position.x) + (targetPosition.y - position.y) * (targetPosition.y - position.y))) > 1E-05f)
			{
				float num = (targetPosition.x - position.x) / (float)global::System.Math.Sqrt((targetPosition.z - position.z) * (targetPosition.z - position.z) + ((targetPosition.x - position.x) * (targetPosition.x - position.x) + (targetPosition.y - position.y) * (targetPosition.y - position.y)));
				float num2 = (targetPosition.y - position.y) / (float)global::System.Math.Sqrt((targetPosition.z - position.z) * (targetPosition.z - position.z) + ((targetPosition.x - position.x) * (targetPosition.x - position.x) + (targetPosition.y - position.y) * (targetPosition.y - position.y)));
				z = (targetPosition.z - position.z) / (float)global::System.Math.Sqrt((targetPosition.z - position.z) * (targetPosition.z - position.z) + ((targetPosition.x - position.x) * (targetPosition.x - position.x) + (targetPosition.y - position.y) * (targetPosition.y - position.y)));
				y = num2;
				x = num;
			}
			else
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Vector3 position2 = transform.position;
			if ((targetPosition.z - position2.z) * (targetPosition.z - position2.z) + ((targetPosition.x - position2.x) * (targetPosition.x - position2.x) + (targetPosition.y - position2.y) * (targetPosition.y - position2.y)) > 0.0001f)
			{
				global::UnityEngine.Quaternion b = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				});
				float num3 = FollowSpeedX;
				transform.rotation = global::UnityEngine.Quaternion.Slerp(transform.rotation, b, global::UnityEngine.Time.deltaTime / num3);
			}
		}

		private float CalculateZoomRate(float fov)
		{
			float result;
			if (!(fov < 5f))
			{
				float num = 60f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(fov);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				result = (((fov == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(fov < num)) ? num : fov)))))) + -5f) / 55f;
			}
			else
			{
				result = 0f;
			}
			return result;
		}

		public static CharacterMonitorCamera Create(string key, global::UnityEngine.Transform parent, int width, int height, global::UnityEngine.Transform stageRoot, global::UnityEngine.Transform characterRoot)
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject((key != null) ? key : "");
			global::UnityEngine.Camera camera = gameObject.AddComponent<global::UnityEngine.Camera>();
			camera.clearFlags = global::UnityEngine.CameraClearFlags.Color;
			camera.backgroundColor = new global::UnityEngine.Color
			{
				a = 1f
			};
			camera.allowMSAA = false;
			camera.cullingMask = ~(1 << global::UnityEngine.LayerMask.NameToLayer("UI"));
			gameObject.AddComponent<global::Sekai.Core.Rendering.RenderCameraSettings>().SettingData.CameraType = global::Sekai.Core.Rendering.RenderCameraSettings.CameraType.Monitor;
			CharacterMonitorCamera characterMonitorCamera = gameObject.AddComponent<CharacterMonitorCamera>();
			characterMonitorCamera.Setup(stageRoot, characterRoot, width, height);
			characterMonitorCamera.transform.parent = parent;
			return characterMonitorCamera;
		}

		private global::UnityEngine.Vector3 GetCharacterPosition(int characterId)
		{
			global::UnityEngine.Transform transform = FindCharacter(characterId);
			float x;
			float y;
			float z;
			if (!(transform == null))
			{
				global::Sekai.Core.CharacterModel component = transform.GetComponent<global::Sekai.Core.CharacterModel>();
				if (component == null)
				{
					x = 0f;
					y = 0f;
					z = 0f;
				}
				else if (IsHeadTracking)
				{
					global::UnityEngine.Transform headTransform = component.HeadTransform;
					if (headTransform == null)
					{
						x = 0f;
						y = 0f;
						z = 0f;
					}
					else
					{
						global::UnityEngine.Vector3 position = headTransform.position;
						float x2 = CHARACTER_HEAD_OFFSET.x;
						float y2 = CHARACTER_HEAD_OFFSET.y;
						float z2 = CHARACTER_HEAD_OFFSET.z;
						float num = position.x + x2;
						float num2 = position.y + y2;
						z = position.z + z2;
						y = num2;
						x = num;
					}
				}
				else
				{
					global::UnityEngine.GameObject headJoint = component.HeadJoint;
					if (headJoint == null)
					{
						x = 0f;
						y = 0f;
						z = 0f;
					}
					else
					{
						global::UnityEngine.Vector3 position2 = headJoint.transform.position;
						float x3 = position2.x;
						float y3 = position2.y;
						z = position2.z;
						y = y3;
						x = x3;
					}
				}
			}
			else
			{
				x = 0f;
				y = 0f;
				z = 0f;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		private global::UnityEngine.Transform FindCharacter(int characterId)
		{
			string text = $"Character{characterId}";
			global::UnityEngine.Transform characterRoot = _characterRoot;
			int num = 0;
			global::UnityEngine.Transform transform;
			while (true)
			{
				if (num < characterRoot.childCount)
				{
					transform = _characterRoot.GetChild(num);
					global::UnityEngine.GameObject gameObject = transform.gameObject;
					if (gameObject.activeSelf && gameObject.name == text)
					{
						break;
					}
					characterRoot = _characterRoot;
					num++;
					continue;
				}
				transform = null;
				break;
			}
			return transform;
		}

		private void OnDisable()
		{
			_previousCharacterId = -1;
		}
	}
}
