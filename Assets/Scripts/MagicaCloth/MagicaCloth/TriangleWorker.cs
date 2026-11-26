using System;
using ReSekai.Decompiler;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class TriangleWorker : PhysicsManagerWorker
	{
		[global::System.SerializableAttribute]
		public struct TriangleRotationData
		{
			public int targetIndex;

			public int triangleCount;

			public int triangleStartIndex;

			public global::Unity.Mathematics.quaternion localRot;

			public bool IsValid()
			{
				return triangleCount > 0;
			}
		}

		public struct GroupData
		{
			public int teamId;

			public ChunkData triangleDataChunk;

			public ChunkData triangleIndexChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct TriangleRotationJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleWorker.TriangleRotationData> triangleDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> triangleIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleWorker.GroupData> groupList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			public unsafe void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if (!particleFlag.IsValid() || !particleFlag.IsFlag(1024u))
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				uint flag = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag;
				if (((flag & 1) | (((flag >> 8) & 1) << 8)) != 1)
				{
					return;
				}
				short triangleWorkerGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->triangleWorkerGroupIndex;
				if ((uint)triangleWorkerGroupIndex >> 31 << 31 != 0)
				{
					return;
				}
				int startIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex;
				float x = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->quaternionScale.x;
				float y = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->quaternionScale.y;
				float z = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->quaternionScale.z;
				float w = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->quaternionScale.w;
				if ((((flag >> 2) & 1) << 2 != 0 && particleFlag.IsKinematic()) || index - startIndex < 0)
				{
					return;
				}
				int startIndex2 = ((GroupData*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupList) + (long)(ushort)triangleWorkerGroupIndex * (long)(uint)sizeof(GroupData)))->triangleDataChunk.startIndex;
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(triangleDataList);
				int num2 = ((TriangleRotationData*)((byte*)unsafeBufferPointerWithoutChecks3 + (startIndex2 + (index - startIndex)) * (uint)sizeof(TriangleRotationData)))->triangleCount;
				if (num2 >= 1)
				{
					float x2 = ((TriangleRotationData*)((byte*)unsafeBufferPointerWithoutChecks3 + (startIndex2 + (index - startIndex)) * (uint)sizeof(TriangleRotationData)))->localRot.value.x;
					float y2 = ((TriangleRotationData*)((byte*)unsafeBufferPointerWithoutChecks3 + (startIndex2 + (index - startIndex)) * (uint)sizeof(TriangleRotationData)))->localRot.value.y;
					float z2 = ((TriangleRotationData*)((byte*)unsafeBufferPointerWithoutChecks3 + (startIndex2 + (index - startIndex)) * (uint)sizeof(TriangleRotationData)))->localRot.value.z;
					float w2 = ((TriangleRotationData*)((byte*)unsafeBufferPointerWithoutChecks3 + (startIndex2 + (index - startIndex)) * (uint)sizeof(TriangleRotationData)))->localRot.value.w;
					while (num2 != 1)
					{
						num2 += -1;
					}
					if (1 == 0)
					{
					}
					global::ReSekai.Decompiler.Unrecovered.At(169198992uL);
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
					{
						value = 
						{
							x = x * x2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL) + (w * w2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL) + z * z2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL)) - y * y2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL),
							y = y * y2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL) + (w * w2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL) + x * x2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL)) - z * z2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL),
							z = z * z2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL) + (w * w2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL) + y * y2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL)) - x * x2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL),
							w = w * w2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL) - (x * x2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL) + y * y2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL)) - z * z2 * global::ReSekai.Decompiler.Unrecovered.Value<float>(169199156uL)
						}
					};
				}
			}
		}

		private FixedChunkNativeArray<TriangleRotationData> triangleDataList;

		private FixedChunkNativeArray<int> triangleIndexList;

		public FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			triangleDataList = new FixedChunkNativeArray<TriangleRotationData>();
			triangleIndexList = new FixedChunkNativeArray<int>();
			groupList = new FixedNativeList<GroupData>();
		}

		public override void Release()
		{
			triangleDataList.Dispose();
			triangleIndexList.Dispose();
			groupList.Dispose();
		}

		public int AddGroup(int teamId, TriangleRotationData[] dataArray, int[] indexArray)
		{
			if (dataArray != null)
			{
				if (indexArray == null)
				{
					return -1;
				}
				if (dataArray.Length == 0)
				{
					return -1;
				}
				if (indexArray.Length == 0)
				{
					return -1;
				}
				PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
				ChunkData triangleDataChunk = triangleDataList.AddChunk(dataArray.Length);
				ChunkData triangleIndexChunk = triangleIndexList.AddChunk(indexArray.Length);
				triangleDataList.ToJobArray().CopyFromFast(triangleDataChunk.startIndex, dataArray);
				triangleIndexList.ToJobArray().CopyFromFast(triangleIndexChunk.startIndex, indexArray);
				return groupList.Add(new GroupData
				{
					teamId = teamId,
					triangleDataChunk = triangleDataChunk,
					triangleIndexChunk = triangleIndexChunk
				});
			}
			return -1;
		}

		public override void RemoveGroup(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.triangleWorkerGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.triangleWorkerGroupIndex];
				triangleDataList.RemoveChunk(groupData.triangleDataChunk);
				triangleIndexList.RemoveChunk(groupData.triangleIndexChunk);
				groupList.Remove(teamData.triangleWorkerGroupIndex);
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
			FixedChunkNativeArray<TriangleRotationData> fixedChunkNativeArray = triangleDataList;
			FixedChunkNativeArray<int> fixedChunkNativeArray2 = triangleIndexList;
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
			global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleWorker.TriangleRotationData> nativeArray = fixedChunkNativeArray.ToJobArray();
			global::Unity.Collections.NativeArray<int> nativeArray2 = fixedChunkNativeArray2.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleWorker.GroupData> nativeArray3 = fixedNativeList.ToJobArray();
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
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager4.Particle.posList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> rotList = manager5.Particle.rotList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList2 = rotList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager6.Particle.Length, jobData: new TriangleRotationJob
			{
				triangleDataList = nativeArray,
				triangleIndexList = nativeArray2,
				groupList = nativeArray3,
				teamDataList = teamDataList2,
				teamIdList = teamIdList2,
				flagList = flagList2,
				posList = posList2,
				rotList = rotList2
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
		}
	}
}
