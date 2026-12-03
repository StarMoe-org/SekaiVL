using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class VirtualMeshWorker : PhysicsManagerWorker
	{
		[global::Unity.Burst.BurstCompileAttribute]
		internal struct ReadMeshPositionJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<short> virtualVertexMeshIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> virtualVertexUseList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> virtualTransformIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<uint> sharedVirtualVertexInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.MeshData.VertexWeight> sharedVirtualWeightList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> transformRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformSclList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> virtualRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> virtualVertexFlagList;

			public unsafe void Execute(int vindex)
			{
				if (((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexUseList))[vindex * (uint)sizeof(byte)] == 0)
				{
					return;
				}
				short num = *(short*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexMeshIndexList) + (vindex & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(short));
				PhysicsManagerMeshData.VirtualMeshInfo* ptr = (PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualMeshInfoList) + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo));
				uint flag = ptr->flag;
				if (((flag >> 5) & 1) << 5 != 0 || (flag & 1) == 0 || ptr->meshUseCount < 1 || ptr->vertexUseCount < 1)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexFlagList);
				int startIndex = ptr->boneChunk.startIndex;
				int startIndex2 = ptr->vertexChunk.startIndex;
				int sharedVirtualMeshIndex = ptr->sharedVirtualMeshIndex;
				((byte*)unsafeBufferPointerWithoutChecks)[vindex * (uint)sizeof(byte)] = 0;
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualMeshInfoList);
				uint num2 = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualVertexInfoList) + ((vindex - startIndex2 + ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->vertexChunk.startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
				float z5;
				float y4;
				float x5;
				float z6;
				float y5;
				float x6;
				float z7;
				float y6;
				float x7;
				if (num2 >> 28 != 0)
				{
					int num3 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->weightChunk.startIndex + (int)(num2 & 0xFFFFFFF);
					long num4 = num2 >> 28;
					float num5 = 0f;
					float num6 = 0f;
					float num7 = 0f;
					float num8 = 0f;
					float num9 = 0f;
					float num10 = 0f;
					float num11 = 0f;
					float num12 = 0f;
					float num13 = 0f;
					float weight;
					float x;
					float y;
					float z;
					float w;
					float x2;
					float y2;
					float z2;
					float x3;
					float y3;
					float z3;
					global::Unity.Mathematics.float3 float5;
					float num18;
					float num19;
					float num20;
					float num21;
					float num22;
					float num23;
					while (true)
					{
						void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualWeightList);
						void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTransformIndexList);
						global::UnityEngine.Vector3 localTan = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks3 + num3 * (uint)sizeof(MeshData.VertexWeight)))->localTan;
						int parentIndex = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks3 + num3 * (uint)sizeof(MeshData.VertexWeight)))->parentIndex;
						void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformPosList);
						int num14 = *(int*)((byte*)unsafeBufferPointerWithoutChecks4 + ((parentIndex + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformRotList);
						weight = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks3 + num3 * (uint)sizeof(MeshData.VertexWeight)))->weight;
						x = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (num14 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
						y = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (num14 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
						z = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (num14 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
						w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (num14 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
						x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + num14 * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + num14 * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						global::UnityEngine.Vector3 localPos = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks3 + num3 * (uint)sizeof(MeshData.VertexWeight)))->localPos;
						global::UnityEngine.Vector3 localNor = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks3 + num3 * (uint)sizeof(MeshData.VertexWeight)))->localNor;
						void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformSclList);
						z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + num14 * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + num14 * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + num14 * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + num14 * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float5 = localPos;
						global::Unity.Mathematics.float3 forward = localNor;
						if (!(x3 < 0f) && !(y3 < 0f) && !(z3 < 0f))
						{
							global::Unity.Mathematics.float3 float6 = localTan;
							float num15 = forward.x + w * (y * forward.z - z * forward.y + (y * forward.z - z * forward.y)) + (y * (x * forward.y - y * forward.x + (x * forward.y - y * forward.x)) - z * (z * forward.x - x * forward.z + (z * forward.x - x * forward.z)));
							float num16 = forward.y + w * (z * forward.x - x * forward.z + (z * forward.x - x * forward.z)) + (z * (y * forward.z - z * forward.y + (y * forward.z - z * forward.y)) - x * (x * forward.y - y * forward.x + (x * forward.y - y * forward.x)));
							float num17 = forward.z + w * (x * forward.y - y * forward.x + (x * forward.y - y * forward.x)) + (x * (z * forward.x - x * forward.z + (z * forward.x - x * forward.z)) - y * (y * forward.z - z * forward.y + (y * forward.z - z * forward.y)));
							float x4 = float6.x;
							float z4 = float6.z;
							num18 = float6.y;
							num19 = z4;
							num20 = x4;
							num21 = num17;
							num22 = num16;
							num23 = num15;
						}
						else
						{
							global::Unity.Mathematics.quaternion quaternion2 = global::Unity.Mathematics.quaternion.LookRotation(forward, localTan);
							float num24 = quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f))))) + w * (y * (quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)))) - z * (quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)))) + (y * (quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)))) - z * (quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)))))) + (y * (x * (quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)))) - y * (quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))))) + (x * (quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)))) - y * (quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))))))) - z * (z * (quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))))) - x * (quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)))) + (z * (quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))))) - x * (quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)))))));
							float num25 = quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f))) + w * (z * (quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))))) - x * (quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)))) + (z * (quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))))) - x * (quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)))))) + (z * (y * (quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)))) - z * (quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)))) + (y * (quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)))) - z * (quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)))))) - x * (x * (quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)))) - y * (quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))))) + (x * (quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)))) - y * (quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))))))));
							float num26 = quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f))) + w * (x * (quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)))) - y * (quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))))) + (x * (quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)))) - y * (quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))))))) + (x * (z * (quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))))) - x * (quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)))) + (z * (quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))))) - x * (quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)))))) - y * (y * (quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)))) - z * (quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)))) + (y * (quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)))) - z * (quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)))))));
							float num27 = quaternion2.value.w * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)))) + 0f + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f)));
							float num28 = quaternion2.value.w * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)) + 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f)) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)))));
							num18 = quaternion2.value.w * (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * 0f)) + 1f + (quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) * (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)) + (quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f - quaternion2.value.z * -(((!(z3 > 0f)) ? 0f : 1f) - ((!(z3 < 0f)) ? 0f : 1f)))) - quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) * (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f + (quaternion2.value.x * -(((!(x3 > 0f)) ? 0f : 1f) - ((!(x3 < 0f)) ? 0f : 1f)) - quaternion2.value.y * -(((!(y3 > 0f)) ? 0f : 1f) - ((!(y3 < 0f)) ? 0f : 1f)) * 0f)));
							num19 = num28;
							num20 = num27;
							num21 = num26;
							num22 = num25;
							num23 = num24;
						}
						if (num4 == 1L)
						{
							break;
						}
						int num29 = num3 + 1;
						long num30 = num4 + -1L;
						float num31 = num5 + weight * (x2 + (x3 * float5.x + w * (y * (z3 * float5.z) - z * (y3 * float5.y) + (y * (z3 * float5.z) - z * (y3 * float5.y))) + (y * (x * (y3 * float5.y) - y * (x3 * float5.x) + (x * (y3 * float5.y) - y * (x3 * float5.x))) - z * (z * (x3 * float5.x) - x * (z3 * float5.z) + (z * (x3 * float5.x) - x * (z3 * float5.z))))));
						float num32 = num6 + weight * (y2 + (y3 * float5.y + w * (z * (x3 * float5.x) - x * (z3 * float5.z) + (z * (x3 * float5.x) - x * (z3 * float5.z))) + (z * (y * (z3 * float5.z) - z * (y3 * float5.y) + (y * (z3 * float5.z) - z * (y3 * float5.y))) - x * (x * (y3 * float5.y) - y * (x3 * float5.x) + (x * (y3 * float5.y) - y * (x3 * float5.x))))));
						float num33 = num7 + weight * (z2 + (z3 * float5.z + w * (x * (y3 * float5.y) - y * (x3 * float5.x) + (x * (y3 * float5.y) - y * (x3 * float5.x))) + (x * (z * (x3 * float5.x) - x * (z3 * float5.z) + (z * (x3 * float5.x) - x * (z3 * float5.z))) - y * (y * (z3 * float5.z) - z * (y3 * float5.y) + (y * (z3 * float5.z) - z * (y3 * float5.y))))));
						float num34 = num8 + weight * num23;
						float num35 = num9 + weight * num22;
						float num36 = num10 + weight * num21;
						float num37 = num11 + weight * (num20 + w * (y * num19 - z * num18 + (y * num19 - z * num18)) + (y * (x * num18 - y * num20 + (x * num18 - y * num20)) - z * (z * num20 - x * num19 + (z * num20 - x * num19))));
						float num38 = num12 + weight * (num18 + w * (z * num20 - x * num19 + (z * num20 - x * num19)) + (z * (y * num19 - z * num18 + (y * num19 - z * num18)) - x * (x * num18 - y * num20 + (x * num18 - y * num20))));
						num13 += weight * (num19 + w * (x * num18 - y * num20 + (x * num18 - y * num20)) + (x * (z * num20 - x * num19 + (z * num20 - x * num19)) - y * (y * num19 - z * num18 + (y * num19 - z * num18))));
						num12 = num38;
						num11 = num37;
						num10 = num36;
						num9 = num35;
						num8 = num34;
						num7 = num33;
						num6 = num32;
						num5 = num31;
						num4 = num30;
						num3 = num29;
					}
					float num39 = num5 + weight * (x2 + (x3 * float5.x + w * (y * (z3 * float5.z) - z * (y3 * float5.y) + (y * (z3 * float5.z) - z * (y3 * float5.y))) + (y * (x * (y3 * float5.y) - y * (x3 * float5.x) + (x * (y3 * float5.y) - y * (x3 * float5.x))) - z * (z * (x3 * float5.x) - x * (z3 * float5.z) + (z * (x3 * float5.x) - x * (z3 * float5.z))))));
					float num40 = num6 + weight * (y2 + (y3 * float5.y + w * (z * (x3 * float5.x) - x * (z3 * float5.z) + (z * (x3 * float5.x) - x * (z3 * float5.z))) + (z * (y * (z3 * float5.z) - z * (y3 * float5.y) + (y * (z3 * float5.z) - z * (y3 * float5.y))) - x * (x * (y3 * float5.y) - y * (x3 * float5.x) + (x * (y3 * float5.y) - y * (x3 * float5.x))))));
					float num41 = num7 + weight * (z2 + (z3 * float5.z + w * (x * (y3 * float5.y) - y * (x3 * float5.x) + (x * (y3 * float5.y) - y * (x3 * float5.x))) + (x * (z * (x3 * float5.x) - x * (z3 * float5.z) + (z * (x3 * float5.x) - x * (z3 * float5.z))) - y * (y * (z3 * float5.z) - z * (y3 * float5.y) + (y * (z3 * float5.z) - z * (y3 * float5.y))))));
					float num42 = num8 + weight * num23;
					float num43 = num9 + weight * num22;
					float num44 = num10 + weight * num21;
					float num45 = num11 + weight * (num20 + w * (y * num19 - z * num18 + (y * num19 - z * num18)) + (y * (x * num18 - y * num20 + (x * num18 - y * num20)) - z * (z * num20 - x * num19 + (z * num20 - x * num19))));
					float num46 = num12 + weight * (num18 + w * (z * num20 - x * num19 + (z * num20 - x * num19)) + (z * (y * num19 - z * num18 + (y * num19 - z * num18)) - x * (x * num18 - y * num20 + (x * num18 - y * num20))));
					z5 = num13 + weight * (num19 + w * (x * num18 - y * num20 + (x * num18 - y * num20)) + (x * (z * num20 - x * num19 + (z * num20 - x * num19)) - y * (y * num19 - z * num18 + (y * num19 - z * num18))));
					y4 = num46;
					x5 = num45;
					z6 = num44;
					y5 = num43;
					x6 = num42;
					z7 = num41;
					y6 = num40;
					x7 = num39;
				}
				else
				{
					x7 = 0f;
					y6 = 0f;
					z7 = 0f;
					x6 = 0f;
					y5 = 0f;
					z6 = 0f;
					x5 = 0f;
					y4 = 0f;
					z5 = 0f;
				}
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualPosList) + vindex * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x7,
					y = y6,
					z = z7
				};
				global::Unity.Mathematics.quaternion quaternion3 = global::Unity.Mathematics.quaternion.LookRotation(new global::Unity.Mathematics.float3
				{
					x = x6,
					y = y5,
					z = z6
				}, new global::Unity.Mathematics.float3
				{
					x = x5,
					y = y4,
					z = z5
				});
				*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualRotList) + (vindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion3;
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CalcMeshTriangleNormalTangentJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<ushort> virtualTriangleMeshIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> virtualVertexUseList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> sharedTriangles;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> sharedMeshUv;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualTriangleNormalList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualTriangleTangentList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformSclList;

			public unsafe void Execute(int tindex)
			{
				ushort num = *(ushort*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTriangleMeshIndexList) + (tindex & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(ushort));
				if ((ulong)num == 0)
				{
					return;
				}
				PhysicsManagerMeshData.VirtualMeshInfo* ptr = (PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualMeshInfoList) + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo));
				uint flag = ptr->flag;
				if (((flag >> 5) & 1) << 5 != 0 || (flag & 1) == 0 || ptr->meshUseCount < 1 || ptr->vertexUseCount < 1)
				{
					return;
				}
				int sharedVirtualMeshIndex = ptr->sharedVirtualMeshIndex;
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualMeshInfoList);
				int startIndex = ptr->triangleChunk.startIndex;
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedTriangles);
				int num2 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->triangleChunk.startIndex + (tindex - startIndex) * 3;
				int startIndex2 = ptr->vertexChunk.startIndex;
				int num3 = *(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexUseList);
				if (((byte*)unsafeBufferPointerWithoutChecks3)[(num3 + startIndex2) * (uint)sizeof(byte)] == 0)
				{
					return;
				}
				int num4 = *(int*)((byte*)unsafeBufferPointerWithoutChecks2 + ((num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if (((byte*)unsafeBufferPointerWithoutChecks3)[(num4 + startIndex2) * (uint)sizeof(byte)] == 0)
				{
					return;
				}
				int num5 = *(int*)((byte*)unsafeBufferPointerWithoutChecks2 + ((num2 + 2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if (((byte*)unsafeBufferPointerWithoutChecks3)[(num5 + startIndex2) * (uint)sizeof(byte)] != 0)
				{
					int startIndex3 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->vertexChunk.startIndex;
					void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualPosList);
					int transformIndex = ptr->transformIndex;
					float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num3 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num3 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num3 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num4 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num4 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num4 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num5 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num5 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num5 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedMeshUv);
					float x4 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num3 + startIndex3) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					float y4 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num3 + startIndex3) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					float x5 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num4 + startIndex3) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					float y5 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num4 + startIndex3) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					float x6 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num5 + startIndex3) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					float y6 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks5 + ((num5 + startIndex3) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					float num6;
					float num7;
					float num8;
					if ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4) == 0f)
					{
						num6 = 1f;
						num7 = 1f;
						num8 = 1f;
					}
					else
					{
						float num9 = -((x2 - x) * (y6 - y4) - (x3 - x) * (y5 - y4)) * (1f / ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)));
						float num10 = -((y2 - y) * (y6 - y4) - (y3 - y) * (y5 - y4)) * (1f / ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)));
						num8 = 1f / ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * -((z2 - z) * (y6 - y4) - (z3 - z) * (y5 - y4));
						num7 = num10;
						num6 = num9;
					}
					void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformSclList);
					float z4;
					float y7;
					float x7;
					if (((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->x < 0f)
					{
						float num11 = -((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1f / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f))))));
						float num12 = -(((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * (1f / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f))))));
						z4 = -((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1f / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f))))));
						y7 = num12;
						x7 = num11;
					}
					else if (!(((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->y < 0f))
					{
						float num13 = (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1f / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)))));
						float num14 = ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * (1f / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)))));
						z4 = (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1f / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)))));
						y7 = num14;
						x7 = num13;
					}
					else
					{
						float num15 = -((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1f / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f))))));
						float num16 = -(((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * (1f / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f))))));
						float num17 = -((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1f / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f))))));
						float num18 = -num6;
						float num19 = -num7;
						num8 = -num8;
						num7 = num19;
						num6 = num18;
						z4 = num17;
						y7 = num16;
						x7 = num15;
					}
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTriangleNormalList) + tindex * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = x7,
						y = y7,
						z = z4
					};
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTriangleTangentList) + tindex * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = num6,
						y = num7,
						z = num8
					};
				}
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CalcVertexNormalTangentFromTriangleJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<short> virtualVertexMeshIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> virtualVertexUseList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> virtualVertexFlagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<uint> sharedVirtualVertexToTriangleInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> sharedVirtualVertexToTriangleIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualTriangleNormalList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualTriangleTangentList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> virtualRotList;

			public unsafe void Execute(int vindex)
			{
				if (((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexFlagList))[vindex * (uint)sizeof(byte)] == 0 || ((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexUseList))[vindex * (uint)sizeof(byte)] == 0)
				{
					return;
				}
				short num = *(short*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexMeshIndexList) + (vindex & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(short));
				PhysicsManagerMeshData.VirtualMeshInfo* ptr = (PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualMeshInfoList) + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo));
				uint flag = ptr->flag;
				if (((flag >> 5) & 1) << 5 != 0 || (flag & 1) == 0 || ptr->meshUseCount < 1 || ptr->vertexUseCount < 1)
				{
					return;
				}
				int sharedVirtualMeshIndex = ptr->sharedVirtualMeshIndex;
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualMeshInfoList);
				int startIndex = ptr->vertexChunk.startIndex;
				uint num2 = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualVertexToTriangleInfoList) + ((vindex - startIndex + ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->vertexChunk.startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
				if (((num2 >> 24) & 0xF) == 0)
				{
					return;
				}
				int startIndex2 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->vertexToTriangleChunk.startIndex;
				int startIndex3 = ptr->triangleChunk.startIndex;
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualVertexToTriangleIndexList);
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTriangleNormalList);
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTriangleTangentList);
				int num3 = startIndex2 + (int)(num2 & 0xFFFFFF);
				long num4 = (num2 >> 24) & 0xF;
				float num5 = 0f;
				float num6 = 0f;
				float num7 = 0f;
				float num8 = 0f;
				float num9 = 0f;
				float num10 = 0f;
				float x;
				float y;
				float z;
				float x2;
				float y2;
				float z2;
				while (true)
				{
					int num11 = *(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + (num11 + startIndex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + (num11 + startIndex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + (num11 + startIndex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num11 + startIndex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num11 + startIndex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num11 + startIndex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					if (num4 == 1L)
					{
						break;
					}
					num3++;
					num4 += -1L;
					num5 += z;
					num6 += x;
					num7 += y;
					num8 += x2;
					num9 += z2;
					num10 += y2;
				}
				if ((num5 + z) * (num5 + z) + ((num6 + x) * (num6 + x) + (num7 + y) * (num7 + y)) > 1E-06f)
				{
					global::Unity.Mathematics.quaternion quaternion2 = global::Unity.Mathematics.quaternion.LookRotation(new global::Unity.Mathematics.float3
					{
						x = (num6 + x) * (1f / (float)global::System.Math.Sqrt((num5 + z) * (num5 + z) + ((num6 + x) * (num6 + x) + (num7 + y) * (num7 + y)))),
						y = (num7 + y) * (1f / (float)global::System.Math.Sqrt((num5 + z) * (num5 + z) + ((num6 + x) * (num6 + x) + (num7 + y) * (num7 + y)))),
						z = (num5 + z) * (1f / (float)global::System.Math.Sqrt((num5 + z) * (num5 + z) + ((num6 + x) * (num6 + x) + (num7 + y) * (num7 + y))))
					}, new global::Unity.Mathematics.float3
					{
						x = (num8 + x2) * (1f / (float)global::System.Math.Sqrt((num9 + z2) * (num9 + z2) + ((num8 + x2) * (num8 + x2) + (num10 + y2) * (num10 + y2)))),
						y = (num10 + y2) * (1f / (float)global::System.Math.Sqrt((num9 + z2) * (num9 + z2) + ((num8 + x2) * (num8 + x2) + (num10 + y2) * (num10 + y2)))),
						z = (num9 + z2) * (1f / (float)global::System.Math.Sqrt((num9 + z2) * (num9 + z2) + ((num8 + x2) * (num8 + x2) + (num10 + y2) * (num10 + y2))))
					});
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualRotList) + (vindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
				}
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CalcMeshTriangleNormalTangentForEachMeshJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> virtualVertexUseList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> virtualVertexFlagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> sharedTriangles;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> sharedMeshUv;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<uint> sharedVirtualVertexToTriangleInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> sharedVirtualVertexToTriangleIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformSclList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualTriangleNormalList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualTriangleTangentList;

			[global::Unity.Collections.WriteOnlyAttribute]
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> virtualRotList;

			public unsafe void Execute(int mindex)
			{
				if (mindex == 0)
				{
					return;
				}
				PhysicsManagerMeshData.VirtualMeshInfo* ptr = (PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualMeshInfoList) + (mindex + -1) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo));
				uint flag = ptr->flag;
				if (((flag >> 5) & 1) << 5 != 0 || (flag & 1) == 0 || ptr->meshUseCount < 1 || ptr->vertexUseCount < 1)
				{
					return;
				}
				int num = ptr->vertexChunk.startIndex;
				int dataLength = ptr->vertexChunk.dataLength;
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualMeshInfoList);
				int startIndex = ptr->triangleChunk.startIndex;
				int dataLength2 = ptr->triangleChunk.dataLength;
				int sharedVirtualMeshIndex = ptr->sharedVirtualMeshIndex;
				int startIndex2 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->vertexChunk.startIndex;
				int startIndex3 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->vertexToTriangleChunk.startIndex;
				if (dataLength2 >= 1)
				{
					int transformIndex = ptr->transformIndex;
					void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformSclList);
					int num2 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->triangleChunk.startIndex;
					float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					int num3 = startIndex;
					long num4 = (uint)dataLength2;
					while (true)
					{
						void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedTriangles);
						void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexUseList);
						int num5 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						if (((byte*)unsafeBufferPointerWithoutChecks4)[(num5 + num) * (uint)sizeof(byte)] != 0)
						{
							int num6 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + ((num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
							if (((byte*)unsafeBufferPointerWithoutChecks4)[(num6 + num) * (uint)sizeof(byte)] != 0)
							{
								int num7 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + ((num2 + 2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
								if (((byte*)unsafeBufferPointerWithoutChecks4)[(num7 + num) * (uint)sizeof(byte)] != 0)
								{
									void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualPosList);
									float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num5 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
									float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num5 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
									float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num5 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
									float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num6 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
									float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num6 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
									float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num6 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
									float x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num7 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
									float y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num7 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
									float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num7 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
									void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedMeshUv);
									float x5 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num5 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
									float y5 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num5 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
									float x6 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num6 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
									float y6 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num6 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
									float x7 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num7 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
									float y7 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num7 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
									float num8;
									float num9;
									float num10;
									if ((x6 - x5) * (y7 - y5) - (y6 - y5) * (x7 - x5) == 0f)
									{
										num8 = 1f;
										num9 = 1f;
										num10 = 1f;
									}
									else
									{
										float num11 = -((x3 - x2) * (y7 - y5) - (x4 - x2) * (y6 - y5)) * (1f / ((x6 - x5) * (y7 - y5) - (y6 - y5) * (x7 - x5)));
										float num12 = -((y3 - y2) * (y7 - y5) - (y4 - y2) * (y6 - y5)) * (1f / ((x6 - x5) * (y7 - y5) - (y6 - y5) * (x7 - x5)));
										num10 = 1f / ((x6 - x5) * (y7 - y5) - (y6 - y5) * (x7 - x5)) * -((z2 - z) * (y7 - y5) - (z3 - z) * (y6 - y5));
										num9 = num12;
										num8 = num11;
									}
									float z4;
									float y8;
									float x8;
									if (x < 0f)
									{
										float num13 = -((1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) * (1f / (float)global::System.Math.Sqrt((1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) * (1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) + ((1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) * (1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) + ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f))))));
										float num14 = -(((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)) * (1f / (float)global::System.Math.Sqrt((1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) * (1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) + ((1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) * (1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) + ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f))))));
										z4 = -((1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) * (1f / (float)global::System.Math.Sqrt((1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) * (1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) + ((1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) * (1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) + ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f))))));
										y8 = num14;
										x8 = num13;
									}
									else if (!(y < 0f))
									{
										float num15 = (1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) * (1f / (float)global::System.Math.Sqrt((1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) * (1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) + ((1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) * (1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) + ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)))));
										float num16 = ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)) * (1f / (float)global::System.Math.Sqrt((1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) * (1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) + ((1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) * (1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) + ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)))));
										z4 = (1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) * (1f / (float)global::System.Math.Sqrt((1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) * (1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) + ((1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) * (1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) + ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)))));
										y8 = num16;
										x8 = num15;
									}
									else
									{
										float num17 = -((1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) * (1f / (float)global::System.Math.Sqrt((1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) * (1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) + ((1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) * (1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) + ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f))))));
										float num18 = -(((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)) * (1f / (float)global::System.Math.Sqrt((1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) * (1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) + ((1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) * (1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) + ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f))))));
										float num19 = -((1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) * (1f / (float)global::System.Math.Sqrt((1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) * (1000f * (x3 - x2) * (1000f * (y4 - y2)) - 1000f * (y3 - y2) * (1000f * (x4 - x2))) + ((1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) * (1000f * (y3 - y2) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y4 - y2))) + ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x4 - x2)) - 1000f * (x3 - x2) * ((z3 - z) * 1000f))))));
										float num20 = -num8;
										float num21 = -num9;
										num10 = -num10;
										num9 = num21;
										num8 = num20;
										z4 = num19;
										y8 = num18;
										x8 = num17;
									}
									*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTriangleNormalList) + num3 * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
									{
										x = x8,
										y = y8,
										z = z4
									};
									*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTriangleTangentList) + num3 * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
									{
										x = num8,
										y = num9,
										z = num10
									};
								}
							}
						}
						if (num4 == 1L)
						{
							break;
						}
						num2 += 3;
						num3++;
						num4 += -1L;
					}
				}
				if (dataLength < 1)
				{
					return;
				}
				int num22 = 0;
				long num23 = 0L;
				while (true)
				{
					if (((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexFlagList))[num * (uint)sizeof(byte)] != 0 && ((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexUseList))[num * (uint)sizeof(byte)] != 0)
					{
						uint num24 = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualVertexToTriangleInfoList) + ((startIndex2 + num22) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
						if (((num24 >> 24) & 0xF) == 0)
						{
							break;
						}
						void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualVertexToTriangleIndexList);
						void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTriangleNormalList);
						void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTriangleTangentList);
						int num25 = startIndex3 + (int)(num24 & 0xFFFFFF);
						long num26 = (num24 >> 24) & 0xF;
						float num27 = 0f;
						float num28 = 0f;
						float num29 = 0f;
						float num30 = 0f;
						float num31 = 0f;
						float num32 = 0f;
						float x9;
						float y9;
						float z5;
						float x10;
						float y10;
						float z6;
						while (true)
						{
							int num33 = *(int*)((byte*)unsafeBufferPointerWithoutChecks7 + (num25 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
							x9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (num33 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
							y9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (num33 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
							z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (num33 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
							x10 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (num33 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
							y10 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (num33 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
							z6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (num33 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
							if (num26 == 1L)
							{
								break;
							}
							num25++;
							num26 += -1L;
							num27 += z5;
							num28 += x9;
							num29 += y9;
							num30 += x10;
							num31 += z6;
							num32 += y10;
						}
						if ((num27 + z5) * (num27 + z5) + ((num28 + x9) * (num28 + x9) + (num29 + y9) * (num29 + y9)) > 1E-06f)
						{
							global::Unity.Mathematics.quaternion quaternion2 = global::Unity.Mathematics.quaternion.LookRotation(new global::Unity.Mathematics.float3
							{
								x = (num28 + x9) * (1f / (float)global::System.Math.Sqrt((num27 + z5) * (num27 + z5) + ((num28 + x9) * (num28 + x9) + (num29 + y9) * (num29 + y9)))),
								y = (num29 + y9) * (1f / (float)global::System.Math.Sqrt((num27 + z5) * (num27 + z5) + ((num28 + x9) * (num28 + x9) + (num29 + y9) * (num29 + y9)))),
								z = (num27 + z5) * (1f / (float)global::System.Math.Sqrt((num27 + z5) * (num27 + z5) + ((num28 + x9) * (num28 + x9) + (num29 + y9) * (num29 + y9))))
							}, new global::Unity.Mathematics.float3
							{
								x = (num30 + x10) * (1f / (float)global::System.Math.Sqrt((num31 + z6) * (num31 + z6) + ((num30 + x10) * (num30 + x10) + (num32 + y10) * (num32 + y10)))),
								y = (num32 + y10) * (1f / (float)global::System.Math.Sqrt((num31 + z6) * (num31 + z6) + ((num30 + x10) * (num30 + x10) + (num32 + y10) * (num32 + y10)))),
								z = (num31 + z6) * (1f / (float)global::System.Math.Sqrt((num31 + z6) * (num31 + z6) + ((num30 + x10) * (num30 + x10) + (num32 + y10) * (num32 + y10))))
							});
							*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualRotList) + (num & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
						}
					}
					if (num23 + 1L == (uint)dataLength)
					{
						break;
					}
					num++;
					num22++;
					num23++;
				}
			}
		}

		public override void Create()
		{
		}

		public override void Release()
		{
		}

		public override void RemoveGroup(int group)
		{
		}

		private bool IsPerformMeshProcessForEachParticle()
		{
			return Manager.Mesh.virtualMeshInfoList.Count < Manager.UpdateTime.WorkerMaximumCount * 3;
		}

		public override void Warmup()
		{
		}

		public override global::Unity.Jobs.JobHandle PreUpdate(global::Unity.Jobs.JobHandle jobHandle)
		{
			if (Manager.Mesh.VirtualMeshUseCount == 0)
			{
				return jobHandle;
			}
			FixedNativeList<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList = Manager.Mesh.virtualMeshInfoList;
			MagicaPhysicsManager manager = Manager;
			if (manager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList2 = virtualMeshInfoList.ToJobArray();
			FixedNativeList<PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList = manager.Mesh.sharedVirtualMeshInfoList;
			MagicaPhysicsManager manager2 = Manager;
			if (manager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList2 = sharedVirtualMeshInfoList.ToJobArray();
			FixedChunkNativeArray<short> virtualVertexMeshIndexList = manager2.Mesh.virtualVertexMeshIndexList;
			MagicaPhysicsManager manager3 = Manager;
			if (manager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<short> virtualVertexMeshIndexList2 = virtualVertexMeshIndexList.ToJobArray();
			FixedChunkNativeArray<byte> virtualVertexUseList = manager3.Mesh.virtualVertexUseList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<byte> virtualVertexUseList2 = virtualVertexUseList.ToJobArray();
			FixedChunkNativeArray<int> virtualTransformIndexList = manager4.Mesh.virtualTransformIndexList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> virtualTransformIndexList2 = virtualTransformIndexList.ToJobArray();
			FixedChunkNativeArray<uint> sharedVirtualVertexInfoList = manager5.Mesh.sharedVirtualVertexInfoList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<uint> sharedVirtualVertexInfoList2 = sharedVirtualVertexInfoList.ToJobArray();
			FixedChunkNativeArray<MeshData.VertexWeight> sharedVirtualWeightList = manager6.Mesh.sharedVirtualWeightList;
			MagicaPhysicsManager manager7 = Manager;
			if (manager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.MeshData.VertexWeight> sharedVirtualWeightList2 = sharedVirtualWeightList.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.float3> bonePosList = manager7.Bone.bonePosList;
			MagicaPhysicsManager manager8 = Manager;
			if (manager8 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformPosList = bonePosList.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.quaternion> boneRotList = manager8.Bone.boneRotList;
			MagicaPhysicsManager manager9 = Manager;
			if (manager9 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> transformRotList = boneRotList.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.float3> boneSclList = manager9.Bone.boneSclList;
			MagicaPhysicsManager manager10 = Manager;
			if (manager10 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformSclList = boneSclList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualPosList = manager10.Mesh.virtualPosList;
			MagicaPhysicsManager manager11 = Manager;
			if (manager11 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList2 = virtualPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> virtualRotList = manager11.Mesh.virtualRotList;
			MagicaPhysicsManager manager12 = Manager;
			if (manager12 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> virtualRotList2 = virtualRotList.ToJobArray();
			FixedChunkNativeArray<byte> virtualVertexFlagList = manager12.Mesh.virtualVertexFlagList;
			MagicaPhysicsManager manager13 = Manager;
			if (manager13 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<byte> virtualVertexFlagList2 = virtualVertexFlagList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager13.Mesh.virtualPosList.Length, jobData: new ReadMeshPositionJob
			{
				virtualMeshInfoList = virtualMeshInfoList2,
				sharedVirtualMeshInfoList = sharedVirtualMeshInfoList2,
				virtualVertexMeshIndexList = virtualVertexMeshIndexList2,
				virtualVertexUseList = virtualVertexUseList2,
				virtualTransformIndexList = virtualTransformIndexList2,
				sharedVirtualVertexInfoList = sharedVirtualVertexInfoList2,
				sharedVirtualWeightList = sharedVirtualWeightList2,
				transformPosList = transformPosList,
				transformRotList = transformRotList,
				transformSclList = transformSclList,
				virtualPosList = virtualPosList2,
				virtualRotList = virtualRotList2,
				virtualVertexFlagList = virtualVertexFlagList2
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
		}

		public override global::Unity.Jobs.JobHandle PostUpdate(global::Unity.Jobs.JobHandle jobHandle)
		{
			if (Manager.Mesh.VirtualMeshUseCount == 0)
			{
				return jobHandle;
			}
			bool flag = IsPerformMeshProcessForEachParticle();
			MagicaPhysicsManager manager = Manager;
			if (flag)
			{
				FixedNativeList<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList = manager.Mesh.virtualMeshInfoList;
				MagicaPhysicsManager manager2 = Manager;
				if (manager2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList2 = virtualMeshInfoList.ToJobArray();
				FixedNativeList<PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList = manager2.Mesh.sharedVirtualMeshInfoList;
				MagicaPhysicsManager manager3 = Manager;
				if (manager3 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList2 = sharedVirtualMeshInfoList.ToJobArray();
				FixedChunkNativeArray<ushort> virtualTriangleMeshIndexList = manager3.Mesh.virtualTriangleMeshIndexList;
				MagicaPhysicsManager manager4 = Manager;
				if (manager4 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<ushort> virtualTriangleMeshIndexList2 = virtualTriangleMeshIndexList.ToJobArray();
				FixedChunkNativeArray<byte> virtualVertexUseList = manager4.Mesh.virtualVertexUseList;
				MagicaPhysicsManager manager5 = Manager;
				if (manager5 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<byte> virtualVertexUseList2 = virtualVertexUseList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualPosList = manager5.Mesh.virtualPosList;
				MagicaPhysicsManager manager6 = Manager;
				if (manager6 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList2 = virtualPosList.ToJobArray();
				FixedChunkNativeArray<int> sharedVirtualTriangleList = manager6.Mesh.sharedVirtualTriangleList;
				MagicaPhysicsManager manager7 = Manager;
				if (manager7 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<int> sharedTriangles = sharedVirtualTriangleList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float2> sharedVirtualUvList = manager7.Mesh.sharedVirtualUvList;
				MagicaPhysicsManager manager8 = Manager;
				if (manager8 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> sharedMeshUv = sharedVirtualUvList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualTriangleNormalList = manager8.Mesh.virtualTriangleNormalList;
				MagicaPhysicsManager manager9 = Manager;
				if (manager9 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualTriangleNormalList2 = virtualTriangleNormalList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualTriangleTangentList = manager9.Mesh.virtualTriangleTangentList;
				MagicaPhysicsManager manager10 = Manager;
				if (manager10 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualTriangleTangentList2 = virtualTriangleTangentList.ToJobArray();
				FixedNativeList<global::Unity.Mathematics.float3> boneSclList = manager10.Bone.boneSclList;
				MagicaPhysicsManager manager11 = Manager;
				if (manager11 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformSclList = boneSclList.ToJobArray();
				global::Unity.Jobs.JobHandle dependsOn = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager11.Mesh.virtualTriangleMeshIndexList.Length, jobData: new CalcMeshTriangleNormalTangentJob
				{
					virtualMeshInfoList = virtualMeshInfoList2,
					sharedVirtualMeshInfoList = sharedVirtualMeshInfoList2,
					virtualTriangleMeshIndexList = virtualTriangleMeshIndexList2,
					virtualVertexUseList = virtualVertexUseList2,
					virtualPosList = virtualPosList2,
					sharedTriangles = sharedTriangles,
					sharedMeshUv = sharedMeshUv,
					virtualTriangleNormalList = virtualTriangleNormalList2,
					virtualTriangleTangentList = virtualTriangleTangentList2,
					transformSclList = transformSclList
				}, innerloopBatchCount: 128, dependsOn: jobHandle);
				FixedNativeList<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList3 = Manager.Mesh.virtualMeshInfoList;
				MagicaPhysicsManager manager12 = Manager;
				if (manager12 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList4 = virtualMeshInfoList3.ToJobArray();
				FixedNativeList<PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList3 = manager12.Mesh.sharedVirtualMeshInfoList;
				MagicaPhysicsManager manager13 = Manager;
				if (manager13 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList4 = sharedVirtualMeshInfoList3.ToJobArray();
				FixedChunkNativeArray<short> virtualVertexMeshIndexList = manager13.Mesh.virtualVertexMeshIndexList;
				MagicaPhysicsManager manager14 = Manager;
				if (manager14 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<short> virtualVertexMeshIndexList2 = virtualVertexMeshIndexList.ToJobArray();
				FixedChunkNativeArray<byte> virtualVertexUseList3 = manager14.Mesh.virtualVertexUseList;
				MagicaPhysicsManager manager15 = Manager;
				if (manager15 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<byte> virtualVertexUseList4 = virtualVertexUseList3.ToJobArray();
				FixedChunkNativeArray<byte> virtualVertexFlagList = manager15.Mesh.virtualVertexFlagList;
				MagicaPhysicsManager manager16 = Manager;
				if (manager16 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<byte> virtualVertexFlagList2 = virtualVertexFlagList.ToJobArray();
				FixedChunkNativeArray<uint> sharedVirtualVertexToTriangleInfoList = manager16.Mesh.sharedVirtualVertexToTriangleInfoList;
				MagicaPhysicsManager manager17 = Manager;
				if (manager17 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<uint> sharedVirtualVertexToTriangleInfoList2 = sharedVirtualVertexToTriangleInfoList.ToJobArray();
				FixedChunkNativeArray<int> sharedVirtualVertexToTriangleIndexList = manager17.Mesh.sharedVirtualVertexToTriangleIndexList;
				MagicaPhysicsManager manager18 = Manager;
				if (manager18 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<int> sharedVirtualVertexToTriangleIndexList2 = sharedVirtualVertexToTriangleIndexList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualTriangleNormalList3 = manager18.Mesh.virtualTriangleNormalList;
				MagicaPhysicsManager manager19 = Manager;
				if (manager19 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualTriangleNormalList4 = virtualTriangleNormalList3.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualTriangleTangentList3 = manager19.Mesh.virtualTriangleTangentList;
				MagicaPhysicsManager manager20 = Manager;
				if (manager20 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualTriangleTangentList4 = virtualTriangleTangentList3.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> virtualRotList = manager20.Mesh.virtualRotList;
				MagicaPhysicsManager manager21 = Manager;
				if (manager21 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> virtualRotList2 = virtualRotList.ToJobArray();
				return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager21.Mesh.virtualPosList.Length, jobData: new CalcVertexNormalTangentFromTriangleJob
				{
					virtualMeshInfoList = virtualMeshInfoList4,
					sharedVirtualMeshInfoList = sharedVirtualMeshInfoList4,
					virtualVertexMeshIndexList = virtualVertexMeshIndexList2,
					virtualVertexUseList = virtualVertexUseList4,
					virtualVertexFlagList = virtualVertexFlagList2,
					sharedVirtualVertexToTriangleInfoList = sharedVirtualVertexToTriangleInfoList2,
					sharedVirtualVertexToTriangleIndexList = sharedVirtualVertexToTriangleIndexList2,
					virtualTriangleNormalList = virtualTriangleNormalList4,
					virtualTriangleTangentList = virtualTriangleTangentList4,
					virtualRotList = virtualRotList2
				}, innerloopBatchCount: 128, dependsOn: dependsOn);
			}
			FixedNativeList<PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList5 = manager.Mesh.virtualMeshInfoList;
			MagicaPhysicsManager manager22 = Manager;
			if (manager22 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.VirtualMeshInfo> virtualMeshInfoList6 = virtualMeshInfoList5.ToJobArray();
			FixedNativeList<PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList5 = manager22.Mesh.sharedVirtualMeshInfoList;
			MagicaPhysicsManager manager23 = Manager;
			if (manager23 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.SharedVirtualMeshInfo> sharedVirtualMeshInfoList6 = sharedVirtualMeshInfoList5.ToJobArray();
			FixedChunkNativeArray<byte> virtualVertexUseList5 = manager23.Mesh.virtualVertexUseList;
			MagicaPhysicsManager manager24 = Manager;
			if (manager24 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<byte> virtualVertexUseList6 = virtualVertexUseList5.ToJobArray();
			FixedChunkNativeArray<byte> virtualVertexFlagList3 = manager24.Mesh.virtualVertexFlagList;
			MagicaPhysicsManager manager25 = Manager;
			if (manager25 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<byte> virtualVertexFlagList4 = virtualVertexFlagList3.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualPosList3 = manager25.Mesh.virtualPosList;
			MagicaPhysicsManager manager26 = Manager;
			if (manager26 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList4 = virtualPosList3.ToJobArray();
			FixedChunkNativeArray<int> sharedVirtualTriangleList2 = manager26.Mesh.sharedVirtualTriangleList;
			MagicaPhysicsManager manager27 = Manager;
			if (manager27 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> sharedTriangles2 = sharedVirtualTriangleList2.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float2> sharedVirtualUvList2 = manager27.Mesh.sharedVirtualUvList;
			MagicaPhysicsManager manager28 = Manager;
			if (manager28 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float2> sharedMeshUv2 = sharedVirtualUvList2.ToJobArray();
			FixedChunkNativeArray<uint> sharedVirtualVertexToTriangleInfoList3 = manager28.Mesh.sharedVirtualVertexToTriangleInfoList;
			MagicaPhysicsManager manager29 = Manager;
			if (manager29 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<uint> sharedVirtualVertexToTriangleInfoList4 = sharedVirtualVertexToTriangleInfoList3.ToJobArray();
			FixedChunkNativeArray<int> sharedVirtualVertexToTriangleIndexList3 = manager29.Mesh.sharedVirtualVertexToTriangleIndexList;
			MagicaPhysicsManager manager30 = Manager;
			if (manager30 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> sharedVirtualVertexToTriangleIndexList4 = sharedVirtualVertexToTriangleIndexList3.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.float3> boneSclList2 = manager30.Bone.boneSclList;
			MagicaPhysicsManager manager31 = Manager;
			if (manager31 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformSclList2 = boneSclList2.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualTriangleNormalList5 = manager31.Mesh.virtualTriangleNormalList;
			MagicaPhysicsManager manager32 = Manager;
			if (manager32 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualTriangleNormalList6 = virtualTriangleNormalList5.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualTriangleTangentList5 = manager32.Mesh.virtualTriangleTangentList;
			MagicaPhysicsManager manager33 = Manager;
			if (manager33 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualTriangleTangentList6 = virtualTriangleTangentList5.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> virtualRotList3 = manager33.Mesh.virtualRotList;
			MagicaPhysicsManager manager34 = Manager;
			if (manager34 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> virtualRotList4 = virtualRotList3.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager34.Mesh.virtualMeshInfoList.Length, jobData: new CalcMeshTriangleNormalTangentForEachMeshJob
			{
				virtualMeshInfoList = virtualMeshInfoList6,
				sharedVirtualMeshInfoList = sharedVirtualMeshInfoList6,
				virtualVertexUseList = virtualVertexUseList6,
				virtualVertexFlagList = virtualVertexFlagList4,
				virtualPosList = virtualPosList4,
				sharedTriangles = sharedTriangles2,
				sharedMeshUv = sharedMeshUv2,
				sharedVirtualVertexToTriangleInfoList = sharedVirtualVertexToTriangleInfoList4,
				sharedVirtualVertexToTriangleIndexList = sharedVirtualVertexToTriangleIndexList4,
				transformSclList = transformSclList2,
				virtualTriangleNormalList = virtualTriangleNormalList6,
				virtualTriangleTangentList = virtualTriangleTangentList6,
				virtualRotList = virtualRotList4
			}, innerloopBatchCount: 1, dependsOn: jobHandle);
		}
	}
}
