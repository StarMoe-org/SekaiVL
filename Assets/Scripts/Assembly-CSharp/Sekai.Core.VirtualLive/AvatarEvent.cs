using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class AvatarEvent : PerformanceEvent
	{
		[global::UnityEngine.SerializeField]
		private int avatarMotionId;

		[global::UnityEngine.SerializeField]
		private float loopBars;

		[global::UnityEngine.SerializeField]
		private float offset;

		public int AvatarMotionId => avatarMotionId;

		public float LoopBars => loopBars;

		public float Offset => offset;

		public AvatarEvent(int bar, float barProgress, int avatarMotionId, float loopBars, float offset)
		{
			base.bar = bar;
			base.barProgress = barProgress;
			this.avatarMotionId = avatarMotionId;
			this.loopBars = loopBars;
			this.offset = offset;
		}
	}
}
