using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using CP;
using Sekai.Core;
using Sekai.Core.Graphics;
using Sekai.Core.Rendering;
using Sekai.Core.Setup3DUtility;
using Sekai.Live.Model;
using Sekai.Rendering.Utility.System;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Live
{
	public abstract class CameraNodeBase : NodeBase
	{
		protected static readonly global::System.Collections.ObjectModel.ReadOnlyCollection<string> PostEffectTrackNames = global::System.Array.AsReadOnly(new string[16]
		{
			"Sekai Dof Track", "Legacy Bloom Track", "Light Overlay Track", "Incident Light Track", "Saturation Track", "Saturation Blur Track", "Directional Blur Track", "Lut Track", "Fade Out Track", "Flare Para Track",
			"Solarization Track", "Vignette Track", "Screen Distortion Track", "Chromatic Aberration Track", "Lateral Chromatic Aberration Track", "Main Camera Uv Scroll Track"
		});

		protected global::Sekai.MVQualityType mvQualityType;

		private global::UnityEngine.GameObject _mainCameraRootObj;

		protected global::UnityEngine.Camera mainCamera;

		private global::Sekai.Core.SubCamera _subCamera;

		private global::UnityEngine.GameObject _cameraDecorationObj;

		private global::Sekai.Core.CameraInfo _cameraInfo;

		protected global::Sekai.Core.Graphics.PostEffectV2 PostEffect;

		protected global::Sekai.Core.MeshFlareParaController MeshFlareParaController;

		private global::Sekai.Live.Model.MusicVideoCameraModel.MusicVideoMainCameraModel _musicVideoMainCameraModel;

		private global::Sekai.Live.Model.MusicVideoCameraModel.MusicVideoSubCameraModel _musicVideoSubCameraModel;

		public override string NodeName { get; } = "Camera";

		protected override global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> TimelineBindingObject { get; set; }

		protected global::Sekai.Core.SubCamera SubCamera => _subCamera;

		public override void OnLoad(global::Sekai.Core.RuntimeMusicVideoData runtimeMvData, global::Sekai.Core.MusicVideoData mvData)
		{
			mvQualityType = runtimeMvData.mvQualityType;
			_cameraInfo = mvData.CameraInfo;
			SetupMainCameraObject(runtimeMvData, mvData, 5);
			if (mvData.CameraInfo.UseSubCamera)
			{
				SetupSubCameraObject();
			}
			global::Sekai.Live.Model.MusicVideoCameraModel cameraModel = new global::Sekai.Live.Model.MusicVideoCameraModel(_musicVideoMainCameraModel, _musicVideoSubCameraModel);
			global::Sekai.Live.Model.MusicVideoModel instance = global::Sekai.Live.Model.MusicVideoModel.Instance;
			if (!runtimeMvData.isCutIn)
			{
				instance.RegisterMainCameraModel(cameraModel);
			}
			else
			{
				instance.RegisterCutInCameraModel(cameraModel, runtimeMvData.cutInOrder);
			}
		}

		protected virtual void SetupMainCameraObject(global::Sekai.Core.RuntimeMusicVideoData runtimeMvData, global::Sekai.Core.MusicVideoData mvData, int rendererType)
		{
			global::Sekai.Core.Setup3DUtility.SetupCameraUtility.SetupMainCameraObject(useUnityDepthTex: mvData.StageInfo.EnableLensFlare || mvData.StageInfo.EnableHeightFog, postEffectInfo: mvData.PostEffectInfo, qualityType: mvQualityType, root: Transform, antialiasingMode: runtimeMvData.antialiasingAntialiasingMode, rendererType: rendererType, mainCamera: out mainCamera, mainCameraRootObj: out _mainCameraRootObj, postEffectV2: out PostEffect);
			if (mvData.PostEffectInfo.EnableMeshFlarePara)
			{
				MeshFlareParaController = global::Sekai.Core.Setup3DUtility.CameraFactory.SetupMeshFlarePara(mainCamera, mvData.Id);
			}
			int num;
			if (mvData.CameraInfo.HasCameraDecoration)
			{
				_cameraDecorationObj = global::Sekai.Core.Setup3DUtility.CameraFactory.SetupCameraDecoration(mainCamera, mvData.Id);
				num = ((mvData.CameraInfo.HasCameraDecoration && _cameraDecorationObj != null) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			int num2 = ((mvData.PostEffectInfo.EnableMeshFlarePara && MeshFlareParaController != null) ? 1 : 0);
			TimelineBindingObject[_mainCameraRootObj.name] = _mainCameraRootObj;
			for (int num3 = 0; num3 < PostEffectTrackNames.Count; num3++)
			{
				TimelineBindingObject[PostEffectTrackNames[num3]] = PostEffect;
			}
			if (num2 != 0)
			{
				TimelineBindingObject["MeshFlareParaTrack"] = MeshFlareParaController;
			}
			if (num != 0)
			{
				TimelineBindingObject[_cameraDecorationObj.name] = _cameraDecorationObj;
				foreach (global::TMPro.TextMeshPro item in from o in _cameraDecorationObj.GetComponentsInChildren<global::TMPro.TextMeshPro>()
					where global::System.Text.RegularExpressions.Regex.IsMatch(o.name, "TextOverwrite[0-9]{1,}")
					select o)
				{
					TimelineBindingObject[item.gameObject.name] = item;
				}
			}
			global::CP.GameObjectUtility.ChangeLayer(_mainCameraRootObj, global::Sekai.LayerID.LiveMV, includeChildren: true);
			if (num2 != 0)
			{
				global::CP.GameObjectUtility.ChangeLayer(MeshFlareParaController.gameObject, global::Sekai.LayerID.MainCamera, includeChildren: true);
			}
			if (num != 0)
			{
				global::CP.GameObjectUtility.ChangeLayer(_cameraDecorationObj, global::Sekai.LayerID.CameraProp, includeChildren: true);
			}
			_musicVideoMainCameraModel = new global::Sekai.Live.Model.MusicVideoCameraModel.MusicVideoMainCameraModel(mainAdjustment: _mainCameraRootObj.GetComponent<global::Sekai.Core.CameraAdjustment>(), camera: mainCamera);
		}

		protected virtual void SetupSubCameraObject()
		{
			global::Sekai.Core.Setup3DUtility.SetupCameraUtility.SetupSubCameraObject(mvQualityType, Transform, out _subCamera, out var _subCameraRootObj);
			TimelineBindingObject[_subCameraRootObj.name] = _subCameraRootObj;
			global::CP.GameObjectUtility.ChangeLayer(_subCamera.gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
			_musicVideoSubCameraModel = new global::Sekai.Live.Model.MusicVideoCameraModel.MusicVideoSubCameraModel(subAdjustment: _subCameraRootObj.GetComponent<global::Sekai.Core.CameraAdjustment>(), subCamera: _subCamera);
		}

		private void UpdateSubCameraActive(bool active)
		{
			if (_subCamera != null)
			{
				_subCamera.gameObject.SetActive(active);
			}
		}

		public virtual void OnUpdate()
		{
			bool flag = Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.IsRequestSubCameraRendering();
			if (((global::Sekai.Core.CameraInfo)_cameraInfo).UseSubCamera)
			{
				UpdateSubCameraActive(flag || Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.isForceUseAnotherCutSubCamera);
			}
		}

		public override void Unload()
		{
			base.Unload();
			global::Sekai.Core.Rendering.RenderConfig.lookAtTargetCamera = null;
			if (MeshFlareParaController != null)
			{
				MeshFlareParaController.Unload();
				global::UnityEngine.Rendering.CoreUtils.Destroy(MeshFlareParaController.gameObject);
				MeshFlareParaController = null;
			}
		}
	}
}
