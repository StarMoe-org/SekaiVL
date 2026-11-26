using System;
using ReSekai.Decompiler;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class ClampRotationConstraint : PhysicsManagerConstraint
	{
		[global::System.SerializableAttribute]
		public struct ClampRotationData
		{
			public int vertexIndex;

			public int parentVertexIndex;

			public global::Unity.Mathematics.float3 localPos;

			public global::Unity.Mathematics.quaternion localRot;

			public bool IsValid()
			{
				if (vertexIndex > 0)
				{
					return true;
				}
				return parentVertexIndex > 0;
			}
		}

		[global::System.SerializableAttribute]
		public struct ClampRotationRootInfo
		{
			public ushort startIndex;

			public ushort dataLength;
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public CurveParam maxAngle;

			public float velocityInfluence;

			public ChunkData dataChunk;

			public ChunkData rootInfoChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct ClampRotationJob : global::Unity.Jobs.IJobParallelFor
		{
			public int runCount;

			public float maxMoveLength;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ClampRotationConstraint.ClampRotationData> dataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ClampRotationConstraint.ClampRotationRootInfo> rootInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> rootTeamList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ClampRotationConstraint.GroupData> groupList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> depthList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> frictionList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<float> lengthBuffer;

			public unsafe void Execute(int rootIndex)
			{
				int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rootTeamList) + (rootIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if (num == 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				if ((byte)(sbyte)((byte)((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag & (byte)1) == (byte)0)
				{
					return;
				}
				short clampRotationGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->clampRotationGroupIndex;
				if ((uint)clampRotationGroupIndex >> 31 << 31 != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				float x = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleDirection.x;
				float y = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleDirection.y;
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupList);
				int startIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex;
				float z = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleDirection.z;
				float x2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->quaternionScale.x;
				float y2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->quaternionScale.y;
				float z2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->quaternionScale.z;
				float w = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->quaternionScale.w;
				int teamId = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)clampRotationGroupIndex * (long)(uint)sizeof(GroupData)))->teamId;
				int active = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)clampRotationGroupIndex * (long)(uint)sizeof(GroupData)))->active;
				CurveParam maxAngle = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)clampRotationGroupIndex * (long)(uint)sizeof(GroupData)))->maxAngle;
				float velocityInfluence = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)clampRotationGroupIndex * (long)(uint)sizeof(GroupData)))->velocityInfluence;
				int chunkNo = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)clampRotationGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.chunkNo;
				int startIndex2 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)clampRotationGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.startIndex;
				int dataLength = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)clampRotationGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.dataLength;
				if (active == 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rootInfoList);
				ushort dataLength2 = ((ClampRotationRootInfo*)((byte*)unsafeBufferPointerWithoutChecks3 + (rootIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(ClampRotationRootInfo)))->dataLength;
				if ((ulong)dataLength2 == 0)
				{
					return;
				}
				ushort startIndex3 = ((ClampRotationRootInfo*)((byte*)unsafeBufferPointerWithoutChecks3 + (rootIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(ClampRotationRootInfo)))->startIndex;
				int num2 = startIndex2 + startIndex3;
				long num3 = dataLength2;
				while (true)
				{
					void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
					int parentVertexIndex = ((ClampRotationData*)((byte*)unsafeBufferPointerWithoutChecks4 + num2 * (uint)sizeof(ClampRotationData)))->parentVertexIndex;
					if ((uint)parentVertexIndex >> 31 << 31 == 0)
					{
						int vertexIndex = ((ClampRotationData*)((byte*)unsafeBufferPointerWithoutChecks4 + num2 * (uint)sizeof(ClampRotationData)))->vertexIndex;
						void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
						float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (parentVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (parentVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (vertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (vertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (vertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float z4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (parentVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(lengthBuffer) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = (float)global::System.Math.Sqrt((z4 - z3) * (z4 - z3) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4)));
					}
					if (num3 == 1L)
					{
						break;
					}
					num2++;
					num3 += -1L;
				}
				if (dataLength2 == 0)
				{
					return;
				}
				int num4 = startIndex2 + startIndex3;
				long num5 = dataLength2;
				while (true)
				{
					void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
					int parentVertexIndex2 = ((ClampRotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num4 * (uint)sizeof(ClampRotationData)))->parentVertexIndex;
					if ((uint)parentVertexIndex2 >> 31 << 31 == 0)
					{
						int vertexIndex2 = ((ClampRotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num4 * (uint)sizeof(ClampRotationData)))->vertexIndex;
						void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList);
						float x5 = ((ClampRotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num4 * (uint)sizeof(ClampRotationData)))->localPos.x;
						float y5 = ((ClampRotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num4 * (uint)sizeof(ClampRotationData)))->localPos.y;
						float z5 = ((ClampRotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num4 * (uint)sizeof(ClampRotationData)))->localPos.z;
						float x6 = ((ClampRotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num4 * (uint)sizeof(ClampRotationData)))->localRot.value.x;
						PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)unsafeBufferPointerWithoutChecks7 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
						float y6 = ((ClampRotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num4 * (uint)sizeof(ClampRotationData)))->localRot.value.y;
						float z6 = ((ClampRotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num4 * (uint)sizeof(ClampRotationData)))->localRot.value.z;
						float w2 = ((ClampRotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num4 * (uint)sizeof(ClampRotationData)))->localRot.value.w;
						if (particleFlag.IsValid())
						{
							void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList);
							void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
							float x7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
							float y7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
							float z7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
							void* unsafeBufferPointerWithoutChecks10 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(depthList);
							float x8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (parentVertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
							float y8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (parentVertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
							float x9 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks8 + ((parentVertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
							float y9 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks8 + ((parentVertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
							float z8 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks8 + ((parentVertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
							float w3 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks8 + ((parentVertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
							float z9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (parentVertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
							float t = *(float*)((byte*)unsafeBufferPointerWithoutChecks10 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
							float num6 = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(lengthBuffer) + (num4 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
							float num7 = maxAngle.Evaluate(t);
							global::Unity.Mathematics.float3 to;
							if (particleFlag.IsFixed())
							{
								to = new global::Unity.Mathematics.float3
								{
									x = (x7 - x8) * (1f / (float)global::System.Math.Sqrt((z7 - z9) * (z7 - z9) + ((x7 - x8) * (x7 - x8) + (y7 - y8) * (y7 - y8)))),
									y = (y7 - y8) * (1f / (float)global::System.Math.Sqrt((z7 - z9) * (z7 - z9) + ((x7 - x8) * (x7 - x8) + (y7 - y8) * (y7 - y8)))),
									z = (z7 - z9) * (1f / (float)global::System.Math.Sqrt((z7 - z9) * (z7 - z9) + ((x7 - x8) * (x7 - x8) + (y7 - y8) * (y7 - y8))))
								};
							}
							else
							{
								float num10;
								float num11;
								float num12;
								if (!(num7 * ((float)3.141592653589793 / 180f) < (float)global::ReSekai.Decompiler.NativeImports.acos((z * z5 + w3 * (y * y5 * x9 - x * x5 * y9 + (y * y5 * x9 - x * x5 * y9)) + (x9 * (x * x5 * z8 - z * z5 * x9 + (x * x5 * z8 - z * z5 * x9)) - y9 * (z * z5 * y9 - y * y5 * z8 + (z * z5 * y9 - y * y5 * z8)))) * ((z7 - z9) * (1f / (float)global::System.Math.Sqrt((z7 - z9) * (z7 - z9) + ((x7 - x8) * (x7 - x8) + (y7 - y8) * (y7 - y8))))) + ((x * x5 + w3 * (z * z5 * y9 - y * y5 * z8 + (z * z5 * y9 - y * y5 * z8)) + (y9 * (y * y5 * x9 - x * x5 * y9 + (y * y5 * x9 - x * x5 * y9)) - z8 * (x * x5 * z8 - z * z5 * x9 + (x * x5 * z8 - z * z5 * x9)))) * ((x7 - x8) * (1f / (float)global::System.Math.Sqrt((z7 - z9) * (z7 - z9) + ((x7 - x8) * (x7 - x8) + (y7 - y8) * (y7 - y8))))) + (y * y5 + w3 * (x * x5 * z8 - z * z5 * x9 + (x * x5 * z8 - z * z5 * x9)) + (z8 * (z * z5 * y9 - y * y5 * z8 + (z * z5 * y9 - y * y5 * z8)) - x9 * (y * y5 * x9 - x * x5 * y9 + (y * y5 * x9 - x * x5 * y9)))) * ((y7 - y8) * (1f / (float)global::System.Math.Sqrt((z7 - z9) * (z7 - z9) + ((x7 - x8) * (x7 - x8) + (y7 - y8) * (y7 - y8)))))))))
								{
									float num8 = (z7 - z9) * (1f / (float)global::System.Math.Sqrt((z7 - z9) * (z7 - z9) + ((x7 - x8) * (x7 - x8) + (y7 - y8) * (y7 - y8))));
									float num9 = (x7 - x8) * (1f / (float)global::System.Math.Sqrt((z7 - z9) * (z7 - z9) + ((x7 - x8) * (x7 - x8) + (y7 - y8) * (y7 - y8))));
									num10 = (y7 - y8) * (1f / (float)global::System.Math.Sqrt((z7 - z9) * (z7 - z9) + ((x7 - x8) * (x7 - x8) + (y7 - y8) * (y7 - y8))));
									num11 = num9;
									num12 = num8;
								}
								else
								{
									bool flag = MathUtility.ClampAngle(new global::Unity.Mathematics.float3
									{
										x = (x7 - x8) * (1f / (float)global::System.Math.Sqrt((z7 - z9) * (z7 - z9) + ((x7 - x8) * (x7 - x8) + (y7 - y8) * (y7 - y8)))),
										y = (y7 - y8) * (1f / (float)global::System.Math.Sqrt((z7 - z9) * (z7 - z9) + ((x7 - x8) * (x7 - x8) + (y7 - y8) * (y7 - y8)))),
										z = (z7 - z9) * (1f / (float)global::System.Math.Sqrt((z7 - z9) * (z7 - z9) + ((x7 - x8) * (x7 - x8) + (y7 - y8) * (y7 - y8))))
									}, new global::Unity.Mathematics.float3
									{
										x = x * x5 + w3 * (z * z5 * y9 - y * y5 * z8 + (z * z5 * y9 - y * y5 * z8)) + (y9 * (y * y5 * x9 - x * x5 * y9 + (y * y5 * x9 - x * x5 * y9)) - z8 * (x * x5 * z8 - z * z5 * x9 + (x * x5 * z8 - z * z5 * x9))),
										y = y * y5 + w3 * (x * x5 * z8 - z * z5 * x9 + (x * x5 * z8 - z * z5 * x9)) + (z8 * (z * z5 * y9 - y * y5 * z8 + (z * z5 * y9 - y * y5 * z8)) - x9 * (y * y5 * x9 - x * x5 * y9 + (y * y5 * x9 - x * x5 * y9))),
										z = z * z5 + w3 * (y * y5 * x9 - x * x5 * y9 + (y * y5 * x9 - x * x5 * y9)) + (x9 * (x * x5 * z8 - z * z5 * x9 + (x * x5 * z8 - z * z5 * x9)) - y9 * (z * z5 * y9 - y * y5 * z8 + (z * z5 * y9 - y * y5 * z8)))
									}, num7 * ((float)3.141592653589793 / 180f), out var outdir);
									float z10 = outdir.z;
									float x10 = outdir.x;
									num10 = outdir.y;
									num11 = x10;
									num12 = z10;
								}
								float num13 = maxMoveLength;
								float num16;
								float num17;
								float num18;
								if (!((float)global::System.Math.Sqrt((z9 + (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) * num12 - z7) * (z9 + (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) * num12 - z7) + ((x8 + num11 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - x7) * (x8 + num11 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - x7) + (y8 + num10 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - y7) * (y8 + num10 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - y7))) > 1E-06f))
								{
									float num14 = x8 + num11 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - x7;
									float num15 = y8 + num10 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - y7;
									num16 = z9 + (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) * num12 - z7;
									num17 = num15;
									num18 = num14;
								}
								else if (!((float)global::System.Math.Sqrt((z9 + (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) * num12 - z7) * (z9 + (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) * num12 - z7) + ((x8 + num11 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - x7) * (x8 + num11 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - x7) + (y8 + num10 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - y7) * (y8 + num10 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - y7))) > num13))
								{
									float num19 = x8 + num11 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - x7;
									float num20 = y8 + num10 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - y7;
									num16 = z9 + (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) * num12 - z7;
									num17 = num20;
									num18 = num19;
								}
								else
								{
									float num21 = (x8 + num11 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - x7) * (num13 / (float)global::System.Math.Sqrt((z9 + (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) * num12 - z7) * (z9 + (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) * num12 - z7) + ((x8 + num11 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - x7) * (x8 + num11 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - x7) + (y8 + num10 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - y7) * (y8 + num10 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - y7))));
									float num22 = (y8 + num10 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - y7) * (num13 / (float)global::System.Math.Sqrt((z9 + (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) * num12 - z7) * (z9 + (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) * num12 - z7) + ((x8 + num11 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - x7) * (x8 + num11 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - x7) + (y8 + num10 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - y7) * (y8 + num10 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - y7))));
									num16 = (z9 + (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) * num12 - z7) * (num13 / (float)global::System.Math.Sqrt((z9 + (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) * num12 - z7) * (z9 + (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) * num12 - z7) + ((x8 + num11 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - x7) * (x8 + num11 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - x7) + (y8 + num10 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - y7) * (y8 + num10 * (((uint)(global::System.BitConverter.SingleToInt32Bits((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) & 0x7FFFFFFF) <= 2139095040u && !(((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) < 0f)) ? ((!(num6 * 1.2f < (float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) && (uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) & 0x7FFFFFFF) <= 2139095040u) ? ((float)global::System.Math.Sqrt((z9 - z7) * (z9 - z7) + ((x8 - x7) * (x8 - x7) + (y8 - y7) * (y8 - y7)))) : (num6 * 1.2f)) : 0f) - y7))));
									num17 = num22;
									num18 = num21;
								}
								float num23 = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(frictionList) + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
								*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
								{
									x = x7 + (x7 + num18 - x7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f),
									y = y7 + (y7 + num17 - y7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f),
									z = z7 + (z7 + num16 - z7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f)
								};
								void* unsafeBufferPointerWithoutChecks11 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
								float x11 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
								float y10 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
								float z11 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
								*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
								{
									x = x11 + (x7 + (x7 + num18 - x7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - x7) * (1f - velocityInfluence),
									y = y10 + (y7 + (y7 + num17 - y7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - y7) * (1f - velocityInfluence),
									z = (z7 + (z7 + num16 - z7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - z7) * (1f - velocityInfluence) + z11
								};
								to = new global::Unity.Mathematics.float3
								{
									x = (x7 + (x7 + num18 - x7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - x8) * (1f / (float)global::System.Math.Sqrt((z7 + (z7 + num16 - z7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - z9) * (z7 + (z7 + num16 - z7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - z9) + ((x7 + (x7 + num18 - x7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - x8) * (x7 + (x7 + num18 - x7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - x8) + (y7 + (y7 + num17 - y7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - y8) * (y7 + (y7 + num17 - y7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - y8)))),
									y = (y7 + (y7 + num17 - y7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - y8) * (1f / (float)global::System.Math.Sqrt((z7 + (z7 + num16 - z7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - z9) * (z7 + (z7 + num16 - z7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - z9) + ((x7 + (x7 + num18 - x7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - x8) * (x7 + (x7 + num18 - x7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - x8) + (y7 + (y7 + num17 - y7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - y8) * (y7 + (y7 + num17 - y7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - y8)))),
									z = (z7 + (z7 + num16 - z7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - z9) * (1f / (float)global::System.Math.Sqrt((z7 + (z7 + num16 - z7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - z9) * (z7 + (z7 + num16 - z7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - z9) + ((x7 + (x7 + num18 - x7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - x8) * (x7 + (x7 + num18 - x7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - x8) + (y7 + (y7 + num17 - y7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - y8) * (y7 + (y7 + num17 - y7) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num23 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num23 * -0.5f + 1f > 1f)) ? (num23 * -0.5f + 1f) : 1f) : 0f) - y8))))
								};
							}
							global::Unity.Mathematics.quaternion quaternion2 = MathUtility.FromToRotation(new global::Unity.Mathematics.float3
							{
								x = x * x5 + w3 * (z * z5 * y9 - y * y5 * z8 + (z * z5 * y9 - y * y5 * z8)) + (y9 * (y * y5 * x9 - x * x5 * y9 + (y * y5 * x9 - x * x5 * y9)) - z8 * (x * x5 * z8 - z * z5 * x9 + (x * x5 * z8 - z * z5 * x9))),
								y = y * y5 + w3 * (x * x5 * z8 - z * z5 * x9 + (x * x5 * z8 - z * z5 * x9)) + (z8 * (z * z5 * y9 - y * y5 * z8 + (z * z5 * y9 - y * y5 * z8)) - x9 * (y * y5 * x9 - x * x5 * y9 + (y * y5 * x9 - x * x5 * y9))),
								z = z * z5 + w3 * (y * y5 * x9 - x * x5 * y9 + (y * y5 * x9 - x * x5 * y9)) + (x9 * (x * x5 * z8 - z * z5 * x9 + (x * x5 * z8 - z * z5 * x9)) - y9 * (z * z5 * y9 - y * y5 * z8 + (z * z5 * y9 - y * y5 * z8)))
							}, to);
							*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList) + ((vertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
							{
								value = 
								{
									x = (x2 * x6 * w3 + (z2 * z6 * y9 + w * w2 * x9) - y2 * y6 * z8) * quaternion2.value.w + ((w * w2 * w3 - (y2 * y6 * y9 + x2 * x6 * x9) - z2 * z6 * z8) * quaternion2.value.x + (z2 * z6 * w3 + (w * w2 * z8 + y2 * y6 * x9) - x2 * x6 * y9) * quaternion2.value.y) - (y2 * y6 * w3 + (x2 * x6 * z8 + w * w2 * y9) - z2 * z6 * x9) * quaternion2.value.z,
									y = (y2 * y6 * w3 + (x2 * x6 * z8 + w * w2 * y9) - z2 * z6 * x9) * quaternion2.value.w + ((w * w2 * w3 - (y2 * y6 * y9 + x2 * x6 * x9) - z2 * z6 * z8) * quaternion2.value.y + (x2 * x6 * w3 + (z2 * z6 * y9 + w * w2 * x9) - y2 * y6 * z8) * quaternion2.value.z) - (z2 * z6 * w3 + (w * w2 * z8 + y2 * y6 * x9) - x2 * x6 * y9) * quaternion2.value.x,
									z = (z2 * z6 * w3 + (w * w2 * z8 + y2 * y6 * x9) - x2 * x6 * y9) * quaternion2.value.w + ((w * w2 * w3 - (y2 * y6 * y9 + x2 * x6 * x9) - z2 * z6 * z8) * quaternion2.value.z + (y2 * y6 * w3 + (x2 * x6 * z8 + w * w2 * y9) - z2 * z6 * x9) * quaternion2.value.x) - (x2 * x6 * w3 + (z2 * z6 * y9 + w * w2 * x9) - y2 * y6 * z8) * quaternion2.value.y,
									w = (w * w2 * w3 - (y2 * y6 * y9 + x2 * x6 * x9) - z2 * z6 * z8) * quaternion2.value.w - ((x2 * x6 * w3 + (z2 * z6 * y9 + w * w2 * x9) - y2 * y6 * z8) * quaternion2.value.x + (y2 * y6 * w3 + (x2 * x6 * z8 + w * w2 * y9) - z2 * z6 * x9) * quaternion2.value.y) - (z2 * z6 * w3 + (w * w2 * z8 + y2 * y6 * x9) - x2 * x6 * y9) * quaternion2.value.z
								}
							};
						}
					}
					if (num5 == 1L)
					{
						break;
					}
					num4++;
					num5 += -1L;
				}
			}
		}

		private FixedChunkNativeArray<ClampRotationData> dataList;

		private FixedChunkNativeArray<ClampRotationRootInfo> rootInfoList;

		public FixedNativeList<GroupData> groupList;

		private FixedChunkNativeArray<int> rootTeamList;

		private FixedChunkNativeArray<float> lengthBuffer;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<ClampRotationData>();
			rootInfoList = new FixedChunkNativeArray<ClampRotationRootInfo>();
			groupList = new FixedNativeList<GroupData>();
			rootTeamList = new FixedChunkNativeArray<int>();
			lengthBuffer = new FixedChunkNativeArray<float>();
		}

		public override void Release()
		{
			dataList.Dispose();
			rootInfoList.Dispose();
			groupList.Dispose();
			rootTeamList.Dispose();
			lengthBuffer.Dispose();
		}

		public int AddGroup(int teamId, bool active, BezierParam maxAngle, float velocityInfluence, ClampRotationData[] dataArray, ClampRotationRootInfo[] rootInfoArray)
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
						CurveParam maxAngle2 = default;
						maxAngle2.Setup(maxAngle);
						ChunkData dataChunk = dataList.AddChunk(dataArray.Length);
						ChunkData rootInfoChunk = rootInfoList.AddChunk(rootInfoArray.Length);
						dataList.ToJobArray().CopyFromFast(dataChunk.startIndex, dataArray);
						rootInfoList.ToJobArray().CopyFromFast(rootInfoChunk.startIndex, rootInfoArray);
						FixedNativeList<GroupData> fixedNativeList = groupList;
						if (fixedNativeList == null)
						{
							throw new global::System.NullReferenceException();
						}
						result = fixedNativeList.Add(new GroupData
						{
							teamId = teamId,
							active = (active ? 1 : 0),
							maxAngle = maxAngle2,
							velocityInfluence = velocityInfluence,
							dataChunk = dataChunk,
							rootInfoChunk = rootInfoChunk
						});
						ChunkData chunk = rootTeamList.AddChunk(rootInfoArray.Length);
						rootTeamList.Fill(chunk, teamId);
						ChunkData chunkData = lengthBuffer.AddChunk(dataArray.Length);
					}
				}
			}
			else
			{
				result = -1;
			}
			return result;
		}

		public override void RemoveTeam(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.clampRotationGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.clampRotationGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				rootInfoList.RemoveChunk(groupData.rootInfoChunk);
				rootTeamList.RemoveChunk(groupData.rootInfoChunk);
				lengthBuffer.RemoveChunk(groupData.dataChunk);
				groupList.Remove(teamData.clampRotationGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, BezierParam maxAngle, float velocityInfluence)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.clampRotationGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.clampRotationGroupIndex];
				CurveParam maxAngle2 = groupData.maxAngle;
				maxAngle2.Setup(maxAngle);
				groupList[teamData.clampRotationGroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					active = (active ? 1 : 0),
					maxAngle = maxAngle2,
					velocityInfluence = velocityInfluence,
					dataChunk = groupData.dataChunk,
					rootInfoChunk = groupData.rootInfoChunk
				};
			}
		}

		public override global::Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, global::Unity.Jobs.JobHandle jobHandle)
		{
			if (groupList.Count < 1)
			{
				return jobHandle;
			}
			FixedChunkNativeArray<ClampRotationData> fixedChunkNativeArray = dataList;
			FixedChunkNativeArray<ClampRotationRootInfo> fixedChunkNativeArray2 = rootInfoList;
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
			if (fixedNativeList == null)
			{
				throw new global::System.NullReferenceException();
			}
			MagicaPhysicsManager manager = Manager;
			if (manager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.ClampRotationConstraint.ClampRotationData> nativeArray = fixedChunkNativeArray.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.ClampRotationConstraint.GroupData> nativeArray2 = fixedNativeList.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.ClampRotationConstraint.ClampRotationRootInfo> nativeArray3 = fixedChunkNativeArray2.ToJobArray();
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
			FixedChunkNativeArray<float> depthList = manager3.Particle.depthList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> depthList2 = depthList.ToJobArray();
			FixedChunkNativeArray<float> frictionList = manager4.Particle.frictionList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> frictionList2 = frictionList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager5.Particle.InNextPosList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> inNextRotList = manager6.Particle.InNextRotList;
			MagicaPhysicsManager manager7 = Manager;
			if (manager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList = inNextRotList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager7.Particle.posList;
			FixedChunkNativeArray<float> fixedChunkNativeArray4 = lengthBuffer;
			if (fixedChunkNativeArray4 == null)
			{
				throw new global::System.NullReferenceException();
			}
			int length = rootTeamList.Length;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
			global::Unity.Collections.NativeArray<float> nativeArray5 = fixedChunkNativeArray4.ToJobArray();
			return new ClampRotationJob
			{
				runCount = runCount,
				maxMoveLength = dtime,
				dataList = nativeArray,
				rootInfoList = nativeArray3,
				rootTeamList = nativeArray4,
				groupList = nativeArray2,
				teamDataList = teamDataList2,
				depthList = depthList2,
				flagList = flagList2,
				frictionList = frictionList2,
				nextPosList = nextPosList,
				nextRotList = nextRotList,
				posList = posList2,
				lengthBuffer = nativeArray5
			}.Schedule(length, 8, jobHandle);
		}
	}
}
