using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class RenderAmbientLightBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[CustomLabel("カラー")]
		public global::UnityEngine.Color lightColor;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[CustomLabel("強さ")]
		public float intensity;
	}
}
