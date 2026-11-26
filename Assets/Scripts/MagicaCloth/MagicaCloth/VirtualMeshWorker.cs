using System;
using ReSekai.Decompiler;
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
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualMeshInfoList);
				uint flag = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->flag;
				if (((flag >> 5) & 1) << 5 != 0 || (flag & 1) == 0 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->meshUseCount < 1 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->vertexUseCount < 1)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexFlagList);
				int startIndex = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->boneChunk.startIndex;
				int startIndex2 = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->vertexChunk.startIndex;
				int sharedVirtualMeshIndex = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->sharedVirtualMeshIndex;
				((byte*)unsafeBufferPointerWithoutChecks2)[vindex * (uint)sizeof(byte)] = 0;
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualMeshInfoList);
				uint num2 = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualVertexInfoList) + ((vindex - startIndex2 + ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks3 + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->vertexChunk.startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
				float z4;
				float y4;
				float x4;
				if (num2 >> 28 != 0)
				{
					int num3 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks3 + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->weightChunk.startIndex + (int)(num2 & 0xFFFFFFF);
					long num4 = num2 >> 28;
					float num5 = 0f;
					float num6 = 0f;
					float num7 = 0f;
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
					while (true)
					{
						void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualWeightList);
						void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTransformIndexList);
						global::UnityEngine.Vector3 localTan = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks4 + num3 * (uint)sizeof(MeshData.VertexWeight)))->localTan;
						int parentIndex = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks4 + num3 * (uint)sizeof(MeshData.VertexWeight)))->parentIndex;
						void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformPosList);
						int num8 = *(int*)((byte*)unsafeBufferPointerWithoutChecks5 + ((parentIndex + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformRotList);
						weight = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks4 + num3 * (uint)sizeof(MeshData.VertexWeight)))->weight;
						x = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (num8 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
						y = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (num8 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
						z = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (num8 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
						w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (num8 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
						x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						global::UnityEngine.Vector3 localPos = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks4 + num3 * (uint)sizeof(MeshData.VertexWeight)))->localPos;
						global::UnityEngine.Vector3 localNor = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks4 + num3 * (uint)sizeof(MeshData.VertexWeight)))->localNor;
						void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformSclList);
						z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (num8 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float5 = localPos;
						global::Unity.Mathematics.float3 float6 = localNor;
						if (!(x3 < 0f) && !(y3 < 0f) && !(z3 < 0f))
						{
							global::Unity.Mathematics.float3 float7 = localTan;
						}
						else
						{
							global::Unity.Mathematics.float3 float8 = localTan;
							global::ReSekai.Decompiler.Unrecovered.At(169207616uL);
						}
						if (num4 == 1L)
						{
							break;
						}
						int num9 = num3 + 1;
						long num10 = num4 + -1L;
						float num11 = num5 + weight * (x2 + (x3 * float5.x + w * (y * (z3 * float5.z) - z * (y3 * float5.y) + (y * (z3 * float5.z) - z * (y3 * float5.y))) + (y * (x * (y3 * float5.y) - y * (x3 * float5.x) + (x * (y3 * float5.y) - y * (x3 * float5.x))) - z * (z * (x3 * float5.x) - x * (z3 * float5.z) + (z * (x3 * float5.x) - x * (z3 * float5.z))))));
						float num12 = num6 + weight * (y2 + (y3 * float5.y + w * (z * (x3 * float5.x) - x * (z3 * float5.z) + (z * (x3 * float5.x) - x * (z3 * float5.z))) + (z * (y * (z3 * float5.z) - z * (y3 * float5.y) + (y * (z3 * float5.z) - z * (y3 * float5.y))) - x * (x * (y3 * float5.y) - y * (x3 * float5.x) + (x * (y3 * float5.y) - y * (x3 * float5.x))))));
						num7 += weight * (z2 + (z3 * float5.z + w * (x * (y3 * float5.y) - y * (x3 * float5.x) + (x * (y3 * float5.y) - y * (x3 * float5.x))) + (x * (z * (x3 * float5.x) - x * (z3 * float5.z) + (z * (x3 * float5.x) - x * (z3 * float5.z))) - y * (y * (z3 * float5.z) - z * (y3 * float5.y) + (y * (z3 * float5.z) - z * (y3 * float5.y))))));
						num6 = num12;
						num5 = num11;
						num4 = num10;
						num3 = num9;
					}
					float num13 = num5 + weight * (x2 + (x3 * float5.x + w * (y * (z3 * float5.z) - z * (y3 * float5.y) + (y * (z3 * float5.z) - z * (y3 * float5.y))) + (y * (x * (y3 * float5.y) - y * (x3 * float5.x) + (x * (y3 * float5.y) - y * (x3 * float5.x))) - z * (z * (x3 * float5.x) - x * (z3 * float5.z) + (z * (x3 * float5.x) - x * (z3 * float5.z))))));
					float num14 = num6 + weight * (y2 + (y3 * float5.y + w * (z * (x3 * float5.x) - x * (z3 * float5.z) + (z * (x3 * float5.x) - x * (z3 * float5.z))) + (z * (y * (z3 * float5.z) - z * (y3 * float5.y) + (y * (z3 * float5.z) - z * (y3 * float5.y))) - x * (x * (y3 * float5.y) - y * (x3 * float5.x) + (x * (y3 * float5.y) - y * (x3 * float5.x))))));
					z4 = num7 + weight * (z2 + (z3 * float5.z + w * (x * (y3 * float5.y) - y * (x3 * float5.x) + (x * (y3 * float5.y) - y * (x3 * float5.x))) + (x * (z * (x3 * float5.x) - x * (z3 * float5.z) + (z * (x3 * float5.x) - x * (z3 * float5.z))) - y * (y * (z3 * float5.z) - z * (y3 * float5.y) + (y * (z3 * float5.z) - z * (y3 * float5.y))))));
					y4 = num14;
					x4 = num13;
				}
				else
				{
					x4 = 0f;
					y4 = 0f;
					z4 = 0f;
				}
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualPosList) + vindex * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x4,
					y = y4,
					z = z4
				};
				global::ReSekai.Decompiler.Unrecovered.At(169208512uL);
				*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualRotList) + (vindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
				{
					value = 
					{
						x = global::ReSekai.Decompiler.Unrecovered.Value<float>(169208524uL),
						y = global::ReSekai.Decompiler.Unrecovered.Value<float>(169208524uL),
						z = global::ReSekai.Decompiler.Unrecovered.Value<float>(169208524uL),
						w = global::ReSekai.Decompiler.Unrecovered.Value<float>(169208524uL)
					}
				};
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
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualMeshInfoList);
				uint flag = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->flag;
				if (((flag >> 5) & 1) << 5 != 0 || (flag & 1) == 0 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->meshUseCount < 1 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->vertexUseCount < 1)
				{
					return;
				}
				int sharedVirtualMeshIndex = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->sharedVirtualMeshIndex;
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualMeshInfoList);
				int startIndex = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->triangleChunk.startIndex;
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedTriangles);
				int num2 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->triangleChunk.startIndex + (tindex - startIndex + ((((tindex & 0x7FFFFFFF) - (startIndex & 0x7FFFFFFF)) & 0x7FFFFFFF) << 1));
				int startIndex2 = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->vertexChunk.startIndex;
				int num3 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexUseList);
				if (((byte*)unsafeBufferPointerWithoutChecks4)[(num3 + startIndex2) * (uint)sizeof(byte)] == 0)
				{
					return;
				}
				int num4 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + ((num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if (((byte*)unsafeBufferPointerWithoutChecks4)[(num4 + startIndex2) * (uint)sizeof(byte)] == 0)
				{
					return;
				}
				int num5 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + ((num2 + 2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if (((byte*)unsafeBufferPointerWithoutChecks4)[(num5 + startIndex2) * (uint)sizeof(byte)] != 0)
				{
					int startIndex3 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->vertexChunk.startIndex;
					void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualPosList);
					int transformIndex = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->transformIndex;
					float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num3 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num3 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num3 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num4 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num4 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num4 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num5 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num5 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (num5 + startIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedMeshUv);
					float x4 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num3 + startIndex3) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					float y4 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num3 + startIndex3) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					float x5 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num4 + startIndex3) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					float y5 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num4 + startIndex3) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
					float x6 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num5 + startIndex3) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
					float y6 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks6 + ((num5 + startIndex3) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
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
					void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformSclList);
					float z4;
					float y7;
					float x7;
					if (((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->x < 0f)
					{
						float num11 = -((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1f / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f))))));
						float num12 = -(((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * (1f / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f))))));
						z4 = -((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1f / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f))))));
						y7 = num12;
						x7 = num11;
					}
					else if (!(((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->y < 0f))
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
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTriangleNormalList) + (tindex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = x7,
						y = y7,
						z = z4
					};
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTriangleTangentList) + (tindex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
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
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualMeshInfoList);
				uint flag = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->flag;
				if (((flag >> 5) & 1) << 5 != 0 || (flag & 1) == 0 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->meshUseCount < 1 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->vertexUseCount < 1)
				{
					return;
				}
				int sharedVirtualMeshIndex = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->sharedVirtualMeshIndex;
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualMeshInfoList);
				int startIndex = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->vertexChunk.startIndex;
				uint num2 = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualVertexToTriangleInfoList) + ((vindex - startIndex + ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->vertexChunk.startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
				if (((num2 >> 24) & 0xF) == 0)
				{
					return;
				}
				int startIndex2 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->vertexToTriangleChunk.startIndex;
				int startIndex3 = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num + -1L) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->triangleChunk.startIndex;
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualVertexToTriangleIndexList);
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTriangleNormalList);
				int num3 = startIndex2 + (int)(num2 & 0xFFFFFF);
				long num4 = (num2 >> 24) & 0xF;
				float num5 = 0f;
				float num6 = 0f;
				float num7 = 0f;
				float x;
				float y;
				float z;
				while (true)
				{
					int num8 = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (num3 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
					x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num8 + startIndex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num8 + startIndex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (num8 + startIndex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					if (num4 == 1L)
					{
						break;
					}
					num3++;
					num4 += -1L;
					num5 += z;
					num6 += x;
					num7 += y;
				}
				if ((num5 + z) * (num5 + z) + ((num6 + x) * (num6 + x) + (num7 + y) * (num7 + y)) > 1E-06f)
				{
					global::ReSekai.Decompiler.Unrecovered.At(169209932uL);
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualRotList) + (vindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
					{
						value = 
						{
							x = global::ReSekai.Decompiler.Unrecovered.Value<float>(169209944uL),
							y = global::ReSekai.Decompiler.Unrecovered.Value<float>(169209944uL),
							z = global::ReSekai.Decompiler.Unrecovered.Value<float>(169209944uL),
							w = global::ReSekai.Decompiler.Unrecovered.Value<float>(169209944uL)
						}
					};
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
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualMeshInfoList);
				uint flag = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (mindex + -1) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->flag;
				if (((flag >> 5) & 1) << 5 != 0 || (flag & 1) == 0 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (mindex + -1) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->meshUseCount < 1 || ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (mindex + -1) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->vertexUseCount < 1)
				{
					return;
				}
				int num = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (mindex + -1) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->vertexChunk.startIndex;
				int dataLength = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (mindex + -1) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->vertexChunk.dataLength;
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualMeshInfoList);
				int startIndex = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (mindex + -1) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->triangleChunk.startIndex;
				int dataLength2 = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (mindex + -1) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->triangleChunk.dataLength;
				int sharedVirtualMeshIndex = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (mindex + -1) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->sharedVirtualMeshIndex;
				int startIndex2 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->vertexChunk.startIndex;
				int startIndex3 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->vertexToTriangleChunk.startIndex;
				if (dataLength2 >= 1)
				{
					int transformIndex = ((PhysicsManagerMeshData.VirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (mindex + -1) * (uint)sizeof(PhysicsManagerMeshData.VirtualMeshInfo)))->transformIndex;
					void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformSclList);
					int num2 = ((PhysicsManagerMeshData.SharedVirtualMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + sharedVirtualMeshIndex * (uint)sizeof(PhysicsManagerMeshData.SharedVirtualMeshInfo)))->triangleChunk.startIndex;
					float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					int num3 = startIndex;
					long num4 = (uint)dataLength2;
					while (true)
					{
						void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedTriangles);
						void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexUseList);
						int num5 = *(int*)((byte*)unsafeBufferPointerWithoutChecks4 + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
						if (((byte*)unsafeBufferPointerWithoutChecks5)[(num5 + num) * (uint)sizeof(byte)] != 0)
						{
							int num6 = *(int*)((byte*)unsafeBufferPointerWithoutChecks4 + ((num2 + 1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
							if (((byte*)unsafeBufferPointerWithoutChecks5)[(num6 + num) * (uint)sizeof(byte)] != 0)
							{
								int num7 = *(int*)((byte*)unsafeBufferPointerWithoutChecks4 + ((num2 + 2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
								if (((byte*)unsafeBufferPointerWithoutChecks5)[(num7 + num) * (uint)sizeof(byte)] != 0)
								{
									void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualPosList);
									float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (num5 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
									float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (num5 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
									float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (num5 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
									float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (num6 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
									float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (num6 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
									float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (num6 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
									float x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (num7 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
									float y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (num7 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
									float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (num7 + num) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
									void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedMeshUv);
									float x5 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks7 + ((num5 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
									float y5 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks7 + ((num5 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
									float x6 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks7 + ((num6 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
									float y6 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks7 + ((num6 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
									float x7 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks7 + ((num7 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->x;
									float y7 = ((global::Unity.Mathematics.float2*)((byte*)unsafeBufferPointerWithoutChecks7 + ((num7 + startIndex2) & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float2)))->y;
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
						void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedVirtualVertexToTriangleIndexList);
						void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualTriangleNormalList);
						int num25 = startIndex3 + (int)(num24 & 0xFFFFFF);
						long num26 = (num24 >> 24) & 0xF;
						float num27 = 0f;
						float num28 = 0f;
						float num29 = 0f;
						float x9;
						float y9;
						float z5;
						while (true)
						{
							int num30 = *(int*)((byte*)unsafeBufferPointerWithoutChecks8 + (num25 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
							x9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (num30 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
							y9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (num30 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
							z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + (num30 + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
							if (num26 == 1L)
							{
								break;
							}
							num25++;
							num26 += -1L;
							num27 += z5;
							num28 += x9;
							num29 += y9;
						}
						if ((num27 + z5) * (num27 + z5) + ((num28 + x9) * (num28 + x9) + (num29 + y9) * (num29 + y9)) > 1E-06f)
						{
							global::ReSekai.Decompiler.Unrecovered.At(169211152uL);
							*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualRotList) + (num & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
							{
								value = 
								{
									x = global::ReSekai.Decompiler.Unrecovered.Value<float>(169211164uL),
									y = global::ReSekai.Decompiler.Unrecovered.Value<float>(169211164uL),
									z = global::ReSekai.Decompiler.Unrecovered.Value<float>(169211164uL),
									w = global::ReSekai.Decompiler.Unrecovered.Value<float>(169211164uL)
								}
							};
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
			int count = Manager.Mesh.virtualMeshInfoList.Count;
			int workerMaximumCount = Manager.UpdateTime.WorkerMaximumCount;
			return count < workerMaximumCount + ((workerMaximumCount & 0x7FFFFFFF) << 1);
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
