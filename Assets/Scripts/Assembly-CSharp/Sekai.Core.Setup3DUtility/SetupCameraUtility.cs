using System.Linq;
using Sekai.Core.Graphics;
using Sekai.Core.Rendering;
using Sekai.Live.Model;
using Sekai.Rendering.Components;
using Sekai.Rendering.Utility.System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Sekai.Core.Setup3DUtility
{
	public static class SetupCameraUtility
	{
		public static void SetupMainCameraObject(global::Sekai.Core.PostEffectInfo postEffectInfo, global::Sekai.MVQualityType qualityType, bool useUnityDepthTex, global::UnityEngine.Rendering.Universal.AntialiasingMode antialiasingMode, int rendererType, global::UnityEngine.Transform root, out global::UnityEngine.Camera mainCamera, out global::UnityEngine.GameObject mainCameraRootObj, out global::Sekai.Core.Graphics.PostEffectV2 postEffectV2)
		{
			mainCameraRootObj = global::Sekai.Core.CameraUtility.CreateMVMainCamera(root, worldPoitionStays: true);
			if (mainCameraRootObj == null)
			{
				mainCamera = null;
				mainCameraRootObj = null;
				postEffectV2 = null;
				return;
			}
			mainCamera = mainCameraRootObj.GetComponentInChildren<global::UnityEngine.Camera>();
			global::UnityEngine.Rendering.Universal.UniversalAdditionalCameraData universalAdditionalCameraData = mainCamera.GetUniversalAdditionalCameraData();
			if (universalAdditionalCameraData != null)
			{
				universalAdditionalCameraData.renderPostProcessing = false;
				if (useUnityDepthTex)
				{
					universalAdditionalCameraData.requiresDepthTexture = true;
				}
				universalAdditionalCameraData.SetRenderer(rendererType);
			}
			global::Sekai.Rendering.Components.EnablePostEffectToCameraDecoration enablePostEffectToCameraDecoration = mainCamera.gameObject.AddComponent<global::Sekai.Rendering.Components.EnablePostEffectToCameraDecoration>();
			postEffectV2 = mainCameraRootObj.GetComponentInChildren<global::Sekai.Core.Graphics.PostEffectV2>();
			postEffectV2.Setup(postEffectInfo, (global::Sekai.Core.Graphics.RenderingQuality)(((qualityType == global::Sekai.MVQualityType.High) ? 1 : 0) & 1));
			postEffectV2.SetAntiAliasing(antialiasingMode);
			mainCamera.cullingMask = global::Sekai.LayerID.GetMVMainCameraLayerMask();
			global::Sekai.Core.Rendering.RenderConfig.lookAtTargetCamera = mainCamera;
			SetMainCameraRenderTarget(mainCamera);
		}

		public static void SetupSubCameraObject(global::Sekai.MVQualityType qualityType, global::UnityEngine.Transform root, out global::Sekai.Core.SubCamera _subCamera, out global::UnityEngine.GameObject _subCameraRootObj)
		{
			_subCameraRootObj = global::Sekai.Core.CameraUtility.CreateSubCamera(root);
			_subCamera = _subCameraRootObj.GetComponentInChildren<global::Sekai.Core.SubCamera>();
			_subCamera.Setup(10);
			_subCamera.ApplyCulling(global::Sekai.LayerID.GetMVSubCameraLayerMask());
			global::Sekai.Core.SubCamera subCamera = _subCamera;
			subCamera.Quality = (global::Sekai.Core.Graphics.RenderingQuality)(((qualityType == global::Sekai.MVQualityType.High) ? 1 : 0) & 1);
			SetSubCameraRenderTarget(subCamera.CurrentCamera);
		}

		public static void SetMainCameraRenderTexture(global::UnityEngine.RenderTexture rt)
		{
			global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.mainCameraRenderTexture = rt;
		}

		public static void CreateMainCameraRenderTexture(int width, int height, int depth)
		{
			global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.CreateMainCameraRenderTexture(width, height, depth);
		}

		public static void CreateSubCameraRenderTexture(global::Sekai.Core.SubCameraResolution resolution, int width = 256, int height = 128)
		{
			global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.CreateSubCameraRenderTexture(resolution, width, height);
		}

		public static void ReleaseCameraRenderTextures()
		{
			global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.ReleaseMainCameraRenderTexture();
			global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.ReleaseSubCameraRenderTexture();
		}

		public static void SetupMainCameraRenderTexture(global::UnityEngine.Camera mainCamera, int width, int height, int depth)
		{
			mainCamera.targetTexture = (global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.mainCameraRenderTexture = global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.CreateMainCameraRenderTexture(width, height, depth));
		}

		public static void SetMainCameraRenderTarget(global::UnityEngine.Camera camera)
		{
			camera.targetTexture = global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.mainCameraRenderTexture;
		}

		public static void SetSubCameraRenderTarget(global::UnityEngine.Camera camera)
		{
			camera.targetTexture = global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.subCameraRenderTexture;
		}

		private static void SetCharacterHeight(global::Sekai.Core.CameraAdjustment cameraAdjustment, float[] heights, float[] heightOffsets, float[] defaultHeightOffsets)
		{
			if (cameraAdjustment != null)
			{
				cameraAdjustment.SetCharacterHeight(heights, heightOffsets, defaultHeightOffsets);
			}
		}

		public static void SetupCameraOffset(global::Sekai.Live.Model.MusicVideoCameraModel cameraModel, global::Sekai.Live.Model.MusicVideoCharacterModel characterModel)
		{
			if (cameraModel != null && characterModel != null)
			{
				float[] heights = characterModel.CharacterModelList.Select((global::Sekai.Core.CharacterModel c) => c.Height).ToArray();
				float[] heightOffsets = characterModel.CharacterModelList.Select((global::Sekai.Core.CharacterModel c) => c.HeelOffset).ToArray();
				float[] defaultHeightOffsets = characterModel.CharacterInfoList.Select((global::Sekai.Core.CharacterInfo c) => c.DefaultHeelOffset).ToArray();
				SetCharacterHeight(cameraModel.MainCameraModel.MainCameraAdjustment, heights, heightOffsets, defaultHeightOffsets);
				global::Sekai.Live.Model.MusicVideoCameraModel.MusicVideoSubCameraModel subCameraModel = cameraModel.SubCameraModel;
				if (subCameraModel != null)
				{
					SetCharacterHeight(subCameraModel.SubCameraAdjustment, heights, heightOffsets, defaultHeightOffsets);
				}
			}
		}
	}
}
