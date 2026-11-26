using System;
using UnityEngine;

namespace Sekai.VirtualLive
{
	[global::System.SerializableAttribute]
	public class PerformerStandingPositionData
	{
		[global::UnityEngine.SerializeField]
		private string positionKey;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 position;

		public string PositionKey
		{
			get
			{
				return positionKey;
			}
			set
			{
				positionKey = value;
			}
		}

		public global::UnityEngine.Vector3 Position
		{
			get
			{
				return position;
			}
			set
			{
				position = value;
			}
		}
	}
}
