using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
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

			public unsafe void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if (!particleFlag.IsValid() || particleFlag.IsFixed() || particleFlag.IsCollider())
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				uint flag = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag;
				if ((((((flag & 1) == 0) ? 1 : 0) & 1) | ((((((flag >> 5) & 1) == 0) ? 1 : 0) & 1) << 5)) != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(collisionLinkIdList);
				int num2 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				*(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = 0;
				if (num2 < 1)
				{
					return;
				}
				PhysicsManagerParticleData.ParticleFlag particleFlag2 = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (long)(uint)num2 * (long)(uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if (!particleFlag2.IsValid() || !particleFlag2.IsCollider())
				{
					return;
				}
				float num3 = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(frictionList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				if (!(num3 < 1E-06f))
				{
					void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList);
					void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
					void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
					float x = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
					float y = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
					float z = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
					float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
					float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->z;
					float num4 = 1f / (w * w + (z * z + (x * x + y * y)));
					void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList);
					float num5 = w * num4;
					float num6 = num4 * -x;
					float num7 = num4 * -y;
					float num8 = num4 * -z;
					float num9 = (y2 - y3) * num6 - (x2 - x3) * num7;
					float num10 = (z2 - z3) * num7 - (y2 - y3) * num8;
					float num11 = (x2 - x3) * num8 - (z2 - z3) * num6;
					float num12 = num10 + num10;
					float num13 = num11 + num11;
					float num14 = num9 + num9;
					float x4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
					float y4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
					float z4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
					float w2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
					float num15 = x2 - x3 + num5 * num12 + (num7 * num14 - num8 * num13);
					float num16 = y2 - y3 + num5 * num13 + (num8 * num12 - num6 * num14);
					float num17 = z2 - z3 + num5 * num14 + (num6 * num13 - num7 * num12);
					float num18 = x4 * num16 - y4 * num15;
					float num19 = y4 * num17 - z4 * num16;
					float num20 = z4 * num15 - x4 * num17;
					float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(uint)num2 * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->z;
					float num21 = num19 + num19;
					float num22 = num20 + num20;
					float num23 = num18 + num18;
					float num24 = x5 + (num15 + w2 * num21 + (y4 * num23 - z4 * num22)) - x2;
					float num25 = y5 + (num16 + w2 * num22 + (z4 * num21 - x4 * num23)) - y2;
					float num26 = z5 + (num17 + w2 * num23 + (x4 * num22 - y4 * num21)) - z2;
					float num27 = (float)global::System.Math.Sqrt(num26 * num26 + (num24 * num24 + num25 * num25));
					if (!(num27 < 1E-06f))
					{
						void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(collisionNormalList);
						float x6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						double num28 = global::System.Math.Pow(num26 / num27 * z6 + (num24 / num27 * x6 + num25 / num27 * y6), 0.5);
						float num29 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num3) & 0x7FFFFFFF) <= 2139095040u && !(num3 > 1f)) ? num3 : 1f);
						void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
						float num30 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num29) & 0x7FFFFFFF) <= 2139095040u && !(num29 < 0f)) ? num29 : 0f);
						float num31 = (float)num28;
						float num32 = 0f;
						float num33 = num31;
						uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
						uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
						float num36 = num30 * ((num33 == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 & num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num35)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num34)) : ((!(num33 > num32)) ? num32 : num33))))));
						float num37 = x2 + num24 * num36;
						float num38 = y2 + num25 * num36;
						float num39 = z2 + num26 * num36;
						*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
						{
							x = num37,
							y = num38,
							z = num39
						};
						void* unsafeBufferPointerWithoutChecks10 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
						float x7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
						{
							x = x7 + (num37 - x2) * 0.75f,
							y = y7 + (num38 - y2) * 0.75f,
							z = z7 + (num39 - z2) * 0.75f
						};
					}
				}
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
