using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class LockOnCameraConfig
	{
		public static float StartInterpolationTime = 0.75f;

		public static float StartInterpolationTimeReSpawn = 0.4f;

		public static float EndInterpolationTimeTap = 0.5f;

		public static float EndInterpolationTimeLost = 0.5f;

		public static float EndInterpolationTimeCharaTap = 1.25f;

		public static float EndInterpolationTimeCharaTapGeta = 0.35f;

		public static float EndInterpolationTimeLockOnObjectDisable = 1f;

		public static float EndInterpolationTimeLockOnObjectDisableGeta = 0.35f;

		public static float FollowBufferNear = 0.25f;

		public static float FollowBufferFar = 0.027f;

		public static global::UnityEngine.Vector3 CameraTargetOffsetNear;

		public static global::UnityEngine.Vector3 CameraTargetOffsetFar;

		public static float TargetRotationDelay;

		public static float CameraDelayNear;

		public static float CameraDelayFar;

		public static float CameraDelayLimitDistanceNear;

		public static float CameraDelayLimitDistanceFar;

		public static float CameraZoomScaleMax;

		public static bool IsTargetTapRelease;

		public static float ColliderRadiusNear;

		public static float ColliderRadiusFar;

		public static float TapDisableTime;

		public static global::UnityEngine.Vector3 ColliderOffset;

		public static float TapZoomInTime;

		public static float TapZoomInTimeGeta;

		public static float TapZoomOutTime;

		public static float TapZoomOutTimeGeta;

		public static float TapZoomBorder;

		public static float TapZoomBorderGeta;

		public static float TapZoomMaxBorderGeta;

		public static float CameraOutCheckViewPortSizeX;

		public static float CameraOutCheckViewPortSizeY;

		public static float CameraInCheckViewPortSizeX;

		public static float CameraInCheckViewPortSizeY;

		public static float CameraOutWaitTime;

		public static float CameraInWaitTime;

		public static bool IsReSpawnForceReLockOnOnlyPrevCameraIn;

		public static bool IsCameraOutReLockOn;

		public static bool IsEnableStartInterpolationGyroMove;

		public static bool IsEnableEndInterpolationCameraMove;

		public static bool IsRayDistanceCheck;

		public static float CameraOutReLockOnInterval;

		public static float CameraOutInterval;

		public static bool IsHeadOffset;

		public static bool IsHeadOffsetYOff;

		public static float TargetCameraOutButtonAlpha;

		public static float TargetUnSpawnButtonAlpha;

		static LockOnCameraConfig()
		{
			CameraTargetOffsetNear.x = 0f;
			CameraTargetOffsetNear.y = -0.035f;
			CameraTargetOffsetNear.z = 0.5f;
			CameraTargetOffsetFar = new global::UnityEngine.Vector3
			{
				y = -0.045f,
				z = 0.144f
			};
			TargetRotationDelay = 0.025f;
			CameraDelayNear = 0.042f;
			CameraDelayFar = 0.1f;
			CameraDelayLimitDistanceNear = 1.5f;
			CameraDelayLimitDistanceFar = 0.166f;
			CameraZoomScaleMax = 1.2f;
			IsTargetTapRelease = true;
			ColliderRadiusNear = 1f;
			ColliderRadiusFar = 0.3f;
			TapDisableTime = 0.3f;
			ColliderOffset.x = -0.1f;
			ColliderOffset.y = 0f;
			ColliderOffset.z = 0f;
			TapZoomInTime = 0.5f;
			TapZoomInTimeGeta = 0.3f;
			TapZoomOutTime = 0.6f;
			TapZoomOutTimeGeta = 0.2f;
			TapZoomBorder = 0.5f;
			TapZoomBorderGeta = 0.1f;
			TapZoomMaxBorderGeta = 0.05f;
			CameraOutCheckViewPortSizeX = 1.2f;
			CameraOutCheckViewPortSizeY = 1.2f;
			CameraInCheckViewPortSizeX = 0.6f;
			CameraInCheckViewPortSizeY = 0.8f;
			CameraOutWaitTime = 0.5f;
			CameraOutReLockOnInterval = 0.2f;
			CameraOutInterval = 0.1f;
			CameraInWaitTime = 0.4f;
			IsReSpawnForceReLockOnOnlyPrevCameraIn = true;
			IsCameraOutReLockOn = true;
			IsEnableStartInterpolationGyroMove = false;
			IsEnableEndInterpolationCameraMove = true;
			IsRayDistanceCheck = true;
			IsHeadOffset = true;
			IsHeadOffsetYOff = true;
			TargetCameraOutButtonAlpha = 0.65f;
			TargetUnSpawnButtonAlpha = 0.25f;
		}
	}
}
