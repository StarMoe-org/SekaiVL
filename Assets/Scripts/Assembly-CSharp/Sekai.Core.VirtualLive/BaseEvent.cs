using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class BaseEvent
	{
		[global::UnityEngine.SerializeField]
		public int Id;

		[global::UnityEngine.SerializeField]
		public float Time;

		public float Duration;

		public int Character3dId = -1;

		public string FaicialKey;

		public string MotionKey;
	}
}
