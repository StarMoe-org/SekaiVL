using System;
using ReSekai.Decompiler;
using Unity.Mathematics;
using UnityEngine;

namespace Sekai.Rendering
{
	[global::UnityEngine.ExecuteAlways]
	public class ExtraBone : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Transform referenceBone;

		[global::UnityEngine.SerializeField]
		public global::Unity.Mathematics.math.RotationOrder rotationOrder;

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		[global::UnityEngine.SerializeField]
		public float coefficient;

		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Vector3 defaultEulerAngles;

		[global::UnityEngine.SerializeField]
		public bool axisX;

		[global::UnityEngine.SerializeField]
		public bool axisY;

		[global::UnityEngine.SerializeField]
		public bool axisZ;

		private global::UnityEngine.Quaternion defaultRotation;

		private void Start()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				if (!(referenceBone == null))
				{
					Initialize();
					return;
				}
				global::UnityEngine.Debug.LogError("Reference Boneが指定されていません");
				enabled = false;
			}
			Initialize();
		}

		private void Initialize()
		{
			float x = defaultEulerAngles.x;
			float y = defaultEulerAngles.y;
			float z = defaultEulerAngles.z;
			defaultRotation = global::UnityEngine.Quaternion.Euler(x, y, z);
		}

		private void LateUpdate()
		{
			global::UnityEngine.Vector3 vector = referenceBone.localRotation.eulerAngles;
			global::UnityEngine.Vector3 vector2 = vector;
			bool flag = axisX;
			bool flag2 = axisY;
			float num = coefficient;
			bool flag3 = axisZ;
			global::Unity.Mathematics.float3 float5 = new global::UnityEngine.Vector3
			{
				x = (flag ? vector2.x : 0f) * -(((!(num > 0f)) ? 0f : 1f) - ((!(num < 0f)) ? 0f : 1f)),
				y = (flag2 ? vector2.y : 0f) * -(((!(num > 0f)) ? 0f : 1f) - ((!(num < 0f)) ? 0f : 1f)),
				z = (flag3 ? vector2.z : 0f) * -(((!(num > 0f)) ? 0f : 1f) - ((!(num < 0f)) ? 0f : 1f))
			};
			global::UnityEngine.Quaternion b = ConvertEulerToQuaternion(rotationOrder: rotationOrder, euler: new global::Unity.Mathematics.float3
			{
				x = float5.x * ((float)3.141592653589793 / 180f),
				y = float5.y * ((float)3.141592653589793 / 180f),
				z = float5.z * ((float)3.141592653589793 / 180f)
			});
			transform.localRotation = global::UnityEngine.Quaternion.Lerp(defaultRotation, b, global::System.Math.Abs(coefficient));
		}

		private (global::Unity.Mathematics.float3x3, global::Unity.Mathematics.float3x3, global::Unity.Mathematics.float3x3) EulerToRotationMatrix(global::Unity.Mathematics.float3 euler)
		{
			double num = global::ReSekai.Decompiler.NativeImports.cos(euler.x);
			double num2 = global::ReSekai.Decompiler.NativeImports.sin(euler.x);
			double num3 = global::ReSekai.Decompiler.NativeImports.cos(euler.y);
			double num4 = global::ReSekai.Decompiler.NativeImports.sin(euler.y);
			double num5 = global::ReSekai.Decompiler.NativeImports.cos(euler.z);
			double num6 = global::ReSekai.Decompiler.NativeImports.sin(euler.z);
			(global::Unity.Mathematics.float3x3, global::Unity.Mathematics.float3x3, global::Unity.Mathematics.float3x3) result = default;
			result = (new global::Unity.Mathematics.float3x3
			{
				c0 = 
				{
					x = 1f
				},
				c1 = 
				{
					y = (float)num,
					z = (float)num2
				},
				c2 = 
				{
					y = -(float)num2,
					z = (float)num
				}
			}, new global::Unity.Mathematics.float3x3
			{
				c0 = 
				{
					x = (float)num3,
					z = -(float)num4
				},
				c1 = 
				{
					y = 1f
				},
				c2 = 
				{
					x = (float)num4,
					z = (float)num3
				}
			}, new global::Unity.Mathematics.float3x3
			{
				c0 = 
				{
					x = (float)num5,
					y = (float)num6
				},
				c1 = 
				{
					x = -(float)num6,
					y = (float)num5
				},
				c2 = 
				{
					z = 1f
				}
			});
			return result;
		}

		private global::Unity.Mathematics.float3 RotationMatrixToEuler(global::Unity.Mathematics.float3x3 rotationMatrix)
		{
			double num = global::ReSekai.Decompiler.NativeImports.asin(-rotationMatrix.c0.z);
			double num2 = global::ReSekai.Decompiler.NativeImports.atan2(rotationMatrix.c1.z, rotationMatrix.c2.z);
			double num3 = global::ReSekai.Decompiler.NativeImports.atan2(rotationMatrix.c0.y, rotationMatrix.c0.x);
			return new global::Unity.Mathematics.float3
			{
				x = (float)num2,
				y = (float)num,
				z = (float)num3
			};
		}

		public static global::Unity.Mathematics.quaternion QuaternionFromMatrix(global::Unity.Mathematics.float3x3 m)
		{
			global::Unity.Mathematics.quaternion result = default;
			ref global::Unity.Mathematics.float4 value = ref result.value;
			float num = m.c2.y - m.c1.z;
			float num2 = m.c0.x + 1f - m.c1.y - m.c2.z;
			float num3 = 0f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			float x;
			if (num * ((float)global::System.Math.Sqrt((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 > num3)) ? num3 : num4)))))) * 0.5f) >= 0f)
			{
				float num7 = m.c0.x + 1f - m.c1.y - m.c2.z;
				float num8 = 0f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				x = (float)global::System.Math.Sqrt((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9)))))) * 0.5f;
			}
			else
			{
				float num12 = m.c0.x + 1f - m.c1.y - m.c2.z;
				float num13 = 0f;
				float num14 = num12;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				x = -((float)global::System.Math.Sqrt((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 > num13)) ? num13 : num14)))))) * 0.5f);
			}
			value.x = x;
			ref global::Unity.Mathematics.float4 value2 = ref result.value;
			float num17 = 1f - m.c0.x + m.c1.y - m.c2.z;
			float num18 = 0f;
			float num19 = num17;
			uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
			uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
			float y;
			if ((float)global::System.Math.Sqrt((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 & num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 > num18)) ? num18 : num19)))))) * 0.5f * (m.c0.z - m.c2.x) >= 0f)
			{
				float num22 = 1f - m.c0.x + m.c1.y - m.c2.z;
				float num23 = 0f;
				float num24 = num22;
				uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
				y = (float)global::System.Math.Sqrt((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 & num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 > num23)) ? num23 : num24)))))) * 0.5f;
			}
			else
			{
				float num27 = 1f - m.c0.x + m.c1.y - m.c2.z;
				float num28 = 0f;
				float num29 = num27;
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
				uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				y = -((float)global::System.Math.Sqrt((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 & num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(num29 > num28)) ? num28 : num29)))))) * 0.5f);
			}
			value2.y = y;
			ref global::Unity.Mathematics.float4 value3 = ref result.value;
			float num32 = 1f - m.c0.x - m.c1.y + m.c2.z;
			float num33 = 0f;
			float num34 = num32;
			uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
			uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
			float z;
			if ((float)global::System.Math.Sqrt((num34 == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 & num36)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : ((!(num34 > num33)) ? num33 : num34)))))) * 0.5f * (m.c1.x - m.c0.y) >= 0f)
			{
				float num37 = 1f - m.c0.x - m.c1.y + m.c2.z;
				float num38 = 0f;
				float num39 = num37;
				uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
				uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
				z = (float)global::System.Math.Sqrt((num39 == num38) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 & num41)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : ((!(num39 > num38)) ? num38 : num39)))))) * 0.5f;
			}
			else
			{
				float num42 = 1f - m.c0.x - m.c1.y + m.c2.z;
				float num43 = 0f;
				float num44 = num42;
				uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
				uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
				z = -((float)global::System.Math.Sqrt((num44 == num43) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 & num46)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : ((!(num44 > num43)) ? num43 : num44)))))) * 0.5f);
			}
			value3.z = z;
			ref global::Unity.Mathematics.float4 value4 = ref result.value;
			float num47 = m.c0.x + 1f + m.c1.y + m.c2.z;
			float num48 = 0f;
			float num49 = num47;
			uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
			uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
			value4.w = (float)global::System.Math.Sqrt((num49 == num48) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 & num51)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : ((!(num49 > num48)) ? num48 : num49)))))) * 0.5f;
			return result;
		}

		private global::Unity.Mathematics.float3 ConvertEulerRotationOrder(global::Unity.Mathematics.float3 euler, global::Unity.Mathematics.math.RotationOrder rotationOrder)
		{
			(global::Unity.Mathematics.float3x3, global::Unity.Mathematics.float3x3, global::Unity.Mathematics.float3x3) tuple = EulerToRotationMatrix(euler);
			float num12;
			float num13;
			float num14;
			float num15;
			float num16;
			float num17;
			float z;
			float y;
			float x;
			float z2;
			float y2;
			float x2;
			if (rotationOrder != global::Unity.Mathematics.math.RotationOrder.XYZ)
			{
				float num = (tuple.Item1.c2.x * tuple.Item3.c0.x + tuple.Item1.c2.y * tuple.Item3.c1.x + tuple.Item3.c2.x * tuple.Item1.c2.z) * tuple.Item2.c0.z + ((tuple.Item3.c0.x * tuple.Item1.c0.x + tuple.Item3.c1.x * tuple.Item1.c0.y + tuple.Item3.c2.x * tuple.Item1.c0.z) * tuple.Item2.c0.x + (tuple.Item3.c0.x * tuple.Item1.c1.x + tuple.Item3.c1.x * tuple.Item1.c1.y + tuple.Item3.c2.x * tuple.Item1.c1.z) * tuple.Item2.c0.y);
				float num2 = (tuple.Item1.c2.y * tuple.Item3.c1.y + tuple.Item1.c2.x * tuple.Item3.c0.y + tuple.Item3.c2.y * tuple.Item1.c2.z) * tuple.Item2.c0.z + ((tuple.Item3.c0.y * tuple.Item1.c0.x + tuple.Item3.c1.y * tuple.Item1.c0.y + tuple.Item3.c2.y * tuple.Item1.c0.z) * tuple.Item2.c0.x + (tuple.Item3.c0.y * tuple.Item1.c1.x + tuple.Item3.c1.y * tuple.Item1.c1.y + tuple.Item3.c2.y * tuple.Item1.c1.z) * tuple.Item2.c0.y);
				float num3 = tuple.Item2.c0.z * (tuple.Item3.c0.z * tuple.Item1.c2.x + tuple.Item3.c1.z * tuple.Item1.c2.y + tuple.Item1.c2.z * tuple.Item3.c2.z) + (tuple.Item2.c0.x * (tuple.Item3.c0.z * tuple.Item1.c0.x + tuple.Item3.c1.z * tuple.Item1.c0.y + tuple.Item1.c0.z * tuple.Item3.c2.z) + tuple.Item2.c0.y * (tuple.Item3.c0.z * tuple.Item1.c1.x + tuple.Item3.c1.z * tuple.Item1.c1.y + tuple.Item1.c1.z * tuple.Item3.c2.z));
				float num4 = (tuple.Item1.c2.x * tuple.Item3.c0.x + tuple.Item1.c2.y * tuple.Item3.c1.x + tuple.Item3.c2.x * tuple.Item1.c2.z) * tuple.Item2.c1.z + ((tuple.Item3.c0.x * tuple.Item1.c0.x + tuple.Item3.c1.x * tuple.Item1.c0.y + tuple.Item3.c2.x * tuple.Item1.c0.z) * tuple.Item2.c1.x + (tuple.Item3.c0.x * tuple.Item1.c1.x + tuple.Item3.c1.x * tuple.Item1.c1.y + tuple.Item3.c2.x * tuple.Item1.c1.z) * tuple.Item2.c1.y);
				float num5 = (tuple.Item1.c2.y * tuple.Item3.c1.y + tuple.Item1.c2.x * tuple.Item3.c0.y + tuple.Item3.c2.y * tuple.Item1.c2.z) * tuple.Item2.c1.z + ((tuple.Item3.c0.y * tuple.Item1.c0.x + tuple.Item3.c1.y * tuple.Item1.c0.y + tuple.Item3.c2.y * tuple.Item1.c0.z) * tuple.Item2.c1.x + (tuple.Item3.c0.y * tuple.Item1.c1.x + tuple.Item3.c1.y * tuple.Item1.c1.y + tuple.Item3.c2.y * tuple.Item1.c1.z) * tuple.Item2.c1.y);
				float num6 = tuple.Item2.c1.z * (tuple.Item3.c0.z * tuple.Item1.c2.x + tuple.Item3.c1.z * tuple.Item1.c2.y + tuple.Item1.c2.z * tuple.Item3.c2.z) + (tuple.Item2.c1.x * (tuple.Item3.c0.z * tuple.Item1.c0.x + tuple.Item3.c1.z * tuple.Item1.c0.y + tuple.Item1.c0.z * tuple.Item3.c2.z) + tuple.Item2.c1.y * (tuple.Item3.c0.z * tuple.Item1.c1.x + tuple.Item3.c1.z * tuple.Item1.c1.y + tuple.Item1.c1.z * tuple.Item3.c2.z));
				float num7 = (tuple.Item1.c2.x * tuple.Item3.c0.x + tuple.Item1.c2.y * tuple.Item3.c1.x + tuple.Item3.c2.x * tuple.Item1.c2.z) * tuple.Item2.c2.z;
				float num8 = (tuple.Item3.c0.x * tuple.Item1.c0.x + tuple.Item3.c1.x * tuple.Item1.c0.y + tuple.Item3.c2.x * tuple.Item1.c0.z) * tuple.Item2.c2.x + (tuple.Item3.c0.x * tuple.Item1.c1.x + tuple.Item3.c1.x * tuple.Item1.c1.y + tuple.Item3.c2.x * tuple.Item1.c1.z) * tuple.Item2.c2.y;
				float num9 = (tuple.Item1.c2.y * tuple.Item3.c1.y + tuple.Item1.c2.x * tuple.Item3.c0.y + tuple.Item3.c2.y * tuple.Item1.c2.z) * tuple.Item2.c2.z;
				float num10 = (tuple.Item3.c0.y * tuple.Item1.c0.x + tuple.Item3.c1.y * tuple.Item1.c0.y + tuple.Item3.c2.y * tuple.Item1.c0.z) * tuple.Item2.c2.x + (tuple.Item3.c0.y * tuple.Item1.c1.x + tuple.Item3.c1.y * tuple.Item1.c1.y + tuple.Item3.c2.y * tuple.Item1.c1.z) * tuple.Item2.c2.y;
				float num11 = tuple.Item2.c2.z * (tuple.Item3.c0.z * tuple.Item1.c2.x + tuple.Item3.c1.z * tuple.Item1.c2.y + tuple.Item1.c2.z * tuple.Item3.c2.z);
				num12 = tuple.Item2.c2.x * (tuple.Item3.c0.z * tuple.Item1.c0.x + tuple.Item3.c1.z * tuple.Item1.c0.y + tuple.Item1.c0.z * tuple.Item3.c2.z) + tuple.Item2.c2.y * (tuple.Item3.c0.z * tuple.Item1.c1.x + tuple.Item3.c1.z * tuple.Item1.c1.y + tuple.Item1.c1.z * tuple.Item3.c2.z);
				num13 = num11;
				num14 = num10;
				num15 = num9;
				num16 = num8;
				num17 = num7;
				z = num6;
				y = num5;
				x = num4;
				z2 = num3;
				y2 = num2;
				x2 = num;
			}
			else
			{
				float num18 = (tuple.Item1.c0.x * tuple.Item2.c0.x + tuple.Item1.c1.x * tuple.Item2.c0.y + tuple.Item1.c2.x * tuple.Item2.c0.z) * tuple.Item3.c0.x + (tuple.Item1.c0.x * tuple.Item2.c1.x + tuple.Item1.c1.x * tuple.Item2.c1.y + tuple.Item1.c2.x * tuple.Item2.c1.z) * tuple.Item3.c0.y + (tuple.Item1.c0.x * tuple.Item2.c2.x + tuple.Item1.c1.x * tuple.Item2.c2.y + tuple.Item1.c2.x * tuple.Item2.c2.z) * tuple.Item3.c0.z;
				float num19 = (tuple.Item1.c0.y * tuple.Item2.c0.x + tuple.Item1.c1.y * tuple.Item2.c0.y + tuple.Item1.c2.y * tuple.Item2.c0.z) * tuple.Item3.c0.x + (tuple.Item1.c0.y * tuple.Item2.c1.x + tuple.Item1.c1.y * tuple.Item2.c1.y + tuple.Item1.c2.y * tuple.Item2.c1.z) * tuple.Item3.c0.y + (tuple.Item1.c0.y * tuple.Item2.c2.x + tuple.Item1.c1.y * tuple.Item2.c2.y + tuple.Item1.c2.y * tuple.Item2.c2.z) * tuple.Item3.c0.z;
				float num20 = (tuple.Item1.c0.z * tuple.Item2.c0.x + tuple.Item1.c1.z * tuple.Item2.c0.y + tuple.Item1.c2.z * tuple.Item2.c0.z) * tuple.Item3.c0.x + (tuple.Item1.c0.z * tuple.Item2.c1.x + tuple.Item1.c1.z * tuple.Item2.c1.y + tuple.Item1.c2.z * tuple.Item2.c1.z) * tuple.Item3.c0.y + (tuple.Item1.c0.z * tuple.Item2.c2.x + tuple.Item1.c1.z * tuple.Item2.c2.y + tuple.Item1.c2.z * tuple.Item2.c2.z) * tuple.Item3.c0.z;
				float num21 = (tuple.Item1.c0.x * tuple.Item2.c0.x + tuple.Item1.c1.x * tuple.Item2.c0.y + tuple.Item1.c2.x * tuple.Item2.c0.z) * tuple.Item3.c1.x + (tuple.Item1.c0.x * tuple.Item2.c1.x + tuple.Item1.c1.x * tuple.Item2.c1.y + tuple.Item1.c2.x * tuple.Item2.c1.z) * tuple.Item3.c1.y + (tuple.Item1.c0.x * tuple.Item2.c2.x + tuple.Item1.c1.x * tuple.Item2.c2.y + tuple.Item1.c2.x * tuple.Item2.c2.z) * tuple.Item3.c1.z;
				float num22 = (tuple.Item1.c0.y * tuple.Item2.c0.x + tuple.Item1.c1.y * tuple.Item2.c0.y + tuple.Item1.c2.y * tuple.Item2.c0.z) * tuple.Item3.c1.x + (tuple.Item1.c0.y * tuple.Item2.c1.x + tuple.Item1.c1.y * tuple.Item2.c1.y + tuple.Item1.c2.y * tuple.Item2.c1.z) * tuple.Item3.c1.y + (tuple.Item1.c0.y * tuple.Item2.c2.x + tuple.Item1.c1.y * tuple.Item2.c2.y + tuple.Item1.c2.y * tuple.Item2.c2.z) * tuple.Item3.c1.z;
				float num23 = (tuple.Item1.c0.z * tuple.Item2.c0.x + tuple.Item1.c1.z * tuple.Item2.c0.y + tuple.Item1.c2.z * tuple.Item2.c0.z) * tuple.Item3.c1.x + (tuple.Item1.c0.z * tuple.Item2.c1.x + tuple.Item1.c1.z * tuple.Item2.c1.y + tuple.Item1.c2.z * tuple.Item2.c1.z) * tuple.Item3.c1.y + (tuple.Item1.c0.z * tuple.Item2.c2.x + tuple.Item1.c1.z * tuple.Item2.c2.y + tuple.Item1.c2.z * tuple.Item2.c2.z) * tuple.Item3.c1.z;
				float num24 = (tuple.Item1.c0.x * tuple.Item2.c0.x + tuple.Item1.c1.x * tuple.Item2.c0.y + tuple.Item1.c2.x * tuple.Item2.c0.z) * tuple.Item3.c2.x + (tuple.Item1.c0.x * tuple.Item2.c1.x + tuple.Item1.c1.x * tuple.Item2.c1.y + tuple.Item1.c2.x * tuple.Item2.c1.z) * tuple.Item3.c2.y;
				float num25 = (tuple.Item1.c0.x * tuple.Item2.c2.x + tuple.Item1.c1.x * tuple.Item2.c2.y + tuple.Item1.c2.x * tuple.Item2.c2.z) * tuple.Item3.c2.z;
				float num26 = (tuple.Item1.c0.y * tuple.Item2.c0.x + tuple.Item1.c1.y * tuple.Item2.c0.y + tuple.Item1.c2.y * tuple.Item2.c0.z) * tuple.Item3.c2.x + (tuple.Item1.c0.y * tuple.Item2.c1.x + tuple.Item1.c1.y * tuple.Item2.c1.y + tuple.Item1.c2.y * tuple.Item2.c1.z) * tuple.Item3.c2.y;
				float num27 = (tuple.Item1.c0.y * tuple.Item2.c2.x + tuple.Item1.c1.y * tuple.Item2.c2.y + tuple.Item1.c2.y * tuple.Item2.c2.z) * tuple.Item3.c2.z;
				float num28 = (tuple.Item1.c0.z * tuple.Item2.c0.x + tuple.Item1.c1.z * tuple.Item2.c0.y + tuple.Item1.c2.z * tuple.Item2.c0.z) * tuple.Item3.c2.x + (tuple.Item1.c0.z * tuple.Item2.c1.x + tuple.Item1.c1.z * tuple.Item2.c1.y + tuple.Item1.c2.z * tuple.Item2.c1.z) * tuple.Item3.c2.y;
				num12 = (tuple.Item1.c0.z * tuple.Item2.c2.x + tuple.Item1.c1.z * tuple.Item2.c2.y + tuple.Item1.c2.z * tuple.Item2.c2.z) * tuple.Item3.c2.z;
				num13 = num28;
				num14 = num27;
				num15 = num26;
				num16 = num25;
				num17 = num24;
				z = num23;
				y = num22;
				x = num21;
				z2 = num20;
				y2 = num19;
				x2 = num18;
			}
			return RotationMatrixToEuler(new global::Unity.Mathematics.float3x3
			{
				c0 = 
				{
					x = x2,
					y = y2,
					z = z2
				},
				c1 = 
				{
					x = x,
					y = y,
					z = z
				},
				c2 = 
				{
					x = num17 + num16,
					y = num15 + num14,
					z = num13 + num12
				}
			});
		}

		private global::UnityEngine.Quaternion ConvertEulerToQuaternion(global::Unity.Mathematics.float3 euler, global::Unity.Mathematics.math.RotationOrder rotationOrder)
		{
			(global::Unity.Mathematics.float3x3, global::Unity.Mathematics.float3x3, global::Unity.Mathematics.float3x3) tuple = EulerToRotationMatrix(euler);
			float num12;
			float num13;
			float num14;
			float num15;
			float num16;
			float num17;
			float z;
			float y;
			float x;
			float z2;
			float y2;
			float x2;
			if (!(rotationOrder > global::Unity.Mathematics.math.RotationOrder.ZYX))
			{
				float num52;
				float num53;
				float num54;
				float num55;
				float num56;
				float num57;
				float num58;
				float num59;
				float num60;
				float num61;
				float num62;
				float num41;
				float num42;
				float num43;
				float num44;
				float num45;
				float num46;
				float num47;
				float num48;
				float num49;
				float num50;
				float num51;
				float num30;
				float num31;
				float num32;
				float num33;
				float num34;
				float num35;
				float num36;
				float num37;
				float num38;
				float num39;
				float num40;
				float num18;
				float num19;
				float num20;
				float num21;
				float num22;
				float num23;
				float num24;
				float num25;
				float num26;
				float num27;
				float num28;
				float num29;
				switch (rotationOrder)
				{
				case global::Unity.Mathematics.math.RotationOrder.ZYX:
					break;
				case global::Unity.Mathematics.math.RotationOrder.YZX:
					num52 = (tuple.Item2.c0.x * tuple.Item3.c0.x + tuple.Item2.c1.x * tuple.Item3.c0.y + tuple.Item2.c2.x * tuple.Item3.c0.z) * tuple.Item1.c0.x + (tuple.Item2.c0.x * tuple.Item3.c1.x + tuple.Item2.c1.x * tuple.Item3.c1.y + tuple.Item2.c2.x * tuple.Item3.c1.z) * tuple.Item1.c0.y + (tuple.Item2.c0.x * tuple.Item3.c2.x + tuple.Item2.c1.x * tuple.Item3.c2.y + tuple.Item2.c2.x * tuple.Item3.c2.z) * tuple.Item1.c0.z;
					num53 = (tuple.Item2.c0.y * tuple.Item3.c0.x + tuple.Item2.c1.y * tuple.Item3.c0.y + tuple.Item2.c2.y * tuple.Item3.c0.z) * tuple.Item1.c0.x + (tuple.Item2.c0.y * tuple.Item3.c1.x + tuple.Item2.c1.y * tuple.Item3.c1.y + tuple.Item2.c2.y * tuple.Item3.c1.z) * tuple.Item1.c0.y + (tuple.Item2.c0.y * tuple.Item3.c2.x + tuple.Item2.c1.y * tuple.Item3.c2.y + tuple.Item2.c2.y * tuple.Item3.c2.z) * tuple.Item1.c0.z;
					num54 = (tuple.Item2.c0.z * tuple.Item3.c0.x + tuple.Item2.c1.z * tuple.Item3.c0.y + tuple.Item2.c2.z * tuple.Item3.c0.z) * tuple.Item1.c0.x + (tuple.Item2.c0.z * tuple.Item3.c1.x + tuple.Item2.c1.z * tuple.Item3.c1.y + tuple.Item2.c2.z * tuple.Item3.c1.z) * tuple.Item1.c0.y + tuple.Item1.c0.z * (tuple.Item2.c0.z * tuple.Item3.c2.x + tuple.Item2.c1.z * tuple.Item3.c2.y + tuple.Item2.c2.z * tuple.Item3.c2.z);
					num55 = (tuple.Item2.c0.x * tuple.Item3.c0.x + tuple.Item2.c1.x * tuple.Item3.c0.y + tuple.Item2.c2.x * tuple.Item3.c0.z) * tuple.Item1.c1.x + (tuple.Item2.c0.x * tuple.Item3.c1.x + tuple.Item2.c1.x * tuple.Item3.c1.y + tuple.Item2.c2.x * tuple.Item3.c1.z) * tuple.Item1.c1.y + (tuple.Item2.c0.x * tuple.Item3.c2.x + tuple.Item2.c1.x * tuple.Item3.c2.y + tuple.Item2.c2.x * tuple.Item3.c2.z) * tuple.Item1.c1.z;
					num56 = (tuple.Item2.c0.y * tuple.Item3.c0.x + tuple.Item2.c1.y * tuple.Item3.c0.y + tuple.Item2.c2.y * tuple.Item3.c0.z) * tuple.Item1.c1.x + (tuple.Item2.c0.y * tuple.Item3.c1.x + tuple.Item2.c1.y * tuple.Item3.c1.y + tuple.Item2.c2.y * tuple.Item3.c1.z) * tuple.Item1.c1.y + (tuple.Item2.c0.y * tuple.Item3.c2.x + tuple.Item2.c1.y * tuple.Item3.c2.y + tuple.Item2.c2.y * tuple.Item3.c2.z) * tuple.Item1.c1.z;
					num57 = (tuple.Item2.c0.z * tuple.Item3.c0.x + tuple.Item2.c1.z * tuple.Item3.c0.y + tuple.Item2.c2.z * tuple.Item3.c0.z) * tuple.Item1.c1.x + (tuple.Item2.c0.z * tuple.Item3.c1.x + tuple.Item2.c1.z * tuple.Item3.c1.y + tuple.Item2.c2.z * tuple.Item3.c1.z) * tuple.Item1.c1.y + tuple.Item1.c1.z * (tuple.Item2.c0.z * tuple.Item3.c2.x + tuple.Item2.c1.z * tuple.Item3.c2.y + tuple.Item2.c2.z * tuple.Item3.c2.z);
					num58 = (tuple.Item2.c0.x * tuple.Item3.c0.x + tuple.Item2.c1.x * tuple.Item3.c0.y + tuple.Item2.c2.x * tuple.Item3.c0.z) * tuple.Item1.c2.x + (tuple.Item2.c0.x * tuple.Item3.c1.x + tuple.Item2.c1.x * tuple.Item3.c1.y + tuple.Item2.c2.x * tuple.Item3.c1.z) * tuple.Item1.c2.y;
					num59 = (tuple.Item2.c0.x * tuple.Item3.c2.x + tuple.Item2.c1.x * tuple.Item3.c2.y + tuple.Item2.c2.x * tuple.Item3.c2.z) * tuple.Item1.c2.z;
					num60 = (tuple.Item2.c0.y * tuple.Item3.c0.x + tuple.Item2.c1.y * tuple.Item3.c0.y + tuple.Item2.c2.y * tuple.Item3.c0.z) * tuple.Item1.c2.x + (tuple.Item2.c0.y * tuple.Item3.c1.x + tuple.Item2.c1.y * tuple.Item3.c1.y + tuple.Item2.c2.y * tuple.Item3.c1.z) * tuple.Item1.c2.y;
					num61 = (tuple.Item2.c0.y * tuple.Item3.c2.x + tuple.Item2.c1.y * tuple.Item3.c2.y + tuple.Item2.c2.y * tuple.Item3.c2.z) * tuple.Item1.c2.z;
					num62 = (tuple.Item2.c0.z * tuple.Item3.c0.x + tuple.Item2.c1.z * tuple.Item3.c0.y + tuple.Item2.c2.z * tuple.Item3.c0.z) * tuple.Item1.c2.x + (tuple.Item2.c0.z * tuple.Item3.c1.x + tuple.Item2.c1.z * tuple.Item3.c1.y + tuple.Item2.c2.z * tuple.Item3.c1.z) * tuple.Item1.c2.y;
					num12 = tuple.Item1.c2.z * (tuple.Item2.c0.z * tuple.Item3.c2.x + tuple.Item2.c1.z * tuple.Item3.c2.y + tuple.Item2.c2.z * tuple.Item3.c2.z);
					num13 = num62;
					num14 = num61;
					num15 = num60;
					num16 = num59;
					num17 = num58;
					z = num57;
					y = num56;
					x = num55;
					z2 = num54;
					y2 = num53;
					x2 = num52;
					goto IL_5e51;
				case global::Unity.Mathematics.math.RotationOrder.YXZ:
					num41 = (tuple.Item2.c0.x * tuple.Item1.c0.x + tuple.Item2.c1.x * tuple.Item1.c0.y + tuple.Item2.c2.x * tuple.Item1.c0.z) * tuple.Item3.c0.x + (tuple.Item2.c0.x * tuple.Item1.c1.x + tuple.Item2.c1.x * tuple.Item1.c1.y + tuple.Item2.c2.x * tuple.Item1.c1.z) * tuple.Item3.c0.y + (tuple.Item2.c0.x * tuple.Item1.c2.x + tuple.Item2.c1.x * tuple.Item1.c2.y + tuple.Item2.c2.x * tuple.Item1.c2.z) * tuple.Item3.c0.z;
					num42 = (tuple.Item2.c0.y * tuple.Item1.c0.x + tuple.Item2.c1.y * tuple.Item1.c0.y + tuple.Item2.c2.y * tuple.Item1.c0.z) * tuple.Item3.c0.x + (tuple.Item2.c0.y * tuple.Item1.c1.x + tuple.Item2.c1.y * tuple.Item1.c1.y + tuple.Item2.c2.y * tuple.Item1.c1.z) * tuple.Item3.c0.y + (tuple.Item2.c0.y * tuple.Item1.c2.x + tuple.Item2.c1.y * tuple.Item1.c2.y + tuple.Item2.c2.y * tuple.Item1.c2.z) * tuple.Item3.c0.z;
					num43 = (tuple.Item2.c0.z * tuple.Item1.c0.x + tuple.Item2.c1.z * tuple.Item1.c0.y + tuple.Item1.c0.z * tuple.Item2.c2.z) * tuple.Item3.c0.x + (tuple.Item2.c0.z * tuple.Item1.c1.x + tuple.Item2.c1.z * tuple.Item1.c1.y + tuple.Item1.c1.z * tuple.Item2.c2.z) * tuple.Item3.c0.y + (tuple.Item2.c0.z * tuple.Item1.c2.x + tuple.Item2.c1.z * tuple.Item1.c2.y + tuple.Item1.c2.z * tuple.Item2.c2.z) * tuple.Item3.c0.z;
					num44 = (tuple.Item2.c0.x * tuple.Item1.c0.x + tuple.Item2.c1.x * tuple.Item1.c0.y + tuple.Item2.c2.x * tuple.Item1.c0.z) * tuple.Item3.c1.x + (tuple.Item2.c0.x * tuple.Item1.c1.x + tuple.Item2.c1.x * tuple.Item1.c1.y + tuple.Item2.c2.x * tuple.Item1.c1.z) * tuple.Item3.c1.y + (tuple.Item2.c0.x * tuple.Item1.c2.x + tuple.Item2.c1.x * tuple.Item1.c2.y + tuple.Item2.c2.x * tuple.Item1.c2.z) * tuple.Item3.c1.z;
					num45 = (tuple.Item2.c0.y * tuple.Item1.c0.x + tuple.Item2.c1.y * tuple.Item1.c0.y + tuple.Item2.c2.y * tuple.Item1.c0.z) * tuple.Item3.c1.x + (tuple.Item2.c0.y * tuple.Item1.c1.x + tuple.Item2.c1.y * tuple.Item1.c1.y + tuple.Item2.c2.y * tuple.Item1.c1.z) * tuple.Item3.c1.y + (tuple.Item2.c0.y * tuple.Item1.c2.x + tuple.Item2.c1.y * tuple.Item1.c2.y + tuple.Item2.c2.y * tuple.Item1.c2.z) * tuple.Item3.c1.z;
					num46 = (tuple.Item2.c0.z * tuple.Item1.c0.x + tuple.Item2.c1.z * tuple.Item1.c0.y + tuple.Item1.c0.z * tuple.Item2.c2.z) * tuple.Item3.c1.x + (tuple.Item2.c0.z * tuple.Item1.c1.x + tuple.Item2.c1.z * tuple.Item1.c1.y + tuple.Item1.c1.z * tuple.Item2.c2.z) * tuple.Item3.c1.y + (tuple.Item2.c0.z * tuple.Item1.c2.x + tuple.Item2.c1.z * tuple.Item1.c2.y + tuple.Item1.c2.z * tuple.Item2.c2.z) * tuple.Item3.c1.z;
					num47 = (tuple.Item2.c0.x * tuple.Item1.c0.x + tuple.Item2.c1.x * tuple.Item1.c0.y + tuple.Item2.c2.x * tuple.Item1.c0.z) * tuple.Item3.c2.x + (tuple.Item2.c0.x * tuple.Item1.c1.x + tuple.Item2.c1.x * tuple.Item1.c1.y + tuple.Item2.c2.x * tuple.Item1.c1.z) * tuple.Item3.c2.y;
					num48 = (tuple.Item2.c0.x * tuple.Item1.c2.x + tuple.Item2.c1.x * tuple.Item1.c2.y + tuple.Item2.c2.x * tuple.Item1.c2.z) * tuple.Item3.c2.z;
					num49 = (tuple.Item2.c0.y * tuple.Item1.c0.x + tuple.Item2.c1.y * tuple.Item1.c0.y + tuple.Item2.c2.y * tuple.Item1.c0.z) * tuple.Item3.c2.x + (tuple.Item2.c0.y * tuple.Item1.c1.x + tuple.Item2.c1.y * tuple.Item1.c1.y + tuple.Item2.c2.y * tuple.Item1.c1.z) * tuple.Item3.c2.y;
					num50 = (tuple.Item2.c0.y * tuple.Item1.c2.x + tuple.Item2.c1.y * tuple.Item1.c2.y + tuple.Item2.c2.y * tuple.Item1.c2.z) * tuple.Item3.c2.z;
					num51 = (tuple.Item2.c0.z * tuple.Item1.c0.x + tuple.Item2.c1.z * tuple.Item1.c0.y + tuple.Item1.c0.z * tuple.Item2.c2.z) * tuple.Item3.c2.x + (tuple.Item2.c0.z * tuple.Item1.c1.x + tuple.Item2.c1.z * tuple.Item1.c1.y + tuple.Item1.c1.z * tuple.Item2.c2.z) * tuple.Item3.c2.y;
					num29 = tuple.Item2.c0.z * tuple.Item1.c2.x + tuple.Item2.c1.z * tuple.Item1.c2.y + tuple.Item1.c2.z * tuple.Item2.c2.z;
					num13 = num51;
					num14 = num50;
					num15 = num49;
					num16 = num48;
					num17 = num47;
					z = num46;
					y = num45;
					x = num44;
					z2 = num43;
					y2 = num42;
					x2 = num41;
					num12 = num29 * tuple.Item3.c2.z;
					goto IL_5e51;
				case global::Unity.Mathematics.math.RotationOrder.XZY:
					num30 = (tuple.Item1.c0.x * tuple.Item3.c0.x + tuple.Item1.c1.x * tuple.Item3.c0.y + tuple.Item1.c2.x * tuple.Item3.c0.z) * tuple.Item2.c0.x + (tuple.Item1.c0.x * tuple.Item3.c1.x + tuple.Item1.c1.x * tuple.Item3.c1.y + tuple.Item1.c2.x * tuple.Item3.c1.z) * tuple.Item2.c0.y + (tuple.Item1.c0.x * tuple.Item3.c2.x + tuple.Item1.c1.x * tuple.Item3.c2.y + tuple.Item1.c2.x * tuple.Item3.c2.z) * tuple.Item2.c0.z;
					num31 = (tuple.Item1.c0.y * tuple.Item3.c0.x + tuple.Item1.c1.y * tuple.Item3.c0.y + tuple.Item1.c2.y * tuple.Item3.c0.z) * tuple.Item2.c0.x + (tuple.Item1.c0.y * tuple.Item3.c1.x + tuple.Item1.c1.y * tuple.Item3.c1.y + tuple.Item1.c2.y * tuple.Item3.c1.z) * tuple.Item2.c0.y + (tuple.Item1.c0.y * tuple.Item3.c2.x + tuple.Item1.c1.y * tuple.Item3.c2.y + tuple.Item1.c2.y * tuple.Item3.c2.z) * tuple.Item2.c0.z;
					num32 = (tuple.Item1.c0.z * tuple.Item3.c0.x + tuple.Item1.c1.z * tuple.Item3.c0.y + tuple.Item1.c2.z * tuple.Item3.c0.z) * tuple.Item2.c0.x + (tuple.Item1.c0.z * tuple.Item3.c1.x + tuple.Item1.c1.z * tuple.Item3.c1.y + tuple.Item1.c2.z * tuple.Item3.c1.z) * tuple.Item2.c0.y + tuple.Item2.c0.z * (tuple.Item1.c0.z * tuple.Item3.c2.x + tuple.Item1.c1.z * tuple.Item3.c2.y + tuple.Item1.c2.z * tuple.Item3.c2.z);
					num33 = (tuple.Item1.c0.x * tuple.Item3.c0.x + tuple.Item1.c1.x * tuple.Item3.c0.y + tuple.Item1.c2.x * tuple.Item3.c0.z) * tuple.Item2.c1.x + (tuple.Item1.c0.x * tuple.Item3.c1.x + tuple.Item1.c1.x * tuple.Item3.c1.y + tuple.Item1.c2.x * tuple.Item3.c1.z) * tuple.Item2.c1.y + (tuple.Item1.c0.x * tuple.Item3.c2.x + tuple.Item1.c1.x * tuple.Item3.c2.y + tuple.Item1.c2.x * tuple.Item3.c2.z) * tuple.Item2.c1.z;
					num34 = (tuple.Item1.c0.y * tuple.Item3.c0.x + tuple.Item1.c1.y * tuple.Item3.c0.y + tuple.Item1.c2.y * tuple.Item3.c0.z) * tuple.Item2.c1.x + (tuple.Item1.c0.y * tuple.Item3.c1.x + tuple.Item1.c1.y * tuple.Item3.c1.y + tuple.Item1.c2.y * tuple.Item3.c1.z) * tuple.Item2.c1.y + (tuple.Item1.c0.y * tuple.Item3.c2.x + tuple.Item1.c1.y * tuple.Item3.c2.y + tuple.Item1.c2.y * tuple.Item3.c2.z) * tuple.Item2.c1.z;
					num35 = (tuple.Item1.c0.z * tuple.Item3.c0.x + tuple.Item1.c1.z * tuple.Item3.c0.y + tuple.Item1.c2.z * tuple.Item3.c0.z) * tuple.Item2.c1.x + (tuple.Item1.c0.z * tuple.Item3.c1.x + tuple.Item1.c1.z * tuple.Item3.c1.y + tuple.Item1.c2.z * tuple.Item3.c1.z) * tuple.Item2.c1.y + tuple.Item2.c1.z * (tuple.Item1.c0.z * tuple.Item3.c2.x + tuple.Item1.c1.z * tuple.Item3.c2.y + tuple.Item1.c2.z * tuple.Item3.c2.z);
					num36 = (tuple.Item1.c0.x * tuple.Item3.c0.x + tuple.Item1.c1.x * tuple.Item3.c0.y + tuple.Item1.c2.x * tuple.Item3.c0.z) * tuple.Item2.c2.x + (tuple.Item1.c0.x * tuple.Item3.c1.x + tuple.Item1.c1.x * tuple.Item3.c1.y + tuple.Item1.c2.x * tuple.Item3.c1.z) * tuple.Item2.c2.y;
					num37 = (tuple.Item1.c0.x * tuple.Item3.c2.x + tuple.Item1.c1.x * tuple.Item3.c2.y + tuple.Item1.c2.x * tuple.Item3.c2.z) * tuple.Item2.c2.z;
					num38 = (tuple.Item1.c0.y * tuple.Item3.c0.x + tuple.Item1.c1.y * tuple.Item3.c0.y + tuple.Item1.c2.y * tuple.Item3.c0.z) * tuple.Item2.c2.x + (tuple.Item1.c0.y * tuple.Item3.c1.x + tuple.Item1.c1.y * tuple.Item3.c1.y + tuple.Item1.c2.y * tuple.Item3.c1.z) * tuple.Item2.c2.y;
					num39 = (tuple.Item1.c0.y * tuple.Item3.c2.x + tuple.Item1.c1.y * tuple.Item3.c2.y + tuple.Item1.c2.y * tuple.Item3.c2.z) * tuple.Item2.c2.z;
					num40 = (tuple.Item1.c0.z * tuple.Item3.c0.x + tuple.Item1.c1.z * tuple.Item3.c0.y + tuple.Item1.c2.z * tuple.Item3.c0.z) * tuple.Item2.c2.x + (tuple.Item1.c0.z * tuple.Item3.c1.x + tuple.Item1.c1.z * tuple.Item3.c1.y + tuple.Item1.c2.z * tuple.Item3.c1.z) * tuple.Item2.c2.y;
					num12 = tuple.Item2.c2.z * (tuple.Item1.c0.z * tuple.Item3.c2.x + tuple.Item1.c1.z * tuple.Item3.c2.y + tuple.Item1.c2.z * tuple.Item3.c2.z);
					num13 = num40;
					num14 = num39;
					num15 = num38;
					num16 = num37;
					num17 = num36;
					z = num35;
					y = num34;
					x = num33;
					z2 = num32;
					y2 = num31;
					x2 = num30;
					goto IL_5e51;
				default:
					num18 = (tuple.Item1.c0.x * tuple.Item2.c0.x + tuple.Item1.c1.x * tuple.Item2.c0.y + tuple.Item1.c2.x * tuple.Item2.c0.z) * tuple.Item3.c0.x + (tuple.Item1.c0.x * tuple.Item2.c1.x + tuple.Item1.c1.x * tuple.Item2.c1.y + tuple.Item1.c2.x * tuple.Item2.c1.z) * tuple.Item3.c0.y + (tuple.Item1.c0.x * tuple.Item2.c2.x + tuple.Item1.c1.x * tuple.Item2.c2.y + tuple.Item1.c2.x * tuple.Item2.c2.z) * tuple.Item3.c0.z;
					num19 = (tuple.Item1.c0.y * tuple.Item2.c0.x + tuple.Item1.c1.y * tuple.Item2.c0.y + tuple.Item1.c2.y * tuple.Item2.c0.z) * tuple.Item3.c0.x + (tuple.Item1.c0.y * tuple.Item2.c1.x + tuple.Item1.c1.y * tuple.Item2.c1.y + tuple.Item1.c2.y * tuple.Item2.c1.z) * tuple.Item3.c0.y + (tuple.Item1.c0.y * tuple.Item2.c2.x + tuple.Item1.c1.y * tuple.Item2.c2.y + tuple.Item1.c2.y * tuple.Item2.c2.z) * tuple.Item3.c0.z;
					num20 = (tuple.Item1.c0.z * tuple.Item2.c0.x + tuple.Item1.c1.z * tuple.Item2.c0.y + tuple.Item1.c2.z * tuple.Item2.c0.z) * tuple.Item3.c0.x + (tuple.Item1.c0.z * tuple.Item2.c1.x + tuple.Item1.c1.z * tuple.Item2.c1.y + tuple.Item1.c2.z * tuple.Item2.c1.z) * tuple.Item3.c0.y + (tuple.Item1.c0.z * tuple.Item2.c2.x + tuple.Item1.c1.z * tuple.Item2.c2.y + tuple.Item1.c2.z * tuple.Item2.c2.z) * tuple.Item3.c0.z;
					num21 = (tuple.Item1.c0.x * tuple.Item2.c0.x + tuple.Item1.c1.x * tuple.Item2.c0.y + tuple.Item1.c2.x * tuple.Item2.c0.z) * tuple.Item3.c1.x + (tuple.Item1.c0.x * tuple.Item2.c1.x + tuple.Item1.c1.x * tuple.Item2.c1.y + tuple.Item1.c2.x * tuple.Item2.c1.z) * tuple.Item3.c1.y + (tuple.Item1.c0.x * tuple.Item2.c2.x + tuple.Item1.c1.x * tuple.Item2.c2.y + tuple.Item1.c2.x * tuple.Item2.c2.z) * tuple.Item3.c1.z;
					num22 = (tuple.Item1.c0.y * tuple.Item2.c0.x + tuple.Item1.c1.y * tuple.Item2.c0.y + tuple.Item1.c2.y * tuple.Item2.c0.z) * tuple.Item3.c1.x + (tuple.Item1.c0.y * tuple.Item2.c1.x + tuple.Item1.c1.y * tuple.Item2.c1.y + tuple.Item1.c2.y * tuple.Item2.c1.z) * tuple.Item3.c1.y + (tuple.Item1.c0.y * tuple.Item2.c2.x + tuple.Item1.c1.y * tuple.Item2.c2.y + tuple.Item1.c2.y * tuple.Item2.c2.z) * tuple.Item3.c1.z;
					num23 = (tuple.Item1.c0.z * tuple.Item2.c0.x + tuple.Item1.c1.z * tuple.Item2.c0.y + tuple.Item1.c2.z * tuple.Item2.c0.z) * tuple.Item3.c1.x + (tuple.Item1.c0.z * tuple.Item2.c1.x + tuple.Item1.c1.z * tuple.Item2.c1.y + tuple.Item1.c2.z * tuple.Item2.c1.z) * tuple.Item3.c1.y + (tuple.Item1.c0.z * tuple.Item2.c2.x + tuple.Item1.c1.z * tuple.Item2.c2.y + tuple.Item1.c2.z * tuple.Item2.c2.z) * tuple.Item3.c1.z;
					num24 = (tuple.Item1.c0.x * tuple.Item2.c0.x + tuple.Item1.c1.x * tuple.Item2.c0.y + tuple.Item1.c2.x * tuple.Item2.c0.z) * tuple.Item3.c2.x + (tuple.Item1.c0.x * tuple.Item2.c1.x + tuple.Item1.c1.x * tuple.Item2.c1.y + tuple.Item1.c2.x * tuple.Item2.c1.z) * tuple.Item3.c2.y;
					num25 = (tuple.Item1.c0.x * tuple.Item2.c2.x + tuple.Item1.c1.x * tuple.Item2.c2.y + tuple.Item1.c2.x * tuple.Item2.c2.z) * tuple.Item3.c2.z;
					num26 = (tuple.Item1.c0.y * tuple.Item2.c0.x + tuple.Item1.c1.y * tuple.Item2.c0.y + tuple.Item1.c2.y * tuple.Item2.c0.z) * tuple.Item3.c2.x + (tuple.Item1.c0.y * tuple.Item2.c1.x + tuple.Item1.c1.y * tuple.Item2.c1.y + tuple.Item1.c2.y * tuple.Item2.c1.z) * tuple.Item3.c2.y;
					num27 = (tuple.Item1.c0.y * tuple.Item2.c2.x + tuple.Item1.c1.y * tuple.Item2.c2.y + tuple.Item1.c2.y * tuple.Item2.c2.z) * tuple.Item3.c2.z;
					num28 = (tuple.Item1.c0.z * tuple.Item2.c0.x + tuple.Item1.c1.z * tuple.Item2.c0.y + tuple.Item1.c2.z * tuple.Item2.c0.z) * tuple.Item3.c2.x + (tuple.Item1.c0.z * tuple.Item2.c1.x + tuple.Item1.c1.z * tuple.Item2.c1.y + tuple.Item1.c2.z * tuple.Item2.c1.z) * tuple.Item3.c2.y;
					num29 = tuple.Item1.c0.z * tuple.Item2.c2.x + tuple.Item1.c1.z * tuple.Item2.c2.y + tuple.Item1.c2.z * tuple.Item2.c2.z;
					num13 = num28;
					num14 = num27;
					num15 = num26;
					num16 = num25;
					num17 = num24;
					z = num23;
					y = num22;
					x = num21;
					z2 = num20;
					y2 = num19;
					x2 = num18;
					num12 = num29 * tuple.Item3.c2.z;
					goto IL_5e51;
				case global::Unity.Mathematics.math.RotationOrder.ZXY:
					goto IL_4eb2;
				}
				float num = (tuple.Item3.c0.x * tuple.Item2.c2.x + tuple.Item3.c1.x * tuple.Item2.c2.y + tuple.Item3.c2.x * tuple.Item2.c2.z) * tuple.Item1.c0.z + ((tuple.Item3.c0.x * tuple.Item2.c0.x + tuple.Item3.c1.x * tuple.Item2.c0.y + tuple.Item3.c2.x * tuple.Item2.c0.z) * tuple.Item1.c0.x + (tuple.Item3.c0.x * tuple.Item2.c1.x + tuple.Item3.c1.x * tuple.Item2.c1.y + tuple.Item3.c2.x * tuple.Item2.c1.z) * tuple.Item1.c0.y);
				float num2 = (tuple.Item3.c0.y * tuple.Item2.c2.x + tuple.Item3.c1.y * tuple.Item2.c2.y + tuple.Item3.c2.y * tuple.Item2.c2.z) * tuple.Item1.c0.z + ((tuple.Item3.c0.y * tuple.Item2.c0.x + tuple.Item3.c1.y * tuple.Item2.c0.y + tuple.Item3.c2.y * tuple.Item2.c0.z) * tuple.Item1.c0.x + (tuple.Item3.c0.y * tuple.Item2.c1.x + tuple.Item3.c1.y * tuple.Item2.c1.y + tuple.Item3.c2.y * tuple.Item2.c1.z) * tuple.Item1.c0.y);
				float num3 = tuple.Item1.c0.z * (tuple.Item3.c0.z * tuple.Item2.c2.x + tuple.Item3.c1.z * tuple.Item2.c2.y + tuple.Item2.c2.z * tuple.Item3.c2.z) + ((tuple.Item3.c0.z * tuple.Item2.c0.x + tuple.Item3.c1.z * tuple.Item2.c0.y + tuple.Item2.c0.z * tuple.Item3.c2.z) * tuple.Item1.c0.x + (tuple.Item3.c0.z * tuple.Item2.c1.x + tuple.Item3.c1.z * tuple.Item2.c1.y + tuple.Item2.c1.z * tuple.Item3.c2.z) * tuple.Item1.c0.y);
				float num4 = (tuple.Item3.c0.x * tuple.Item2.c2.x + tuple.Item3.c1.x * tuple.Item2.c2.y + tuple.Item3.c2.x * tuple.Item2.c2.z) * tuple.Item1.c1.z + ((tuple.Item3.c0.x * tuple.Item2.c0.x + tuple.Item3.c1.x * tuple.Item2.c0.y + tuple.Item3.c2.x * tuple.Item2.c0.z) * tuple.Item1.c1.x + (tuple.Item3.c0.x * tuple.Item2.c1.x + tuple.Item3.c1.x * tuple.Item2.c1.y + tuple.Item3.c2.x * tuple.Item2.c1.z) * tuple.Item1.c1.y);
				float num5 = (tuple.Item3.c0.y * tuple.Item2.c2.x + tuple.Item3.c1.y * tuple.Item2.c2.y + tuple.Item3.c2.y * tuple.Item2.c2.z) * tuple.Item1.c1.z + ((tuple.Item3.c0.y * tuple.Item2.c0.x + tuple.Item3.c1.y * tuple.Item2.c0.y + tuple.Item3.c2.y * tuple.Item2.c0.z) * tuple.Item1.c1.x + (tuple.Item3.c0.y * tuple.Item2.c1.x + tuple.Item3.c1.y * tuple.Item2.c1.y + tuple.Item3.c2.y * tuple.Item2.c1.z) * tuple.Item1.c1.y);
				float num6 = tuple.Item1.c1.z * (tuple.Item3.c0.z * tuple.Item2.c2.x + tuple.Item3.c1.z * tuple.Item2.c2.y + tuple.Item2.c2.z * tuple.Item3.c2.z) + ((tuple.Item3.c0.z * tuple.Item2.c0.x + tuple.Item3.c1.z * tuple.Item2.c0.y + tuple.Item2.c0.z * tuple.Item3.c2.z) * tuple.Item1.c1.x + (tuple.Item3.c0.z * tuple.Item2.c1.x + tuple.Item3.c1.z * tuple.Item2.c1.y + tuple.Item2.c1.z * tuple.Item3.c2.z) * tuple.Item1.c1.y);
				float num7 = (tuple.Item3.c0.x * tuple.Item2.c2.x + tuple.Item3.c1.x * tuple.Item2.c2.y + tuple.Item3.c2.x * tuple.Item2.c2.z) * tuple.Item1.c2.z;
				float num8 = (tuple.Item3.c0.x * tuple.Item2.c0.x + tuple.Item3.c1.x * tuple.Item2.c0.y + tuple.Item3.c2.x * tuple.Item2.c0.z) * tuple.Item1.c2.x + (tuple.Item3.c0.x * tuple.Item2.c1.x + tuple.Item3.c1.x * tuple.Item2.c1.y + tuple.Item3.c2.x * tuple.Item2.c1.z) * tuple.Item1.c2.y;
				float num9 = (tuple.Item3.c0.y * tuple.Item2.c2.x + tuple.Item3.c1.y * tuple.Item2.c2.y + tuple.Item3.c2.y * tuple.Item2.c2.z) * tuple.Item1.c2.z;
				float num10 = (tuple.Item3.c0.y * tuple.Item2.c0.x + tuple.Item3.c1.y * tuple.Item2.c0.y + tuple.Item3.c2.y * tuple.Item2.c0.z) * tuple.Item1.c2.x + (tuple.Item3.c0.y * tuple.Item2.c1.x + tuple.Item3.c1.y * tuple.Item2.c1.y + tuple.Item3.c2.y * tuple.Item2.c1.z) * tuple.Item1.c2.y;
				float num11 = tuple.Item1.c2.z * (tuple.Item3.c0.z * tuple.Item2.c2.x + tuple.Item3.c1.z * tuple.Item2.c2.y + tuple.Item2.c2.z * tuple.Item3.c2.z);
				num12 = (tuple.Item3.c0.z * tuple.Item2.c0.x + tuple.Item3.c1.z * tuple.Item2.c0.y + tuple.Item2.c0.z * tuple.Item3.c2.z) * tuple.Item1.c2.x + (tuple.Item3.c0.z * tuple.Item2.c1.x + tuple.Item3.c1.z * tuple.Item2.c1.y + tuple.Item2.c1.z * tuple.Item3.c2.z) * tuple.Item1.c2.y;
				num13 = num11;
				num14 = num10;
				num15 = num9;
				num16 = num8;
				num17 = num7;
				z = num6;
				y = num5;
				x = num4;
				z2 = num3;
				y2 = num2;
				x2 = num;
				goto IL_5e51;
			}
			IL_4eb2:
			float num63 = (tuple.Item1.c2.x * tuple.Item3.c0.x + tuple.Item1.c2.y * tuple.Item3.c1.x + tuple.Item3.c2.x * tuple.Item1.c2.z) * tuple.Item2.c0.z + ((tuple.Item3.c0.x * tuple.Item1.c0.x + tuple.Item3.c1.x * tuple.Item1.c0.y + tuple.Item3.c2.x * tuple.Item1.c0.z) * tuple.Item2.c0.x + (tuple.Item3.c0.x * tuple.Item1.c1.x + tuple.Item3.c1.x * tuple.Item1.c1.y + tuple.Item3.c2.x * tuple.Item1.c1.z) * tuple.Item2.c0.y);
			float num64 = (tuple.Item1.c2.y * tuple.Item3.c1.y + tuple.Item1.c2.x * tuple.Item3.c0.y + tuple.Item3.c2.y * tuple.Item1.c2.z) * tuple.Item2.c0.z + ((tuple.Item3.c0.y * tuple.Item1.c0.x + tuple.Item3.c1.y * tuple.Item1.c0.y + tuple.Item3.c2.y * tuple.Item1.c0.z) * tuple.Item2.c0.x + (tuple.Item3.c0.y * tuple.Item1.c1.x + tuple.Item3.c1.y * tuple.Item1.c1.y + tuple.Item3.c2.y * tuple.Item1.c1.z) * tuple.Item2.c0.y);
			float num65 = tuple.Item2.c0.z * (tuple.Item3.c0.z * tuple.Item1.c2.x + tuple.Item3.c1.z * tuple.Item1.c2.y + tuple.Item1.c2.z * tuple.Item3.c2.z) + ((tuple.Item3.c0.z * tuple.Item1.c0.x + tuple.Item3.c1.z * tuple.Item1.c0.y + tuple.Item1.c0.z * tuple.Item3.c2.z) * tuple.Item2.c0.x + (tuple.Item3.c0.z * tuple.Item1.c1.x + tuple.Item3.c1.z * tuple.Item1.c1.y + tuple.Item1.c1.z * tuple.Item3.c2.z) * tuple.Item2.c0.y);
			float num66 = (tuple.Item1.c2.x * tuple.Item3.c0.x + tuple.Item1.c2.y * tuple.Item3.c1.x + tuple.Item3.c2.x * tuple.Item1.c2.z) * tuple.Item2.c1.z + ((tuple.Item3.c0.x * tuple.Item1.c0.x + tuple.Item3.c1.x * tuple.Item1.c0.y + tuple.Item3.c2.x * tuple.Item1.c0.z) * tuple.Item2.c1.x + (tuple.Item3.c0.x * tuple.Item1.c1.x + tuple.Item3.c1.x * tuple.Item1.c1.y + tuple.Item3.c2.x * tuple.Item1.c1.z) * tuple.Item2.c1.y);
			float num67 = (tuple.Item1.c2.y * tuple.Item3.c1.y + tuple.Item1.c2.x * tuple.Item3.c0.y + tuple.Item3.c2.y * tuple.Item1.c2.z) * tuple.Item2.c1.z + ((tuple.Item3.c0.y * tuple.Item1.c0.x + tuple.Item3.c1.y * tuple.Item1.c0.y + tuple.Item3.c2.y * tuple.Item1.c0.z) * tuple.Item2.c1.x + (tuple.Item3.c0.y * tuple.Item1.c1.x + tuple.Item3.c1.y * tuple.Item1.c1.y + tuple.Item3.c2.y * tuple.Item1.c1.z) * tuple.Item2.c1.y);
			float num68 = tuple.Item2.c1.z * (tuple.Item3.c0.z * tuple.Item1.c2.x + tuple.Item3.c1.z * tuple.Item1.c2.y + tuple.Item1.c2.z * tuple.Item3.c2.z) + ((tuple.Item3.c0.z * tuple.Item1.c0.x + tuple.Item3.c1.z * tuple.Item1.c0.y + tuple.Item1.c0.z * tuple.Item3.c2.z) * tuple.Item2.c1.x + (tuple.Item3.c0.z * tuple.Item1.c1.x + tuple.Item3.c1.z * tuple.Item1.c1.y + tuple.Item1.c1.z * tuple.Item3.c2.z) * tuple.Item2.c1.y);
			float num69 = (tuple.Item1.c2.x * tuple.Item3.c0.x + tuple.Item1.c2.y * tuple.Item3.c1.x + tuple.Item3.c2.x * tuple.Item1.c2.z) * tuple.Item2.c2.z;
			float num70 = (tuple.Item3.c0.x * tuple.Item1.c0.x + tuple.Item3.c1.x * tuple.Item1.c0.y + tuple.Item3.c2.x * tuple.Item1.c0.z) * tuple.Item2.c2.x + (tuple.Item3.c0.x * tuple.Item1.c1.x + tuple.Item3.c1.x * tuple.Item1.c1.y + tuple.Item3.c2.x * tuple.Item1.c1.z) * tuple.Item2.c2.y;
			float num71 = (tuple.Item1.c2.y * tuple.Item3.c1.y + tuple.Item1.c2.x * tuple.Item3.c0.y + tuple.Item3.c2.y * tuple.Item1.c2.z) * tuple.Item2.c2.z;
			float num72 = (tuple.Item3.c0.y * tuple.Item1.c0.x + tuple.Item3.c1.y * tuple.Item1.c0.y + tuple.Item3.c2.y * tuple.Item1.c0.z) * tuple.Item2.c2.x + (tuple.Item3.c0.y * tuple.Item1.c1.x + tuple.Item3.c1.y * tuple.Item1.c1.y + tuple.Item3.c2.y * tuple.Item1.c1.z) * tuple.Item2.c2.y;
			float num73 = tuple.Item2.c2.z * (tuple.Item3.c0.z * tuple.Item1.c2.x + tuple.Item3.c1.z * tuple.Item1.c2.y + tuple.Item1.c2.z * tuple.Item3.c2.z);
			num12 = (tuple.Item3.c0.z * tuple.Item1.c0.x + tuple.Item3.c1.z * tuple.Item1.c0.y + tuple.Item1.c0.z * tuple.Item3.c2.z) * tuple.Item2.c2.x + (tuple.Item3.c0.z * tuple.Item1.c1.x + tuple.Item3.c1.z * tuple.Item1.c1.y + tuple.Item1.c1.z * tuple.Item3.c2.z) * tuple.Item2.c2.y;
			num13 = num73;
			num14 = num72;
			num15 = num71;
			num16 = num70;
			num17 = num69;
			z = num68;
			y = num67;
			x = num66;
			z2 = num65;
			y2 = num64;
			x2 = num63;
			IL_5e51:
			return QuaternionFromMatrix(new global::Unity.Mathematics.float3x3
			{
				c0 = 
				{
					x = x2,
					y = y2,
					z = z2
				},
				c1 = 
				{
					x = x,
					y = y,
					z = z
				},
				c2 = 
				{
					x = num17 + num16,
					y = num15 + num14,
					z = num13 + num12
				}
			});
		}
	}
}
