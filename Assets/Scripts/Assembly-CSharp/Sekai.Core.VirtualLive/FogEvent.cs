using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class FogEvent : PerformanceEvent
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color color;

		[global::UnityEngine.SerializeField]
		private float near;

		[global::UnityEngine.SerializeField]
		private float far;

		[global::UnityEngine.SerializeField]
		private float duration;

		public global::UnityEngine.Color Color => color;

		public float Near => near;

		public float Far => far;

		public float Duration => duration;

		public FogEvent(int bar, float barProgress, global::UnityEngine.Color color, float near, float far, float duration)
		{
			base.bar = bar;
			base.barProgress = barProgress;
			this.color = color;
			this.near = near;
			this.far = far;
			this.duration = duration;
		}
	}
}
