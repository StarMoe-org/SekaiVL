using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class SpringConstraint : PhysicsManagerConstraint
	{
		public struct GroupData
		{
			public int teamId;

			public int active;

			public float spring;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct SpringJob : global::Unity.Jobs.IJobParallelFor
		{
			public float updatePower;

			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.SpringConstraint.GroupData> groupList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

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
				if ((byte)(sbyte)((byte)((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag & (byte)1) == (byte)0)
				{
					return;
				}
				short springGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->springGroupIndex;
				if ((uint)springGroupIndex >> 31 << 31 == 0 && ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount > runCount)
				{
					void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupList);
					if (((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)springGroupIndex * (long)(uint)sizeof(GroupData)))->active != 0)
					{
						void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
						void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList);
						float spring = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)springGroupIndex * (long)(uint)sizeof(GroupData)))->spring;
						float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						double num2 = global::System.Math.Pow(1f - spring, updatePower);
						*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
						{
							x = x + (x2 - x) * (1f - (float)num2),
							y = y + (y2 - y) * (1f - (float)num2),
							z = z + (z2 - z) * (1f - (float)num2)
						};
					}
				}
			}
		}

		public FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			groupList = new FixedNativeList<GroupData>();
		}

		public override void Release()
		{
			groupList.Dispose();
		}

		public int AddGroup(int teamId, bool active, float spring)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			return groupList.Add(new GroupData
			{
				teamId = teamId,
				active = (active ? 1 : 0),
				spring = spring
			});
		}

		public override void RemoveTeam(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.springGroupIndex >> 31 << 31 == 0)
			{
				groupList.Remove(teamData.springGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, float spring)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.springGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.springGroupIndex];
				groupList[teamData.springGroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					active = (active ? 1 : 0),
					spring = spring
				};
			}
		}

		public override global::Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, global::Unity.Jobs.JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			FixedNativeList<GroupData> fixedNativeList = groupList;
			MagicaPhysicsManager manager = Manager;
			if (manager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.SpringConstraint.GroupData> nativeArray = fixedNativeList.ToJobArray();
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
			FixedChunkNativeArray<global::Unity.Mathematics.float3> basePosList = manager4.Particle.basePosList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList2 = basePosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager5.Particle.InNextPosList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager6.Particle.Length, jobData: new SpringJob
			{
				updatePower = updatePower,
				runCount = runCount,
				groupList = nativeArray,
				teamDataList = teamDataList2,
				teamIdList = teamIdList2,
				flagList = flagList2,
				basePosList = basePosList2,
				nextPosList = nextPosList
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
		}
	}
}
