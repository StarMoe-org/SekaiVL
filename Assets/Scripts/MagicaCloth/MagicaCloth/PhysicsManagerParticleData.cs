using System;
using ReSekai.Decompiler;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class PhysicsManagerParticleData : PhysicsManagerAccess
	{
		public struct ParticleFlag
		{
			public uint flag;

			public ParticleFlag(params uint[] flags)
			{
				this = default;
				int num = flags.Length;
				if ((long)((ulong)(uint)num << 32) < 1L)
				{
					return;
				}
				long num2 = (uint)num;
				long num3 = 0L;
				int num4 = 0;
				long num5 = num;
				while (true)
				{
					if (num2 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					uint num6 = flags[(nint)num3];
					this = new ParticleFlag
					{
						flag = ((uint)num4 | num6)
					};
					if (num5 + -1L == 0L)
					{
						break;
					}
					num2 += -1L;
					num3++;
					num4 |= (int)num6;
					num5 += -1L;
				}
			}

			public bool IsFlag(uint flag)
			{
				ParticleFlag particleFlag = this;
				return (particleFlag.flag & flag) != 0;
			}

			public void SetFlag(uint flag, bool sw)
			{
				ParticleFlag particleFlag = this;
				this = new ParticleFlag
				{
					flag = ((!sw) ? (particleFlag.flag & ~flag) : (particleFlag.flag | flag))
				};
			}

			public bool IsValid()
			{
				ParticleFlag particleFlag = this;
				return (byte)(particleFlag.flag & 1) != 0;
			}

			public void SetEnable(bool sw)
			{
				ParticleFlag particleFlag = this;
				this = new ParticleFlag
				{
					flag = ((byte)((sw ? 1 : 0) & 1) | (particleFlag.flag >> 1 << 1))
				};
			}

			public bool IsFixed()
			{
				return (flag & 6) != 0;
			}

			public bool IsMove()
			{
				return (flag & 6) == 0;
			}

			public bool IsKinematic()
			{
				return (flag & 2) != 0;
			}

			public bool IsHold()
			{
				return (flag & 4) != 0;
			}

			public bool IsCollider()
			{
				return (flag & 0x10) != 0;
			}

			public bool IsReadTransform()
			{
				return (flag & 0x7000) != 0;
			}

			public bool IsWriteTransform()
			{
				return (flag & 0x20000) != 0;
			}

			public bool IsRestoreTransform()
			{
				return (flag & 0x40000) != 0;
			}

			public bool IsUnityPhysics()
			{
				return (flag & 0x80000) != 0;
			}

			public bool IsReadSclTransform()
			{
				return (flag & 0x10000) != 0;
			}

			public bool IsParentTransform()
			{
				return (flag & 0x100000) != 0;
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CopyBoneToParticleJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamData;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.WorldInfluence> teamWorldInfluenceList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> depthList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> transformIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> localPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> velocityList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldPosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldRotList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldSlowPosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldBasePosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldBaseRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			public unsafe void Execute(int index)
			{
				ParticleFlag particleFlag = *(ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(ParticleFlag));
				if ((byte)(particleFlag.flag & 1) == 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(depthList);
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamData);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				float t = *(float*)((byte*)unsafeBufferPointerWithoutChecks2 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamWorldInfluenceList);
				uint flag = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks3 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag;
				CurveParam moveInfluence = ((PhysicsManagerTeamData.WorldInfluence*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.WorldInfluence)))->moveInfluence;
				CurveParam rotInfluence = ((PhysicsManagerTeamData.WorldInfluence*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.WorldInfluence)))->rotInfluence;
				float z = ((PhysicsManagerTeamData.WorldInfluence*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.WorldInfluence)))->nowPosition.z;
				float x = ((PhysicsManagerTeamData.WorldInfluence*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.WorldInfluence)))->oldPosition.x;
				float y = ((PhysicsManagerTeamData.WorldInfluence*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.WorldInfluence)))->oldPosition.y;
				float z2 = ((PhysicsManagerTeamData.WorldInfluence*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.WorldInfluence)))->oldPosition.z;
				float x2 = ((PhysicsManagerTeamData.WorldInfluence*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.WorldInfluence)))->moveOffset.x;
				float y2 = ((PhysicsManagerTeamData.WorldInfluence*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.WorldInfluence)))->moveOffset.y;
				float z3 = ((PhysicsManagerTeamData.WorldInfluence*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.WorldInfluence)))->moveOffset.z;
				float moveIgnoreRatio = ((PhysicsManagerTeamData.WorldInfluence*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.WorldInfluence)))->moveIgnoreRatio;
				float num2 = moveInfluence.Evaluate(t);
				float num3 = rotInfluence.Evaluate(t);
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldPosList);
				float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				global::ReSekai.Decompiler.Unrecovered.At(169122352uL);
				void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(velocityList);
				float x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x4 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * z5 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * y4 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * z5 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * y4)) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * y4 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * x4 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * y4 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * x4)) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * x4 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * z5 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * x4 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * z5))),
					y = y4 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * x4 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * z5 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * x4 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * z5)) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * z5 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * y4 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * z5 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * y4)) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * y4 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * x4 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * y4 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * x4))),
					z = z5 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * y4 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * x4 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * y4 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * x4)) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * x4 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * z5 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * x4 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * z5)) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * z5 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * y4 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * z5 - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122620uL) * y4)))
				};
				void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldRotList);
				float z6 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
				float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
				float x5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
				float y5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
				*(global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
				{
					value = 
					{
						x = global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * x5 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * z6 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * w) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * y5,
						y = global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * y5 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * x5 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * w) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * z6,
						z = global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * z6 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * y5 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * w) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * x5,
						w = global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * w - (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * x5 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * y5) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122776uL) * z6
					}
				};
				void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldBasePosList);
				float x6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x + (x2 * (moveIgnoreRatio + ((((flag >> 19) & 1) << 19 != 0) ? 1f : (1f - num2)) * (1f - moveIgnoreRatio)) + (x3 - x + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (y3 - y) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (y3 - y))) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (x3 - x) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (x3 - x))) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (z4 - z2) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (z4 - z2)))))) - x3 + x6,
					y = y + (y2 * (moveIgnoreRatio + ((((flag >> 19) & 1) << 19 != 0) ? 1f : (1f - num2)) * (1f - moveIgnoreRatio)) + (y3 - y + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (z4 - z2) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (z4 - z2))) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (y3 - y) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (y3 - y))) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (x3 - x) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (x3 - x)))))) - y3 + y6,
					z = z2 + ((moveIgnoreRatio + ((((flag >> 19) & 1) << 19 != 0) ? 1f : (1f - num2)) * (1f - moveIgnoreRatio)) * z3 + (z4 - z2 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (x3 - x) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (x3 - x))) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (z4 - z2) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (z4 - z2))) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (y3 - y) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122824uL) * (y3 - y)))))) - z4 + z7
				};
				void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldBaseRotList);
				float x7 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
				float y7 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
				float z8 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
				float w2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
				*(global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
				{
					value = 
					{
						x = global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * x7 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * z8 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * w2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * y7,
						y = global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * y7 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * x7 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * w2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * z8,
						z = global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * z8 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * y7 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * w2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * x7,
						w = global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * w2 - (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * x7 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * y7) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122960uL) * z8
					}
				};
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x3 + (x + (x2 * (moveIgnoreRatio + ((((flag >> 19) & 1) << 19 != 0) ? 1f : (1f - num2)) * (1f - moveIgnoreRatio)) + (x3 - x + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (y3 - y) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (y3 - y))) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (x3 - x) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (x3 - x))) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (z4 - z2) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (z4 - z2)))))) - x3),
					y = y3 + (y + (y2 * (moveIgnoreRatio + ((((flag >> 19) & 1) << 19 != 0) ? 1f : (1f - num2)) * (1f - moveIgnoreRatio)) + (y3 - y + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (z4 - z2) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (z4 - z2))) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (y3 - y) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (y3 - y))) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (x3 - x) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (x3 - x)))))) - y3),
					z = z4 + (z2 + ((moveIgnoreRatio + ((((flag >> 19) & 1) << 19 != 0) ? 1f : (1f - num2)) * (1f - moveIgnoreRatio)) * z3 + (z4 - z2 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (x3 - x) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (x3 - x))) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (z4 - z2) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (z4 - z2))) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (y3 - y) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169122984uL) * (y3 - y)))))) - z4)
				};
				void* unsafeBufferPointerWithoutChecks10 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldSlowPosList);
				float x8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x + (x2 * (moveIgnoreRatio + ((((flag >> 19) & 1) << 19 != 0) ? 1f : (1f - num2)) * (1f - moveIgnoreRatio)) + (x3 - x + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (y3 - y) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (y3 - y))) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (x3 - x) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (x3 - x))) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (z4 - z2) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (z4 - z2)))))) - x3 + x8,
					y = y + (y2 * (moveIgnoreRatio + ((((flag >> 19) & 1) << 19 != 0) ? 1f : (1f - num2)) * (1f - moveIgnoreRatio)) + (y3 - y + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (z4 - z2) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (z4 - z2))) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (y3 - y) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (y3 - y))) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (x3 - x) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (x3 - x)))))) - y3 + y8,
					z = z2 + ((moveIgnoreRatio + ((((flag >> 19) & 1) << 19 != 0) ? 1f : (1f - num2)) * (1f - moveIgnoreRatio)) * z3 + (z4 - z2 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (x3 - x) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (x3 - x))) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (z4 - z2) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (z4 - z2))) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (y3 - y) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123016uL) * (y3 - y)))))) - z4 + z9
				};
				if (((particleFlag.flag >> 1) & 3) << 1 != 0)
				{
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = x3 + (x + (x2 * (moveIgnoreRatio + ((((flag >> 19) & 1) << 19 != 0) ? 1f : (1f - num2)) * (1f - moveIgnoreRatio)) + (x3 - x + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (y3 - y) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (y3 - y))) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (x3 - x) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (x3 - x))) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (z4 - z2) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (z4 - z2)))))) - x3),
						y = y3 + (y + (y2 * (moveIgnoreRatio + ((((flag >> 19) & 1) << 19 != 0) ? 1f : (1f - num2)) * (1f - moveIgnoreRatio)) + (y3 - y + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (z4 - z2) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (z4 - z2))) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (y3 - y) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (y3 - y))) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (x3 - x) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (x3 - x)))))) - y3),
						z = z4 + (z2 + ((moveIgnoreRatio + ((((flag >> 19) & 1) << 19 != 0) ? 1f : (1f - num2)) * (1f - moveIgnoreRatio)) * z3 + (z4 - z2 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (x3 - x) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (y3 - y) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (x3 - x))) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (z4 - z2) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (x3 - x) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (z4 - z2))) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (y3 - y) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (z4 - z2) - global::ReSekai.Decompiler.Unrecovered.Value<float>(169123040uL) * (y3 - y)))))) - z4)
					};
				}
				if (((particleFlag.flag >> 12) & 7) << 12 == 0)
				{
					return;
				}
				int num4 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformIndexList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if ((uint)num4 >> 31 << 31 != 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks11 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bonePosList);
				void* unsafeBufferPointerWithoutChecks12 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneRotList);
				float num5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (long)(uint)num4 * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float num6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (long)(uint)num4 * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float num7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (long)(uint)num4 * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x9 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks12 + (long)(uint)num4 * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
				global::Unity.Mathematics.quaternion quaternion2 = *(global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks12 + (long)(uint)num4 * (long)(uint)sizeof(global::Unity.Mathematics.quaternion));
				float y9 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks12 + (long)(uint)num4 * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
				float z10 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks12 + (long)(uint)num4 * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
				float w3 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks12 + (long)(uint)num4 * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
				if (((particleFlag.flag >> 15) & 1) << 15 == 0)
				{
					if (((particleFlag.flag >> 14) & 1) << 14 != 0)
					{
						goto IL_3317;
					}
				}
				else
				{
					void* unsafeBufferPointerWithoutChecks13 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneSclList);
					void* unsafeBufferPointerWithoutChecks14 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(localPosList);
					float x10 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks13 + (long)(uint)num4 * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y10 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks13 + (long)(uint)num4 * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float x11 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks14 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y11 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks14 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z11 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks13 + (long)(uint)num4 * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->z;
					float z12 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks14 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					if (((particleFlag.flag >> 14) & 1) << 14 != 0)
					{
						num5 += x10 * x11 + (y9 * (z11 * z12) - z10 * (y10 * y11) + (y9 * (z11 * z12) - z10 * (y10 * y11))) * w3 + (y9 * (x9 * (y10 * y11) - y9 * (x10 * x11) + (x9 * (y10 * y11) - y9 * (x10 * x11))) - z10 * (z10 * (x10 * x11) - x9 * (z11 * z12) + (z10 * (x10 * x11) - x9 * (z11 * z12))));
						num6 += y10 * y11 + (z10 * (x10 * x11) - x9 * (z11 * z12) + (z10 * (x10 * x11) - x9 * (z11 * z12))) * w3 + (z10 * (y9 * (z11 * z12) - z10 * (y10 * y11) + (y9 * (z11 * z12) - z10 * (y10 * y11))) - x9 * (x9 * (y10 * y11) - y9 * (x10 * x11) + (x9 * (y10 * y11) - y9 * (x10 * x11))));
						num7 += z11 * z12 + w3 * (x9 * (y10 * y11) - y9 * (x10 * x11) + (x9 * (y10 * y11) - y9 * (x10 * x11))) + (x9 * (z10 * (x10 * x11) - x9 * (z11 * z12) + (z10 * (x10 * x11) - x9 * (z11 * z12))) - y9 * (y9 * (z11 * z12) - z10 * (y10 * y11) + (y9 * (z11 * z12) - z10 * (y10 * y11))));
						goto IL_3317;
					}
					num5 += x10 * x11 + (y9 * (z11 * z12) - z10 * (y10 * y11) + (y9 * (z11 * z12) - z10 * (y10 * y11))) * w3 + (y9 * (x9 * (y10 * y11) - y9 * (x10 * x11) + (x9 * (y10 * y11) - y9 * (x10 * x11))) - z10 * (z10 * (x10 * x11) - x9 * (z11 * z12) + (z10 * (x10 * x11) - x9 * (z11 * z12))));
					num6 += y10 * y11 + (z10 * (x10 * x11) - x9 * (z11 * z12) + (z10 * (x10 * x11) - x9 * (z11 * z12))) * w3 + (z10 * (y9 * (z11 * z12) - z10 * (y10 * y11) + (y9 * (z11 * z12) - z10 * (y10 * y11))) - x9 * (x9 * (y10 * y11) - y9 * (x10 * x11) + (x9 * (y10 * y11) - y9 * (x10 * x11))));
					num7 += z11 * z12 + w3 * (x9 * (y10 * y11) - y9 * (x10 * x11) + (x9 * (y10 * y11) - y9 * (x10 * x11))) + (x9 * (z10 * (x10 * x11) - x9 * (z11 * z12) + (z10 * (x10 * x11) - x9 * (z11 * z12))) - y9 * (y9 * (z11 * z12) - z10 * (y10 * y11) + (y9 * (z11 * z12) - z10 * (y10 * y11))));
				}
				if (((particleFlag.flag >> 12) & 1) << 12 != 0)
				{
					goto IL_3498;
				}
				IL_344e:
				if (((particleFlag.flag >> 13) & 1) << 13 != 0)
				{
					goto IL_354d;
				}
				return;
				IL_3317:
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBasePosList) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num5,
					y = num6,
					z = num7
				};
				*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBaseRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
				if (((particleFlag.flag >> 12) & 1) << 12 != 0)
				{
					goto IL_3498;
				}
				goto IL_344e;
				IL_354d:
				*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
				return;
				IL_3498:
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num5,
					y = num6,
					z = num7
				};
				if (((particleFlag.flag >> 13) & 1) << 13 == 0)
				{
					return;
				}
				goto IL_354d;
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct ResetParticleJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamData;

			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldBasePosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldBaseRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldPosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldSlowPosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> velocityList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> localPosList;

			public unsafe void Execute(int index)
			{
				ParticleFlag particleFlag = *(ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(ParticleFlag));
				if ((byte)(particleFlag.flag & 1) == 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				uint flag = ((PhysicsManagerTeamData.TeamData*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamData) + *(int*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag;
				if (((flag >> 8) & 1) << 8 == 0 && ((((flag >> 17) & 1) << 17) | (((particleFlag.flag >> 25) & 1) << 25)) != 0)
				{
					global::Unity.Mathematics.float3 float5 = *(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBasePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3));
					global::Unity.Mathematics.quaternion quaternion2 = *(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBaseRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion));
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldBasePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldBaseRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldSlowPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(velocityList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = default;
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
					if (((particleFlag.flag >> 1) & 1) << 1 == 0)
					{
						*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(localPosList) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = default;
					}
					*(ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(ParticleFlag)) = new ParticleFlag
					{
						flag = ((particleFlag.flag & 0x1FFFFFF) | (particleFlag.flag >> 26 << 26))
					};
				}
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CopyParticleToBoneJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeParallelMultiHashMap<int, int> transformParticleIndexMap;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> writeBoneIndexList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList;

			public unsafe void Execute(int index)
			{
				if (!transformParticleIndexMap.TryGetFirstValue(index, out var item, out var _))
				{
					return;
				}
				if ((uint)item >> 31 << 31 == 0)
				{
					if (!((ParticleFlag)(*(ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (long)(uint)item * (long)(uint)sizeof(ParticleFlag)))).IsValid())
					{
						return;
					}
					global::Unity.Mathematics.float3 float5 = *(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList) + item * (uint)sizeof(global::Unity.Mathematics.float3));
					global::Unity.Mathematics.quaternion quaternion2 = *(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList) + (item & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion));
					int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBoneIndexList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					if (num != 0)
					{
						if (num + -1 >= 0)
						{
							*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bonePosList) + (long)(uint)(num + -1) * (long)(uint)sizeof(global::Unity.Mathematics.float3)) = float5;
							*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneRotList) + (long)(uint)(num + -1) * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
						}
						else
						{
							BurstLogUtility.LogErrorOutOfRange_writeBoneIndexList(index, ((global::Unity.Collections.NativeArray<int>)writeBoneIndexList).Length);
						}
					}
				}
				else
				{
					BurstLogUtility.LogErrorOutOfRange_transformParticleIndexMap(item);
				}
			}
		}

		public const uint Flag_Enable = 1u;

		public const uint Flag_Kinematic = 2u;

		public const uint Flag_Hold = 4u;

		public const uint Flag_Collider = 16u;

		public const uint Flag_Plane = 32u;

		public const uint Flag_CapsuleX = 64u;

		public const uint Flag_CapsuleY = 128u;

		public const uint Flag_CapsuleZ = 256u;

		public const uint Flag_Box = 512u;

		public const uint Flag_TriangleRotation = 1024u;

		public const uint Flag_Transform_Read_Pos = 4096u;

		public const uint Flag_Transform_Read_Rot = 8192u;

		public const uint Flag_Transform_Read_Base = 16384u;

		public const uint Flag_Transform_Read_Local = 32768u;

		public const uint Flag_Transform_Read_Scl = 65536u;

		public const uint Flag_Transform_Write = 131072u;

		public const uint Flag_Transform_Restore = 262144u;

		public const uint Flag_Transform_UnityPhysics = 524288u;

		public const uint Flag_Transform_Parent = 1048576u;

		public const uint Flag_Step_Update = 16777216u;

		public const uint Flag_Reset_Position = 33554432u;

		public FixedChunkNativeArray<ParticleFlag> flagList;

		public FixedChunkNativeArray<int> teamIdList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> posList;

		public FixedChunkNativeArray<global::Unity.Mathematics.quaternion> rotList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> oldPosList;

		public FixedChunkNativeArray<global::Unity.Mathematics.quaternion> oldRotList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> oldSlowPosList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> localPosList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> basePosList;

		public FixedChunkNativeArray<global::Unity.Mathematics.quaternion> baseRotList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> snapBasePosList;

		public FixedChunkNativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> oldBasePosList;

		public FixedChunkNativeArray<global::Unity.Mathematics.quaternion> oldBaseRotList;

		public FixedChunkNativeArray<float> depthList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> radiusList;

		public FixedChunkNativeArray<int> restoreTransformIndexList;

		public FixedChunkNativeArray<int> transformIndexList;

		public FixedChunkNativeArray<float> frictionList;

		public FixedChunkNativeArray<float> staticFrictionList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> velocityList;

		public FixedChunkNativeArray<int> collisionLinkIdList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> collisionNormalList;

		private FixedChunkNativeArray<global::Unity.Mathematics.float3> nextPos0List;

		private FixedChunkNativeArray<global::Unity.Mathematics.float3> nextPos1List;

		private int nextPosSwitch;

		private FixedChunkNativeArray<global::Unity.Mathematics.quaternion> nextRot0List;

		private FixedChunkNativeArray<global::Unity.Mathematics.quaternion> nextRot1List;

		private int nextRotSwitch;

		private int colliderCount;

		public int Count
		{
			get
			{
				FixedChunkNativeArray<ParticleFlag> fixedChunkNativeArray = flagList;
				if (fixedChunkNativeArray == null)
				{
					return 0;
				}
				int count = fixedChunkNativeArray.Count;
				return (count + -1) & ~((int)((uint)(count + -1) >> 31 << 31) >> 31);
			}
		}

		public int Length => flagList?.Length ?? 0;

		public int ColliderCount => colliderCount;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> InNextPosList => (nextPosSwitch != 0) ? nextPos1List : nextPos0List;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> OutNextPosList => (nextPosSwitch != 0) ? nextPos0List : nextPos1List;

		public FixedChunkNativeArray<global::Unity.Mathematics.quaternion> InNextRotList => (nextRotSwitch != 0) ? nextRot1List : nextRot0List;

		public FixedChunkNativeArray<global::Unity.Mathematics.quaternion> OutNextRotList => (nextRotSwitch != 0) ? nextRot0List : nextRot1List;

		public override void Create()
		{
			flagList = new FixedChunkNativeArray<ParticleFlag>();
			teamIdList = new FixedChunkNativeArray<int>();
			posList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			rotList = new FixedChunkNativeArray<global::Unity.Mathematics.quaternion>();
			oldPosList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			oldRotList = new FixedChunkNativeArray<global::Unity.Mathematics.quaternion>();
			oldSlowPosList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			localPosList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			basePosList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			baseRotList = new FixedChunkNativeArray<global::Unity.Mathematics.quaternion>();
			snapBasePosList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			snapBaseRotList = new FixedChunkNativeArray<global::Unity.Mathematics.quaternion>();
			oldBasePosList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			oldBaseRotList = new FixedChunkNativeArray<global::Unity.Mathematics.quaternion>();
			depthList = new FixedChunkNativeArray<float>();
			radiusList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			restoreTransformIndexList = new FixedChunkNativeArray<int>();
			transformIndexList = new FixedChunkNativeArray<int>();
			frictionList = new FixedChunkNativeArray<float>();
			staticFrictionList = new FixedChunkNativeArray<float>();
			velocityList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			collisionLinkIdList = new FixedChunkNativeArray<int>();
			collisionNormalList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			nextPos0List = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			nextPos1List = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			nextRot0List = new FixedChunkNativeArray<global::Unity.Mathematics.quaternion>();
			nextRot1List = new FixedChunkNativeArray<global::Unity.Mathematics.quaternion>();
			SetEnable(CreateParticle(2u, 0, default, global::Unity.Mathematics.quaternion.identity, 0f, new global::Unity.Mathematics.float3
			{
				x = 1f,
				y = 1f,
				z = 1f
			}, default), sw: false, null, null, null);
		}

		public override void Dispose()
		{
			FixedChunkNativeArray<ParticleFlag> fixedChunkNativeArray = flagList;
			if (fixedChunkNativeArray != null)
			{
				fixedChunkNativeArray.Dispose();
				teamIdList.Dispose();
				posList.Dispose();
				rotList.Dispose();
				oldPosList.Dispose();
				oldRotList.Dispose();
				oldSlowPosList.Dispose();
				localPosList.Dispose();
				basePosList.Dispose();
				baseRotList.Dispose();
				snapBasePosList.Dispose();
				snapBaseRotList.Dispose();
				oldBasePosList.Dispose();
				oldBaseRotList.Dispose();
				depthList.Dispose();
				radiusList.Dispose();
				restoreTransformIndexList.Dispose();
				transformIndexList.Dispose();
				frictionList.Dispose();
				staticFrictionList.Dispose();
				velocityList.Dispose();
				collisionLinkIdList.Dispose();
				collisionNormalList.Dispose();
				nextPos0List.Dispose();
				nextPos1List.Dispose();
				nextRot0List.Dispose();
				nextRot1List.Dispose();
			}
		}

		public ChunkData CreateParticle(uint flag, int team, global::Unity.Mathematics.float3 wpos, global::Unity.Mathematics.quaternion wrot, float depth, global::Unity.Mathematics.float3 radius, global::Unity.Mathematics.float3 targetLocalPos)
		{
			uint[] flags = new uint[1] { flag | 1 };
			ParticleFlag particleFlag = default;
			particleFlag = new ParticleFlag(flags);
			ChunkData result = flagList.Add(particleFlag);
			ChunkData chunkData = teamIdList.Add(team);
			ChunkData chunkData2 = posList.Add(wpos);
			ChunkData chunkData3 = rotList.Add(wrot);
			ChunkData chunkData4 = oldPosList.Add(wpos);
			ChunkData chunkData5 = oldRotList.Add(wrot);
			ChunkData chunkData6 = oldSlowPosList.Add(wpos);
			ChunkData chunkData7 = localPosList.Add(targetLocalPos);
			ChunkData chunkData8 = basePosList.Add(wpos);
			ChunkData chunkData9 = baseRotList.Add(wrot);
			ChunkData chunkData10 = snapBasePosList.Add(wpos);
			ChunkData chunkData11 = snapBaseRotList.Add(wrot);
			ChunkData chunkData12 = oldBasePosList.Add(wpos);
			ChunkData chunkData13 = oldBaseRotList.Add(wrot);
			ChunkData chunkData14 = depthList.Add(depth);
			ChunkData chunkData15 = radiusList.Add(radius);
			ChunkData chunkData16 = frictionList.Add(0f);
			ChunkData chunkData17 = staticFrictionList.Add(0f);
			ChunkData chunkData18 = velocityList.Add(default);
			ChunkData chunkData19 = collisionLinkIdList.Add(0);
			ChunkData chunkData20 = collisionNormalList.Add(default);
			ChunkData chunkData21 = nextPos0List.Add(default);
			ChunkData chunkData22 = nextPos1List.Add(default);
			ChunkData chunkData23 = nextRot0List.Add(global::Unity.Mathematics.quaternion.identity);
			ChunkData chunkData24 = nextRot1List.Add(global::Unity.Mathematics.quaternion.identity);
			ChunkData chunkData25 = restoreTransformIndexList.Add(-1);
			ChunkData chunkData26 = transformIndexList.Add(-1);
			if (((particleFlag.flag >> 4) & 1) << 4 != 0)
			{
				colliderCount++;
			}
			return result;
		}

		public ChunkData CreateParticle(int team, int count, global::System.Func<int, uint> funcFlag, global::System.Func<int, global::Unity.Mathematics.float3> funcWpos, global::System.Func<int, global::Unity.Mathematics.quaternion> funcWrot, global::System.Func<int, float> funcDepth, global::System.Func<int, global::Unity.Mathematics.float3> funcRadius, global::System.Func<int, global::Unity.Mathematics.float3> funcTargetLocalPos)
		{
			ChunkData chunkData = flagList.AddChunk(count);
			ChunkData chunkData2 = teamIdList.AddChunk(count);
			ChunkData chunkData3 = posList.AddChunk(count);
			ChunkData chunkData4 = rotList.AddChunk(count);
			ChunkData chunkData5 = oldPosList.AddChunk(count);
			ChunkData chunkData6 = oldRotList.AddChunk(count);
			ChunkData chunkData7 = oldSlowPosList.AddChunk(count);
			ChunkData chunkData8 = localPosList.AddChunk(count);
			ChunkData chunkData9 = basePosList.AddChunk(count);
			ChunkData chunkData10 = baseRotList.AddChunk(count);
			ChunkData chunkData11 = snapBasePosList.AddChunk(count);
			ChunkData chunkData12 = snapBaseRotList.AddChunk(count);
			ChunkData chunkData13 = oldBasePosList.AddChunk(count);
			ChunkData chunkData14 = oldBaseRotList.AddChunk(count);
			ChunkData chunkData15 = depthList.AddChunk(count);
			ChunkData chunkData16 = radiusList.AddChunk(count);
			ChunkData chunkData17 = frictionList.AddChunk(count);
			ChunkData chunkData18 = staticFrictionList.AddChunk(count);
			ChunkData chunkData19 = velocityList.AddChunk(count);
			ChunkData chunkData20 = collisionLinkIdList.AddChunk(count);
			ChunkData chunkData21 = collisionNormalList.AddChunk(count);
			ChunkData chunkData22 = nextPos0List.AddChunk(count);
			ChunkData chunkData23 = nextPos1List.AddChunk(count);
			ChunkData chunkData24 = nextRot0List.AddChunk(count);
			ChunkData chunkData25 = nextRot1List.AddChunk(count);
			ChunkData chunkData26 = restoreTransformIndexList.AddChunk(count);
			ChunkData chunkData27 = transformIndexList.AddChunk(count);
			teamIdList.Fill(chunkData, team);
			nextRot0List.Fill(chunk: chunkData, data: global::Unity.Mathematics.quaternion.identity);
			nextRot1List.Fill(chunk: chunkData, data: global::Unity.Mathematics.quaternion.identity);
			if (count >= 1)
			{
				ParticleFlag particleFlag = default;
				int num = 0;
				while (true)
				{
					float x = global::Unity.Mathematics.quaternion.identity.value.x;
					float y = global::Unity.Mathematics.quaternion.identity.value.y;
					float z = global::Unity.Mathematics.quaternion.identity.value.z;
					float w = global::Unity.Mathematics.quaternion.identity.value.w;
					uint num2 = ((funcFlag == null) ? 1u : (funcFlag(num) | 1));
					particleFlag = new ParticleFlag(num2);
					float z2;
					float y3;
					float x3;
					if (funcWpos != null)
					{
						global::Unity.Mathematics.float3 float5 = funcWpos(num);
						float x2 = float5.x;
						float y2 = float5.y;
						z2 = float5.z;
						y3 = y2;
						x3 = x2;
					}
					else
					{
						x3 = 0f;
						y3 = 0f;
						z2 = 0f;
					}
					if (funcWrot != null)
					{
						global::Unity.Mathematics.quaternion quaternion2 = funcWrot(num);
						float x4 = quaternion2.value.x;
						float y4 = quaternion2.value.y;
						float z3 = quaternion2.value.z;
						w = quaternion2.value.w;
						z = z3;
						y = y4;
						x = x4;
					}
					float z4;
					float y6;
					float x6;
					float value;
					if (funcTargetLocalPos != null)
					{
						global::Unity.Mathematics.float3 float6 = funcTargetLocalPos(num);
						if (funcDepth != null)
						{
							float x5 = float6.x;
							float y5 = float6.y;
							z4 = float6.z;
							y6 = y5;
							x6 = x5;
							value = funcDepth(num);
							goto IL_063e;
						}
						float x7 = float6.x;
						float y7 = float6.y;
						float z5 = float6.z;
						value = 0f;
						z4 = z5;
						y6 = y7;
						x6 = x7;
					}
					else
					{
						if (funcDepth != null)
						{
							x6 = 0f;
							y6 = 0f;
							z4 = 0f;
							value = funcDepth(num);
							goto IL_063e;
						}
						x6 = 0f;
						y6 = 0f;
						z4 = 0f;
						value = 0f;
					}
					IL_063e:
					float z6;
					float y9;
					float x9;
					if (funcRadius != null)
					{
						global::Unity.Mathematics.float3 float7 = funcRadius(num);
						float x8 = float7.x;
						float y8 = float7.y;
						z6 = float7.z;
						y9 = y8;
						x9 = x8;
					}
					else
					{
						x9 = 0f;
						y9 = 0f;
						z6 = 0f;
					}
					flagList[chunkData.startIndex + num] = particleFlag;
					posList[chunkData.startIndex + num] = new global::Unity.Mathematics.float3
					{
						x = x3,
						y = y3,
						z = z2
					};
					rotList[chunkData.startIndex + num] = new global::Unity.Mathematics.quaternion
					{
						value = 
						{
							x = x,
							y = y,
							z = z,
							w = w
						}
					};
					oldPosList[chunkData.startIndex + num] = new global::Unity.Mathematics.float3
					{
						x = x3,
						y = y3,
						z = z2
					};
					oldRotList[chunkData.startIndex + num] = new global::Unity.Mathematics.quaternion
					{
						value = 
						{
							x = x,
							y = y,
							z = z,
							w = w
						}
					};
					oldSlowPosList[chunkData.startIndex + num] = new global::Unity.Mathematics.float3
					{
						x = x3,
						y = y3,
						z = z2
					};
					localPosList[chunkData.startIndex + num] = new global::Unity.Mathematics.float3
					{
						x = x6,
						y = y6,
						z = z4
					};
					basePosList[chunkData.startIndex + num] = new global::Unity.Mathematics.float3
					{
						x = x3,
						y = y3,
						z = z2
					};
					baseRotList[chunkData.startIndex + num] = new global::Unity.Mathematics.quaternion
					{
						value = 
						{
							x = x,
							y = y,
							z = z,
							w = w
						}
					};
					snapBasePosList[chunkData.startIndex + num] = new global::Unity.Mathematics.float3
					{
						x = x3,
						y = y3,
						z = z2
					};
					snapBaseRotList[chunkData.startIndex + num] = new global::Unity.Mathematics.quaternion
					{
						value = 
						{
							x = x,
							y = y,
							z = z,
							w = w
						}
					};
					oldBasePosList[chunkData.startIndex + num] = new global::Unity.Mathematics.float3
					{
						x = x3,
						y = y3,
						z = z2
					};
					oldBaseRotList[chunkData.startIndex + num] = new global::Unity.Mathematics.quaternion
					{
						value = 
						{
							x = x,
							y = y,
							z = z,
							w = w
						}
					};
					depthList[chunkData.startIndex + num] = value;
					radiusList[chunkData.startIndex + num] = new global::Unity.Mathematics.float3
					{
						x = x9,
						y = y9,
						z = z6
					};
					restoreTransformIndexList[chunkData.startIndex + num] = -1;
					transformIndexList[chunkData.startIndex + num] = -1;
					if (((particleFlag.flag >> 4) & 1) << 4 != 0)
					{
						colliderCount++;
					}
					if (count == num + 1)
					{
						break;
					}
					num++;
				}
				return chunkData;
			}
			return chunkData;
		}

		public void RemoveParticle(ChunkData c)
		{
			FixedChunkNativeArray<ParticleFlag> fixedChunkNativeArray = flagList;
			int num;
			if (c.dataLength < 1)
			{
				num = ((fixedChunkNativeArray == null) ? 1 : 0) & 1;
			}
			else
			{
				bool flag = fixedChunkNativeArray == null;
				int startIndex = c.startIndex;
				int num2 = c.dataLength;
				int num3 = startIndex;
				bool flag2 = flag;
				while (true)
				{
					if (flag2)
					{
						throw new global::System.NullReferenceException();
					}
					if (((fixedChunkNativeArray[num3].flag >> 4) & 1) << 4 != 0)
					{
						colliderCount += -1;
					}
					fixedChunkNativeArray = flagList;
					if (num2 == 1)
					{
						break;
					}
					bool flag3 = fixedChunkNativeArray == null;
					int num4 = num3 + 1;
					num2 += -1;
					num3 = num4;
					flag2 = flag3;
				}
				num = ((fixedChunkNativeArray == null) ? 1 : 0) & 1;
			}
			if (num != 0)
			{
				throw new global::System.NullReferenceException();
			}
			fixedChunkNativeArray.RemoveChunk(c);
			teamIdList.RemoveChunk(c);
			posList.RemoveChunk(c);
			rotList.RemoveChunk(c);
			oldPosList.RemoveChunk(c);
			oldRotList.RemoveChunk(c);
			oldSlowPosList.RemoveChunk(c);
			localPosList.RemoveChunk(c);
			basePosList.RemoveChunk(c);
			baseRotList.RemoveChunk(c);
			snapBasePosList.RemoveChunk(c);
			snapBaseRotList.RemoveChunk(c);
			oldBasePosList.RemoveChunk(c);
			oldBaseRotList.RemoveChunk(c);
			depthList.RemoveChunk(c);
			radiusList.RemoveChunk(c);
			frictionList.RemoveChunk(c);
			staticFrictionList.RemoveChunk(c);
			velocityList.RemoveChunk(c);
			collisionLinkIdList.RemoveChunk(c);
			collisionNormalList.RemoveChunk(c);
			nextPos0List.RemoveChunk(c);
			nextPos1List.RemoveChunk(c);
			nextRot0List.RemoveChunk(c);
			nextRot1List.RemoveChunk(c);
			restoreTransformIndexList.RemoveChunk(c);
			transformIndexList.RemoveChunk(c);
		}

		public void SetEnable(ChunkData c, bool sw, global::System.Func<int, global::UnityEngine.Transform> funcTarget, global::System.Func<int, global::Unity.Mathematics.float3> funcLpos, global::System.Func<int, global::Unity.Mathematics.quaternion> funcLrot)
		{
			if (c.dataLength < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				ParticleFlag particleFlag = flagList[c.startIndex + num];
				int flag;
				if (sw)
				{
					if (funcTarget == null)
					{
						flag = (int)((byte)((sw ? 1 : 0) & 1) | (particleFlag.flag >> 1 << 1) | 0x2000000);
					}
					else
					{
						global::UnityEngine.Transform transform = funcTarget(num);
						if (!(transform != null))
						{
							flag = (int)((byte)((sw ? 1 : 0) & 1) | (particleFlag.flag >> 1 << 1) | 0x2000000);
						}
						else
						{
							if (((particleFlag.flag >> 12) & 7) << 12 != 0 && transformIndexList[c.startIndex + num] == -1)
							{
								int num2 = manager.Bone.AddBone(transform, (((particleFlag.flag >> 17) & 1) << 17 == 0) ? (-1) : (c.startIndex + num), (byte)((particleFlag.flag >> 20) & 1) != 0);
								transformIndexList[c.startIndex + num] = num2;
								if (((particleFlag.flag >> 19) & 1) << 19 != 0)
								{
									manager.Bone.ChangeUnityPhysicsCount(num2, sw: true);
								}
							}
							if (((particleFlag.flag >> 18) & 1) << 18 != 0)
							{
								if (restoreTransformIndexList[c.startIndex + num] != -1)
								{
									flag = (int)((byte)((sw ? 1 : 0) & 1) | (particleFlag.flag >> 1 << 1) | 0x2000000);
									goto IL_0a46;
								}
								float z;
								float y2;
								float x2;
								if (funcLpos != null)
								{
									global::Unity.Mathematics.float3 float5 = funcLpos(num);
									float x = float5.x;
									float y = float5.y;
									z = float5.z;
									y2 = y;
									x2 = x;
								}
								else
								{
									x2 = 0f;
									y2 = 0f;
									z = 0f;
								}
								float w;
								float z3;
								float y4;
								float x4;
								if (funcLrot != null)
								{
									global::Unity.Mathematics.quaternion quaternion2 = funcLrot(num);
									float x3 = quaternion2.value.x;
									float y3 = quaternion2.value.y;
									float z2 = quaternion2.value.z;
									w = quaternion2.value.w;
									z3 = z2;
									y4 = y3;
									x4 = x3;
								}
								else
								{
									x4 = global::Unity.Mathematics.quaternion.identity.value.x;
									y4 = global::Unity.Mathematics.quaternion.identity.value.y;
									z3 = global::Unity.Mathematics.quaternion.identity.value.z;
									w = global::Unity.Mathematics.quaternion.identity.value.w;
								}
								MagicaPhysicsManager magicaPhysicsManager = manager;
								FixedChunkNativeArray<int> fixedChunkNativeArray = restoreTransformIndexList;
								int value = magicaPhysicsManager.Bone.AddRestoreBone(boneIndex: transformIndexList[c.startIndex + num], target: transform, lpos: new global::Unity.Mathematics.float3
								{
									x = x2,
									y = y2,
									z = z
								}, lrot: new global::Unity.Mathematics.quaternion
								{
									value = 
									{
										x = x4,
										y = y4,
										z = z3,
										w = w
									}
								});
								fixedChunkNativeArray[c.startIndex + num] = value;
							}
							flag = (int)((byte)((sw ? 1 : 0) & 1) | (particleFlag.flag >> 1 << 1) | 0x2000000);
						}
					}
				}
				else
				{
					if (((particleFlag.flag >> 18) & 1) << 18 != 0)
					{
						int num3 = restoreTransformIndexList[c.startIndex + num];
						if ((uint)num3 >> 31 << 31 == 0)
						{
							manager.Bone.RemoveRestoreBone(num3);
							restoreTransformIndexList[c.startIndex + num] = -1;
						}
					}
					if (((particleFlag.flag >> 12) & 7) << 12 == 0)
					{
						flag = (int)((byte)((sw ? 1 : 0) & 1) | (particleFlag.flag >> 1 << 1));
					}
					else
					{
						int num4 = transformIndexList[c.startIndex + num];
						if ((uint)num4 >> 31 << 31 != 0)
						{
							flag = (int)((byte)((sw ? 1 : 0) & 1) | (particleFlag.flag >> 1 << 1));
						}
						else
						{
							if (((particleFlag.flag >> 19) & 1) << 19 != 0)
							{
								manager.Bone.ChangeUnityPhysicsCount(num4, sw: false);
							}
							bool flag2 = manager.Bone.RemoveBone(num4, (((particleFlag.flag >> 17) & 1) << 17 == 0) ? (-1) : (c.startIndex + num));
							transformIndexList[c.startIndex + num] = -1;
							flag = (int)((byte)((sw ? 1 : 0) & 1) | (particleFlag.flag >> 1 << 1));
						}
					}
				}
				IL_0a46:
				flagList[c.startIndex + num] = new ParticleFlag
				{
					flag = (uint)flag
				};
				if (c.dataLength == num + 1)
				{
					break;
				}
				num++;
			}
		}

		public void SetRadius(int index, global::Unity.Mathematics.float3 radius)
		{
			radiusList[index] = radius;
		}

		public void SetLocalPos(int index, global::UnityEngine.Vector3 lpos)
		{
			localPosList[index] = lpos;
		}

		public bool IsValid(int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				FixedChunkNativeArray<ParticleFlag> fixedChunkNativeArray = flagList;
				if (fixedChunkNativeArray != null)
				{
					if (fixedChunkNativeArray.Length <= index)
					{
						return false;
					}
					return (byte)(fixedChunkNativeArray[index].flag & 1) != 0;
				}
				if ((uint)index >> 31 << 31 != 0)
				{
					throw new global::System.NullReferenceException();
				}
				return false;
			}
			return false;
		}

		public int GetTeamId(int index)
		{
			return teamIdList[index];
		}

		public void ResetFuturePredictionTransform(int index)
		{
			int num = transformIndexList[index];
			if ((uint)num >> 31 << 31 == 0)
			{
				manager.Bone.ResetFuturePrediction(num);
			}
		}

		public void ResetFuturePredictionTransform(ChunkData c)
		{
			if (c.dataLength < 1)
			{
				return;
			}
			int startIndex = c.startIndex;
			int num = c.dataLength;
			int num2 = startIndex;
			while (true)
			{
				ResetFuturePredictionTransform(num2);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void SwitchingNextPosList()
		{
			int num = nextPosSwitch;
			nextPosSwitch = num + 1 - (int)((uint)((num + 1 >= 0) ? (num + 1) : (num + 2)) >> 1 << 1);
		}

		public void SwitchingNextRotList()
		{
			int num = nextRotSwitch;
			nextRotSwitch = num + 1 - (int)((uint)((num + 1 >= 0) ? (num + 1) : (num + 2)) >> 1 << 1);
		}

		public void UpdateBoneToParticle()
		{
			if (Count != 0)
			{
				FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager.Team.teamDataList;
				MagicaPhysicsManager magicaPhysicsManager = manager;
				if (magicaPhysicsManager is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamData = teamDataList.ToJobArray();
				FixedNativeList<PhysicsManagerTeamData.WorldInfluence> teamWorldInfluenceList = magicaPhysicsManager.Team.teamWorldInfluenceList;
				FixedChunkNativeArray<ParticleFlag> fixedChunkNativeArray = flagList;
				if (fixedChunkNativeArray == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<float> fixedChunkNativeArray2 = depthList;
				if (fixedChunkNativeArray2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<int> fixedChunkNativeArray3 = transformIndexList;
				if (fixedChunkNativeArray3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray4 = localPosList;
				if (fixedChunkNativeArray4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<int> fixedChunkNativeArray5 = teamIdList;
				if (fixedChunkNativeArray5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray6 = velocityList;
				if (fixedChunkNativeArray6 == null)
				{
					throw new global::System.NullReferenceException();
				}
				MagicaPhysicsManager magicaPhysicsManager2 = manager;
				if (magicaPhysicsManager2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.WorldInfluence> teamWorldInfluenceList2 = teamWorldInfluenceList.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray = fixedChunkNativeArray4.ToJobArray();
				global::Unity.Collections.NativeArray<int> nativeArray2 = fixedChunkNativeArray5.ToJobArray();
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> nativeArray3 = fixedChunkNativeArray.ToJobArray();
				global::Unity.Collections.NativeArray<float> nativeArray4 = fixedChunkNativeArray2.ToJobArray();
				global::Unity.Collections.NativeArray<int> nativeArray5 = fixedChunkNativeArray3.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray6 = fixedChunkNativeArray6.ToJobArray();
				FixedNativeList<global::Unity.Mathematics.float3> bonePosList = magicaPhysicsManager2.Bone.bonePosList;
				MagicaPhysicsManager magicaPhysicsManager3 = manager;
				if (magicaPhysicsManager3 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList2 = bonePosList.ToJobArray();
				FixedNativeList<global::Unity.Mathematics.quaternion> boneRotList = magicaPhysicsManager3.Bone.boneRotList;
				MagicaPhysicsManager magicaPhysicsManager4 = manager;
				if (magicaPhysicsManager4 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList2 = boneRotList.ToJobArray();
				FixedNativeList<global::Unity.Mathematics.float3> boneSclList = magicaPhysicsManager4.Bone.boneSclList;
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray7 = posList;
				if (fixedChunkNativeArray7 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray8 = oldPosList;
				if (fixedChunkNativeArray8 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> fixedChunkNativeArray9 = oldRotList;
				if (fixedChunkNativeArray9 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray10 = oldSlowPosList;
				if (fixedChunkNativeArray10 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> fixedChunkNativeArray11 = rotList;
				if (fixedChunkNativeArray11 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray12 = snapBasePosList;
				if (fixedChunkNativeArray12 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> fixedChunkNativeArray13 = snapBaseRotList;
				if (fixedChunkNativeArray13 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray14 = oldBasePosList;
				if (fixedChunkNativeArray14 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> fixedChunkNativeArray15 = oldBaseRotList;
				if (fixedChunkNativeArray15 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray16 = ((nextPosSwitch != 0) ? nextPos1List : nextPos0List);
				if (fixedChunkNativeArray16 == null)
				{
					throw new global::System.NullReferenceException();
				}
				MagicaPhysicsManager magicaPhysicsManager5 = manager;
				if (magicaPhysicsManager5 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList2 = boneSclList.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray7 = fixedChunkNativeArray7.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray8 = fixedChunkNativeArray8.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray9 = fixedChunkNativeArray9.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray10 = fixedChunkNativeArray10.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray11 = fixedChunkNativeArray11.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray12 = fixedChunkNativeArray12.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray13 = fixedChunkNativeArray13.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray14 = fixedChunkNativeArray14.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray15 = fixedChunkNativeArray15.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = fixedChunkNativeArray16.ToJobArray();
				magicaPhysicsManager5.Compute.MasterJob = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager.Particle.flagList?.Length ?? 0, dependsOn: manager.Compute.MasterJob, jobData: new CopyBoneToParticleJob
				{
					teamData = teamData,
					teamWorldInfluenceList = teamWorldInfluenceList2,
					flagList = nativeArray3,
					depthList = nativeArray4,
					transformIndexList = nativeArray5,
					localPosList = nativeArray,
					teamIdList = nativeArray2,
					velocityList = nativeArray6,
					bonePosList = bonePosList2,
					boneRotList = boneRotList2,
					boneSclList = boneSclList2,
					posList = nativeArray7,
					oldPosList = nativeArray8,
					oldRotList = nativeArray9,
					oldSlowPosList = nativeArray10,
					rotList = nativeArray11,
					snapBasePosList = nativeArray12,
					snapBaseRotList = nativeArray13,
					oldBasePosList = nativeArray14,
					oldBaseRotList = nativeArray15,
					nextPosList = nextPosList
				}, innerloopBatchCount: 64);
			}
		}

		public void UpdateResetParticle()
		{
			if (Count != 0)
			{
				FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager.Team.teamDataList;
				FixedChunkNativeArray<ParticleFlag> fixedChunkNativeArray = flagList;
				if (fixedChunkNativeArray == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<int> fixedChunkNativeArray2 = teamIdList;
				if (fixedChunkNativeArray2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray3 = snapBasePosList;
				if (fixedChunkNativeArray3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> fixedChunkNativeArray4 = snapBaseRotList;
				if (fixedChunkNativeArray4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray5 = basePosList;
				if (fixedChunkNativeArray5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> fixedChunkNativeArray6 = baseRotList;
				if (fixedChunkNativeArray6 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray7 = oldBasePosList;
				if (fixedChunkNativeArray7 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> fixedChunkNativeArray8 = oldBaseRotList;
				if (fixedChunkNativeArray8 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray9 = posList;
				if (fixedChunkNativeArray9 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> fixedChunkNativeArray10 = rotList;
				if (fixedChunkNativeArray10 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray11 = oldPosList;
				if (fixedChunkNativeArray11 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> fixedChunkNativeArray12 = oldRotList;
				if (fixedChunkNativeArray12 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray13 = oldSlowPosList;
				if (fixedChunkNativeArray13 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray14 = velocityList;
				if (fixedChunkNativeArray14 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray15 = ((nextPosSwitch != 0) ? nextPos1List : nextPos0List);
				if (fixedChunkNativeArray15 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> fixedChunkNativeArray16 = ((nextRotSwitch != 0) ? nextRot1List : nextRot0List);
				if (fixedChunkNativeArray16 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray17 = localPosList;
				if (fixedChunkNativeArray17 == null)
				{
					throw new global::System.NullReferenceException();
				}
				MagicaPhysicsManager magicaPhysicsManager = manager;
				if (magicaPhysicsManager is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamData = teamDataList.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = fixedChunkNativeArray15.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList = fixedChunkNativeArray16.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray = fixedChunkNativeArray17.ToJobArray();
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> nativeArray2 = fixedChunkNativeArray.ToJobArray();
				global::Unity.Collections.NativeArray<int> nativeArray3 = fixedChunkNativeArray2.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray4 = fixedChunkNativeArray3.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray5 = fixedChunkNativeArray4.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray6 = fixedChunkNativeArray5.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray7 = fixedChunkNativeArray6.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray8 = fixedChunkNativeArray7.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray9 = fixedChunkNativeArray8.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray10 = fixedChunkNativeArray9.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray11 = fixedChunkNativeArray10.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray12 = fixedChunkNativeArray11.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray13 = fixedChunkNativeArray12.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray14 = fixedChunkNativeArray13.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray15 = fixedChunkNativeArray14.ToJobArray();
				magicaPhysicsManager.Compute.MasterJob = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager.Particle.flagList?.Length ?? 0, dependsOn: manager.Compute.MasterJob, jobData: new ResetParticleJob
				{
					teamData = teamData,
					flagList = nativeArray2,
					teamIdList = nativeArray3,
					snapBasePosList = nativeArray4,
					snapBaseRotList = nativeArray5,
					basePosList = nativeArray6,
					baseRotList = nativeArray7,
					oldBasePosList = nativeArray8,
					oldBaseRotList = nativeArray9,
					posList = nativeArray10,
					rotList = nativeArray11,
					oldPosList = nativeArray12,
					oldRotList = nativeArray13,
					oldSlowPosList = nativeArray14,
					velocityList = nativeArray15,
					nextPosList = nextPosList,
					nextRotList = nextRotList,
					localPosList = nativeArray
				}, innerloopBatchCount: 64);
			}
		}

		public bool UpdateParticleToBone()
		{
			if (Count >= 1)
			{
				if (manager.Bone.writeBoneList.Count < 1)
				{
					return false;
				}
				FixedChunkNativeArray<ParticleFlag> fixedChunkNativeArray = flagList;
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray2 = posList;
				if (fixedChunkNativeArray2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> fixedChunkNativeArray3 = rotList;
				if (fixedChunkNativeArray3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				MagicaPhysicsManager magicaPhysicsManager = manager;
				if (magicaPhysicsManager is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> nativeArray = fixedChunkNativeArray.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray2 = fixedChunkNativeArray2.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nativeArray3 = fixedChunkNativeArray3.ToJobArray();
				ExNativeMultiHashMap<int, int> writeBoneParticleIndexMap = magicaPhysicsManager.Bone.writeBoneParticleIndexMap;
				MagicaPhysicsManager magicaPhysicsManager2 = manager;
				if (magicaPhysicsManager2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeParallelMultiHashMap<int, int> map = writeBoneParticleIndexMap.Map;
				FixedNativeList<int> writeBoneIndexList = magicaPhysicsManager2.Bone.writeBoneIndexList;
				MagicaPhysicsManager magicaPhysicsManager3 = manager;
				if (magicaPhysicsManager3 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<int> writeBoneIndexList2 = writeBoneIndexList.ToJobArray();
				FixedNativeList<global::Unity.Mathematics.float3> bonePosList = magicaPhysicsManager3.Bone.bonePosList;
				MagicaPhysicsManager magicaPhysicsManager4 = manager;
				if (magicaPhysicsManager4 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList2 = bonePosList.ToJobArray();
				FixedNativeList<global::Unity.Mathematics.quaternion> boneRotList = magicaPhysicsManager4.Bone.boneRotList;
				MagicaPhysicsManager magicaPhysicsManager5 = manager;
				if (magicaPhysicsManager5 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList2 = boneRotList.ToJobArray();
				PhysicsManagerCompute compute = magicaPhysicsManager5.Compute;
				FixedTransformAccessArray writeBoneList = manager.Bone.writeBoneList;
				MagicaPhysicsManager magicaPhysicsManager6 = manager;
				compute.MasterJob = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: writeBoneList.Length, dependsOn: magicaPhysicsManager6.Compute.MasterJob, jobData: new CopyParticleToBoneJob
				{
					flagList = nativeArray,
					posList = nativeArray2,
					rotList = nativeArray3,
					transformParticleIndexMap = map,
					writeBoneIndexList = writeBoneIndexList2,
					bonePosList = bonePosList2,
					boneRotList = boneRotList2
				}, innerloopBatchCount: 64);
				return true;
			}
			return false;
		}
	}
}
