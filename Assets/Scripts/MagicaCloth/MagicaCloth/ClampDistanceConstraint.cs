using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class ClampDistanceConstraint : PhysicsManagerConstraint
	{
		[global::System.SerializableAttribute]
		public struct ClampDistanceData
		{
			public ushort vertexIndex;

			public ushort targetVertexIndex;

			public float length;

			public bool IsValid()
			{
				if (vertexIndex != 0)
				{
					return true;
				}
				return targetVertexIndex != 0;
			}
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public float minRatio;

			public float maxRatio;

			public float velocityInfluence;

			public ChunkData dataChunk;

			public ChunkData refChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct ClampDistanceJob : global::Unity.Jobs.IJobParallelFor
		{
			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ClampDistanceConstraint.ClampDistanceData> clampDistanceList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ClampDistanceConstraint.GroupData> groupList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ReferenceDataIndex> refDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> frictionList;

			public unsafe void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if (!particleFlag.IsValid() || particleFlag.IsFixed())
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				uint flag = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag;
				if ((flag & 1) == 0)
				{
					return;
				}
				short clampDistanceGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->clampDistanceGroupIndex;
				if ((uint)clampDistanceGroupIndex >> 31 << 31 != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupList);
				if (((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)clampDistanceGroupIndex * (long)(uint)sizeof(GroupData)))->active == 0)
				{
					return;
				}
				int startIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex;
				long num2 = (index - startIndex + ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)clampDistanceGroupIndex * (long)(uint)sizeof(GroupData)))->refChunk.startIndex) & 0x1FFFFFFFFFFFFFFFL;
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(refDataList);
				if (((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks4 + num2 * (uint)sizeof(ReferenceDataIndex)))->count < 1)
				{
					return;
				}
				int startIndex2 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)clampDistanceGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.startIndex;
				int startIndex3 = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks4 + num2 * (uint)sizeof(ReferenceDataIndex)))->startIndex;
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(clampDistanceList);
				ushort vertexIndex = ((ClampDistanceData*)((byte*)unsafeBufferPointerWithoutChecks5 + ((startIndex3 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(ClampDistanceData)))->vertexIndex;
				ushort targetVertexIndex = ((ClampDistanceData*)((byte*)unsafeBufferPointerWithoutChecks5 + ((startIndex3 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(ClampDistanceData)))->targetVertexIndex;
				if ((ushort)(vertexIndex | targetVertexIndex) == 0)
				{
					return;
				}
				float minRatio = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)clampDistanceGroupIndex * (long)(uint)sizeof(GroupData)))->minRatio;
				float maxRatio = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)clampDistanceGroupIndex * (long)(uint)sizeof(GroupData)))->maxRatio;
				float velocityInfluence = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)clampDistanceGroupIndex * (long)(uint)sizeof(GroupData)))->velocityInfluence;
				void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				float scaleRatio = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleRatio;
				float length = ((ClampDistanceData*)((byte*)unsafeBufferPointerWithoutChecks5 + ((startIndex3 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(ClampDistanceData)))->length;
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (targetVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (targetVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (targetVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float num3;
				if (((flag >> 3) & 1) << 3 == 0)
				{
					num3 = scaleRatio * length;
				}
				else
				{
					void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList);
					float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					float x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (targetVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (targetVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (targetVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					num3 = (scaleRatio * length + (float)global::System.Math.Sqrt((z4 - z3) * (z4 - z3) + ((x4 - x3) * (x4 - x3) + (y4 - y3) * (y4 - y3)))) * 0.5f;
				}
				float num4;
				float num5;
				float num6;
				if (!((float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))) > 1E-06f))
				{
					num4 = x - x2;
					num5 = y - y2;
					num6 = z - z2;
				}
				else
				{
					float num7;
					if ((float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))) > maxRatio * num3)
					{
						num7 = maxRatio * num3;
					}
					else
					{
						if (!((float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))) < minRatio * num3))
						{
							num4 = x - x2;
							num5 = y - y2;
							num6 = z - z2;
							goto IL_0acd;
						}
						num7 = minRatio * num3;
					}
					float num8 = (x - x2) * (num7 / (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))));
					float num9 = (y - y2) * (num7 / (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))));
					num6 = (z - z2) * (num7 / (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))));
					num5 = num9;
					num4 = num8;
				}
				IL_0acd:
				float num10 = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(frictionList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x + (x2 + num4 - x) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) : 0f),
					y = y + (y2 + num5 - y) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) : 0f),
					z = z + (z2 + num6 - z) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) : 0f)
				};
				void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
				float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x5 + (x + (x2 + num4 - x) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) : 0f) - x) * (1f - velocityInfluence),
					y = y5 + (y + (y2 + num5 - y) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) : 0f) - y) * (1f - velocityInfluence),
					z = z5 + (1f - velocityInfluence) * (z + (z2 + num6 - z) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num10 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num10 * -0.5f + 1f > 1f)) ? (num10 * -0.5f + 1f) : 1f) : 0f) - z)
				};
			}
		}

		private FixedChunkNativeArray<ClampDistanceData> dataList;

		private FixedChunkNativeArray<ReferenceDataIndex> refDataList;

		public FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<ClampDistanceData>();
			refDataList = new FixedChunkNativeArray<ReferenceDataIndex>();
			groupList = new FixedNativeList<GroupData>();
		}

		public override void Release()
		{
			dataList.Dispose();
			refDataList.Dispose();
			groupList.Dispose();
		}

		public int AddGroup(int teamId, bool active, float minRatio, float maxRatio, float velocityInfluence, ClampDistanceData[] dataArray, ReferenceDataIndex[] refDataArray)
		{
			if (dataArray != null)
			{
				if (refDataArray == null)
				{
					return -1;
				}
				if (dataArray.Length == 0)
				{
					return -1;
				}
				if (refDataArray.Length == 0)
				{
					return -1;
				}
				PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
				ChunkData dataChunk = dataList.AddChunk(dataArray.Length);
				ChunkData refChunk = refDataList.AddChunk(refDataArray.Length);
				dataList.ToJobArray().CopyFromFast(dataChunk.startIndex, dataArray);
				refDataList.ToJobArray().CopyFromFast(refChunk.startIndex, refDataArray);
				return groupList.Add(new GroupData
				{
					teamId = teamId,
					active = (active ? 1 : 0),
					minRatio = minRatio,
					maxRatio = maxRatio,
					velocityInfluence = velocityInfluence,
					dataChunk = dataChunk,
					refChunk = refChunk
				});
			}
			return -1;
		}

		public override void RemoveTeam(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.clampDistanceGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.clampDistanceGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				refDataList.RemoveChunk(groupData.refChunk);
				groupList.Remove(teamData.clampDistanceGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, float minRatio, float maxRatio, float velocityInfluence)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.clampDistanceGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.clampDistanceGroupIndex];
				groupList[teamData.clampDistanceGroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					active = (active ? 1 : 0),
					minRatio = minRatio,
					maxRatio = maxRatio,
					velocityInfluence = velocityInfluence,
					dataChunk = groupData.dataChunk,
					refChunk = groupData.refChunk
				};
			}
		}

		public override global::Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, global::Unity.Jobs.JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			FixedChunkNativeArray<ClampDistanceData> fixedChunkNativeArray = dataList;
			FixedNativeList<GroupData> fixedNativeList = groupList;
			if (fixedNativeList == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedChunkNativeArray<ReferenceDataIndex> fixedChunkNativeArray2 = refDataList;
			if (fixedChunkNativeArray2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			MagicaPhysicsManager manager = Manager;
			if (manager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.ClampDistanceConstraint.ClampDistanceData> clampDistanceList = fixedChunkNativeArray.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.ClampDistanceConstraint.GroupData> nativeArray = fixedNativeList.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.ReferenceDataIndex> nativeArray2 = fixedChunkNativeArray2.ToJobArray();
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
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager4.Particle.InNextPosList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> basePosList = manager5.Particle.basePosList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList2 = basePosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager6.Particle.posList;
			MagicaPhysicsManager manager7 = Manager;
			if (manager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
			FixedChunkNativeArray<float> frictionList = manager7.Particle.frictionList;
			MagicaPhysicsManager manager8 = Manager;
			if (manager8 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> frictionList2 = frictionList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager8.Particle.Length, jobData: new ClampDistanceJob
			{
				runCount = runCount,
				clampDistanceList = clampDistanceList,
				groupList = nativeArray,
				refDataList = nativeArray2,
				teamDataList = teamDataList2,
				teamIdList = teamIdList2,
				flagList = flagList2,
				nextPosList = nextPosList,
				basePosList = basePosList2,
				posList = posList2,
				frictionList = frictionList2
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
		}
	}
}
