using System;
using System.Runtime.CompilerServices;
using ReSekai.Decompiler;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class CompositeRotationConstraint : PhysicsManagerConstraint
	{
		[global::System.SerializableAttribute]
		public struct RotationData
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
		public struct RootInfo
		{
			public ushort startIndex;

			public ushort dataLength;
		}

		public struct GroupData
		{
			public int teamId;

			public int useClamp;

			public int useRestore;

			public CurveParam maxAngle;

			public CurveParam restorePower;

			public float restoreVelocityInfluence;

			public ChunkData dataChunk;

			public ChunkData rootInfoChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct RotationRootLineJob : global::Unity.Jobs.IJobParallelFor
		{
			public float updatePower;

			public int runCount;

			public float maxMoveSpeed;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.CompositeRotationConstraint.RotationData> dataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.CompositeRotationConstraint.RootInfo> rootInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> rootTeamList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.CompositeRotationConstraint.GroupData> groupList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.CurveParam> teamGravityList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> depthList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> frictionList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList;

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
				uint flag = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag;
				if ((flag & 1) == 0)
				{
					return;
				}
				short compositeRotationGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->compositeRotationGroupIndex;
				if ((uint)compositeRotationGroupIndex >> 31 << 31 != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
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
				global::Unity.Mathematics.float3 gravityDirection = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->gravityDirection;
				int teamId = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)compositeRotationGroupIndex * (long)(uint)sizeof(GroupData)))->teamId;
				int useClamp = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)compositeRotationGroupIndex * (long)(uint)sizeof(GroupData)))->useClamp;
				int useRestore = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)compositeRotationGroupIndex * (long)(uint)sizeof(GroupData)))->useRestore;
				float sval = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)compositeRotationGroupIndex * (long)(uint)sizeof(GroupData)))->maxAngle.sval;
				CurveParam maxAngle = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)compositeRotationGroupIndex * (long)(uint)sizeof(GroupData)))->maxAngle;
				CurveParam restorePower = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)compositeRotationGroupIndex * (long)(uint)sizeof(GroupData)))->restorePower;
				int useCurve = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)compositeRotationGroupIndex * (long)(uint)sizeof(GroupData)))->restorePower.useCurve;
				float restoreVelocityInfluence = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)compositeRotationGroupIndex * (long)(uint)sizeof(GroupData)))->restoreVelocityInfluence;
				int chunkNo = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)compositeRotationGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.chunkNo;
				int startIndex2 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)compositeRotationGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.startIndex;
				if ((useClamp | useRestore) == 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rootInfoList);
				ushort startIndex3 = ((RootInfo*)((byte*)unsafeBufferPointerWithoutChecks3 + (rootIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(RootInfo)))->startIndex;
				ushort dataLength = ((RootInfo*)((byte*)unsafeBufferPointerWithoutChecks3 + (rootIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(RootInfo)))->dataLength;
				int num2;
				if (useClamp == 1)
				{
					if (dataLength == 0)
					{
						num2 = 0;
					}
					else
					{
						int num3 = startIndex2 + startIndex3;
						long num4 = dataLength;
						while (true)
						{
							void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
							int parentVertexIndex = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks4 + num3 * (uint)sizeof(RotationData)))->parentVertexIndex;
							if ((uint)parentVertexIndex >> 31 << 31 == 0)
							{
								int vertexIndex = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks4 + num3 * (uint)sizeof(RotationData)))->vertexIndex;
								void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
								float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (parentVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
								float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (parentVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
								float x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (vertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
								float y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (vertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
								float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (vertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
								float z4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (parentVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
								*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(lengthBuffer) + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = (float)global::System.Math.Sqrt((z4 - z3) * (z4 - z3) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4)));
							}
							if (num4 == 1L)
							{
								break;
							}
							num3++;
							num4 += -1L;
						}
						num2 = 0;
					}
				}
				else
				{
					num2 = 0;
				}
				while (true)
				{
					if (dataLength != 0)
					{
						int num5 = startIndex2 + startIndex3;
						long num6 = dataLength;
						while (true)
						{
							void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
							int parentVertexIndex2 = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num5 * (uint)sizeof(RotationData)))->parentVertexIndex;
							if ((uint)parentVertexIndex2 >> 31 << 31 == 0)
							{
								int vertexIndex2 = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num5 * (uint)sizeof(RotationData)))->vertexIndex;
								void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList);
								float x5 = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num5 * (uint)sizeof(RotationData)))->localPos.x;
								float y5 = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num5 * (uint)sizeof(RotationData)))->localPos.y;
								float z5 = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num5 * (uint)sizeof(RotationData)))->localPos.z;
								float x6 = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num5 * (uint)sizeof(RotationData)))->localRot.value.x;
								PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)unsafeBufferPointerWithoutChecks7 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
								float y6 = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num5 * (uint)sizeof(RotationData)))->localRot.value.y;
								float z6 = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num5 * (uint)sizeof(RotationData)))->localRot.value.z;
								float w2 = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks6 + num5 * (uint)sizeof(RotationData)))->localRot.value.w;
								if (particleFlag.IsValid())
								{
									void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(depthList);
									void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
									void* unsafeBufferPointerWithoutChecks10 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList);
									void* unsafeBufferPointerWithoutChecks11 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(frictionList);
									float t = *(float*)((byte*)unsafeBufferPointerWithoutChecks8 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
									PhysicsManagerParticleData.ParticleFlag particleFlag2 = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)unsafeBufferPointerWithoutChecks10 + ((parentVertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
									float num7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
									float num8 = *(float*)((byte*)unsafeBufferPointerWithoutChecks11 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
									float num9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
									float num10 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
									float num11 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (parentVertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
									float num12 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (parentVertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
									float num13 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (parentVertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
									void* unsafeBufferPointerWithoutChecks12 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList);
									void* unsafeBufferPointerWithoutChecks13 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList);
									float x7 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks12 + ((parentVertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
									float y7 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks12 + ((parentVertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
									float num14 = *(float*)((byte*)unsafeBufferPointerWithoutChecks11 + ((parentVertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
									float z7 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks12 + ((parentVertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
									float w3 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks12 + ((parentVertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
									float num15 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks13 + ((parentVertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
									float num16 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks13 + ((parentVertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
									void* unsafeBufferPointerWithoutChecks14 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamGravityList);
									float num17 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks13 + ((parentVertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
									float num18 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks13 + ((parentVertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
									float value = ((CurveParam)(*(CurveParam*)((byte*)unsafeBufferPointerWithoutChecks14 + (num & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(CurveParam)))).Evaluate(t);
									float num19;
									float num20;
									float num21;
									float num22;
									float num23;
									float num24;
									float num25;
									if (((flag >> 3) & 1) << 3 == 0)
									{
										num19 = z * z5;
										num20 = y * y5;
										num21 = x * x5;
										num22 = x2 * x6;
										num23 = z2 * z6;
										num24 = w * w2;
										num25 = y2 * y6;
									}
									else
									{
										void* unsafeBufferPointerWithoutChecks15 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList);
										float x8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks15 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
										float y8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks15 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
										float x9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks15 + (parentVertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
										float y9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks15 + (parentVertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
										float z8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks15 + (vertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
										float z9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks15 + (parentVertexIndex2 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
										if ((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9)) < 1E-09f)
										{
											goto IL_b44d;
										}
										void* unsafeBufferPointerWithoutChecks16 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList);
										float x10 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks16 + ((vertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
										float y10 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks16 + ((vertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
										float z10 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks16 + ((vertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
										float w4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks16 + ((vertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
										float num26 = (z8 - z9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9)))) + w3 * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7)))) * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * ((y8 - y9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * ((x8 - x9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * ((y8 - y9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * ((x8 - x9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))))) + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * ((x8 - x9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * ((z8 - z9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * ((x8 - x9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * ((z8 - z9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * ((z8 - z9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * ((y8 - y9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * ((z8 - z9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * ((y8 - y9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))))));
										float num27 = (y8 - y9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9)))) + w3 * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7)))) * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * ((x8 - x9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * ((z8 - z9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * ((x8 - x9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * ((z8 - z9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))))) + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * ((z8 - z9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * ((y8 - y9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * ((z8 - z9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * ((y8 - y9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * ((y8 - y9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * ((x8 - x9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * ((y8 - y9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * ((x8 - x9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))))));
										float num28 = (x8 - x9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9)))) + w3 * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7)))) * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * ((z8 - z9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * ((y8 - y9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * ((z8 - z9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * ((y8 - y9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))))) + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * ((y8 - y9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * ((x8 - x9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * ((y8 - y9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * ((x8 - x9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * ((x8 - x9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * ((z8 - z9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * ((x8 - x9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * ((z8 - z9) * (1f / (float)global::System.Math.Sqrt((z8 - z9) * (z8 - z9) + ((x8 - x9) * (x8 - x9) + (y8 - y9) * (y8 - y9))))))));
										float num29 = w3 * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7)))) * x10 + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * z10 + 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * w4) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * y10;
										float num30 = w3 * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7)))) * z10 + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * y10 + 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * w4) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * x10;
										float num31 = w3 * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7)))) * w4 - (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * x10 + 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * y10) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * z10;
										num25 = w3 * (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7)))) * y10 + (1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -z7 * x10 + 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -y7 * w4) - 1f / (w3 * w3 + (z7 * z7 + (x7 * x7 + y7 * y7))) * -x7 * z10;
										num24 = num31;
										num23 = num30;
										num22 = num29;
										num21 = num28;
										num20 = num27;
										num19 = num26;
									}
									if (useClamp == 1)
									{
										if (!particleFlag2.IsMove())
										{
											num18 = w3;
											num15 = x7;
											num16 = y7;
											num17 = z7;
										}
										float num32 = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(lengthBuffer) + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
										float num33 = maxAngle.Evaluate(t);
										float z11;
										float y11;
										float x11;
										if (particleFlag.IsFixed())
										{
											float num34 = (num9 - num11) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f);
											float num35 = (num10 - num12) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f);
											z11 = (num7 - num13) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f);
											y11 = num35;
											x11 = num34;
										}
										else
										{
											float num38;
											float num39;
											float num40;
											if (!(num33 * ((float)3.141592653589793 / 180f) < (float)global::ReSekai.Decompiler.NativeImports.acos((num19 + num18 * (num20 * num15 - num21 * num16 + (num20 * num15 - num21 * num16)) + (num15 * (num21 * num17 - num19 * num15 + (num21 * num17 - num19 * num15)) - num16 * (num19 * num16 - num20 * num17 + (num19 * num16 - num20 * num17)))) * ((num7 - num13) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f)) + ((num21 + num18 * (num19 * num16 - num20 * num17 + (num19 * num16 - num20 * num17)) + (num16 * (num20 * num15 - num21 * num16 + (num20 * num15 - num21 * num16)) - num17 * (num21 * num17 - num19 * num15 + (num21 * num17 - num19 * num15)))) * ((num9 - num11) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f)) + (num20 + num18 * (num21 * num17 - num19 * num15 + (num21 * num17 - num19 * num15)) + (num17 * (num19 * num16 - num20 * num17 + (num19 * num16 - num20 * num17)) - num15 * (num20 * num15 - num21 * num16 + (num20 * num15 - num21 * num16)))) * ((num10 - num12) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f))))))
											{
												float num36 = (num9 - num11) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f);
												float num37 = (num10 - num12) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f);
												num38 = (num7 - num13) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f);
												num39 = num37;
												num40 = num36;
											}
											else
											{
												bool flag2 = MathUtility.ClampAngle(new global::Unity.Mathematics.float3
												{
													x = (num9 - num11) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f),
													y = (num10 - num12) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f),
													z = (num7 - num13) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f)
												}, new global::Unity.Mathematics.float3
												{
													x = num21 + num18 * (num19 * num16 - num20 * num17 + (num19 * num16 - num20 * num17)) + (num16 * (num20 * num15 - num21 * num16 + (num20 * num15 - num21 * num16)) - num17 * (num21 * num17 - num19 * num15 + (num21 * num17 - num19 * num15))),
													y = num20 + num18 * (num21 * num17 - num19 * num15 + (num21 * num17 - num19 * num15)) + (num17 * (num19 * num16 - num20 * num17 + (num19 * num16 - num20 * num17)) - num15 * (num20 * num15 - num21 * num16 + (num20 * num15 - num21 * num16))),
													z = num19 + num18 * (num20 * num15 - num21 * num16 + (num20 * num15 - num21 * num16)) + (num15 * (num21 * num17 - num19 * num15 + (num21 * num17 - num19 * num15)) - num16 * (num19 * num16 - num20 * num17 + (num19 * num16 - num20 * num17)))
												}, num33 * ((float)3.141592653589793 / 180f), out var outdir);
												float x12 = outdir.x;
												float y12 = outdir.y;
												num38 = outdir.z;
												num39 = y12;
												num40 = x12;
											}
											double num41 = global::System.Math.Pow((!(((((uint)(global::System.BitConverter.SingleToInt32Bits(num33 / 90f) & 0x7FFFFFFF) <= 2139095040u && !(num33 / 90f > 1f)) ? (num33 / 90f) : 1f) < 0f) | ((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num33 / 90f) & 0x7FFFFFFF) <= 2139095040u && !(num33 / 90f > 1f)) ? (num33 / 90f) : 1f) & 0x7FFFFFFF) > 2139095040u))) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(num33 / 90f) & 0x7FFFFFFF) <= 2139095040u && !(num33 / 90f > 1f)) ? (num33 / 90f) : 1f)) : 0.0, 0.5);
											float num44;
											float num45;
											float num46;
											if (particleFlag.IsMove())
											{
												*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
												{
													x = num9 + (num11 + (num9 - num11) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f + num40 * 0.5f - num9) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f),
													y = num10 + (num12 + (num10 - num12) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f + num39 * 0.5f - num10) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f),
													z = num7 + (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f) * (num13 + (num7 - num13) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f + num38 * 0.5f - num7)
												};
												void* unsafeBufferPointerWithoutChecks17 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
												float x13 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks17 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
												float y13 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks17 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
												float z12 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks17 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
												*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks17 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
												{
													x = (num11 + (num9 - num11) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f + num40 * 0.5f - num9) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f) * (1f - ((float)num41 * -0.3f + 0.5f)) + x13,
													y = (num12 + (num10 - num12) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f + num39 * 0.5f - num10) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f) * (1f - ((float)num41 * -0.3f + 0.5f)) + y13,
													z = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f) * (num13 + (num7 - num13) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f + num38 * 0.5f - num7) * (1f - ((float)num41 * -0.3f + 0.5f)) + z12
												};
												float num42 = num9 + (num11 + (num9 - num11) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f + num40 * 0.5f - num9) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f);
												float num43 = num10 + (num12 + (num10 - num12) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f + num39 * 0.5f - num10) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f);
												num44 = num7 + (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f) * (num13 + (num7 - num13) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f + num38 * 0.5f - num7);
												num45 = num43;
												num46 = num42;
											}
											else
											{
												num46 = num9;
												num45 = num10;
												num44 = num7;
											}
											if (particleFlag2.IsMove())
											{
												*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + ((parentVertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
												{
													x = num11 + (num11 + (num9 - num11) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f - num40 * 0.5f - num11) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f),
													y = num12 + (num12 + (num10 - num12) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f - num39 * 0.5f - num12) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f),
													z = num13 + (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f) * (num13 + (num7 - num13) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f - num38 * 0.5f - num13)
												};
												void* unsafeBufferPointerWithoutChecks18 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
												float x14 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks18 + ((parentVertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
												float y14 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks18 + ((parentVertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
												float z13 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks18 + ((parentVertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
												*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks18 + ((parentVertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
												{
													x = (num11 + (num9 - num11) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f - num40 * 0.5f - num11) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f) * (1f - ((float)num41 * -0.3f + 0.5f)) + x14,
													y = (num12 + (num10 - num12) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f - num39 * 0.5f - num12) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f) * (1f - ((float)num41 * -0.3f + 0.5f)) + y14,
													z = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f) * (num13 + (num7 - num13) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f - num38 * 0.5f - num13) * (1f - ((float)num41 * -0.3f + 0.5f)) + z13
												};
												float num47 = num11 + (num11 + (num9 - num11) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f - num40 * 0.5f - num11) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f);
												float num48 = num12 + (num12 + (num10 - num12) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f - num39 * 0.5f - num12) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f);
												num13 += (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f) * (num13 + (num7 - num13) * (1f / (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * ((float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12))) + (num32 - (float)global::System.Math.Sqrt((num7 - num13) * (num7 - num13) + ((num9 - num11) * (num9 - num11) + (num10 - num12) * (num10 - num12)))) * 0.5f) * 0.5f - num38 * 0.5f - num13);
												num12 = num48;
												num11 = num47;
											}
											x11 = num46 - num11;
											y11 = num45 - num12;
											z11 = num44 - num13;
											num9 = num46;
											num10 = num45;
											num7 = num44;
										}
										global::Unity.Mathematics.quaternion quaternion2 = MathUtility.FromToRotation(new global::Unity.Mathematics.float3
										{
											x = num21 + num18 * (num19 * num16 - num20 * num17 + (num19 * num16 - num20 * num17)) + (num16 * (num20 * num15 - num21 * num16 + (num20 * num15 - num21 * num16)) - num17 * (num21 * num17 - num19 * num15 + (num21 * num17 - num19 * num15))),
											y = num20 + num18 * (num21 * num17 - num19 * num15 + (num21 * num17 - num19 * num15)) + (num17 * (num19 * num16 - num20 * num17 + (num19 * num16 - num20 * num17)) - num15 * (num20 * num15 - num21 * num16 + (num20 * num15 - num21 * num16))),
											z = num19 + num18 * (num20 * num15 - num21 * num16 + (num20 * num15 - num21 * num16)) + (num15 * (num21 * num17 - num19 * num15 + (num21 * num17 - num19 * num15)) - num16 * (num19 * num16 - num20 * num17 + (num19 * num16 - num20 * num17)))
										}, new global::Unity.Mathematics.float3
										{
											x = x11,
											y = y11,
											z = z11
										});
										*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList) + ((vertexIndex2 + startIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
										{
											value = 
											{
												x = (num22 * num18 + (num23 * num16 + num24 * num15) - num25 * num17) * quaternion2.value.w + ((num24 * num18 - (num25 * num16 + num22 * num15) - num23 * num17) * quaternion2.value.x + (num23 * num18 + (num24 * num17 + num25 * num15) - num22 * num16) * quaternion2.value.y) - (num25 * num18 + (num22 * num17 + num24 * num16) - num23 * num15) * quaternion2.value.z,
												y = (num25 * num18 + (num22 * num17 + num24 * num16) - num23 * num15) * quaternion2.value.w + ((num24 * num18 - (num25 * num16 + num22 * num15) - num23 * num17) * quaternion2.value.y + (num22 * num18 + (num23 * num16 + num24 * num15) - num25 * num17) * quaternion2.value.z) - (num23 * num18 + (num24 * num17 + num25 * num15) - num22 * num16) * quaternion2.value.x,
												z = (num23 * num18 + (num24 * num17 + num25 * num15) - num22 * num16) * quaternion2.value.w + ((num24 * num18 - (num25 * num16 + num22 * num15) - num23 * num17) * quaternion2.value.z + (num25 * num18 + (num22 * num17 + num24 * num16) - num23 * num15) * quaternion2.value.x) - (num22 * num18 + (num23 * num16 + num24 * num15) - num25 * num17) * quaternion2.value.y,
												w = (num24 * num18 - (num25 * num16 + num22 * num15) - num23 * num17) * quaternion2.value.w - ((num22 * num18 + (num23 * num16 + num24 * num15) - num25 * num17) * quaternion2.value.x + (num25 * num18 + (num22 * num17 + num24 * num16) - num23 * num15) * quaternion2.value.y) - (num23 * num18 + (num24 * num17 + num25 * num15) - num22 * num16) * quaternion2.value.z
											}
										};
									}
									if (useRestore == 1)
									{
										global::Unity.Mathematics.quaternion quaternion3 = MathUtility.FromToRotation(new global::Unity.Mathematics.float3
										{
											x = num9 - num11,
											y = num10 - num12,
											z = num7 - num13
										}, new global::Unity.Mathematics.float3
										{
											x = num21 + w3 * (y7 * num19 - z7 * num20 + (y7 * num19 - z7 * num20)) + (y7 * (x7 * num20 - y7 * num21 + (x7 * num20 - y7 * num21)) - z7 * (z7 * num21 - x7 * num19 + (z7 * num21 - x7 * num19))),
											y = num20 + w3 * (z7 * num21 - x7 * num19 + (z7 * num21 - x7 * num19)) + (z7 * (y7 * num19 - z7 * num20 + (y7 * num19 - z7 * num20)) - x7 * (x7 * num20 - y7 * num21 + (x7 * num20 - y7 * num21))),
											z = num19 + w3 * (x7 * num20 - y7 * num21 + (x7 * num20 - y7 * num21)) + (x7 * (z7 * num21 - x7 * num19 + (z7 * num21 - x7 * num19)) - y7 * (y7 * num19 - z7 * num20 + (y7 * num19 - z7 * num20)))
										}, 1f - (float)global::System.Math.Pow(1f - restorePower.Evaluate(t), updatePower));
										float rotRatio = GetRotRatio(new global::Unity.Mathematics.float3
										{
											x = num21 + w3 * (y7 * num19 - z7 * num20 + (y7 * num19 - z7 * num20)) + (y7 * (x7 * num20 - y7 * num21 + (x7 * num20 - y7 * num21)) - z7 * (z7 * num21 - x7 * num19 + (z7 * num21 - x7 * num19))),
											y = num20 + w3 * (z7 * num21 - x7 * num19 + (z7 * num21 - x7 * num19)) + (z7 * (y7 * num19 - z7 * num20 + (y7 * num19 - z7 * num20)) - x7 * (x7 * num20 - y7 * num21 + (x7 * num20 - y7 * num21))),
											z = num19 + w3 * (x7 * num20 - y7 * num21 + (x7 * num20 - y7 * num21)) + (x7 * (z7 * num21 - x7 * num19 + (z7 * num21 - x7 * num19)) - y7 * (y7 * num19 - z7 * num20 + (y7 * num19 - z7 * num20)))
										}, (!(global::System.Math.Abs(value) > 1E-06f)) ? default(global::Unity.Mathematics.float3) : gravityDirection, global::System.Math.Abs(value));
										if (particleFlag.IsMove())
										{
											*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
											{
												x = num9 + (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f) * (num11 + (num9 - num11) * rotRatio + (1f - rotRatio) * (num9 - num11 + quaternion3.value.w * ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z + ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z)) + (quaternion3.value.y * ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y + ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y)) - quaternion3.value.z * ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x + ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x)))) - num9),
												y = num10 + (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f) * (num12 + (num10 - num12) * rotRatio + (1f - rotRatio) * (num10 - num12 + quaternion3.value.w * ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x + ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x)) + (quaternion3.value.z * ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z + ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z)) - quaternion3.value.x * ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y + ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y)))) - num10),
												z = num7 + (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f) * (num13 + (num7 - num13) * rotRatio + (1f - rotRatio) * (num7 - num13 + quaternion3.value.w * ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y + ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y)) + (quaternion3.value.x * ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x + ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x)) - quaternion3.value.y * ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z + ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z)))) - num7)
											};
											void* unsafeBufferPointerWithoutChecks19 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
											float x15 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks19 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
											float y15 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks19 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
											float z14 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks19 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
											*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks19 + ((vertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
											{
												x = (1f - restoreVelocityInfluence) * ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f) * (num11 + (num9 - num11) * rotRatio + (1f - rotRatio) * (num9 - num11 + quaternion3.value.w * ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z + ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z)) + (quaternion3.value.y * ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y + ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y)) - quaternion3.value.z * ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x + ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x)))) - num9)) + x15,
												y = (1f - restoreVelocityInfluence) * ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f) * (num12 + (num10 - num12) * rotRatio + (1f - rotRatio) * (num10 - num12 + quaternion3.value.w * ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x + ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x)) + (quaternion3.value.z * ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z + ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z)) - quaternion3.value.x * ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y + ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y)))) - num10)) + y15,
												z = (1f - restoreVelocityInfluence) * ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num8 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num8 * 0.5f > 1f)) ? (1f - num8 * 0.5f) : 1f) : 0f) * (num13 + (num7 - num13) * rotRatio + (1f - rotRatio) * (num7 - num13 + quaternion3.value.w * ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y + ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y)) + (quaternion3.value.x * ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x + ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x)) - quaternion3.value.y * ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z + ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z)))) - num7)) + z14
											};
										}
										if (particleFlag2.IsMove())
										{
											*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + ((parentVertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
											{
												x = num11 + (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f) * (num11 + (num9 - num11) * rotRatio - rotRatio * (num9 - num11 + quaternion3.value.w * ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z + ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z)) + (quaternion3.value.y * ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y + ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y)) - quaternion3.value.z * ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x + ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x)))) - num11),
												y = num12 + (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f) * (num12 + (num10 - num12) * rotRatio - rotRatio * (num10 - num12 + quaternion3.value.w * ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x + ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x)) + (quaternion3.value.z * ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z + ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z)) - quaternion3.value.x * ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y + ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y)))) - num12),
												z = num13 + (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f) * (num13 + (num7 - num13) * rotRatio - rotRatio * (num7 - num13 + quaternion3.value.w * ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y + ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y)) + (quaternion3.value.x * ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x + ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x)) - quaternion3.value.y * ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z + ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z)))) - num13)
											};
											void* unsafeBufferPointerWithoutChecks20 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
											float x16 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks20 + ((parentVertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
											float y16 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks20 + ((parentVertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
											float z15 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks20 + ((parentVertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
											*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks20 + ((parentVertexIndex2 + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
											{
												x = (1f - restoreVelocityInfluence) * ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f) * (num11 + (num9 - num11) * rotRatio - rotRatio * (num9 - num11 + quaternion3.value.w * ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z + ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z)) + (quaternion3.value.y * ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y + ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y)) - quaternion3.value.z * ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x + ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x)))) - num11)) + x16,
												y = (1f - restoreVelocityInfluence) * ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f) * (num12 + (num10 - num12) * rotRatio - rotRatio * (num10 - num12 + quaternion3.value.w * ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x + ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x)) + (quaternion3.value.z * ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z + ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z)) - quaternion3.value.x * ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y + ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y)))) - num12)) + y16,
												z = (1f - restoreVelocityInfluence) * ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(1f - num14 * 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(1f - num14 * 0.5f > 1f)) ? (1f - num14 * 0.5f) : 1f) : 0f) * (num13 + (num7 - num13) * rotRatio - rotRatio * (num7 - num13 + quaternion3.value.w * ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y + ((num10 - num12) * quaternion3.value.x - (num9 - num11) * quaternion3.value.y)) + (quaternion3.value.x * ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x + ((num9 - num11) * quaternion3.value.z - (num7 - num13) * quaternion3.value.x)) - quaternion3.value.y * ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z + ((num7 - num13) * quaternion3.value.y - (num10 - num12) * quaternion3.value.z)))) - num13)) + z15
											};
										}
									}
								}
							}
							IL_b44d:
							if (num6 == 1L)
							{
								break;
							}
							num5++;
							num6 += -1L;
						}
					}
					if (num2 + 1 == 2)
					{
						break;
					}
					num2++;
				}
			}

			[MethodImpl((MethodImplOptions)256)]
			private float GetRotRatio(global::Unity.Mathematics.float3 tv, global::Unity.Mathematics.float3 gravityVector, float gravity, float minRatio = 0.25f, float maxRatio = 0.45f)
			{
				return (maxRatio - minRatio) * (float)global::System.Math.Pow((gravityVector.z * (tv.z * (1f / (float)global::System.Math.Sqrt(tv.z * tv.z + (tv.x * tv.x + tv.y * tv.y)))) + (gravityVector.x * (tv.x * (1f / (float)global::System.Math.Sqrt(tv.z * tv.z + (tv.x * tv.x + tv.y * tv.y)))) + gravityVector.y * (tv.y * (1f / (float)global::System.Math.Sqrt(tv.z * tv.z + (tv.x * tv.x + tv.y * tv.y)))))) * 0.5f + 0.5f, ((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(gravity / 9.8f) & 0x7FFFFFFF) <= 2139095040u && !(gravity / 9.8f > 1f)) ? (gravity / 9.8f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(gravity / 9.8f) & 0x7FFFFFFF) <= 2139095040u && !(gravity / 9.8f > 1f)) ? (gravity / 9.8f) : 1f) < 0f)) ? ((double)((((uint)(global::System.BitConverter.SingleToInt32Bits(gravity / 9.8f) & 0x7FFFFFFF) <= 2139095040u && !(gravity / 9.8f > 1f)) ? (gravity / 9.8f) : 1f) * -3f + 4f)) : 4.0) + minRatio;
			}
		}

		private FixedChunkNativeArray<RotationData> dataList;

		private FixedChunkNativeArray<RootInfo> rootInfoList;

		public FixedNativeList<GroupData> groupList;

		private FixedChunkNativeArray<int> rootTeamList;

		private FixedChunkNativeArray<float> lengthBuffer;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<RotationData>();
			rootInfoList = new FixedChunkNativeArray<RootInfo>();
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

		public int AddGroup(int teamId, bool useClamp, BezierParam maxAngle, bool useRestore, BezierParam restorePower, float velocityInfluence, RotationData[] dataArray, RootInfo[] rootInfoArray)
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
						CurveParam restorePower2 = default;
						restorePower2.Setup(restorePower);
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
							useClamp = (useClamp ? 1 : 0),
							useRestore = (useRestore ? 1 : 0),
							maxAngle = maxAngle2,
							restorePower = restorePower2,
							restoreVelocityInfluence = velocityInfluence,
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
			if ((uint)teamData.compositeRotationGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.compositeRotationGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				rootInfoList.RemoveChunk(groupData.rootInfoChunk);
				rootTeamList.RemoveChunk(groupData.rootInfoChunk);
				lengthBuffer.RemoveChunk(groupData.dataChunk);
				groupList.Remove(teamData.compositeRotationGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool useClamp, BezierParam maxAngle, bool useRestore, BezierParam restorePower, float velocityInfluence)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.compositeRotationGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.compositeRotationGroupIndex];
				CurveParam maxAngle2 = groupData.maxAngle;
				maxAngle2.Setup(maxAngle);
				CurveParam restorePower2 = groupData.restorePower;
				restorePower2.Setup(restorePower);
				groupList[teamData.compositeRotationGroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					useClamp = (useClamp ? 1 : 0),
					useRestore = (useRestore ? 1 : 0),
					maxAngle = maxAngle2,
					restorePower = restorePower2,
					restoreVelocityInfluence = velocityInfluence,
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
			FixedChunkNativeArray<RotationData> fixedChunkNativeArray = dataList;
			FixedChunkNativeArray<RootInfo> fixedChunkNativeArray2 = rootInfoList;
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
			global::Unity.Collections.NativeArray<global::MagicaCloth.CompositeRotationConstraint.RotationData> nativeArray = fixedChunkNativeArray.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.CompositeRotationConstraint.GroupData> nativeArray2 = fixedNativeList.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.CompositeRotationConstraint.RootInfo> nativeArray3 = fixedChunkNativeArray2.ToJobArray();
			global::Unity.Collections.NativeArray<int> nativeArray4 = fixedChunkNativeArray3.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager.Team.teamDataList;
			MagicaPhysicsManager manager2 = Manager;
			if (manager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
			FixedNativeList<CurveParam> teamGravityList = manager2.Team.teamGravityList;
			MagicaPhysicsManager manager3 = Manager;
			if (manager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.CurveParam> teamGravityList2 = teamGravityList.ToJobArray();
			FixedChunkNativeArray<float> depthList = manager3.Particle.depthList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> depthList2 = depthList.ToJobArray();
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = manager4.Particle.flagList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
			FixedChunkNativeArray<float> frictionList = manager5.Particle.frictionList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> frictionList2 = frictionList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> basePosList = manager6.Particle.basePosList;
			MagicaPhysicsManager manager7 = Manager;
			if (manager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList2 = basePosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> baseRotList = manager7.Particle.baseRotList;
			MagicaPhysicsManager manager8 = Manager;
			if (manager8 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList2 = baseRotList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager8.Particle.InNextPosList;
			MagicaPhysicsManager manager9 = Manager;
			if (manager9 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> inNextRotList = manager9.Particle.InNextRotList;
			MagicaPhysicsManager manager10 = Manager;
			if (manager10 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList = inNextRotList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager10.Particle.posList;
			FixedChunkNativeArray<float> fixedChunkNativeArray4 = lengthBuffer;
			if (fixedChunkNativeArray4 == null)
			{
				throw new global::System.NullReferenceException();
			}
			int length = rootTeamList.Length;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
			global::Unity.Collections.NativeArray<float> nativeArray5 = fixedChunkNativeArray4.ToJobArray();
			return new RotationRootLineJob
			{
				updatePower = updatePower,
				runCount = runCount,
				maxMoveSpeed = dtime + dtime,
				dataList = nativeArray,
				rootInfoList = nativeArray3,
				rootTeamList = nativeArray4,
				groupList = nativeArray2,
				teamDataList = teamDataList2,
				teamGravityList = teamGravityList2,
				depthList = depthList2,
				flagList = flagList2,
				frictionList = frictionList2,
				basePosList = basePosList2,
				baseRotList = baseRotList2,
				nextPosList = nextPosList,
				nextRotList = nextRotList,
				posList = posList2,
				lengthBuffer = nativeArray5
			}.Schedule(length, 4, jobHandle);
		}
	}
}
