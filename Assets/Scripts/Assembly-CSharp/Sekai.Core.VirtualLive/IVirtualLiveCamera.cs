using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public interface IVirtualLiveCamera
	{
		void SetupCamera(VirtualLiveCameraManager manager);

		void OnSwitch();

		void UpdateCamera();

		void OnExit();

		void SetTargetOffset(global::UnityEngine.Vector3 targetOffset);

		void RotateCamera(global::UnityEngine.Vector2 delta);

		void ResetCamera();

		global::UnityEngine.Transform GetRootTransform();

		VirtualLiveCameraType GetCameraType();
	}
}
