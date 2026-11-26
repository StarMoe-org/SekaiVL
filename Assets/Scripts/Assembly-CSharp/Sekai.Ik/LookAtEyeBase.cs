using System;
using UnityEngine;

namespace Sekai.Ik
{
	public class LookAtEyeBase : global::UnityEngine.MonoBehaviour
	{
		public virtual bool EyeMoveEnabled { get; set; }

		public virtual bool IsLookStart { get; set; }

		public virtual float LookSpeedRate { get; set; }

		public virtual global::UnityEngine.Vector2 EyeAngleRate { get; set; }

		public virtual global::UnityEngine.Vector2 EyeAngleLimit { get; set; }

		public virtual global::UnityEngine.Quaternion EyeUvLimit { get; set; }

		public virtual void StartLookAt(global::System.WeakReference<global::UnityEngine.GameObject> gameObject, global::UnityEngine.Vector3 targetPositionOffset, float speedLate = 1f, bool isContinue = false, float addTime = 0f)
		{
		}

		public virtual void EndLookAt(float speedLate = 1f, float addTime = 0f)
		{
		}
	}
}
