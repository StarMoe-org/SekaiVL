using System;
using UnityEngine;

namespace Sekai.Ik
{
	public class LookAtEyeSekai : LookAtEyeBase
	{
		public enum LOOK_TARGET_TYPE
		{
			GAME_OBJECT
		}

		public struct SetupDescription
		{
			public global::UnityEngine.GameObject HeadObject;
		}

		[global::UnityEngine.SerializeField]
		private float maxLookAngularVelocityPerSec = 180f;
		[global::UnityEngine.SerializeField]
		private float initialLookAngularVelocityPerSec = 10f;
		[global::UnityEngine.SerializeField]
		private float lookAngularVelocityAccelerationMaxTimeSec = 0.5f;
		[global::UnityEngine.SerializeField]
		private float lookEndBaseTimeSec = 0.6f;
		[global::UnityEngine.SerializeField]
		private float lookEndTimeSec = 0.65f;

		public override bool EyeMoveEnabled { get; set; }
		public override bool IsLookStart { get; set; }
		public override float LookSpeedRate { get; set; } = 1f;
		public override global::UnityEngine.Vector2 EyeAngleRate { get; set; } = global::UnityEngine.Vector2.one;
		public override global::UnityEngine.Vector2 EyeAngleLimit { get; set; } = new global::UnityEngine.Vector2(45f, 45f);
		public LOOK_TARGET_TYPE LookTargetType => LOOK_TARGET_TYPE.GAME_OBJECT;
		public global::System.WeakReference<global::UnityEngine.GameObject> LookTargetGameObject => null;

		public void Setup(in SetupDescription desc) { }
		public override void StartLookAt(global::System.WeakReference<global::UnityEngine.GameObject> gameObject, global::UnityEngine.Vector3 targetPositionOffset, float speedLate = 1f, bool isContinue = false, float addTime = 0f) { IsLookStart = true; }
		public override void EndLookAt(float speedLate = 1f, float addTime = 0f) { IsLookStart = false; }
		public bool IsLooking() => IsLookStart;
		public bool IsIdle() => !IsLookStart;
		public void ResetLookSpeed() { }
	}
}
