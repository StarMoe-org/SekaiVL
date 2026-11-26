using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteInEditMode]
	public class SekaiCharacterAmbientLight : global::UnityEngine.MonoBehaviour
	{
		private static class CharacterAmbientShaderPropertyID
		{
			public static readonly int SekaiCharacterAmbientLightIntensityArray = global::UnityEngine.Shader.PropertyToID("_SekaiCharacterAmbientLightIntensityArray");

			public static readonly int SekaiCharacterAmbientLightColorArray = global::UnityEngine.Shader.PropertyToID("_SekaiCharacterAmbientLightColorArray");

			public static readonly int SekaiCharacterSpecularColorArray = global::UnityEngine.Shader.PropertyToID("_SekaiCharacterSpecularColorArray");

			public static readonly int SekaiCharacterOutlineColorArray = global::UnityEngine.Shader.PropertyToID("_SekaiCharacterOutlineColorArray");

			public static readonly int SekaiCharacterOutlineBlendingArray = global::UnityEngine.Shader.PropertyToID("_SekaiCharacterOutlineBlendingArray");
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color ambientColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float intensity = 1f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color specularColor;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color outlineColor;

		[global::UnityEngine.TooltipAttribute("テクスチャカラーやライティングを考慮したアウトラインカラーと, SekaiCharacterAmbientLight.outlineColorのブレンド率. 0...テクスチャカラーやライティングを考慮したアウトラインカラー. 1...SekaiCharacterAmbientLight.outlineColor. ブレンド率の初期値は0.5f.")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float outlineBlending;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private int formationId;

		private static float[] intensityArray = new float[12];

		private static global::UnityEngine.Vector4[] colorArray = new global::UnityEngine.Vector4[12];

		private static global::UnityEngine.Vector4[] specularColorArray = new global::UnityEngine.Vector4[12];

		private static global::UnityEngine.Vector4[] outlineColorArray = new global::UnityEngine.Vector4[12];

		private static float[] outlineBlendingArray = new float[12];

		public float Intensity
		{
			get
			{
				return intensity;
			}
			set
			{
				intensity = value;
			}
		}

		public global::UnityEngine.Color Color
		{
			get
			{
				return ambientColor;
			}
			set
			{
				ambientColor = value;
			}
		}

		public int FormationId
		{
			get
			{
				return formationId;
			}
			set
			{
				formationId = value;
			}
		}

		public void Reset()
		{
			intensity = 1f;
			ambientColor = new global::UnityEngine.Color
			{
				r = 0.5f,
				g = 0.5f,
				b = 0.5f,
				a = 1f
			};
		}

		private void Update()
		{
			float[] array = intensityArray;
			int num = formationId;
			array[num] = intensity;
			global::UnityEngine.Vector4[] array2 = colorArray;
			global::UnityEngine.Color color = ambientColor;
			array2[num] = new global::UnityEngine.Vector4
			{
				x = color.r,
				y = color.g,
				z = color.b,
				w = color.a
			};
			global::UnityEngine.Vector4[] array3 = specularColorArray;
			int num2 = formationId;
			global::UnityEngine.Color color2 = specularColor;
			array3[num2] = new global::UnityEngine.Vector4
			{
				x = color2.r,
				y = color2.g,
				z = color2.b,
				w = color2.a
			};
			global::UnityEngine.Vector4[] array4 = outlineColorArray;
			int num3 = formationId;
			global::UnityEngine.Color color3 = outlineColor;
			array4[num3] = new global::UnityEngine.Vector4
			{
				x = color3.r,
				y = color3.g,
				z = color3.b,
				w = color3.a
			};
			outlineBlendingArray[formationId] = outlineBlending;
			global::UnityEngine.Shader.SetGlobalFloatArray(CharacterAmbientShaderPropertyID.SekaiCharacterAmbientLightIntensityArray, intensityArray);
			global::UnityEngine.Shader.SetGlobalVectorArray(CharacterAmbientShaderPropertyID.SekaiCharacterAmbientLightColorArray, colorArray);
			global::UnityEngine.Shader.SetGlobalVectorArray(CharacterAmbientShaderPropertyID.SekaiCharacterSpecularColorArray, specularColorArray);
			global::UnityEngine.Shader.SetGlobalVectorArray(CharacterAmbientShaderPropertyID.SekaiCharacterOutlineColorArray, outlineColorArray);
			global::UnityEngine.Shader.SetGlobalFloatArray(CharacterAmbientShaderPropertyID.SekaiCharacterOutlineBlendingArray, outlineBlendingArray);
		}

		public SekaiCharacterAmbientLight()
		{
			specularColor.r = 1f;
			specularColor.g = 1f;
			specularColor.b = 1f;
			specularColor.a = 1f;
			outlineColor.r = 0f;
			outlineColor.g = 0f;
			outlineColor.b = 0f;
			outlineColor.a = 1f;
			outlineBlending = 0.5f;
		}
	}
}
