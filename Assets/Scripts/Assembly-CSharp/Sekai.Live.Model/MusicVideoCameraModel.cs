using Sekai.Core;
using UnityEngine;

namespace Sekai.Live.Model
{
	public class MusicVideoCameraModel
	{
		public class MusicVideoMainCameraModel
		{
			public readonly global::UnityEngine.Camera MainCamera;

			public global::Sekai.Core.CameraAdjustment MainCameraAdjustment;

			public MusicVideoMainCameraModel(global::UnityEngine.Camera camera, global::Sekai.Core.CameraAdjustment mainAdjustment)
			{
				MainCamera = camera;
				MainCameraAdjustment = mainAdjustment;
			}
		}

		public class MusicVideoSubCameraModel
		{
			public readonly global::Sekai.Core.SubCamera subCamera;

			public global::Sekai.Core.CameraAdjustment SubCameraAdjustment;

			public bool IsRenderManyCharacter
			{
				get
				{
					if (subCamera == null)
					{
						return false;
					}
					return subCamera.IsRenderManyCharacter;
				}
			}

			public MusicVideoSubCameraModel(global::Sekai.Core.SubCamera subCamera, global::Sekai.Core.CameraAdjustment subAdjustment)
			{
				this.subCamera = subCamera;
				SubCameraAdjustment = subAdjustment;
			}
		}

		public MusicVideoMainCameraModel MainCameraModel;

		public MusicVideoSubCameraModel SubCameraModel;

		public MusicVideoCameraModel()
		{
		}

		public MusicVideoCameraModel(global::UnityEngine.Camera mainCamera, global::Sekai.Core.SubCamera subCamera, global::Sekai.Core.CameraAdjustment mainAdjustment = null, global::Sekai.Core.CameraAdjustment subAdjustment = null)
		{
			MainCameraModel = new MusicVideoMainCameraModel(mainCamera, mainAdjustment);
			SubCameraModel = new MusicVideoSubCameraModel(subCamera, subAdjustment);
		}

		public MusicVideoCameraModel(MusicVideoMainCameraModel mainCameraModel, MusicVideoSubCameraModel subCameraModel)
		{
			MainCameraModel = mainCameraModel;
			SubCameraModel = subCameraModel;
		}
	}
}
