using System;
using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class SpringMeshWorker : PhysicsManagerWorker
	{
		public struct SpringData
		{
			public int particleIndex;

			public float weight;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct SpringJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> springVertexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeParallelMultiHashMap<int, global::MagicaCloth.SpringMeshWorker.SpringData> springMap;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> particlePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> particleRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<byte> virtualVertexFlagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<short> virtualVertexMeshIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			private global::Unity.Collections.NativeParallelMultiHashMapIterator<int> iterator;

			public unsafe void Execute(int index)
			{
				int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(springVertexList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if ((uint)num >> 31 << 31 != 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexMeshIndexList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualMeshInfoList);
				short num2 = *(short*)((byte*)unsafeBufferPointerWithoutChecks + (long)(uint)num * (long)(uint)sizeof(short));
				uint flag = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + (num2 + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->flag;
				if (((flag >> 5) & 1) << 5 != 0 || (flag & 1) == 0 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + (num2 + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->meshUseCount < 1 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + (num2 + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->vertexUseCount < 1 || !springMap.TryGetFirstValue(num, out var item, out iterator))
				{
					return;
				}
				SpringData springData = item;
				float num3 = 0f;
				bool flag2;
				while (true)
				{
					flag2 = ((PhysicsManagerParticleData.ParticleFlag)(*(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (springData.particleIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag)))).IsValid();
					if (!springMap.TryGetNextValue(out var item2, ref iterator))
					{
						break;
					}
					SpringData springData2 = item2;
					num3 = ((!flag2) ? num3 : (num3 + springData.weight));
					springData = springData2;
				}
				if (!(((!flag2) ? num3 : (num3 + springData.weight)) > 0f) || !springMap.TryGetFirstValue(num, out var item3, out iterator))
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualPosList);
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(uint)num * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(uint)num * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(uint)num * (long)(uint)sizeof(global::Unity.Mathematics.float3)))->z;
				SpringData springData3 = item3;
				float num4 = 0f;
				float num5 = 0f;
				float num6 = 0f;
				while (true)
				{
					if (((PhysicsManagerParticleData.ParticleFlag)(*(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (springData3.particleIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag)))).IsValid())
					{
						void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(particlePosList);
						void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBasePosList);
						void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBaseRotList);
						float x2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (springData3.particleIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
						float y2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (springData3.particleIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
						float z2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (springData3.particleIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
						float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (springData3.particleIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
						float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (springData3.particleIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (springData3.particleIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (springData3.particleIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(particleRotList);
						float x4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (springData3.particleIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
						float y4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (springData3.particleIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
						float z4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (springData3.particleIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
						float w2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (springData3.particleIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
						float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (springData3.particleIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (springData3.particleIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (springData3.particleIndex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float num7 = num4 + springData3.weight / ((!flag2) ? num3 : (num3 + springData.weight)) * (x + springData3.weight * (x5 + (x - x3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2)))) + w2 * (y4 * (z - z3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))))) - z4 * (y - y3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))))) + (y4 * (z - z3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))))) - z4 * (y - y3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))))))) + (y4 * (x4 * (y - y3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))))) - y4 * (x - x3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))))) + (x4 * (y - y3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))))) - y4 * (x - x3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))))))) - z4 * (z4 * (x - x3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))))) - x4 * (z - z3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))))) + (z4 * (x - x3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))))) - x4 * (z - z3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))))))))) - x));
						float num8 = num5 + springData3.weight / ((!flag2) ? num3 : (num3 + springData.weight)) * (y + springData3.weight * (y5 + (y - y3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2)))) + w2 * (z4 * (x - x3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))))) - x4 * (z - z3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))))) + (z4 * (x - x3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))))) - x4 * (z - z3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))))))) + (z4 * (y4 * (z - z3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))))) - z4 * (y - y3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))))) + (y4 * (z - z3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))))) - z4 * (y - y3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))))))) - x4 * (x4 * (y - y3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))))) - y4 * (x - x3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))))) + (x4 * (y - y3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))))) - y4 * (x - x3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))))))))) - y));
						num6 += springData3.weight / ((!flag2) ? num3 : (num3 + springData.weight)) * (z + springData3.weight * (z5 + (z - z3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2)))) + w2 * (x4 * (y - y3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))))) - y4 * (x - x3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))))) + (x4 * (y - y3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))))) - y4 * (x - x3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))))))) + (x4 * (z4 * (x - x3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))))) - x4 * (z - z3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))))) + (z4 * (x - x3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))))) - x4 * (z - z3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))))))) - y4 * (y4 * (z - z3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))))) - z4 * (y - y3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))))) + (y4 * (z - z3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))))) - z4 * (y - y3 + w * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2)))) * ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) + ((x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) - (z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2))) + (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2 * ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2) + ((z - z3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) - (y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -z2))) - 1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2 * ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2) + ((y - y3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -x2) - (x - x3) * (1f / (w * w + (z2 * z2 + (x2 * x2 + y2 * y2))) * -y2))))))))) - z));
						num5 = num8;
						num4 = num7;
					}
					if (!springMap.TryGetNextValue(out var item4, ref iterator))
					{
						break;
					}
					springData3 = item4;
				}
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualPosList) + (long)(uint)num * (long)(uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num4,
					y = num5,
					z = num6
				};
				((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexFlagList))[(long)(uint)num * (long)(uint)sizeof(byte)] = 1;
			}
		}

		private ExNativeMultiHashMap<int, SpringData> springMap;

		private FixedNativeListWithCount<int> springVertexList;

		private global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>> groupIndexDict = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<int>>();

		public override void Create()
		{
			springMap = new ExNativeMultiHashMap<int, SpringData>();
			springVertexList = new FixedNativeListWithCount<int>();
			springVertexList.SetEmptyElement(-1);
		}

		public override void Release()
		{
			springMap.Dispose();
			springVertexList.Dispose();
		}

		public void Add(int group, int vertexIndex, int particleIndex, float weight)
		{
			springMap.Add(vertexIndex, new SpringData
			{
				particleIndex = ((int)((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(weight) & 0x7FFFFFFF) <= 2139095040u && !(weight > 1f)) ? weight : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(weight) & 0x7FFFFFFF) <= 2139095040u && !(weight > 1f)) ? weight : 1f) < 0f)) ? ((((uint)(global::System.BitConverter.SingleToInt32Bits(weight) & 0x7FFFFFFF) <= 2139095040u && !(weight > 1f)) ? ((uint)global::System.BitConverter.SingleToInt32Bits(weight)) : 1065353216L) << 32) : 0L) & 0xFFFFFFFFL) | particleIndex),
				weight = global::System.BitConverter.Int32BitsToSingle((int)((ulong)(((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(weight) & 0x7FFFFFFF) <= 2139095040u && !(weight > 1f)) ? weight : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(weight) & 0x7FFFFFFF) <= 2139095040u && !(weight > 1f)) ? weight : 1f) < 0f)) ? ((((uint)(global::System.BitConverter.SingleToInt32Bits(weight) & 0x7FFFFFFF) <= 2139095040u && !(weight > 1f)) ? ((uint)global::System.BitConverter.SingleToInt32Bits(weight)) : 1065353216L) << 32) : 0L) >> 32))
			});
			int num = springVertexList.Add(vertexIndex);
			if (!groupIndexDict.ContainsKey(group))
			{
				groupIndexDict.Add(group, new global::System.Collections.Generic.List<int>());
			}
			groupIndexDict[group].Add(vertexIndex);
		}

		public override void RemoveGroup(int group)
		{
			if (!groupIndexDict.ContainsKey(group))
			{
				return;
			}
			foreach (int item in groupIndexDict[group])
			{
				springVertexList.Remove(item);
				springMap.Remove(item);
			}
			bool flag = groupIndexDict.Remove(group);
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
			if (springMap.Count == 0)
			{
				return jobHandle;
			}
			global::Unity.Collections.NativeArray<int> nativeArray = springVertexList.ToJobArray();
			ExNativeMultiHashMap<int, SpringData> exNativeMultiHashMap = springMap;
			MagicaPhysicsManager manager = Manager;
			if (manager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeParallelMultiHashMap<int, global::MagicaCloth.SpringMeshWorker.SpringData> map = exNativeMultiHashMap.Map;
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = manager.Particle.flagList;
			MagicaPhysicsManager manager2 = Manager;
			if (manager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager2.Particle.posList;
			MagicaPhysicsManager manager3 = Manager;
			if (manager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> particlePosList = posList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> rotList = manager3.Particle.rotList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> particleRotList = rotList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> snapBasePosList = manager4.Particle.snapBasePosList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList2 = snapBasePosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList = manager5.Particle.snapBaseRotList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList2 = snapBaseRotList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualPosList = manager6.Mesh.virtualPosList;
			MagicaPhysicsManager manager7 = Manager;
			if (manager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList2 = virtualPosList.ToJobArray();
			FixedChunkNativeArray<byte> virtualVertexFlagList = manager7.Mesh.virtualVertexFlagList;
			MagicaPhysicsManager manager8 = Manager;
			if (manager8 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<byte> virtualVertexFlagList2 = virtualVertexFlagList.ToJobArray();
			FixedChunkNativeArray<short> virtualVertexMeshIndexList = manager8.Mesh.virtualVertexMeshIndexList;
			MagicaPhysicsManager manager9 = Manager;
			if (manager9 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<short> virtualVertexMeshIndexList2 = virtualVertexMeshIndexList.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList = manager9.Mesh.virtualMeshInfoList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: springVertexList.Length, jobData: new SpringJob
			{
				springVertexList = nativeArray,
				springMap = map,
				flagList = flagList2,
				particlePosList = particlePosList,
				particleRotList = particleRotList,
				snapBasePosList = snapBasePosList2,
				snapBaseRotList = snapBaseRotList2,
				virtualPosList = virtualPosList2,
				virtualVertexFlagList = virtualVertexFlagList2,
				virtualVertexMeshIndexList = virtualVertexMeshIndexList2,
				virtualMeshInfoList = virtualMeshInfoList
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
		}
	}
}
