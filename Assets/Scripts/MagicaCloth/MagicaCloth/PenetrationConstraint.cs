using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class PenetrationConstraint : PhysicsManagerConstraint
	{
		[global::System.SerializableAttribute]
		public struct PenetrationData
		{
			public short vertexIndex;

			public short colliderIndex;

			public global::Unity.Mathematics.float3 localPos;

			public global::Unity.Mathematics.float3 localDir;

			public float distance;

			public bool IsValid()
			{
				return (byte)(sbyte)((byte)(ushort)(short)((uint)(ushort)vertexIndex >> (0xF & 0xF)) ^ (byte)1) != 0;
			}
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public int mode;

			public float maxDepth;

			public CurveParam radius;

			public CurveParam distance;

			public ChunkData dataChunk;

			public ChunkData refDataChunk;

			public ChunkData bonePenetrationDataChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct PenetrationJob : global::Unity.Jobs.IJobParallelFor
		{
			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PenetrationConstraint.GroupData> groupList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PenetrationConstraint.PenetrationData> dataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ReferenceDataIndex> refDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePenetrationDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> transformIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> depthList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> colliderList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> skinningBoneList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> outNextPosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			public unsafe void Execute(int index)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(outNextPosList);
				float num = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float num2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				global::Unity.Mathematics.float3 float5 = *(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(global::Unity.Mathematics.float3));
				float num3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + index * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if (!particleFlag.IsValid() || particleFlag.IsFixed() || particleFlag.IsCollider())
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				PhysicsManagerTeamData.TeamData* ptr = (PhysicsManagerTeamData.TeamData*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList) + *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) * (uint)sizeof(PhysicsManagerTeamData.TeamData));
				if ((byte)(sbyte)((byte)ptr->flag & (byte)1) == (byte)0)
				{
					return;
				}
				short penetrationGroupIndex = ptr->penetrationGroupIndex;
				if ((uint)penetrationGroupIndex >> 31 << 31 != 0 || ptr->updateCount <= runCount)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupList);
				float x = ptr->scaleDirection.x;
				float y = ptr->scaleDirection.y;
				global::Unity.Mathematics.float3 scaleDirection = ptr->scaleDirection;
				int startIndex = ptr->particleChunk.startIndex;
				int startIndex2 = ptr->colliderChunk.startIndex;
				float scaleRatio = ptr->scaleRatio;
				float z = ptr->scaleDirection.z;
				GroupData* ptr2 = (GroupData*)((byte*)unsafeBufferPointerWithoutChecks4 + (long)(ushort)penetrationGroupIndex * (long)(uint)sizeof(GroupData));
				int teamId = ptr2->teamId;
				int active = ptr2->active;
				int mode = ptr2->mode;
				float maxDepth = ptr2->maxDepth;
				CurveParam radius = ptr2->radius;
				CurveParam distance = ptr2->distance;
				int chunkNo = ptr2->dataChunk.chunkNo;
				int startIndex3 = ptr2->dataChunk.startIndex;
				int chunkNo2 = ptr2->refDataChunk.chunkNo;
				int startIndex4 = ptr2->refDataChunk.startIndex;
				int chunkNo3 = ptr2->bonePenetrationDataChunk.chunkNo;
				int startIndex5 = ptr2->bonePenetrationDataChunk.startIndex;
				if (active == 0)
				{
					return;
				}
				float num4 = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(depthList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				float num5 = radius.Evaluate(num4);
				float num6 = distance.Evaluate(num4);
				switch (mode)
				{
				case 0:
				{
					long num25 = (startIndex4 + (index - startIndex)) & 0x1FFFFFFFFFFFFFFFL;
					void* unsafeBufferPointerWithoutChecks11 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(refDataList);
					if (((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks11 + num25 * (uint)sizeof(ReferenceDataIndex)))->count < 1)
					{
						break;
					}
					int startIndex6 = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks11 + num25 * (uint)sizeof(ReferenceDataIndex)))->startIndex;
					void* unsafeBufferPointerWithoutChecks12 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
					if ((uint)((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks12 + ((startIndex3 + startIndex6) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->vertexIndex >> 31 << 31 == 0)
					{
						void* unsafeBufferPointerWithoutChecks13 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList);
						float x7 = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks12 + ((startIndex3 + startIndex6) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->localDir.x;
						float y7 = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks12 + ((startIndex3 + startIndex6) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->localDir.y;
						float z7 = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks12 + ((startIndex3 + startIndex6) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->localDir.z;
						float y8 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks13 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
						float z8 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks13 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
						float x8 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks13 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
						float w2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks13 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
						void* unsafeBufferPointerWithoutChecks14 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList);
						float z9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks14 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float x9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks14 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks14 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						if ((float)global::System.Math.Sqrt((num3 - (z9 + (scaleRatio * num6 - scaleRatio * num5) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) * (num3 - (z9 + (scaleRatio * num6 - scaleRatio * num5) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) + ((num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num6 - scaleRatio * num5))) * (num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num6 - scaleRatio * num5))) + (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num6 - scaleRatio * num5))) * (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num6 - scaleRatio * num5))))) > scaleRatio * num5)
						{
							float num26 = x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num6 - scaleRatio * num5) + (num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num6 - scaleRatio * num5))) * (scaleRatio * num5 / (float)global::System.Math.Sqrt((num3 - (z9 + (scaleRatio * num6 - scaleRatio * num5) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) * (num3 - (z9 + (scaleRatio * num6 - scaleRatio * num5) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) + ((num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num6 - scaleRatio * num5))) * (num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num6 - scaleRatio * num5))) + (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num6 - scaleRatio * num5))) * (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num6 - scaleRatio * num5))))));
							float num27 = y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num6 - scaleRatio * num5) + (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num6 - scaleRatio * num5))) * (scaleRatio * num5 / (float)global::System.Math.Sqrt((num3 - (z9 + (scaleRatio * num6 - scaleRatio * num5) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) * (num3 - (z9 + (scaleRatio * num6 - scaleRatio * num5) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) + ((num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num6 - scaleRatio * num5))) * (num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num6 - scaleRatio * num5))) + (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num6 - scaleRatio * num5))) * (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num6 - scaleRatio * num5))))));
							num3 = z9 + (scaleRatio * num6 - scaleRatio * num5) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))) + (num3 - (z9 + (scaleRatio * num6 - scaleRatio * num5) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) * (scaleRatio * num5 / (float)global::System.Math.Sqrt((num3 - (z9 + (scaleRatio * num6 - scaleRatio * num5) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) * (num3 - (z9 + (scaleRatio * num6 - scaleRatio * num5) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) + ((num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num6 - scaleRatio * num5))) * (num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num6 - scaleRatio * num5))) + (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num6 - scaleRatio * num5))) * (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num6 - scaleRatio * num5))))));
							num2 = num27;
							num = num26;
						}
					}
					break;
				}
				case 2:
					if (num4 <= maxDepth)
					{
						void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bonePenetrationDataList);
						void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList);
						void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList);
						float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (startIndex5 + (index - startIndex)) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (startIndex5 + (index - startIndex)) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (startIndex5 + (index - startIndex)) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float y4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
						float z4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
						float x4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
						float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
						float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float num20;
						float num21;
						float num22;
						if (!((float)global::System.Math.Sqrt((num3 - (z5 + (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) * (num3 - (z5 + (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) + ((num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) * (num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) + (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) * (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))))) > scaleRatio * num5))
						{
							num20 = num;
							num21 = num2;
							num22 = num3;
						}
						else
						{
							float num23 = x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))) + (num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) * (scaleRatio * num5 / (float)global::System.Math.Sqrt((num3 - (z5 + (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) * (num3 - (z5 + (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) + ((num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) * (num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) + (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) * (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))))));
							float num24 = y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))) + (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) * (scaleRatio * num5 / (float)global::System.Math.Sqrt((num3 - (z5 + (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) * (num3 - (z5 + (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) + ((num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) * (num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) + (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) * (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))))));
							num22 = z5 + (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))) + (num3 - (z5 + (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) * (scaleRatio * num5 / (float)global::System.Math.Sqrt((num3 - (z5 + (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) * (num3 - (z5 + (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) + ((num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) * (num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) + (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))) * (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num5 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num5) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num6 < scaleRatio * num5)) ? (scaleRatio * num5) : (scaleRatio * num6))))))));
							num21 = num24;
							num20 = num23;
						}
						void* unsafeBufferPointerWithoutChecks10 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
						float x6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
						{
							x = x6 + (num20 - num) * 0.7f,
							y = y6 + (num21 - num2) * 0.7f,
							z = (num22 - num3) * 0.7f + z6
						};
						num = num20;
						num2 = num21;
						num3 = num22;
					}
					break;
				case 1:
				{
					long num7 = (startIndex4 + (index - startIndex)) & 0x1FFFFFFFFFFFFFFFL;
					void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(refDataList);
					int num8 = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks5 + num7 * (uint)sizeof(ReferenceDataIndex)))->count;
					if (num8 < 1)
					{
						break;
					}
					int num9 = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks5 + num7 * (uint)sizeof(ReferenceDataIndex)))->startIndex;
					int num10 = 0;
					float num11 = 0f;
					float num12 = 0f;
					float num13 = 0f;
					while (true)
					{
						void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
						short vertexIndex = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num9 + startIndex3) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->vertexIndex;
						short colliderIndex = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num9 + startIndex3) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->colliderIndex;
						float x2 = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num9 + startIndex3) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->localPos.x;
						float y2 = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num9 + startIndex3) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->localPos.y;
						float z2 = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num9 + startIndex3) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->localPos.z;
						PenetrationData data = *(PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num9 + startIndex3) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData));
						if ((uint)vertexIndex >> 31 << 31 == 0)
						{
							int num14 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(colliderList) + ((startIndex2 + colliderIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
							if (((PhysicsManagerParticleData.ParticleFlag)(*(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (num14 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag)))).IsValid())
							{
								global::Unity.Mathematics.float3 float6 = InverseSpherePosition(ref data, scaleRatio, scaleDirection, scaleRatio * num6, num14, scaleRatio * num5);
								int num15 = num10 + 1;
								float num16 = num11 + float6.x;
								float num17 = num12 + float6.y;
								num13 += float6.z;
								num12 = num17;
								num11 = num16;
								num10 = num15;
							}
						}
						if (num8 == 1)
						{
							break;
						}
						num9++;
						num8 += -1;
					}
					if (num10 >= 1)
					{
						global::Unity.Mathematics.float3 float7 = InverseSpherePenetration(new global::Unity.Mathematics.float3
						{
							x = num11 / (float)num10,
							y = num12 / (float)num10,
							z = num13 / (float)num10
						}, scaleRatio * num5, float5);
						float num18 = num + (float7.x - num);
						float num19 = num2 + (float7.y - num2);
						num3 += float7.z - num3;
						num2 = num19;
						num = num18;
					}
					break;
				}
				}
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(outNextPosList) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num,
					y = num2,
					z = num3
				};
			}

			private unsafe global::Unity.Mathematics.float3 InverseSpherePosition(ref PenetrationData data, float teamScale, global::Unity.Mathematics.float3 scaleDirection, float distance, int cindex, float cr)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformIndexList);
				float z = data.localDir.z;
				float distance2 = data.distance;
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				float x = data.localDir.x;
				float y = data.localDir.y;
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneSclList);
				float y2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
				float z2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
				float x2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
				float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x4 = data.localPos.x;
				float y4 = data.localPos.y;
				float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
				float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z4 = data.localPos.z;
				float z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				return new global::Unity.Mathematics.float3
				{
					x = x3 + (x5 * x4 + (y2 * (z5 * z4) - z2 * (y5 * y4) + (y2 * (z5 * z4) - z2 * (y5 * y4))) * w + (y2 * (x2 * (y5 * y4) - y2 * (x5 * x4) + (x2 * (y5 * y4) - y2 * (x5 * x4))) - z2 * (z2 * (x5 * x4) - x2 * (z5 * z4) + (z2 * (x5 * x4) - x2 * (z5 * z4))))) + (scaleDirection.x * x + (y2 * (scaleDirection.z * z) - z2 * (scaleDirection.y * y) + (y2 * (scaleDirection.z * z) - z2 * (scaleDirection.y * y))) * w + (y2 * (x2 * (scaleDirection.y * y) - y2 * (scaleDirection.x * x) + (x2 * (scaleDirection.y * y) - y2 * (scaleDirection.x * x))) - z2 * (z2 * (scaleDirection.x * x) - x2 * (scaleDirection.z * z) + (z2 * (scaleDirection.x * x) - x2 * (scaleDirection.z * z))))) * (distance2 * teamScale - distance + cr),
					y = y3 + (y5 * y4 + (z2 * (x5 * x4) - x2 * (z5 * z4) + (z2 * (x5 * x4) - x2 * (z5 * z4))) * w + (z2 * (y2 * (z5 * z4) - z2 * (y5 * y4) + (y2 * (z5 * z4) - z2 * (y5 * y4))) - x2 * (x2 * (y5 * y4) - y2 * (x5 * x4) + (x2 * (y5 * y4) - y2 * (x5 * x4))))) + (scaleDirection.y * y + (z2 * (scaleDirection.x * x) - x2 * (scaleDirection.z * z) + (z2 * (scaleDirection.x * x) - x2 * (scaleDirection.z * z))) * w + (z2 * (y2 * (scaleDirection.z * z) - z2 * (scaleDirection.y * y) + (y2 * (scaleDirection.z * z) - z2 * (scaleDirection.y * y))) - x2 * (x2 * (scaleDirection.y * y) - y2 * (scaleDirection.x * x) + (x2 * (scaleDirection.y * y) - y2 * (scaleDirection.x * x))))) * (distance2 * teamScale - distance + cr),
					z = z3 + (z5 * z4 + w * (x2 * (y5 * y4) - y2 * (x5 * x4) + (x2 * (y5 * y4) - y2 * (x5 * x4))) + (x2 * (z2 * (x5 * x4) - x2 * (z5 * z4) + (z2 * (x5 * x4) - x2 * (z5 * z4))) - y2 * (y2 * (z5 * z4) - z2 * (y5 * y4) + (y2 * (z5 * z4) - z2 * (y5 * y4))))) + (distance2 * teamScale - distance + cr) * (scaleDirection.z * z + w * (x2 * (scaleDirection.y * y) - y2 * (scaleDirection.x * x) + (x2 * (scaleDirection.y * y) - y2 * (scaleDirection.x * x))) + (x2 * (z2 * (scaleDirection.x * x) - x2 * (scaleDirection.z * z) + (z2 * (scaleDirection.x * x) - x2 * (scaleDirection.z * z))) - y2 * (y2 * (scaleDirection.z * z) - z2 * (scaleDirection.y * y) + (y2 * (scaleDirection.z * z) - z2 * (scaleDirection.y * y)))))
				};
			}

			private global::Unity.Mathematics.float3 InverseSpherePenetration(global::Unity.Mathematics.float3 c, float cr, global::Unity.Mathematics.float3 nextpos)
			{
				float z;
				float y2;
				float x2;
				if (!((float)global::System.Math.Sqrt((nextpos.z - c.z) * (nextpos.z - c.z) + ((nextpos.x - c.x) * (nextpos.x - c.x) + (nextpos.y - c.y) * (nextpos.y - c.y))) > cr))
				{
					float x = nextpos.x;
					float y = nextpos.y;
					z = nextpos.z;
					y2 = y;
					x2 = x;
				}
				else
				{
					float num = c.x + (nextpos.x - c.x) * (cr / (float)global::System.Math.Sqrt((nextpos.z - c.z) * (nextpos.z - c.z) + ((nextpos.x - c.x) * (nextpos.x - c.x) + (nextpos.y - c.y) * (nextpos.y - c.y))));
					float num2 = c.y + (nextpos.y - c.y) * (cr / (float)global::System.Math.Sqrt((nextpos.z - c.z) * (nextpos.z - c.z) + ((nextpos.x - c.x) * (nextpos.x - c.x) + (nextpos.y - c.y) * (nextpos.y - c.y))));
					z = c.z + (nextpos.z - c.z) * (cr / (float)global::System.Math.Sqrt((nextpos.z - c.z) * (nextpos.z - c.z) + ((nextpos.x - c.x) * (nextpos.x - c.x) + (nextpos.y - c.y) * (nextpos.y - c.y))));
					y2 = num2;
					x2 = num;
				}
				return new global::Unity.Mathematics.float3
				{
					x = x2,
					y = y2,
					z = z
				};
			}
		}

		private FixedChunkNativeArray<PenetrationData> dataList;

		private FixedChunkNativeArray<ReferenceDataIndex> refDataList;

		private FixedChunkNativeArray<global::Unity.Mathematics.float3> bonePenetrationDataList;

		public FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			groupList = new FixedNativeList<GroupData>();
			dataList = new FixedChunkNativeArray<PenetrationData>();
			refDataList = new FixedChunkNativeArray<ReferenceDataIndex>();
			bonePenetrationDataList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
		}

		public override void Release()
		{
			groupList.Dispose();
			dataList.Dispose();
			refDataList.Dispose();
			bonePenetrationDataList.Dispose();
		}

		public int AddGroup(int teamId, bool active, ClothParams.PenetrationMode mode, BezierParam distance, BezierParam radius, float maxDepth, PenetrationData[] moveLimitDataList, ReferenceDataIndex[] refDataArray, global::Unity.Mathematics.float3[] bonePenetrationDataArray)
		{
			CurveParam distance2 = default;
			distance2.Setup(distance);
			CurveParam radius2 = default;
			radius2.Setup(radius);
			ChunkData refDataChunk;
			ChunkData dataChunk;
			if (moveLimitDataList == null)
			{
				refDataChunk = default;
				dataChunk = default;
			}
			else
			{
				int num = moveLimitDataList.Length;
				if (num == 0)
				{
					refDataChunk = default;
					dataChunk = default;
				}
				else
				{
					dataChunk = dataList.AddChunk(num);
					refDataChunk = refDataList.AddChunk(refDataArray.Length);
					dataList.ToJobArray().CopyFromFast(dataChunk.startIndex, moveLimitDataList);
					refDataList.ToJobArray().CopyFromFast(refDataChunk.startIndex, refDataArray);
				}
			}
			ChunkData bonePenetrationDataChunk;
			FixedNativeList<GroupData> fixedNativeList;
			if (bonePenetrationDataArray == null)
			{
				bonePenetrationDataChunk = default;
			}
			else
			{
				int num2 = bonePenetrationDataArray.Length;
				if (num2 == 0)
				{
					bonePenetrationDataChunk = default;
					fixedNativeList = groupList;
					if (fixedNativeList == null)
					{
						throw new global::System.NullReferenceException();
					}
					return fixedNativeList.Add(new GroupData
					{
						teamId = teamId,
						active = (active ? 1 : 0),
						mode = (int)mode,
						maxDepth = maxDepth,
						radius = radius2,
						distance = distance2,
						dataChunk = dataChunk,
						refDataChunk = refDataChunk,
						bonePenetrationDataChunk = bonePenetrationDataChunk
					});
				}
				bonePenetrationDataChunk = bonePenetrationDataList.AddChunk(num2);
				bonePenetrationDataList.ToJobArray().CopyFromFast(bonePenetrationDataChunk.startIndex, bonePenetrationDataArray);
			}
			fixedNativeList = groupList;
			if (fixedNativeList == null)
			{
				throw new global::System.NullReferenceException();
			}
			return fixedNativeList.Add(new GroupData
			{
				teamId = teamId,
				active = (active ? 1 : 0),
				mode = (int)mode,
				maxDepth = maxDepth,
				radius = radius2,
				distance = distance2,
				dataChunk = dataChunk,
				refDataChunk = refDataChunk,
				bonePenetrationDataChunk = bonePenetrationDataChunk
			});
		}

		public override void RemoveTeam(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.penetrationGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.penetrationGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				refDataList.RemoveChunk(groupData.refDataChunk);
				bonePenetrationDataList.RemoveChunk(groupData.bonePenetrationDataChunk);
				groupList.Remove(teamData.penetrationGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, BezierParam distance, BezierParam radius, float maxDepth)
		{
			PhysicsManagerTeamData.TeamData teamData = Manager.Team.teamDataList[teamId];
			if ((uint)teamData.penetrationGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.penetrationGroupIndex];
				CurveParam distance2 = groupData.distance;
				distance2.Setup(distance);
				CurveParam radius2 = groupData.radius;
				radius2.Setup(radius);
				groupList[teamData.penetrationGroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					active = (active ? 1 : 0),
					mode = groupData.mode,
					maxDepth = maxDepth,
					radius = radius2,
					distance = distance2,
					dataChunk = groupData.dataChunk,
					refDataChunk = groupData.refDataChunk,
					bonePenetrationDataChunk = groupData.bonePenetrationDataChunk
				};
			}
		}

		public override global::Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, global::Unity.Jobs.JobHandle jobHandle)
		{
			global::Unity.Jobs.JobHandle result;
			if (groupList.Count == 0)
			{
				result = jobHandle;
			}
			else
			{
				FixedNativeList<GroupData> fixedNativeList = groupList;
				FixedChunkNativeArray<PenetrationData> fixedChunkNativeArray = dataList;
				if (fixedChunkNativeArray == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<ReferenceDataIndex> fixedChunkNativeArray2 = refDataList;
				if (fixedChunkNativeArray2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray3 = bonePenetrationDataList;
				if (fixedChunkNativeArray3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				MagicaPhysicsManager manager = Manager;
				if (manager is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PenetrationConstraint.GroupData> nativeArray = fixedNativeList.ToJobArray();
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray2 = fixedChunkNativeArray3.ToJobArray();
				global::Unity.Collections.NativeArray<global::MagicaCloth.PenetrationConstraint.PenetrationData> nativeArray3 = fixedChunkNativeArray.ToJobArray();
				global::Unity.Collections.NativeArray<global::MagicaCloth.ReferenceDataIndex> nativeArray4 = fixedChunkNativeArray2.ToJobArray();
				FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = manager.Particle.flagList;
				MagicaPhysicsManager manager2 = Manager;
				if (manager2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
				FixedChunkNativeArray<int> teamIdList = manager2.Particle.teamIdList;
				MagicaPhysicsManager manager3 = Manager;
				if (manager3 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<int> teamIdList2 = teamIdList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager3.Particle.InNextPosList;
				MagicaPhysicsManager manager4 = Manager;
				if (manager4 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> inNextRotList = manager4.Particle.InNextRotList;
				MagicaPhysicsManager manager5 = Manager;
				if (manager5 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList = inNextRotList.ToJobArray();
				FixedChunkNativeArray<int> transformIndexList = manager5.Particle.transformIndexList;
				MagicaPhysicsManager manager6 = Manager;
				if (manager6 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<int> transformIndexList2 = transformIndexList.ToJobArray();
				FixedChunkNativeArray<float> depthList = manager6.Particle.depthList;
				MagicaPhysicsManager manager7 = Manager;
				if (manager7 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<float> depthList2 = depthList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> basePosList = manager7.Particle.basePosList;
				MagicaPhysicsManager manager8 = Manager;
				if (manager8 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList2 = basePosList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> baseRotList = manager8.Particle.baseRotList;
				MagicaPhysicsManager manager9 = Manager;
				if (manager9 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList2 = baseRotList.ToJobArray();
				FixedMultiNativeList<int> colliderList = manager9.Team.colliderList;
				MagicaPhysicsManager manager10 = Manager;
				if (manager10 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<int> colliderList2 = colliderList.ToJobArray();
				FixedNativeList<global::Unity.Mathematics.float3> bonePosList = manager10.Bone.bonePosList;
				MagicaPhysicsManager manager11 = Manager;
				if (manager11 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList2 = bonePosList.ToJobArray();
				FixedNativeList<global::Unity.Mathematics.quaternion> boneRotList = manager11.Bone.boneRotList;
				MagicaPhysicsManager manager12 = Manager;
				if (manager12 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList2 = boneRotList.ToJobArray();
				FixedNativeList<global::Unity.Mathematics.float3> boneSclList = manager12.Bone.boneSclList;
				MagicaPhysicsManager manager13 = Manager;
				if (manager13 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList2 = boneSclList.ToJobArray();
				FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager13.Team.teamDataList;
				MagicaPhysicsManager manager14 = Manager;
				if (manager14 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
				FixedMultiNativeList<int> skinningBoneList = manager14.Team.skinningBoneList;
				MagicaPhysicsManager manager15 = Manager;
				if (manager15 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<int> skinningBoneList2 = skinningBoneList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> outNextPosList = manager15.Particle.OutNextPosList;
				MagicaPhysicsManager manager16 = Manager;
				if (manager16 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> outNextPosList2 = outNextPosList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager16.Particle.posList;
				MagicaPhysicsManager manager17 = Manager;
				if (manager17 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
				result = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager17.Particle.Length, jobData: new PenetrationJob
				{
					runCount = runCount,
					groupList = nativeArray,
					dataList = nativeArray3,
					refDataList = nativeArray4,
					bonePenetrationDataList = nativeArray2,
					flagList = flagList2,
					teamIdList = teamIdList2,
					nextPosList = nextPosList,
					nextRotList = nextRotList,
					transformIndexList = transformIndexList2,
					depthList = depthList2,
					basePosList = basePosList2,
					baseRotList = baseRotList2,
					colliderList = colliderList2,
					bonePosList = bonePosList2,
					boneRotList = boneRotList2,
					boneSclList = boneSclList2,
					teamDataList = teamDataList2,
					skinningBoneList = skinningBoneList2,
					outNextPosList = outNextPosList2,
					posList = posList2
				}, innerloopBatchCount: 64, dependsOn: jobHandle);
				Manager.Particle.SwitchingNextPosList();
			}
			return result;
		}
	}
}
