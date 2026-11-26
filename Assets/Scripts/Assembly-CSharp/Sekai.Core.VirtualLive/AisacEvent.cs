using System;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class AisacEvent : BaseEvent
	{
		public global::Sekai.AisacKey AisacKey;

		public float Volume;
	}
}
