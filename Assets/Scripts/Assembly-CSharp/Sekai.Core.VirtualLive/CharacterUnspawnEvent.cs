using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class CharacterUnspawnEvent : BaseEvent, IMCEffect
	{
		[global::UnityEngine.SerializeField]
		private string effectKey;

		public bool UseCharacterFade;

		public string EffectKey
		{
			get
			{
				return effectKey;
			}
			set
			{
				effectKey = value;
			}
		}
	}
}
