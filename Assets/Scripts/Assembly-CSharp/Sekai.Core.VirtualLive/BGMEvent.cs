using System;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class BGMEvent : BaseEvent
	{
		public enum BGMPlayState
		{
			ON,
			OFF
		}

		public string BGMKey;

		public BGMPlayState Play;
	}
}
