using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class RenderGlobalSettingsBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public struct Data
		{
			[CustomLabel("全体の明るさ")]
			public float globalIntensity;

			[CustomLabel("フォグ色")]
			public global::UnityEngine.Color fogColor;

			[CustomLabel("フォグ開始距離")]
			public float fogStart;

			[CustomLabel("フォグ終了距離")]
			public float fogEnd;

			[CustomLabel("高さフォグ色")]
			public global::UnityEngine.Color heightFogColor;

			[CustomLabel("高さフォグNear")]
			public float heightFogNear;

			[CustomLabel("高さフォグFar")]
			public float heightFogFar;

			[CustomLabel("DirectionalLight向き")]
			public global::UnityEngine.Vector3 directionalLightVector;

			public static Data operator +(Data data1, Data data2)
			{
				return new Data
				{
					globalIntensity = data1.globalIntensity + data2.globalIntensity,
					fogColor = 
					{
						r = data1.fogColor.r + data2.fogColor.r,
						g = data1.fogColor.g + data2.fogColor.g,
						b = data1.fogColor.b + data2.fogColor.b,
						a = data1.fogColor.a + data2.fogColor.a
					},
					fogStart = data1.fogStart + data2.fogStart,
					fogEnd = data1.fogEnd + data2.fogEnd,
					heightFogColor = 
					{
						r = data1.heightFogColor.r + data2.heightFogColor.r,
						g = data1.heightFogColor.g + data2.heightFogColor.g,
						b = data1.heightFogColor.b + data2.heightFogColor.b,
						a = data1.heightFogColor.a + data2.heightFogColor.a
					},
					heightFogNear = data1.heightFogNear + data2.heightFogNear,
					heightFogFar = data1.heightFogFar + data2.heightFogFar,
					directionalLightVector = 
					{
						x = data1.directionalLightVector.x + data2.directionalLightVector.x,
						y = data1.directionalLightVector.y + data2.directionalLightVector.y,
						z = data1.directionalLightVector.z + data2.directionalLightVector.z
					}
				};
			}

			public static Data operator *(Data data, float weight)
			{
				return new Data
				{
					globalIntensity = data.globalIntensity * weight,
					fogColor = 
					{
						r = data.fogColor.r * weight,
						g = data.fogColor.g * weight,
						b = data.fogColor.b * weight,
						a = data.fogColor.a * weight
					},
					fogStart = data.fogStart * weight,
					fogEnd = data.fogEnd * weight,
					heightFogColor = 
					{
						r = data.heightFogColor.r * weight,
						g = data.heightFogColor.g * weight,
						b = data.heightFogColor.b * weight,
						a = data.heightFogColor.a * weight
					},
					heightFogNear = data.heightFogNear * weight,
					heightFogFar = data.heightFogFar * weight,
					directionalLightVector = 
					{
						x = data.directionalLightVector.x * weight,
						y = data.directionalLightVector.y * weight,
						z = data.directionalLightVector.z * weight
					}
				};
			}
		}

		public Data data;
	}
}
