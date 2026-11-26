using System;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class StartLookAtByCharaEvent : BaseEvent
	{
		public int targetCharacter3dId = -1;

		public float speedRate;
	}
}
