using System;
using System.Runtime.CompilerServices;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class RenderMeshWorker : PhysicsManagerWorker
	{
		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CalcVertexUseFlagJob : global::Unity.Jobs.IJobParallelFor
		{
			public uint updateFlag;

			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.SharedRenderMeshInfo> sharedRenderMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> virtualVertexUseList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> virtualVertexFixList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<uint> sharedChildVertexInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.MeshData.VertexWeight> sharedChildVertexWeightList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> sharedRenderVertices;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> sharedRenderNormals;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4> sharedRenderTangents;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<byte> sharedBonesPerVertexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> sharedBonesPerVertexStartList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::UnityEngine.BoneWeight1> sharedBoneWeightList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderPosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderNormalList;

			[global::Unity.Collections.WriteOnlyAttribute]
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4> renderTangentList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::UnityEngine.BoneWeight1> renderBoneWeightList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<uint> renderVertexFlagList;

			public unsafe void Execute(int rmindex)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderMeshInfoList);
				uint flag = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->flag;
				int renderSharedMeshIndex = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->renderSharedMeshIndex;
				int sharedRenderMeshVertexStartIndex = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->sharedRenderMeshVertexStartIndex;
				int meshUseCount = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->meshUseCount;
				global::Unity.Mathematics.int4 childMeshVertexStartIndex = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->childMeshVertexStartIndex;
				global::Unity.Mathematics.int4 childMeshWeightStartIndex = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->childMeshWeightStartIndex;
				global::Unity.Mathematics.int4 virtualMeshVertexStartIndex = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->virtualMeshVertexStartIndex;
				global::Unity.Mathematics.int4 sharedVirtualMeshVertexStartIndex = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->sharedVirtualMeshVertexStartIndex;
				global::Unity.Mathematics.int4 linkMeshCount = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->linkMeshCount;
				int chunkNo = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->vertexChunk.chunkNo;
				int startIndex = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->vertexChunk.startIndex;
				ChunkData vertexChunk = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->vertexChunk;
				int dataLength = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->vertexChunk.dataLength;
				int useLength = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->vertexChunk.useLength;
				int chunkNo2 = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->boneWeightsChunk.chunkNo;
				int startIndex2 = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->boneWeightsChunk.startIndex;
				ChunkData boneWeightsChunk = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->boneWeightsChunk;
				int transformIndex = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->transformIndex;
				float baseScale = ((PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)))->baseScale;
				if ((byte)(flag & 1) == 0 || meshUseCount < 1)
				{
					return;
				}
				uint num = updateFlag;
				if ((num & flag) == 0)
				{
					return;
				}
				if (dataLength >= 1)
				{
					void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedRenderMeshInfoList);
					int startIndex3 = ((PhysicsManagerMeshData.SharedRenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + (renderSharedMeshIndex & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerMeshData.SharedRenderMeshInfo)))->bonePerVertexChunk.startIndex;
					int startIndex4 = ((PhysicsManagerMeshData.SharedRenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + (renderSharedMeshIndex & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerMeshData.SharedRenderMeshInfo)))->boneWeightsChunk.startIndex;
					int rendererBoneIndex = ((PhysicsManagerMeshData.SharedRenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + (renderSharedMeshIndex & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerMeshData.SharedRenderMeshInfo)))->rendererBoneIndex;
					uint flag2 = ((PhysicsManagerMeshData.SharedRenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks2 + (renderSharedMeshIndex & 0x3FFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerMeshData.SharedRenderMeshInfo)))->flag;
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						short num4 = (short)(ushort)(*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderVertexFlagList) + ((startIndex + num2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint)));
						int num5 = 0;
						int num6 = (ushort)num4;
						int num7 = 65536;
						ushort num8 = 0;
						long num9 = 65536L;
						while (true)
						{
							if (((flag >> num5 >> 28) & 1) << 28 != 0)
							{
								int num10 = childMeshVertexStartIndex[num5];
								int num11 = childMeshWeightStartIndex[num5];
								int num12 = virtualMeshVertexStartIndex[num5];
								int num13 = sharedVirtualMeshVertexStartIndex[num5];
								uint pack = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedChildVertexInfoList) + ((num10 + num2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
								int num14 = DataUtility.Unpack4_28Hi(pack);
								int num15 = DataUtility.Unpack4_28Low(pack);
								int num16;
								if (num14 >= 1)
								{
									void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedChildVertexWeightList);
									void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexUseList);
									num16 = 0;
									int num17 = 0;
									long num18 = 0L;
									while (true)
									{
										int parentIndex = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks3 + (num11 + num15 + num16) * (uint)sizeof(MeshData.VertexWeight)))->parentIndex;
										if (((byte*)unsafeBufferPointerWithoutChecks4)[(parentIndex + num12) * (uint)sizeof(byte)] == 0)
										{
											break;
										}
										if (((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualVertexFixList))[(parentIndex + num12) * (uint)sizeof(byte)] != 0)
										{
											if (num17 + 1 > (int)(((long)((ulong)(num14 * 75 * 1374389535L) >> 37 << 37) >> 37) & 0xFFFFFFFFL) + (int)((ulong)(num14 * 75 * 1374389535L) >> 63))
											{
												break;
											}
											num17++;
										}
										if ((uint)num14 != num18 + 1L)
										{
											num16++;
											num18++;
											continue;
										}
										num16 = num14;
										break;
									}
								}
								else
								{
									num16 = 0;
								}
								int num19 = ((num14 == num16) ? num7 : 0) | num6;
								num8 = (ushort)((ushort)((uint)((num14 == num16) ? num7 : 0) >> 16) | num8);
								num6 = num19;
							}
							if (num5 + 1 == 4)
							{
								break;
							}
							num5++;
							num7 = (int)(num9 & 0x7FFFFFFFL) << 1;
							num9 = (num9 & 0x7FFFFFFFL) << 1;
						}
						*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderVertexFlagList) + ((startIndex + num2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint)) = num6;
						if (num8 == 0)
						{
							global::Unity.Mathematics.float3 float5 = *(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedRenderVertices) + (sharedRenderMeshVertexStartIndex + num2) * (uint)sizeof(global::Unity.Mathematics.float3));
							*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderPosList) + (startIndex + num2) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
							global::Unity.Mathematics.float3 float6 = *(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedRenderNormals) + (sharedRenderMeshVertexStartIndex + num2) * (uint)sizeof(global::Unity.Mathematics.float3));
							*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderNormalList) + (startIndex + num2) * (uint)sizeof(global::Unity.Mathematics.float3)) = float6;
							global::Unity.Mathematics.float4 float7 = *(global::Unity.Mathematics.float4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedRenderTangents) + ((sharedRenderMeshVertexStartIndex + num2) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4));
							*(global::Unity.Mathematics.float4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderTangentList) + ((startIndex + num2) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4)) = float7;
						}
						if (((flag2 >> 2) & 1) << 2 != 0)
						{
							void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedBonesPerVertexStartList);
							void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedBonesPerVertexList);
							int num20 = *(int*)((byte*)unsafeBufferPointerWithoutChecks5 + ((startIndex3 + num2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
							byte b = ((byte*)unsafeBufferPointerWithoutChecks6)[(startIndex3 + num2) * (uint)sizeof(byte)];
							if ((uint)num6 < 65536u)
							{
								if (b != 0)
								{
									int num21 = num20 + startIndex4;
									int num22 = startIndex2 + num20;
									long num23 = b;
									while (true)
									{
										void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedBoneWeightList);
										*(global::UnityEngine.BoneWeight1*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderBoneWeightList) + (num22 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.BoneWeight1)) = *(global::UnityEngine.BoneWeight1*)((byte*)unsafeBufferPointerWithoutChecks7 + (num21 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.BoneWeight1));
										if (num23 == 1L)
										{
											break;
										}
										num21++;
										num22++;
										num23 += -1L;
									}
								}
							}
							else if (b != 0)
							{
								int num24 = startIndex4 + num20;
								int num25 = num20 + startIndex2;
								long num26 = b;
								while (true)
								{
									global::UnityEngine.BoneWeight1 boneWeight = *(global::UnityEngine.BoneWeight1*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedBoneWeightList) + (num24 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.BoneWeight1));
									boneWeight.boneIndex = rendererBoneIndex;
									*(global::UnityEngine.BoneWeight1*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderBoneWeightList) + (num25 & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.BoneWeight1)) = boneWeight;
									if (num26 == 1L)
									{
										break;
									}
									num24++;
									num25++;
									num26 += -1L;
								}
							}
						}
						if (num3 + 1L >= dataLength)
						{
							break;
						}
						num2++;
						num3++;
					}
					num = updateFlag;
					unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderMeshInfoList);
				}
				*(PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo)) = new PhysicsManagerMeshData.RenderMeshInfo
				{
					flag = (flag & ~num),
					renderSharedMeshIndex = renderSharedMeshIndex,
					sharedRenderMeshVertexStartIndex = sharedRenderMeshVertexStartIndex,
					meshUseCount = meshUseCount,
					childMeshVertexStartIndex = childMeshVertexStartIndex,
					childMeshWeightStartIndex = childMeshWeightStartIndex,
					virtualMeshVertexStartIndex = virtualMeshVertexStartIndex,
					sharedVirtualMeshVertexStartIndex = sharedVirtualMeshVertexStartIndex,
					linkMeshCount = linkMeshCount,
					vertexChunk = vertexChunk,
					boneWeightsChunk = boneWeightsChunk,
					transformIndex = transformIndex,
					baseScale = baseScale
				};
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CollectLocalPositionNormalTangentForEachMeshJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> transformRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformSclList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<uint> sharedChildVertexInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.MeshData.VertexWeight> sharedChildVertexWeightList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> virtualRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<uint> renderVertexFlagList;

			[global::Unity.Collections.WriteOnlyAttribute]
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderPosList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderNormalList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4> renderTangentList;

			public unsafe void Execute(int rmindex)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderMeshInfoList);
				PhysicsManagerMeshData.RenderMeshInfo* ptr = (PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo));
				uint flag = ptr->flag;
				int renderSharedMeshIndex = ptr->renderSharedMeshIndex;
				PhysicsManagerMeshData.RenderMeshInfo renderMeshInfo = *(PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + rmindex * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo));
				int sharedRenderMeshVertexStartIndex = ptr->sharedRenderMeshVertexStartIndex;
				int meshUseCount = ptr->meshUseCount;
				int chunkNo = ptr->vertexChunk.chunkNo;
				int startIndex = ptr->vertexChunk.startIndex;
				int dataLength = ptr->vertexChunk.dataLength;
				int useLength = ptr->vertexChunk.useLength;
				int transformIndex = ptr->transformIndex;
				float baseScale = ptr->baseScale;
				if ((byte)(flag & 1) == 0 || meshUseCount < 1 || ((flag >> 5) & 1) << 5 != 0)
				{
					return;
				}
				global::Unity.Mathematics.float3 float5 = *(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformPosList) + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3));
				global::Unity.Mathematics.quaternion quaternion2 = *(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformRotList) + (transformIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion));
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformSclList);
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				global::Unity.Mathematics.float3 float6 = *(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3));
				float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float scaleRatio = ((baseScale > 0f) ? ((float)global::System.Math.Sqrt(z * z + (x * x + y * y)) / baseScale) : 1f);
				if (dataLength < 1)
				{
					return;
				}
				int num = 0;
				while (true)
				{
					uint num2 = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderVertexFlagList) + ((num + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
					if (num2 >= 65536)
					{
						PhysicsManagerMeshData.RenderMeshInfo r_minfo = renderMeshInfo;
						global::Unity.Mathematics.float3 tpos = float5;
						global::Unity.Mathematics.quaternion trot = quaternion2;
						global::Unity.Mathematics.float3 tscl = float6;
						global::Unity.Mathematics.quaternion itrot = new global::Unity.Mathematics.quaternion
						{
							value = 
							{
								x = -quaternion2.value.x * (1f / (quaternion2.value.w * quaternion2.value.w + (quaternion2.value.z * quaternion2.value.z + (quaternion2.value.x * quaternion2.value.x + quaternion2.value.y * quaternion2.value.y)))),
								y = -quaternion2.value.y * (1f / (quaternion2.value.w * quaternion2.value.w + (quaternion2.value.z * quaternion2.value.z + (quaternion2.value.x * quaternion2.value.x + quaternion2.value.y * quaternion2.value.y)))),
								z = 1f / (quaternion2.value.w * quaternion2.value.w + (quaternion2.value.z * quaternion2.value.z + (quaternion2.value.x * quaternion2.value.x + quaternion2.value.y * quaternion2.value.y))) * -quaternion2.value.z,
								w = quaternion2.value.w * (1f / (quaternion2.value.w * quaternion2.value.w + (quaternion2.value.z * quaternion2.value.z + (quaternion2.value.x * quaternion2.value.x + quaternion2.value.y * quaternion2.value.y))))
							}
						};
						CollectionVertex(scaleDirection: new global::Unity.Mathematics.float3
						{
							x = ((!(x > 0f)) ? 0f : 1f) - ((!(x < 0f)) ? 0f : 1f),
							y = ((!(y > 0f)) ? 0f : 1f) - ((!(y < 0f)) ? 0f : 1f),
							z = ((!(z > 0f)) ? 0f : 1f) - ((!(z < 0f)) ? 0f : 1f)
						}, r_minfo: in r_minfo, sharedChildVertexInfoList: in sharedChildVertexInfoList, sharedChildVertexWeightList: in sharedChildVertexWeightList, virtualPosList: in virtualPosList, virtualRotList: in virtualRotList, tpos: in tpos, trot: in trot, tscl: in tscl, itrot: in itrot, scaleRatio: scaleRatio, calcNormal: (byte)((flag >> 3) & 1) != 0, calcTangent: (byte)((flag >> 4) & 1) != 0, vindex: num + startIndex, i: num, flag: num2, renderPosList: ref renderPosList, renderNormalList: ref renderNormalList, renderTangentList: ref renderTangentList);
					}
					if (num + 1 >= dataLength)
					{
						break;
					}
					num++;
				}
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CollectLocalPositionNormalTangentForEachVertexJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> transformRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformSclList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<uint> sharedChildVertexInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.MeshData.VertexWeight> sharedChildVertexWeightList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> virtualRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<uint> renderVertexFlagList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderPosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderNormalList;

			[global::Unity.Collections.WriteOnlyAttribute]
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4> renderTangentList;

			public unsafe void Execute(int vindex)
			{
				uint num = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderVertexFlagList) + (vindex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
				if (num >= 65536)
				{
					int num2 = DataUtility.Unpack16Low(num);
					void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderMeshInfoList);
					PhysicsManagerMeshData.RenderMeshInfo* ptr = (PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num2 + -1) * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo));
					uint flag = ptr->flag;
					int renderSharedMeshIndex = ptr->renderSharedMeshIndex;
					PhysicsManagerMeshData.RenderMeshInfo r_minfo = *(PhysicsManagerMeshData.RenderMeshInfo*)((byte*)unsafeBufferPointerWithoutChecks + (num2 + -1) * (uint)sizeof(PhysicsManagerMeshData.RenderMeshInfo));
					int sharedRenderMeshVertexStartIndex = ptr->sharedRenderMeshVertexStartIndex;
					int meshUseCount = ptr->meshUseCount;
					int chunkNo = ptr->vertexChunk.chunkNo;
					int startIndex = ptr->vertexChunk.startIndex;
					int transformIndex = ptr->transformIndex;
					float baseScale = ptr->baseScale;
					if ((byte)(flag & 1) != 0 && meshUseCount >= 1 && ((flag >> 5) & 1) << 5 == 0)
					{
						global::Unity.Mathematics.float3 tpos = *(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformPosList) + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3));
						global::Unity.Mathematics.quaternion trot = *(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformRotList) + (transformIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion));
						void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformSclList);
						float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						global::Unity.Mathematics.float3 tscl = *(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3));
						float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						float scaleRatio = ((baseScale > 0f) ? ((float)global::System.Math.Sqrt(z * z + (x * x + y * y)) / baseScale) : 1f);
						global::Unity.Mathematics.quaternion itrot = new global::Unity.Mathematics.quaternion
						{
							value = 
							{
								x = -trot.value.x * (1f / (trot.value.w * trot.value.w + (trot.value.z * trot.value.z + (trot.value.x * trot.value.x + trot.value.y * trot.value.y)))),
								y = -trot.value.y * (1f / (trot.value.w * trot.value.w + (trot.value.z * trot.value.z + (trot.value.x * trot.value.x + trot.value.y * trot.value.y)))),
								z = 1f / (trot.value.w * trot.value.w + (trot.value.z * trot.value.z + (trot.value.x * trot.value.x + trot.value.y * trot.value.y))) * -trot.value.z,
								w = trot.value.w * (1f / (trot.value.w * trot.value.w + (trot.value.z * trot.value.z + (trot.value.x * trot.value.x + trot.value.y * trot.value.y))))
							}
						};
						CollectionVertex(scaleDirection: new global::Unity.Mathematics.float3
						{
							x = ((!(x > 0f)) ? 0f : 1f) - ((!(x < 0f)) ? 0f : 1f),
							y = ((!(y > 0f)) ? 0f : 1f) - ((!(y < 0f)) ? 0f : 1f),
							z = ((!(z > 0f)) ? 0f : 1f) - ((!(z < 0f)) ? 0f : 1f)
						}, r_minfo: in r_minfo, sharedChildVertexInfoList: in sharedChildVertexInfoList, sharedChildVertexWeightList: in sharedChildVertexWeightList, virtualPosList: in virtualPosList, virtualRotList: in virtualRotList, tpos: in tpos, trot: in trot, tscl: in tscl, itrot: in itrot, scaleRatio: scaleRatio, calcNormal: (byte)((flag >> 3) & 1) != 0, calcTangent: (byte)((flag >> 4) & 1) != 0, vindex: vindex, i: vindex - startIndex, flag: num, renderPosList: ref renderPosList, renderNormalList: ref renderNormalList, renderTangentList: ref renderTangentList);
					}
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
			return Manager.Mesh.renderMeshInfoList.Count < Manager.UpdateTime.WorkerMaximumCount * 3;
		}

		public override void Warmup()
		{
			if (Manager.Mesh.renderMeshInfoList.Count != 0)
			{
				PhysicsManagerCompute compute = Manager.Compute;
				MagicaPhysicsManager manager = Manager;
				int swapIndex = compute.SwapIndex;
				FixedNativeList<PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList = manager.Mesh.renderMeshInfoList;
				MagicaPhysicsManager manager2 = Manager;
				if (manager2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList2 = renderMeshInfoList.ToJobArray();
				FixedNativeList<PhysicsManagerMeshData.SharedRenderMeshInfo> sharedRenderMeshInfoList = manager2.Mesh.sharedRenderMeshInfoList;
				MagicaPhysicsManager manager3 = Manager;
				if (manager3 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.SharedRenderMeshInfo> sharedRenderMeshInfoList2 = sharedRenderMeshInfoList.ToJobArray();
				FixedChunkNativeArray<byte> virtualVertexUseList = manager3.Mesh.virtualVertexUseList;
				MagicaPhysicsManager manager4 = Manager;
				if (manager4 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<byte> virtualVertexUseList2 = virtualVertexUseList.ToJobArray();
				FixedChunkNativeArray<byte> virtualVertexFixList = manager4.Mesh.virtualVertexFixList;
				MagicaPhysicsManager manager5 = Manager;
				if (manager5 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<byte> virtualVertexFixList2 = virtualVertexFixList.ToJobArray();
				FixedChunkNativeArray<uint> sharedChildVertexInfoList = manager5.Mesh.sharedChildVertexInfoList;
				MagicaPhysicsManager manager6 = Manager;
				if (manager6 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<uint> sharedChildVertexInfoList2 = sharedChildVertexInfoList.ToJobArray();
				FixedChunkNativeArray<MeshData.VertexWeight> sharedChildWeightList = manager6.Mesh.sharedChildWeightList;
				MagicaPhysicsManager manager7 = Manager;
				if (manager7 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.MeshData.VertexWeight> sharedChildVertexWeightList = sharedChildWeightList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> sharedRenderVertices = manager7.Mesh.sharedRenderVertices;
				MagicaPhysicsManager manager8 = Manager;
				if (manager8 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> sharedRenderVertices2 = sharedRenderVertices.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> sharedRenderNormals = manager8.Mesh.sharedRenderNormals;
				MagicaPhysicsManager manager9 = Manager;
				if (manager9 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> sharedRenderNormals2 = sharedRenderNormals.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float4> sharedRenderTangents = manager9.Mesh.sharedRenderTangents;
				MagicaPhysicsManager manager10 = Manager;
				if (manager10 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4> sharedRenderTangents2 = sharedRenderTangents.ToJobArray();
				FixedChunkNativeArray<byte> sharedBonesPerVertexList = manager10.Mesh.sharedBonesPerVertexList;
				MagicaPhysicsManager manager11 = Manager;
				if (manager11 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<byte> sharedBonesPerVertexList2 = sharedBonesPerVertexList.ToJobArray();
				FixedChunkNativeArray<int> sharedBonesPerVertexStartList = manager11.Mesh.sharedBonesPerVertexStartList;
				MagicaPhysicsManager manager12 = Manager;
				if (manager12 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<int> sharedBonesPerVertexStartList2 = sharedBonesPerVertexStartList.ToJobArray();
				FixedChunkNativeArray<global::UnityEngine.BoneWeight1> sharedBoneWeightList = manager12.Mesh.sharedBoneWeightList;
				MagicaPhysicsManager manager13 = Manager;
				if (manager13 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::UnityEngine.BoneWeight1> sharedBoneWeightList2 = sharedBoneWeightList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> renderPosList = manager13.Mesh.renderPosList;
				MagicaPhysicsManager manager14 = Manager;
				if (manager14 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderPosList2 = renderPosList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> renderNormalList = manager14.Mesh.renderNormalList;
				MagicaPhysicsManager manager15 = Manager;
				if (manager15 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderNormalList2 = renderNormalList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float4> renderTangentList = manager15.Mesh.renderTangentList;
				MagicaPhysicsManager manager16 = Manager;
				if (manager16 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4> renderTangentList2 = renderTangentList.ToJobArray();
				FixedChunkNativeArray<global::UnityEngine.BoneWeight1> renderBoneWeightList = manager16.Mesh.renderBoneWeightList;
				MagicaPhysicsManager manager17 = Manager;
				if (manager17 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::UnityEngine.BoneWeight1> renderBoneWeightList2 = renderBoneWeightList.ToJobArray();
				FixedChunkNativeArray<uint> renderVertexFlagList = manager17.Mesh.renderVertexFlagList;
				MagicaPhysicsManager manager18 = Manager;
				if (manager18 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<uint> renderVertexFlagList2 = renderVertexFlagList.ToJobArray();
				PhysicsManagerCompute compute2 = manager18.Compute;
				FixedNativeList<PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList3 = Manager.Mesh.renderMeshInfoList;
				MagicaPhysicsManager manager19 = Manager;
				compute2.MasterJob = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: renderMeshInfoList3.Length, dependsOn: manager19.Compute.MasterJob, jobData: new CalcVertexUseFlagJob
				{
					updateFlag = (uint)(16777216 << swapIndex),
					renderMeshInfoList = renderMeshInfoList2,
					sharedRenderMeshInfoList = sharedRenderMeshInfoList2,
					virtualVertexUseList = virtualVertexUseList2,
					virtualVertexFixList = virtualVertexFixList2,
					sharedChildVertexInfoList = sharedChildVertexInfoList2,
					sharedChildVertexWeightList = sharedChildVertexWeightList,
					sharedRenderVertices = sharedRenderVertices2,
					sharedRenderNormals = sharedRenderNormals2,
					sharedRenderTangents = sharedRenderTangents2,
					sharedBonesPerVertexList = sharedBonesPerVertexList2,
					sharedBonesPerVertexStartList = sharedBonesPerVertexStartList2,
					sharedBoneWeightList = sharedBoneWeightList2,
					renderPosList = renderPosList2,
					renderNormalList = renderNormalList2,
					renderTangentList = renderTangentList2,
					renderBoneWeightList = renderBoneWeightList2,
					renderVertexFlagList = renderVertexFlagList2
				}, innerloopBatchCount: 1);
			}
		}

		public override global::Unity.Jobs.JobHandle PreUpdate(global::Unity.Jobs.JobHandle jobHandle)
		{
			return jobHandle;
		}

		public override global::Unity.Jobs.JobHandle PostUpdate(global::Unity.Jobs.JobHandle jobHandle)
		{
			if (Manager.Mesh.renderMeshInfoList.Count == 0)
			{
				return jobHandle;
			}
			bool flag = IsPerformMeshProcessForEachParticle();
			MagicaPhysicsManager manager = Manager;
			if (flag)
			{
				FixedNativeList<PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList = manager.Mesh.renderMeshInfoList;
				MagicaPhysicsManager manager2 = Manager;
				if (manager2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList2 = renderMeshInfoList.ToJobArray();
				FixedNativeList<global::Unity.Mathematics.float3> bonePosList = manager2.Bone.bonePosList;
				MagicaPhysicsManager manager3 = Manager;
				if (manager3 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformPosList = bonePosList.ToJobArray();
				FixedNativeList<global::Unity.Mathematics.quaternion> boneRotList = manager3.Bone.boneRotList;
				MagicaPhysicsManager manager4 = Manager;
				if (manager4 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> transformRotList = boneRotList.ToJobArray();
				FixedNativeList<global::Unity.Mathematics.float3> boneSclList = manager4.Bone.boneSclList;
				MagicaPhysicsManager manager5 = Manager;
				if (manager5 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformSclList = boneSclList.ToJobArray();
				FixedChunkNativeArray<uint> sharedChildVertexInfoList = manager5.Mesh.sharedChildVertexInfoList;
				MagicaPhysicsManager manager6 = Manager;
				if (manager6 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<uint> sharedChildVertexInfoList2 = sharedChildVertexInfoList.ToJobArray();
				FixedChunkNativeArray<MeshData.VertexWeight> sharedChildWeightList = manager6.Mesh.sharedChildWeightList;
				MagicaPhysicsManager manager7 = Manager;
				if (manager7 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.MeshData.VertexWeight> sharedChildVertexWeightList = sharedChildWeightList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualPosList = manager7.Mesh.virtualPosList;
				MagicaPhysicsManager manager8 = Manager;
				if (manager8 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList2 = virtualPosList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> virtualRotList = manager8.Mesh.virtualRotList;
				MagicaPhysicsManager manager9 = Manager;
				if (manager9 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> virtualRotList2 = virtualRotList.ToJobArray();
				FixedChunkNativeArray<uint> renderVertexFlagList = manager9.Mesh.renderVertexFlagList;
				MagicaPhysicsManager manager10 = Manager;
				if (manager10 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<uint> renderVertexFlagList2 = renderVertexFlagList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> renderPosList = manager10.Mesh.renderPosList;
				MagicaPhysicsManager manager11 = Manager;
				if (manager11 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderPosList2 = renderPosList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> renderNormalList = manager11.Mesh.renderNormalList;
				MagicaPhysicsManager manager12 = Manager;
				if (manager12 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderNormalList2 = renderNormalList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float4> renderTangentList = manager12.Mesh.renderTangentList;
				MagicaPhysicsManager manager13 = Manager;
				if (manager13 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4> renderTangentList2 = renderTangentList.ToJobArray();
				return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager13.Mesh.renderPosList.Length, jobData: new CollectLocalPositionNormalTangentForEachVertexJob
				{
					renderMeshInfoList = renderMeshInfoList2,
					transformPosList = transformPosList,
					transformRotList = transformRotList,
					transformSclList = transformSclList,
					sharedChildVertexInfoList = sharedChildVertexInfoList2,
					sharedChildVertexWeightList = sharedChildVertexWeightList,
					virtualPosList = virtualPosList2,
					virtualRotList = virtualRotList2,
					renderVertexFlagList = renderVertexFlagList2,
					renderPosList = renderPosList2,
					renderNormalList = renderNormalList2,
					renderTangentList = renderTangentList2
				}, innerloopBatchCount: 128, dependsOn: jobHandle);
			}
			FixedNativeList<PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList3 = manager.Mesh.renderMeshInfoList;
			MagicaPhysicsManager manager14 = Manager;
			if (manager14 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerMeshData.RenderMeshInfo> renderMeshInfoList4 = renderMeshInfoList3.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.float3> bonePosList2 = manager14.Bone.bonePosList;
			MagicaPhysicsManager manager15 = Manager;
			if (manager15 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformPosList2 = bonePosList2.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.quaternion> boneRotList2 = manager15.Bone.boneRotList;
			MagicaPhysicsManager manager16 = Manager;
			if (manager16 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> transformRotList2 = boneRotList2.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.float3> boneSclList2 = manager16.Bone.boneSclList;
			MagicaPhysicsManager manager17 = Manager;
			if (manager17 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> transformSclList2 = boneSclList2.ToJobArray();
			FixedChunkNativeArray<uint> sharedChildVertexInfoList3 = manager17.Mesh.sharedChildVertexInfoList;
			MagicaPhysicsManager manager18 = Manager;
			if (manager18 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<uint> sharedChildVertexInfoList4 = sharedChildVertexInfoList3.ToJobArray();
			FixedChunkNativeArray<MeshData.VertexWeight> sharedChildWeightList2 = manager18.Mesh.sharedChildWeightList;
			MagicaPhysicsManager manager19 = Manager;
			if (manager19 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.MeshData.VertexWeight> sharedChildVertexWeightList2 = sharedChildWeightList2.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualPosList3 = manager19.Mesh.virtualPosList;
			MagicaPhysicsManager manager20 = Manager;
			if (manager20 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList4 = virtualPosList3.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> virtualRotList3 = manager20.Mesh.virtualRotList;
			MagicaPhysicsManager manager21 = Manager;
			if (manager21 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> virtualRotList4 = virtualRotList3.ToJobArray();
			FixedChunkNativeArray<uint> renderVertexFlagList3 = manager21.Mesh.renderVertexFlagList;
			MagicaPhysicsManager manager22 = Manager;
			if (manager22 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<uint> renderVertexFlagList4 = renderVertexFlagList3.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> renderPosList3 = manager22.Mesh.renderPosList;
			MagicaPhysicsManager manager23 = Manager;
			if (manager23 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderPosList4 = renderPosList3.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> renderNormalList3 = manager23.Mesh.renderNormalList;
			MagicaPhysicsManager manager24 = Manager;
			if (manager24 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderNormalList4 = renderNormalList3.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float4> renderTangentList3 = manager24.Mesh.renderTangentList;
			MagicaPhysicsManager manager25 = Manager;
			if (manager25 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4> renderTangentList4 = renderTangentList3.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager25.Mesh.renderMeshInfoList.Length, jobData: new CollectLocalPositionNormalTangentForEachMeshJob
			{
				renderMeshInfoList = renderMeshInfoList4,
				transformPosList = transformPosList2,
				transformRotList = transformRotList2,
				transformSclList = transformSclList2,
				sharedChildVertexInfoList = sharedChildVertexInfoList4,
				sharedChildVertexWeightList = sharedChildVertexWeightList2,
				virtualPosList = virtualPosList4,
				virtualRotList = virtualRotList4,
				renderVertexFlagList = renderVertexFlagList4,
				renderPosList = renderPosList4,
				renderNormalList = renderNormalList4,
				renderTangentList = renderTangentList4
			}, innerloopBatchCount: 1, dependsOn: jobHandle);
		}

		[MethodImpl((MethodImplOptions)256)]
		private unsafe static void CollectionVertex(in PhysicsManagerMeshData.RenderMeshInfo r_minfo, in global::Unity.Collections.NativeArray<uint> sharedChildVertexInfoList, in global::Unity.Collections.NativeArray<global::MagicaCloth.MeshData.VertexWeight> sharedChildVertexWeightList, in global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> virtualPosList, in global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> virtualRotList, in global::Unity.Mathematics.float3 tpos, in global::Unity.Mathematics.quaternion trot, in global::Unity.Mathematics.float3 tscl, in global::Unity.Mathematics.quaternion itrot, float scaleRatio, in global::Unity.Mathematics.float3 scaleDirection, bool calcNormal, bool calcTangent, int vindex, int i, uint flag, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderPosList, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> renderNormalList, ref global::Unity.Collections.NativeArray<global::Unity.Mathematics.float4> renderTangentList)
		{
			int num = 0;
			int num2 = 65536;
			long num3 = 65536L;
			int num4 = 0;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			float num8 = 0f;
			float num9 = 0f;
			float num10 = 0f;
			float num11 = 0f;
			float num12 = 0f;
			float num13 = 0f;
			while (true)
			{
				if (((r_minfo.flag >> num >> 28) & 1) << 28 != 0)
				{
					int num14 = r_minfo.childMeshVertexStartIndex[num];
					int num15 = r_minfo.childMeshWeightStartIndex[num];
					int num16 = r_minfo.virtualMeshVertexStartIndex[num];
					int num17 = r_minfo.sharedVirtualMeshVertexStartIndex[num];
					if ((num2 & (int)flag) != 0)
					{
						uint pack = *(uint*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedChildVertexInfoList) + ((num14 + i) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(uint));
						int num18 = DataUtility.Unpack4_28Hi(pack);
						int num19 = DataUtility.Unpack4_28Low(pack);
						float num58;
						float num59;
						float num60;
						if (calcTangent)
						{
							float num49;
							float num50;
							float num51;
							float num52;
							float num53;
							float num54;
							float num55;
							float num56;
							float num57;
							if (num18 >= 1)
							{
								int num20 = num15 + num19;
								long num21 = (uint)num18;
								float num22 = 0f;
								float num23 = 0f;
								float num24 = 0f;
								float num25 = 0f;
								float num26 = 0f;
								float num27 = 0f;
								float num28 = 0f;
								float num29 = 0f;
								float num30 = 0f;
								float weight;
								float x;
								float y;
								float z;
								float x2;
								float y2;
								float z2;
								float w;
								global::Unity.Mathematics.float3 float5;
								float x3;
								float y3;
								float z3;
								global::Unity.Mathematics.float3 float6;
								float x4;
								float y4;
								float z4;
								global::Unity.Mathematics.float3 float7;
								float x5;
								float y5;
								float z5;
								while (true)
								{
									void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedChildVertexWeightList);
									void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualPosList);
									void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualRotList);
									global::UnityEngine.Vector3 localPos = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks + num20 * (uint)sizeof(MeshData.VertexWeight)))->localPos;
									global::UnityEngine.Vector3 localNor = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks + num20 * (uint)sizeof(MeshData.VertexWeight)))->localNor;
									int parentIndex = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks + num20 * (uint)sizeof(MeshData.VertexWeight)))->parentIndex;
									weight = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks + num20 * (uint)sizeof(MeshData.VertexWeight)))->weight;
									global::UnityEngine.Vector3 localTan = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks + num20 * (uint)sizeof(MeshData.VertexWeight)))->localTan;
									x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + (parentIndex + num16) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
									y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + (parentIndex + num16) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
									z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + (parentIndex + num16) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
									x2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + ((parentIndex + num16) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
									y2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + ((parentIndex + num16) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
									z2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + ((parentIndex + num16) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
									w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + ((parentIndex + num16) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
									float5 = localPos;
									x3 = scaleDirection.x;
									y3 = scaleDirection.y;
									z3 = scaleDirection.z;
									float6 = localNor;
									x4 = scaleDirection.x;
									y4 = scaleDirection.y;
									z4 = scaleDirection.z;
									float7 = localTan;
									x5 = scaleDirection.x;
									y5 = scaleDirection.y;
									z5 = scaleDirection.z;
									if (num21 == 1L)
									{
										break;
									}
									int num31 = num20 + 1;
									long num32 = num21 + -1L;
									float num33 = num22 + weight * (x + (float5.x * x3 * scaleRatio + w * (y2 * (float5.z * z3 * scaleRatio) - z2 * (float5.y * y3 * scaleRatio) + (y2 * (float5.z * z3 * scaleRatio) - z2 * (float5.y * y3 * scaleRatio))) + (y2 * (x2 * (float5.y * y3 * scaleRatio) - y2 * (float5.x * x3 * scaleRatio) + (x2 * (float5.y * y3 * scaleRatio) - y2 * (float5.x * x3 * scaleRatio))) - z2 * (z2 * (float5.x * x3 * scaleRatio) - x2 * (float5.z * z3 * scaleRatio) + (z2 * (float5.x * x3 * scaleRatio) - x2 * (float5.z * z3 * scaleRatio))))));
									float num34 = num23 + weight * (z + (float5.z * z3 * scaleRatio + w * (x2 * (float5.y * y3 * scaleRatio) - y2 * (float5.x * x3 * scaleRatio) + (x2 * (float5.y * y3 * scaleRatio) - y2 * (float5.x * x3 * scaleRatio))) + (x2 * (z2 * (float5.x * x3 * scaleRatio) - x2 * (float5.z * z3 * scaleRatio) + (z2 * (float5.x * x3 * scaleRatio) - x2 * (float5.z * z3 * scaleRatio))) - y2 * (y2 * (float5.z * z3 * scaleRatio) - z2 * (float5.y * y3 * scaleRatio) + (y2 * (float5.z * z3 * scaleRatio) - z2 * (float5.y * y3 * scaleRatio))))));
									float num35 = num24 + weight * (y + (float5.y * y3 * scaleRatio + w * (z2 * (float5.x * x3 * scaleRatio) - x2 * (float5.z * z3 * scaleRatio) + (z2 * (float5.x * x3 * scaleRatio) - x2 * (float5.z * z3 * scaleRatio))) + (z2 * (y2 * (float5.z * z3 * scaleRatio) - z2 * (float5.y * y3 * scaleRatio) + (y2 * (float5.z * z3 * scaleRatio) - z2 * (float5.y * y3 * scaleRatio))) - x2 * (x2 * (float5.y * y3 * scaleRatio) - y2 * (float5.x * x3 * scaleRatio) + (x2 * (float5.y * y3 * scaleRatio) - y2 * (float5.x * x3 * scaleRatio))))));
									float num36 = num25 + weight * (float6.x * x4 + w * (y2 * (float6.z * z4) - z2 * (float6.y * y4) + (y2 * (float6.z * z4) - z2 * (float6.y * y4))) + (y2 * (x2 * (float6.y * y4) - y2 * (float6.x * x4) + (x2 * (float6.y * y4) - y2 * (float6.x * x4))) - z2 * (z2 * (float6.x * x4) - x2 * (float6.z * z4) + (z2 * (float6.x * x4) - x2 * (float6.z * z4)))));
									float num37 = num26 + weight * (float6.z * z4 + w * (x2 * (float6.y * y4) - y2 * (float6.x * x4) + (x2 * (float6.y * y4) - y2 * (float6.x * x4))) + (x2 * (z2 * (float6.x * x4) - x2 * (float6.z * z4) + (z2 * (float6.x * x4) - x2 * (float6.z * z4))) - y2 * (y2 * (float6.z * z4) - z2 * (float6.y * y4) + (y2 * (float6.z * z4) - z2 * (float6.y * y4)))));
									float num38 = num27 + weight * (float6.y * y4 + w * (z2 * (float6.x * x4) - x2 * (float6.z * z4) + (z2 * (float6.x * x4) - x2 * (float6.z * z4))) + (z2 * (y2 * (float6.z * z4) - z2 * (float6.y * y4) + (y2 * (float6.z * z4) - z2 * (float6.y * y4))) - x2 * (x2 * (float6.y * y4) - y2 * (float6.x * x4) + (x2 * (float6.y * y4) - y2 * (float6.x * x4)))));
									float num39 = num28 + weight * (float7.x * x5 + w * (y2 * (float7.z * z5) - z2 * (float7.y * y5) + (y2 * (float7.z * z5) - z2 * (float7.y * y5))) + (y2 * (x2 * (float7.y * y5) - y2 * (float7.x * x5) + (x2 * (float7.y * y5) - y2 * (float7.x * x5))) - z2 * (z2 * (float7.x * x5) - x2 * (float7.z * z5) + (z2 * (float7.x * x5) - x2 * (float7.z * z5)))));
									float num40 = num29 + weight * (float7.z * z5 + w * (x2 * (float7.y * y5) - y2 * (float7.x * x5) + (x2 * (float7.y * y5) - y2 * (float7.x * x5))) + (x2 * (z2 * (float7.x * x5) - x2 * (float7.z * z5) + (z2 * (float7.x * x5) - x2 * (float7.z * z5))) - y2 * (y2 * (float7.z * z5) - z2 * (float7.y * y5) + (y2 * (float7.z * z5) - z2 * (float7.y * y5)))));
									num30 += weight * (float7.y * y5 + w * (z2 * (float7.x * x5) - x2 * (float7.z * z5) + (z2 * (float7.x * x5) - x2 * (float7.z * z5))) + (z2 * (y2 * (float7.z * z5) - z2 * (float7.y * y5) + (y2 * (float7.z * z5) - z2 * (float7.y * y5))) - x2 * (x2 * (float7.y * y5) - y2 * (float7.x * x5) + (x2 * (float7.y * y5) - y2 * (float7.x * x5)))));
									num29 = num40;
									num28 = num39;
									num27 = num38;
									num26 = num37;
									num25 = num36;
									num24 = num35;
									num23 = num34;
									num22 = num33;
									num21 = num32;
									num20 = num31;
								}
								float num41 = num22 + weight * (x + (float5.x * x3 * scaleRatio + w * (y2 * (float5.z * z3 * scaleRatio) - z2 * (float5.y * y3 * scaleRatio) + (y2 * (float5.z * z3 * scaleRatio) - z2 * (float5.y * y3 * scaleRatio))) + (y2 * (x2 * (float5.y * y3 * scaleRatio) - y2 * (float5.x * x3 * scaleRatio) + (x2 * (float5.y * y3 * scaleRatio) - y2 * (float5.x * x3 * scaleRatio))) - z2 * (z2 * (float5.x * x3 * scaleRatio) - x2 * (float5.z * z3 * scaleRatio) + (z2 * (float5.x * x3 * scaleRatio) - x2 * (float5.z * z3 * scaleRatio))))));
								float num42 = num23 + weight * (z + (float5.z * z3 * scaleRatio + w * (x2 * (float5.y * y3 * scaleRatio) - y2 * (float5.x * x3 * scaleRatio) + (x2 * (float5.y * y3 * scaleRatio) - y2 * (float5.x * x3 * scaleRatio))) + (x2 * (z2 * (float5.x * x3 * scaleRatio) - x2 * (float5.z * z3 * scaleRatio) + (z2 * (float5.x * x3 * scaleRatio) - x2 * (float5.z * z3 * scaleRatio))) - y2 * (y2 * (float5.z * z3 * scaleRatio) - z2 * (float5.y * y3 * scaleRatio) + (y2 * (float5.z * z3 * scaleRatio) - z2 * (float5.y * y3 * scaleRatio))))));
								float num43 = num24 + weight * (y + (float5.y * y3 * scaleRatio + w * (z2 * (float5.x * x3 * scaleRatio) - x2 * (float5.z * z3 * scaleRatio) + (z2 * (float5.x * x3 * scaleRatio) - x2 * (float5.z * z3 * scaleRatio))) + (z2 * (y2 * (float5.z * z3 * scaleRatio) - z2 * (float5.y * y3 * scaleRatio) + (y2 * (float5.z * z3 * scaleRatio) - z2 * (float5.y * y3 * scaleRatio))) - x2 * (x2 * (float5.y * y3 * scaleRatio) - y2 * (float5.x * x3 * scaleRatio) + (x2 * (float5.y * y3 * scaleRatio) - y2 * (float5.x * x3 * scaleRatio))))));
								float num44 = num25 + weight * (float6.x * x4 + w * (y2 * (float6.z * z4) - z2 * (float6.y * y4) + (y2 * (float6.z * z4) - z2 * (float6.y * y4))) + (y2 * (x2 * (float6.y * y4) - y2 * (float6.x * x4) + (x2 * (float6.y * y4) - y2 * (float6.x * x4))) - z2 * (z2 * (float6.x * x4) - x2 * (float6.z * z4) + (z2 * (float6.x * x4) - x2 * (float6.z * z4)))));
								float num45 = num26 + weight * (float6.z * z4 + w * (x2 * (float6.y * y4) - y2 * (float6.x * x4) + (x2 * (float6.y * y4) - y2 * (float6.x * x4))) + (x2 * (z2 * (float6.x * x4) - x2 * (float6.z * z4) + (z2 * (float6.x * x4) - x2 * (float6.z * z4))) - y2 * (y2 * (float6.z * z4) - z2 * (float6.y * y4) + (y2 * (float6.z * z4) - z2 * (float6.y * y4)))));
								float num46 = num27 + weight * (float6.y * y4 + w * (z2 * (float6.x * x4) - x2 * (float6.z * z4) + (z2 * (float6.x * x4) - x2 * (float6.z * z4))) + (z2 * (y2 * (float6.z * z4) - z2 * (float6.y * y4) + (y2 * (float6.z * z4) - z2 * (float6.y * y4))) - x2 * (x2 * (float6.y * y4) - y2 * (float6.x * x4) + (x2 * (float6.y * y4) - y2 * (float6.x * x4)))));
								float num47 = num28 + weight * (float7.x * x5 + w * (y2 * (float7.z * z5) - z2 * (float7.y * y5) + (y2 * (float7.z * z5) - z2 * (float7.y * y5))) + (y2 * (x2 * (float7.y * y5) - y2 * (float7.x * x5) + (x2 * (float7.y * y5) - y2 * (float7.x * x5))) - z2 * (z2 * (float7.x * x5) - x2 * (float7.z * z5) + (z2 * (float7.x * x5) - x2 * (float7.z * z5)))));
								float num48 = num29 + weight * (float7.z * z5 + w * (x2 * (float7.y * y5) - y2 * (float7.x * x5) + (x2 * (float7.y * y5) - y2 * (float7.x * x5))) + (x2 * (z2 * (float7.x * x5) - x2 * (float7.z * z5) + (z2 * (float7.x * x5) - x2 * (float7.z * z5))) - y2 * (y2 * (float7.z * z5) - z2 * (float7.y * y5) + (y2 * (float7.z * z5) - z2 * (float7.y * y5)))));
								num49 = num30 + weight * (float7.y * y5 + w * (z2 * (float7.x * x5) - x2 * (float7.z * z5) + (z2 * (float7.x * x5) - x2 * (float7.z * z5))) + (z2 * (y2 * (float7.z * z5) - z2 * (float7.y * y5) + (y2 * (float7.z * z5) - z2 * (float7.y * y5))) - x2 * (x2 * (float7.y * y5) - y2 * (float7.x * x5) + (x2 * (float7.y * y5) - y2 * (float7.x * x5)))));
								num50 = num48;
								num51 = num47;
								num52 = num46;
								num53 = num45;
								num54 = num44;
								num55 = num43;
								num56 = num42;
								num57 = num41;
							}
							else
							{
								num57 = 0f;
								num56 = 0f;
								num55 = 0f;
								num54 = 0f;
								num53 = 0f;
								num52 = 0f;
								num51 = 0f;
								num50 = 0f;
								num49 = 0f;
							}
							float x6 = tpos.x;
							float y6 = tpos.y;
							float x7 = itrot.value.x;
							float y7 = itrot.value.y;
							float z6 = tpos.z;
							float z7 = itrot.value.z;
							float w2 = itrot.value.w;
							float x8 = scaleDirection.x;
							float y8 = scaleDirection.y;
							float z8 = tscl.z;
							float x9 = tscl.x;
							float z9 = scaleDirection.z;
							float y9 = tscl.y;
							num58 = (num57 - x6 + w2 * (y7 * (num56 - z6) - z7 * (num55 - y6) + (y7 * (num56 - z6) - z7 * (num55 - y6))) + (y7 * (x7 * (num55 - y6) - y7 * (num57 - x6) + (x7 * (num55 - y6) - y7 * (num57 - x6))) - z7 * (z7 * (num57 - x6) - x7 * (num56 - z6) + (z7 * (num57 - x6) - x7 * (num56 - z6))))) / x9;
							num59 = (num55 - y6 + w2 * (z7 * (num57 - x6) - x7 * (num56 - z6) + (z7 * (num57 - x6) - x7 * (num56 - z6))) + (z7 * (y7 * (num56 - z6) - z7 * (num55 - y6) + (y7 * (num56 - z6) - z7 * (num55 - y6))) - x7 * (x7 * (num55 - y6) - y7 * (num57 - x6) + (x7 * (num55 - y6) - y7 * (num57 - x6))))) / y9;
							num60 = (num56 - z6 + w2 * (x7 * (num55 - y6) - y7 * (num57 - x6) + (x7 * (num55 - y6) - y7 * (num57 - x6))) + (x7 * (z7 * (num57 - x6) - x7 * (num56 - z6) + (z7 * (num57 - x6) - x7 * (num56 - z6))) - y7 * (y7 * (num56 - z6) - z7 * (num55 - y6) + (y7 * (num56 - z6) - z7 * (num55 - y6))))) / z8;
							num8 += (num54 + w2 * (num53 * y7 - num52 * z7 + (num53 * y7 - num52 * z7)) + (y7 * (num52 * x7 - num54 * y7 + (num52 * x7 - num54 * y7)) - z7 * (num54 * z7 - num53 * x7 + (num54 * z7 - num53 * x7)))) * x8;
							num9 += (num52 + w2 * (num54 * z7 - num53 * x7 + (num54 * z7 - num53 * x7)) + (z7 * (num53 * y7 - num52 * z7 + (num53 * y7 - num52 * z7)) - x7 * (num52 * x7 - num54 * y7 + (num52 * x7 - num54 * y7)))) * y8;
							num10 += (num53 + w2 * (num52 * x7 - num54 * y7 + (num52 * x7 - num54 * y7)) + (x7 * (num54 * z7 - num53 * x7 + (num54 * z7 - num53 * x7)) - y7 * (num53 * y7 - num52 * z7 + (num53 * y7 - num52 * z7)))) * z9;
							num11 += (num51 + w2 * (num50 * y7 - num49 * z7 + (num50 * y7 - num49 * z7)) + (y7 * (num49 * x7 - num51 * y7 + (num49 * x7 - num51 * y7)) - z7 * (num51 * z7 - num50 * x7 + (num51 * z7 - num50 * x7)))) * x8;
							num12 += (num49 + w2 * (num51 * z7 - num50 * x7 + (num51 * z7 - num50 * x7)) + (z7 * (num50 * y7 - num49 * z7 + (num50 * y7 - num49 * z7)) - x7 * (num49 * x7 - num51 * y7 + (num49 * x7 - num51 * y7)))) * y8;
							num13 += (num50 + w2 * (num49 * x7 - num51 * y7 + (num49 * x7 - num51 * y7)) + (x7 * (num51 * z7 - num50 * x7 + (num51 * z7 - num50 * x7)) - y7 * (num50 * y7 - num49 * z7 + (num50 * y7 - num49 * z7)))) * z9;
						}
						else if (calcNormal)
						{
							float x13;
							float y13;
							float z13;
							float num81;
							float num82;
							float num83;
							float num84;
							float num85;
							float num86;
							if (num18 > 0)
							{
								int num61 = num15 + num19;
								long num62 = (uint)num18;
								float num63 = 0f;
								float num64 = 0f;
								float num65 = 0f;
								float num66 = 0f;
								float num67 = 0f;
								float num68 = 0f;
								float weight2;
								float x10;
								float y10;
								float z10;
								float x11;
								float y11;
								float z11;
								float w3;
								global::Unity.Mathematics.float3 float8;
								float x12;
								float y12;
								float z12;
								global::Unity.Mathematics.float3 float9;
								while (true)
								{
									void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedChildVertexWeightList);
									void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualPosList);
									void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualRotList);
									global::UnityEngine.Vector3 localPos2 = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks4 + num61 * (uint)sizeof(MeshData.VertexWeight)))->localPos;
									global::UnityEngine.Vector3 localNor2 = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks4 + num61 * (uint)sizeof(MeshData.VertexWeight)))->localNor;
									int parentIndex2 = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks4 + num61 * (uint)sizeof(MeshData.VertexWeight)))->parentIndex;
									weight2 = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks4 + num61 * (uint)sizeof(MeshData.VertexWeight)))->weight;
									x10 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (parentIndex2 + num16) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
									y10 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (parentIndex2 + num16) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
									z10 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (parentIndex2 + num16) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
									x11 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + ((parentIndex2 + num16) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
									y11 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + ((parentIndex2 + num16) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
									z11 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + ((parentIndex2 + num16) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
									w3 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + ((parentIndex2 + num16) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
									float8 = localPos2;
									x12 = scaleDirection.x;
									y12 = scaleDirection.y;
									z12 = scaleDirection.z;
									float9 = localNor2;
									x13 = scaleDirection.x;
									y13 = scaleDirection.y;
									z13 = scaleDirection.z;
									if (num62 == 1L)
									{
										break;
									}
									int num69 = num61 + 1;
									long num70 = num62 + -1L;
									float num71 = num63 + weight2 * (x10 + (float8.x * x12 * scaleRatio + w3 * (y11 * (float8.z * z12 * scaleRatio) - z11 * (float8.y * y12 * scaleRatio) + (y11 * (float8.z * z12 * scaleRatio) - z11 * (float8.y * y12 * scaleRatio))) + (y11 * (x11 * (float8.y * y12 * scaleRatio) - y11 * (float8.x * x12 * scaleRatio) + (x11 * (float8.y * y12 * scaleRatio) - y11 * (float8.x * x12 * scaleRatio))) - z11 * (z11 * (float8.x * x12 * scaleRatio) - x11 * (float8.z * z12 * scaleRatio) + (z11 * (float8.x * x12 * scaleRatio) - x11 * (float8.z * z12 * scaleRatio))))));
									float num72 = num64 + weight2 * (z10 + (float8.z * z12 * scaleRatio + w3 * (x11 * (float8.y * y12 * scaleRatio) - y11 * (float8.x * x12 * scaleRatio) + (x11 * (float8.y * y12 * scaleRatio) - y11 * (float8.x * x12 * scaleRatio))) + (x11 * (z11 * (float8.x * x12 * scaleRatio) - x11 * (float8.z * z12 * scaleRatio) + (z11 * (float8.x * x12 * scaleRatio) - x11 * (float8.z * z12 * scaleRatio))) - y11 * (y11 * (float8.z * z12 * scaleRatio) - z11 * (float8.y * y12 * scaleRatio) + (y11 * (float8.z * z12 * scaleRatio) - z11 * (float8.y * y12 * scaleRatio))))));
									float num73 = num65 + weight2 * (y10 + (float8.y * y12 * scaleRatio + w3 * (z11 * (float8.x * x12 * scaleRatio) - x11 * (float8.z * z12 * scaleRatio) + (z11 * (float8.x * x12 * scaleRatio) - x11 * (float8.z * z12 * scaleRatio))) + (z11 * (y11 * (float8.z * z12 * scaleRatio) - z11 * (float8.y * y12 * scaleRatio) + (y11 * (float8.z * z12 * scaleRatio) - z11 * (float8.y * y12 * scaleRatio))) - x11 * (x11 * (float8.y * y12 * scaleRatio) - y11 * (float8.x * x12 * scaleRatio) + (x11 * (float8.y * y12 * scaleRatio) - y11 * (float8.x * x12 * scaleRatio))))));
									float num74 = num66 + weight2 * (float9.x * x13 + w3 * (y11 * (float9.z * z13) - z11 * (float9.y * y13) + (y11 * (float9.z * z13) - z11 * (float9.y * y13))) + (y11 * (x11 * (float9.y * y13) - y11 * (float9.x * x13) + (x11 * (float9.y * y13) - y11 * (float9.x * x13))) - z11 * (z11 * (float9.x * x13) - x11 * (float9.z * z13) + (z11 * (float9.x * x13) - x11 * (float9.z * z13)))));
									float num75 = num67 + weight2 * (float9.z * z13 + w3 * (x11 * (float9.y * y13) - y11 * (float9.x * x13) + (x11 * (float9.y * y13) - y11 * (float9.x * x13))) + (x11 * (z11 * (float9.x * x13) - x11 * (float9.z * z13) + (z11 * (float9.x * x13) - x11 * (float9.z * z13))) - y11 * (y11 * (float9.z * z13) - z11 * (float9.y * y13) + (y11 * (float9.z * z13) - z11 * (float9.y * y13)))));
									num68 += weight2 * (float9.y * y13 + w3 * (z11 * (float9.x * x13) - x11 * (float9.z * z13) + (z11 * (float9.x * x13) - x11 * (float9.z * z13))) + (z11 * (y11 * (float9.z * z13) - z11 * (float9.y * y13) + (y11 * (float9.z * z13) - z11 * (float9.y * y13))) - x11 * (x11 * (float9.y * y13) - y11 * (float9.x * x13) + (x11 * (float9.y * y13) - y11 * (float9.x * x13)))));
									num67 = num75;
									num66 = num74;
									num65 = num73;
									num64 = num72;
									num63 = num71;
									num62 = num70;
									num61 = num69;
								}
								float num76 = num63 + weight2 * (x10 + (float8.x * x12 * scaleRatio + w3 * (y11 * (float8.z * z12 * scaleRatio) - z11 * (float8.y * y12 * scaleRatio) + (y11 * (float8.z * z12 * scaleRatio) - z11 * (float8.y * y12 * scaleRatio))) + (y11 * (x11 * (float8.y * y12 * scaleRatio) - y11 * (float8.x * x12 * scaleRatio) + (x11 * (float8.y * y12 * scaleRatio) - y11 * (float8.x * x12 * scaleRatio))) - z11 * (z11 * (float8.x * x12 * scaleRatio) - x11 * (float8.z * z12 * scaleRatio) + (z11 * (float8.x * x12 * scaleRatio) - x11 * (float8.z * z12 * scaleRatio))))));
								float num77 = num64 + weight2 * (z10 + (float8.z * z12 * scaleRatio + w3 * (x11 * (float8.y * y12 * scaleRatio) - y11 * (float8.x * x12 * scaleRatio) + (x11 * (float8.y * y12 * scaleRatio) - y11 * (float8.x * x12 * scaleRatio))) + (x11 * (z11 * (float8.x * x12 * scaleRatio) - x11 * (float8.z * z12 * scaleRatio) + (z11 * (float8.x * x12 * scaleRatio) - x11 * (float8.z * z12 * scaleRatio))) - y11 * (y11 * (float8.z * z12 * scaleRatio) - z11 * (float8.y * y12 * scaleRatio) + (y11 * (float8.z * z12 * scaleRatio) - z11 * (float8.y * y12 * scaleRatio))))));
								float num78 = num65 + weight2 * (y10 + (float8.y * y12 * scaleRatio + w3 * (z11 * (float8.x * x12 * scaleRatio) - x11 * (float8.z * z12 * scaleRatio) + (z11 * (float8.x * x12 * scaleRatio) - x11 * (float8.z * z12 * scaleRatio))) + (z11 * (y11 * (float8.z * z12 * scaleRatio) - z11 * (float8.y * y12 * scaleRatio) + (y11 * (float8.z * z12 * scaleRatio) - z11 * (float8.y * y12 * scaleRatio))) - x11 * (x11 * (float8.y * y12 * scaleRatio) - y11 * (float8.x * x12 * scaleRatio) + (x11 * (float8.y * y12 * scaleRatio) - y11 * (float8.x * x12 * scaleRatio))))));
								float num79 = num66 + weight2 * (float9.x * x13 + w3 * (y11 * (float9.z * z13) - z11 * (float9.y * y13) + (y11 * (float9.z * z13) - z11 * (float9.y * y13))) + (y11 * (x11 * (float9.y * y13) - y11 * (float9.x * x13) + (x11 * (float9.y * y13) - y11 * (float9.x * x13))) - z11 * (z11 * (float9.x * x13) - x11 * (float9.z * z13) + (z11 * (float9.x * x13) - x11 * (float9.z * z13)))));
								float num80 = num67 + weight2 * (float9.z * z13 + w3 * (x11 * (float9.y * y13) - y11 * (float9.x * x13) + (x11 * (float9.y * y13) - y11 * (float9.x * x13))) + (x11 * (z11 * (float9.x * x13) - x11 * (float9.z * z13) + (z11 * (float9.x * x13) - x11 * (float9.z * z13))) - y11 * (y11 * (float9.z * z13) - z11 * (float9.y * y13) + (y11 * (float9.z * z13) - z11 * (float9.y * y13)))));
								num81 = num68 + weight2 * (float9.y * y13 + w3 * (z11 * (float9.x * x13) - x11 * (float9.z * z13) + (z11 * (float9.x * x13) - x11 * (float9.z * z13))) + (z11 * (y11 * (float9.z * z13) - z11 * (float9.y * y13) + (y11 * (float9.z * z13) - z11 * (float9.y * y13))) - x11 * (x11 * (float9.y * y13) - y11 * (float9.x * x13) + (x11 * (float9.y * y13) - y11 * (float9.x * x13)))));
								num82 = num80;
								num83 = num79;
								num84 = num78;
								num85 = num77;
								num86 = num76;
							}
							else
							{
								x13 = scaleDirection.x;
								y13 = scaleDirection.y;
								z13 = scaleDirection.z;
								num86 = 0f;
								num85 = 0f;
								num84 = 0f;
								num83 = 0f;
								num82 = 0f;
								num81 = 0f;
							}
							float x14 = itrot.value.x;
							float x15 = tpos.x;
							float y14 = tpos.y;
							float y15 = itrot.value.y;
							float z14 = itrot.value.z;
							float z15 = tpos.z;
							float w4 = itrot.value.w;
							float z16 = tscl.z;
							float x16 = tscl.x;
							float y16 = tscl.y;
							num58 = (num86 - x15 + (y15 * (num85 - z15) - z14 * (num84 - y14) + (y15 * (num85 - z15) - z14 * (num84 - y14))) * w4 + (y15 * (x14 * (num84 - y14) - y15 * (num86 - x15) + (x14 * (num84 - y14) - y15 * (num86 - x15))) - z14 * (z14 * (num86 - x15) - x14 * (num85 - z15) + (z14 * (num86 - x15) - x14 * (num85 - z15))))) / x16;
							num59 = (num84 - y14 + (z14 * (num86 - x15) - x14 * (num85 - z15) + (z14 * (num86 - x15) - x14 * (num85 - z15))) * w4 + (z14 * (y15 * (num85 - z15) - z14 * (num84 - y14) + (y15 * (num85 - z15) - z14 * (num84 - y14))) - x14 * (x14 * (num84 - y14) - y15 * (num86 - x15) + (x14 * (num84 - y14) - y15 * (num86 - x15))))) / y16;
							num60 = (num85 - z15 + w4 * (x14 * (num84 - y14) - y15 * (num86 - x15) + (x14 * (num84 - y14) - y15 * (num86 - x15))) + (x14 * (z14 * (num86 - x15) - x14 * (num85 - z15) + (z14 * (num86 - x15) - x14 * (num85 - z15))) - y15 * (y15 * (num85 - z15) - z14 * (num84 - y14) + (y15 * (num85 - z15) - z14 * (num84 - y14))))) / z16;
							num8 += (num83 + w4 * (num82 * y15 - num81 * z14 + (num82 * y15 - num81 * z14)) + ((num81 * x14 - num83 * y15 + (num81 * x14 - num83 * y15)) * y15 - (num83 * z14 - num82 * x14 + (num83 * z14 - num82 * x14)) * z14)) * x13;
							num9 += (num81 + w4 * (num83 * z14 - num82 * x14 + (num83 * z14 - num82 * x14)) + ((num82 * y15 - num81 * z14 + (num82 * y15 - num81 * z14)) * z14 - x14 * (num81 * x14 - num83 * y15 + (num81 * x14 - num83 * y15)))) * y13;
							num10 += (num82 + w4 * (num81 * x14 - num83 * y15 + (num81 * x14 - num83 * y15)) + (x14 * (num83 * z14 - num82 * x14 + (num83 * z14 - num82 * x14)) - (num82 * y15 - num81 * z14 + (num82 * y15 - num81 * z14)) * y15)) * z13;
						}
						else
						{
							float num98;
							float num99;
							float num100;
							if (num18 >= 1)
							{
								int num87 = num15 + num19;
								long num88 = (uint)num18;
								float num89 = 0f;
								float num90 = 0f;
								float num91 = 0f;
								float weight3;
								float x17;
								float x18;
								float y17;
								float z17;
								float y18;
								float z18;
								float w5;
								global::Unity.Mathematics.float3 float10;
								float x19;
								float y19;
								float z19;
								while (true)
								{
									void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedChildVertexWeightList);
									void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualPosList);
									void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(virtualRotList);
									int parentIndex3 = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks7 + num87 * (uint)sizeof(MeshData.VertexWeight)))->parentIndex;
									global::UnityEngine.Vector3 localPos3 = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks7 + num87 * (uint)sizeof(MeshData.VertexWeight)))->localPos;
									weight3 = ((MeshData.VertexWeight*)((byte*)unsafeBufferPointerWithoutChecks7 + num87 * (uint)sizeof(MeshData.VertexWeight)))->weight;
									x17 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + ((parentIndex3 + num16) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
									x18 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (parentIndex3 + num16) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
									y17 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (parentIndex3 + num16) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
									z17 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (parentIndex3 + num16) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
									y18 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + ((parentIndex3 + num16) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
									z18 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + ((parentIndex3 + num16) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
									w5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + ((parentIndex3 + num16) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
									float10 = localPos3;
									x19 = scaleDirection.x;
									y19 = scaleDirection.y;
									z19 = scaleDirection.z;
									if (num88 == 1L)
									{
										break;
									}
									int num92 = num87 + 1;
									long num93 = num88 + -1L;
									float num94 = num89 + (x18 + (float10.x * x19 * scaleRatio + (y18 * (float10.z * z19 * scaleRatio) - z18 * (float10.y * y19 * scaleRatio) + (y18 * (float10.z * z19 * scaleRatio) - z18 * (float10.y * y19 * scaleRatio))) * w5 + (y18 * (x17 * (float10.y * y19 * scaleRatio) - y18 * (float10.x * x19 * scaleRatio) + (x17 * (float10.y * y19 * scaleRatio) - y18 * (float10.x * x19 * scaleRatio))) - z18 * (z18 * (float10.x * x19 * scaleRatio) - x17 * (float10.z * z19 * scaleRatio) + (z18 * (float10.x * x19 * scaleRatio) - x17 * (float10.z * z19 * scaleRatio)))))) * weight3;
									float num95 = num90 + weight3 * (z17 + (float10.z * z19 * scaleRatio + w5 * (x17 * (float10.y * y19 * scaleRatio) - y18 * (float10.x * x19 * scaleRatio) + (x17 * (float10.y * y19 * scaleRatio) - y18 * (float10.x * x19 * scaleRatio))) + (x17 * (z18 * (float10.x * x19 * scaleRatio) - x17 * (float10.z * z19 * scaleRatio) + (z18 * (float10.x * x19 * scaleRatio) - x17 * (float10.z * z19 * scaleRatio))) - y18 * (y18 * (float10.z * z19 * scaleRatio) - z18 * (float10.y * y19 * scaleRatio) + (y18 * (float10.z * z19 * scaleRatio) - z18 * (float10.y * y19 * scaleRatio))))));
									num91 += (y17 + (float10.y * y19 * scaleRatio + (z18 * (float10.x * x19 * scaleRatio) - x17 * (float10.z * z19 * scaleRatio) + (z18 * (float10.x * x19 * scaleRatio) - x17 * (float10.z * z19 * scaleRatio))) * w5 + (z18 * (y18 * (float10.z * z19 * scaleRatio) - z18 * (float10.y * y19 * scaleRatio) + (y18 * (float10.z * z19 * scaleRatio) - z18 * (float10.y * y19 * scaleRatio))) - x17 * (x17 * (float10.y * y19 * scaleRatio) - y18 * (float10.x * x19 * scaleRatio) + (x17 * (float10.y * y19 * scaleRatio) - y18 * (float10.x * x19 * scaleRatio)))))) * weight3;
									num90 = num95;
									num89 = num94;
									num88 = num93;
									num87 = num92;
								}
								float num96 = num89 + (x18 + (float10.x * x19 * scaleRatio + (y18 * (float10.z * z19 * scaleRatio) - z18 * (float10.y * y19 * scaleRatio) + (y18 * (float10.z * z19 * scaleRatio) - z18 * (float10.y * y19 * scaleRatio))) * w5 + (y18 * (x17 * (float10.y * y19 * scaleRatio) - y18 * (float10.x * x19 * scaleRatio) + (x17 * (float10.y * y19 * scaleRatio) - y18 * (float10.x * x19 * scaleRatio))) - z18 * (z18 * (float10.x * x19 * scaleRatio) - x17 * (float10.z * z19 * scaleRatio) + (z18 * (float10.x * x19 * scaleRatio) - x17 * (float10.z * z19 * scaleRatio)))))) * weight3;
								float num97 = num90 + weight3 * (z17 + (float10.z * z19 * scaleRatio + w5 * (x17 * (float10.y * y19 * scaleRatio) - y18 * (float10.x * x19 * scaleRatio) + (x17 * (float10.y * y19 * scaleRatio) - y18 * (float10.x * x19 * scaleRatio))) + (x17 * (z18 * (float10.x * x19 * scaleRatio) - x17 * (float10.z * z19 * scaleRatio) + (z18 * (float10.x * x19 * scaleRatio) - x17 * (float10.z * z19 * scaleRatio))) - y18 * (y18 * (float10.z * z19 * scaleRatio) - z18 * (float10.y * y19 * scaleRatio) + (y18 * (float10.z * z19 * scaleRatio) - z18 * (float10.y * y19 * scaleRatio))))));
								num98 = num91 + (y17 + (float10.y * y19 * scaleRatio + (z18 * (float10.x * x19 * scaleRatio) - x17 * (float10.z * z19 * scaleRatio) + (z18 * (float10.x * x19 * scaleRatio) - x17 * (float10.z * z19 * scaleRatio))) * w5 + (z18 * (y18 * (float10.z * z19 * scaleRatio) - z18 * (float10.y * y19 * scaleRatio) + (y18 * (float10.z * z19 * scaleRatio) - z18 * (float10.y * y19 * scaleRatio))) - x17 * (x17 * (float10.y * y19 * scaleRatio) - y18 * (float10.x * x19 * scaleRatio) + (x17 * (float10.y * y19 * scaleRatio) - y18 * (float10.x * x19 * scaleRatio)))))) * weight3;
								num99 = num97;
								num100 = num96;
							}
							else
							{
								num100 = 0f;
								num99 = 0f;
								num98 = 0f;
							}
							float x20 = tpos.x;
							float y20 = tpos.y;
							float x21 = itrot.value.x;
							float y21 = itrot.value.y;
							float z20 = itrot.value.z;
							float z21 = tpos.z;
							float w6 = itrot.value.w;
							float x22 = tscl.x;
							float y22 = tscl.y;
							float z22 = tscl.z;
							num58 = (num100 - x20 + (y21 * (num99 - z21) - z20 * (num98 - y20) + (y21 * (num99 - z21) - z20 * (num98 - y20))) * w6 + (y21 * (x21 * (num98 - y20) - y21 * (num100 - x20) + (x21 * (num98 - y20) - y21 * (num100 - x20))) - z20 * (z20 * (num100 - x20) - x21 * (num99 - z21) + (z20 * (num100 - x20) - x21 * (num99 - z21))))) / x22;
							num59 = (num98 - y20 + (z20 * (num100 - x20) - x21 * (num99 - z21) + (z20 * (num100 - x20) - x21 * (num99 - z21))) * w6 + (z20 * (y21 * (num99 - z21) - z20 * (num98 - y20) + (y21 * (num99 - z21) - z20 * (num98 - y20))) - x21 * (x21 * (num98 - y20) - y21 * (num100 - x20) + (x21 * (num98 - y20) - y21 * (num100 - x20))))) / y22;
							num60 = (num99 - z21 + w6 * (x21 * (num98 - y20) - y21 * (num100 - x20) + (x21 * (num98 - y20) - y21 * (num100 - x20))) + (x21 * (z20 * (num100 - x20) - x21 * (num99 - z21) + (z20 * (num100 - x20) - x21 * (num99 - z21))) - y21 * (y21 * (num99 - z21) - z20 * (num98 - y20) + (y21 * (num99 - z21) - z20 * (num98 - y20))))) / z22;
						}
						num4++;
						num5 += num58;
						num6 += num59;
						num7 += num60;
					}
				}
				if (num + 1 == 4)
				{
					break;
				}
				num++;
				num2 = (int)(num3 & 0x7FFFFFFFL) << 1;
				num3 = (num3 & 0x7FFFFFFFL) << 1;
			}
			if (num4 >= 1)
			{
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderPosList) + vindex * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num5 / (float)num4,
					y = num6 / (float)num4,
					z = num7 / (float)num4
				};
				if (calcTangent)
				{
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderNormalList) + vindex * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = num8 / (float)num4,
						y = num9 / (float)num4,
						z = num10 / (float)num4
					};
					*(global::Unity.Mathematics.float4*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderTangentList) + (vindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float4)) = new global::Unity.Mathematics.float4
					{
						x = num11 / (float)num4,
						y = num12 / (float)num4,
						z = num13 / (float)num4,
						w = -1f
					};
				}
				else if (calcNormal)
				{
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(renderNormalList) + vindex * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = num8 / (float)num4,
						y = num9 / (float)num4,
						z = num10 / (float)num4
					};
				}
			}
		}
	}
}
