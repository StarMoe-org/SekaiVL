using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class TriangleWorker : PhysicsManagerWorker
	{
		[global::System.SerializableAttribute]
		public struct TriangleRotationData
		{
			public int targetIndex;

			public int triangleCount;

			public int triangleStartIndex;

			public global::Unity.Mathematics.quaternion localRot;

			public bool IsValid()
			{
				return triangleCount > 0;
			}
		}

		public struct GroupData
		{
			public int teamId;

			public ChunkData triangleDataChunk;

			public ChunkData triangleIndexChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct TriangleRotationJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleWorker.TriangleRotationData> triangleDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> triangleIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleWorker.GroupData> groupList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			public unsafe void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if (!particleFlag.IsValid() || !particleFlag.IsFlag(1024u))
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				PhysicsManagerTeamData.TeamData* ptr = (PhysicsManagerTeamData.TeamData*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList) + *(int*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) * (uint)sizeof(PhysicsManagerTeamData.TeamData));
				uint flag = ptr->flag;
				if (((flag & 1) | (((flag >> 8) & 1) << 8)) != 1)
				{
					return;
				}
				short triangleWorkerGroupIndex = ptr->triangleWorkerGroupIndex;
				if ((uint)triangleWorkerGroupIndex >> 31 << 31 != 0)
				{
					return;
				}
				int startIndex = ptr->particleChunk.startIndex;
				float x = ptr->scaleDirection.x;
				float y = ptr->scaleDirection.y;
				float x2 = ptr->quaternionScale.x;
				float y2 = ptr->quaternionScale.y;
				float z = ptr->quaternionScale.z;
				float w = ptr->quaternionScale.w;
				if ((((flag >> 2) & 1) << 2 != 0 && particleFlag.IsKinematic()) || index - startIndex < 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupList);
				int startIndex2 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)triangleWorkerGroupIndex * (long)(uint)sizeof(GroupData)))->triangleDataChunk.startIndex;
				TriangleRotationData* ptr2 = (TriangleRotationData*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(triangleDataList) + (startIndex2 + (index - startIndex)) * (uint)sizeof(TriangleRotationData));
				int num = ptr2->triangleCount;
				if (num < 1)
				{
					return;
				}
				float x3 = ptr2->localRot.value.x;
				float y3 = ptr2->localRot.value.y;
				int targetIndex = ptr2->targetIndex;
				float z2 = ptr2->localRot.value.z;
				float w2 = ptr2->localRot.value.w;
				int num2 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)triangleWorkerGroupIndex * (long)(uint)sizeof(GroupData)))->triangleIndexChunk.startIndex + ptr2->triangleStartIndex;
				float num3 = 0f;
				float num4 = 0f;
				float num5 = 0f;
				float x4;
				float y4;
				float z3;
				float x5;
				float y5;
				float z4;
				float x6;
				float y6;
				float z5;
				while (true)
				{
					void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(triangleIndexList);
					int num6 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					int num7 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + ((num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					int num8 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + ((num2 + 2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
					x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num6 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num6 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num6 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num7 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					y5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num7 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					z4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num7 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					x6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num8 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					y6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num8 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num8 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					if (num == 1)
					{
						break;
					}
					int num9 = num2 + 3;
					int num10 = num + -1;
					float num11 = num3 + ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))));
					float num12 = num4 + ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))));
					num5 += ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))));
					num4 = num12;
					num3 = num11;
					num = num10;
					num2 = num9;
				}
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
				float x7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (targetIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (targetIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (targetIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				if (1 == 0)
				{
				}
				global::Unity.Mathematics.quaternion quaternion2 = global::Unity.Mathematics.quaternion.LookRotation(new global::Unity.Mathematics.float3
				{
					x = x * y * ((num3 + ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) * (1f / (float)global::System.Math.Sqrt((num4 + ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) * (num4 + ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) + ((num3 + ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) * (num3 + ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) + (num5 + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) * (num5 + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))))))),
					y = x * y * ((num5 + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) * (1f / (float)global::System.Math.Sqrt((num4 + ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) * (num4 + ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) + ((num3 + ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) * (num3 + ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) + (num5 + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) * (num5 + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))))))),
					z = x * y * ((num4 + ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) * (1f / (float)global::System.Math.Sqrt((num4 + ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) * (num4 + ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) + ((num3 + ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) * (num3 + ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) + (num5 + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)))))) * (num5 + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * (1f / (float)global::System.Math.Sqrt(((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) + (((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) * ((y5 - y4) * (z5 - z3) - (z4 - z3) * (y6 - y4)) + ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3)) * ((z4 - z3) * (x6 - x4) - (x5 - x4) * (z5 - z3))))))))))
				}, new global::Unity.Mathematics.float3
				{
					x = y * ((x8 - x7) * (1f / (float)global::System.Math.Sqrt((z7 - z6) * (z7 - z6) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7))))),
					y = y * ((y8 - y7) * (1f / (float)global::System.Math.Sqrt((z7 - z6) * (z7 - z6) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7))))),
					z = y * ((z7 - z6) * (1f / (float)global::System.Math.Sqrt((z7 - z6) * (z7 - z6) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))))
				});
				*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
				{
					value = 
					{
						x = x2 * x3 * quaternion2.value.w + (w * w2 * quaternion2.value.x + z * z2 * quaternion2.value.y) - y2 * y3 * quaternion2.value.z,
						y = y2 * y3 * quaternion2.value.w + (w * w2 * quaternion2.value.y + x2 * x3 * quaternion2.value.z) - z * z2 * quaternion2.value.x,
						z = z * z2 * quaternion2.value.w + (w * w2 * quaternion2.value.z + y2 * y3 * quaternion2.value.x) - x2 * x3 * quaternion2.value.y,
						w = w * w2 * quaternion2.value.w - (x2 * x3 * quaternion2.value.x + y2 * y3 * quaternion2.value.y) - z * z2 * quaternion2.value.z
					}
				};
			}
		}

		private FixedChunkNativeArray<TriangleRotationData> triangleDataList;

		private FixedChunkNativeArray<int> triangleIndexList;

		public FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			triangleDataList = new FixedChunkNativeArray<TriangleRotationData>();
			triangleIndexList = new FixedChunkNativeArray<int>();
			groupList = new FixedNativeList<GroupData>();
		}

		public override void Release()
		{
			triangleDataList.Dispose();
			triangleIndexList.Dispose();
			groupList.Dispose();
		}

		public int AddGroup(int teamId, TriangleRotationData[] dataArray, int[] indexArray)
		{
			if (dataArray != null)
			{
				if (indexArray == null)
				{
					return -1;
				}
				if (dataArray.Length == 0)
				{
					return -1;
				}
				if (indexArray.Length == 0)
				{
					return -1;
				}
				PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
				ChunkData triangleDataChunk = triangleDataList.AddChunk(dataArray.Length);
				ChunkData triangleIndexChunk = triangleIndexList.AddChunk(indexArray.Length);
				triangleDataList.ToJobArray().CopyFromFast(triangleDataChunk.startIndex, dataArray);
				triangleIndexList.ToJobArray().CopyFromFast(triangleIndexChunk.startIndex, indexArray);
				return groupList.Add(new GroupData
				{
					teamId = teamId,
					triangleDataChunk = triangleDataChunk,
					triangleIndexChunk = triangleIndexChunk
				});
			}
			return -1;
		}

		public override void RemoveGroup(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.triangleWorkerGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.triangleWorkerGroupIndex];
				triangleDataList.RemoveChunk(groupData.triangleDataChunk);
				triangleIndexList.RemoveChunk(groupData.triangleIndexChunk);
				groupList.Remove(teamData.triangleWorkerGroupIndex);
			}
		}

		public override void Warmup()
		{
		}

		public override global::Unity.Jobs.JobHandle PreUpdate(global::Unity.Jobs.JobHandle jobHandle)
		{
			return jobHandle;
		}

		public override global::Unity.Jobs.JobHandle PostUpdate(global::Unity.Jobs.JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			FixedChunkNativeArray<TriangleRotationData> fixedChunkNativeArray = triangleDataList;
			FixedChunkNativeArray<int> fixedChunkNativeArray2 = triangleIndexList;
			if (fixedChunkNativeArray2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedNativeList<GroupData> fixedNativeList = groupList;
			if (fixedNativeList == null)
			{
				throw new global::System.NullReferenceException();
			}
			MagicaPhysicsManager manager = Manager;
			if (manager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleWorker.TriangleRotationData> nativeArray = fixedChunkNativeArray.ToJobArray();
			global::Unity.Collections.NativeArray<int> nativeArray2 = fixedChunkNativeArray2.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleWorker.GroupData> nativeArray3 = fixedNativeList.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager.Team.teamDataList;
			MagicaPhysicsManager manager2 = Manager;
			if (manager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
			FixedChunkNativeArray<int> teamIdList = manager2.Particle.teamIdList;
			MagicaPhysicsManager manager3 = Manager;
			if (manager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> teamIdList2 = teamIdList.ToJobArray();
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = manager3.Particle.flagList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager4.Particle.posList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> rotList = manager5.Particle.rotList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList2 = rotList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager6.Particle.Length, jobData: new TriangleRotationJob
			{
				triangleDataList = nativeArray,
				triangleIndexList = nativeArray2,
				groupList = nativeArray3,
				teamDataList = teamDataList2,
				teamIdList = teamIdList2,
				flagList = flagList2,
				posList = posList2,
				rotList = rotList2
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
		}
	}
}
