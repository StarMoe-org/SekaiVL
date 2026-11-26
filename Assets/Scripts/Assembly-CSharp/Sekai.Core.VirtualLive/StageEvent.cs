using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class StageEvent : PerformanceEvent, IRhythmEvent
	{
		[global::UnityEngine.SerializeField]
		private string assetbundleName;

		[global::UnityEngine.SerializeField]
		private float loopBars;

		[global::UnityEngine.SerializeField]
		private int stageIndex;

		[global::UnityEngine.SerializeField]
		private float fade;

		public string AssetbundleName => assetbundleName;

		public float LoopBars => loopBars;

		public int StageIndex => stageIndex;

		public float Fade => fade;

		public StageEvent(int bar, float barProgress, string assetbundleName, float loopBars, int stageIndex, float fade)
		{
			this.assetbundleName = assetbundleName;
			base.bar = bar;
			base.barProgress = barProgress;
			this.loopBars = loopBars;
			this.stageIndex = stageIndex;
			this.fade = fade;
		}
	}
}
