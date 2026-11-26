using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class StartLookAtByPosEvent : BaseEvent
	{
		public global::UnityEngine.Vector3 pos;

		public float speedRate;
	}
}
