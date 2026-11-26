using CP;
using UnityEngine;

namespace Sekai.Core.Setup3DUtility
{
	public static class CameraFactory
	{
		private const string CameraDecorationName = "CameraDecoration";

		public static global::UnityEngine.GameObject SetupCameraDecoration(global::UnityEngine.Camera targetCamera, int mvId)
		{
			string liveCameraDecorationModelName = global::Sekai.AssetBundleNames.GetLiveCameraDecorationModelName(mvId);
			global::UnityEngine.GameObject gameObject = global::Sekai.AssetBundleUtility.LoadGameObject(liveCameraDecorationModelName, "decoration");
			global::UnityEngine.GameObject gameObject2;
			if (gameObject == null)
			{
				global::CP.LogUtility.LogError("CameraDecorationが存在しません。 path=" + liveCameraDecorationModelName);
				gameObject2 = null;
			}
			else
			{
				gameObject2 = global::UnityEngine.Object.Instantiate(gameObject);
				gameObject2.name = "CameraDecoration";
				gameObject2.AddComponent<global::Sekai.CameraDecoration>().Setup(targetCamera);
			}
			return gameObject2;
		}

		public static global::Sekai.Core.MeshFlareParaController SetupMeshFlarePara(global::UnityEngine.Camera targetCamera, int mvId)
		{
			global::Sekai.Core.MeshFlareParaTexData meshFlareParaTexData = global::Sekai.Core.MVDataLoader.LoadMeshFlareParaTexData(mvId);
			global::Sekai.Core.MeshFlareParaController meshFlareParaController;
			if (meshFlareParaTexData == null)
			{
				global::CP.LogUtility.LogError($"ID:{mvId}のMeshFlarePara用テクスチャ参照ScriptableObjectが存在しません.");
				meshFlareParaController = null;
			}
			else
			{
				global::UnityEngine.Texture2D[] texture2Ds = meshFlareParaTexData.Texture2Ds;
				string meshFlareParaControllerPath = MusicVideoPathUtility.GetMeshFlareParaControllerPath();
				global::UnityEngine.GameObject gameObject = global::Sekai.Core.MVDataLoader.LoadMeshFlareParaController();
				if (gameObject == null)
				{
					global::CP.LogUtility.LogError("MeshFlareParaController用GameObjectが存在しません. path=" + meshFlareParaControllerPath);
					meshFlareParaController = null;
				}
				else
				{
					meshFlareParaController = global::UnityEngine.Object.Instantiate(gameObject).GetComponent<global::Sekai.Core.MeshFlareParaController>();
					if (meshFlareParaController == null)
					{
						global::CP.LogUtility.LogError("MeshFlareParaControllerが存在しません.");
						meshFlareParaController = null;
					}
					else
					{
						meshFlareParaController.Setup(targetCamera, texture2Ds);
					}
				}
			}
			return meshFlareParaController;
		}
	}
}
