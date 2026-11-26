using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class RenderStagePointLightBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public struct Data
		{
			[CustomLabel("色")]
			public global::UnityEngine.Color color;

			[CustomLabel("強さ")]
			public float intensity;

			[CustomLabel("Near")]
			public float near;

			[CustomLabel("Far")]
			public float far;

			[CustomLabel("位置")]
			public global::UnityEngine.Vector3 position;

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
					near = data1.near + data2.near,
					far = data1.far + data2.far,
					position = 
					{
						x = data1.position.x + data2.position.x,
						y = data1.position.y + data2.position.y,
						z = data1.position.z + data2.position.z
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
					near = data.near * weight,
					far = data.far * weight,
					position = 
					{
						x = data.position.x * weight,
						y = data.position.y * weight,
						z = data.position.z * weight
					}
				};
			}
		}

		public Data data;
	}
}
