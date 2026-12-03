using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class LineWorker : PhysicsManagerWorker
	{
		[global::System.SerializableAttribute]
		public struct LineRotationData
		{
			public int vertexIndex;

			public int childCount;

			public int childStartDataIndex;

			public global::Unity.Mathematics.float3 localPos;

			public global::Unity.Mathematics.quaternion localRot;
		}

		[global::System.SerializableAttribute]
		public struct LineRotationRootInfo
		{
			public ushort startIndex;

			public ushort dataLength;
		}

		public struct GroupData
		{
			public int teamId;

			public int avarage;

			public ChunkData dataChunk;

			public ChunkData rootInfoChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct LineRotationJob : global::Unity.Jobs.IJobParallelFor
		{
			public int fixedUpdateCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.LineWorker.LineRotationData> dataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.LineWorker.LineRotationRootInfo> rootInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> rootTeamList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.LineWorker.GroupData> groupList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			public unsafe void Execute(int rootIndex)
			{
				int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rootTeamList) + (rootIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if (num == 0)
				{
					return;
				}
				PhysicsManagerTeamData.TeamData* ptr = (PhysicsManagerTeamData.TeamData*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList) + num * (uint)sizeof(PhysicsManagerTeamData.TeamData));
				uint flag = ptr->flag;
				if (((flag & 1) | (((flag >> 8) & 1) << 8)) != 1)
				{
					return;
				}
				short lineWorkerGroupIndex = ptr->lineWorkerGroupIndex;
				if ((uint)lineWorkerGroupIndex >> 31 << 31 != 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rootInfoList);
				ushort dataLength = ((LineRotationRootInfo*)((byte*)unsafeBufferPointerWithoutChecks + (rootIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(LineRotationRootInfo)))->dataLength;
				if ((ulong)dataLength < 2uL)
				{
					return;
				}
				float x = ptr->scaleDirection.x;
				float y = ptr->scaleDirection.y;
				int startIndex = ptr->particleChunk.startIndex;
				float z = ptr->scaleDirection.z;
				float x2 = ptr->quaternionScale.x;
				ushort startIndex2 = ((LineRotationRootInfo*)((byte*)unsafeBufferPointerWithoutChecks + (rootIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(LineRotationRootInfo)))->startIndex;
				float y2 = ptr->quaternionScale.y;
				float z2 = ptr->quaternionScale.z;
				float w = ptr->quaternionScale.w;
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupList);
				int startIndex3 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)lineWorkerGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.startIndex;
				int avarage = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)lineWorkerGroupIndex * (long)(uint)sizeof(GroupData)))->avarage;
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
					void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList);
					int vertexIndex = ((LineRotationData*)((byte*)unsafeBufferPointerWithoutChecks3 + (startIndex3 + startIndex2 + num2) * (uint)sizeof(LineRotationData)))->vertexIndex;
					int childCount = ((LineRotationData*)((byte*)unsafeBufferPointerWithoutChecks3 + (startIndex3 + startIndex2 + num2) * (uint)sizeof(LineRotationData)))->childCount;
					int childStartDataIndex = ((LineRotationData*)((byte*)unsafeBufferPointerWithoutChecks3 + (startIndex3 + startIndex2 + num2) * (uint)sizeof(LineRotationData)))->childStartDataIndex;
					PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)unsafeBufferPointerWithoutChecks4 + ((vertexIndex + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
					if (particleFlag.IsValid() && childCount >= 1)
					{
						void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
						float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (vertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (vertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (vertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList);
						float x4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + ((vertexIndex + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
						float z4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + ((vertexIndex + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
						float y4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + ((vertexIndex + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
						float w2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + ((vertexIndex + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
						int num4 = startIndex3 + childStartDataIndex;
						long num5 = (uint)childCount + -1L;
						float num6 = 0f;
						float num7 = 0f;
						float num8 = 0f;
						float num9 = 0f;
						float num10 = 0f;
						float num11 = 0f;
						float z5;
						float x6;
						float y6;
						float x7;
						float y7;
						float z7;
						while (true)
						{
							void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
							void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList);
							int vertexIndex2 = ((LineRotationData*)((byte*)unsafeBufferPointerWithoutChecks7 + num4 * (uint)sizeof(LineRotationData)))->vertexIndex;
							z5 = ((LineRotationData*)((byte*)unsafeBufferPointerWithoutChecks7 + num4 * (uint)sizeof(LineRotationData)))->localPos.z;
							float x5 = ((LineRotationData*)((byte*)unsafeBufferPointerWithoutChecks7 + num4 * (uint)sizeof(LineRotationData)))->localRot.value.x;
							float y5 = ((LineRotationData*)((byte*)unsafeBufferPointerWithoutChecks7 + num4 * (uint)sizeof(LineRotationData)))->localRot.value.y;
							x6 = ((LineRotationData*)((byte*)unsafeBufferPointerWithoutChecks7 + num4 * (uint)sizeof(LineRotationData)))->localPos.x;
							y6 = ((LineRotationData*)((byte*)unsafeBufferPointerWithoutChecks7 + num4 * (uint)sizeof(LineRotationData)))->localPos.y;
							PhysicsManagerParticleData.ParticleFlag particleFlag2 = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)unsafeBufferPointerWithoutChecks8 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
							float z6 = ((LineRotationData*)((byte*)unsafeBufferPointerWithoutChecks7 + num4 * (uint)sizeof(LineRotationData)))->localRot.value.z;
							float w3 = ((LineRotationData*)((byte*)unsafeBufferPointerWithoutChecks7 + num4 * (uint)sizeof(LineRotationData)))->localRot.value.w;
							x7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
							y7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
							z7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
							if (!particleFlag2.IsFlag(1024u))
							{
								global::Unity.Mathematics.quaternion quaternion2 = MathUtility.FromToRotation(new global::Unity.Mathematics.float3
								{
									x = (x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) * (1f / (float)global::System.Math.Sqrt((z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) * (z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) + ((x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) * (x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) + (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))) * (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6)))))))),
									y = (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))) * (1f / (float)global::System.Math.Sqrt((z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) * (z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) + ((x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) * (x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) + (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))) * (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6)))))))),
									z = (z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) * (1f / (float)global::System.Math.Sqrt((z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) * (z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) + ((x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) * (x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) + (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))) * (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))))))
								}, new global::Unity.Mathematics.float3
								{
									x = (x7 - x3) * (1f / (float)global::System.Math.Sqrt((z7 - z3) * (z7 - z3) + ((x7 - x3) * (x7 - x3) + (y7 - y3) * (y7 - y3)))),
									y = (y7 - y3) * (1f / (float)global::System.Math.Sqrt((z7 - z3) * (z7 - z3) + ((x7 - x3) * (x7 - x3) + (y7 - y3) * (y7 - y3)))),
									z = (z7 - z3) * (1f / (float)global::System.Math.Sqrt((z7 - z3) * (z7 - z3) + ((x7 - x3) * (x7 - x3) + (y7 - y3) * (y7 - y3))))
								});
								*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList) + ((vertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
								{
									value = 
									{
										x = (w2 * (x2 * x5) + (y4 * (z2 * z6) + x4 * (w * w3)) - z4 * (y2 * y5)) * quaternion2.value.w + ((w2 * (w * w3) - (x4 * (x2 * x5) + y4 * (y2 * y5)) - z4 * (z2 * z6)) * quaternion2.value.x + (w2 * (z2 * z6) + (x4 * (y2 * y5) + z4 * (w * w3)) - y4 * (x2 * x5)) * quaternion2.value.y) - (w2 * (y2 * y5) + (z4 * (x2 * x5) + y4 * (w * w3)) - x4 * (z2 * z6)) * quaternion2.value.z,
										y = (w2 * (y2 * y5) + (z4 * (x2 * x5) + y4 * (w * w3)) - x4 * (z2 * z6)) * quaternion2.value.w + ((w2 * (w * w3) - (x4 * (x2 * x5) + y4 * (y2 * y5)) - z4 * (z2 * z6)) * quaternion2.value.y + (w2 * (x2 * x5) + (y4 * (z2 * z6) + x4 * (w * w3)) - z4 * (y2 * y5)) * quaternion2.value.z) - (w2 * (z2 * z6) + (x4 * (y2 * y5) + z4 * (w * w3)) - y4 * (x2 * x5)) * quaternion2.value.x,
										z = (w2 * (z2 * z6) + (x4 * (y2 * y5) + z4 * (w * w3)) - y4 * (x2 * x5)) * quaternion2.value.w + ((w2 * (w * w3) - (x4 * (x2 * x5) + y4 * (y2 * y5)) - z4 * (z2 * z6)) * quaternion2.value.z + (w2 * (y2 * y5) + (z4 * (x2 * x5) + y4 * (w * w3)) - x4 * (z2 * z6)) * quaternion2.value.x) - (w2 * (x2 * x5) + (y4 * (z2 * z6) + x4 * (w * w3)) - z4 * (y2 * y5)) * quaternion2.value.y,
										w = (w2 * (w * w3) - (x4 * (x2 * x5) + y4 * (y2 * y5)) - z4 * (z2 * z6)) * quaternion2.value.w - ((w2 * (x2 * x5) + (y4 * (z2 * z6) + x4 * (w * w3)) - z4 * (y2 * y5)) * quaternion2.value.x + (w2 * (y2 * y5) + (z4 * (x2 * x5) + y4 * (w * w3)) - x4 * (z2 * z6)) * quaternion2.value.y) - (w2 * (z2 * z6) + (x4 * (y2 * y5) + z4 * (w * w3)) - y4 * (x2 * x5)) * quaternion2.value.z
									}
								};
							}
							if (num5 == 0L)
							{
								break;
							}
							unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
							int num12 = num4 + 1;
							long num13 = num5 + -1L;
							float num14 = num6 + (x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) * (1f / (float)global::System.Math.Sqrt((z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) * (z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) + ((x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) * (x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) + (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))) * (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))))));
							float num15 = num7 + (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))) * (1f / (float)global::System.Math.Sqrt((z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) * (z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) + ((x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) * (x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) + (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))) * (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))))));
							float num16 = num8 + (z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) * (1f / (float)global::System.Math.Sqrt((z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) * (z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) + ((x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) * (x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) + (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))) * (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))))));
							float num17 = num9 + (x7 - x3) * (1f / (float)global::System.Math.Sqrt((z7 - z3) * (z7 - z3) + ((x7 - x3) * (x7 - x3) + (y7 - y3) * (y7 - y3))));
							float num18 = num10 + (y7 - y3) * (1f / (float)global::System.Math.Sqrt((z7 - z3) * (z7 - z3) + ((x7 - x3) * (x7 - x3) + (y7 - y3) * (y7 - y3))));
							num11 += (z7 - z3) * (1f / (float)global::System.Math.Sqrt((z7 - z3) * (z7 - z3) + ((x7 - x3) * (x7 - x3) + (y7 - y3) * (y7 - y3))));
							num10 = num18;
							num9 = num17;
							num8 = num16;
							num7 = num15;
							num6 = num14;
							num5 = num13;
							num4 = num12;
						}
						if (!particleFlag.IsFlag(1024u) && (((flag >> 2) & 1) << 2 == 0 || !particleFlag.IsKinematic()))
						{
							global::Unity.Mathematics.quaternion q = MathUtility.FromToRotation(new global::Unity.Mathematics.float3
							{
								x = num6 + (x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) * (1f / (float)global::System.Math.Sqrt((z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) * (z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) + ((x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) * (x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) + (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))) * (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6)))))))),
								y = num7 + (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))) * (1f / (float)global::System.Math.Sqrt((z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) * (z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) + ((x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) * (x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) + (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))) * (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6)))))))),
								z = num8 + (z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) * (1f / (float)global::System.Math.Sqrt((z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) * (z * z5 + w2 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) + (x4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) - y4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))))) + ((x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) * (x * x6 + w2 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) + (y4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))) - z4 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))))) + (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))) * (y * y6 + w2 * (z4 * (x * x6) - x4 * (z * z5) + (z4 * (x * x6) - x4 * (z * z5))) + (z4 * (y4 * (z * z5) - z4 * (y * y6) + (y4 * (z * z5) - z4 * (y * y6))) - x4 * (x4 * (y * y6) - y4 * (x * x6) + (x4 * (y * y6) - y4 * (x * x6))))))))
							}, new global::Unity.Mathematics.float3
							{
								x = num9 + (x7 - x3) * (1f / (float)global::System.Math.Sqrt((z7 - z3) * (z7 - z3) + ((x7 - x3) * (x7 - x3) + (y7 - y3) * (y7 - y3)))),
								y = num10 + (y7 - y3) * (1f / (float)global::System.Math.Sqrt((z7 - z3) * (z7 - z3) + ((x7 - x3) * (x7 - x3) + (y7 - y3) * (y7 - y3)))),
								z = num11 + (z7 - z3) * (1f / (float)global::System.Math.Sqrt((z7 - z3) * (z7 - z3) + ((x7 - x3) * (x7 - x3) + (y7 - y3) * (y7 - y3))))
							});
							float z8;
							float num19;
							float num20;
							float num21;
							if (avarage != 1)
							{
								float w4 = q.value.w;
								float y8 = q.value.y;
								float x8 = q.value.x;
								z8 = q.value.z;
								num19 = x8;
								num20 = y8;
								num21 = w4;
							}
							else
							{
								global::Unity.Mathematics.quaternion quaternion3 = global::Unity.Mathematics.math.slerp(global::Unity.Mathematics.quaternion.identity, q, 0.5f);
								float w5 = quaternion3.value.w;
								float y9 = quaternion3.value.y;
								float x9 = quaternion3.value.x;
								z8 = quaternion3.value.z;
								num19 = x9;
								num20 = y9;
								num21 = w5;
							}
							*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList) + ((vertexIndex + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
							{
								value = 
								{
									x = (x4 * num21 + (z4 * num20 + w2 * num19) - y4 * z8) * (1f / (float)global::System.Math.Sqrt((w2 * num21 - (y4 * num20 + x4 * num19) - z4 * z8) * (w2 * num21 - (y4 * num20 + x4 * num19) - z4 * z8) + ((z4 * num21 + (w2 * z8 + y4 * num19) - x4 * num20) * (z4 * num21 + (w2 * z8 + y4 * num19) - x4 * num20) + ((y4 * num21 + (x4 * z8 + w2 * num20) - z4 * num19) * (y4 * num21 + (x4 * z8 + w2 * num20) - z4 * num19) + (x4 * num21 + (z4 * num20 + w2 * num19) - y4 * z8) * (x4 * num21 + (z4 * num20 + w2 * num19) - y4 * z8))))),
									y = (y4 * num21 + (x4 * z8 + w2 * num20) - z4 * num19) * (1f / (float)global::System.Math.Sqrt((w2 * num21 - (y4 * num20 + x4 * num19) - z4 * z8) * (w2 * num21 - (y4 * num20 + x4 * num19) - z4 * z8) + ((z4 * num21 + (w2 * z8 + y4 * num19) - x4 * num20) * (z4 * num21 + (w2 * z8 + y4 * num19) - x4 * num20) + ((y4 * num21 + (x4 * z8 + w2 * num20) - z4 * num19) * (y4 * num21 + (x4 * z8 + w2 * num20) - z4 * num19) + (x4 * num21 + (z4 * num20 + w2 * num19) - y4 * z8) * (x4 * num21 + (z4 * num20 + w2 * num19) - y4 * z8))))),
									z = (z4 * num21 + (w2 * z8 + y4 * num19) - x4 * num20) * (1f / (float)global::System.Math.Sqrt((w2 * num21 - (y4 * num20 + x4 * num19) - z4 * z8) * (w2 * num21 - (y4 * num20 + x4 * num19) - z4 * z8) + ((z4 * num21 + (w2 * z8 + y4 * num19) - x4 * num20) * (z4 * num21 + (w2 * z8 + y4 * num19) - x4 * num20) + ((y4 * num21 + (x4 * z8 + w2 * num20) - z4 * num19) * (y4 * num21 + (x4 * z8 + w2 * num20) - z4 * num19) + (x4 * num21 + (z4 * num20 + w2 * num19) - y4 * z8) * (x4 * num21 + (z4 * num20 + w2 * num19) - y4 * z8))))),
									w = (w2 * num21 - (y4 * num20 + x4 * num19) - z4 * z8) * (1f / (float)global::System.Math.Sqrt((w2 * num21 - (y4 * num20 + x4 * num19) - z4 * z8) * (w2 * num21 - (y4 * num20 + x4 * num19) - z4 * z8) + ((z4 * num21 + (w2 * z8 + y4 * num19) - x4 * num20) * (z4 * num21 + (w2 * z8 + y4 * num19) - x4 * num20) + ((y4 * num21 + (x4 * z8 + w2 * num20) - z4 * num19) * (y4 * num21 + (x4 * z8 + w2 * num20) - z4 * num19) + (x4 * num21 + (z4 * num20 + w2 * num19) - y4 * z8) * (x4 * num21 + (z4 * num20 + w2 * num19) - y4 * z8)))))
								}
							};
						}
					}
					if (num3 + 1L == dataLength)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
		}

		private FixedChunkNativeArray<LineRotationData> dataList;

		private FixedChunkNativeArray<LineRotationRootInfo> rootInfoList;

		public FixedNativeList<GroupData> groupList;

		private FixedChunkNativeArray<int> rootTeamList;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<LineRotationData>();
			rootInfoList = new FixedChunkNativeArray<LineRotationRootInfo>();
			groupList = new FixedNativeList<GroupData>();
			rootTeamList = new FixedChunkNativeArray<int>();
		}

		public override void Release()
		{
			dataList.Dispose();
			rootInfoList.Dispose();
			groupList.Dispose();
			rootTeamList.Dispose();
		}

		public int AddGroup(int teamId, bool avarage, LineRotationData[] dataArray, LineRotationRootInfo[] rootInfoArray)
		{
			int result;
			if (dataArray != null)
			{
				if (rootInfoArray == null)
				{
					result = -1;
				}
				else
				{
					if (dataArray.Length == 0)
					{
						return -1;
					}
					if (rootInfoArray.Length == 0)
					{
						result = -1;
					}
					else
					{
						PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
						ChunkData dataChunk = dataList.AddChunk(dataArray.Length);
						ChunkData rootInfoChunk = rootInfoList.AddChunk(rootInfoArray.Length);
						dataList.ToJobArray().CopyFromFast(dataChunk.startIndex, dataArray);
						rootInfoList.ToJobArray().CopyFromFast(rootInfoChunk.startIndex, rootInfoArray);
						result = groupList.Add(new GroupData
						{
							teamId = teamId,
							avarage = (avarage ? 1 : 0),
							dataChunk = dataChunk,
							rootInfoChunk = rootInfoChunk
						});
						ChunkData chunk = rootTeamList.AddChunk(rootInfoArray.Length);
						rootTeamList.Fill(chunk, teamId);
					}
				}
			}
			else
			{
				result = -1;
			}
			return result;
		}

		public override void RemoveGroup(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.lineWorkerGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.lineWorkerGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				rootInfoList.RemoveChunk(groupData.rootInfoChunk);
				rootTeamList.RemoveChunk(groupData.rootInfoChunk);
				groupList.Remove(teamData.lineWorkerGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool avarage)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.lineWorkerGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.lineWorkerGroupIndex];
				groupList[teamData.lineWorkerGroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					avarage = (avarage ? 1 : 0),
					dataChunk = groupData.dataChunk,
					rootInfoChunk = groupData.rootInfoChunk
				};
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
			MagicaPhysicsManager manager = Manager;
			UpdateTimeManager updateTime = manager.UpdateTime;
			FixedChunkNativeArray<LineRotationData> fixedChunkNativeArray = dataList;
			if (fixedChunkNativeArray == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedChunkNativeArray<LineRotationRootInfo> fixedChunkNativeArray2 = rootInfoList;
			if (fixedChunkNativeArray2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedChunkNativeArray<int> fixedChunkNativeArray3 = rootTeamList;
			if (fixedChunkNativeArray3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedNativeList<GroupData> fixedNativeList = groupList;
			int fixedUpdateCount = updateTime.FixedUpdateCount;
			global::Unity.Collections.NativeArray<global::MagicaCloth.LineWorker.GroupData> nativeArray = fixedNativeList.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.LineWorker.LineRotationData> nativeArray2 = fixedChunkNativeArray.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.LineWorker.LineRotationRootInfo> nativeArray3 = fixedChunkNativeArray2.ToJobArray();
			global::Unity.Collections.NativeArray<int> nativeArray4 = fixedChunkNativeArray3.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager.Team.teamDataList;
			MagicaPhysicsManager manager2 = Manager;
			if (manager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = manager2.Particle.flagList;
			MagicaPhysicsManager manager3 = Manager;
			if (manager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager3.Particle.posList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> rotList = manager4.Particle.rotList;
			int length = rootTeamList.Length;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList2 = rotList.ToJobArray();
			return new LineRotationJob
			{
				fixedUpdateCount = fixedUpdateCount,
				dataList = nativeArray2,
				rootInfoList = nativeArray3,
				rootTeamList = nativeArray4,
				groupList = nativeArray,
				teamDataList = teamDataList2,
				flagList = flagList2,
				posList = posList2,
				rotList = rotList2
			}.Schedule(length, 8, jobHandle);
		}
	}
}
