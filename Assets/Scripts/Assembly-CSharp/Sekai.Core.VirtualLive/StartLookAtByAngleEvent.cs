using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class StartLookAtByAngleEvent : BaseEvent
	{
		public global::UnityEngine.Vector2 angle;

		public float speedRate;
	}
}
