using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class ExtensionModelAnimationEvent : PerformanceEvent, IRhythmEvent
	{
		[global::UnityEngine.SerializeField]
		private string assetbundleName;

		[global::UnityEngine.SerializeField]
		private float loopBars;

		[global::UnityEngine.SerializeField]
		private float fade;

		public string AssetbundleName => assetbundleName;

		public float LoopBars => loopBars;

		public float Fade => fade;

		public ExtensionModelAnimationEvent(int bar, float barProgress, string assetbundleName, float loopBars, float fade)
		{
			this.assetbundleName = assetbundleName;
			base.bar = bar;
			base.barProgress = barProgress;
			this.loopBars = loopBars;
			this.fade = fade;
		}
	}
}
