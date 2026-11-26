using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class RenderCharacterAmbientLightBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[CustomLabel("カラー")]
		public global::UnityEngine.Color lightColor;

		[CustomLabel("強さ")]
		public float intensity;

		[CustomLabel("発光")]
		public float brightness;
	}
}
