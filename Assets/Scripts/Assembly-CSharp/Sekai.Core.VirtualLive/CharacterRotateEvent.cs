using System;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class CharacterRotateEvent : BaseEvent
	{
		public string RotationKey;

		public float RotationY;
	}
}
