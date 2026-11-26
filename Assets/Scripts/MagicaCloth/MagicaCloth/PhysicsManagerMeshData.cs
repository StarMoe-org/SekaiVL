using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace MagicaCloth
{
	public class PhysicsManagerMeshData : PhysicsManagerAccess
	{
		public struct SharedVirtualMeshInfo
		{
			public int uid;

			public int useCount;

			public int sharedChildMeshStartIndex;

			public int sharedChildMeshCount;

			public ChunkData vertexChunk;

			public ChunkData weightChunk;

			public ChunkData triangleChunk;

			public ChunkData vertexToTriangleChunk;
		}

		public struct VirtualMeshInfo
		{
			public uint flag;

			public int sharedVirtualMeshIndex;

			public int meshUseCount;

			public int vertexUseCount;

			public ChunkData vertexChunk;

			public ChunkData boneChunk;

			public ChunkData triangleChunk;

			public int transformIndex;

			[MethodImpl((MethodImplOptions)256)]
			public bool IsFlag(uint flag)
			{
				return (this.flag & flag) != 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void SetFlag(uint flag, bool sw)
			{
				uint num = this.flag;
				this.flag = ((!sw) ? (num & ~flag) : (num | flag));
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsActive()
			{
				return (flag & 1) != 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsUse()
			{
				if ((byte)(sbyte)((byte)flag & (byte)1) != (byte)0)
				{
					if (meshUseCount < 1)
					{
						return false;
					}
					return vertexUseCount > 0;
				}
				return false;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsPause()
			{
				return (byte)(sbyte)((byte)(sbyte)((uint)(byte)flag >> (5 & 7)) & (byte)1) != (byte)0;
			}
		}

		public struct SharedChildMeshInfo
		{
			public long cuid;

			public int sharedVirtualMeshIndex;

			public int virtualMeshIndex;

			public int meshUseCount;

			public ChunkData vertexChunk;

			public ChunkData weightChunk;
		}

		public struct SharedRenderMeshInfo
		{
			public int uid;

			public int useCount;

			public uint flag;

			public ChunkData vertexChunk;

			public ChunkData bonePerVertexChunk;

			public ChunkData boneWeightsChunk;

			public int rendererBoneIndex;

			[MethodImpl((MethodImplOptions)256)]
			public bool IsFlag(uint flag)
			{
				return (this.flag & flag) != 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void SetFlag(uint flag, bool sw)
			{
				uint num = this.flag;
				this.flag = ((!sw) ? (num & ~flag) : (num | flag));
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsSkinning()
			{
				return (byte)(sbyte)((byte)(sbyte)((uint)(byte)flag >> (2 & 7)) & (byte)1) != (byte)0;
			}
		}

		public struct RenderMeshInfo
		{
			public uint flag;

			public int renderSharedMeshIndex;

			public int sharedRenderMeshVertexStartIndex;

			public int meshUseCount;

			public global::Unity.Mathematics.int4 childMeshVertexStartIndex;

			public global::Unity.Mathematics.int4 childMeshWeightStartIndex;

			public global::Unity.Mathematics.int4 virtualMeshVertexStartIndex;

			public global::Unity.Mathematics.int4 sharedVirtualMeshVertexStartIndex;

			public global::Unity.Mathematics.int4 linkMeshCount;

			public ChunkData vertexChunk;

			public ChunkData boneWeightsChunk;

			public int transformIndex;

			public float baseScale;

			[MethodImpl((MethodImplOptions)256)]
			public bool IsFlag(uint flag)
			{
				return (this.flag & flag) != 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void SetFlag(uint flag, bool sw)
			{
				uint num = this.flag;
				this.flag = ((!sw) ? (num & ~flag) : (num | flag));
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsActive()
			{
				return (flag & 1) != 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsUse()
			{
				if ((byte)(sbyte)((byte)flag & (byte)1) == (byte)0)
				{
					return false;
				}
				return meshUseCount > 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsLinkMesh(int index)
			{
				return ((flag >> index >> 28) & 1) != 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsPause()
			{
				return (byte)(sbyte)((byte)(sbyte)((uint)(byte)flag >> (5 & 7)) & (byte)1) != (byte)0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsSkinning()
			{
				return (byte)(sbyte)((byte)(sbyte)((uint)(byte)flag >> (2 & 7)) & (byte)1) != (byte)0;
			}

			public bool AddLinkMesh(int renderMeshIndex, int childMeshVertexStart, int childMeshWeightStart, int virtualMeshVertexStart, int sharedVirtualMeshVertexStart)
			{
				int num = 0;
				int value;
				int num2;
				while (true)
				{
					if (((int)flag & (268435456 << num)) != 0 && childMeshVertexStartIndex[num] == childMeshVertexStart && virtualMeshVertexStartIndex[num] == virtualMeshVertexStart)
					{
						value = linkMeshCount[num] + 1;
						num2 = 268435456 << num;
						linkMeshCount[num] = value;
						flag |= (uint)num2;
						return true;
					}
					if (num + 1 == 4)
					{
						break;
					}
					num++;
				}
				uint num3 = flag;
				num = 0;
				while (((int)num3 & (268435456 << num)) != 0)
				{
					if (num + 1 != 4)
					{
						num++;
						continue;
					}
					return false;
				}
				childMeshVertexStartIndex[num] = childMeshVertexStart;
				childMeshWeightStartIndex[num] = childMeshWeightStart;
				virtualMeshVertexStartIndex[num] = virtualMeshVertexStart;
				sharedVirtualMeshVertexStartIndex[num] = sharedVirtualMeshVertexStart;
				value = 1;
				num2 = 268435456 << num;
				linkMeshCount[num] = value;
				flag |= (uint)num2;
				return true;
			}

			public bool RemoveLinkMesh(int renderMeshIndex, int childMeshVertexStart, int childMeshWeightStart, int virtualMeshVertexStart, int sharedVirtualMeshVertexStart)
			{
				int num = 0;
				while (true)
				{
					if (((int)flag & (268435456 << num)) != 0 && childMeshVertexStartIndex[num] == childMeshVertexStart && virtualMeshVertexStartIndex[num] == virtualMeshVertexStart)
					{
						int num2 = linkMeshCount[num];
						linkMeshCount[num] = num2 + -1;
						if (linkMeshCount[num] == 0)
						{
							childMeshVertexStartIndex[num] = 0;
							childMeshWeightStartIndex[num] = 0;
							virtualMeshVertexStartIndex[num] = 0;
							sharedVirtualMeshVertexStartIndex[num] = 0;
							flag &= (uint)(~(268435456 << num));
						}
						return true;
					}
					if (num + 1 == 4)
					{
						break;
					}
					num++;
				}
				return false;
			}
		}

		public class RenderMeshState
		{
			public uint flag;

			public int RenderSharedMeshIndex;

			public int RenderSharedMeshId;

			public int VertexChunkStart;

			public int VertexChunkLength;

			public int BoneWeightChunkStart;

			public int BoneWeightChunkLength;

			public bool IsFlag(uint flag)
			{
				return (this.flag & flag) != 0;
			}

			public void SetFlag(uint flag, bool sw)
			{
				uint num = this.flag;
				this.flag = ((!sw) ? (num & ~flag) : (num | flag));
			}
		}

		public const uint MeshFlag_Active = 1u;

		public const uint MeshFlag_Skinning = 4u;

		public const uint Meshflag_CalcNormal = 8u;

		public const uint Meshflag_CalcTangent = 16u;

		public const uint Meshflag_Pause = 32u;

		public const uint MeshFlag_ExistNormals = 65536u;

		public const uint MeshFlag_ExistTangents = 131072u;

		public const uint MeshFlag_ExistWeights = 262144u;

		public const uint MeshFlag_UpdateUseVertexFront = 16777216u;

		public const uint MeshFlag_UpdateUseVertexBack = 33554432u;

		public const uint MeshFlag_MeshLink = 268435456u;

		public FixedNativeList<SharedVirtualMeshInfo> sharedVirtualMeshInfoList;

		public global::System.Collections.Generic.Dictionary<int, int> sharedVirtualMeshIdToIndexDict = new global::System.Collections.Generic.Dictionary<int, int>();

		public FixedChunkNativeArray<global::Unity.Mathematics.float2> sharedVirtualUvList;

		public FixedChunkNativeArray<uint> sharedVirtualVertexInfoList;

		public FixedChunkNativeArray<MeshData.VertexWeight> sharedVirtualWeightList;

		public FixedChunkNativeArray<int> sharedVirtualTriangleList;

		public FixedChunkNativeArray<uint> sharedVirtualVertexToTriangleInfoList;

		public FixedChunkNativeArray<int> sharedVirtualVertexToTriangleIndexList;

		public const byte VirtualVertexFlag_Use = 1;

		public FixedNativeList<VirtualMeshInfo> virtualMeshInfoList;

		public FixedChunkNativeArray<short> virtualVertexMeshIndexList;

		public FixedChunkNativeArray<byte> virtualVertexUseList;

		public FixedChunkNativeArray<byte> virtualVertexFixList;

		public FixedChunkNativeArray<byte> virtualVertexFlagList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualPosList;

		public FixedChunkNativeArray<global::Unity.Mathematics.quaternion> virtualRotList;

		public FixedChunkNativeArray<int> virtualTransformIndexList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualTriangleNormalList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> virtualTriangleTangentList;

		public FixedChunkNativeArray<ushort> virtualTriangleMeshIndexList;

		public FixedNativeList<SharedChildMeshInfo> sharedChildMeshInfoList;

		public global::System.Collections.Generic.Dictionary<long, int> sharedChildMeshIdToSharedVirtualMeshIndexDict = new global::System.Collections.Generic.Dictionary<long, int>();

		public FixedChunkNativeArray<uint> sharedChildVertexInfoList;

		public FixedChunkNativeArray<MeshData.VertexWeight> sharedChildWeightList;

		public FixedNativeList<SharedRenderMeshInfo> sharedRenderMeshInfoList;

		public global::System.Collections.Generic.Dictionary<int, int> sharedRenderMeshIdToIndexDict = new global::System.Collections.Generic.Dictionary<int, int>();

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> sharedRenderVertices;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> sharedRenderNormals;

		public FixedChunkNativeArray<global::Unity.Mathematics.float4> sharedRenderTangents;

		public FixedChunkNativeArray<byte> sharedBonesPerVertexList;

		public FixedChunkNativeArray<int> sharedBonesPerVertexStartList;

		public FixedChunkNativeArray<global::UnityEngine.BoneWeight1> sharedBoneWeightList;

		public const uint RenderVertexFlag_Use = 65536u;

		public const int MaxRenderMeshLinkCount = 4;

		public FixedNativeList<RenderMeshInfo> renderMeshInfoList;

		public const uint RenderStateFlag_Use = 1u;

		public const uint RenderStateFlag_ExistNormal = 2u;

		public const uint RenderStateFlag_ExistTangent = 4u;

		public const uint RenderStateFlag_DelayedCalculated = 256u;

		public global::System.Collections.Generic.Dictionary<int, global::MagicaCloth.PhysicsManagerMeshData.RenderMeshState> renderMeshStateDict = new global::System.Collections.Generic.Dictionary<int, global::MagicaCloth.PhysicsManagerMeshData.RenderMeshState>();

		public FixedChunkNativeArray<uint> renderVertexFlagList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> renderPosList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float3> renderNormalList;

		public FixedChunkNativeArray<global::Unity.Mathematics.float4> renderTangentList;

		public FixedChunkNativeArray<global::UnityEngine.BoneWeight1> renderBoneWeightList;

		private global::System.Collections.Generic.HashSet<global::MagicaCloth.BaseMeshDeformer> renderMeshSet = new global::System.Collections.Generic.HashSet<global::MagicaCloth.BaseMeshDeformer>();

		private global::System.Collections.Generic.List<global::MagicaCloth.RenderMeshDeformer> normalWriteList = new global::System.Collections.Generic.List<global::MagicaCloth.RenderMeshDeformer>();

		public int SharedVirtualMeshCount => sharedVirtualMeshInfoList.Count;

		public int VirtualMeshCount => virtualMeshInfoList.Count;

		public int VirtualMeshVertexCount
		{
			get
			{
				FixedNativeList<VirtualMeshInfo> fixedNativeList = virtualMeshInfoList;
				int num = 0;
				int num2 = 0;
				while (num < fixedNativeList.Length)
				{
					VirtualMeshInfo virtualMeshInfo = fixedNativeList[num];
					fixedNativeList = virtualMeshInfoList;
					if (fixedNativeList == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num3 = num + 1;
					num2 = virtualMeshInfo.vertexChunk.dataLength + num2;
					num = num3;
				}
				return num2;
			}
		}

		public int VirtualMeshTriangleCount
		{
			get
			{
				FixedNativeList<VirtualMeshInfo> fixedNativeList = virtualMeshInfoList;
				int num = 0;
				int num2 = 0;
				while (num < fixedNativeList.Length)
				{
					VirtualMeshInfo virtualMeshInfo = fixedNativeList[num];
					fixedNativeList = virtualMeshInfoList;
					if (fixedNativeList == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num3 = num + 1;
					num2 = virtualMeshInfo.triangleChunk.dataLength + num2;
					num = num3;
				}
				return num2;
			}
		}

		public int VirtualMeshVertexUseCount
		{
			get
			{
				FixedNativeList<VirtualMeshInfo> fixedNativeList = virtualMeshInfoList;
				int num = 0;
				int num2 = 0;
				while (num < fixedNativeList.Length)
				{
					if ((byte)(fixedNativeList[num].flag & 1) != 0)
					{
						num2 = virtualMeshInfoList[num].vertexChunk.dataLength + num2;
					}
					fixedNativeList = virtualMeshInfoList;
					num++;
				}
				return num2;
			}
		}

		public int VirtualMeshUseCount
		{
			get
			{
				FixedNativeList<VirtualMeshInfo> fixedNativeList = virtualMeshInfoList;
				int num = 0;
				int num2 = 0;
				while (num < fixedNativeList.Length)
				{
					VirtualMeshInfo virtualMeshInfo = fixedNativeList[num];
					fixedNativeList = virtualMeshInfoList;
					if (fixedNativeList == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num3 = num + 1;
					num2 += (((byte)(virtualMeshInfo.flag & 1) != 0 && virtualMeshInfo.meshUseCount > 0 && virtualMeshInfo.vertexUseCount > 0) ? 1 : 0) & 1;
					num = num3;
				}
				return num2;
			}
		}

		public int VirtualMeshPauseCount
		{
			get
			{
				FixedNativeList<VirtualMeshInfo> fixedNativeList = virtualMeshInfoList;
				int num = 0;
				int num2 = 0;
				while (num < fixedNativeList.Length)
				{
					VirtualMeshInfo virtualMeshInfo = fixedNativeList[num];
					if ((byte)(virtualMeshInfo.flag & 1) != 0 && virtualMeshInfo.meshUseCount >= 1 && virtualMeshInfo.vertexUseCount >= 1)
					{
						num2 = (int)((virtualMeshInfoList[num].flag >> 5) & 1) + num2;
					}
					fixedNativeList = virtualMeshInfoList;
					num++;
				}
				return num2;
			}
		}

		public int SharedRenderMeshCount => sharedRenderMeshInfoList.Count;

		public int SharedChildMeshCount => sharedChildMeshInfoList.Count;

		public int RenderMeshCount => renderMeshInfoList.Count;

		public int RenderMeshVertexCount
		{
			get
			{
				FixedNativeList<RenderMeshInfo> fixedNativeList = renderMeshInfoList;
				int num = 0;
				int num2 = 0;
				while (num < fixedNativeList.Length)
				{
					RenderMeshInfo renderMeshInfo = fixedNativeList[num];
					fixedNativeList = renderMeshInfoList;
					if (fixedNativeList == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num3 = num + 1;
					num2 = renderMeshInfo.vertexChunk.dataLength + num2;
					num = num3;
				}
				return num2;
			}
		}

		public int RenderMeshUseCount
		{
			get
			{
				global::System.Collections.Generic.Dictionary<int, global::MagicaCloth.PhysicsManagerMeshData.RenderMeshState>.ValueCollection.Enumerator enumerator = renderMeshStateDict.Values.GetEnumerator();
				int num = 0;
				try
				{
					while (enumerator.MoveNext())
					{
						num += (int)(enumerator.Current.flag & 1);
					}
					return num;
				}
				finally
				{
					enumerator.Dispose();
				}
			}
		}

		public int RenderMeshVertexUseCount
		{
			get
			{
				FixedNativeList<RenderMeshInfo> fixedNativeList = renderMeshInfoList;
				int num = 0;
				int num2 = 0;
				while (num < fixedNativeList.Length)
				{
					if ((byte)(fixedNativeList[num].flag & 1) != 0)
					{
						num2 = renderMeshInfoList[num].vertexChunk.dataLength + num2;
					}
					fixedNativeList = renderMeshInfoList;
					num++;
				}
				return num2;
			}
		}

		public int RenderMeshPauseCount
		{
			get
			{
				FixedNativeList<RenderMeshInfo> fixedNativeList = renderMeshInfoList;
				int num = 0;
				int num2 = 0;
				while (num < fixedNativeList.Length)
				{
					RenderMeshInfo renderMeshInfo = fixedNativeList[num];
					if ((byte)(renderMeshInfo.flag & 1) != 0 && renderMeshInfo.meshUseCount >= 1)
					{
						num2 = (int)((renderMeshInfoList[num].flag >> 5) & 1) + num2;
					}
					fixedNativeList = renderMeshInfoList;
					num++;
				}
				return num2;
			}
		}

		public override void Create()
		{
			sharedVirtualMeshInfoList = new FixedNativeList<SharedVirtualMeshInfo>();
			sharedVirtualVertexInfoList = new FixedChunkNativeArray<uint>();
			sharedVirtualWeightList = new FixedChunkNativeArray<MeshData.VertexWeight>();
			sharedVirtualUvList = new FixedChunkNativeArray<global::Unity.Mathematics.float2>();
			sharedVirtualTriangleList = new FixedChunkNativeArray<int>();
			sharedVirtualVertexToTriangleInfoList = new FixedChunkNativeArray<uint>();
			sharedVirtualVertexToTriangleIndexList = new FixedChunkNativeArray<int>();
			virtualMeshInfoList = new FixedNativeList<VirtualMeshInfo>();
			virtualVertexMeshIndexList = new FixedChunkNativeArray<short>();
			virtualVertexUseList = new FixedChunkNativeArray<byte>();
			virtualVertexFixList = new FixedChunkNativeArray<byte>();
			virtualVertexFlagList = new FixedChunkNativeArray<byte>();
			virtualPosList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			virtualRotList = new FixedChunkNativeArray<global::Unity.Mathematics.quaternion>();
			virtualTransformIndexList = new FixedChunkNativeArray<int>();
			virtualTriangleNormalList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			virtualTriangleTangentList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			virtualTriangleMeshIndexList = new FixedChunkNativeArray<ushort>();
			sharedChildMeshInfoList = new FixedNativeList<SharedChildMeshInfo>();
			sharedChildVertexInfoList = new FixedChunkNativeArray<uint>();
			sharedChildWeightList = new FixedChunkNativeArray<MeshData.VertexWeight>();
			sharedRenderMeshInfoList = new FixedNativeList<SharedRenderMeshInfo>();
			sharedRenderVertices = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			sharedRenderNormals = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			sharedRenderTangents = new FixedChunkNativeArray<global::Unity.Mathematics.float4>();
			sharedBonesPerVertexList = new FixedChunkNativeArray<byte>();
			sharedBonesPerVertexStartList = new FixedChunkNativeArray<int>();
			sharedBoneWeightList = new FixedChunkNativeArray<global::UnityEngine.BoneWeight1>();
			renderMeshInfoList = new FixedNativeList<RenderMeshInfo>();
			renderVertexFlagList = new FixedChunkNativeArray<uint>();
			renderPosList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			renderNormalList = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			renderTangentList = new FixedChunkNativeArray<global::Unity.Mathematics.float4>();
			renderBoneWeightList = new FixedChunkNativeArray<global::UnityEngine.BoneWeight1>();
		}

		public override void Dispose()
		{
			FixedNativeList<SharedVirtualMeshInfo> fixedNativeList = sharedVirtualMeshInfoList;
			if (fixedNativeList != null)
			{
				fixedNativeList.Dispose();
				sharedVirtualVertexInfoList.Dispose();
				sharedVirtualWeightList.Dispose();
				sharedVirtualUvList.Dispose();
				sharedVirtualTriangleList.Dispose();
				sharedVirtualVertexToTriangleInfoList.Dispose();
				sharedVirtualVertexToTriangleIndexList.Dispose();
				virtualMeshInfoList.Dispose();
				virtualVertexMeshIndexList.Dispose();
				virtualVertexUseList.Dispose();
				virtualVertexFixList.Dispose();
				virtualVertexFlagList.Dispose();
				virtualPosList.Dispose();
				virtualRotList.Dispose();
				virtualTransformIndexList.Dispose();
				virtualTriangleNormalList.Dispose();
				virtualTriangleTangentList.Dispose();
				virtualTriangleMeshIndexList.Dispose();
				sharedChildMeshInfoList.Dispose();
				sharedChildVertexInfoList.Dispose();
				sharedChildWeightList.Dispose();
				sharedRenderMeshInfoList.Dispose();
				sharedRenderVertices.Dispose();
				sharedRenderNormals.Dispose();
				sharedRenderTangents.Dispose();
				sharedBonesPerVertexList.Dispose();
				sharedBonesPerVertexStartList.Dispose();
				sharedBoneWeightList.Dispose();
				renderMeshInfoList.Dispose();
				renderVertexFlagList.Dispose();
				renderPosList.Dispose();
				renderNormalList.Dispose();
				renderTangentList.Dispose();
				renderBoneWeightList.Dispose();
			}
		}

		public void AddMesh(BaseMeshDeformer bmesh)
		{
			if (bmesh != null && bmesh is RenderMeshDeformer)
			{
				renderMeshSet.Add(bmesh as RenderMeshDeformer);
			}
		}

		public void RemoveMesh(BaseMeshDeformer bmesh)
		{
			if (renderMeshSet.Contains(bmesh))
			{
				renderMeshSet.Remove(bmesh);
			}
		}

		public int AddVirtualMesh(int uid, int vertexCount, int weightCount, int boneCount, int triangleCount, int vertexToTriangleIndexCount, global::UnityEngine.Transform transform)
		{
			int num;
			if (uid != 0)
			{
				if (sharedVirtualMeshIdToIndexDict.ContainsKey(uid))
				{
					num = sharedVirtualMeshIdToIndexDict[uid];
					SharedVirtualMeshInfo sharedVirtualMeshInfo = sharedVirtualMeshInfoList[num];
					sharedVirtualMeshInfoList[num] = new SharedVirtualMeshInfo
					{
						uid = sharedVirtualMeshInfo.uid,
						useCount = sharedVirtualMeshInfo.useCount + 1,
						sharedChildMeshStartIndex = sharedVirtualMeshInfo.sharedChildMeshStartIndex,
						sharedChildMeshCount = sharedVirtualMeshInfo.sharedChildMeshCount,
						vertexChunk = sharedVirtualMeshInfo.vertexChunk,
						weightChunk = sharedVirtualMeshInfo.weightChunk,
						triangleChunk = sharedVirtualMeshInfo.triangleChunk,
						vertexToTriangleChunk = sharedVirtualMeshInfo.vertexToTriangleChunk
					};
				}
				else
				{
					ChunkData vertexChunk = sharedVirtualVertexInfoList.AddChunk(vertexCount);
					ChunkData chunkData = sharedVirtualUvList.AddChunk(vertexCount);
					ChunkData chunkData2 = sharedVirtualVertexToTriangleInfoList.AddChunk(vertexCount);
					ChunkData weightChunk = sharedVirtualWeightList.AddChunk(weightCount);
					int useLength;
					int dataLength2;
					int startIndex2;
					int chunkNo2;
					if (triangleCount >= 1)
					{
						ChunkData chunkData3 = sharedVirtualTriangleList.AddChunk(triangleCount + ((triangleCount & 0x7FFFFFFF) << 1));
						int chunkNo = chunkData3.chunkNo;
						int startIndex = chunkData3.startIndex;
						int dataLength = chunkData3.dataLength;
						useLength = chunkData3.useLength;
						dataLength2 = dataLength;
						startIndex2 = startIndex;
						chunkNo2 = chunkNo;
					}
					else
					{
						chunkNo2 = 0;
						startIndex2 = 0;
						dataLength2 = 0;
						useLength = 0;
					}
					int useLength2;
					int dataLength4;
					int startIndex4;
					int chunkNo4;
					if (vertexToTriangleIndexCount >= 1)
					{
						ChunkData chunkData4 = sharedVirtualVertexToTriangleIndexList.AddChunk(vertexToTriangleIndexCount);
						int chunkNo3 = chunkData4.chunkNo;
						int startIndex3 = chunkData4.startIndex;
						int dataLength3 = chunkData4.dataLength;
						useLength2 = chunkData4.useLength;
						dataLength4 = dataLength3;
						startIndex4 = startIndex3;
						chunkNo4 = chunkNo3;
					}
					else
					{
						chunkNo4 = 0;
						startIndex4 = 0;
						dataLength4 = 0;
						useLength2 = 0;
					}
					FixedNativeList<SharedVirtualMeshInfo> fixedNativeList = sharedVirtualMeshInfoList;
					if (fixedNativeList == null)
					{
						throw new global::System.NullReferenceException();
					}
					num = fixedNativeList.Add(new SharedVirtualMeshInfo
					{
						uid = uid,
						useCount = 1,
						vertexChunk = vertexChunk,
						weightChunk = weightChunk,
						triangleChunk = 
						{
							chunkNo = chunkNo2,
							startIndex = startIndex2,
							dataLength = dataLength2,
							useLength = useLength
						},
						vertexToTriangleChunk = 
						{
							chunkNo = chunkNo4,
							startIndex = startIndex4,
							dataLength = dataLength4,
							useLength = useLength2
						}
					});
					sharedVirtualMeshIdToIndexDict.Add(uid, num);
				}
			}
			else
			{
				num = -1;
			}
			ChunkData chunkData5 = virtualVertexUseList.AddChunk(vertexCount);
			ChunkData chunkData6 = virtualVertexMeshIndexList.AddChunk(vertexCount);
			ChunkData chunkData7 = virtualVertexFixList.AddChunk(vertexCount);
			ChunkData chunkData8 = virtualVertexFlagList.AddChunk(vertexCount);
			ChunkData chunkData9 = virtualPosList.AddChunk(vertexCount);
			ChunkData chunkData10 = virtualRotList.AddChunk(vertexCount);
			int useLength3;
			int dataLength6;
			int startIndex6;
			int chunkNo6;
			if (triangleCount >= 1)
			{
				ChunkData chunkData11 = virtualTriangleNormalList.AddChunk(triangleCount);
				ChunkData chunkData12 = virtualTriangleTangentList.AddChunk(triangleCount);
				ChunkData chunkData13 = virtualTriangleMeshIndexList.AddChunk(triangleCount);
				int chunkNo5 = chunkData11.chunkNo;
				int startIndex5 = chunkData11.startIndex;
				int dataLength5 = chunkData11.dataLength;
				useLength3 = chunkData11.useLength;
				dataLength6 = dataLength5;
				startIndex6 = startIndex5;
				chunkNo6 = chunkNo5;
			}
			else
			{
				chunkNo6 = 0;
				startIndex6 = 0;
				dataLength6 = 0;
				useLength3 = 0;
			}
			int transformIndex = manager.Bone.AddBone(transform);
			int num2 = virtualMeshInfoList.Add(new VirtualMeshInfo
			{
				sharedVirtualMeshIndex = num,
				vertexChunk = chunkData5,
				triangleChunk = 
				{
					chunkNo = chunkNo6,
					startIndex = startIndex6,
					dataLength = dataLength6,
					useLength = useLength3
				},
				transformIndex = transformIndex
			});
			virtualVertexMeshIndexList.Fill(chunkData5, (short)((ushort)(num2 & 0xFFFF) + (ushort)1));
			if (triangleCount >= 1)
			{
				virtualTriangleMeshIndexList.Fill(new ChunkData
				{
					chunkNo = chunkNo6,
					startIndex = startIndex6,
					dataLength = dataLength6,
					useLength = useLength3
				}, (ushort)((ushort)(num2 & 0xFFFF) + (ushort)1));
			}
			return num2;
		}

		public bool IsEmptySharedVirtualMesh(int uid)
		{
			return !sharedVirtualMeshIdToIndexDict.ContainsKey(uid);
		}

		public void SetSharedVirtualMeshData(int virtualMeshIndex, uint[] sharedVertexInfoList, MeshData.VertexWeight[] sharedWeightList, global::UnityEngine.Vector2[] sharedUv, int[] sharedTriangles, uint[] vertexToTriangleInfoList, int[] vertexToTriangleIndexList)
		{
			VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
			SharedVirtualMeshInfo sharedVirtualMeshInfo = sharedVirtualMeshInfoList[virtualMeshInfo.sharedVirtualMeshIndex];
			if (sharedVirtualMeshInfo.useCount == 1)
			{
				sharedVirtualVertexInfoList.ToJobArray().CopyFromFast(sharedVirtualMeshInfo.vertexChunk.startIndex, sharedVertexInfoList);
				sharedVirtualWeightList.ToJobArray().CopyFromFast(sharedVirtualMeshInfo.weightChunk.startIndex, sharedWeightList);
				if (sharedUv != null && sharedUv.Length != 0)
				{
					sharedVirtualUvList.ToJobArray().CopyFromFast(sharedVirtualMeshInfo.vertexChunk.startIndex, sharedUv);
				}
				if (vertexToTriangleInfoList != null && vertexToTriangleInfoList.Length != 0)
				{
					sharedVirtualVertexToTriangleInfoList.ToJobArray().CopyFromFast(sharedVirtualMeshInfo.vertexChunk.startIndex, vertexToTriangleInfoList);
				}
				if (vertexToTriangleIndexList != null && vertexToTriangleIndexList.Length != 0)
				{
					sharedVirtualVertexToTriangleIndexList.ToJobArray().CopyFromFast(sharedVirtualMeshInfo.vertexToTriangleChunk.startIndex, vertexToTriangleIndexList);
				}
				if (sharedTriangles != null && sharedTriangles.Length != 0)
				{
					sharedVirtualTriangleList.ToJobArray().CopyFromFast(sharedVirtualMeshInfo.triangleChunk.startIndex, sharedTriangles);
				}
			}
		}

		public void RemoveVirtualMesh(int virtualMeshIndex)
		{
			if ((uint)virtualMeshIndex >> 31 << 31 != 0 || !virtualMeshInfoList.Exists(virtualMeshIndex))
			{
				return;
			}
			VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
			if ((uint)virtualMeshInfo.sharedVirtualMeshIndex >> 31 << 31 == 0)
			{
				SharedVirtualMeshInfo sharedVirtualMeshInfo = sharedVirtualMeshInfoList[virtualMeshInfo.sharedVirtualMeshIndex];
				if (sharedVirtualMeshInfo.useCount != 1)
				{
					sharedVirtualMeshInfoList[virtualMeshInfo.sharedVirtualMeshIndex] = new SharedVirtualMeshInfo
					{
						uid = sharedVirtualMeshInfo.uid,
						useCount = sharedVirtualMeshInfo.useCount + -1,
						sharedChildMeshStartIndex = sharedVirtualMeshInfo.sharedChildMeshStartIndex,
						sharedChildMeshCount = sharedVirtualMeshInfo.sharedChildMeshCount,
						vertexChunk = sharedVirtualMeshInfo.vertexChunk,
						weightChunk = sharedVirtualMeshInfo.weightChunk,
						triangleChunk = sharedVirtualMeshInfo.triangleChunk,
						vertexToTriangleChunk = sharedVirtualMeshInfo.vertexToTriangleChunk
					};
				}
				else
				{
					sharedVirtualVertexInfoList.RemoveChunk(sharedVirtualMeshInfo.vertexChunk.chunkNo);
					sharedVirtualWeightList.RemoveChunk(sharedVirtualMeshInfo.weightChunk.chunkNo);
					sharedVirtualUvList.RemoveChunk(sharedVirtualMeshInfo.vertexChunk.chunkNo);
					sharedVirtualVertexToTriangleInfoList.RemoveChunk(sharedVirtualMeshInfo.vertexChunk.chunkNo);
					if (sharedVirtualMeshInfo.triangleChunk.dataLength >= 1)
					{
						sharedVirtualTriangleList.RemoveChunk(sharedVirtualMeshInfo.triangleChunk.chunkNo);
					}
					if (sharedVirtualMeshInfo.vertexToTriangleChunk.dataLength >= 1)
					{
						sharedVirtualVertexToTriangleIndexList.RemoveChunk(sharedVirtualMeshInfo.vertexToTriangleChunk.chunkNo);
					}
					sharedVirtualMeshInfoList.Remove(virtualMeshInfo.sharedVirtualMeshIndex);
					bool flag = sharedVirtualMeshIdToIndexDict.Remove(sharedVirtualMeshInfo.uid);
				}
			}
			virtualVertexMeshIndexList.RemoveChunk(virtualMeshInfo.vertexChunk.chunkNo);
			virtualVertexUseList.RemoveChunk(virtualMeshInfo.vertexChunk.chunkNo);
			virtualVertexFixList.RemoveChunk(virtualMeshInfo.vertexChunk.chunkNo);
			virtualVertexFlagList.RemoveChunk(virtualMeshInfo.vertexChunk.chunkNo);
			virtualPosList.RemoveChunk(virtualMeshInfo.vertexChunk.chunkNo);
			virtualRotList.RemoveChunk(virtualMeshInfo.vertexChunk.chunkNo);
			virtualTransformIndexList.RemoveChunk(virtualMeshInfo.boneChunk.chunkNo);
			if (virtualMeshInfo.triangleChunk.dataLength >= 1)
			{
				virtualTriangleNormalList.RemoveChunk(virtualMeshInfo.triangleChunk.chunkNo);
				virtualTriangleTangentList.RemoveChunk(virtualMeshInfo.triangleChunk.chunkNo);
				virtualTriangleMeshIndexList.RemoveChunk(virtualMeshInfo.triangleChunk.chunkNo);
			}
			bool flag2 = manager.Bone.RemoveBone(virtualMeshInfo.transformIndex);
			virtualMeshInfoList.Remove(virtualMeshIndex);
		}

		public bool ExistsVirtualMesh(int virtualMeshIndex)
		{
			return virtualMeshInfoList.Exists(virtualMeshIndex);
		}

		public VirtualMeshInfo GetVirtualMeshInfo(int virtualMeshIndex)
		{
			return virtualMeshInfoList[virtualMeshIndex];
		}

		public bool IsUseVirtualMesh(int virtualMeshIndex)
		{
			VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
			if ((byte)(virtualMeshInfo.flag & 1) == 0)
			{
				return false;
			}
			if (virtualMeshInfo.meshUseCount < 1)
			{
				return false;
			}
			return virtualMeshInfo.vertexUseCount > 0;
		}

		public bool IsActiveVirtualMesh(int virtualMeshIndex)
		{
			return (byte)(virtualMeshInfoList[virtualMeshIndex].flag & 1) != 0;
		}

		public void SetVirtualMeshActive(int virtualMeshIndex, bool sw)
		{
			if (virtualMeshInfoList.Exists(virtualMeshIndex))
			{
				VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
				virtualMeshInfoList[virtualMeshIndex] = new VirtualMeshInfo
				{
					flag = ((byte)((sw ? 1 : 0) & 1) | (virtualMeshInfo.flag >> 1 << 1)),
					sharedVirtualMeshIndex = virtualMeshInfo.sharedVirtualMeshIndex,
					meshUseCount = virtualMeshInfo.meshUseCount,
					vertexUseCount = virtualMeshInfo.vertexUseCount,
					vertexChunk = virtualMeshInfo.vertexChunk,
					boneChunk = virtualMeshInfo.boneChunk,
					triangleChunk = virtualMeshInfo.triangleChunk,
					transformIndex = virtualMeshInfo.transformIndex
				};
			}
		}

		public void AddUseVirtualMesh(int virtualMeshIndex)
		{
			if (virtualMeshInfoList.Exists(virtualMeshIndex))
			{
				VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
				virtualMeshInfoList[virtualMeshIndex] = new VirtualMeshInfo
				{
					flag = virtualMeshInfo.flag,
					sharedVirtualMeshIndex = virtualMeshInfo.sharedVirtualMeshIndex,
					meshUseCount = virtualMeshInfo.meshUseCount + 1,
					vertexUseCount = virtualMeshInfo.vertexUseCount,
					vertexChunk = virtualMeshInfo.vertexChunk,
					boneChunk = virtualMeshInfo.boneChunk,
					triangleChunk = virtualMeshInfo.triangleChunk,
					transformIndex = virtualMeshInfo.transformIndex
				};
			}
		}

		public void RemoveUseVirtualMesh(int virtualMeshIndex)
		{
			if (virtualMeshInfoList.Exists(virtualMeshIndex))
			{
				VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
				virtualMeshInfoList[virtualMeshIndex] = new VirtualMeshInfo
				{
					flag = virtualMeshInfo.flag,
					sharedVirtualMeshIndex = virtualMeshInfo.sharedVirtualMeshIndex,
					meshUseCount = virtualMeshInfo.meshUseCount + -1,
					vertexUseCount = virtualMeshInfo.vertexUseCount,
					vertexChunk = virtualMeshInfo.vertexChunk,
					boneChunk = virtualMeshInfo.boneChunk,
					triangleChunk = virtualMeshInfo.triangleChunk,
					transformIndex = virtualMeshInfo.transformIndex
				};
			}
		}

		public bool AddUseVirtualVertex(int virtualMeshIndex, int vindex, bool fix)
		{
			if (virtualMeshInfoList.Exists(virtualMeshIndex))
			{
				VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
				virtualMeshInfoList[virtualMeshIndex] = new VirtualMeshInfo
				{
					flag = virtualMeshInfo.flag,
					sharedVirtualMeshIndex = virtualMeshInfo.sharedVirtualMeshIndex,
					meshUseCount = virtualMeshInfo.meshUseCount,
					vertexUseCount = virtualMeshInfo.vertexUseCount + 1,
					vertexChunk = virtualMeshInfo.vertexChunk,
					boneChunk = virtualMeshInfo.boneChunk,
					triangleChunk = virtualMeshInfo.triangleChunk,
					transformIndex = virtualMeshInfo.transformIndex
				};
				byte b = virtualVertexUseList[virtualMeshInfo.vertexChunk.startIndex + vindex];
				virtualVertexUseList[virtualMeshInfo.vertexChunk.startIndex + vindex] = (byte)(b + (byte)1);
				if (fix)
				{
					FixedChunkNativeArray<byte> fixedChunkNativeArray = virtualVertexFixList;
					byte b2 = fixedChunkNativeArray[virtualMeshInfo.vertexChunk.startIndex + vindex];
					fixedChunkNativeArray[virtualMeshInfo.vertexChunk.startIndex + vindex] = (byte)(b2 + (byte)1);
				}
				return (byte)(b + (byte)1) == 1;
			}
			return false;
		}

		public bool RemoveUseVirtualVertex(int virtualMeshIndex, int vindex, bool fix)
		{
			if (virtualMeshInfoList.Exists(virtualMeshIndex))
			{
				VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
				virtualMeshInfoList[virtualMeshIndex] = new VirtualMeshInfo
				{
					flag = virtualMeshInfo.flag,
					sharedVirtualMeshIndex = virtualMeshInfo.sharedVirtualMeshIndex,
					meshUseCount = virtualMeshInfo.meshUseCount,
					vertexUseCount = virtualMeshInfo.vertexUseCount + -1,
					vertexChunk = virtualMeshInfo.vertexChunk,
					boneChunk = virtualMeshInfo.boneChunk,
					triangleChunk = virtualMeshInfo.triangleChunk,
					transformIndex = virtualMeshInfo.transformIndex
				};
				byte b = virtualVertexUseList[virtualMeshInfo.vertexChunk.startIndex + vindex];
				virtualVertexUseList[virtualMeshInfo.vertexChunk.startIndex + vindex] = (byte)(b + (byte)byte.MaxValue);
				if (fix)
				{
					FixedChunkNativeArray<byte> fixedChunkNativeArray = virtualVertexFixList;
					byte b2 = fixedChunkNativeArray[virtualMeshInfo.vertexChunk.startIndex + vindex];
					fixedChunkNativeArray[virtualMeshInfo.vertexChunk.startIndex + vindex] = (byte)(b2 + (byte)byte.MaxValue);
				}
				return (byte)(b + (byte)byte.MaxValue) == 0;
			}
			return false;
		}

		public void CopyToVirtualMeshWorldData(int virtualMeshIndex, global::UnityEngine.Vector3[] vertices, global::UnityEngine.Vector3[] normals, global::UnityEngine.Vector3[] tangents)
		{
			VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
			virtualPosList.ToJobArray().CopyToFast(virtualMeshInfo.vertexChunk.startIndex, vertices);
			if (virtualMeshInfo.vertexChunk.dataLength < 1)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				global::Unity.Mathematics.quaternion quaternion2 = virtualRotList[virtualMeshInfo.vertexChunk.startIndex + num];
				normals[(nint)num2] = new global::Unity.Mathematics.float3
				{
					x = quaternion2.value.w * (quaternion2.value.y - quaternion2.value.z * 0f + (quaternion2.value.y - quaternion2.value.z * 0f)) + 0f + (quaternion2.value.y * (quaternion2.value.x * 0f - quaternion2.value.y * 0f + (quaternion2.value.x * 0f - quaternion2.value.y * 0f)) - quaternion2.value.z * (quaternion2.value.z * 0f - quaternion2.value.x + (quaternion2.value.z * 0f - quaternion2.value.x))),
					y = quaternion2.value.w * (quaternion2.value.z * 0f - quaternion2.value.x + (quaternion2.value.z * 0f - quaternion2.value.x)) + 0f + (quaternion2.value.z * (quaternion2.value.y - quaternion2.value.z * 0f + (quaternion2.value.y - quaternion2.value.z * 0f)) - quaternion2.value.x * (quaternion2.value.x * 0f - quaternion2.value.y * 0f + (quaternion2.value.x * 0f - quaternion2.value.y * 0f))),
					z = quaternion2.value.w * (quaternion2.value.x * 0f - quaternion2.value.y * 0f + (quaternion2.value.x * 0f - quaternion2.value.y * 0f)) + 1f + (quaternion2.value.x * (quaternion2.value.z * 0f - quaternion2.value.x + (quaternion2.value.z * 0f - quaternion2.value.x)) - quaternion2.value.y * (quaternion2.value.y - quaternion2.value.z * 0f + (quaternion2.value.y - quaternion2.value.z * 0f)))
				};
				tangents[(nint)num2] = new global::Unity.Mathematics.float3
				{
					x = quaternion2.value.w * (quaternion2.value.y * 0f - quaternion2.value.z + (quaternion2.value.y * 0f - quaternion2.value.z)) + 0f + (quaternion2.value.y * (quaternion2.value.x - quaternion2.value.y * 0f + (quaternion2.value.x - quaternion2.value.y * 0f)) - quaternion2.value.z * (quaternion2.value.z * 0f - quaternion2.value.x * 0f + (quaternion2.value.z * 0f - quaternion2.value.x * 0f))),
					y = quaternion2.value.w * (quaternion2.value.z * 0f - quaternion2.value.x * 0f + (quaternion2.value.z * 0f - quaternion2.value.x * 0f)) + 1f + (quaternion2.value.z * (quaternion2.value.y * 0f - quaternion2.value.z + (quaternion2.value.y * 0f - quaternion2.value.z)) - quaternion2.value.x * (quaternion2.value.x - quaternion2.value.y * 0f + (quaternion2.value.x - quaternion2.value.y * 0f))),
					z = quaternion2.value.w * (quaternion2.value.x - quaternion2.value.y * 0f + (quaternion2.value.x - quaternion2.value.y * 0f)) + 0f + (quaternion2.value.x * (quaternion2.value.z * 0f - quaternion2.value.x * 0f + (quaternion2.value.z * 0f - quaternion2.value.x * 0f)) - quaternion2.value.y * (quaternion2.value.y * 0f - quaternion2.value.z + (quaternion2.value.y * 0f - quaternion2.value.z)))
				};
				if ((uint)virtualMeshInfo.vertexChunk.dataLength == num2 + 1L)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void AddVirtualMeshBone(int virtualMeshIndex, global::System.Collections.Generic.List<global::UnityEngine.Transform> boneList)
		{
			if (!virtualMeshInfoList.Exists(virtualMeshIndex))
			{
				return;
			}
			VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
			ChunkData boneChunk = virtualTransformIndexList.AddChunk(boneList.Count);
			if (boneList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					MagicaPhysicsManager magicaPhysicsManager = manager;
					FixedChunkNativeArray<int> fixedChunkNativeArray = virtualTransformIndexList;
					int value = magicaPhysicsManager.Bone.AddBone(boneList[num]);
					fixedChunkNativeArray[boneChunk.startIndex + num] = value;
					if (num + 1 >= boneList.Count)
					{
						break;
					}
					num++;
				}
				virtualMeshInfoList[virtualMeshIndex] = new VirtualMeshInfo
				{
					flag = virtualMeshInfo.flag,
					sharedVirtualMeshIndex = virtualMeshInfo.sharedVirtualMeshIndex,
					meshUseCount = virtualMeshInfo.meshUseCount,
					vertexUseCount = virtualMeshInfo.vertexUseCount,
					vertexChunk = virtualMeshInfo.vertexChunk,
					boneChunk = boneChunk,
					triangleChunk = virtualMeshInfo.triangleChunk,
					transformIndex = virtualMeshInfo.transformIndex
				};
			}
			else
			{
				virtualMeshInfoList[virtualMeshIndex] = new VirtualMeshInfo
				{
					flag = virtualMeshInfo.flag,
					sharedVirtualMeshIndex = virtualMeshInfo.sharedVirtualMeshIndex,
					meshUseCount = virtualMeshInfo.meshUseCount,
					vertexUseCount = virtualMeshInfo.vertexUseCount,
					vertexChunk = virtualMeshInfo.vertexChunk,
					boneChunk = boneChunk,
					triangleChunk = virtualMeshInfo.triangleChunk,
					transformIndex = virtualMeshInfo.transformIndex
				};
			}
		}

		public void RemoveVirtualMeshBone(int virtualMeshIndex)
		{
			if ((uint)virtualMeshIndex >> 31 << 31 != 0 || !virtualMeshInfoList.Exists(virtualMeshIndex))
			{
				return;
			}
			VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
			FixedChunkNativeArray<int> fixedChunkNativeArray = virtualTransformIndexList;
			if (virtualMeshInfo.boneChunk.dataLength >= 1)
			{
				int num = 0;
				while (true)
				{
					int boneIndex = fixedChunkNativeArray[num + virtualMeshInfo.boneChunk.startIndex];
					bool flag = manager.Bone.RemoveBone(boneIndex);
					virtualTransformIndexList[num + virtualMeshInfo.boneChunk.startIndex] = 0;
					fixedChunkNativeArray = virtualTransformIndexList;
					if (num + 1 >= virtualMeshInfo.boneChunk.dataLength)
					{
						break;
					}
					num++;
				}
			}
			fixedChunkNativeArray.RemoveChunk(virtualMeshInfo.boneChunk.chunkNo);
			ChunkData boneChunk = virtualMeshInfo.boneChunk;
			boneChunk.Clear();
			virtualMeshInfoList[virtualMeshIndex] = new VirtualMeshInfo
			{
				flag = virtualMeshInfo.flag,
				sharedVirtualMeshIndex = virtualMeshInfo.sharedVirtualMeshIndex,
				meshUseCount = virtualMeshInfo.meshUseCount,
				vertexUseCount = virtualMeshInfo.vertexUseCount,
				vertexChunk = virtualMeshInfo.vertexChunk,
				boneChunk = boneChunk,
				triangleChunk = virtualMeshInfo.triangleChunk,
				transformIndex = virtualMeshInfo.transformIndex
			};
		}

		public void ResetFuturePredictionVirtualMeshBone(int virtualMeshIndex)
		{
			if ((uint)virtualMeshIndex >> 31 << 31 != 0 || !virtualMeshInfoList.Exists(virtualMeshIndex))
			{
				return;
			}
			VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
			if (virtualMeshInfo.boneChunk.dataLength < 1)
			{
				return;
			}
			int startIndex = virtualMeshInfo.boneChunk.startIndex;
			int num = virtualMeshInfo.boneChunk.dataLength;
			int num2 = startIndex;
			while (true)
			{
				int boneIndex = virtualTransformIndexList[num2];
				manager.Bone.ResetFuturePrediction(boneIndex);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void ChangeVirtualMeshUseUnityPhysics(int virtualMeshIndex, bool sw)
		{
			if ((uint)virtualMeshIndex >> 31 << 31 != 0 || !virtualMeshInfoList.Exists(virtualMeshIndex))
			{
				return;
			}
			VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
			manager.Bone.ChangeUnityPhysicsCount(virtualMeshInfo.transformIndex, sw);
			if (virtualMeshInfo.boneChunk.dataLength < 1)
			{
				return;
			}
			int startIndex = virtualMeshInfo.boneChunk.startIndex;
			int num = virtualMeshInfo.boneChunk.dataLength;
			int num2 = startIndex;
			while (true)
			{
				int boneIndex = virtualTransformIndexList[num2];
				manager.Bone.ChangeUnityPhysicsCount(boneIndex, sw);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void SetVirtualMeshFlag(int virtualMeshIndex, uint flag, bool sw)
		{
			if (virtualMeshInfoList.Exists(virtualMeshIndex))
			{
				VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
				virtualMeshInfoList[virtualMeshIndex] = new VirtualMeshInfo
				{
					flag = ((!sw) ? (virtualMeshInfo.flag & ~flag) : (virtualMeshInfo.flag | flag)),
					sharedVirtualMeshIndex = virtualMeshInfo.sharedVirtualMeshIndex,
					meshUseCount = virtualMeshInfo.meshUseCount,
					vertexUseCount = virtualMeshInfo.vertexUseCount,
					vertexChunk = virtualMeshInfo.vertexChunk,
					boneChunk = virtualMeshInfo.boneChunk,
					triangleChunk = virtualMeshInfo.triangleChunk,
					transformIndex = virtualMeshInfo.transformIndex
				};
			}
		}

		public int AddSharedChildMesh(long cuid, int virtualMeshIndex, int vertexCount, int weightCount)
		{
			VirtualMeshInfo virtualMeshInfo = virtualMeshInfoList[virtualMeshIndex];
			int num;
			if (sharedChildMeshIdToSharedVirtualMeshIndexDict.ContainsKey(cuid))
			{
				num = sharedChildMeshIdToSharedVirtualMeshIndexDict[cuid];
				SharedChildMeshInfo sharedChildMeshInfo = sharedChildMeshInfoList[num];
				sharedChildMeshInfoList[num] = new SharedChildMeshInfo
				{
					cuid = sharedChildMeshInfo.cuid,
					sharedVirtualMeshIndex = sharedChildMeshInfo.sharedVirtualMeshIndex,
					virtualMeshIndex = sharedChildMeshInfo.virtualMeshIndex,
					meshUseCount = sharedChildMeshInfo.meshUseCount + 1,
					vertexChunk = sharedChildMeshInfo.vertexChunk,
					weightChunk = sharedChildMeshInfo.weightChunk
				};
			}
			else
			{
				ChunkData vertexChunk = sharedChildVertexInfoList.AddChunk(vertexCount);
				ChunkData weightChunk = sharedChildWeightList.AddChunk(weightCount);
				num = sharedChildMeshInfoList.Add(new SharedChildMeshInfo
				{
					cuid = cuid,
					sharedVirtualMeshIndex = virtualMeshInfo.sharedVirtualMeshIndex,
					virtualMeshIndex = virtualMeshIndex,
					meshUseCount = 1,
					vertexChunk = vertexChunk,
					weightChunk = weightChunk
				});
				sharedChildMeshIdToSharedVirtualMeshIndexDict.Add(cuid, num);
			}
			return num;
		}

		public bool IsEmptySharedChildMesh(long cuid)
		{
			return !sharedChildMeshIdToSharedVirtualMeshIndexDict.ContainsKey(cuid);
		}

		public void SetSharedChildMeshData(int sharedMeshIndex, uint[] sharedVertexInfoList, MeshData.VertexWeight[] sharedVertexWeightList)
		{
			SharedChildMeshInfo sharedChildMeshInfo = sharedChildMeshInfoList[sharedMeshIndex];
			if (sharedChildMeshInfo.meshUseCount == 1)
			{
				sharedChildVertexInfoList.ToJobArray().CopyFromFast(sharedChildMeshInfo.vertexChunk.startIndex, sharedVertexInfoList);
				sharedChildWeightList.ToJobArray().CopyFromFast(sharedChildMeshInfo.weightChunk.startIndex, sharedVertexWeightList);
			}
		}

		public void RemoveSharedChildMesh(int sharedChildMeshIndex)
		{
			SharedChildMeshInfo sharedChildMeshInfo = sharedChildMeshInfoList[sharedChildMeshIndex];
			if (sharedChildMeshInfo.meshUseCount != 1)
			{
				sharedChildMeshInfoList[sharedChildMeshIndex] = new SharedChildMeshInfo
				{
					cuid = sharedChildMeshInfo.cuid,
					sharedVirtualMeshIndex = sharedChildMeshInfo.sharedVirtualMeshIndex,
					virtualMeshIndex = sharedChildMeshInfo.virtualMeshIndex,
					meshUseCount = sharedChildMeshInfo.meshUseCount + -1,
					vertexChunk = sharedChildMeshInfo.vertexChunk,
					weightChunk = sharedChildMeshInfo.weightChunk
				};
			}
			else
			{
				sharedChildVertexInfoList.RemoveChunk(sharedChildMeshInfo.vertexChunk.chunkNo);
				sharedChildWeightList.RemoveChunk(sharedChildMeshInfo.weightChunk.chunkNo);
				sharedChildMeshInfoList.Remove(sharedChildMeshIndex);
				bool flag = sharedChildMeshIdToSharedVirtualMeshIndexDict.Remove(sharedChildMeshInfo.cuid);
			}
		}

		public int AddRenderMesh(int uid, bool isSkinning, global::UnityEngine.Vector3 baseScale, int vertexCount, int rendererBoneIndex, int boneWeightCount)
		{
			int num;
			if (uid != 0)
			{
				if (sharedRenderMeshIdToIndexDict.ContainsKey(uid))
				{
					num = sharedRenderMeshIdToIndexDict[uid];
					SharedRenderMeshInfo sharedRenderMeshInfo = sharedRenderMeshInfoList[num];
					FixedNativeList<SharedRenderMeshInfo> fixedNativeList = sharedRenderMeshInfoList;
					if (fixedNativeList == null)
					{
						throw new global::System.NullReferenceException();
					}
					fixedNativeList[num] = new SharedRenderMeshInfo
					{
						uid = sharedRenderMeshInfo.uid,
						useCount = sharedRenderMeshInfo.useCount + 1,
						flag = sharedRenderMeshInfo.flag,
						vertexChunk = sharedRenderMeshInfo.vertexChunk,
						bonePerVertexChunk = sharedRenderMeshInfo.bonePerVertexChunk,
						boneWeightsChunk = sharedRenderMeshInfo.boneWeightsChunk,
						rendererBoneIndex = sharedRenderMeshInfo.rendererBoneIndex
					};
				}
				else
				{
					ChunkData vertexChunk = sharedRenderVertices.AddChunk(vertexCount);
					ChunkData chunkData = sharedRenderNormals.AddChunk(vertexCount);
					ChunkData chunkData2 = sharedRenderTangents.AddChunk(vertexCount);
					int useLength2;
					int dataLength3;
					int startIndex3;
					int chunkNo3;
					int useLength3;
					int dataLength4;
					int startIndex4;
					int chunkNo4;
					if (isSkinning)
					{
						ChunkData chunkData3 = sharedBonesPerVertexList.AddChunk(vertexCount);
						ChunkData chunkData4 = sharedBonesPerVertexStartList.AddChunk(vertexCount);
						ChunkData chunkData5 = sharedBoneWeightList.AddChunk(boneWeightCount);
						int chunkNo = chunkData3.chunkNo;
						int startIndex = chunkData3.startIndex;
						int dataLength = chunkData3.dataLength;
						int useLength = chunkData3.useLength;
						int chunkNo2 = chunkData5.chunkNo;
						int startIndex2 = chunkData5.startIndex;
						int dataLength2 = chunkData5.dataLength;
						useLength2 = chunkData5.useLength;
						dataLength3 = dataLength2;
						startIndex3 = startIndex2;
						chunkNo3 = chunkNo2;
						useLength3 = useLength;
						dataLength4 = dataLength;
						startIndex4 = startIndex;
						chunkNo4 = chunkNo;
					}
					else
					{
						chunkNo4 = 0;
						startIndex4 = 0;
						dataLength4 = 0;
						useLength3 = 0;
						chunkNo3 = 0;
						startIndex3 = 0;
						dataLength3 = 0;
						useLength2 = 0;
					}
					FixedNativeList<SharedRenderMeshInfo> fixedNativeList2 = sharedRenderMeshInfoList;
					if (fixedNativeList2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					num = fixedNativeList2.Add(new SharedRenderMeshInfo
					{
						uid = uid,
						useCount = 1,
						flag = (isSkinning ? 4u : 0u),
						vertexChunk = vertexChunk,
						bonePerVertexChunk = 
						{
							chunkNo = chunkNo4,
							startIndex = startIndex4,
							dataLength = dataLength4,
							useLength = useLength3
						},
						boneWeightsChunk = 
						{
							chunkNo = chunkNo3,
							startIndex = startIndex3,
							dataLength = dataLength3,
							useLength = useLength2
						},
						rendererBoneIndex = rendererBoneIndex
					});
					sharedRenderMeshIdToIndexDict.Add(uid, num);
				}
			}
			else
			{
				num = -1;
			}
			SharedRenderMeshInfo sharedRenderMeshInfo2 = sharedRenderMeshInfoList[num];
			ChunkData chunkData6 = renderVertexFlagList.AddChunk(vertexCount);
			ChunkData chunkData7 = renderPosList.AddChunk(vertexCount);
			ChunkData chunkData8 = renderNormalList.AddChunk(vertexCount);
			ChunkData chunkData9 = renderTangentList.AddChunk(vertexCount);
			int useLength4;
			int num2;
			int num3;
			int chunkNo6;
			if (isSkinning)
			{
				ChunkData chunkData10 = renderBoneWeightList.AddChunk(boneWeightCount);
				int chunkNo5 = chunkData10.chunkNo;
				int startIndex5 = chunkData10.startIndex;
				int dataLength5 = chunkData10.dataLength;
				useLength4 = chunkData10.useLength;
				num2 = dataLength5;
				num3 = startIndex5;
				chunkNo6 = chunkNo5;
			}
			else
			{
				chunkNo6 = 0;
				num3 = 0;
				num2 = 0;
				useLength4 = 0;
			}
			FixedNativeList<RenderMeshInfo> fixedNativeList3 = renderMeshInfoList;
			if (fixedNativeList3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			int num4 = fixedNativeList3.Add(new RenderMeshInfo
			{
				flag = (isSkinning ? 4u : 0u),
				renderSharedMeshIndex = num,
				sharedRenderMeshVertexStartIndex = sharedRenderMeshInfo2.vertexChunk.startIndex,
				vertexChunk = chunkData6,
				boneWeightsChunk = 
				{
					chunkNo = chunkNo6,
					startIndex = num3,
					dataLength = num2,
					useLength = useLength4
				},
				baseScale = (float)global::System.Math.Sqrt(baseScale.z * baseScale.z + (baseScale.x * baseScale.x + baseScale.y * baseScale.y))
			});
			RenderMeshState renderMeshState = new RenderMeshState();
			uint flag = renderMeshState.flag;
			renderMeshState.VertexChunkLength = chunkData6.dataLength;
			renderMeshState.BoneWeightChunkStart = num3;
			renderMeshState.BoneWeightChunkLength = num2;
			renderMeshState.RenderSharedMeshId = sharedRenderMeshInfo2.uid;
			renderMeshState.VertexChunkStart = chunkData6.startIndex;
			renderMeshState.flag = flag >> 1 << 1;
			renderMeshState.RenderSharedMeshIndex = num;
			renderMeshStateDict.Add(num4, renderMeshState);
			renderVertexFlagList.Fill(chunkData6, (uint)(num4 + 1));
			return num4;
		}

		public void UpdateMeshState(int renderMeshIndex)
		{
			RenderMeshState renderMeshState = renderMeshStateDict[renderMeshIndex];
			SharedRenderMeshInfo sharedRenderMeshInfo = sharedRenderMeshInfoList[renderMeshState.RenderSharedMeshIndex];
			uint flag = renderMeshState.flag;
			renderMeshState.flag = (flag & 1) | (((sharedRenderMeshInfo.flag >> 16) & 3) << 1) | (flag >> 3 << 3);
		}

		public void AddRenderMeshBone(int renderMeshIndex, global::UnityEngine.Transform rendererTransform)
		{
			RenderMeshInfo renderMeshInfo = renderMeshInfoList[renderMeshIndex];
			int transformIndex = manager.Bone.AddBone(rendererTransform);
			renderMeshInfoList[renderMeshIndex] = new RenderMeshInfo
			{
				flag = renderMeshInfo.flag,
				renderSharedMeshIndex = renderMeshInfo.renderSharedMeshIndex,
				sharedRenderMeshVertexStartIndex = renderMeshInfo.sharedRenderMeshVertexStartIndex,
				meshUseCount = renderMeshInfo.meshUseCount,
				childMeshVertexStartIndex = renderMeshInfo.childMeshVertexStartIndex,
				childMeshWeightStartIndex = renderMeshInfo.childMeshWeightStartIndex,
				virtualMeshVertexStartIndex = renderMeshInfo.virtualMeshVertexStartIndex,
				sharedVirtualMeshVertexStartIndex = renderMeshInfo.sharedVirtualMeshVertexStartIndex,
				linkMeshCount = renderMeshInfo.linkMeshCount,
				vertexChunk = renderMeshInfo.vertexChunk,
				boneWeightsChunk = renderMeshInfo.boneWeightsChunk,
				transformIndex = transformIndex,
				baseScale = renderMeshInfo.baseScale
			};
		}

		public bool IsEmptySharedRenderMesh(int uid)
		{
			return !sharedRenderMeshIdToIndexDict.ContainsKey(uid);
		}

		public unsafe void SetRenderSharedMeshData(int renderMeshIndex, bool isSkinning, global::UnityEngine.Vector3[] sharedVertices, global::UnityEngine.Vector3[] sharedNormals, global::UnityEngine.Vector4[] sharedTangents, global::Unity.Collections.NativeArray<byte> sharedBonesPerVertex, global::Unity.Collections.NativeArray<global::UnityEngine.BoneWeight1> sharedBoneWeights)
		{
			RenderMeshInfo renderMeshInfo = renderMeshInfoList[renderMeshIndex];
			SharedRenderMeshInfo sharedRenderMeshInfo = sharedRenderMeshInfoList[renderMeshInfo.renderSharedMeshIndex];
			if (sharedRenderMeshInfo.useCount != 1)
			{
				return;
			}
			sharedRenderVertices.ToJobArray().CopyFromFast(sharedRenderMeshInfo.vertexChunk.startIndex, sharedVertices);
			uint num;
			if (sharedNormals == null)
			{
				num = sharedRenderMeshInfo.flag;
			}
			else if (sharedNormals.Length == 0)
			{
				num = sharedRenderMeshInfo.flag;
			}
			else
			{
				sharedRenderNormals.ToJobArray().CopyFromFast(sharedRenderMeshInfo.vertexChunk.startIndex, sharedNormals);
				num = sharedRenderMeshInfo.flag | 0x10000;
			}
			if (sharedTangents != null && sharedTangents.Length != 0)
			{
				sharedRenderTangents.ToJobArray().CopyFromFast(sharedRenderMeshInfo.vertexChunk.startIndex, sharedTangents);
				num |= 0x20000;
			}
			if (isSkinning && sharedBonesPerVertex.Length >= 1)
			{
				int[] array = new int[sharedBonesPerVertex.Length];
				long num2 = 0L;
				int num3 = 0;
				int num4 = 0;
				while (true)
				{
					array[(nint)num2] = num3;
					byte b = ((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(sharedBonesPerVertex))[num4 * (uint)sizeof(byte)];
					if ((uint)sharedBonesPerVertex.Length == num2 + 1L)
					{
						break;
					}
					num2++;
					num3 += b;
					num4++;
				}
				sharedBonesPerVertexList.ToJobArray().CopyFromFast(array: ((global::Unity.Collections.NativeArray<byte>)sharedBonesPerVertex).ToArray(), startIndex: sharedRenderMeshInfo.bonePerVertexChunk.startIndex);
				sharedBonesPerVertexStartList.ToJobArray().CopyFromFast(sharedRenderMeshInfo.bonePerVertexChunk.startIndex, array);
				sharedBoneWeightList.ToJobArray().CopyFromFast(array: ((global::Unity.Collections.NativeArray<global::UnityEngine.BoneWeight1>)sharedBoneWeights).ToArray(), startIndex: sharedRenderMeshInfo.boneWeightsChunk.startIndex);
			}
			sharedRenderMeshInfoList[renderMeshInfo.renderSharedMeshIndex] = new SharedRenderMeshInfo
			{
				uid = sharedRenderMeshInfo.uid,
				useCount = 1,
				flag = num,
				vertexChunk = sharedRenderMeshInfo.vertexChunk,
				bonePerVertexChunk = sharedRenderMeshInfo.bonePerVertexChunk,
				boneWeightsChunk = sharedRenderMeshInfo.boneWeightsChunk,
				rendererBoneIndex = sharedRenderMeshInfo.rendererBoneIndex
			};
		}

		public void RemoveRenderMesh(int renderMeshIndex)
		{
			if ((uint)renderMeshIndex >> 31 << 31 != 0 || !renderMeshInfoList.Exists(renderMeshIndex))
			{
				return;
			}
			RenderMeshInfo renderMeshInfo = renderMeshInfoList[renderMeshIndex];
			if ((uint)renderMeshInfo.renderSharedMeshIndex >> 31 << 31 == 0)
			{
				SharedRenderMeshInfo sharedRenderMeshInfo = sharedRenderMeshInfoList[renderMeshInfo.renderSharedMeshIndex];
				if (sharedRenderMeshInfo.useCount != 1)
				{
					sharedRenderMeshInfoList[renderMeshInfo.renderSharedMeshIndex] = new SharedRenderMeshInfo
					{
						uid = sharedRenderMeshInfo.uid,
						useCount = sharedRenderMeshInfo.useCount + -1,
						flag = sharedRenderMeshInfo.flag,
						vertexChunk = sharedRenderMeshInfo.vertexChunk,
						bonePerVertexChunk = sharedRenderMeshInfo.bonePerVertexChunk,
						boneWeightsChunk = sharedRenderMeshInfo.boneWeightsChunk,
						rendererBoneIndex = sharedRenderMeshInfo.rendererBoneIndex
					};
				}
				else
				{
					sharedRenderVertices.RemoveChunk(sharedRenderMeshInfo.vertexChunk.chunkNo);
					sharedRenderNormals.RemoveChunk(sharedRenderMeshInfo.vertexChunk.chunkNo);
					sharedRenderTangents.RemoveChunk(sharedRenderMeshInfo.vertexChunk.chunkNo);
					if (sharedRenderMeshInfo.bonePerVertexChunk.dataLength >= 1)
					{
						sharedBonesPerVertexList.RemoveChunk(sharedRenderMeshInfo.bonePerVertexChunk);
						sharedBonesPerVertexStartList.RemoveChunk(sharedRenderMeshInfo.bonePerVertexChunk);
					}
					if (sharedRenderMeshInfo.boneWeightsChunk.dataLength >= 1)
					{
						sharedBoneWeightList.RemoveChunk(sharedRenderMeshInfo.boneWeightsChunk);
					}
					sharedRenderMeshInfoList.Remove(renderMeshInfo.renderSharedMeshIndex);
					bool flag = sharedRenderMeshIdToIndexDict.Remove(sharedRenderMeshInfo.uid);
				}
			}
			renderVertexFlagList.RemoveChunk(renderMeshInfo.vertexChunk.chunkNo);
			renderPosList.RemoveChunk(renderMeshInfo.vertexChunk.chunkNo);
			renderNormalList.RemoveChunk(renderMeshInfo.vertexChunk.chunkNo);
			renderTangentList.RemoveChunk(renderMeshInfo.vertexChunk.chunkNo);
			if (renderMeshInfo.boneWeightsChunk.dataLength >= 1)
			{
				renderBoneWeightList.RemoveChunk(renderMeshInfo.boneWeightsChunk);
			}
			bool flag2 = renderMeshStateDict.Remove(renderMeshIndex);
			renderMeshInfoList.Remove(renderMeshIndex);
		}

		public void RemoveRenderMeshBone(int renderMeshIndex)
		{
			RenderMeshInfo renderMeshInfo = renderMeshInfoList[renderMeshIndex];
			bool flag = manager.Bone.RemoveBone(renderMeshInfo.transformIndex);
			renderMeshInfoList[renderMeshIndex] = new RenderMeshInfo
			{
				flag = renderMeshInfo.flag,
				renderSharedMeshIndex = renderMeshInfo.renderSharedMeshIndex,
				sharedRenderMeshVertexStartIndex = renderMeshInfo.sharedRenderMeshVertexStartIndex,
				meshUseCount = renderMeshInfo.meshUseCount,
				childMeshVertexStartIndex = renderMeshInfo.childMeshVertexStartIndex,
				childMeshWeightStartIndex = renderMeshInfo.childMeshWeightStartIndex,
				virtualMeshVertexStartIndex = renderMeshInfo.virtualMeshVertexStartIndex,
				sharedVirtualMeshVertexStartIndex = renderMeshInfo.sharedVirtualMeshVertexStartIndex,
				linkMeshCount = renderMeshInfo.linkMeshCount,
				vertexChunk = renderMeshInfo.vertexChunk,
				boneWeightsChunk = renderMeshInfo.boneWeightsChunk,
				transformIndex = -1,
				baseScale = renderMeshInfo.baseScale
			};
		}

		public void ChangeRenderMeshUseUnityPhysics(int renderMeshIndex, bool sw)
		{
			RenderMeshInfo renderMeshInfo = renderMeshInfoList[renderMeshIndex];
			if ((uint)renderMeshInfo.transformIndex >> 31 << 31 == 0)
			{
				manager.Bone.ChangeUnityPhysicsCount(renderMeshInfo.transformIndex, sw);
			}
		}

		public bool IsUseRenderMesh(int renderMeshIndex)
		{
			return (renderMeshStateDict[renderMeshIndex].flag & 1) != 0;
		}

		public bool IsActiveRenderMesh(int renderMeshIndex)
		{
			return (byte)(renderMeshInfoList[renderMeshIndex].flag & 1) != 0;
		}

		public void SetRenderMeshFlag(int renderMeshIndex, uint flag, bool sw)
		{
			if (renderMeshInfoList.Exists(renderMeshIndex))
			{
				RenderMeshInfo renderMeshInfo = renderMeshInfoList[renderMeshIndex];
				renderMeshInfoList[renderMeshIndex] = new RenderMeshInfo
				{
					flag = ((!sw) ? (renderMeshInfo.flag & ~flag) : (renderMeshInfo.flag | flag)),
					renderSharedMeshIndex = renderMeshInfo.renderSharedMeshIndex,
					sharedRenderMeshVertexStartIndex = renderMeshInfo.sharedRenderMeshVertexStartIndex,
					meshUseCount = renderMeshInfo.meshUseCount,
					childMeshVertexStartIndex = renderMeshInfo.childMeshVertexStartIndex,
					childMeshWeightStartIndex = renderMeshInfo.childMeshWeightStartIndex,
					virtualMeshVertexStartIndex = renderMeshInfo.virtualMeshVertexStartIndex,
					sharedVirtualMeshVertexStartIndex = renderMeshInfo.sharedVirtualMeshVertexStartIndex,
					linkMeshCount = renderMeshInfo.linkMeshCount,
					vertexChunk = renderMeshInfo.vertexChunk,
					boneWeightsChunk = renderMeshInfo.boneWeightsChunk,
					transformIndex = renderMeshInfo.transformIndex,
					baseScale = renderMeshInfo.baseScale
				};
			}
		}

		public bool IsRenderMeshFlag(int renderMeshIndex, uint flag)
		{
			if (renderMeshInfoList.Exists(renderMeshIndex))
			{
				return (renderMeshInfoList[renderMeshIndex].flag & flag) != 0;
			}
			return false;
		}

		public void SetRenderMeshActive(int renderMeshIndex, bool sw)
		{
			if (renderMeshInfoList.Exists(renderMeshIndex))
			{
				RenderMeshInfo renderMeshInfo = renderMeshInfoList[renderMeshIndex];
				renderMeshInfoList[renderMeshIndex] = new RenderMeshInfo
				{
					flag = ((byte)((sw ? 1 : 0) & 1) | (renderMeshInfo.flag >> 1 << 1) | 0x3000000),
					renderSharedMeshIndex = renderMeshInfo.renderSharedMeshIndex,
					sharedRenderMeshVertexStartIndex = renderMeshInfo.sharedRenderMeshVertexStartIndex,
					meshUseCount = renderMeshInfo.meshUseCount,
					childMeshVertexStartIndex = renderMeshInfo.childMeshVertexStartIndex,
					childMeshWeightStartIndex = renderMeshInfo.childMeshWeightStartIndex,
					virtualMeshVertexStartIndex = renderMeshInfo.virtualMeshVertexStartIndex,
					sharedVirtualMeshVertexStartIndex = renderMeshInfo.sharedVirtualMeshVertexStartIndex,
					linkMeshCount = renderMeshInfo.linkMeshCount,
					vertexChunk = renderMeshInfo.vertexChunk,
					boneWeightsChunk = renderMeshInfo.boneWeightsChunk,
					transformIndex = renderMeshInfo.transformIndex,
					baseScale = renderMeshInfo.baseScale
				};
				RenderMeshState renderMeshState = renderMeshStateDict[renderMeshIndex];
				uint flag = renderMeshState.flag;
				renderMeshState.flag = (uint)(((renderMeshInfo.meshUseCount > 0 && sw) ? 1 : 0) & 1) | (flag >> 1 << 1);
				RenderMeshState renderMeshState2 = renderMeshStateDict[renderMeshIndex];
				uint flag2 = renderMeshState2.flag;
				renderMeshState2.flag = (flag2 & 0xFF) | (flag2 >> 9 << 9);
			}
		}

		public void AddUseRenderMesh(int renderMeshIndex)
		{
			if (renderMeshInfoList.Exists(renderMeshIndex))
			{
				RenderMeshInfo renderMeshInfo = renderMeshInfoList[renderMeshIndex];
				renderMeshInfoList[renderMeshIndex] = new RenderMeshInfo
				{
					flag = renderMeshInfo.flag,
					renderSharedMeshIndex = renderMeshInfo.renderSharedMeshIndex,
					sharedRenderMeshVertexStartIndex = renderMeshInfo.sharedRenderMeshVertexStartIndex,
					meshUseCount = renderMeshInfo.meshUseCount + 1,
					childMeshVertexStartIndex = renderMeshInfo.childMeshVertexStartIndex,
					childMeshWeightStartIndex = renderMeshInfo.childMeshWeightStartIndex,
					virtualMeshVertexStartIndex = renderMeshInfo.virtualMeshVertexStartIndex,
					sharedVirtualMeshVertexStartIndex = renderMeshInfo.sharedVirtualMeshVertexStartIndex,
					linkMeshCount = renderMeshInfo.linkMeshCount,
					vertexChunk = renderMeshInfo.vertexChunk,
					boneWeightsChunk = renderMeshInfo.boneWeightsChunk,
					transformIndex = renderMeshInfo.transformIndex,
					baseScale = renderMeshInfo.baseScale
				};
				RenderMeshState renderMeshState = renderMeshStateDict[renderMeshIndex];
				uint flag = renderMeshState.flag;
				renderMeshState.flag = (uint)((((byte)(renderMeshInfo.flag & 1) != 0 && renderMeshInfo.meshUseCount + 1 > 0) ? 1 : 0) & 1) | (flag >> 1 << 1);
			}
		}

		public void RemoveUseRenderMesh(int renderMeshIndex)
		{
			if (renderMeshInfoList.Exists(renderMeshIndex))
			{
				RenderMeshInfo renderMeshInfo = renderMeshInfoList[renderMeshIndex];
				renderMeshInfoList[renderMeshIndex] = new RenderMeshInfo
				{
					flag = renderMeshInfo.flag,
					renderSharedMeshIndex = renderMeshInfo.renderSharedMeshIndex,
					sharedRenderMeshVertexStartIndex = renderMeshInfo.sharedRenderMeshVertexStartIndex,
					meshUseCount = renderMeshInfo.meshUseCount + -1,
					childMeshVertexStartIndex = renderMeshInfo.childMeshVertexStartIndex,
					childMeshWeightStartIndex = renderMeshInfo.childMeshWeightStartIndex,
					virtualMeshVertexStartIndex = renderMeshInfo.virtualMeshVertexStartIndex,
					sharedVirtualMeshVertexStartIndex = renderMeshInfo.sharedVirtualMeshVertexStartIndex,
					linkMeshCount = renderMeshInfo.linkMeshCount,
					vertexChunk = renderMeshInfo.vertexChunk,
					boneWeightsChunk = renderMeshInfo.boneWeightsChunk,
					transformIndex = renderMeshInfo.transformIndex,
					baseScale = renderMeshInfo.baseScale
				};
				RenderMeshState renderMeshState = renderMeshStateDict[renderMeshIndex];
				uint flag = renderMeshState.flag;
				renderMeshState.flag = (uint)((((byte)(renderMeshInfo.flag & 1) != 0 && renderMeshInfo.meshUseCount + -1 > 0) ? 1 : 0) & 1) | (flag >> 1 << 1);
			}
		}

		public void LinkRenderMesh(int renderMeshIndex, int childMeshVertexStart, int childMeshWeightStart, int virtualMeshVertexStart, int sharedVirtualMeshVertexStart)
		{
			RenderMeshInfo renderMeshInfo = renderMeshInfoList[renderMeshIndex];
			bool flag = renderMeshInfo.AddLinkMesh(renderMeshIndex, childMeshVertexStart, childMeshWeightStart, virtualMeshVertexStart, sharedVirtualMeshVertexStart);
			renderMeshInfoList[renderMeshIndex] = new RenderMeshInfo
			{
				flag = (renderMeshInfo.flag | 0x3000000),
				renderSharedMeshIndex = renderMeshInfo.renderSharedMeshIndex,
				sharedRenderMeshVertexStartIndex = renderMeshInfo.sharedRenderMeshVertexStartIndex,
				meshUseCount = renderMeshInfo.meshUseCount,
				childMeshVertexStartIndex = renderMeshInfo.childMeshVertexStartIndex,
				childMeshWeightStartIndex = renderMeshInfo.childMeshWeightStartIndex,
				virtualMeshVertexStartIndex = renderMeshInfo.virtualMeshVertexStartIndex,
				sharedVirtualMeshVertexStartIndex = renderMeshInfo.sharedVirtualMeshVertexStartIndex,
				linkMeshCount = renderMeshInfo.linkMeshCount,
				vertexChunk = renderMeshInfo.vertexChunk,
				boneWeightsChunk = renderMeshInfo.boneWeightsChunk,
				transformIndex = renderMeshInfo.transformIndex,
				baseScale = renderMeshInfo.baseScale
			};
			RenderMeshState renderMeshState = renderMeshStateDict[renderMeshIndex];
			uint flag2 = renderMeshState.flag;
			renderMeshState.flag = (uint)((((byte)(renderMeshInfo.flag & 1) != 0 && renderMeshInfo.meshUseCount > 0) ? 1 : 0) & 1) | (flag2 >> 1 << 1);
			RenderMeshState renderMeshState2 = renderMeshStateDict[renderMeshIndex];
			uint flag3 = renderMeshState2.flag;
			renderMeshState2.flag = (flag3 & 0xFF) | (flag3 >> 9 << 9);
		}

		public void UnlinkRenderMesh(int renderMeshIndex, int childMeshVertexStart, int childMeshWeightStart, int virtualMeshVertexStart, int sharedVirtualMeshVertexStart)
		{
			RenderMeshInfo renderMeshInfo = renderMeshInfoList[renderMeshIndex];
			bool flag = renderMeshInfo.RemoveLinkMesh(renderMeshIndex, childMeshVertexStart, childMeshWeightStart, virtualMeshVertexStart, sharedVirtualMeshVertexStart);
			renderMeshInfoList[renderMeshIndex] = new RenderMeshInfo
			{
				flag = (renderMeshInfo.flag | 0x3000000),
				renderSharedMeshIndex = renderMeshInfo.renderSharedMeshIndex,
				sharedRenderMeshVertexStartIndex = renderMeshInfo.sharedRenderMeshVertexStartIndex,
				meshUseCount = renderMeshInfo.meshUseCount,
				childMeshVertexStartIndex = renderMeshInfo.childMeshVertexStartIndex,
				childMeshWeightStartIndex = renderMeshInfo.childMeshWeightStartIndex,
				virtualMeshVertexStartIndex = renderMeshInfo.virtualMeshVertexStartIndex,
				sharedVirtualMeshVertexStartIndex = renderMeshInfo.sharedVirtualMeshVertexStartIndex,
				linkMeshCount = renderMeshInfo.linkMeshCount,
				vertexChunk = renderMeshInfo.vertexChunk,
				boneWeightsChunk = renderMeshInfo.boneWeightsChunk,
				transformIndex = renderMeshInfo.transformIndex,
				baseScale = renderMeshInfo.baseScale
			};
			if (renderMeshStateDict.ContainsKey(renderMeshIndex))
			{
				RenderMeshState renderMeshState = renderMeshStateDict[renderMeshIndex];
				uint flag2 = renderMeshState.flag;
				renderMeshState.flag = (uint)((((byte)(renderMeshInfo.flag & 1) != 0 && renderMeshInfo.meshUseCount > 0) ? 1 : 0) & 1) | (flag2 >> 1 << 1);
				RenderMeshState renderMeshState2 = renderMeshStateDict[renderMeshIndex];
				uint flag3 = renderMeshState2.flag;
				renderMeshState2.flag = (flag3 & 0xFF) | (flag3 >> 9 << 9);
			}
		}

		internal void CopyToRenderMeshLocalPositionData(int renderMeshIndex, global::UnityEngine.Mesh mesh, int bufferIndex)
		{
			RenderMeshState renderMeshState = renderMeshStateDict[renderMeshIndex];
			mesh.SetVertices(renderPosList.ToJobArray(bufferIndex), renderMeshState.VertexChunkStart, renderMeshState.VertexChunkLength, global::UnityEngine.Rendering.MeshUpdateFlags.DontValidateIndices | global::UnityEngine.Rendering.MeshUpdateFlags.DontResetBoneBounds | global::UnityEngine.Rendering.MeshUpdateFlags.DontNotifyMeshUsers | global::UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
		}

		internal void CopyToRenderMeshLocalNormalTangentData(int renderMeshIndex, global::UnityEngine.Mesh mesh, int bufferIndex, bool normal, bool tangent)
		{
			RenderMeshState renderMeshState = renderMeshStateDict[renderMeshIndex];
			uint flag = renderMeshState.flag;
			bool flag2;
			if (((flag >> 1) & 1) << 1 == 0)
			{
				flag2 = ((flag >> 2) & 1) != 0;
			}
			else if (!normal)
			{
				flag2 = ((flag >> 2) & 1) != 0;
			}
			else
			{
				mesh.SetNormals(renderNormalList.ToJobArray(bufferIndex), renderMeshState.VertexChunkStart, renderMeshState.VertexChunkLength, global::UnityEngine.Rendering.MeshUpdateFlags.DontValidateIndices | global::UnityEngine.Rendering.MeshUpdateFlags.DontResetBoneBounds | global::UnityEngine.Rendering.MeshUpdateFlags.DontNotifyMeshUsers | global::UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
				flag2 = ((renderMeshState.flag >> 2) & 1) != 0;
			}
			if (flag2 && tangent)
			{
				mesh.SetTangents(renderTangentList.ToJobArray(bufferIndex), renderMeshState.VertexChunkStart, renderMeshState.VertexChunkLength, global::UnityEngine.Rendering.MeshUpdateFlags.DontValidateIndices | global::UnityEngine.Rendering.MeshUpdateFlags.DontResetBoneBounds | global::UnityEngine.Rendering.MeshUpdateFlags.DontNotifyMeshUsers | global::UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
			}
		}

		internal void CopyToRenderMeshBoneWeightData(int renderMeshIndex, global::UnityEngine.Mesh mesh, global::UnityEngine.Mesh sharedMesh, int bufferIndex)
		{
			RenderMeshState renderMeshState = renderMeshStateDict[renderMeshIndex];
			int boneWeightChunkLength = renderMeshState.BoneWeightChunkLength;
			global::Unity.Collections.NativeArray<global::UnityEngine.BoneWeight1> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<global::UnityEngine.BoneWeight1>(boneWeightChunkLength, global::Unity.Collections.Allocator.Temp);
			renderBoneWeightList.ToJobArray(bufferIndex).CopyToFast(renderMeshState.BoneWeightChunkStart, nativeArray);
			mesh.SetBoneWeights(sharedMesh.GetBonesPerVertex(), nativeArray);
			nativeArray.Dispose();
		}

		internal void CopyToRenderMeshWorldData(int renderMeshIndex, global::UnityEngine.Transform target, global::UnityEngine.Vector3[] vertices, global::UnityEngine.Vector3[] normals, global::UnityEngine.Vector3[] tangents)
		{
			RenderMeshInfo renderMeshInfo = renderMeshInfoList[renderMeshIndex];
			renderPosList.ToJobArray().CopyToFast(renderMeshInfo.vertexChunk.startIndex, vertices);
			renderNormalList.ToJobArray().CopyToFast(renderMeshInfo.vertexChunk.startIndex, normals);
			global::UnityEngine.Vector4[] array = new global::UnityEngine.Vector4[renderMeshInfo.vertexChunk.dataLength];
			renderTangentList.ToJobArray().CopyToFast(renderMeshInfo.vertexChunk.startIndex, array);
			if (renderMeshInfo.vertexChunk.dataLength < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				if ((uint)num >= (uint)vertices.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (target is null)
				{
					throw new global::System.NullReferenceException();
				}
				vertices[(nint)num] = target.TransformPoint(vertices[(nint)num]);
				normals[(nint)num] = target.InverseTransformDirection(normals[(nint)num]);
				float x = array[(nint)num].x;
				float y = array[(nint)num].y;
				float z = array[(nint)num].z;
				tangents[(nint)num] = target.InverseTransformDirection(new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				});
				if ((uint)renderMeshInfo.vertexChunk.dataLength == num + 1L)
				{
					break;
				}
				num++;
			}
		}

		internal global::System.Collections.Generic.List<int> GetVertexUseList(int renderMeshIndex)
		{
			RenderMeshInfo renderMeshInfo = renderMeshInfoList[renderMeshIndex];
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>(renderMeshInfo.vertexChunk.dataLength);
			if (renderMeshInfo.vertexChunk.dataLength >= 1)
			{
				int startIndex = renderMeshInfo.vertexChunk.startIndex;
				int num = renderMeshInfo.vertexChunk.dataLength;
				int num2 = startIndex;
				while (true)
				{
					list.Add(((renderVertexFlagList[num2] >> 16 != 0) ? 1 : 0) & 1);
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
				}
				return list;
			}
			return list;
		}

		internal void SetDelayedCalculatedFlag()
		{
			foreach (BaseMeshDeformer item in renderMeshSet)
			{
				if (item.Parent.IsCalculate)
				{
					RenderMeshState renderMeshState = renderMeshStateDict[item.MeshIndex];
					renderMeshState.flag |= 0x100;
				}
			}
		}

		internal void ClearWritingList()
		{
			global::System.Collections.Generic.List<global::MagicaCloth.RenderMeshDeformer> list = normalWriteList;
			int count = list.Count;
			list.Clear();
		}

		internal void MeshCalculation(int bufferIndex)
		{
			foreach (BaseMeshDeformer item in renderMeshSet)
			{
				if (item != null)
				{
					if (!(item is RenderMeshDeformer))
					{
						throw new global::System.NullReferenceException();
					}
					RenderMeshDeformer renderMeshDeformer = item as RenderMeshDeformer;
					renderMeshDeformer.MeshCalculation(bufferIndex);
					if (renderMeshDeformer.IsWriteMeshPosition || renderMeshDeformer.IsWriteMeshBoneWeight)
					{
						normalWriteList.Add(renderMeshDeformer);
					}
				}
			}
		}

		internal void NormalWriting(int bufferIndex)
		{
			foreach (RenderMeshDeformer normalWrite in normalWriteList)
			{
				normalWrite.NormalWriting(bufferIndex);
			}
			global::System.Collections.Generic.List<global::MagicaCloth.RenderMeshDeformer> list = normalWriteList;
			int count = list.Count;
			list.Clear();
		}
	}
}
