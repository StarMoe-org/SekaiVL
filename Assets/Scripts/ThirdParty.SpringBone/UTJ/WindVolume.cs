using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace UTJ
{
	public class WindVolume : ForceProvider
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float weight;

		public float strength = 100f;

		public float amplitude = 1f;

		public float period = 1.5f;

		public float spinPeriod = 1.5f;

		public float peakDistance = 0.2f;

		private const float PI2 = (float)3.141592653589793 * 2f;

		private float positionalMultiplier;

		private float currentTime;

		private float timeFactor;

		private float spinTime;

		private global::UnityEngine.Vector3 offsetVector;

		public override global::UnityEngine.Vector3 GetForceOnBone(SpringBone springBone)
		{
			float num = weight;
			float num2 = strength;
			float x;
			float y;
			float z;
			if (!(num * num2 <= 0.0001f))
			{
				if (period <= 0.001f)
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
				}
				else
				{
					global::UnityEngine.Vector3 vector = transform.InverseTransformPoint(springBone.transform.position);
					float num3 = positionalMultiplier;
					float num4 = global::ReSekai.Decompiler.NativeImports.sinf(num3 * vector.x);
					float num5 = global::ReSekai.Decompiler.NativeImports.cosf(num3 * vector.z);
					float num6 = global::ReSekai.Decompiler.NativeImports.sinf(timeFactor + (num4 + num5));
					global::UnityEngine.Vector3 forward = transform.forward;
					float x2 = offsetVector.x;
					float y2 = offsetVector.y;
					float z2 = offsetVector.z;
					float num9;
					float num10;
					float num11;
					if ((float)global::System.Math.Sqrt((forward.z + num6 * z2) * (forward.z + num6 * z2) + ((forward.x + num6 * x2) * (forward.x + num6 * x2) + (forward.y + num6 * y2) * (forward.y + num6 * y2))) > 1E-05f)
					{
						float num7 = (forward.x + num6 * x2) / (float)global::System.Math.Sqrt((forward.z + num6 * z2) * (forward.z + num6 * z2) + ((forward.x + num6 * x2) * (forward.x + num6 * x2) + (forward.y + num6 * y2) * (forward.y + num6 * y2)));
						float num8 = (forward.y + num6 * y2) / (float)global::System.Math.Sqrt((forward.z + num6 * z2) * (forward.z + num6 * z2) + ((forward.x + num6 * x2) * (forward.x + num6 * x2) + (forward.y + num6 * y2) * (forward.y + num6 * y2)));
						num9 = (forward.z + num6 * z2) / (float)global::System.Math.Sqrt((forward.z + num6 * z2) * (forward.z + num6 * z2) + ((forward.x + num6 * x2) * (forward.x + num6 * x2) + (forward.y + num6 * y2) * (forward.y + num6 * y2)));
						num10 = num8;
						num11 = num7;
					}
					else
					{
						num11 = global::UnityEngine.Vector3.zero.x;
						num10 = global::UnityEngine.Vector3.zero.y;
						num9 = global::UnityEngine.Vector3.zero.z;
					}
					float windInfluence = springBone.windInfluence;
					x = num * num2 * num11 * windInfluence;
					y = num * num2 * num10 * windInfluence;
					z = num * num2 * num9 * windInfluence;
				}
			}
			else
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		private float GetPositionalFactor(float x, float y)
		{
			float num = positionalMultiplier;
			return global::ReSekai.Decompiler.NativeImports.sinf(num * x) + global::ReSekai.Decompiler.NativeImports.cosf(num * y);
		}

		private float AddPeriodically(float currentValue, float deltaValue, float period)
		{
			float num;
			for (num = currentValue + deltaValue; num >= period; num -= period)
			{
			}
			return num;
		}

		private void Update()
		{
			if (weight <= 0.0001f || period <= 0.001f)
			{
				return;
			}
			float num = peakDistance;
			float num2 = 0.0001f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			peakDistance = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3))))));
			float num6 = 0.0001f;
			float num7 = num;
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			positionalMultiplier = (float)3.141592653589793 * 2f / ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 & num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : ((!(num7 > num6)) ? num6 : num7))))));
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float num10 = currentTime;
			float num11 = period;
			float num12;
			for (num12 = deltaTime + num10; num12 >= num11; num12 -= num11)
			{
			}
			currentTime = num12;
			timeFactor = num12 * ((float)3.141592653589793 * 2f) / num11;
			global::UnityEngine.Vector3 up = transform.up;
			float num13 = spinPeriod;
			offsetVector = up;
			float num14;
			float num15;
			float num16;
			if (!(global::System.Math.Abs(num13) > 0.001f))
			{
				float x = up.x;
				float y = up.y;
				num14 = up.z;
				num15 = y;
				num16 = x;
			}
			else
			{
				float num17;
				for (num17 = deltaTime + spinTime; num17 >= num13; num17 -= num13)
				{
				}
				spinTime = num17;
				float num18 = global::ReSekai.Decompiler.NativeImports.cosf(num17 * ((float)3.141592653589793 * 2f) / num13);
				global::UnityEngine.Vector3 right = transform.right;
				float num19 = global::ReSekai.Decompiler.NativeImports.sinf(num17 * ((float)3.141592653589793 * 2f) / num13);
				global::UnityEngine.Vector3 up2 = transform.up;
				float num20 = num18 * right.x + num19 * up2.x;
				float num21 = num18 * right.y + num19 * up2.y;
				num14 = num18 * right.z + num19 * up2.z;
				num15 = num21;
				num16 = num20;
			}
			float num22 = amplitude;
			offsetVector = new global::UnityEngine.Vector3
			{
				x = num22 * num16,
				y = num22 * num15,
				z = num22 * num14
			};
		}

		private void OnDrawGizmos()
		{
			global::UnityEngine.Vector3 position = transform.position;
			float num = strength;
			global::UnityEngine.Vector3 forward = transform.forward;
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[3];
			if (array.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = global::UnityEngine.Vector3.zero;
			global::UnityEngine.Vector3 up = transform.up;
			array[1] = new global::UnityEngine.Vector3
			{
				x = up.x * 0.02f,
				y = up.y * 0.02f,
				z = up.z * 0.02f
			};
			global::UnityEngine.Vector3 up2 = transform.up;
			int num2 = array.Length;
			array[2] = new global::UnityEngine.Vector3
			{
				x = up2.x * -0.02f,
				y = up2.y * -0.02f,
				z = up2.z * -0.02f
			};
			if (num2 < 1)
			{
				return;
			}
			long num3 = 0L;
			while (true)
			{
				float x = array[(nint)num3].x;
				float y = array[(nint)num3].y;
				float z = array[(nint)num3].z;
				global::UnityEngine.Vector3 origin = new global::UnityEngine.Vector3
				{
					x = position.x + x,
					y = position.y + y,
					z = position.z + z
				};
				global::UnityEngine.Vector3 destination = default;
				float x2 = position.x;
				float num8;
				if (!(num < 0.1f))
				{
					float num4 = 1f;
					float num5 = num;
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
				}
				else
				{
					num8 = 0.1f;
				}
				destination.x = x2 + num8 * forward.x + x;
				float y2 = position.y;
				float num13;
				if (!(num < 0.1f))
				{
					float num9 = 1f;
					float num10 = num;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
				}
				else
				{
					num13 = 0.1f;
				}
				destination.y = y2 + num13 * forward.y + y;
				float z2 = position.z;
				float num18;
				if (!(num < 0.1f))
				{
					float num14 = 1f;
					float num15 = num;
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
					uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
				}
				else
				{
					num18 = 0.1f;
				}
				destination.z = z2 + num18 * forward.z + z;
				GizmoUtil.DrawArrow(origin, destination, new global::UnityEngine.Color
				{
					r = 0.5f,
					g = 0.5f,
					b = 0.5f,
					a = 1f
				}, 0.1f);
				if (num3 + 1L >= array.Length)
				{
					break;
				}
				num3++;
			}
		}
	}
}
