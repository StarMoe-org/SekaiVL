using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class PerformanceEvent
	{
		[global::UnityEngine.SerializeField]
		protected int bar;

		[global::UnityEngine.SerializeField]
		protected float barProgress;

		public int Bar => bar;

		public float BarProgress => barProgress;
	}
}
