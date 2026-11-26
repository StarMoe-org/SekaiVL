using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class GlobalSpotLightBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public class EventData
		{
			[CustomLabel("外側の色")]
			public global::UnityEngine.Color outerColor = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			};

			[CustomLabel("位置")]
			public global::UnityEngine.Vector3 position;

			[CustomLabel("フェード開始半径")]
			public float radiusNear;

			[CustomLabel("フェード終了半径")]
			public float radiusFar;

			public EventData()
			{
				global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
				radiusNear = 999f;
				radiusFar = 1000f;
				position = zero;
			}
		}

		public EventData eventData;
	}
}
