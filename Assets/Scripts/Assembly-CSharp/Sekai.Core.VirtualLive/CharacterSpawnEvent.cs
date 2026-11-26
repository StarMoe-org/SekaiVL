using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class CharacterSpawnEvent : BaseEvent, IMCEffect
	{
		public global::UnityEngine.Vector3 Position;

		public int HeadCostume3dId;

		public int BodyCostume3dId;

		public float RotationY;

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
