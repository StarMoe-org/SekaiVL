using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class PenlightTimeEvent : PerformanceEvent, IPersistentEvent
	{
		[global::UnityEngine.SerializeField]
		private float duration;

		[global::UnityEngine.SerializeField]
		private int penlightColorId;

		public float Duration => duration;

		public int PenlightColorId => penlightColorId;

		public PenlightTimeEvent(int bar, float barProgress, float duration, int penlightColorId)
		{
			base.bar = bar;
			base.barProgress = barProgress;
			this.duration = duration;
			this.penlightColorId = penlightColorId;
		}
	}
}
