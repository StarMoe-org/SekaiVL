using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class StageObjectSpawnEvent : BaseEvent
	{
		public string ObjectKey;

		public global::UnityEngine.Vector3 Position;

		public float Rotation;
	}
}
