using System;
using ReSekai.Decompiler;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class BaseSkinningWorker : PhysicsManagerWorker
	{
		[global::System.SerializableAttribute]
		public struct BaseSkinningData
		{
			public global::Unity.Mathematics.float3 localPos;

			public global::Unity.Mathematics.float3 localNor;

			public global::Unity.Mathematics.float3 localTan;

			public global::Unity.Mathematics.int4 boneIndices;

			public global::Unity.Mathematics.float4 weights;

			public short weightCount;

			public bool IsValid()
			{
				return weightCount > 0;
			}
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public int updateFixed;

			public ChunkData dataChunk;

			public ChunkData bindPoseChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct BaseSkinningJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.BaseSkinningWorker.GroupData> groupList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.BaseSkinningWorker.BaseSkinningData> dataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> bindPoseList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> skinningBoneList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList;

			public unsafe void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if (!particleFlag.IsValid() || particleFlag.IsCollider())
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if ((byte)(sbyte)((byte)((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag & (byte)1) == (byte)0)
				{
					return;
				}
				short baseSkinningGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->baseSkinningGroupIndex;
				if ((uint)baseSkinningGroupIndex >> 31 << 31 != 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupList);
				if (((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)baseSkinningGroupIndex * (long)(uint)sizeof(GroupData)))->active == 0)
				{
					return;
				}
				int startIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex;
				int startIndex2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->skinningBoneChunk.startIndex;
				int startIndex3 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)baseSkinningGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.startIndex;
				int updateFixed = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)baseSkinningGroupIndex * (long)(uint)sizeof(GroupData)))->updateFixed;
				int startIndex4 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)baseSkinningGroupIndex * (long)(uint)sizeof(GroupData)))->bindPoseChunk.startIndex;
				if (updateFixed == 0 && particleFlag.IsFixed())
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
				float x = ((BaseSkinningData*)((byte*)unsafeBufferPointerWithoutChecks4 + (index - startIndex + startIndex3) * (uint)sizeof(BaseSkinningData)))->localPos.x;
				float y = ((BaseSkinningData*)((byte*)unsafeBufferPointerWithoutChecks4 + (index - startIndex + startIndex3) * (uint)sizeof(BaseSkinningData)))->localPos.y;
				float z = ((BaseSkinningData*)((byte*)unsafeBufferPointerWithoutChecks4 + (index - startIndex + startIndex3) * (uint)sizeof(BaseSkinningData)))->localPos.z;
				float x2 = ((BaseSkinningData*)((byte*)unsafeBufferPointerWithoutChecks4 + (index - startIndex + startIndex3) * (uint)sizeof(BaseSkinningData)))->localNor.x;
				global::Unity.Mathematics.int4 boneIndices = ((BaseSkinningData*)((byte*)unsafeBufferPointerWithoutChecks4 + (index - startIndex + startIndex3) * (uint)sizeof(BaseSkinningData)))->boneIndices;
				global::Unity.Mathematics.float4 weights = ((BaseSkinningData*)((byte*)unsafeBufferPointerWithoutChecks4 + (index - startIndex + startIndex3) * (uint)sizeof(BaseSkinningData)))->weights;
				float w = ((BaseSkinningData*)((byte*)unsafeBufferPointerWithoutChecks4 + (index - startIndex + startIndex3) * (uint)sizeof(BaseSkinningData)))->weights.w;
				short weightCount = ((BaseSkinningData*)((byte*)unsafeBufferPointerWithoutChecks4 + (index - startIndex + startIndex3) * (uint)sizeof(BaseSkinningData)))->weightCount;
				if (weightCount < 1)
				{
					return;
				}
				int num2 = 0;
				float num3 = 0f;
				float num4 = 0f;
				float num5 = 0f;
				float num7;
				float x3;
				float y2;
				float z2;
				float x4;
				float y3;
				float x5;
				float y4;
				float z3;
				float z4;
				float w2;
				float x6;
				float y5;
				float z5;
				float x7;
				float y6;
				float z6;
				float x8;
				float y7;
				float z7;
				float x9;
				float y8;
				float z8;
				while (true)
				{
					int num6 = boneIndices[num2];
					num7 = weights[num2];
					void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bindPoseList);
					x3 = ((global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num6 + startIndex4) & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)))->c0.x;
					y2 = ((global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num6 + startIndex4) & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)))->c0.y;
					void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(skinningBoneList);
					z2 = ((global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num6 + startIndex4) & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)))->c0.z;
					int num8 = *(int*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num6 + startIndex2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneRotList);
					x4 = ((global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num6 + startIndex4) & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)))->c1.x;
					y3 = ((global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num6 + startIndex4) & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)))->c1.y;
					x5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (num8 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
					y4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (num8 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
					z3 = ((global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num6 + startIndex4) & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)))->c1.z;
					z4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (num8 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
					w2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (num8 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
					void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneSclList);
					x6 = ((global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num6 + startIndex4) & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)))->c2.x;
					y5 = ((global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num6 + startIndex4) & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)))->c2.y;
					z5 = ((global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num6 + startIndex4) & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)))->c2.z;
					x7 = ((global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num6 + startIndex4) & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)))->c3.x;
					y6 = ((global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num6 + startIndex4) & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)))->c3.y;
					z6 = ((global::Unity.Mathematics.float4x4*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num6 + startIndex4) & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4x4)))->c3.z;
					void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bonePosList);
					x8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					y7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					z7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					x9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					y8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					z8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					if (num2 + 1 >= weightCount)
					{
						break;
					}
					num2++;
					num3 += num7 * (x8 + ((x7 + (x3 * x + x4 * y + x6 * z)) * x9 + w2 * (y4 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) - z4 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) + (y4 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) - z4 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8))) + (y4 * (x5 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) - y4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) + (x5 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) - y4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9))) - z4 * (z4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) - x5 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) + (z4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) - x5 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8))))));
					num4 += num7 * (y7 + ((y6 + (y2 * x + y3 * y + y5 * z)) * y8 + w2 * (z4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) - x5 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) + (z4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) - x5 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8))) + (z4 * (y4 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) - z4 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) + (y4 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) - z4 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8))) - x5 * (x5 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) - y4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) + (x5 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) - y4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9))))));
					num5 += num7 * (z7 + ((z6 + (z2 * x + z3 * y + z5 * z)) * z8 + w2 * (x5 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) - y4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) + (x5 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) - y4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9))) + (x5 * (z4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) - x5 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) + (z4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) - x5 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8))) - y4 * (y4 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) - z4 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) + (y4 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) - z4 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8))))));
				}
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBasePosList) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num3 + num7 * (x8 + ((x7 + (x3 * x + x4 * y + x6 * z)) * x9 + w2 * (y4 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) - z4 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) + (y4 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) - z4 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8))) + (y4 * (x5 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) - y4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) + (x5 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) - y4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9))) - z4 * (z4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) - x5 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) + (z4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) - x5 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8)))))),
					y = num4 + num7 * (y7 + ((y6 + (y2 * x + y3 * y + y5 * z)) * y8 + w2 * (z4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) - x5 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) + (z4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) - x5 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8))) + (z4 * (y4 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) - z4 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) + (y4 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) - z4 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8))) - x5 * (x5 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) - y4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) + (x5 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) - y4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9)))))),
					z = num5 + num7 * (z7 + ((z6 + (z2 * x + z3 * y + z5 * z)) * z8 + w2 * (x5 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) - y4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) + (x5 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) - y4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9))) + (x5 * (z4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) - x5 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) + (z4 * ((x7 + (x3 * x + x4 * y + x6 * z)) * x9) - x5 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8))) - y4 * (y4 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) - z4 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8) + (y4 * ((z6 + (z2 * x + z3 * y + z5 * z)) * z8) - z4 * ((y6 + (y2 * x + y3 * y + y5 * z)) * y8))))))
				};
				global::ReSekai.Decompiler.Unrecovered.At(169175244uL);
				*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBaseRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
				{
					value = 
					{
						x = global::ReSekai.Decompiler.Unrecovered.Value<float>(169175256uL),
						y = global::ReSekai.Decompiler.Unrecovered.Value<float>(169175256uL),
						z = global::ReSekai.Decompiler.Unrecovered.Value<float>(169175256uL),
						w = global::ReSekai.Decompiler.Unrecovered.Value<float>(169175256uL)
					}
				};
			}
		}

		private FixedChunkNativeArray<BaseSkinningData> dataList;

		private FixedChunkNativeArray<global::Unity.Mathematics.float4x4> bindPoseList;

		public FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			groupList = new FixedNativeList<GroupData>();
			dataList = new FixedChunkNativeArray<BaseSkinningData>();
			bindPoseList = new FixedChunkNativeArray<global::Unity.Mathematics.float4x4>();
		}

		public override void Release()
		{
			groupList.Dispose();
			dataList.Dispose();
			bindPoseList.Dispose();
		}

		public int AddGroup(int teamId, bool active, bool updateFixed, BaseSkinningData[] skinningDataList, global::Unity.Mathematics.float4x4[] skinningBindPoseList)
		{
			ChunkData dataChunk = dataList.AddChunk(skinningDataList.Length);
			ChunkData bindPoseChunk = bindPoseList.AddChunk(skinningBindPoseList.Length);
			dataList.ToJobArray().CopyFromFast(dataChunk.startIndex, skinningDataList);
			bindPoseList.ToJobArray().CopyFromFast(bindPoseChunk.startIndex, skinningBindPoseList);
			FixedNativeList<GroupData> fixedNativeList = groupList;
			if (fixedNativeList == null)
			{
				throw new global::System.NullReferenceException();
			}
			return fixedNativeList.Add(new GroupData
			{
				teamId = teamId,
				active = (active ? 1 : 0),
				updateFixed = (updateFixed ? 1 : 0),
				dataChunk = dataChunk,
				bindPoseChunk = bindPoseChunk
			});
		}

		public override void RemoveGroup(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.baseSkinningGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.baseSkinningGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				bindPoseList.RemoveChunk(groupData.bindPoseChunk);
				groupList.Remove(teamData.baseSkinningGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool updateFixed)
		{
			PhysicsManagerTeamData.TeamData teamData = Manager.Team.teamDataList[teamId];
			if ((uint)teamData.baseSkinningGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.baseSkinningGroupIndex];
				groupList[teamData.baseSkinningGroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					active = groupData.active,
					updateFixed = (updateFixed ? 1 : 0),
					dataChunk = groupData.dataChunk,
					bindPoseChunk = groupData.bindPoseChunk
				};
			}
		}

		public override void Warmup()
		{
		}

		public override global::Unity.Jobs.JobHandle PreUpdate(global::Unity.Jobs.JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			FixedNativeList<GroupData> fixedNativeList = groupList;
			FixedChunkNativeArray<BaseSkinningData> fixedChunkNativeArray = dataList;
			if (fixedChunkNativeArray == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedChunkNativeArray<global::Unity.Mathematics.float4x4> fixedChunkNativeArray2 = bindPoseList;
			if (fixedChunkNativeArray2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			MagicaPhysicsManager manager = Manager;
			if (manager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.BaseSkinningWorker.GroupData> nativeArray = fixedNativeList.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.BaseSkinningWorker.BaseSkinningData> nativeArray2 = fixedChunkNativeArray.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4x4> nativeArray3 = fixedChunkNativeArray2.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager.Team.teamDataList;
			MagicaPhysicsManager manager2 = Manager;
			if (manager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
			FixedMultiNativeList<int> skinningBoneList = manager2.Team.skinningBoneList;
			MagicaPhysicsManager manager3 = Manager;
			if (manager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> skinningBoneList2 = skinningBoneList.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.float3> bonePosList = manager3.Bone.bonePosList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList2 = bonePosList.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.quaternion> boneRotList = manager4.Bone.boneRotList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList2 = boneRotList.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.float3> boneSclList = manager5.Bone.boneSclList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList2 = boneSclList.ToJobArray();
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = manager6.Particle.flagList;
			MagicaPhysicsManager manager7 = Manager;
			if (manager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
			FixedChunkNativeArray<int> teamIdList = manager7.Particle.teamIdList;
			MagicaPhysicsManager manager8 = Manager;
			if (manager8 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> teamIdList2 = teamIdList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> snapBasePosList = manager8.Particle.snapBasePosList;
			MagicaPhysicsManager manager9 = Manager;
			if (manager9 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList2 = snapBasePosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList = manager9.Particle.snapBaseRotList;
			MagicaPhysicsManager manager10 = Manager;
			if (manager10 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList2 = snapBaseRotList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager10.Particle.Length, jobData: new BaseSkinningJob
			{
				groupList = nativeArray,
				dataList = nativeArray2,
				bindPoseList = nativeArray3,
				teamDataList = teamDataList2,
				skinningBoneList = skinningBoneList2,
				bonePosList = bonePosList2,
				boneRotList = boneRotList2,
				boneSclList = boneSclList2,
				flagList = flagList2,
				teamIdList = teamIdList2,
				snapBasePosList = snapBasePosList2,
				snapBaseRotList = snapBaseRotList2
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
		}

		public override global::Unity.Jobs.JobHandle PostUpdate(global::Unity.Jobs.JobHandle jobHandle)
		{
			return jobHandle;
		}
	}
}
