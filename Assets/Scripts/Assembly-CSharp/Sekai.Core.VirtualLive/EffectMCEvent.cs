using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class EffectMCEvent : BaseEvent, IMCEffect
	{
		[global::UnityEngine.SerializeField]
		private string effectKey;

		public global::UnityEngine.Vector3 Position;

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
