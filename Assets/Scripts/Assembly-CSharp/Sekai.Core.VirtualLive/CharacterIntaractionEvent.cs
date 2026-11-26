using System;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class CharacterIntaractionEvent : BaseEvent
	{
		public enum InteractionActionType
		{
			PenlightSwing
		}

		public InteractionActionType InteractionType;
	}
}
