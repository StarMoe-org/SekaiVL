using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class EffectEvent : PerformanceEvent, IPersistentEvent
	{
		[global::UnityEngine.SerializeField]
		private string assetbundleName;

		[global::UnityEngine.SerializeField]
		private int characterIndex;

		[global::UnityEngine.SerializeField]
		private float duration;

		public string AssetbundleName => assetbundleName;

		public int CharacterIndex => characterIndex;

		public float Duration => duration;

		public EffectEvent(int bar, float barProgress, string assetbundleName, int characterIndex, float duration)
		{
			this.assetbundleName = assetbundleName;
			base.bar = bar;
			base.barProgress = barProgress;
			this.characterIndex = characterIndex;
			this.duration = duration;
		}
	}
}
