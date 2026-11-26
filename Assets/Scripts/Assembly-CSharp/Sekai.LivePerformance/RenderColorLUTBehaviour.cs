using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class RenderColorLUTBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[CustomLabel("テクスチャ")]
		public global::UnityEngine.Texture3D texture3D;

		[CustomLabel("適用率")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float amount = 1f;

		[CustomLabel("全画面に適用")]
		public bool isWholeLut = true;

		[CustomLabel("LUTがかかる位置")]
		public global::UnityEngine.Vector2 lutPoint = default;

		[CustomLabel("LUTがかからない位置")]
		public global::UnityEngine.Vector2 nonLutPoint = default;
	}
}
