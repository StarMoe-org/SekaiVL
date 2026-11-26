using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public abstract class VirtualLiveController : global::Sekai.Core.BaseController
	{
		public static readonly float FadeInTime = 2f;
		public static readonly float FadeOutTime = 3f;

		public global::Sekai.VirtualLiveBootData BootData { get; protected set; }
		public LockOnModule LockOnModule { get; protected set; }
		public VirtualLiveCameraManager VirtualLiveCameraManager { get; protected set; }
		public AvatarManager Avatar { get; protected set; }
		public BaseFrontView FrontView { get; protected set; }
		public long StartTimeMs { get; set; }

		/// <summary>
		/// Anchor transform representing the viewer camera (replaces tofu PlayerManager CameraRoot
		/// so performer LookAt-player events look directly at our camera).
		/// </summary>
		public virtual Transform CameraRootTransform => VirtualLiveCameraManager != null && VirtualLiveCameraManager.Camera != null
			? VirtualLiveCameraManager.Camera.transform
			: transform;

		public virtual IVLResourceManager VlResource => null;
		public virtual IStageManager Stage => null;
		public virtual long CurrentLiveElapsedTime => 0L;
		public virtual bool IsExternalClockDriven => false;
		public virtual bool IsAudioMutedForRender => false;

		protected override void OnAwake()
		{
			BootData = global::Sekai.VirtualLiveBootData.ActiveBootData;
			Screen.sleepTimeout = -1;
			Setup();
		}

		protected abstract void Setup();
		protected abstract void OnLoad();
		protected abstract void PreExit();
		public abstract void OnUpdateSettings();

		protected override void OnApplicationFocus(bool hasFocus) { }
	}
}
