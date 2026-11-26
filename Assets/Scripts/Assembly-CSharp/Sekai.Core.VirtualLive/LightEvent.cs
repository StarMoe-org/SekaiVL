using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class LightEvent : BaseEvent
	{
		public enum TargetLight
		{
			Stage,
			Character
		}

		public TargetLight Target;

		public global::UnityEngine.Color LightColor;

		public global::UnityEngine.Color RimColor;

		public float Intensity;
	}
}
