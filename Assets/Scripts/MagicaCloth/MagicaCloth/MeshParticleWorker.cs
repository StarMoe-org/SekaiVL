using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class MeshParticleWorker : PhysicsManagerWorker
	{
		private struct CreateData
		{
			public int vertexIndex;

			public int particleIndex;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct VertexToParticleJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> vertexToParticleList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeParallelMultiHashMap<int, int> vertexToParticleMap;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<short> virtualVertexMeshIndexList;

			[global::Unity.Collections.WriteOnlyAttribute]
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList;

			private global::Unity.Collections.NativeParallelMultiHashMapIterator<int> iterator;

			public unsafe void Execute(int index)
			{
				int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertexToParticleList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if ((uint)num >> 31 << 31 != 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexMeshIndexList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualMeshInfoList);
				short num2 = *(short*)((byte*)unsafeBufferPointerWithoutChecks + (long)(uint)num * (long)(uint)sizeof(short));
				uint flag = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + (num2 + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->flag;
				if (((flag >> 5) & 1) << 5 != 0 || (flag & 1) == 0 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + (num2 + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->meshUseCount < 1 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + (num2 + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->vertexUseCount < 1 || !vertexToParticleMap.TryGetFirstValue(num, out var item, out iterator))
				{
					return;
				}
				global::Unity.Mathematics.float3 float5 = *(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList) + (long)(uint)num * (long)(uint)sizeof(global::Unity.Mathematics.float3));
				global::Unity.Mathematics.quaternion quaternion2 = *(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList) + (long)(uint)num * (long)(uint)sizeof(global::Unity.Mathematics.quaternion));
				int num3 = item;
				while (true)
				{
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBasePosList) + num3 * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBaseRotList) + (num3 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
					if (!vertexToParticleMap.TryGetNextValue(out var item2, ref iterator))
					{
						break;
					}
					num3 = item2;
				}
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct ParticleToVertexJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> vertexToParticleList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeParallelMultiHashMap<int, int> vertexToParticleMap;

			[global::Unity.Collections.WriteOnlyAttribute]
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> virtualRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<byte> virtualVertexFlagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<short> virtualVertexMeshIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> particleFlagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> particlePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> particleRotList;

			private global::Unity.Collections.NativeParallelMultiHashMapIterator<int> iterator;

			public unsafe void Execute(int index)
			{
				int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(vertexToParticleList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if ((uint)num >> 31 << 31 != 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexMeshIndexList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualMeshInfoList);
				short num2 = *(short*)((byte*)unsafeBufferPointerWithoutChecks + (long)(uint)num * (long)(uint)sizeof(short));
				uint flag = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + (num2 + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->flag;
				if (((flag >> 5) & 1) << 5 != 0 || (flag & 1) == 0 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + (num2 + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->meshUseCount < 1 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + (num2 + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->vertexUseCount < 1 || !vertexToParticleMap.TryGetFirstValue(num, out var item, out iterator))
				{
					return;
				}
				int num3 = item;
				int num4 = 0;
				float num5 = 0f;
				float num6 = 0f;
				float num7 = 0f;
				float z;
				float x;
				float y;
				while (true)
				{
					if (((PhysicsManagerParticleData.ParticleFlag)(*(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(particleFlagList) + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag)))).IsKinematic())
					{
						void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
						if ((byte)(sbyte)((byte)(sbyte)((uint)(byte)((PhysicsManagerTeamData.TeamData*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList) + *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag >> (2 & 7)) & (byte)1) << 2 != 0)
						{
							return;
						}
					}
					void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(particlePosList);
					z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + num3 * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + num3 * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + num3 * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					if (!vertexToParticleMap.TryGetNextValue(out var item2, ref iterator))
					{
						break;
					}
					num3 = item2;
					num4++;
					num5 += x;
					num6 += y;
					num7 += z;
				}
				if (num4 + 1 >= 1)
				{
					if (1 == 0)
					{
					}
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualPosList) + (long)(uint)num * (long)(uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = (num5 + x) / (float)(num4 + 1),
						y = (num6 + y) / (float)(num4 + 1),
						z = (num7 + z) / (float)(num4 + 1)
					};
					global::ReSekai.Decompiler.Unrecovered.At(169183924uL);
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualRotList) + (long)(uint)num * (long)(uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
					{
						value = 
						{
							x = global::ReSekai.Decompiler.Unrecovered.Value<float>(169183940uL),
							y = global::ReSekai.Decompiler.Unrecovered.Value<float>(169183940uL),
							z = global::ReSekai.Decompiler.Unrecovered.Value<float>(169183940uL),
							w = global::ReSekai.Decompiler.Unrecovered.Value<float>(169183940uL)
						}
					};
					((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexFlagList))[(long)(uint)num * (long)(uint)sizeof(byte)] = 1;
				}
			}
		}

		private ExNativeMultiHashMap<int, int> vertexToParticleMap;

		private FixedNativeListWithCount<int> vertexToParticleList;

		private global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::MagicaCloth.MeshParticleWorker.CreateData>> groupCreateDict = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::MagicaCloth.MeshParticleWorker.CreateData>>();

		public override void Create()
		{
			vertexToParticleMap = new ExNativeMultiHashMap<int, int>();
			vertexToParticleList = new FixedNativeListWithCount<int>();
			vertexToParticleList.SetEmptyElement(-1);
		}

		public override void Release()
		{
			vertexToParticleMap.Dispose();
			vertexToParticleList.Dispose();
		}

		public void Add(int group, int vindex, int pindex)
		{
			vertexToParticleMap.Add(vindex, pindex);
			int num = vertexToParticleList.Add(vindex);
			if (!groupCreateDict.ContainsKey(group))
			{
				groupCreateDict.Add(group, new global::System.Collections.Generic.List<global::MagicaCloth.MeshParticleWorker.CreateData>());
			}
			groupCreateDict[group].Add(new CreateData
			{
				vertexIndex = vindex,
				particleIndex = pindex
			});
		}

		public override void RemoveGroup(int group)
		{
			if (!groupCreateDict.ContainsKey(group))
			{
				return;
			}
			foreach (CreateData item in groupCreateDict[group])
			{
				vertexToParticleMap.Remove(item.vertexIndex, item.particleIndex);
				vertexToParticleList.Remove(item.vertexIndex);
			}
			bool flag = groupCreateDict.Remove(group);
		}

		public override void Warmup()
		{
		}

		public override global::Unity.Jobs.JobHandle PreUpdate(global::Unity.Jobs.JobHandle jobHandle)
		{
			if (vertexToParticleList.Count == 0)
			{
				return jobHandle;
			}
			FixedNativeList<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList = Manager.Mesh.virtualMeshInfoList;
			FixedNativeListWithCount<int> fixedNativeListWithCount = vertexToParticleList;
			if (fixedNativeListWithCount == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList2 = virtualMeshInfoList.ToJobArray();
			global::Unity.Collections.NativeArray<int> nativeArray = fixedNativeListWithCount.ToJobArray();
			ExNativeMultiHashMap<int, int> exNativeMultiHashMap = vertexToParticleMap;
			MagicaPhysicsManager manager = Manager;
			if (manager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeParallelMultiHashMap<int, int> map = exNativeMultiHashMap.Map;
			FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualPosList = manager.Mesh.virtualPosList;
			MagicaPhysicsManager manager2 = Manager;
			if (manager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList = virtualPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> virtualRotList = manager2.Mesh.virtualRotList;
			MagicaPhysicsManager manager3 = Manager;
			if (manager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList = virtualRotList.ToJobArray();
			FixedChunkNativeArray<short> virtualVertexMeshIndexList = manager3.Mesh.virtualVertexMeshIndexList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<short> virtualVertexMeshIndexList2 = virtualVertexMeshIndexList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> snapBasePosList = manager4.Particle.snapBasePosList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList2 = snapBasePosList.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList = manager5.Particle.snapBaseRotList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: vertexToParticleList.Length, jobData: new VertexToParticleJob
			{
				virtualMeshInfoList = virtualMeshInfoList2,
				vertexToParticleList = nativeArray,
				vertexToParticleMap = map,
				posList = posList,
				rotList = rotList,
				virtualVertexMeshIndexList = virtualVertexMeshIndexList2,
				snapBasePosList = snapBasePosList2,
				snapBaseRotList = snapBaseRotList
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
		}

		public override global::Unity.Jobs.JobHandle PostUpdate(global::Unity.Jobs.JobHandle jobHandle)
		{
			if (vertexToParticleList.Count == 0)
			{
				return jobHandle;
			}
			global::Unity.Collections.NativeArray<int> nativeArray = vertexToParticleList.ToJobArray();
			ExNativeMultiHashMap<int, int> exNativeMultiHashMap = vertexToParticleMap;
			MagicaPhysicsManager manager = Manager;
			if (manager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeParallelMultiHashMap<int, int> map = exNativeMultiHashMap.Map;
			FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualPosList = manager.Mesh.virtualPosList;
			MagicaPhysicsManager manager2 = Manager;
			if (manager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList2 = virtualPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> virtualRotList = manager2.Mesh.virtualRotList;
			MagicaPhysicsManager manager3 = Manager;
			if (manager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> virtualRotList2 = virtualRotList.ToJobArray();
			FixedChunkNativeArray<byte> virtualVertexFlagList = manager3.Mesh.virtualVertexFlagList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<byte> virtualVertexFlagList2 = virtualVertexFlagList.ToJobArray();
			FixedChunkNativeArray<short> virtualVertexMeshIndexList = manager4.Mesh.virtualVertexMeshIndexList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<short> virtualVertexMeshIndexList2 = virtualVertexMeshIndexList.ToJobArray();
			FixedNativeList<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList = manager5.Mesh.virtualMeshInfoList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList2 = virtualMeshInfoList.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager6.Team.teamDataList;
			MagicaPhysicsManager manager7 = Manager;
			if (manager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
			FixedChunkNativeArray<int> teamIdList = manager7.Particle.teamIdList;
			MagicaPhysicsManager manager8 = Manager;
			if (manager8 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> teamIdList2 = teamIdList.ToJobArray();
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = manager8.Particle.flagList;
			MagicaPhysicsManager manager9 = Manager;
			if (manager9 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> particleFlagList = flagList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager9.Particle.posList;
			MagicaPhysicsManager manager10 = Manager;
			if (manager10 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> particlePosList = posList.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> particleRotList = manager10.Particle.rotList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: vertexToParticleList.Length, jobData: new ParticleToVertexJob
			{
				vertexToParticleList = nativeArray,
				vertexToParticleMap = map,
				virtualPosList = virtualPosList2,
				virtualRotList = virtualRotList2,
				virtualVertexFlagList = virtualVertexFlagList2,
				virtualVertexMeshIndexList = virtualVertexMeshIndexList2,
				virtualMeshInfoList = virtualMeshInfoList2,
				teamDataList = teamDataList2,
				teamIdList = teamIdList2,
				particleFlagList = particleFlagList,
				particlePosList = particlePosList,
				particleRotList = particleRotList
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
		}
	}
}
