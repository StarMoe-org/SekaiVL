using System;
using System.Collections;
using UnityEngine;

namespace MagicaCloth
{
	public class BlastWaveController : global::UnityEngine.MonoBehaviour
	{
		public MagicaAreaWind wind;

		public float attenuationStartTime = 1f;

		public float attenuationTime = 1f;

		private global::System.Collections.IEnumerator Start()
		{
			if (!wind)
			{
				yield break;
			}
			float main = wind.Main;
			yield return new global::UnityEngine.WaitForSeconds(attenuationStartTime);
			float time = 0f;
			float num = 0f;
			while (true)
			{
				float num2 = attenuationTime;
				if (!(num < num2))
				{
					break;
				}
				MagicaAreaWind magicaAreaWind = wind;
				float num3 = main;
				float num9;
				if (!(1f - num / num2 < 0f))
				{
					float num4 = 1f - num / num2;
					float num5 = 1f;
					float num6 = num4;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					num9 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
				}
				else
				{
					num9 = 0f;
				}
				magicaAreaWind.Main = num9 * num3;
				time += global::UnityEngine.Time.deltaTime;
				yield return null;
				num = time;
			}
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
