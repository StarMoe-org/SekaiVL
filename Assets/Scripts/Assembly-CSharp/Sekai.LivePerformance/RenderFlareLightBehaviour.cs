using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class RenderFlareLightBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public struct Data
		{
			[CustomLabel("色")]
			public global::UnityEngine.Color color;

			[CustomLabel("強さ")]
			public float intensity;

			[CustomLabel("サイズ")]
			public float size;

			public static Data operator +(Data data1, Data data2)
			{
				return new Data
				{
					color = 
					{
						r = data1.color.r + data2.color.r,
						g = data1.color.g + data2.color.g,
						b = data1.color.b + data2.color.b,
						a = data1.color.a + data2.color.a
					},
					intensity = data1.intensity + data2.intensity,
					size = data1.size + data2.size
				};
			}

			public static Data operator *(Data data, float weight)
			{
				return new Data
				{
					color = 
					{
						r = data.color.r * weight,
						g = data.color.g * weight,
						b = data.color.b * weight,
						a = data.color.a * weight
					},
					intensity = data.intensity * weight,
					size = data.size * weight
				};
			}
		}

		public Data data;
	}
}
