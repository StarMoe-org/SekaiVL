using System;
using UnityEngine;

namespace Sekai.Live
{
	public class ModelRenderStudioConfig : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		public abstract class CameraSettingData
		{
			public float ZoomDuration;

			public float BottomLowerLimitPosition;

			public float BottomUpperLimitPosition;

			public float TopLowerLimitPosition;

			public float TopUpperLimitPosition;
		}

		[global::System.SerializableAttribute]
		public sealed class OrthographicCameraData : CameraSettingData
		{
			public float NearSize;

			public float FarSize;
		}

		[global::System.SerializableAttribute]
		public sealed class PerspectiveCameraData : CameraSettingData
		{
			public float NearZ;

			public float FarZ;

			public float Fov;
		}

		[global::UnityEngine.SerializeField]
		private OrthographicCameraData defaultCameraSetting = new OrthographicCameraData();

		[global::UnityEngine.SerializeField]
		private OrthographicCameraData commonOrthoCameraCameraData = new OrthographicCameraData();

		[global::UnityEngine.SerializeField]
		private PerspectiveCameraData commonPerspectiveCameraData = new PerspectiveCameraData();

		[global::UnityEngine.SerializeField]
		private PerspectiveCameraData costumeViewer = new PerspectiveCameraData();

		[global::UnityEngine.SerializeField]
		private PerspectiveCameraData costumeSelect = new PerspectiveCameraData();

		[global::UnityEngine.SerializeField]
		private PerspectiveCameraData costumeShop = new PerspectiveCameraData();

		public CameraSettingData GetCameraSettings(global::Sekai.Model3DViewerType viewerType)
		{
			if ((uint)viewerType <= 8u)
			{
				switch (viewerType)
				{
				case global::Sekai.Model3DViewerType.VirtualLiveSettings:
				case global::Sekai.Model3DViewerType.VirtualLiveShop:
				case global::Sekai.Model3DViewerType.MysekaiAvatarSetting:
				case global::Sekai.Model3DViewerType.MysekaiVisitTop:
					return commonOrthoCameraCameraData;
				case global::Sekai.Model3DViewerType.CostumeSelect:
					return costumeSelect;
				case global::Sekai.Model3DViewerType.CostumeShop:
					return costumeShop;
				case global::Sekai.Model3DViewerType.ResultCharacter3D:
				case global::Sekai.Model3DViewerType.LiveMission:
					return commonPerspectiveCameraData;
				default:
					return costumeViewer;
				}
			}
			OrthographicCameraData result = defaultCameraSetting;
			global::UnityEngine.Debug.LogError($"想定外のViewTypeです viewerType={viewerType}");
			return result;
		}
	}
}
