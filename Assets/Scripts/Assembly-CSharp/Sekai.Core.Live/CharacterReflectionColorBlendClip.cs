using UnityEngine;

namespace Sekai.Core.Live
{
	public class CharacterReflectionColorBlendClip : CharacterClip
	{
		[global::UnityEngine.SerializeField]
		public ReflectionBlendMode BlendMode;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.ColorUsageAttribute(true, false)]
		public global::UnityEngine.Color BlendColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};
	}
}
