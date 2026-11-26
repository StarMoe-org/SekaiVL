using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class TwistConstraint : PhysicsManagerConstraint
	{
		[global::System.SerializableAttribute]
		public struct TwistData
		{
			public ushort vertexIndex0;

			public ushort vertexIndex1;

			public bool IsValid()
			{
				if (vertexIndex0 != 0)
				{
					return true;
				}
				return vertexIndex1 != 0;
			}
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public float recoveryPower;

			public ChunkData dataChunk;

			public ChunkData refChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct TwistJob2 : global::Unity.Jobs.IJobParallelFor
		{
			public int runCount;

			public float updatePower;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.TwistConstraint.TwistData> dataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ReferenceDataIndex> refDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.TwistConstraint.GroupData> groupList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> frictionList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> outNextPosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			public unsafe void Execute(int index)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(outNextPosList);
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				global::Unity.Mathematics.float3 float5 = *(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3));
				float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if (!particleFlag.IsValid() || particleFlag.IsFixed())
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				short twistGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->twistGroupIndex;
				if ((uint)twistGroupIndex >> 31 << 31 != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupList);
				if (((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)twistGroupIndex * (long)(uint)sizeof(GroupData)))->active == 0)
				{
					return;
				}
				int startIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex;
				long num2 = (index - startIndex + ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)twistGroupIndex * (long)(uint)sizeof(GroupData)))->refChunk.startIndex) & 0x1FFFFFFFFFFFFFFFL;
				void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(refDataList);
				int num3 = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks6 + num2 * (uint)sizeof(ReferenceDataIndex)))->count;
				if (num3 == 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(frictionList);
				float recoveryPower = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)twistGroupIndex * (long)(uint)sizeof(GroupData)))->recoveryPower;
				float num4 = *(float*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				float num5 = updatePower;
				if (num3 < 1)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList);
				int startIndex2 = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks6 + num2 * (uint)sizeof(ReferenceDataIndex)))->startIndex;
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				int startIndex3 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)twistGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.startIndex;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				int num6 = startIndex2 + startIndex3;
				int num7 = 0;
				float num8 = 0f;
				float num9 = 0f;
				float num10 = 0f;
				while (true)
				{
					TwistData twistData = *(TwistData*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList) + (num6 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(TwistData));
					if ((ushort)(twistData.vertexIndex0 | twistData.vertexIndex1) != 0)
					{
						void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
						void* unsafeBufferPointerWithoutChecks10 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList);
						float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + (twistData.vertexIndex1 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + (twistData.vertexIndex1 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + (twistData.vertexIndex1 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (twistData.vertexIndex1 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (twistData.vertexIndex1 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (twistData.vertexIndex1 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						global::Unity.Mathematics.quaternion quaternion2 = MathUtility.FromToRotation(new global::Unity.Mathematics.float3
						{
							x = x4 - x,
							y = y4 - y,
							z = z4 - z
						}, new global::Unity.Mathematics.float3
						{
							x = x3 - x2,
							y = y3 - y2,
							z = z3 - z2
						}, ((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(recoveryPower * num5) & 0x7FFFFFFF) <= 2139095040u && !(recoveryPower * num5 > 1f)) ? (recoveryPower * num5) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(recoveryPower * num5) & 0x7FFFFFFF) <= 2139095040u && !(recoveryPower * num5 > 1f)) ? (recoveryPower * num5) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(recoveryPower * num5) & 0x7FFFFFFF) <= 2139095040u && !(recoveryPower * num5 > 1f)) ? (recoveryPower * num5) : 1f) : 0f);
						int num11 = num7 + 1;
						float num12 = num8 + (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num4 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num4 * -0.5f + 1f > 1f)) ? (num4 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num4 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num4 * -0.5f + 1f > 1f)) ? (num4 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num4 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num4 * -0.5f + 1f > 1f)) ? (num4 * -0.5f + 1f) : 1f) : 0f) * (x + (x4 - x) * 0.5f - (x4 - x + ((z4 - z) * quaternion2.value.y - quaternion2.value.z * (y4 - y) + ((z4 - z) * quaternion2.value.y - quaternion2.value.z * (y4 - y))) * quaternion2.value.w + (quaternion2.value.y * ((y4 - y) * quaternion2.value.x - (x4 - x) * quaternion2.value.y + ((y4 - y) * quaternion2.value.x - (x4 - x) * quaternion2.value.y)) - quaternion2.value.z * ((x4 - x) * quaternion2.value.z - (z4 - z) * quaternion2.value.x + ((x4 - x) * quaternion2.value.z - (z4 - z) * quaternion2.value.x)))) * 0.5f - x);
						float num13 = num9 + (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num4 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num4 * -0.5f + 1f > 1f)) ? (num4 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num4 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num4 * -0.5f + 1f > 1f)) ? (num4 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num4 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num4 * -0.5f + 1f > 1f)) ? (num4 * -0.5f + 1f) : 1f) : 0f) * (y + (y4 - y) * 0.5f - (y4 - y + ((x4 - x) * quaternion2.value.z - (z4 - z) * quaternion2.value.x + ((x4 - x) * quaternion2.value.z - (z4 - z) * quaternion2.value.x)) * quaternion2.value.w + (quaternion2.value.z * ((z4 - z) * quaternion2.value.y - quaternion2.value.z * (y4 - y) + ((z4 - z) * quaternion2.value.y - quaternion2.value.z * (y4 - y))) - quaternion2.value.x * ((y4 - y) * quaternion2.value.x - (x4 - x) * quaternion2.value.y + ((y4 - y) * quaternion2.value.x - (x4 - x) * quaternion2.value.y)))) * 0.5f - y);
						num10 += (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num4 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num4 * -0.5f + 1f > 1f)) ? (num4 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num4 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num4 * -0.5f + 1f > 1f)) ? (num4 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num4 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num4 * -0.5f + 1f > 1f)) ? (num4 * -0.5f + 1f) : 1f) : 0f) * (z + (z4 - z) * 0.5f - (z4 - z + quaternion2.value.w * ((y4 - y) * quaternion2.value.x - (x4 - x) * quaternion2.value.y + ((y4 - y) * quaternion2.value.x - (x4 - x) * quaternion2.value.y)) + (quaternion2.value.x * ((x4 - x) * quaternion2.value.z - (z4 - z) * quaternion2.value.x + ((x4 - x) * quaternion2.value.z - (z4 - z) * quaternion2.value.x)) - quaternion2.value.y * ((z4 - z) * quaternion2.value.y - quaternion2.value.z * (y4 - y) + ((z4 - z) * quaternion2.value.y - quaternion2.value.z * (y4 - y))))) * 0.5f - z);
						num9 = num13;
						num8 = num12;
						num7 = num11;
					}
					if (num3 == 1)
					{
						break;
					}
					num6++;
					num3 += -1;
				}
				if (num7 >= 1)
				{
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(outNextPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = x + num8 / (float)num7,
						y = y + num9 / (float)num7,
						z = z + num10 / (float)num7
					};
					void* unsafeBufferPointerWithoutChecks11 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
					float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = num8 / (float)num7 * 0.9f + x5,
						y = num9 / (float)num7 * 0.9f + y5,
						z = num10 / (float)num7 * 0.9f + z5
					};
				}
			}
		}

		private FixedChunkNativeArray<TwistData> dataList;

		private FixedChunkNativeArray<ReferenceDataIndex> refDataList;

		public FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<TwistData>();
			refDataList = new FixedChunkNativeArray<ReferenceDataIndex>();
			groupList = new FixedNativeList<GroupData>();
		}

		public override void Release()
		{
			dataList.Dispose();
			refDataList.Dispose();
			groupList.Dispose();
		}

		public int AddGroup(int teamId, bool active, float recoveryPower, TwistData[] dataArray, ReferenceDataIndex[] refArray)
		{
			if (dataArray != null)
			{
				int num = dataArray.Length;
				if (num == 0)
				{
					return -1;
				}
				ChunkData dataChunk = dataList.AddChunk(num);
				ChunkData refChunk = refDataList.AddChunk(refArray.Length);
				dataList.ToJobArray().CopyFromFast(dataChunk.startIndex, dataArray);
				refDataList.ToJobArray().CopyFromFast(refChunk.startIndex, refArray);
				FixedNativeList<GroupData> fixedNativeList = groupList;
				if (fixedNativeList == null)
				{
					throw new global::System.NullReferenceException();
				}
				return fixedNativeList.Add(new GroupData
				{
					teamId = teamId,
					active = (active ? 1 : 0),
					recoveryPower = recoveryPower,
					dataChunk = dataChunk,
					refChunk = refChunk
				});
			}
			return -1;
		}

		public override void RemoveTeam(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.twistGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.twistGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				refDataList.RemoveChunk(groupData.refChunk);
				groupList.Remove(teamData.twistGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, float recoveryPower)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.twistGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.twistGroupIndex];
				groupList[teamData.twistGroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					active = (active ? 1 : 0),
					recoveryPower = recoveryPower,
					dataChunk = groupData.dataChunk,
					refChunk = groupData.refChunk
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
				FixedChunkNativeArray<TwistData> fixedChunkNativeArray = dataList;
				FixedChunkNativeArray<ReferenceDataIndex> fixedChunkNativeArray2 = refDataList;
				if (fixedChunkNativeArray2 == null)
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
				global::Unity.Collections.NativeArray<global::MagicaCloth.TwistConstraint.TwistData> nativeArray = fixedChunkNativeArray.ToJobArray();
				global::Unity.Collections.NativeArray<global::MagicaCloth.ReferenceDataIndex> nativeArray2 = fixedChunkNativeArray2.ToJobArray();
				global::Unity.Collections.NativeArray<global::MagicaCloth.TwistConstraint.GroupData> nativeArray3 = fixedNativeList.ToJobArray();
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
				FixedChunkNativeArray<float> frictionList = manager6.Particle.frictionList;
				MagicaPhysicsManager manager7 = Manager;
				if (manager7 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<float> frictionList2 = frictionList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> outNextPosList = manager7.Particle.OutNextPosList;
				MagicaPhysicsManager manager8 = Manager;
				if (manager8 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> outNextPosList2 = outNextPosList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager8.Particle.posList;
				MagicaPhysicsManager manager9 = Manager;
				if (manager9 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
				result = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager9.Particle.Length, jobData: new TwistJob2
				{
					runCount = runCount,
					updatePower = updatePower,
					dataList = nativeArray,
					refDataList = nativeArray2,
					groupList = nativeArray3,
					teamDataList = teamDataList2,
					teamIdList = teamIdList2,
					flagList = flagList2,
					basePosList = basePosList2,
					nextPosList = nextPosList,
					frictionList = frictionList2,
					outNextPosList = outNextPosList2,
					posList = posList2
				}, innerloopBatchCount: 64, dependsOn: jobHandle);
				Manager.Particle.SwitchingNextPosList();
			}
			return result;
		}
	}
}
