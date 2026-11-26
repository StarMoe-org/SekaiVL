using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class ActionTimeEvent : PerformanceEvent, IPersistentEvent
	{
		[global::UnityEngine.SerializeField]
		private float duration;

		[global::UnityEngine.SerializeField]
		private int avatarMotionId;

		public float Duration => duration;

		public int AvatarMotionId => avatarMotionId;

		public ActionTimeEvent(int bar, float barProgress, float duration, int avatarMotionId)
		{
			base.bar = bar;
			base.barProgress = barProgress;
			this.duration = duration;
			this.avatarMotionId = avatarMotionId;
		}
	}
}
