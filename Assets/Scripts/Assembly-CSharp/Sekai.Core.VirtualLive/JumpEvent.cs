using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class JumpEvent : PerformanceEvent, IPersistentEvent
	{
		[global::UnityEngine.SerializeField]
		private float maxHeight;

		[global::UnityEngine.SerializeField]
		private float powerMin;

		[global::UnityEngine.SerializeField]
		private float powerMax;

		[global::UnityEngine.SerializeField]
		private float gravity;

		[global::UnityEngine.SerializeField]
		private bool isInfinite;

		[global::UnityEngine.SerializeField]
		private float duration;

		[global::UnityEngine.SerializeField]
		private float cpuRandomTimeMin;

		[global::UnityEngine.SerializeField]
		private float cpuRandomTimeMax;

		[global::UnityEngine.SerializeField]
		private float autoJumpRandomness;

		public float MaxHeight => maxHeight;

		public float PowerMin => powerMin;

		public float PowerMax => powerMax;

		public float Gravity => gravity;

		public bool IsInfinite => isInfinite;

		public float Duration => duration;

		public float CpuRandomTimeMin => cpuRandomTimeMin;

		public float CpuRandomTimeMax => cpuRandomTimeMax;

		public float AutoJumpRandomness => autoJumpRandomness;

		public JumpEvent(int bar, float barProgress, float maxHeight, float powerMin, float powerMax, float gravity, bool isInfinite, float duration, float cpuRandomTimeMin, float cpuRandomTimeMax, float autoJumpRandomness)
		{
			base.bar = bar;
			this.powerMin = powerMin;
			this.powerMax = powerMax;
			base.barProgress = barProgress;
			this.maxHeight = maxHeight;
			this.gravity = gravity;
			this.isInfinite = isInfinite;
			this.duration = duration;
			this.cpuRandomTimeMin = cpuRandomTimeMin;
			this.cpuRandomTimeMax = cpuRandomTimeMax;
			this.autoJumpRandomness = autoJumpRandomness;
		}
	}
}
