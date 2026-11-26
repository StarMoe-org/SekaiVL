using System;
using ReSekai.Decompiler;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class ColliderExtrusionConstraint : PhysicsManagerConstraint
	{
		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CollisionExtrusionJob : global::Unity.Jobs.IJobParallelFor
		{
			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList;

			public global::Unity.Collections.NativeArray<int> collisionLinkIdList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> frictionList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> collisionNormalList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			public void Execute(int index)
			{
				throw global::ReSekai.Decompiler.Unrecovered.Fail(169003964uL);
			}
		}

		public override void Create()
		{
		}

		public override void RemoveTeam(int teamId)
		{
		}

		public override void Release()
		{
		}

		public override global::Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, global::Unity.Jobs.JobHandle jobHandle)
		{
			if (Manager.Particle.ColliderCount < 1)
			{
				return jobHandle;
			}
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = Manager.Particle.flagList;
			MagicaPhysicsManager manager = Manager;
			if (manager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
			FixedChunkNativeArray<int> teamIdList = manager.Particle.teamIdList;
			MagicaPhysicsManager manager2 = Manager;
			if (manager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> teamIdList2 = teamIdList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager2.Particle.InNextPosList;
			MagicaPhysicsManager manager3 = Manager;
			if (manager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> inNextRotList = manager3.Particle.InNextRotList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList = inNextRotList.ToJobArray();
			FixedChunkNativeArray<int> collisionLinkIdList = manager4.Particle.collisionLinkIdList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> collisionLinkIdList2 = collisionLinkIdList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager5.Particle.posList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> rotList = manager6.Particle.rotList;
			MagicaPhysicsManager manager7 = Manager;
			if (manager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList2 = rotList.ToJobArray();
			FixedChunkNativeArray<float> frictionList = manager7.Particle.frictionList;
			MagicaPhysicsManager manager8 = Manager;
			if (manager8 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> frictionList2 = frictionList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> collisionNormalList = manager8.Particle.collisionNormalList;
			MagicaPhysicsManager manager9 = Manager;
			if (manager9 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> collisionNormalList2 = collisionNormalList.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager9.Team.teamDataList;
			MagicaPhysicsManager manager10 = Manager;
			if (manager10 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager10.Particle.Length, jobData: new CollisionExtrusionJob
			{
				runCount = runCount,
				flagList = flagList2,
				teamIdList = teamIdList2,
				nextPosList = nextPosList,
				nextRotList = nextRotList,
				collisionLinkIdList = collisionLinkIdList2,
				posList = posList2,
				rotList = rotList2,
				frictionList = frictionList2,
				collisionNormalList = collisionNormalList2,
				teamDataList = teamDataList2
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
		}
	}
}
