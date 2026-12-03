using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class ClampPositionConstraint : PhysicsManagerConstraint
	{
		public struct GroupData
		{
			public int teamId;

			public int active;

			public CurveParam limitLength;

			public global::Unity.Mathematics.float3 axisRatio;

			public float velocityInfluence;

			public bool IsAxisCheck()
			{
				if (!(axisRatio.x < 0.999f))
				{
					if (axisRatio.y < 0.999f)
					{
						return true;
					}
					return axisRatio.z < 0.999f;
				}
				return true;
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct ClampPositionJob : global::Unity.Jobs.IJobParallelFor
		{
			public int runCount;

			public float maxMoveLength;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ClampPositionConstraint.GroupData> clampPositionGroupList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> depthList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> frictionList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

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
				short clampPositionGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->clampPositionGroupIndex;
				if ((uint)clampPositionGroupIndex >> 31 << 31 != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(clampPositionGroupList);
				float scaleRatio = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleRatio;
				GroupData* ptr = (GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)clampPositionGroupIndex * (long)(uint)sizeof(GroupData));
				int teamId = ptr->teamId;
				int active = ptr->active;
				float sval = ptr->limitLength.sval;
				float eval = ptr->limitLength.eval;
				CurveParam limitLength = ptr->limitLength;
				float cval = ptr->limitLength.cval;
				int useCurve = ptr->limitLength.useCurve;
				float x = ptr->axisRatio.x;
				float y = ptr->axisRatio.y;
				float z = ptr->axisRatio.z;
				float velocityInfluence = ptr->velocityInfluence;
				if (active != 0)
				{
					void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
					float t = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(depthList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
					float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					float num2 = limitLength.Evaluate(t);
					void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList);
					void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(frictionList);
					float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float num3 = *(float*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
					float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					float num4 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num3 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num3 * -0.5f + 1f > 1f)) ? (num3 * -0.5f + 1f) : 1f);
					float num5 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num4) & 0x7FFFFFFF) <= 2139095040u && !(num4 < 0f)) ? num4 : 0f);
					float num6;
					float num7;
					float num8;
					if (!(x < 0.999f) && !(y < 0.999f) && !(z < 0.999f))
					{
						num6 = z2 - z3;
						num7 = y2 - y3;
						num8 = x2 - x3;
					}
					else
					{
						void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList);
						float x4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
						float y4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
						float z4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
						float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
						float num9 = 1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4)));
						float num10 = w * num9;
						float num11 = num9 * -x4;
						float num12 = num9 * -y4;
						float num13 = num9 * -z4;
						float num14 = (y2 - y3) * num11 - (x2 - x3) * num12;
						float num15 = (z2 - z3) * num12 - (y2 - y3) * num13;
						float num16 = (x2 - x3) * num13 - (z2 - z3) * num11;
						float num17 = num15 + num15;
						float num18 = num16 + num16;
						float num19 = num14 + num14;
						float num20 = x2 - x3 + num10 * num17 + (num12 * num19 - num13 * num18);
						float num21 = y2 - y3 + num10 * num18 + (num13 * num17 - num11 * num19);
						float num22 = z2 - z3 + num10 * num19 + (num11 * num18 - num12 * num17);
						float num23 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num20) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num2 * x < num20)) ? num20 : (scaleRatio * num2 * x));
						float num24 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num21) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num2 * y < num21)) ? num21 : (scaleRatio * num2 * y));
						float num25 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num22) & 0x7FFFFFFF) <= 2139095040u && !(scaleRatio * num2 * z < num22)) ? num22 : (scaleRatio * num2 * z));
						float num26 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num23) & 0x7FFFFFFF) <= 2139095040u && !(num23 < -(scaleRatio * num2 * x))) ? num23 : (-(scaleRatio * num2 * x)));
						float num27 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num24) & 0x7FFFFFFF) <= 2139095040u && !(num24 < -(scaleRatio * num2 * y))) ? num24 : (-(scaleRatio * num2 * y)));
						float num28 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num25) & 0x7FFFFFFF) <= 2139095040u && !(num25 < -(scaleRatio * num2 * z))) ? num25 : (-(scaleRatio * num2 * z)));
						float num29 = x4 * num27 - y4 * num26;
						float num30 = num29 + num29;
						float num31 = y4 * num28 - z4 * num27;
						float num32 = z4 * num26 - x4 * num28;
						float num33 = num31 + num31;
						float num34 = num32 + num32;
						num6 = num28 + w * num30 + (x4 * num34 - y4 * num33);
						num7 = num27 + w * num34 + (z4 * num33 - x4 * num30);
						num8 = num26 + w * num33 + (y4 * num30 - z4 * num34);
					}
					float num35 = (float)global::System.Math.Sqrt(num6 * num6 + (num7 * num7 + num8 * num8));
					if (num35 > 1E-06f && num35 > scaleRatio * num2)
					{
						float num36 = scaleRatio * num2 / num35;
						num8 *= num36;
						num7 *= num36;
						num6 *= num36;
					}
					void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
					float num37 = x2 + num5 * (x2 + (x3 + num8 - x2) - x2);
					float num38 = y2 + num5 * (y2 + (y3 + num7 - y2) - y2);
					float num39 = z2 + num5 * (z2 + (z3 + num6 - z2) - z2);
					*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = num37,
						y = num38,
						z = num39
					};
					void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
					float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = x5 + (num37 - x2) * (1f - velocityInfluence),
						y = (num38 - y2) * (1f - velocityInfluence) + y5,
						z = (1f - velocityInfluence) * (num39 - z2) + z5
					};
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

		public int AddGroup(int teamId, bool active, BezierParam limitLength, global::Unity.Mathematics.float3 axisRatio, float velocityInfluence)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			CurveParam limitLength2 = default;
			limitLength2.Setup(limitLength);
			return groupList.Add(new GroupData
			{
				teamId = teamId,
				active = (active ? 1 : 0),
				limitLength = limitLength2,
				axisRatio = axisRatio,
				velocityInfluence = velocityInfluence
			});
		}

		public override void RemoveTeam(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.clampPositionGroupIndex >> 31 << 31 == 0)
			{
				groupList.Remove(teamData.clampPositionGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, BezierParam limitLength, global::Unity.Mathematics.float3 axisRatio, float velocityInfluence)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.clampPositionGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.clampPositionGroupIndex];
				CurveParam limitLength2 = groupData.limitLength;
				limitLength2.Setup(limitLength);
				groupList[teamData.clampPositionGroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					active = (active ? 1 : 0),
					limitLength = limitLength2,
					axisRatio = axisRatio,
					velocityInfluence = velocityInfluence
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
			global::Unity.Collections.NativeArray<global::MagicaCloth.ClampPositionConstraint.GroupData> clampPositionGroupList = fixedNativeList.ToJobArray();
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
			FixedChunkNativeArray<float> depthList = manager4.Particle.depthList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> depthList2 = depthList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> basePosList = manager5.Particle.basePosList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList2 = basePosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> baseRotList = manager6.Particle.baseRotList;
			MagicaPhysicsManager manager7 = Manager;
			if (manager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList2 = baseRotList.ToJobArray();
			FixedChunkNativeArray<float> frictionList = manager7.Particle.frictionList;
			MagicaPhysicsManager manager8 = Manager;
			if (manager8 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> frictionList2 = frictionList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager8.Particle.InNextPosList;
			MagicaPhysicsManager manager9 = Manager;
			if (manager9 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager9.Particle.posList;
			MagicaPhysicsManager manager10 = Manager;
			if (manager10 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager10.Particle.Length, jobData: new ClampPositionJob
			{
				runCount = runCount,
				maxMoveLength = dtime,
				clampPositionGroupList = clampPositionGroupList,
				teamDataList = teamDataList2,
				teamIdList = teamIdList2,
				flagList = flagList2,
				depthList = depthList2,
				basePosList = basePosList2,
				baseRotList = baseRotList2,
				frictionList = frictionList2,
				nextPosList = nextPosList,
				posList = posList2
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
		}
	}
}
