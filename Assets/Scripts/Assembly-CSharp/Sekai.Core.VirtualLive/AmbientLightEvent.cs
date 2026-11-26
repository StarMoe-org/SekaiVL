using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class AmbientLightEvent : PerformanceEvent
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color color;

		[global::UnityEngine.SerializeField]
		private float intensity;

		[global::UnityEngine.SerializeField]
		private int characterIndex;

		[global::UnityEngine.SerializeField]
		private float duration;

		public global::UnityEngine.Color Color => color;

		public float Intensity => intensity;

		public int CharacterIndex => characterIndex;

		public float Duration => duration;

		public AmbientLightEvent(int bar, float barProgress, global::UnityEngine.Color color, float intensity, int characterIndex, float duration)
		{
			base.bar = bar;
			base.barProgress = barProgress;
			this.color = color;
			this.intensity = intensity;
			this.characterIndex = characterIndex;
			this.duration = duration;
		}
	}
}
