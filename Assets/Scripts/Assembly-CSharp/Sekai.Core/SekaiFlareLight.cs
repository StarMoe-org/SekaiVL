using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteAlways]
	public class SekaiFlareLight : global::UnityEngine.MonoBehaviour
	{
		public static class Property
		{
			public static readonly int FlareLightFactor = global::UnityEngine.Shader.PropertyToID("_SekaiFlareLightFactor");

			public static readonly int FlareLightColor = global::UnityEngine.Shader.PropertyToID("_SekaiFlareLightColor");

			public static readonly string EnableFlareKeyword = "ENABLE_FLARE";
		}

		public static class Parameter
		{
			public static global::UnityEngine.Color LightColor = default;

			public static global::UnityEngine.Vector3 LightPosition = global::UnityEngine.Vector3.zero;

			public static float LightSize = 0f;
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 2f)]
		private float intensity;

		[global::UnityEngine.RangeAttribute(0f, 10f)]
		[global::UnityEngine.SerializeField]
		private float size = 3f;

		public global::UnityEngine.Color Color
		{
			get
			{
				return color;
			}
			set
			{
				color = value;
			}
		}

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

		public float Size
		{
			get
			{
				return size;
			}
			set
			{
				size = value;
			}
		}

		public void Reset()
		{
			intensity = 0f;
			size = 0f;
			color = new global::UnityEngine.Color
			{
				a = 1f
			};
		}

		private void LateUpdate()
		{
			global::UnityEngine.Color color = this.color;
			float num = intensity;
			Parameter.LightColor = new global::UnityEngine.Color
			{
				r = color.r * num,
				g = color.g * num,
				b = color.b * num,
				a = color.a * num
			};
			Parameter.LightPosition = transform.position;
			Parameter.LightSize = size;
		}
	}
}
