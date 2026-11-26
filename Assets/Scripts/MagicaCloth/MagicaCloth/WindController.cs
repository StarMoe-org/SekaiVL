using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public class WindController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.WindZone unityWindZone;

		[global::UnityEngine.SerializeField]
		private float unityWindZoneScale = 0.1f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Renderer arrowRenderer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Gradient arrowGradient = new global::UnityEngine.Gradient();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Transform> rotationTransforms = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject blastWavePrefab;

		[global::UnityEngine.SerializeField]
		private float blastWaveSpawnRadius = 3f;

		private float angleY;

		private float angleX;

		private MagicaDirectionalWind Wind => GetComponent<MagicaDirectionalWind>();

		private void Start()
		{
		}

		public void OnDirectionY(float value)
		{
			angleY = value;
			UpdateDirection();
		}

		public void OnDirectionX(float value)
		{
			angleX = value;
			UpdateDirection();
		}

		public void OnMain(float value)
		{
			Wind.Main = value;
			if ((bool)unityWindZone)
			{
				unityWindZone.windMain = unityWindZoneScale * value;
			}
			if ((bool)arrowRenderer)
			{
				global::UnityEngine.Gradient gradient = arrowGradient;
				float time;
				if (!(value / 50f < 0f))
				{
					float num = value / 50f;
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					time = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					time = 0f;
				}
				global::UnityEngine.Color color = gradient.Evaluate(time);
				arrowRenderer.material.color = color;
			}
		}

		public void OnTurbulence(float value)
		{
			Wind.Turbulence = value;
		}

		public void OnFrequency(float value)
		{
			Wind.Frequency = value;
		}

		public void OnBlastWave()
		{
			if (!(blastWavePrefab == null))
			{
				global::UnityEngine.Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
				float num = blastWaveSpawnRadius;
				UnityEngine.Object.Instantiate(blastWavePrefab, transform.TransformPoint(new global::UnityEngine.Vector3
				{
					x = insideUnitSphere.x * num,
					z = insideUnitSphere.z * num
				}), global::UnityEngine.Quaternion.identity);
			}
		}

		private void UpdateDirection()
		{
			float num = angleY;
			float num2 = angleX;
			global::UnityEngine.Quaternion localRotation = global::UnityEngine.Quaternion.Euler(num2, num, 0f);
			foreach (global::UnityEngine.Transform rotationTransform in rotationTransforms)
			{
				if ((bool)rotationTransform)
				{
					rotationTransform.localRotation = localRotation;
				}
			}
			Wind.DirectionAngleX = angleX;
			Wind.DirectionAngleY = angleY;
		}
	}
}
