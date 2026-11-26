using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;
using UnityEngine.Profiling;

namespace MagicaCloth
{
	public class PhysicsManagerBoneData : PhysicsManagerAccess
	{
		[global::Unity.Burst.BurstCompileAttribute]
		internal struct RestoreBoneJob : global::UnityEngine.Jobs.IJobParallelForTransform
		{
			public bool fixedUpdate;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<short> boneUnityPhysicsList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> boneFlagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> restoreBoneLocalPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> restoreBoneLocalRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> restoreBoneIndexList;

			public unsafe void Execute(int index, global::UnityEngine.Jobs.TransformAccess transform)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(restoreBoneIndexList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneUnityPhysicsList);
				bool flag = fixedUpdate;
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if (flag == *(short*)((byte*)unsafeBufferPointerWithoutChecks2 + (num & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(short)) > 0 && (byte)((byte)((uint)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneFlagList))[num * (uint)sizeof(byte)] >> (4 & 7)) & (byte)1) << 4 != 0)
				{
					global::UnityEngine.Vector3 localPosition = *(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(restoreBoneLocalPosList) + index * (uint)sizeof(global::Unity.Mathematics.float3));
					global::UnityEngine.Jobs.TransformAccess transformAccess = transform;
					transformAccess.localPosition = localPosition;
					transformAccess.localRotation = *(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(restoreBoneLocalRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion));
				}
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct ReadBoneJob0 : global::UnityEngine.Jobs.IJobParallelForTransform
		{
			public int fixedUpdateCount;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> futurePosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> futureRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<short> boneUnityPhysicsList;

			public global::Unity.Collections.NativeArray<byte> boneFlagList;

			public unsafe void Execute(int index, global::UnityEngine.Jobs.TransformAccess transform)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneUnityPhysicsList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneFlagList);
				short num = *(short*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(short));
				byte b = ((byte*)unsafeBufferPointerWithoutChecks2)[index * (uint)sizeof(byte)];
				if ((((num < 1) ? 1 : (((fixedUpdateCount > 0) ? 1 : 0) & 1)) | (byte)(b & (byte)1)) != 0)
				{
					global::UnityEngine.Jobs.TransformAccess transformAccess = transform;
					global::Unity.Mathematics.float3 float5 = transformAccess.position;
					global::Unity.Mathematics.quaternion quaternion2 = transformAccess.rotation;
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bonePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(futurePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(futureRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
					global::Unity.Mathematics.float4x4 b2 = transformAccess.localToWorldMatrix;
					global::Unity.Mathematics.float3 zero = global::Unity.Mathematics.float3.zero;
					global::Unity.Mathematics.float4x4 a = default;
					a = new global::Unity.Mathematics.float4x4(new global::Unity.Mathematics.quaternion
					{
						value = 
						{
							x = 1f / (quaternion2.value.w * quaternion2.value.w + (quaternion2.value.z * quaternion2.value.z + (quaternion2.value.x * quaternion2.value.x + quaternion2.value.y * quaternion2.value.y))) * -quaternion2.value.x,
							y = 1f / (quaternion2.value.w * quaternion2.value.w + (quaternion2.value.z * quaternion2.value.z + (quaternion2.value.x * quaternion2.value.x + quaternion2.value.y * quaternion2.value.y))) * -quaternion2.value.y,
							z = 1f / (quaternion2.value.w * quaternion2.value.w + (quaternion2.value.z * quaternion2.value.z + (quaternion2.value.x * quaternion2.value.x + quaternion2.value.y * quaternion2.value.y))) * -quaternion2.value.z,
							w = quaternion2.value.w * (1f / (quaternion2.value.w * quaternion2.value.w + (quaternion2.value.z * quaternion2.value.z + (quaternion2.value.x * quaternion2.value.x + quaternion2.value.y * quaternion2.value.y))))
						}
					}, zero);
					global::Unity.Mathematics.float4x4 float4x5 = global::Unity.Mathematics.math.mul(a, b2);
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneSclList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = float4x5.c0.x,
						y = float4x5.c1.y,
						z = float4x5.c2.z
					};
					if ((byte)(b & (byte)1) == (byte)0)
					{
						return;
					}
				}
				else
				{
					global::Unity.Mathematics.float3 float6 = *(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3));
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bonePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float6;
					global::Unity.Mathematics.quaternion quaternion3 = *(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion));
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion3;
					if ((byte)(b & (byte)1) == (byte)0)
					{
						return;
					}
				}
				if (num >= 1)
				{
					if (fixedUpdateCount >= 1)
					{
						((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneFlagList))[index * (uint)sizeof(byte)] = (byte)((byte)((uint)b >> (1 & 7)) << (1 & 7));
					}
				}
				else
				{
					((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneFlagList))[index * (uint)sizeof(byte)] = (byte)((byte)((uint)b >> (1 & 7)) << (1 & 7));
				}
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct ReadBoneJob1 : global::UnityEngine.Jobs.IJobParallelForTransform
		{
			public int fixedUpdateCount;

			public float normalFutureRatio;

			public float fixedFutureRatio;

			public float normalDeltaTime;

			public float fixedDeltaTime;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<short> boneUnityPhysicsList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> futurePosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> futureRotList;

			public global::Unity.Collections.NativeArray<byte> boneFlagList;

			public unsafe void Execute(int index, global::UnityEngine.Jobs.TransformAccess transform)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneUnityPhysicsList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneFlagList);
				short num = *(short*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(short));
				byte b = ((byte*)unsafeBufferPointerWithoutChecks2)[index * (uint)sizeof(byte)];
				if ((((num < 1) ? 1 : (((fixedUpdateCount > 0) ? 1 : 0) & 1)) | (byte)(b & (byte)1)) != 0)
				{
					global::UnityEngine.Jobs.TransformAccess transformAccess = transform;
					global::Unity.Mathematics.float3 float5 = transformAccess.position;
					global::Unity.Mathematics.quaternion quaternion2 = transformAccess.rotation;
					void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList);
					float num2;
					float num3;
					float num4;
					float num5;
					float z3;
					float y3;
					float x3;
					if ((byte)(b & (byte)1) != (byte)0)
					{
						*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
						*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
						float x = float5.x;
						float y = float5.y;
						float z = float5.z;
						float x2 = quaternion2.value.x;
						float y2 = quaternion2.value.y;
						float z2 = quaternion2.value.z;
						num2 = quaternion2.value.w;
						num3 = z2;
						num4 = y2;
						num5 = x2;
						z3 = z;
						y3 = y;
						x3 = x;
					}
					else
					{
						float y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList);
						float x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float z4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float x5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
						float y5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
						float z5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
						float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
						*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
						*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
						double num6 = global::ReSekai.Decompiler.NativeImports.acos(((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(quaternion2.value.w * w + (quaternion2.value.z * z5 + (quaternion2.value.x * x5 + quaternion2.value.y * y5))) & 0x7FFFFFFF) <= 2139095040u && !(quaternion2.value.w * w + (quaternion2.value.z * z5 + (quaternion2.value.x * x5 + quaternion2.value.y * y5)) > 1f)) ? (quaternion2.value.w * w + (quaternion2.value.z * z5 + (quaternion2.value.x * x5 + quaternion2.value.y * y5))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(quaternion2.value.w * w + (quaternion2.value.z * z5 + (quaternion2.value.x * x5 + quaternion2.value.y * y5))) & 0x7FFFFFFF) <= 2139095040u && !(quaternion2.value.w * w + (quaternion2.value.z * z5 + (quaternion2.value.x * x5 + quaternion2.value.y * y5)) > 1f)) ? (quaternion2.value.w * w + (quaternion2.value.z * z5 + (quaternion2.value.x * x5 + quaternion2.value.y * y5))) : 1f) < -1f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(quaternion2.value.w * w + (quaternion2.value.z * z5 + (quaternion2.value.x * x5 + quaternion2.value.y * y5))) & 0x7FFFFFFF) <= 2139095040u && !(quaternion2.value.w * w + (quaternion2.value.z * z5 + (quaternion2.value.x * x5 + quaternion2.value.y * y5)) > 1f)) ? (quaternion2.value.w * w + (quaternion2.value.z * z5 + (quaternion2.value.x * x5 + quaternion2.value.y * y5))) : 1f)) : (-1.0));
						float num7 = fixedDeltaTime;
						float num8 = normalDeltaTime;
						float num9 = ((((num <= 0) ? num8 : num7) > 1E-06f) ? ((!((float)global::System.Math.Sqrt((float5.z - z4) * (float5.z - z4) + ((float5.x - x4) * (float5.x - x4) + (float5.y - y4) * (float5.y - y4))) / ((num <= 0) ? num8 : num7) > 1f)) ? 1f : (1f / ((float)global::System.Math.Sqrt((float5.z - z4) * (float5.z - z4) + ((float5.x - x4) * (float5.x - x4) + (float5.y - y4) * (float5.y - y4))) / ((num <= 0) ? num8 : num7)))) : 0f);
						float num10 = fixedFutureRatio;
						float num11 = normalFutureRatio;
						global::ReSekai.Decompiler.Unrecovered.At(169062376uL);
						float num12 = x4 + (float5.x - x4) * (num9 * ((num <= 0) ? num11 : num10) + 1f);
						float num13 = y4 + (float5.y - y4) * (num9 * ((num <= 0) ? num11 : num10) + 1f);
						float num14 = z4 + (float5.z - z4) * (num9 * ((num <= 0) ? num11 : num10) + 1f);
						float num15 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL)))));
						float num16 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL)))));
						float num17 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL)))));
						num2 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169062536uL)))));
						num3 = num17;
						num4 = num16;
						num5 = num15;
						z3 = num14;
						y3 = num13;
						x3 = num12;
					}
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bonePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = x3,
						y = y3,
						z = z3
					};
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
					{
						value = 
						{
							x = num5,
							y = num4,
							z = num3,
							w = num2
						}
					};
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(futurePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = x3,
						y = y3,
						z = z3
					};
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(futureRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
					{
						value = 
						{
							x = num5,
							y = num4,
							z = num3,
							w = num2
						}
					};
					global::Unity.Mathematics.float4x4 b2 = transformAccess.localToWorldMatrix;
					global::Unity.Mathematics.float3 zero = global::Unity.Mathematics.float3.zero;
					global::Unity.Mathematics.float4x4 a = default;
					a = new global::Unity.Mathematics.float4x4(new global::Unity.Mathematics.quaternion
					{
						value = 
						{
							x = 1f / (num2 * num2 + (num3 * num3 + (num4 * num4 + num5 * num5))) * -num5,
							y = 1f / (num2 * num2 + (num3 * num3 + (num4 * num4 + num5 * num5))) * -num4,
							z = 1f / (num2 * num2 + (num3 * num3 + (num4 * num4 + num5 * num5))) * -num3,
							w = num2 * (1f / (num2 * num2 + (num3 * num3 + (num4 * num4 + num5 * num5))))
						}
					}, zero);
					global::Unity.Mathematics.float4x4 float4x5 = global::Unity.Mathematics.math.mul(a, b2);
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneSclList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = float4x5.c0.x,
						y = float4x5.c1.y,
						z = float4x5.c2.z
					};
					if ((byte)(b & (byte)1) == (byte)0)
					{
						return;
					}
				}
				else
				{
					global::Unity.Mathematics.float3 float6 = *(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(futurePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3));
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bonePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float6;
					global::Unity.Mathematics.quaternion quaternion3 = *(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(futureRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion));
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion3;
					if ((byte)(b & (byte)1) == (byte)0)
					{
						return;
					}
				}
				if (num < 1 || fixedUpdateCount >= 1)
				{
					((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneFlagList))[index * (uint)sizeof(byte)] = (byte)((byte)((uint)b >> (1 & 7)) << (1 & 7));
				}
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct ConvertWorldToLocalJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> writeBoneIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> boneFlagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> boneParentIndexList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> writeBonePosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> writeBoneRotList;

			public void Execute(int index)
			{
				throw global::ReSekai.Decompiler.Unrecovered.Fail(169062936uL);
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct WriteBontToTransformJob2 : global::UnityEngine.Jobs.IJobParallelForTransform
		{
			public int fixedUpdateCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> boneFlagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> writeBoneIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> boneParentIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> writeBonePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> writeBoneRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<short> boneUnityPhysicsList;

			public unsafe void Execute(int index, global::UnityEngine.Jobs.TransformAccess transform)
			{
				if (((global::Unity.Collections.NativeArray<int>)writeBoneIndexList).Length <= index)
				{
					return;
				}
				int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBoneIndexList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if (num != 0 && (byte)((byte)((uint)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneFlagList))[(num + -1) * (uint)sizeof(byte)] >> (5 & 7)) & (byte)1) << 5 != 0 && (*(short*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneUnityPhysicsList) + ((num + -1) & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(short)) < 1 || fixedUpdateCount >= 1))
				{
					void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBonePosList);
					void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBoneRotList);
					void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneParentIndexList);
					global::Unity.Mathematics.float3 float5 = *(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(global::Unity.Mathematics.float3));
					global::Unity.Mathematics.quaternion quaternion2 = *(global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion));
					int num2 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + ((num + -1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					global::UnityEngine.Vector3 vector = float5;
					if ((uint)num2 >> 31 << 31 == 0)
					{
						global::UnityEngine.Jobs.TransformAccess transformAccess = transform;
						transformAccess.localPosition = vector;
						transformAccess.localRotation = quaternion2;
					}
					else
					{
						global::UnityEngine.Jobs.TransformAccess transformAccess2 = transform;
						transformAccess2.position = vector;
						transformAccess2.rotation = quaternion2;
					}
				}
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CopyBoneJob0 : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> backBonePosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> backBoneRotList;

			public unsafe void Execute(int index)
			{
				global::Unity.Mathematics.float3 float5 = *(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bonePosList) + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3));
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(backBonePosList) + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
				global::Unity.Mathematics.quaternion quaternion2 = *(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion));
				*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(backBoneRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CopyBoneJob1 : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> writeBoneIndexList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> backWriteBoneIndexList;

			public unsafe void Execute(int index)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBoneIndexList);
				*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(backWriteBoneIndexList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CopyBoneJob2 : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> boneFlagList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> backBoneFlagList;

			public unsafe void Execute(int index)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneFlagList);
				((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(backBoneFlagList))[index * (uint)sizeof(byte)] = ((byte*)unsafeBufferPointerWithoutChecks)[index * (uint)sizeof(byte)];
			}
		}

		public const byte Flag_Reset = 1;

		public const byte Flag_Restore = 16;

		public const byte Flag_Write = 32;

		public FixedTransformAccessArray boneList;

		public FixedNativeList<byte> boneFlagList;

		public FixedNativeList<global::Unity.Mathematics.float3> bonePosList;

		public FixedNativeList<global::Unity.Mathematics.quaternion> boneRotList;

		public FixedNativeList<global::Unity.Mathematics.float3> boneSclList;

		public FixedNativeList<int> boneParentIndexList;

		public FixedNativeList<global::Unity.Mathematics.float3> basePosList;

		public FixedNativeList<global::Unity.Mathematics.quaternion> baseRotList;

		public FixedNativeList<short> boneUnityPhysicsList;

		public FixedNativeList<global::Unity.Mathematics.float3> futurePosList;

		public FixedNativeList<global::Unity.Mathematics.quaternion> futureRotList;

		public FixedTransformAccessArray restoreBoneList;

		public FixedNativeList<global::Unity.Mathematics.float3> restoreBoneLocalPosList;

		public FixedNativeList<global::Unity.Mathematics.quaternion> restoreBoneLocalRotList;

		public FixedNativeList<int> restoreBoneIndexList;

		public FixedTransformAccessArray writeBoneList;

		public FixedNativeList<int> writeBoneIndexList;

		public ExNativeMultiHashMap<int, int> writeBoneParticleIndexMap;

		private global::System.Collections.Generic.Dictionary<int, int> boneToWriteIndexDict = new global::System.Collections.Generic.Dictionary<int, int>();

		public FixedNativeList<global::Unity.Mathematics.float3> writeBonePosList;

		public FixedNativeList<global::Unity.Mathematics.quaternion> writeBoneRotList;

		public bool hasBoneChanged { get; private set; }

		private global::UnityEngine.Profiling.CustomSampler SamplerReadBoneScale { get; set; }

		public int RestoreBoneCount => restoreBoneList.Count;

		public int ReadBoneCount => boneList.Count;

		public int WriteBoneCount => writeBoneList.Count;

		public override void Create()
		{
			boneList = new FixedTransformAccessArray();
			boneFlagList = new FixedNativeList<byte>();
			bonePosList = new FixedNativeList<global::Unity.Mathematics.float3>();
			boneRotList = new FixedNativeList<global::Unity.Mathematics.quaternion>();
			boneSclList = new FixedNativeList<global::Unity.Mathematics.float3>();
			boneParentIndexList = new FixedNativeList<int>();
			basePosList = new FixedNativeList<global::Unity.Mathematics.float3>();
			baseRotList = new FixedNativeList<global::Unity.Mathematics.quaternion>();
			boneUnityPhysicsList = new FixedNativeList<short>();
			futurePosList = new FixedNativeList<global::Unity.Mathematics.float3>();
			futureRotList = new FixedNativeList<global::Unity.Mathematics.quaternion>();
			restoreBoneList = new FixedTransformAccessArray();
			restoreBoneLocalPosList = new FixedNativeList<global::Unity.Mathematics.float3>();
			restoreBoneLocalRotList = new FixedNativeList<global::Unity.Mathematics.quaternion>();
			restoreBoneIndexList = new FixedNativeList<int>();
			writeBoneList = new FixedTransformAccessArray();
			writeBoneIndexList = new FixedNativeList<int>();
			writeBoneParticleIndexMap = new ExNativeMultiHashMap<int, int>();
			writeBonePosList = new FixedNativeList<global::Unity.Mathematics.float3>();
			writeBoneRotList = new FixedNativeList<global::Unity.Mathematics.quaternion>();
			SamplerReadBoneScale = global::UnityEngine.Profiling.CustomSampler.Create("ReadBoneScale");
		}

		public override void Dispose()
		{
			FixedTransformAccessArray fixedTransformAccessArray = boneList;
			if (fixedTransformAccessArray != null)
			{
				fixedTransformAccessArray.Dispose();
				boneFlagList.Dispose();
				bonePosList.Dispose();
				boneRotList.Dispose();
				boneSclList.Dispose();
				boneParentIndexList.Dispose();
				basePosList.Dispose();
				baseRotList.Dispose();
				boneUnityPhysicsList.Dispose();
				futurePosList.Dispose();
				futureRotList.Dispose();
				restoreBoneList.Dispose();
				restoreBoneLocalPosList.Dispose();
				restoreBoneLocalRotList.Dispose();
				restoreBoneIndexList.Dispose();
				writeBoneList.Dispose();
				writeBoneIndexList.Dispose();
				writeBoneParticleIndexMap.Dispose();
				writeBonePosList.Dispose();
				writeBoneRotList.Dispose();
			}
		}

		public int AddRestoreBone(global::UnityEngine.Transform target, global::Unity.Mathematics.float3 lpos, global::Unity.Mathematics.quaternion lrot, int boneIndex)
		{
			bool flag = restoreBoneList.Exist(target);
			int result = restoreBoneList.Add(target);
			if (!flag)
			{
				int num = restoreBoneLocalPosList.Add(lpos);
				int num2 = restoreBoneLocalRotList.Add(lrot);
				int num3 = restoreBoneIndexList.Add(boneIndex);
				hasBoneChanged = true;
			}
			return result;
		}

		public void RemoveRestoreBone(int restoreBoneIndex)
		{
			restoreBoneList.Remove(restoreBoneIndex);
			if (!restoreBoneList.Exist(restoreBoneIndex))
			{
				restoreBoneLocalPosList.Remove(restoreBoneIndex);
				restoreBoneLocalRotList.Remove(restoreBoneIndex);
				restoreBoneIndexList.Remove(restoreBoneIndex);
				hasBoneChanged = true;
			}
		}

		public int AddBone(global::UnityEngine.Transform target, int pindex = -1, bool addParent = false)
		{
			int num;
			if (boneList.Exist(target))
			{
				num = boneList.Add(target);
				if (addParent)
				{
					boneParentIndexList[num] = boneList.GetIndex(target.parent);
				}
				int num2 = boneFlagList.Add(1);
				if ((uint)pindex >> 31 << 31 == 0)
				{
					goto IL_02f2;
				}
			}
			else
			{
				FixedTransformAccessArray fixedTransformAccessArray = boneList;
				global::Unity.Mathematics.float3 zero = global::Unity.Mathematics.float3.zero;
				global::Unity.Mathematics.quaternion identity = global::Unity.Mathematics.quaternion.identity;
				num = fixedTransformAccessArray.Add(target);
				int num3 = boneFlagList.Add(1);
				int num4 = bonePosList.Add(zero);
				int num5 = boneRotList.Add(identity);
				int num6 = boneSclList.Add(global::Unity.Mathematics.float3.zero);
				int num7 = boneParentIndexList.Add((!addParent) ? (-1) : boneList.GetIndex(target.parent));
				int num8 = basePosList.Add(zero);
				int num9 = baseRotList.Add(identity);
				int num10 = boneUnityPhysicsList.Add(0);
				int num11 = futurePosList.Add(zero);
				int num12 = futureRotList.Add(identity);
				hasBoneChanged = true;
				if ((uint)pindex >> 31 << 31 == 0)
				{
					goto IL_02f2;
				}
			}
			return num;
			IL_02f2:
			if (boneToWriteIndexDict.ContainsKey(num))
			{
				global::UnityEngine.Debug.LogWarning("[" + target.name + "] is already registered as a write bone.");
			}
			else
			{
				bool flag = writeBoneList.Exist(target);
				int num13 = writeBoneList.Add(target);
				if (!flag)
				{
					int num14 = writeBoneIndexList.Add(num + 1);
					int num15 = writeBonePosList.Add(global::Unity.Mathematics.float3.zero);
					int num16 = writeBoneRotList.Add(global::Unity.Mathematics.quaternion.identity);
					hasBoneChanged = true;
				}
				int index = writeBoneList.GetIndex(target);
				boneToWriteIndexDict.Add(num, index);
				writeBoneParticleIndexMap.Add(index, pindex);
			}
			return num;
		}

		public bool RemoveBone(int boneIndex, int pindex = -1)
		{
			boneList.Remove(boneIndex);
			bool flag = boneList.Exist(boneIndex);
			if (!flag)
			{
				boneFlagList.Remove(boneIndex);
				bonePosList.Remove(boneIndex);
				boneRotList.Remove(boneIndex);
				boneSclList.Remove(boneIndex);
				boneParentIndexList.Remove(boneIndex);
				basePosList.Remove(boneIndex);
				baseRotList.Remove(boneIndex);
				boneUnityPhysicsList.Remove(boneIndex);
				futurePosList.Remove(boneIndex);
				futureRotList.Remove(boneIndex);
				hasBoneChanged = true;
			}
			if ((uint)pindex >> 31 << 31 == 0)
			{
				if (!boneToWriteIndexDict.ContainsKey(boneIndex))
				{
					return !flag;
				}
				int num = boneToWriteIndexDict[boneIndex];
				writeBoneList.Remove(num);
				writeBoneIndexList.Remove(num);
				writeBoneParticleIndexMap.Remove(num, pindex);
				writeBonePosList.Remove(num);
				writeBoneRotList.Remove(num);
				FixedTransformAccessArray fixedTransformAccessArray = writeBoneList;
				hasBoneChanged = true;
				if (fixedTransformAccessArray.Exist(num))
				{
					return !flag;
				}
				bool flag2 = boneToWriteIndexDict.Remove(boneIndex);
			}
			return !flag;
		}

		public void ChangeUnityPhysicsCount(int boneIndex, bool sw)
		{
			FixedNativeList<short> fixedNativeList = boneUnityPhysicsList;
			fixedNativeList[boneIndex] = (short)((ushort)fixedNativeList[boneIndex] + (ushort)(sw ? 1 : 65535));
		}

		public void ResetFuturePrediction(int boneIndex)
		{
			byte b = boneFlagList[boneIndex];
			boneFlagList[boneIndex] = (byte)(b | (byte)1);
		}

		public void ResetBoneFromTransform(bool fixedUpdate)
		{
			if (restoreBoneList.Count >= 1)
			{
				FixedNativeList<short> fixedNativeList = boneUnityPhysicsList;
				FixedNativeList<byte> fixedNativeList2 = boneFlagList;
				if (fixedNativeList2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList3 = restoreBoneLocalPosList;
				if (fixedNativeList3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedNativeList<global::Unity.Mathematics.quaternion> fixedNativeList4 = restoreBoneLocalRotList;
				if (fixedNativeList4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedNativeList<int> fixedNativeList5 = restoreBoneIndexList;
				if (fixedNativeList5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<short> nativeArray = fixedNativeList.ToJobArray();
				global::Unity.Collections.NativeArray<byte> nativeArray2 = fixedNativeList2.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray3 = fixedNativeList3.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray4 = fixedNativeList4.ToJobArray();
				global::Unity.Collections.NativeArray<int> nativeArray5 = fixedNativeList5.ToJobArray();
				PhysicsManagerCompute compute = manager.Compute;
				FixedTransformAccessArray fixedTransformAccessArray = restoreBoneList;
				MagicaPhysicsManager magicaPhysicsManager = manager;
				compute.MasterJob = global::UnityEngine.Jobs.IJobParallelForTransformExtensions.Schedule(transforms: fixedTransformAccessArray.GetTransformAccessArray(), dependsOn: magicaPhysicsManager.Compute.MasterJob, jobData: new RestoreBoneJob
				{
					fixedUpdate = fixedUpdate,
					boneUnityPhysicsList = nativeArray,
					boneFlagList = nativeArray2,
					restoreBoneLocalPosList = nativeArray3,
					restoreBoneLocalRotList = nativeArray4,
					restoreBoneIndexList = nativeArray5
				});
			}
		}

		public void ReadBoneFromTransform()
		{
			if (boneList.Count < 1)
			{
				return;
			}
			UpdateTimeManager updateTime = manager.UpdateTime;
			if (updateTime.IsDelay)
			{
				float futurePredictionRate = updateTime.FuturePredictionRate;
				if (!(futurePredictionRate < 0.01f))
				{
					float normalFutureRatio;
					if (!(updateTime.DeltaTime > 1E-06f))
					{
						normalFutureRatio = 0f;
					}
					else
					{
						float averageDeltaTime = updateTime.AverageDeltaTime;
						float deltaTime = updateTime.DeltaTime;
						normalFutureRatio = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(futurePredictionRate * (averageDeltaTime / deltaTime)) & 0x7FFFFFFF) <= 2139095040u && !(futurePredictionRate * (averageDeltaTime / deltaTime) > 2f)) ? (futurePredictionRate * (averageDeltaTime / deltaTime)) : 2f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(futurePredictionRate * (averageDeltaTime / deltaTime)) & 0x7FFFFFFF) <= 2139095040u && !(futurePredictionRate * (averageDeltaTime / deltaTime) > 2f)) ? (futurePredictionRate * (averageDeltaTime / deltaTime)) : 2f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(futurePredictionRate * (averageDeltaTime / deltaTime)) & 0x7FFFFFFF) <= 2139095040u && !(futurePredictionRate * (averageDeltaTime / deltaTime) > 2f)) ? (futurePredictionRate * (averageDeltaTime / deltaTime)) : 2f) : 0f);
					}
					int fixedUpdateCount = updateTime.FixedUpdateCount;
					float num = ((fixedUpdateCount >= 1) ? (futurePredictionRate * (1f / (float)fixedUpdateCount)) : 0f);
					float time = global::UnityEngine.Time.time;
					float smoothDeltaTime = global::UnityEngine.Time.smoothDeltaTime;
					float fixedTime = global::UnityEngine.Time.fixedTime;
					float fixedDeltaTime = global::UnityEngine.Time.fixedDeltaTime;
					int fixedUpdateCount2 = updateTime.FixedUpdateCount;
					float smoothDeltaTime2 = global::UnityEngine.Time.smoothDeltaTime;
					float fixedDeltaTime2 = global::UnityEngine.Time.fixedDeltaTime;
					FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList = bonePosList;
					FixedNativeList<global::Unity.Mathematics.quaternion> fixedNativeList2 = boneRotList;
					if (fixedNativeList2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList3 = boneSclList;
					if (fixedNativeList3 == null)
					{
						throw new global::System.NullReferenceException();
					}
					FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList4 = basePosList;
					if (fixedNativeList4 == null)
					{
						throw new global::System.NullReferenceException();
					}
					FixedNativeList<global::Unity.Mathematics.quaternion> fixedNativeList5 = baseRotList;
					if (fixedNativeList5 == null)
					{
						throw new global::System.NullReferenceException();
					}
					FixedNativeList<short> fixedNativeList6 = boneUnityPhysicsList;
					if (fixedNativeList6 == null)
					{
						throw new global::System.NullReferenceException();
					}
					FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList7 = futurePosList;
					if (fixedNativeList7 == null)
					{
						throw new global::System.NullReferenceException();
					}
					FixedNativeList<global::Unity.Mathematics.quaternion> fixedNativeList8 = futureRotList;
					if (fixedNativeList8 == null)
					{
						throw new global::System.NullReferenceException();
					}
					FixedNativeList<byte> fixedNativeList9 = boneFlagList;
					if (fixedNativeList9 == null)
					{
						throw new global::System.NullReferenceException();
					}
					MagicaPhysicsManager magicaPhysicsManager = manager;
					if (magicaPhysicsManager is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray = fixedNativeList.ToJobArray();
					global::Unity.Collections.NativeArray<short> nativeArray2 = fixedNativeList6.ToJobArray();
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray3 = fixedNativeList7.ToJobArray();
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray4 = fixedNativeList8.ToJobArray();
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray5 = fixedNativeList2.ToJobArray();
					global::Unity.Collections.NativeArray<byte> nativeArray6 = fixedNativeList9.ToJobArray();
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray7 = fixedNativeList3.ToJobArray();
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray8 = fixedNativeList4.ToJobArray();
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray9 = fixedNativeList5.ToJobArray();
					PhysicsManagerCompute compute = magicaPhysicsManager.Compute;
					FixedTransformAccessArray fixedTransformAccessArray = boneList;
					MagicaPhysicsManager magicaPhysicsManager2 = manager;
					global::UnityEngine.Jobs.TransformAccessArray transformAccessArray = fixedTransformAccessArray.GetTransformAccessArray();
					global::Unity.Jobs.JobHandle masterJob = magicaPhysicsManager2.Compute.MasterJob;
					ReadBoneJob1 jobData = new ReadBoneJob1
					{
						fixedUpdateCount = fixedUpdateCount2,
						normalFutureRatio = normalFutureRatio
					};
					int num2;
					if ((time + smoothDeltaTime - fixedTime) / fixedDeltaTime == float.PositiveInfinity)
					{
						num2 = int.MinValue;
					}
					else
					{
						float num3 = (time + smoothDeltaTime - fixedTime) / fixedDeltaTime;
						num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
					}
					int num4;
					if (num2 > 1)
					{
						if ((time + smoothDeltaTime - fixedTime) / fixedDeltaTime == float.PositiveInfinity)
						{
							num4 = int.MinValue;
						}
						else
						{
							float num5 = (time + smoothDeltaTime - fixedTime) / fixedDeltaTime;
							num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
						}
					}
					else
					{
						num4 = 1;
					}
					jobData.fixedFutureRatio = num * (float)num4;
					jobData.normalDeltaTime = smoothDeltaTime2;
					jobData.fixedDeltaTime = fixedDeltaTime2;
					jobData.bonePosList = nativeArray;
					jobData.boneRotList = nativeArray5;
					jobData.boneSclList = nativeArray7;
					jobData.basePosList = nativeArray8;
					jobData.baseRotList = nativeArray9;
					jobData.boneUnityPhysicsList = nativeArray2;
					jobData.futurePosList = nativeArray3;
					jobData.futureRotList = nativeArray4;
					jobData.boneFlagList = nativeArray6;
					compute.MasterJob = jobData.Schedule(transformAccessArray, masterJob);
					return;
				}
			}
			FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList10 = bonePosList;
			if (fixedNativeList10 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedNativeList<global::Unity.Mathematics.quaternion> fixedNativeList11 = boneRotList;
			if (fixedNativeList11 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList12 = boneSclList;
			if (fixedNativeList12 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList13 = basePosList;
			if (fixedNativeList13 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedNativeList<global::Unity.Mathematics.quaternion> fixedNativeList14 = baseRotList;
			if (fixedNativeList14 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList15 = futurePosList;
			FixedNativeList<global::Unity.Mathematics.quaternion> fixedNativeList16 = futureRotList;
			if (fixedNativeList16 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedNativeList<short> fixedNativeList17 = boneUnityPhysicsList;
			if (fixedNativeList17 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedNativeList<byte> fixedNativeList18 = boneFlagList;
			if (fixedNativeList18 == null)
			{
				throw new global::System.NullReferenceException();
			}
			MagicaPhysicsManager magicaPhysicsManager3 = manager;
			if (magicaPhysicsManager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			int fixedUpdateCount3 = updateTime.FixedUpdateCount;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray10 = fixedNativeList15.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray11 = fixedNativeList16.ToJobArray();
			global::Unity.Collections.NativeArray<short> nativeArray12 = fixedNativeList17.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray13 = fixedNativeList10.ToJobArray();
			global::Unity.Collections.NativeArray<byte> nativeArray14 = fixedNativeList18.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray15 = fixedNativeList11.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray16 = fixedNativeList12.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray17 = fixedNativeList13.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray18 = fixedNativeList14.ToJobArray();
			PhysicsManagerCompute compute2 = magicaPhysicsManager3.Compute;
			FixedTransformAccessArray fixedTransformAccessArray2 = boneList;
			MagicaPhysicsManager magicaPhysicsManager4 = manager;
			compute2.MasterJob = global::UnityEngine.Jobs.IJobParallelForTransformExtensions.Schedule(transforms: fixedTransformAccessArray2.GetTransformAccessArray(), dependsOn: magicaPhysicsManager4.Compute.MasterJob, jobData: new ReadBoneJob0
			{
				fixedUpdateCount = fixedUpdateCount3,
				bonePosList = nativeArray13,
				boneRotList = nativeArray15,
				boneSclList = nativeArray16,
				basePosList = nativeArray17,
				baseRotList = nativeArray18,
				futurePosList = nativeArray10,
				futureRotList = nativeArray11,
				boneUnityPhysicsList = nativeArray12,
				boneFlagList = nativeArray14
			});
		}

		public void ConvertWorldToLocal()
		{
			if (writeBoneList.Count >= 1)
			{
				FixedNativeList<int> fixedNativeList = writeBoneIndexList;
				FixedNativeList<byte> fixedNativeList2 = boneFlagList;
				if (fixedNativeList2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList3 = bonePosList;
				if (fixedNativeList3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedNativeList<global::Unity.Mathematics.quaternion> fixedNativeList4 = boneRotList;
				if (fixedNativeList4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList5 = boneSclList;
				if (fixedNativeList5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedNativeList<int> fixedNativeList6 = boneParentIndexList;
				if (fixedNativeList6 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList7 = writeBonePosList;
				if (fixedNativeList7 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedNativeList<global::Unity.Mathematics.quaternion> fixedNativeList8 = writeBoneRotList;
				if (fixedNativeList8 == null)
				{
					throw new global::System.NullReferenceException();
				}
				MagicaPhysicsManager magicaPhysicsManager = manager;
				if (magicaPhysicsManager is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<int> nativeArray = fixedNativeList.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray2 = fixedNativeList5.ToJobArray();
				global::Unity.Collections.NativeArray<int> nativeArray3 = fixedNativeList6.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray4 = fixedNativeList7.ToJobArray();
				global::Unity.Collections.NativeArray<byte> nativeArray5 = fixedNativeList2.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray6 = fixedNativeList8.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray7 = fixedNativeList3.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray8 = fixedNativeList4.ToJobArray();
				PhysicsManagerCompute compute = magicaPhysicsManager.Compute;
				FixedNativeList<int> fixedNativeList9 = writeBoneIndexList;
				MagicaPhysicsManager magicaPhysicsManager2 = manager;
				compute.MasterJob = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: fixedNativeList9.Length, dependsOn: magicaPhysicsManager2.Compute.MasterJob, jobData: new ConvertWorldToLocalJob
				{
					writeBoneIndexList = nativeArray,
					boneFlagList = nativeArray5,
					bonePosList = nativeArray7,
					boneRotList = nativeArray8,
					boneSclList = nativeArray2,
					boneParentIndexList = nativeArray3,
					writeBonePosList = nativeArray4,
					writeBoneRotList = nativeArray6
				}, innerloopBatchCount: 16);
			}
		}

		public void WriteBoneToTransform(int bufferIndex)
		{
			if (writeBoneList.Count >= 1)
			{
				UpdateTimeManager updateTime = manager.UpdateTime;
				FixedNativeList<byte> fixedNativeList = boneFlagList;
				int fixedUpdateCount = updateTime.FixedUpdateCount;
				global::Unity.Collections.NativeArray<byte> nativeArray = fixedNativeList.ToJobArray(bufferIndex);
				global::Unity.Collections.NativeArray<int> nativeArray2 = writeBoneIndexList.ToJobArray(bufferIndex);
				FixedNativeList<int> fixedNativeList2 = boneParentIndexList;
				FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList3 = writeBonePosList;
				if (fixedNativeList3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<int> nativeArray3 = fixedNativeList2.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray4 = fixedNativeList3.ToJobArray(bufferIndex);
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray5 = writeBoneRotList.ToJobArray(bufferIndex);
				FixedNativeList<short> fixedNativeList4 = boneUnityPhysicsList;
				MagicaPhysicsManager magicaPhysicsManager = manager;
				if (magicaPhysicsManager is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<short> nativeArray6 = fixedNativeList4.ToJobArray();
				PhysicsManagerCompute compute = magicaPhysicsManager.Compute;
				FixedTransformAccessArray fixedTransformAccessArray = writeBoneList;
				MagicaPhysicsManager magicaPhysicsManager2 = manager;
				compute.MasterJob = global::UnityEngine.Jobs.IJobParallelForTransformExtensions.Schedule(transforms: fixedTransformAccessArray.GetTransformAccessArray(), dependsOn: magicaPhysicsManager2.Compute.MasterJob, jobData: new WriteBontToTransformJob2
				{
					fixedUpdateCount = fixedUpdateCount,
					boneFlagList = nativeArray,
					writeBoneIndexList = nativeArray2,
					boneParentIndexList = nativeArray3,
					writeBonePosList = nativeArray4,
					writeBoneRotList = nativeArray5,
					boneUnityPhysicsList = nativeArray6
				});
			}
		}

		public void CopyBoneBuffer()
		{
			FixedNativeList<global::Unity.Mathematics.float3> fixedNativeList = writeBonePosList;
			FixedNativeList<global::Unity.Mathematics.quaternion> fixedNativeList2 = writeBoneRotList;
			if (fixedNativeList2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray = fixedNativeList.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray2 = fixedNativeList2.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> backBonePosList = fixedNativeList.ToJobArray(1);
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> backBoneRotList = writeBoneRotList.ToJobArray(1);
			global::Unity.Jobs.JobHandle job = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: writeBonePosList.Length, jobData: new CopyBoneJob0
			{
				bonePosList = nativeArray,
				boneRotList = nativeArray2,
				backBonePosList = backBonePosList,
				backBoneRotList = backBoneRotList
			}, innerloopBatchCount: 16);
			FixedNativeList<int> fixedNativeList3 = writeBoneIndexList;
			global::Unity.Collections.NativeArray<int> nativeArray3 = fixedNativeList3.ToJobArray();
			global::Unity.Collections.NativeArray<int> backWriteBoneIndexList = fixedNativeList3.ToJobArray(1);
			global::Unity.Jobs.JobHandle job2 = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: writeBoneIndexList.Length, jobData: new CopyBoneJob1
			{
				writeBoneIndexList = nativeArray3,
				backWriteBoneIndexList = backWriteBoneIndexList
			}, innerloopBatchCount: 16);
			FixedNativeList<byte> fixedNativeList4 = boneFlagList;
			global::Unity.Collections.NativeArray<byte> nativeArray4 = fixedNativeList4.ToJobArray();
			global::Unity.Collections.NativeArray<byte> backBoneFlagList = fixedNativeList4.ToJobArray(1);
			global::Unity.Jobs.JobHandle job3 = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: boneFlagList.Length, jobData: new CopyBoneJob2
			{
				boneFlagList = nativeArray4,
				backBoneFlagList = backBoneFlagList
			}, innerloopBatchCount: 16);
			manager.Compute.MasterJob = global::Unity.Jobs.JobHandle.CombineDependencies(job, job2, job3);
		}
	}
}
