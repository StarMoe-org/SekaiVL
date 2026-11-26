using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class PenlightEvent : PerformanceEvent
	{
		[global::UnityEngine.SerializeField]
		private int penlightColorId;

		[global::UnityEngine.SerializeField]
		private float penlightRangeStart;

		[global::UnityEngine.SerializeField]
		private float penlightRangeEnd;

		[global::UnityEngine.SerializeField]
		private float offset;

		public int PenlightColorId => penlightColorId;

		public float PenlightRangeStart => penlightRangeStart;

		public float PenlightRangeEnd => penlightRangeEnd;

		public float Offset => offset;

		public PenlightEvent(int bar, float barProgress, int penlightColorId, float penlightRangeStart, float penlightRangeEnd, float offset)
		{
			base.bar = bar;
			base.barProgress = barProgress;
			this.penlightColorId = penlightColorId;
			this.penlightRangeStart = penlightRangeStart;
			this.penlightRangeEnd = penlightRangeEnd;
			this.offset = offset;
		}
	}
}
