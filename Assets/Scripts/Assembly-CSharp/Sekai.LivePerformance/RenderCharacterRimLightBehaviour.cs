using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class RenderCharacterRimLightBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public struct Data
		{
			[CustomLabel("色")]
			public global::UnityEngine.Color color;

			[CustomLabel("強さ")]
			public float intensity;

			[CustomLabel("発光")]
			public float brightness;

			[CustomLabel("方向")]
			public global::UnityEngine.Vector3 vector;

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
					brightness = data1.brightness + data2.brightness,
					vector = 
					{
						x = data1.vector.x + data2.vector.x,
						y = data1.vector.y + data2.vector.y,
						z = data1.vector.z + data2.vector.z
					}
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
					brightness = data.brightness * weight,
					vector = 
					{
						x = data.vector.x * weight,
						y = data.vector.y * weight,
						z = data.vector.z * weight
					}
				};
			}
		}

		public Data data;
	}
}
