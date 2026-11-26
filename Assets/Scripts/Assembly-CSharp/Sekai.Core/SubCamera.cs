using System;
using Sekai.Core.Graphics;
using Sekai.Live.Model;
using Sekai.Rendering;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteInEditMode]
	public class SubCamera : global::UnityEngine.MonoBehaviour
	{
		private class StateCache
		{
			public bool isRenderManyCharacter;

			public bool HasSameValue(StateCache stateCache)
			{
				return isRenderManyCharacter == stateCache.isRenderManyCharacter;
			}

			public void Copy(StateCache stateCache)
			{
				isRenderManyCharacter = stateCache.isRenderManyCharacter;
			}
		}

		private bool defaultOrthographics;

		[global::UnityEngine.SerializeField]
		private bool activeTarget;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform target;

		[global::UnityEngine.SerializeField]
		private bool useCameraParam;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform cameraParameter;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera currentCamera;

		private global::Sekai.Rendering.CharacterMonitorSettings monitorSettings;

		private global::UnityEngine.Vector4[] monitorObjectPositionArray = new global::UnityEngine.Vector4[8];

		private global::UnityEngine.Vector4[] monitorAccessoryPositionArray = new global::UnityEngine.Vector4[10];

		[global::UnityEngine.SerializeField]
		private bool isRenderManyCharacter;

		private bool needRecalculateFrustumCulling;

		private int _defaultRendererIndex;

		private readonly StateCache currentFrameState = new StateCache();

		private readonly StateCache previousFrameState = new StateCache();

		private global::UnityEngine.Color defaultBackgroundColor;

		public global::Sekai.Core.Graphics.RenderingQuality Quality { get; set; }

		public bool IsRenderManyCharacter => isRenderManyCharacter;

		public global::UnityEngine.Camera CurrentCamera
		{
			get
			{
				if (currentCamera == null)
				{
					currentCamera = GetComponent<global::UnityEngine.Camera>();
				}
				return currentCamera;
			}
		}

		public void Setup(int defaultRendererIndex)
		{
			StateCache stateCache = currentFrameState;
			_defaultRendererIndex = defaultRendererIndex;
			stateCache.isRenderManyCharacter = isRenderManyCharacter;
			global::UnityEngine.Color backgroundColor = CurrentCamera.backgroundColor;
			StateCache stateCache2 = currentFrameState;
			defaultBackgroundColor = backgroundColor;
			bool flag = stateCache2.isRenderManyCharacter;
			global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData universalAdditionalCameraData = CurrentCamera.GetUniversalAdditionalCameraData();
			if (flag)
			{
				universalAdditionalCameraData.SetRenderer(8);
				CurrentCamera.backgroundColor = default;
				defaultOrthographics = CurrentCamera.orthographic;
			}
			else
			{
				universalAdditionalCameraData.SetRenderer(10);
			}
		}

		private void RecalculateFrustumCulling(global::UnityEngine.Camera targetCamera, bool enableCulling)
		{
			if (enableCulling)
			{
				targetCamera.ResetCullingMatrix();
			}
			else
			{
				targetCamera.cullingMatrix = global::UnityEngine.Matrix4x4.zero;
			}
		}

		private void UpdateFrustumCulling(ref bool needCalculate)
		{
			if (needCalculate)
			{
				bool flag = isRenderManyCharacter;
				global::UnityEngine.Camera camera = CurrentCamera;
				if (flag)
				{
					RecalculateFrustumCulling(camera, enableCulling: false);
				}
				else
				{
					camera.ResetCullingMatrix();
				}
				needCalculate = false;
			}
		}

		private static void UpdateCameraRenderer(global::UnityEngine.Camera camera, bool isRenderManyCharacter, int defaultRendererIndex)
		{
			camera.GetUniversalAdditionalCameraData().SetRenderer((!isRenderManyCharacter) ? defaultRendererIndex : 8);
		}

		private void DisableFrustumCulling(global::UnityEngine.Camera targetCamera)
		{
			targetCamera.cullingMatrix = global::UnityEngine.Matrix4x4.zero;
		}

		public void ApplyCulling(int cullingMask)
		{
			CurrentCamera.cullingMask = cullingMask;
		}

		private void SetObjectPosition()
		{
			if (!global::Sekai.Live.Model.MusicVideoModel.IsExistInstance)
			{
				return;
			}
			global::Sekai.Live.Model.MusicVideoCharacterModel mainCharacterModel = global::Sekai.Live.Model.MusicVideoModel.Instance.MainCharacterModel;
			if (mainCharacterModel == null)
			{
				return;
			}
			int characterCount = mainCharacterModel.CharacterCount;
			global::Sekai.Rendering.CharacterMonitorSettings characterMonitorSettings = monitorSettings;
			if (characterMonitorSettings is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (characterCount >= 1)
			{
				float characterBoundSizeX = characterMonitorSettings.CharacterBoundSizeX;
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					CharacterModel characterModelByIndex = mainCharacterModel.GetCharacterModelByIndex(num);
					float positionOffsetZ = monitorSettings.PositionOffsetZ;
					global::UnityEngine.Vector3 right = transform.right;
					global::UnityEngine.Vector3 position = transform.position;
					global::UnityEngine.Vector3 forward = transform.forward;
					global::UnityEngine.Vector3 position2 = characterModelByIndex.transform.position;
					global::UnityEngine.Vector3 position3 = characterModelByIndex.Hip.transform.position;
					global::Sekai.Rendering.CharacterMonitorSettings characterMonitorSettings2 = monitorSettings;
					global::UnityEngine.Vector4[] array = monitorObjectPositionArray;
					float positionOffsetY = characterMonitorSettings2.PositionOffsetY;
					array[(nint)num2] = new global::UnityEngine.Vector4
					{
						x = ((float)num / (float)(characterCount + -1) + (float)num / (float)(characterCount + -1) + -1f) * (characterBoundSizeX * (float)(characterCount + -1) * right.x * 0.5f) + (position.x + positionOffsetZ * forward.x),
						y = ((float)num / (float)(characterCount + -1) + (float)num / (float)(characterCount + -1) + -1f) * (characterBoundSizeX * (float)(characterCount + -1) * right.y * 0.5f) + (position.y + positionOffsetZ * forward.y) - position2.y + position3.y + positionOffsetY,
						z = ((float)num / (float)(characterCount + -1) + (float)num / (float)(characterCount + -1) + -1f) * (characterBoundSizeX * (float)(characterCount + -1) * right.z * 0.5f) + (position.z + positionOffsetZ * forward.z)
					};
					global::UnityEngine.Vector4[] array2;
					float w;
					float z;
					float y;
					float x;
					if (characterModelByIndex.Acc != null && characterModelByIndex.HasCommonAccessory)
					{
						global::UnityEngine.Vector3 position4 = characterModelByIndex.Acc.transform.position;
						global::UnityEngine.Vector3 position5 = characterModelByIndex.Hip.transform.position;
						array2 = monitorAccessoryPositionArray;
						if ((uint)num2 >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float num3 = position4.x - position5.x;
						float num4 = position4.y - position5.y;
						float num5 = position4.z - position5.z;
						w = 0f;
						z = num5;
						y = num4;
						x = num3;
					}
					else
					{
						array2 = monitorAccessoryPositionArray;
						if ((uint)num2 >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						z = global::UnityEngine.Vector4.zero.z;
						w = global::UnityEngine.Vector4.zero.w;
						x = global::UnityEngine.Vector4.zero.x;
						y = global::UnityEngine.Vector4.zero.y;
					}
					array2[(nint)num2] = new global::UnityEngine.Vector4
					{
						x = x,
						y = y,
						z = z,
						w = w
					};
					if ((ulong)(uint)characterCount << 4 == (ulong)(num2 * 16L + 16L))
					{
						break;
					}
					num++;
					num2++;
				}
			}
			global::UnityEngine.Shader.SetGlobalVectorArray(global::Sekai.ShaderPropertyID.SEKAI_MONITOR_OBJECT_POSITION_ARRAY_ID, monitorObjectPositionArray);
			global::UnityEngine.Shader.SetGlobalVectorArray(global::Sekai.ShaderPropertyID.SEKAI_MONITOR_ACCESSORY_POSITION_ARRAY_ID, monitorAccessoryPositionArray);
		}

		private void UpdateProjectionMatrix(global::UnityEngine.Camera targetCamera, bool renderManyCharacter)
		{
			if (renderManyCharacter)
			{
				if (!global::Sekai.Live.Model.MusicVideoModel.IsExistInstance)
				{
					return;
				}
				global::Sekai.Live.Model.MusicVideoCharacterModel mainCharacterModel = global::Sekai.Live.Model.MusicVideoModel.Instance.MainCharacterModel;
				string message;
				if (mainCharacterModel != null)
				{
					int characterCount = mainCharacterModel.CharacterCount;
					if (characterCount != 0)
					{
						global::Sekai.Rendering.CharacterMonitorSettings characterMonitorSettings = monitorSettings;
						float characterBoundSizeX = characterMonitorSettings.CharacterBoundSizeX;
						float characterBoundSizeY = characterMonitorSettings.CharacterBoundSizeY;
						targetCamera.projectionMatrix = global::UnityEngine.Matrix4x4.Ortho(characterBoundSizeX * (float)characterCount * -0.5f, characterBoundSizeX * (float)characterCount * 0.5f, characterBoundSizeY * -0.5f, characterBoundSizeY * 0.5f, 0.1f, 100f);
						targetCamera.orthographic = true;
						return;
					}
					message = "Character Count = 0";
				}
				else
				{
					message = "characterModel is null";
				}
				global::UnityEngine.Debug.LogError(message);
			}
			else
			{
				targetCamera.orthographic = defaultOrthographics;
				targetCamera.ResetProjectionMatrix();
			}
		}

		private void LateUpdate()
		{
			if (monitorSettings == null)
			{
				monitorSettings = global::UnityEngine.Resources.Load<global::Sekai.Rendering.CharacterMonitorSettings>("CharacterMonitorSettings");
			}
			if ((currentFrameState.isRenderManyCharacter = isRenderManyCharacter) != previousFrameState.isRenderManyCharacter)
			{
				needRecalculateFrustumCulling = true;
				global::UnityEngine.Camera camera = CurrentCamera;
				bool flag = isRenderManyCharacter;
				int defaultRendererIndex = _defaultRendererIndex;
				camera.GetUniversalAdditionalCameraData().SetRenderer(flag ? 8 : defaultRendererIndex);
			}
			UpdateCameraColor(CurrentCamera, isRenderManyCharacter);
			UpdateProjectionMatrix(CurrentCamera, isRenderManyCharacter);
			if (isRenderManyCharacter)
			{
				SetObjectPosition();
			}
			UpdateFrustumCulling(ref needRecalculateFrustumCulling);
			if (activeTarget)
			{
				CurrentCamera.transform.LookAt(target, global::UnityEngine.Vector3.up);
			}
			if (useCameraParam)
			{
				global::UnityEngine.Vector3 localPosition = cameraParameter.localPosition;
				CurrentCamera.fieldOfView = localPosition.z * 100f;
			}
			global::UnityEngine.Camera camera2 = CurrentCamera;
			bool flag2;
			if (Quality == global::Sekai.Core.Graphics.RenderingQuality.High)
			{
				flag2 = true;
			}
			else
			{
				int frameCount = global::UnityEngine.Time.frameCount;
				flag2 = frameCount - (int)((uint)((frameCount < 0) ? (frameCount + 1) : frameCount) >> 1 << 1) == 1;
			}
			camera2.enabled = flag2;
			previousFrameState.isRenderManyCharacter = currentFrameState.isRenderManyCharacter;
		}

		private void UpdateCameraColor(global::UnityEngine.Camera targetCamera, bool isRenderManyCharacter)
		{
			float r;
			float g;
			float b;
			float a;
			if (isRenderManyCharacter)
			{
				r = 0f;
				g = 0f;
				b = 0f;
				a = 0f;
			}
			else
			{
				b = defaultBackgroundColor.b;
				a = defaultBackgroundColor.a;
				r = defaultBackgroundColor.r;
				g = defaultBackgroundColor.g;
			}
			targetCamera.backgroundColor = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
		}
	}
}
