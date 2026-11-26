using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class ClampDistance2Constraint : PhysicsManagerConstraint
	{
		[global::System.SerializableAttribute]
		public struct ClampDistance2Data
		{
			public int vertexIndex;

			public int parentVertexIndex;

			public float length;
		}

		[global::System.SerializableAttribute]
		public struct ClampDistance2RootInfo
		{
			public ushort startIndex;

			public ushort dataLength;
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public float minRatio;

			public float maxRatio;

			public float velocityInfluence;

			public ChunkData dataChunk;

			public ChunkData rootInfoChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct ClampDistance2Job : global::Unity.Jobs.IJobParallelFor
		{
			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ClampDistance2Constraint.ClampDistance2Data> dataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ClampDistance2Constraint.ClampDistance2RootInfo> rootInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> rootTeamList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ClampDistance2Constraint.GroupData> groupList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> frictionList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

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
				short clampDistance2GroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->clampDistance2GroupIndex;
				if ((uint)clampDistance2GroupIndex >> 31 << 31 != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupList);
				if (((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)clampDistance2GroupIndex * (long)(uint)sizeof(GroupData)))->active == 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rootInfoList);
				ushort dataLength = ((ClampDistance2RootInfo*)((byte*)unsafeBufferPointerWithoutChecks3 + (rootIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(ClampDistance2RootInfo)))->dataLength;
				if ((ulong)dataLength == 0)
				{
					return;
				}
				float scaleRatio = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleRatio;
				int startIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex;
				float minRatio = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)clampDistance2GroupIndex * (long)(uint)sizeof(GroupData)))->minRatio;
				float maxRatio = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)clampDistance2GroupIndex * (long)(uint)sizeof(GroupData)))->maxRatio;
				float velocityInfluence = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)clampDistance2GroupIndex * (long)(uint)sizeof(GroupData)))->velocityInfluence;
				ushort startIndex2 = ((ClampDistance2RootInfo*)((byte*)unsafeBufferPointerWithoutChecks3 + (rootIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(ClampDistance2RootInfo)))->startIndex;
				int num2 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(ushort)clampDistance2GroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.startIndex + startIndex2;
				long num3 = dataLength;
				while (true)
				{
					void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
					int parentVertexIndex = ((ClampDistance2Data*)((byte*)unsafeBufferPointerWithoutChecks4 + num2 * (uint)sizeof(ClampDistance2Data)))->parentVertexIndex;
					int vertexIndex;
					float x;
					float y;
					float z;
					float x2;
					float y2;
					float z2;
					float num4;
					float num5;
					float num6;
					if ((uint)parentVertexIndex >> 31 << 31 == 0)
					{
						vertexIndex = ((ClampDistance2Data*)((byte*)unsafeBufferPointerWithoutChecks4 + num2 * (uint)sizeof(ClampDistance2Data)))->vertexIndex;
						void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList);
						float length = ((ClampDistance2Data*)((byte*)unsafeBufferPointerWithoutChecks4 + num2 * (uint)sizeof(ClampDistance2Data)))->length;
						PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)unsafeBufferPointerWithoutChecks5 + ((vertexIndex + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
						if (particleFlag.IsValid() && !particleFlag.IsFixed())
						{
							void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
							x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (vertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
							y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (vertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
							z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (vertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
							x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (parentVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
							y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (parentVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
							z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (parentVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
							if (!((float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))) > 1E-06f))
							{
								num4 = x - x2;
								num5 = y - y2;
								num6 = z - z2;
							}
							else
							{
								float num7;
								if ((float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))) > maxRatio * (scaleRatio * length))
								{
									num7 = maxRatio * (scaleRatio * length) / (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)));
								}
								else
								{
									if (!((float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))) < minRatio * (scaleRatio * length)))
									{
										num4 = x - x2;
										num5 = y - y2;
										num6 = z - z2;
										goto IL_0893;
									}
									num7 = minRatio * (scaleRatio * length) / (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)));
								}
								num4 = (x - x2) * num7;
								num5 = (y - y2) * num7;
								num6 = (z - z2) * num7;
							}
							goto IL_0893;
						}
					}
					IL_0aa7:
					if (num3 == 1L)
					{
						break;
					}
					num2++;
					num3 += -1L;
					continue;
					IL_0893:
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + ((vertexIndex + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = x2 + num4,
						y = y2 + num5,
						z = z2 + num6
					};
					void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
					float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + ((vertexIndex + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + ((vertexIndex + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + ((vertexIndex + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + ((vertexIndex + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = (1f - velocityInfluence) * (x2 + num4 - x) + x3,
						y = (1f - velocityInfluence) * (y2 + num5 - y) + y3,
						z = (1f - velocityInfluence) * (z2 + num6 - z) + z3
					};
					goto IL_0aa7;
				}
			}
		}

		private FixedChunkNativeArray<ClampDistance2Data> dataList;

		private FixedChunkNativeArray<ClampDistance2RootInfo> rootInfoList;

		public FixedNativeList<GroupData> groupList;

		private FixedChunkNativeArray<int> rootTeamList;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<ClampDistance2Data>();
			rootInfoList = new FixedChunkNativeArray<ClampDistance2RootInfo>();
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

		public int AddGroup(int teamId, bool active, float minRatio, float maxRatio, float velocityInfluence, ClampDistance2Data[] dataArray, ClampDistance2RootInfo[] rootInfoArray)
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
							active = (active ? 1 : 0),
							minRatio = minRatio,
							maxRatio = maxRatio,
							velocityInfluence = velocityInfluence,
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

		public override void RemoveTeam(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.clampDistance2GroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.clampDistance2GroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				rootInfoList.RemoveChunk(groupData.rootInfoChunk);
				rootTeamList.RemoveChunk(groupData.rootInfoChunk);
				groupList.Remove(teamData.clampDistance2GroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, float minRatio, float maxRatio, float velocityInfluence)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.clampDistance2GroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.clampDistance2GroupIndex];
				groupList[teamData.clampDistance2GroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					active = (active ? 1 : 0),
					minRatio = minRatio,
					maxRatio = maxRatio,
					velocityInfluence = velocityInfluence,
					dataChunk = groupData.dataChunk,
					rootInfoChunk = groupData.rootInfoChunk
				};
			}
		}

		public override global::Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, global::Unity.Jobs.JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			FixedChunkNativeArray<ClampDistance2Data> fixedChunkNativeArray = dataList;
			FixedChunkNativeArray<ClampDistance2RootInfo> fixedChunkNativeArray2 = rootInfoList;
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
			global::Unity.Collections.NativeArray<global::MagicaCloth.ClampDistance2Constraint.ClampDistance2Data> nativeArray = fixedChunkNativeArray.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.ClampDistance2Constraint.GroupData> nativeArray2 = fixedNativeList.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.ClampDistance2Constraint.ClampDistance2RootInfo> nativeArray3 = fixedChunkNativeArray2.ToJobArray();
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
			FixedChunkNativeArray<float> frictionList = manager3.Particle.frictionList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> frictionList2 = frictionList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager4.Particle.InNextPosList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager5.Particle.posList;
			int length = rootTeamList.Length;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
			return new ClampDistance2Job
			{
				runCount = runCount,
				dataList = nativeArray,
				rootInfoList = nativeArray3,
				rootTeamList = nativeArray4,
				groupList = nativeArray2,
				teamDataList = teamDataList2,
				flagList = flagList2,
				frictionList = frictionList2,
				nextPosList = nextPosList,
				posList = posList2
			}.Schedule(length, 8, jobHandle);
		}
	}
}
