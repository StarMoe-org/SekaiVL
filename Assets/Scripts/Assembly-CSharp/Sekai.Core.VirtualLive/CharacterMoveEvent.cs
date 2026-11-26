using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class CharacterMoveEvent : BaseEvent
	{
		public global::UnityEngine.Vector3 Position;

		public string MoveKey;

		public float RotationY;
	}
}
