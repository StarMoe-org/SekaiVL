using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class SoundEffectEvent : PerformanceEvent
	{
		[global::UnityEngine.SerializeField]
		private string soundEffect;

		public string SoundEffect => soundEffect;

		public SoundEffectEvent(int bar, float barProgress, string soundEffect)
		{
			this.soundEffect = soundEffect;
			base.bar = bar;
			base.barProgress = barProgress;
		}
	}
}
