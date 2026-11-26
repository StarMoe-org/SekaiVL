using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class GlobalSpotlightEvent : BaseEvent
	{
		public global::UnityEngine.Vector3 CenterPosition;

		public float FadeStartRadius;

		public float FadeEndRadius;
	}
}
