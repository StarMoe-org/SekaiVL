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
				float num = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float num2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				global::Unity.Mathematics.float3 float5 = *(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3));
				float num3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if (!particleFlag.IsValid() || particleFlag.IsFixed() || particleFlag.IsCollider())
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				int num4 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if ((byte)(sbyte)((byte)((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num4 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag & (byte)1) == (byte)0)
				{
					return;
				}
				short penetrationGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num4 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->penetrationGroupIndex;
				if ((uint)penetrationGroupIndex >> 31 << 31 != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num4 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupList);
				float x = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num4 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleDirection.x;
				float y = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num4 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleDirection.y;
				global::Unity.Mathematics.float3 scaleDirection = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num4 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleDirection;
				int startIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num4 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex;
				int startIndex2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num4 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->colliderChunk.startIndex;
				float scaleRatio = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num4 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleRatio;
				float z = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num4 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleDirection.z;
				int teamId = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)penetrationGroupIndex * (long)(uint)sizeof(GroupData)))->teamId;
				int active = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)penetrationGroupIndex * (long)(uint)sizeof(GroupData)))->active;
				int mode = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)penetrationGroupIndex * (long)(uint)sizeof(GroupData)))->mode;
				float maxDepth = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)penetrationGroupIndex * (long)(uint)sizeof(GroupData)))->maxDepth;
				CurveParam radius = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)penetrationGroupIndex * (long)(uint)sizeof(GroupData)))->radius;
				CurveParam distance = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)penetrationGroupIndex * (long)(uint)sizeof(GroupData)))->distance;
				int chunkNo = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)penetrationGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.chunkNo;
				int startIndex3 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)penetrationGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.startIndex;
				int chunkNo2 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)penetrationGroupIndex * (long)(uint)sizeof(GroupData)))->refDataChunk.chunkNo;
				int startIndex4 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)penetrationGroupIndex * (long)(uint)sizeof(GroupData)))->refDataChunk.startIndex;
				int chunkNo3 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)penetrationGroupIndex * (long)(uint)sizeof(GroupData)))->bonePenetrationDataChunk.chunkNo;
				int startIndex5 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)penetrationGroupIndex * (long)(uint)sizeof(GroupData)))->bonePenetrationDataChunk.startIndex;
				if (active == 0)
				{
					return;
				}
				float num5 = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(depthList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				float num6 = radius.Evaluate(num5);
				float num7 = distance.Evaluate(num5);
				switch (mode)
				{
				case 0:
				{
					long num26 = (startIndex4 + (index - startIndex)) & 0x1FFFFFFFFFFFFFFFL;
					void* unsafeBufferPointerWithoutChecks12 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(refDataList);
					if (((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks12 + num26 * (uint)sizeof(ReferenceDataIndex)))->count < 1)
					{
						break;
					}
					int startIndex6 = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks12 + num26 * (uint)sizeof(ReferenceDataIndex)))->startIndex;
					void* unsafeBufferPointerWithoutChecks13 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
					if ((uint)((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks13 + ((startIndex3 + startIndex6) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->vertexIndex >> 31 << 31 == 0)
					{
						void* unsafeBufferPointerWithoutChecks14 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList);
						float x7 = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks13 + ((startIndex3 + startIndex6) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->localDir.x;
						float y7 = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks13 + ((startIndex3 + startIndex6) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->localDir.y;
						float z7 = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks13 + ((startIndex3 + startIndex6) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->localDir.z;
						float y8 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks14 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
						float z8 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks14 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
						float x8 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks14 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
						float w2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks14 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
						void* unsafeBufferPointerWithoutChecks15 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList);
						float z9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks15 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float x9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks15 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks15 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						if ((float)global::System.Math.Sqrt((num3 - (z9 + (scaleRatio * num7 - scaleRatio * num6) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) * (num3 - (z9 + (scaleRatio * num7 - scaleRatio * num6) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) + ((num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num7 - scaleRatio * num6))) * (num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num7 - scaleRatio * num6))) + (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num7 - scaleRatio * num6))) * (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num7 - scaleRatio * num6))))) > scaleRatio * num6)
						{
							float num27 = x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num7 - scaleRatio * num6) + (num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num7 - scaleRatio * num6))) * (scaleRatio * num6 / (float)global::System.Math.Sqrt((num3 - (z9 + (scaleRatio * num7 - scaleRatio * num6) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) * (num3 - (z9 + (scaleRatio * num7 - scaleRatio * num6) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) + ((num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num7 - scaleRatio * num6))) * (num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num7 - scaleRatio * num6))) + (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num7 - scaleRatio * num6))) * (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num7 - scaleRatio * num6))))));
							float num28 = y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num7 - scaleRatio * num6) + (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num7 - scaleRatio * num6))) * (scaleRatio * num6 / (float)global::System.Math.Sqrt((num3 - (z9 + (scaleRatio * num7 - scaleRatio * num6) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) * (num3 - (z9 + (scaleRatio * num7 - scaleRatio * num6) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) + ((num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num7 - scaleRatio * num6))) * (num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num7 - scaleRatio * num6))) + (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num7 - scaleRatio * num6))) * (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num7 - scaleRatio * num6))))));
							num3 = z9 + (scaleRatio * num7 - scaleRatio * num6) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))) + (num3 - (z9 + (scaleRatio * num7 - scaleRatio * num6) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) * (scaleRatio * num6 / (float)global::System.Math.Sqrt((num3 - (z9 + (scaleRatio * num7 - scaleRatio * num6) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) * (num3 - (z9 + (scaleRatio * num7 - scaleRatio * num6) * (z * z7 + w2 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) + (x8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) - y8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))))))) + ((num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num7 - scaleRatio * num6))) * (num - (x9 + (x * x7 + (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) * w2 + (y8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))) - z8 * (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))))) * (scaleRatio * num7 - scaleRatio * num6))) + (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num7 - scaleRatio * num6))) * (num2 - (y9 + (y * y7 + (z8 * (x * x7) - x8 * (z * z7) + (z8 * (x * x7) - x8 * (z * z7))) * w2 + (z8 * (y8 * (z * z7) - z8 * (y * y7) + (y8 * (z * z7) - z8 * (y * y7))) - x8 * (x8 * (y * y7) - y8 * (x * x7) + (x8 * (y * y7) - y8 * (x * x7))))) * (scaleRatio * num7 - scaleRatio * num6))))));
							num2 = num28;
							num = num27;
						}
					}
					break;
				}
				case 2:
					if (num5 <= maxDepth)
					{
						void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bonePenetrationDataList);
						void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList);
						void* unsafeBufferPointerWithoutChecks10 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList);
						float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (startIndex5 + (index - startIndex)) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (startIndex5 + (index - startIndex)) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (startIndex5 + (index - startIndex)) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float y4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks10 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
						float z4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks10 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
						float x4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks10 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
						float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks10 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
						float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float num21;
						float num22;
						float num23;
						if (!((float)global::System.Math.Sqrt((num3 - (z5 + (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) * (num3 - (z5 + (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) + ((num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) * (num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) + (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) * (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))))) > scaleRatio * num6))
						{
							num21 = num;
							num22 = num2;
							num23 = num3;
						}
						else
						{
							float num24 = x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))) + (num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) * (scaleRatio * num6 / (float)global::System.Math.Sqrt((num3 - (z5 + (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) * (num3 - (z5 + (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) + ((num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) * (num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) + (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) * (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))))));
							float num25 = y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))) + (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) * (scaleRatio * num6 / (float)global::System.Math.Sqrt((num3 - (z5 + (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) * (num3 - (z5 + (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) + ((num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) * (num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) + (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) * (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))))));
							num23 = z5 + (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))) + (num3 - (z5 + (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) * (scaleRatio * num6 / (float)global::System.Math.Sqrt((num3 - (z5 + (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) * (num3 - (z5 + (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))) * (z3 + w * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) + (x4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) - y4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)))))) + ((num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) * (num - (x5 + (x3 + (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) * w + (y4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)) - z4 * (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) + (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))) * (num2 - (y5 + (y3 + (z4 * x3 - x4 * z3 + (z4 * x3 - x4 * z3)) * w + (z4 * (y4 * z3 - z4 * y3 + (y4 * z3 - z4 * y3)) - x4 * (x4 * y3 - y4 * x3 + (x4 * y3 - y4 * x3)))) * (scaleRatio * num6 - (((uint)(global::System.BitConverter.SingleToInt32Bits(scaleRatio * num6) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num7 < scaleRatio * num6)) ? (scaleRatio * num6) : (scaleRatio * num7))))))));
							num22 = num25;
							num21 = num24;
						}
						void* unsafeBufferPointerWithoutChecks11 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
						float x6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
						{
							x = x6 + (num21 - num) * 0.7f,
							y = y6 + (num22 - num2) * 0.7f,
							z = (num23 - num3) * 0.7f + z6
						};
						num = num21;
						num2 = num22;
						num3 = num23;
					}
					break;
				case 1:
				{
					long num8 = (startIndex4 + (index - startIndex)) & 0x1FFFFFFFFFFFFFFFL;
					void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(refDataList);
					int num9 = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks6 + num8 * (uint)sizeof(ReferenceDataIndex)))->count;
					if (num9 < 1)
					{
						break;
					}
					int num10 = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks6 + num8 * (uint)sizeof(ReferenceDataIndex)))->startIndex;
					int num11 = 0;
					float num12 = 0f;
					float num13 = 0f;
					float num14 = 0f;
					while (true)
					{
						void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
						short vertexIndex = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks7 + ((num10 + startIndex3) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->vertexIndex;
						short colliderIndex = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks7 + ((num10 + startIndex3) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->colliderIndex;
						float x2 = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks7 + ((num10 + startIndex3) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->localPos.x;
						float y2 = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks7 + ((num10 + startIndex3) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->localPos.y;
						float z2 = ((PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks7 + ((num10 + startIndex3) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData)))->localPos.z;
						PenetrationData data = *(PenetrationData*)((byte*)unsafeBufferPointerWithoutChecks7 + ((num10 + startIndex3) & 0x7FFFFFFFFFFFFFFL) * (uint)sizeof(PenetrationData));
						if ((uint)vertexIndex >> 31 << 31 == 0)
						{
							int num15 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(colliderList) + ((startIndex2 + colliderIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
							if (((PhysicsManagerParticleData.ParticleFlag)(*(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (num15 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag)))).IsValid())
							{
								global::Unity.Mathematics.float3 float6 = InverseSpherePosition(ref data, scaleRatio, scaleDirection, scaleRatio * num7, num15, scaleRatio * num6);
								int num16 = num11 + 1;
								float num17 = num12 + float6.x;
								float num18 = num13 + float6.y;
								num14 += float6.z;
								num13 = num18;
								num12 = num17;
								num11 = num16;
							}
						}
						if (num9 == 1)
						{
							break;
						}
						num10++;
						num9 += -1;
					}
					if (num11 >= 1)
					{
						global::Unity.Mathematics.float3 float7 = InverseSpherePenetration(new global::Unity.Mathematics.float3
						{
							x = num12 / (float)num11,
							y = num13 / (float)num11,
							z = num14 / (float)num11
						}, scaleRatio * num6, float5);
						float num19 = num + (float7.x - num);
						float num20 = num2 + (float7.y - num2);
						num3 += float7.z - num3;
						num2 = num20;
						num = num19;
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
