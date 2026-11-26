using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace UTJ
{
	[global::System.SerializableAttribute]
	public class AngleLimits
	{
		public bool active;

		[global::UnityEngine.RangeAttribute(-180f, 0f)]
		public float min;

		[global::UnityEngine.RangeAttribute(0f, 180f)]
		public float max;

		public static global::UnityEngine.Vector3 GetAngleVector(global::UnityEngine.Vector3 sideVector, global::UnityEngine.Vector3 forwardVector, float degrees)
		{
			float sine = default;
			float cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(degrees * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
			return new global::UnityEngine.Vector3
			{
				x = sideVector.x * sine + forwardVector.x * cosine,
				y = sideVector.y * sine + forwardVector.y * cosine,
				z = sideVector.z * sine + forwardVector.z * cosine
			};
		}

		public void CopyTo(AngleLimits target)
		{
			target.active = active;
			float num = min;
			float num2 = max;
			target.min = num;
			target.max = num2;
		}

		private static float ComputeFalloff(float value, float range)
		{
			if (range > 0f)
			{
				if (!(range <= 0.0001f))
				{
					goto IL_0060;
				}
			}
			else if (!(range >= -0.0001f))
			{
				goto IL_0060;
			}
			return 0f;
			IL_0060:
			if (value / range < 0f)
			{
				return 0f;
			}
			float num = value / range;
			float num2 = 1f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3)))));
		}

		public bool ConstrainVector(global::UnityEngine.Vector3 basisSide, global::UnityEngine.Vector3 basisUp, global::UnityEngine.Vector3 basisForward, float springStrength, float deltaTime, ref global::UnityEngine.Vector3 vector)
		{
			float x = vector.x;
			float y = vector.y;
			float z = vector.z;
			float num6;
			if (!(basisSide.z * ((z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (1f / (float)global::System.Math.Sqrt((z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + ((x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))))))) + (basisSide.x * ((x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (1f / (float)global::System.Math.Sqrt((z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + ((x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))))))) + basisSide.y * ((y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (1f / (float)global::System.Math.Sqrt((z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + ((x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y)))))))) < -1f))
			{
				float num = basisSide.z * ((z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (1f / (float)global::System.Math.Sqrt((z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + ((x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))))))) + (basisSide.x * ((x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (1f / (float)global::System.Math.Sqrt((z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + ((x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))))))) + basisSide.y * ((y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (1f / (float)global::System.Math.Sqrt((z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + ((x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))))))));
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				num6 = -1f;
			}
			double num7 = global::ReSekai.Decompiler.NativeImports.asin(num6);
			float num8 = min;
			float num9 = max;
			float num10;
			if (((!((((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime < num8) ? num8 : ((!((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime > num9)) ? ((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime) : num9)) < 0f)) ? num9 : num8) > 0f)
			{
				if (!(((!((((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime < num8) ? num8 : ((!((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime > num9)) ? ((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime) : num9)) < 0f)) ? num9 : num8) <= 0.0001f))
				{
					goto IL_101d;
				}
				num10 = 0f;
			}
			else
			{
				if (!(((!((((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime < num8) ? num8 : ((!((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime > num9)) ? ((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime) : num9)) < 0f)) ? num9 : num8) >= -0.0001f))
				{
					goto IL_101d;
				}
				num10 = 0f;
			}
			goto IL_1481;
			IL_101d:
			if ((((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime < num8) ? num8 : ((!((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime > num9)) ? ((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime) : num9)) / ((!((((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime < num8) ? num8 : ((!((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime > num9)) ? ((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime) : num9)) < 0f)) ? num9 : num8) < 0f)
			{
				num10 = 0f;
			}
			else
			{
				float num11 = (((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime < num8) ? num8 : ((!((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime > num9)) ? ((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime) : num9)) / ((!((((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime < num8) ? num8 : ((!((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime > num9)) ? ((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime) : num9)) < 0f)) ? num9 : num8);
				float num12 = 1f;
				float num13 = num11;
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				num10 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
			}
			IL_1481:
			double sine = default;
			double cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincos(((!((((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime < num8) ? num8 : ((!((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime > num9)) ? ((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime) : num9)) < 0f)) ? num9 : num8) * num10 * ((float)3.141592653589793 / 180f), ref sine, ref cosine);
			vector = new global::UnityEngine.Vector3
			{
				x = basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y)) + (float)global::System.Math.Sqrt((z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + ((x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))))) * (basisSide.x * (float)sine + basisForward.x * (float)cosine),
				y = basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y)) + (float)global::System.Math.Sqrt((z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + ((x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))))) * (basisSide.y * (float)sine + basisForward.y * (float)cosine),
				z = basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y)) + (float)global::System.Math.Sqrt((z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (z - basisUp.z * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + ((x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (x - basisUp.x * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) + (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))) * (y - basisUp.y * (basisUp.z * z + (basisUp.x * x + basisUp.y * y))))) * (basisSide.z * (float)sine + basisForward.z * (float)cosine)
			};
			return ((!((((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime < num8) ? num8 : ((!((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime > num9)) ? ((float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime) : num9)) < 0f)) ? num9 : num8) * num10 != (float)num7 * 57.29578f - (float)num7 * 57.29578f * springStrength * deltaTime * deltaTime;
		}
	}
}
