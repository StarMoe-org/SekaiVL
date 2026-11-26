using System;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class FarAvatarPenlightBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public class EventData
		{
			[CustomLabel("ペンライト表示")]
			public bool isVisible = true;
		}

		public EventData eventData;
	}
}
