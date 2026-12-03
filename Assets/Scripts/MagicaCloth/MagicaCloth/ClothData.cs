using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	[global::System.SerializableAttribute]
	public class ClothData : ShareDataObject
	{
		internal class RestoreDistanceWork
		{
			public uint vertexPair;

			public float dist;
		}

		private class PenetrationBone
		{
			public global::UnityEngine.Transform bone;

			public global::UnityEngine.Transform childBone;
		}

		private class PenetrationWork
		{
			public global::UnityEngine.Transform bone;

			public global::UnityEngine.Transform childBone;

			public int boneIndex;

			public float distance;

			public float weight;
		}

		private class VertexInfo
		{
			public int vertexIndex;

			public int parentVertexIndex = -1;

			public global::System.Collections.Generic.List<int> childVertexList = new global::System.Collections.Generic.List<int>();

			public VertexInfo parentInfo;

			public global::System.Collections.Generic.List<global::MagicaCloth.ClothData.VertexInfo> childInfoList = new global::System.Collections.Generic.List<global::MagicaCloth.ClothData.VertexInfo>();
		}

		private const int DATA_VERSION = 5;

		public const uint VertexFlag_End = 65536u;

		public const uint VertexFlag_TriangleRotation = 131072u;

		public ClothParams.Algorithm triangleBendAlgorithm;

		public ClothParams.Algorithm restoreRotationAlgorithm;

		public ClothParams.Algorithm clampRotationAlgorithm;

		public global::System.Collections.Generic.List<int> useVertexList = new global::System.Collections.Generic.List<int>();

		public global::System.Collections.Generic.List<int> selectionData = new global::System.Collections.Generic.List<int>();

		public uint maxLevel;

		public global::System.Collections.Generic.List<uint> vertexFlagLevelList = new global::System.Collections.Generic.List<uint>();

		public global::System.Collections.Generic.List<float> vertexDepthList = new global::System.Collections.Generic.List<float>();

		public global::System.Collections.Generic.List<int> rootList = new global::System.Collections.Generic.List<int>();

		public global::System.Collections.Generic.List<int> parentList = new global::System.Collections.Generic.List<int>();

		public RestoreDistanceConstraint.RestoreDistanceData[] structDistanceDataList;

		public ReferenceDataIndex[] structDistanceReferenceList;

		public RestoreDistanceConstraint.RestoreDistanceData[] bendDistanceDataList;

		public ReferenceDataIndex[] bendDistanceReferenceList;

		public RestoreDistanceConstraint.RestoreDistanceData[] nearDistanceDataList;

		public ReferenceDataIndex[] nearDistanceReferenceList;

		public ClampDistanceConstraint.ClampDistanceData[] rootDistanceDataList;

		public ReferenceDataIndex[] rootDistanceReferenceList;

		public ClampDistance2Constraint.ClampDistance2Data[] clampDistance2DataList;

		public ClampDistance2Constraint.ClampDistance2RootInfo[] clampDistance2RootInfoList;

		public RestoreRotationConstraint.RotationData[] restoreRotationDataList;

		public ReferenceDataIndex[] restoreRotationReferenceList;

		public ClampRotationConstraint.ClampRotationData[] clampRotationDataList;

		public ClampRotationConstraint.ClampRotationRootInfo[] clampRotationRootInfoList;

		public CompositeRotationConstraint.RotationData[] compositeRotationDataList;

		public CompositeRotationConstraint.RootInfo[] compositeRotationRootInfoList;

		public TwistConstraint.TwistData[] twistDataList;

		public ReferenceDataIndex[] twistReferenceList;

		public AdjustRotationWorker.AdjustRotationData[] adjustRotationDataList;

		public TriangleBendConstraint.TriangleBendData[] triangleBendDataList;

		public ReferenceDataIndex[] triangleBendReferenceList;

		public int triangleBendWriteBufferCount;

		public VolumeConstraint.VolumeData[] volumeDataList;

		public ReferenceDataIndex[] volumeReferenceList;

		public int volumeWriteBufferCount;

		public LineWorker.LineRotationData[] lineRotationDataList;

		public LineWorker.LineRotationRootInfo[] lineRotationRootInfoList;

		public TriangleWorker.TriangleRotationData[] triangleRotationDataList;

		public int[] triangleRotationIndexList;

		public EdgeCollisionConstraint.EdgeCollisionData[] edgeCollisionDataList;

		public ReferenceDataIndex[] edgeCollisionReferenceList;

		public int edgeCollisionWriteBufferCount;

		public PenetrationConstraint.PenetrationData[] penetrationDataList;

		public ReferenceDataIndex[] penetrationReferenceList;

		public global::Unity.Mathematics.float3[] penetrationDirectionDataList;

		public ClothParams.PenetrationMode penetrationMode;

		public BaseSkinningWorker.BaseSkinningData[] baseSkinningDataList;

		public global::Unity.Mathematics.float4x4[] baseSkinningBindPoseList;

		public global::UnityEngine.Vector3 initScale;

		public int VertexUseCount => useVertexList.Count;

		public int StructDistanceConstraintCount => structDistanceDataList?.Length ?? 0;

		public int BendDistanceConstraintCount => bendDistanceDataList?.Length ?? 0;

		public int NearDistanceConstraintCount => nearDistanceDataList?.Length ?? 0;

		public int ClampDistanceConstraintCount => rootDistanceDataList?.Length ?? 0;

		public int ClampDistance2ConstraintCount => clampDistance2DataList?.Length ?? 0;

		public int RestoreRotationConstraintCount => restoreRotationDataList?.Length ?? 0;

		public int ClampRotationConstraintDataCount => clampRotationDataList?.Length ?? 0;

		public int ClampRotationConstraintRootCount => clampRotationRootInfoList?.Length ?? 0;

		public int AdjustRotationConstraintCount => adjustRotationDataList?.Length ?? 0;

		public int CompositeRotationCount => compositeRotationDataList?.Length ?? 0;

		public int TwistConstraintCount => twistDataList?.Length ?? 0;

		public int TriangleBendConstraintCount => triangleBendDataList?.Length ?? 0;

		public int EdgeCollisionConstraintCount => edgeCollisionDataList?.Length ?? 0;

		public int VolumeConstraintCount => volumeDataList?.Length ?? 0;

		public int LineRotationWorkerCount => lineRotationDataList?.Length ?? 0;

		public int TriangleRotationWorkerCount => triangleRotationDataList?.Length ?? 0;

		public int PenetrationCount
		{
			get
			{
				PenetrationConstraint.PenetrationData[] array = penetrationDataList;
				if (array != null)
				{
					int num = array.Length;
					if (num != 0)
					{
						return num;
					}
				}
				return penetrationDirectionDataList?.Length ?? 0;
			}
		}

		public int BaseSkinningCount => baseSkinningDataList?.Length ?? 0;

		public override int GetDataHash()
		{
			int num = triangleBendAlgorithm.GetDataHash();
			return restoreRotationAlgorithm.GetDataHash() + num + clampRotationAlgorithm.GetDataHash() + VertexUseCount.GetDataHash() + selectionData.Count.GetDataHash() + maxLevel.GetDataHash() + vertexFlagLevelList.Count.GetDataHash() + vertexDepthList.Count.GetDataHash() + rootList.Count.GetDataHash() + parentList.Count.GetDataHash() + (structDistanceDataList?.Length ?? 0).GetDataHash() + (bendDistanceDataList?.Length ?? 0).GetDataHash() + (nearDistanceDataList?.Length ?? 0).GetDataHash() + (rootDistanceDataList?.Length ?? 0).GetDataHash() + (clampDistance2DataList?.Length ?? 0).GetDataHash() + (restoreRotationDataList?.Length ?? 0).GetDataHash() + (clampRotationDataList?.Length ?? 0).GetDataHash() + (adjustRotationDataList?.Length ?? 0).GetDataHash() + (triangleBendDataList?.Length ?? 0).GetDataHash() + (volumeDataList?.Length ?? 0).GetDataHash() + (lineRotationDataList?.Length ?? 0).GetDataHash() + (twistDataList?.Length ?? 0).GetDataHash() + initScale.GetDataHash();
		}

		public int GetClampRotationCount()
		{
			return clampRotationAlgorithm switch
			{
				ClothParams.Algorithm.Algorithm_1 => clampRotationDataList?.Length ?? 0, 
				ClothParams.Algorithm.Algorithm_2 => compositeRotationDataList?.Length ?? 0, 
				_ => 0, 
			};
		}

		public int GetRestoreRotationCount()
		{
			return restoreRotationAlgorithm switch
			{
				ClothParams.Algorithm.Algorithm_1 => restoreRotationDataList?.Length ?? 0, 
				ClothParams.Algorithm.Algorithm_2 => compositeRotationDataList?.Length ?? 0, 
				_ => 0, 
			};
		}

		public bool IsInvalidVertex(int vindex)
		{
			return selectionData[vindex] == 0;
		}

		public bool IsFixedVertex(int vindex)
		{
			return selectionData[vindex] == 2;
		}

		public bool IsMoveVertex(int vindex)
		{
			return selectionData[vindex] == 1;
		}

		public bool IsExtendVertex(int vindex)
		{
			return selectionData[vindex] == 3;
		}

		public bool IsLastLevel(int vindex)
		{
			return IsFlag(vindex, 65536u);
		}

		public bool IsFlag(int vindex, uint flag)
		{
			return (vertexFlagLevelList[vindex] & flag) != 0;
		}

		public void SetFlag(int vindex, uint flag)
		{
			global::System.Collections.Generic.List<uint> list = vertexFlagLevelList;
			list[vindex] |= flag;
		}

		public int GetLevel(int vindex)
		{
			return (int)(vertexFlagLevelList[vindex] & 0xFFFF);
		}

		public override int GetVersion()
		{
			return 5;
		}

		public override Define.Error VerifyData()
		{
			if (dataHash != 0)
			{
				int vertexUseCount = VertexUseCount;
				if (vertexUseCount != 0)
				{
					int count = selectionData.Count;
					if (count == 0)
					{
						return Define.Error.SelectionDataCountMismatch;
					}
					if (count != vertexUseCount)
					{
						return Define.Error.SelectionDataCountMismatch;
					}
					int count2 = vertexFlagLevelList.Count;
					if (count2 == 0)
					{
						return Define.Error.VertexCountMismatch;
					}
					if (count2 != vertexUseCount)
					{
						return Define.Error.VertexCountMismatch;
					}
					int count3 = vertexDepthList.Count;
					if (count3 == 0)
					{
						return Define.Error.VertexCountMismatch;
					}
					if (count3 != vertexUseCount)
					{
						return Define.Error.VertexCountMismatch;
					}
					int count4 = rootList.Count;
					if (count4 == 0)
					{
						return Define.Error.RootListCountMismatch;
					}
					return (count4 != vertexUseCount) ? Define.Error.RootListCountMismatch : Define.Error.None;
				}
				return Define.Error.VertexUseCountZero;
			}
			return Define.Error.InvalidDataHash;
		}

		public void CreateData(PhysicsTeam team, ClothParams clothParams, PhysicsTeamData teamData, MeshData meshData, IEditorMesh editMesh, global::System.Collections.Generic.List<int> selData, global::System.Action<global::System.Collections.Generic.List<int>, global::System.Collections.Generic.List<int>, global::System.Collections.Generic.List<global::UnityEngine.Vector3>, global::System.Collections.Generic.List<global::UnityEngine.Vector3>, global::System.Collections.Generic.List<global::UnityEngine.Vector3>, global::System.Collections.Generic.List<int>, global::System.Collections.Generic.List<int>> extensionAction = null)
		{
			int num = editMesh.GetEditorPositionNormalTangent(out var wposList, out var wnorList, out var wtanList);
			global::System.Collections.Generic.List<int> editorTriangleList = editMesh.GetEditorTriangleList();
			global::System.Collections.Generic.List<int> editorLineList = editMesh.GetEditorLineList();
			useVertexList.Clear();
			if (num >= 1)
			{
				int num2 = 0;
				while (true)
				{
					if (selData[num2] != 0)
					{
						useVertexList.Add(num2);
						selectionData.Add(selData[num2]);
					}
					if (num == num2 + 1)
					{
						break;
					}
					num2++;
				}
			}
			if (extensionAction != null)
			{
				extensionAction(useVertexList, selectionData, wposList, wnorList, wtanList, editorTriangleList, editorLineList);
				num = wposList.Count;
			}
			clampRotationAlgorithm = (restoreRotationAlgorithm = (triangleBendAlgorithm = clothParams.AlgorithmType));
			CreateVertexData(num, editorLineList, editorTriangleList);
			CreateConstraintData(team, clothParams, teamData, num, wposList, wnorList, wtanList, editorLineList, editorTriangleList);
			CreateVerifyData();
		}

		private void CreateVertexData(int vertexCount, global::System.Collections.Generic.List<int> lineList, global::System.Collections.Generic.List<int> triangleList)
		{
			vertexDepthList.Clear();
			vertexFlagLevelList.Clear();
			maxLevel = 0u;
			if (vertexCount == 0)
			{
				return;
			}
			float[] array = new float[vertexCount];
			uint[] array2 = new uint[vertexCount];
			global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<int>> triangleToVertexLinkList = MeshUtility.GetTriangleToVertexLinkList(vertexCount, lineList, triangleList);
			global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
			if (vertexCount >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					int num3 = useVertexList.IndexOf(num);
					if ((uint)num3 >> 31 << 31 == 0 && !IsInvalidVertex(num3) && !IsExtendVertex(num3))
					{
						if (IsFixedVertex(num3))
						{
							bool flag = hashSet.Add(num);
							array2[(nint)num2] = 1u;
						}
					}
					else
					{
						bool flag2 = hashSet.Add(num);
					}
					if ((uint)vertexCount == num2 + 1L)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			int num4;
			global::System.Collections.Generic.List<int>.Enumerator enumerator2;
			if (vertexCount >= 1)
			{
				num4 = 1;
				while (true)
				{
					int num5 = 0;
					long num6 = 0L;
					int num7 = 0;
					while (true)
					{
						if (!hashSet.Contains(num5))
						{
							foreach (int item in triangleToVertexLinkList[num5])
							{
								if (array2[item] != (uint)num4)
								{
									continue;
								}
								array2[(nint)num6] = (uint)(num4 + 1);
								bool flag3 = hashSet.Add(num5);
								num7++;
								break;
							}
						}
						if (num6 + 1L == (uint)vertexCount)
						{
							break;
						}
						num5++;
						num6++;
					}
					if (num7 >= 1)
					{
						if (vertexCount > 0)
						{
							num4++;
							continue;
						}
						num4++;
						enumerator2 = useVertexList.GetEnumerator();
						break;
					}
					if ((uint)num4 < 2u)
					{
						enumerator2 = useVertexList.GetEnumerator();
						break;
					}
					if (vertexCount < 1)
					{
						enumerator2 = useVertexList.GetEnumerator();
						break;
					}
					long num8 = 0L;
					while (true)
					{
						uint num9 = array2[(nint)num8];
						if (num9 != 0)
						{
							nint num10 = (nint)num8;
							float num11 = (float)(num9 + uint.MaxValue) / (float)(uint)(num4 + -1);
							float num12 = 1f;
							float num13 = num11;
							uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
							uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
							array[num10] = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 < num12)) ? num12 : num13))))));
						}
						if ((uint)vertexCount == num8 + 1L)
						{
							break;
						}
						num8++;
					}
					enumerator2 = useVertexList.GetEnumerator();
					break;
				}
			}
			else
			{
				num4 = 1;
				enumerator2 = useVertexList.GetEnumerator();
			}
			try
			{
				while (enumerator2.MoveNext())
				{
					int current = enumerator2.Current;
					int num16 = array.Length;
					vertexDepthList.Add(array[current]);
					int num17 = array2.Length;
					vertexFlagLevelList.Add(array2[current]);
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
			maxLevel = (uint)num4;
		}

		private void CreateConstraintData(PhysicsTeam team, ClothParams clothParams, PhysicsTeamData teamData, int vertexCount, global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, global::System.Collections.Generic.List<global::UnityEngine.Vector3> wtanList, global::System.Collections.Generic.List<int> lineList, global::System.Collections.Generic.List<int> triangleList)
		{
			parentList.Clear();
			rootList.Clear();
			structDistanceDataList = null;
			structDistanceReferenceList = null;
			bendDistanceDataList = null;
			bendDistanceReferenceList = null;
			nearDistanceDataList = null;
			nearDistanceReferenceList = null;
			rootDistanceDataList = null;
			rootDistanceReferenceList = null;
			restoreRotationDataList = null;
			restoreRotationReferenceList = null;
			adjustRotationDataList = null;
			triangleBendDataList = null;
			triangleBendReferenceList = null;
			triangleBendWriteBufferCount = 0;
			volumeDataList = null;
			volumeReferenceList = null;
			volumeWriteBufferCount = 0;
			clampRotationDataList = null;
			clampRotationRootInfoList = null;
			lineRotationDataList = null;
			lineRotationRootInfoList = null;
			triangleRotationDataList = null;
			triangleRotationIndexList = null;
			edgeCollisionDataList = null;
			edgeCollisionReferenceList = null;
			edgeCollisionWriteBufferCount = 0;
			twistDataList = null;
			compositeRotationDataList = null;
			compositeRotationRootInfoList = null;
			penetrationDataList = null;
			penetrationReferenceList = null;
			penetrationDirectionDataList = null;
			if (vertexCount == 0)
			{
				return;
			}
			initScale = ((!clothParams.GetInfluenceTarget()) ? team.transform : clothParams.GetInfluenceTarget()).lossyScale;
			global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<int>> triangleToVertexLinkList = MeshUtility.GetTriangleToVertexLinkList(vertexCount, lineList, triangleList);
			global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<int>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<int>>();
			global::System.Collections.Generic.List<int> list2 = useVertexList;
			for (int num = 0; num < list2.Count; num++)
			{
				int index = list2[num];
				global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
				foreach (int item6 in triangleToVertexLinkList[index])
				{
					int num2 = useVertexList.IndexOf(item6);
					if ((uint)num2 >> 31 << 31 == 0)
					{
						bool flag = hashSet.Add(num2);
					}
				}
				list.Add(hashSet);
				list2 = useVertexList;
			}
			global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<int>> vlink;
			if (team is null)
			{
				vlink = triangleToVertexLinkList;
			}
			else if (!(team is MagicaBoneCloth))
			{
				vlink = triangleToVertexLinkList;
			}
			else
			{
				MagicaBoneCloth magicaBoneCloth = team as MagicaBoneCloth;
				vlink = MeshUtility.GetTriangleToVertexLinkList(vertexCount, lineList, null);
			}
			parentList = GetUseParentVertexList(vertexCount, vlink, wposList, vertexDepthList);
			global::System.Collections.Generic.List<int> list3 = useVertexList;
			int num3 = 0;
			global::System.Collections.Generic.List<int> list4;
			while (true)
			{
				int count = list3.Count;
				list4 = parentList;
				if (num3 >= count)
				{
					break;
				}
				if (!list4.Contains(num3) && selectionData[num3] != 3)
				{
					SetFlag(num3, 65536u);
				}
				list3 = useVertexList;
				num3++;
			}
			rootList = GetUseRootVertexList(list4);
			global::System.Collections.Generic.List<float> meshVertexDepthList = GetMeshVertexDepthList(vertexCount, vertexDepthList);
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>> useRootLineList = GetUseRootLineList(parentList);
			global::System.Collections.Generic.List<global::MagicaCloth.RestoreDistanceConstraint.RestoreDistanceData> list5 = new global::System.Collections.Generic.List<global::MagicaCloth.RestoreDistanceConstraint.RestoreDistanceData>();
			global::System.Collections.Generic.HashSet<uint> hashSet2 = new global::System.Collections.Generic.HashSet<uint>();
			global::System.Collections.Generic.List<int> list6 = useVertexList;
			int num4 = 0;
			short num5 = 0;
			while (num4 < list6.Count)
			{
				if (!IsInvalidVertex(num4) && !IsExtendVertex(num4))
				{
					int index2 = useVertexList[num4];
					foreach (int item7 in triangleToVertexLinkList[index2])
					{
						int num6 = useVertexList.IndexOf(item7);
						if ((uint)num6 >> 31 << 31 == 0 && !IsInvalidVertex(num6) && !IsExtendVertex(num6) && ((!IsFixedVertex(num4) && !IsExtendVertex(num4)) || (!IsFixedVertex(num6) && !IsExtendVertex(num6))))
						{
							uint item = DataUtility.PackPair(num4, num6);
							if (!hashSet2.Contains(item))
							{
								global::UnityEngine.Vector3 vector = wposList[index2];
								global::UnityEngine.Vector3 vector2 = wposList[item7];
								list5.Add(new RestoreDistanceConstraint.RestoreDistanceData
								{
									vertexIndex = (ushort)num5,
									targetVertexIndex = (ushort)(num6 & 0xFFFF),
									length = (float)global::System.Math.Sqrt((vector.z - vector2.z) * (vector.z - vector2.z) + ((vector.x - vector2.x) * (vector.x - vector2.x) + (vector.y - vector2.y) * (vector.y - vector2.y)))
								});
								list5.Add(new RestoreDistanceConstraint.RestoreDistanceData
								{
									vertexIndex = (ushort)(num6 & 0xFFFF),
									targetVertexIndex = (ushort)num5,
									length = (float)global::System.Math.Sqrt((vector.z - vector2.z) * (vector.z - vector2.z) + ((vector.x - vector2.x) * (vector.x - vector2.x) + (vector.y - vector2.y) * (vector.y - vector2.y)))
								});
								bool flag2 = hashSet2.Add(item);
							}
						}
					}
				}
				list6 = useVertexList;
				num4++;
				num5 = (short)((ushort)num5 + (ushort)1);
			}
			if (list5.Count >= 1)
			{
				ReferenceDataBuilder<RestoreDistanceConstraint.RestoreDistanceData> referenceDataBuilder = new ReferenceDataBuilder<RestoreDistanceConstraint.RestoreDistanceData>();
				referenceDataBuilder.Init(useVertexList.Count);
				foreach (RestoreDistanceConstraint.RestoreDistanceData item8 in list5)
				{
					referenceDataBuilder.AddData(data: item8, indexes: new int[1] { item8.vertexIndex });
				}
				(global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>, global::System.Collections.Generic.List<global::MagicaCloth.RestoreDistanceConstraint.RestoreDistanceData>) directReferenceData = referenceDataBuilder.GetDirectReferenceData();
				structDistanceDataList = directReferenceData.Item2.ToArray();
				structDistanceReferenceList = directReferenceData.Item1.ToArray();
			}
			if (clothParams.UseBendDistance)
			{
				list5.Clear();
				global::System.Collections.Generic.List<int> list7 = useVertexList;
				for (int num7 = 0; num7 < list7.Count; num7++)
				{
					if (!IsInvalidVertex(num7) && !IsExtendVertex(num7))
					{
						int index3 = useVertexList[num7];
						global::UnityEngine.Vector3 vector3 = wposList[index3];
						global::System.Collections.Generic.List<global::MagicaCloth.ClothData.RestoreDistanceWork> list8 = new global::System.Collections.Generic.List<global::MagicaCloth.ClothData.RestoreDistanceWork>();
						global::System.Collections.Generic.List<int> list9 = new global::System.Collections.Generic.List<int>(triangleToVertexLinkList[index3]);
						if (list9.Count + -1 >= 1)
						{
							int num8 = 0;
							while (true)
							{
								int num9 = list9[num8];
								int num10 = useVertexList.IndexOf(num9);
								if ((uint)num10 >> 31 << 31 == 0 && !IsInvalidVertex(num10) && !IsExtendVertex(num10))
								{
									int count2 = list9.Count;
									for (int num11 = num8 + 1; num11 < count2; num11++)
									{
										int num12 = list9[num11];
										int num13 = useVertexList.IndexOf(num12);
										if ((uint)num13 >> 31 << 31 == 0 && !IsInvalidVertex(num13) && !IsExtendVertex(num13) && ((!IsFixedVertex(num10) && !IsExtendVertex(num10)) || (!IsFixedVertex(num13) && !IsExtendVertex(num13))))
										{
											uint vertexPair = DataUtility.PackPair(num10, num13);
											RestoreDistanceWork restoreDistanceWork = new RestoreDistanceWork();
											restoreDistanceWork.vertexPair = vertexPair;
											global::UnityEngine.Vector3 vector4 = wposList[num9];
											global::UnityEngine.Vector3 vector5 = wposList[num12];
											global::Unity.Mathematics.float3 float5 = vector3;
											global::Unity.Mathematics.float3 float6 = vector4;
											global::Unity.Mathematics.float3 float7 = vector5;
											global::Unity.Mathematics.float3 float8 = vector3;
											restoreDistanceWork.dist = (float)global::System.Math.Sqrt((float6.z + (float7.z - float6.z) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) : 0f) - float8.z) * (float6.z + (float7.z - float6.z) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) : 0f) - float8.z) + ((float6.x + (float7.x - float6.x) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) : 0f) - float8.x) * (float6.x + (float7.x - float6.x) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) : 0f) - float8.x) + (float6.y + (float7.y - float6.y) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) : 0f) - float8.y) * (float6.y + (float7.y - float6.y) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) : 0f) - float8.y)));
											list8.Add(restoreDistanceWork);
										}
										count2 = list9.Count;
									}
								}
								if (num8 + 1 >= list9.Count + -1)
								{
									break;
								}
								num8++;
							}
						}
						list8.Sort((RestoreDistanceWork a, RestoreDistanceWork b) => (!(a.dist < b.dist)) ? 1 : (-1));
						if (list8.Count >= 1)
						{
							for (int num14 = 0; num14 < clothParams.BendDistanceMaxCount; num14++)
							{
								RestoreDistanceWork restoreDistanceWork2 = list8[num14];
								if (!hashSet2.Contains(restoreDistanceWork2.vertexPair))
								{
									DataUtility.UnpackPair(restoreDistanceWork2.vertexPair, out var v, out var v2);
									int index4 = useVertexList[v];
									int index5 = useVertexList[v2];
									global::UnityEngine.Vector3 vector6 = wposList[index4];
									global::UnityEngine.Vector3 vector7 = wposList[index5];
									list5.Add(new RestoreDistanceConstraint.RestoreDistanceData
									{
										vertexIndex = (ushort)(v & 0xFFFF),
										targetVertexIndex = (ushort)(v2 & 0xFFFF),
										length = (float)global::System.Math.Sqrt((vector6.z - vector7.z) * (vector6.z - vector7.z) + ((vector6.x - vector7.x) * (vector6.x - vector7.x) + (vector6.y - vector7.y) * (vector6.y - vector7.y)))
									});
									list5.Add(new RestoreDistanceConstraint.RestoreDistanceData
									{
										vertexIndex = (ushort)(v2 & 0xFFFF),
										targetVertexIndex = (ushort)(v & 0xFFFF),
										length = (float)global::System.Math.Sqrt((vector6.z - vector7.z) * (vector6.z - vector7.z) + ((vector6.x - vector7.x) * (vector6.x - vector7.x) + (vector6.y - vector7.y) * (vector6.y - vector7.y)))
									});
									bool flag3 = hashSet2.Add(restoreDistanceWork2.vertexPair);
								}
								if (num14 + 1 >= list8.Count)
								{
									break;
								}
							}
						}
					}
					list7 = useVertexList;
				}
				if (list5.Count >= 1)
				{
					ReferenceDataBuilder<RestoreDistanceConstraint.RestoreDistanceData> referenceDataBuilder2 = new ReferenceDataBuilder<RestoreDistanceConstraint.RestoreDistanceData>();
					referenceDataBuilder2.Init(useVertexList.Count);
					foreach (RestoreDistanceConstraint.RestoreDistanceData item9 in list5)
					{
						referenceDataBuilder2.AddData(data: item9, indexes: new int[1] { item9.vertexIndex });
					}
					(global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>, global::System.Collections.Generic.List<global::MagicaCloth.RestoreDistanceConstraint.RestoreDistanceData>) directReferenceData2 = referenceDataBuilder2.GetDirectReferenceData();
					bendDistanceDataList = directReferenceData2.Item2.ToArray();
					bendDistanceReferenceList = directReferenceData2.Item1.ToArray();
				}
			}
			if (clothParams.UseNearDistance)
			{
				list5.Clear();
				global::System.Collections.Generic.List<int> list10 = useVertexList;
				for (int num15 = 0; num15 < list10.Count; num15++)
				{
					if (IsMoveVertex(num15))
					{
						global::UnityEngine.Vector3 vector8 = wposList[useVertexList[num15]];
						float num16 = vertexDepthList[num15];
						if (!(vertexDepthList[num15] > clothParams.NearDistanceMaxDepth))
						{
							global::System.Collections.Generic.List<global::MagicaCloth.ClothData.RestoreDistanceWork> list11 = new global::System.Collections.Generic.List<global::MagicaCloth.ClothData.RestoreDistanceWork>();
							global::System.Collections.Generic.HashSet<int> hashSet3 = list[num15];
							global::System.Collections.Generic.List<int> list12 = useVertexList;
							for (int num17 = 0; num17 < list12.Count; num17++)
							{
								if (num15 != num17 && !hashSet3.Contains(num17) && !(vertexDepthList[num17] > clothParams.NearDistanceMaxDepth))
								{
									uint num18 = DataUtility.PackPair(num15, num17);
									if (!hashSet2.Contains(num18))
									{
										global::UnityEngine.Vector3 vector9 = wposList[useVertexList[num17]];
										global::System.Collections.Generic.List<float> list13 = vertexDepthList;
										float num19 = clothParams.GetNearDistanceLength().Evaluate(list13[num15]);
										if ((float)global::System.Math.Sqrt((vector8.z - vector9.z) * (vector8.z - vector9.z) + ((vector8.x - vector9.x) * (vector8.x - vector9.x) + (vector8.y - vector9.y) * (vector8.y - vector9.y))) <= num19)
										{
											RestoreDistanceWork restoreDistanceWork3 = new RestoreDistanceWork();
											restoreDistanceWork3.vertexPair = num18;
											restoreDistanceWork3.dist = (float)global::System.Math.Sqrt((vector8.z - vector9.z) * (vector8.z - vector9.z) + ((vector8.x - vector9.x) * (vector8.x - vector9.x) + (vector8.y - vector9.y) * (vector8.y - vector9.y)));
											list11.Add(restoreDistanceWork3);
										}
									}
								}
								list12 = useVertexList;
							}
							list11.Sort((RestoreDistanceWork a, RestoreDistanceWork b) => (!(a.dist < b.dist)) ? 1 : (-1));
							if (list11.Count >= 1)
							{
								for (int num20 = 0; num20 < clothParams.NearDistanceMaxCount; num20++)
								{
									RestoreDistanceWork restoreDistanceWork4 = list11[num20];
									if (!hashSet2.Contains(restoreDistanceWork4.vertexPair))
									{
										DataUtility.UnpackPair(restoreDistanceWork4.vertexPair, out var v3, out var v4);
										float dist = restoreDistanceWork4.dist;
										list5.Add(new RestoreDistanceConstraint.RestoreDistanceData
										{
											vertexIndex = (ushort)(v3 & 0xFFFF),
											targetVertexIndex = (ushort)(v4 & 0xFFFF),
											length = dist
										});
										float dist2 = restoreDistanceWork4.dist;
										list5.Add(new RestoreDistanceConstraint.RestoreDistanceData
										{
											vertexIndex = (ushort)(v4 & 0xFFFF),
											targetVertexIndex = (ushort)(v3 & 0xFFFF),
											length = dist2
										});
										bool flag4 = hashSet2.Add(restoreDistanceWork4.vertexPair);
									}
									if (num20 + 1 >= list11.Count)
									{
										break;
									}
								}
							}
						}
					}
					list10 = useVertexList;
				}
				if (list5.Count >= 1)
				{
					ReferenceDataBuilder<RestoreDistanceConstraint.RestoreDistanceData> referenceDataBuilder3 = new ReferenceDataBuilder<RestoreDistanceConstraint.RestoreDistanceData>();
					referenceDataBuilder3.Init(useVertexList.Count);
					foreach (RestoreDistanceConstraint.RestoreDistanceData item10 in list5)
					{
						referenceDataBuilder3.AddData(data: item10, indexes: new int[1] { item10.vertexIndex });
					}
					(global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>, global::System.Collections.Generic.List<global::MagicaCloth.RestoreDistanceConstraint.RestoreDistanceData>) directReferenceData3 = referenceDataBuilder3.GetDirectReferenceData();
					nearDistanceDataList = directReferenceData3.Item2.ToArray();
					nearDistanceReferenceList = directReferenceData3.Item1.ToArray();
				}
			}
			global::System.Collections.Generic.List<global::MagicaCloth.ClampDistanceConstraint.ClampDistanceData> list14 = new global::System.Collections.Generic.List<global::MagicaCloth.ClampDistanceConstraint.ClampDistanceData>();
			if (clothParams.UseClampDistanceRatio)
			{
				global::System.Collections.Generic.List<int> list15 = useVertexList;
				int num21 = 0;
				short num22 = 0;
				while (num21 < list15.Count)
				{
					if (!IsInvalidVertex(num21) && IsMoveVertex(num21) && (uint)rootList[num21] >> 31 << 31 == 0)
					{
						int index6 = useVertexList[num21];
						global::System.Collections.Generic.List<int> list16 = rootList;
						int index7 = useVertexList[list16[num21]];
						global::UnityEngine.Vector3 vector10 = wposList[index6];
						global::UnityEngine.Vector3 vector11 = wposList[index7];
						int num23 = rootList[num21];
						list14.Add(new ClampDistanceConstraint.ClampDistanceData
						{
							vertexIndex = (ushort)num22,
							targetVertexIndex = (ushort)(num23 & 0xFFFF),
							length = (float)global::System.Math.Sqrt((vector10.z - vector11.z) * (vector10.z - vector11.z) + ((vector10.x - vector11.x) * (vector10.x - vector11.x) + (vector10.y - vector11.y) * (vector10.y - vector11.y)))
						});
					}
					list15 = useVertexList;
					num21++;
					num22 = (short)((ushort)num22 + (ushort)1);
				}
			}
			if (list14.Count >= 1)
			{
				ReferenceDataBuilder<ClampDistanceConstraint.ClampDistanceData> referenceDataBuilder4 = new ReferenceDataBuilder<ClampDistanceConstraint.ClampDistanceData>();
				referenceDataBuilder4.Init(useVertexList.Count);
				foreach (ClampDistanceConstraint.ClampDistanceData item11 in list14)
				{
					referenceDataBuilder4.AddData(data: item11, indexes: new int[1] { item11.vertexIndex });
				}
				(global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>, global::System.Collections.Generic.List<global::MagicaCloth.ClampDistanceConstraint.ClampDistanceData>) directReferenceData4 = referenceDataBuilder4.GetDirectReferenceData();
				rootDistanceDataList = directReferenceData4.Item2.ToArray();
				rootDistanceReferenceList = directReferenceData4.Item1.ToArray();
			}
			if (restoreRotationAlgorithm == ClothParams.Algorithm.Algorithm_1)
			{
				global::System.Collections.Generic.List<global::MagicaCloth.RestoreRotationConstraint.RotationData> list17 = new global::System.Collections.Generic.List<global::MagicaCloth.RestoreRotationConstraint.RotationData>();
				if (clothParams.UseRestoreRotation)
				{
					global::System.Collections.Generic.List<int> list18 = useVertexList;
					int num24 = 0;
					short num25 = 0;
					while (num24 < list18.Count)
					{
						if (IsMoveVertex(num24))
						{
							int num26 = parentList[num24];
							if ((uint)num26 >> 31 << 31 == 0)
							{
								int index8 = useVertexList[num24];
								int index9 = useVertexList[num26];
								global::UnityEngine.Vector3 vector12 = wposList[index8];
								global::UnityEngine.Vector3 vector13 = wposList[index9];
								global::Unity.Mathematics.float3 float9 = global::UnityEngine.Quaternion.Inverse(global::UnityEngine.Quaternion.LookRotation(wnorList[index9], wtanList[index9])) * new global::UnityEngine.Vector3
								{
									x = vector12.x - vector13.x,
									y = vector12.y - vector13.y,
									z = vector12.z - vector13.z
								};
								list17.Add(new RestoreRotationConstraint.RotationData
								{
									vertexIndex = (ushort)num25,
									targetVertexIndex = (ushort)(num26 & 0xFFFF),
									localPos = 
									{
										x = float9.x,
										y = float9.y,
										z = float9.z
									}
								});
							}
						}
						list18 = useVertexList;
						num24++;
						num25 = (short)((ushort)num25 + (ushort)1);
					}
				}
				if (list17.Count >= 1)
				{
					ReferenceDataBuilder<RestoreRotationConstraint.RotationData> referenceDataBuilder5 = new ReferenceDataBuilder<RestoreRotationConstraint.RotationData>();
					referenceDataBuilder5.Init(useVertexList.Count);
					foreach (RestoreRotationConstraint.RotationData item12 in list17)
					{
						referenceDataBuilder5.AddData(data: item12, indexes: new int[1] { item12.vertexIndex });
					}
					(global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>, global::System.Collections.Generic.List<global::MagicaCloth.RestoreRotationConstraint.RotationData>) directReferenceData5 = referenceDataBuilder5.GetDirectReferenceData();
					restoreRotationDataList = directReferenceData5.Item2.ToArray();
					restoreRotationReferenceList = directReferenceData5.Item1.ToArray();
				}
			}
			ClothParams.Algorithm algorithmType = clothParams.AlgorithmType;
			if (algorithmType == ClothParams.Algorithm.Algorithm_1)
			{
				global::System.Collections.Generic.List<global::MagicaCloth.ClampRotationConstraint.ClampRotationData> list19 = new global::System.Collections.Generic.List<global::MagicaCloth.ClampRotationConstraint.ClampRotationData>();
				global::System.Collections.Generic.List<global::MagicaCloth.ClampRotationConstraint.ClampRotationRootInfo> list20 = new global::System.Collections.Generic.List<global::MagicaCloth.ClampRotationConstraint.ClampRotationRootInfo>();
				if (clothParams.UseClampRotation)
				{
					foreach (global::System.Collections.Generic.List<int> item13 in useRootLineList)
					{
						int count3 = item13.Count;
						if (count3 < 2)
						{
							continue;
						}
						short startIndex = (short)(ushort)list19.Count;
						int num27 = 0;
						while (true)
						{
							int num28 = item13[num27];
							int num29 = parentList[num28];
							float w;
							float z4;
							float y4;
							float x4;
							float z5;
							float y5;
							float x5;
							if ((uint)num29 >> 31 << 31 == 0)
							{
								int index10 = useVertexList[num28];
								int index11 = useVertexList[num29];
								global::UnityEngine.Vector3 vector14 = wposList[index10];
								global::UnityEngine.Vector3 vector15 = wposList[index11];
								float z;
								float y;
								float x;
								if ((float)global::System.Math.Sqrt((vector14.z - vector15.z) * (vector14.z - vector15.z) + ((vector14.x - vector15.x) * (vector14.x - vector15.x) + (vector14.y - vector15.y) * (vector14.y - vector15.y))) > 1E-05f)
								{
									float num30 = (vector14.x - vector15.x) / (float)global::System.Math.Sqrt((vector14.z - vector15.z) * (vector14.z - vector15.z) + ((vector14.x - vector15.x) * (vector14.x - vector15.x) + (vector14.y - vector15.y) * (vector14.y - vector15.y)));
									float num31 = (vector14.y - vector15.y) / (float)global::System.Math.Sqrt((vector14.z - vector15.z) * (vector14.z - vector15.z) + ((vector14.x - vector15.x) * (vector14.x - vector15.x) + (vector14.y - vector15.y) * (vector14.y - vector15.y)));
									z = (vector14.z - vector15.z) / (float)global::System.Math.Sqrt((vector14.z - vector15.z) * (vector14.z - vector15.z) + ((vector14.x - vector15.x) * (vector14.x - vector15.x) + (vector14.y - vector15.y) * (vector14.y - vector15.y)));
									y = num31;
									x = num30;
								}
								else
								{
									x = global::UnityEngine.Vector3.zero.x;
									y = global::UnityEngine.Vector3.zero.y;
									z = global::UnityEngine.Vector3.zero.z;
								}
								global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Inverse(global::UnityEngine.Quaternion.LookRotation(wnorList[index11], wtanList[index11]));
								global::UnityEngine.Vector3 vector16 = quaternion2 * new global::UnityEngine.Vector3
								{
									x = x,
									y = y,
									z = z
								};
								global::UnityEngine.Quaternion quaternion3 = global::UnityEngine.Quaternion.LookRotation(wnorList[index10], wtanList[index10]);
								global::Unity.Mathematics.float3 float10 = vector16;
								global::Unity.Mathematics.quaternion quaternion4 = new global::UnityEngine.Quaternion
								{
									x = quaternion2.y * quaternion3.z + (quaternion2.w * quaternion3.x + quaternion2.x * quaternion3.w) - quaternion2.z * quaternion3.y,
									y = quaternion2.z * quaternion3.x + (quaternion2.w * quaternion3.y + quaternion2.y * quaternion3.w) - quaternion2.x * quaternion3.z,
									z = quaternion2.x * quaternion3.y + (quaternion2.w * quaternion3.z + quaternion2.z * quaternion3.w) - quaternion2.y * quaternion3.x,
									w = quaternion2.w * quaternion3.w - quaternion2.x * quaternion3.x - quaternion2.y * quaternion3.y - quaternion2.z * quaternion3.z
								};
								float x2 = float10.x;
								float y2 = float10.y;
								float z2 = float10.z;
								float x3 = quaternion4.value.x;
								float y3 = quaternion4.value.y;
								float z3 = quaternion4.value.z;
								w = quaternion4.value.w;
								z4 = z3;
								y4 = y3;
								x4 = x3;
								z5 = z2;
								y5 = y2;
								x5 = x2;
							}
							else
							{
								x5 = 0f;
								y5 = 0f;
								z5 = 0f;
								x4 = 0f;
								y4 = 0f;
								z4 = 0f;
								w = 0f;
							}
							list19.Add(new ClampRotationConstraint.ClampRotationData
							{
								vertexIndex = num28,
								parentVertexIndex = num29,
								localPos = 
								{
									x = x5,
									y = y5,
									z = z5
								},
								localRot = 
								{
									value = 
									{
										x = x4,
										y = y4,
										z = z4,
										w = w
									}
								}
							});
							if (num27 + 1 >= item13.Count)
							{
								break;
							}
							num27++;
						}
						list20.Add(new ClampRotationConstraint.ClampRotationRootInfo
						{
							startIndex = (ushort)startIndex,
							dataLength = (ushort)(count3 & 0xFFFF)
						});
					}
				}
				if (list19.Count >= 1)
				{
					clampRotationDataList = list19.ToArray();
					clampRotationRootInfoList = list20.ToArray();
				}
				algorithmType = clothParams.AlgorithmType;
			}
			if (algorithmType == ClothParams.Algorithm.Algorithm_2)
			{
				global::System.Collections.Generic.List<global::MagicaCloth.CompositeRotationConstraint.RotationData> list21 = new global::System.Collections.Generic.List<global::MagicaCloth.CompositeRotationConstraint.RotationData>();
				global::System.Collections.Generic.List<global::MagicaCloth.CompositeRotationConstraint.RootInfo> list22 = new global::System.Collections.Generic.List<global::MagicaCloth.CompositeRotationConstraint.RootInfo>();
				if (clothParams.UseClampRotation || clothParams.UseRestoreRotation)
				{
					foreach (global::System.Collections.Generic.List<int> item14 in useRootLineList)
					{
						if (item14.Count < 2)
						{
							continue;
						}
						short startIndex2 = (short)(ushort)list21.Count;
						int num32 = 0;
						int num33 = 0;
						short num34 = 0;
						while (true)
						{
							int num35 = item14[num32];
							int num36 = parentList[num35];
							if ((uint)num36 >> 31 << 31 == 0)
							{
								int index12 = useVertexList[num35];
								int index13 = useVertexList[num36];
								global::UnityEngine.Vector3 vector17 = wposList[index12];
								global::UnityEngine.Vector3 vector18 = wposList[index13];
								float z6;
								float y6;
								float x6;
								if ((float)global::System.Math.Sqrt((vector17.z - vector18.z) * (vector17.z - vector18.z) + ((vector17.x - vector18.x) * (vector17.x - vector18.x) + (vector17.y - vector18.y) * (vector17.y - vector18.y))) > 1E-05f)
								{
									float num37 = (vector17.x - vector18.x) / (float)global::System.Math.Sqrt((vector17.z - vector18.z) * (vector17.z - vector18.z) + ((vector17.x - vector18.x) * (vector17.x - vector18.x) + (vector17.y - vector18.y) * (vector17.y - vector18.y)));
									float num38 = (vector17.y - vector18.y) / (float)global::System.Math.Sqrt((vector17.z - vector18.z) * (vector17.z - vector18.z) + ((vector17.x - vector18.x) * (vector17.x - vector18.x) + (vector17.y - vector18.y) * (vector17.y - vector18.y)));
									z6 = (vector17.z - vector18.z) / (float)global::System.Math.Sqrt((vector17.z - vector18.z) * (vector17.z - vector18.z) + ((vector17.x - vector18.x) * (vector17.x - vector18.x) + (vector17.y - vector18.y) * (vector17.y - vector18.y)));
									y6 = num38;
									x6 = num37;
								}
								else
								{
									x6 = global::UnityEngine.Vector3.zero.x;
									y6 = global::UnityEngine.Vector3.zero.y;
									z6 = global::UnityEngine.Vector3.zero.z;
								}
								global::UnityEngine.Quaternion quaternion5 = global::UnityEngine.Quaternion.Inverse(global::UnityEngine.Quaternion.LookRotation(wnorList[index13], wtanList[index13]));
								global::UnityEngine.Vector3 vector19 = quaternion5 * new global::UnityEngine.Vector3
								{
									x = x6,
									y = y6,
									z = z6
								};
								global::UnityEngine.Quaternion quaternion6 = global::UnityEngine.Quaternion.LookRotation(wnorList[index12], wtanList[index12]);
								global::Unity.Mathematics.float3 float11 = vector19;
								global::Unity.Mathematics.quaternion quaternion7 = new global::UnityEngine.Quaternion
								{
									x = quaternion5.y * quaternion6.z + (quaternion5.w * quaternion6.x + quaternion5.x * quaternion6.w) - quaternion5.z * quaternion6.y,
									y = quaternion5.z * quaternion6.x + (quaternion5.w * quaternion6.y + quaternion5.y * quaternion6.w) - quaternion5.x * quaternion6.z,
									z = quaternion5.x * quaternion6.y + (quaternion5.w * quaternion6.z + quaternion5.z * quaternion6.w) - quaternion5.y * quaternion6.x,
									w = quaternion5.w * quaternion6.w - quaternion5.x * quaternion6.x - quaternion5.y * quaternion6.y - quaternion5.z * quaternion6.z
								};
								list21.Add(new CompositeRotationConstraint.RotationData
								{
									vertexIndex = num35,
									parentVertexIndex = num36,
									localPos = 
									{
										x = float11.x,
										y = float11.y,
										z = float11.z
									},
									localRot = 
									{
										value = 
										{
											x = quaternion7.value.x,
											y = quaternion7.value.y,
											z = quaternion7.value.z,
											w = quaternion7.value.w
										}
									}
								});
								num33++;
								num34 = (short)((ushort)num34 + (ushort)1);
							}
							if (num32 + 1 >= item14.Count)
							{
								break;
							}
							num32++;
						}
						if (num33 >= 1)
						{
							list22.Add(new CompositeRotationConstraint.RootInfo
							{
								startIndex = (ushort)startIndex2,
								dataLength = (ushort)num34
							});
						}
					}
				}
				if (list21.Count >= 1)
				{
					compositeRotationDataList = list21.ToArray();
					compositeRotationRootInfoList = list22.ToArray();
				}
			}
			if (clothParams.UseTriangleBend && clothParams.AlgorithmType == ClothParams.Algorithm.Algorithm_2 && clothParams.useTwistCorrection && triangleList.Count >= 1)
			{
				global::System.Collections.Generic.List<global::MagicaCloth.TwistConstraint.TwistData> list23 = new global::System.Collections.Generic.List<global::MagicaCloth.TwistConstraint.TwistData>();
				global::System.Collections.Generic.List<int> list24 = useVertexList;
				int num39 = 0;
				short num40 = 0;
				while (num39 < list24.Count)
				{
					if (IsMoveVertex(num39))
					{
						int index14 = useVertexList[num39];
						float num41 = vertexDepthList[num39];
						foreach (int item15 in triangleToVertexLinkList[index14])
						{
							int num42 = useVertexList.IndexOf(item15);
							if ((uint)num42 >> 31 << 31 == 0 && num41 == vertexDepthList[num42])
							{
								list23.Add(new TwistConstraint.TwistData
								{
									vertexIndex0 = (ushort)num40,
									vertexIndex1 = (ushort)(num42 & 0xFFFF)
								});
							}
						}
					}
					list24 = useVertexList;
					num39++;
					num40 = (short)((ushort)num40 + (ushort)1);
				}
				if (list23.Count >= 1)
				{
					ReferenceDataBuilder<TwistConstraint.TwistData> referenceDataBuilder6 = new ReferenceDataBuilder<TwistConstraint.TwistData>();
					referenceDataBuilder6.Init(useVertexList.Count);
					foreach (TwistConstraint.TwistData item16 in list23)
					{
						referenceDataBuilder6.AddData(data: item16, indexes: new int[1] { item16.vertexIndex0 });
					}
					(global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>, global::System.Collections.Generic.List<global::MagicaCloth.TwistConstraint.TwistData>) directReferenceData6 = referenceDataBuilder6.GetDirectReferenceData();
					twistDataList = directReferenceData6.Item2.ToArray();
					twistReferenceList = directReferenceData6.Item1.ToArray();
				}
			}
			MagicaBoneCloth magicaBoneCloth2 = ((team is null) ? null : (team as MagicaBoneCloth));
			if (magicaBoneCloth2 != null && (uint)(magicaBoneCloth2.ClothTarget.Connection + -1) <= 2u && triangleList.Count >= 1)
			{
				global::System.Collections.Generic.List<global::MagicaCloth.TriangleWorker.TriangleRotationData> list25 = new global::System.Collections.Generic.List<global::MagicaCloth.TriangleWorker.TriangleRotationData>();
				global::System.Collections.Generic.List<int> list26 = new global::System.Collections.Generic.List<int>();
				global::System.Collections.Generic.List<global::MagicaCloth.ClothData.VertexInfo> useVertexInfoList = GetUseVertexInfoList(parentList);
				global::System.Collections.Generic.List<int> list27 = useVertexList;
				int count4 = triangleList.Count;
				int num43 = 0;
				while (num43 < list27.Count)
				{
					int num44 = list27[num43];
					VertexInfo vertexInfo = useVertexInfoList[num43];
					int count5 = list26.Count;
					int num45 = vertexInfo.parentVertexIndex;
					float num46 = global::UnityEngine.Vector3.zero.x;
					float num47 = global::UnityEngine.Vector3.zero.y;
					float num48 = global::UnityEngine.Vector3.zero.z;
					int num49;
					if ((uint)num45 >> 31 << 31 != 0)
					{
						global::System.Collections.Generic.List<int> childVertexList = vertexInfo.childVertexList;
						if (childVertexList.Count < 1)
						{
							num49 = 0;
							num45 = -1;
							goto IL_8a1b;
						}
						num45 = childVertexList[0];
						if ((uint)num45 >> 31 << 31 != 0)
						{
							num49 = 0;
							goto IL_8a1b;
						}
					}
					global::System.Collections.Generic.List<int> list28 = new global::System.Collections.Generic.List<int>();
					list28.Add(vertexInfo.parentVertexIndex);
					list28.AddRange(vertexInfo.childVertexList);
					if (count4 < 3)
					{
						num49 = 0;
					}
					else
					{
						int num50 = 2;
						uint num51 = (uint)((int)((ulong)(count4 * 1431655766L) >> 32) + (int)((ulong)(count4 * 1431655766L) >> 63));
						num49 = 0;
						while (true)
						{
							int num52 = triangleList[num50 + -2];
							int num53 = triangleList[num50 + -1];
							int num54 = triangleList[num50];
							int num55 = useVertexList.IndexOf(num52);
							int num56 = useVertexList.IndexOf(num53);
							int num57 = useVertexList.IndexOf(num54);
							if (!((uint)num56 >> 31 != 0 || (uint)num55 >> 31 != 0 || (uint)num57 >> 31 != 0) && ((num44 == num52) | (num44 == num53) | (num44 == num54)))
							{
								list26.Add(num55);
								list26.Add(num56);
								list26.Add(num57);
								global::UnityEngine.Vector3 vector20 = wposList[num53];
								global::UnityEngine.Vector3 vector21 = wposList[num52];
								global::UnityEngine.Vector3 vector22 = wposList[num54];
								global::UnityEngine.Vector3 vector23 = wposList[num52];
								float num60;
								float num61;
								float num62;
								if ((float)global::System.Math.Sqrt(((vector20.x - vector21.x) * (vector22.y - vector23.y) - (vector20.y - vector21.y) * (vector22.x - vector23.x)) * ((vector20.x - vector21.x) * (vector22.y - vector23.y) - (vector20.y - vector21.y) * (vector22.x - vector23.x)) + (((vector20.y - vector21.y) * (vector22.z - vector23.z) - (vector20.z - vector21.z) * (vector22.y - vector23.y)) * ((vector20.y - vector21.y) * (vector22.z - vector23.z) - (vector20.z - vector21.z) * (vector22.y - vector23.y)) + ((vector20.z - vector21.z) * (vector22.x - vector23.x) - (vector20.x - vector21.x) * (vector22.z - vector23.z)) * ((vector20.z - vector21.z) * (vector22.x - vector23.x) - (vector20.x - vector21.x) * (vector22.z - vector23.z)))) > 1E-05f)
								{
									float num58 = ((vector20.x - vector21.x) * (vector22.y - vector23.y) - (vector20.y - vector21.y) * (vector22.x - vector23.x)) / (float)global::System.Math.Sqrt(((vector20.x - vector21.x) * (vector22.y - vector23.y) - (vector20.y - vector21.y) * (vector22.x - vector23.x)) * ((vector20.x - vector21.x) * (vector22.y - vector23.y) - (vector20.y - vector21.y) * (vector22.x - vector23.x)) + (((vector20.y - vector21.y) * (vector22.z - vector23.z) - (vector20.z - vector21.z) * (vector22.y - vector23.y)) * ((vector20.y - vector21.y) * (vector22.z - vector23.z) - (vector20.z - vector21.z) * (vector22.y - vector23.y)) + ((vector20.z - vector21.z) * (vector22.x - vector23.x) - (vector20.x - vector21.x) * (vector22.z - vector23.z)) * ((vector20.z - vector21.z) * (vector22.x - vector23.x) - (vector20.x - vector21.x) * (vector22.z - vector23.z))));
									float num59 = ((vector20.z - vector21.z) * (vector22.x - vector23.x) - (vector20.x - vector21.x) * (vector22.z - vector23.z)) / (float)global::System.Math.Sqrt(((vector20.x - vector21.x) * (vector22.y - vector23.y) - (vector20.y - vector21.y) * (vector22.x - vector23.x)) * ((vector20.x - vector21.x) * (vector22.y - vector23.y) - (vector20.y - vector21.y) * (vector22.x - vector23.x)) + (((vector20.y - vector21.y) * (vector22.z - vector23.z) - (vector20.z - vector21.z) * (vector22.y - vector23.y)) * ((vector20.y - vector21.y) * (vector22.z - vector23.z) - (vector20.z - vector21.z) * (vector22.y - vector23.y)) + ((vector20.z - vector21.z) * (vector22.x - vector23.x) - (vector20.x - vector21.x) * (vector22.z - vector23.z)) * ((vector20.z - vector21.z) * (vector22.x - vector23.x) - (vector20.x - vector21.x) * (vector22.z - vector23.z))));
									num60 = ((vector20.y - vector21.y) * (vector22.z - vector23.z) - (vector20.z - vector21.z) * (vector22.y - vector23.y)) / (float)global::System.Math.Sqrt(((vector20.x - vector21.x) * (vector22.y - vector23.y) - (vector20.y - vector21.y) * (vector22.x - vector23.x)) * ((vector20.x - vector21.x) * (vector22.y - vector23.y) - (vector20.y - vector21.y) * (vector22.x - vector23.x)) + (((vector20.y - vector21.y) * (vector22.z - vector23.z) - (vector20.z - vector21.z) * (vector22.y - vector23.y)) * ((vector20.y - vector21.y) * (vector22.z - vector23.z) - (vector20.z - vector21.z) * (vector22.y - vector23.y)) + ((vector20.z - vector21.z) * (vector22.x - vector23.x) - (vector20.x - vector21.x) * (vector22.z - vector23.z)) * ((vector20.z - vector21.z) * (vector22.x - vector23.x) - (vector20.x - vector21.x) * (vector22.z - vector23.z))));
									num61 = num59;
									num62 = num58;
								}
								else
								{
									num60 = global::UnityEngine.Vector3.zero.x;
									num61 = global::UnityEngine.Vector3.zero.y;
									num62 = global::UnityEngine.Vector3.zero.z;
								}
								num49++;
								num48 += num62;
								num47 += num61;
								num46 += num60;
							}
							if (num51 == 1)
							{
								break;
							}
							num50 += 3;
							num51 += uint.MaxValue;
						}
					}
					IL_8a1b:
					float w2;
					float z9;
					float y9;
					float x9;
					if (num49 >= 1)
					{
						float z7;
						float y7;
						float x7;
						if ((float)global::System.Math.Sqrt(num48 * num48 + (num47 * num47 + num46 * num46)) > 1E-05f)
						{
							float num63 = num46 / (float)global::System.Math.Sqrt(num48 * num48 + (num47 * num47 + num46 * num46));
							float num64 = num47 / (float)global::System.Math.Sqrt(num48 * num48 + (num47 * num47 + num46 * num46));
							z7 = num48 / (float)global::System.Math.Sqrt(num48 * num48 + (num47 * num47 + num46 * num46));
							y7 = num64;
							x7 = num63;
						}
						else
						{
							x7 = global::UnityEngine.Vector3.zero.x;
							y7 = global::UnityEngine.Vector3.zero.y;
							z7 = global::UnityEngine.Vector3.zero.z;
						}
						global::UnityEngine.Vector3 vector24 = wposList[useVertexList[num45]];
						global::UnityEngine.Vector3 vector25 = wposList[num44];
						float z8;
						float y8;
						float x8;
						if ((float)global::System.Math.Sqrt((vector24.z - vector25.z) * (vector24.z - vector25.z) + ((vector24.x - vector25.x) * (vector24.x - vector25.x) + (vector24.y - vector25.y) * (vector24.y - vector25.y))) > 1E-05f)
						{
							float num65 = (vector24.x - vector25.x) / (float)global::System.Math.Sqrt((vector24.z - vector25.z) * (vector24.z - vector25.z) + ((vector24.x - vector25.x) * (vector24.x - vector25.x) + (vector24.y - vector25.y) * (vector24.y - vector25.y)));
							float num66 = (vector24.y - vector25.y) / (float)global::System.Math.Sqrt((vector24.z - vector25.z) * (vector24.z - vector25.z) + ((vector24.x - vector25.x) * (vector24.x - vector25.x) + (vector24.y - vector25.y) * (vector24.y - vector25.y)));
							z8 = (vector24.z - vector25.z) / (float)global::System.Math.Sqrt((vector24.z - vector25.z) * (vector24.z - vector25.z) + ((vector24.x - vector25.x) * (vector24.x - vector25.x) + (vector24.y - vector25.y) * (vector24.y - vector25.y)));
							y8 = num66;
							x8 = num65;
						}
						else
						{
							x8 = global::UnityEngine.Vector3.zero.x;
							y8 = global::UnityEngine.Vector3.zero.y;
							z8 = global::UnityEngine.Vector3.zero.z;
						}
						global::UnityEngine.Quaternion quaternion8 = global::UnityEngine.Quaternion.Inverse(global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
						{
							x = x7,
							y = y7,
							z = z7
						}, new global::UnityEngine.Vector3
						{
							x = x8,
							y = y8,
							z = z8
						}));
						global::UnityEngine.Quaternion quaternion9 = global::UnityEngine.Quaternion.LookRotation(wnorList[num44], wtanList[num44]);
						float num67 = quaternion8.y * quaternion9.z + (quaternion8.w * quaternion9.x + quaternion8.x * quaternion9.w) - quaternion8.z * quaternion9.y;
						float num68 = quaternion8.z * quaternion9.x + (quaternion8.w * quaternion9.y + quaternion8.y * quaternion9.w) - quaternion8.x * quaternion9.z;
						float num69 = quaternion8.x * quaternion9.y + (quaternion8.w * quaternion9.z + quaternion8.z * quaternion9.w) - quaternion8.y * quaternion9.x;
						w2 = quaternion8.w * quaternion9.w - quaternion8.x * quaternion9.x - quaternion8.y * quaternion9.y - quaternion8.z * quaternion9.z;
						z9 = num69;
						y9 = num68;
						x9 = num67;
					}
					else
					{
						x9 = global::UnityEngine.Quaternion.identity.x;
						y9 = global::UnityEngine.Quaternion.identity.y;
						z9 = global::UnityEngine.Quaternion.identity.z;
						w2 = global::UnityEngine.Quaternion.identity.w;
					}
					global::Unity.Mathematics.quaternion quaternion10 = new global::UnityEngine.Quaternion
					{
						x = x9,
						y = y9,
						z = z9,
						w = w2
					};
					if (num49 >= 1)
					{
						SetFlag(num43, 131072u);
					}
					list25.Add(new TriangleWorker.TriangleRotationData
					{
						targetIndex = ((num45 < 0) ? (-1) : num45),
						triangleCount = num49,
						triangleStartIndex = count5,
						localRot = 
						{
							value = 
							{
								x = quaternion10.value.x,
								y = quaternion10.value.y,
								z = quaternion10.value.z,
								w = quaternion10.value.w
							}
						}
					});
					list27 = useVertexList;
					num43++;
					continue;
				}
				if (list25.Count >= 1)
				{
					triangleRotationDataList = list25.ToArray();
					triangleRotationIndexList = list26.ToArray();
				}
			}
			global::System.Collections.Generic.List<global::MagicaCloth.LineWorker.LineRotationData> list29 = new global::System.Collections.Generic.List<global::MagicaCloth.LineWorker.LineRotationData>();
			global::System.Collections.Generic.List<global::MagicaCloth.LineWorker.LineRotationRootInfo> list30 = new global::System.Collections.Generic.List<global::MagicaCloth.LineWorker.LineRotationRootInfo>();
			if (lineList.Count >= 1)
			{
				global::System.Collections.Generic.HashSet<int> hashSet4 = new global::System.Collections.Generic.HashSet<int>();
				foreach (int line in lineList)
				{
					bool flag5 = hashSet4.Add(line);
				}
				global::System.Collections.Generic.List<global::MagicaCloth.ClothData.VertexInfo> useVertexInfoList2 = GetUseVertexInfoList(parentList);
				global::System.Collections.Generic.List<int> list31 = useVertexList;
				for (int num70 = 0; num70 < list31.Count; num70++)
				{
					int num71 = list31[num70];
					VertexInfo vertexInfo2 = useVertexInfoList2[num70];
					if ((uint)vertexInfo2.parentVertexIndex >> 31 << 31 != 0)
					{
						int count6 = list29.Count;
						global::System.Collections.Generic.List<global::MagicaCloth.LineWorker.LineRotationData> list32 = new global::System.Collections.Generic.List<global::MagicaCloth.LineWorker.LineRotationData>();
						global::System.Collections.Generic.Queue<global::MagicaCloth.ClothData.VertexInfo> queue = new global::System.Collections.Generic.Queue<global::MagicaCloth.ClothData.VertexInfo>();
						queue.Enqueue(vertexInfo2);
						if (queue.Count >= 1)
						{
							int num72 = count6;
							int num73 = 0;
							int num74 = 0;
							short num75 = 0;
							bool flag6;
							while (true)
							{
								VertexInfo vertexInfo3 = queue.Dequeue();
								global::System.Collections.Generic.List<int> list33 = useVertexList;
								int vertexIndex = vertexInfo3.vertexIndex;
								float x10 = global::Unity.Mathematics.float3.zero.x;
								float y10 = global::Unity.Mathematics.float3.zero.y;
								float z10 = global::Unity.Mathematics.float3.zero.z;
								float x11 = global::Unity.Mathematics.quaternion.identity.value.x;
								float y11 = global::Unity.Mathematics.quaternion.identity.value.y;
								float z11 = global::Unity.Mathematics.quaternion.identity.value.z;
								float w3 = global::Unity.Mathematics.quaternion.identity.value.w;
								flag6 = hashSet4.Contains(list33[vertexIndex]);
								if (vertexInfo3.parentInfo != null)
								{
									global::System.Collections.Generic.List<int> list34 = useVertexList;
									int parentVertexIndex = vertexInfo3.parentVertexIndex;
									int index15 = list34[vertexIndex];
									int index16 = useVertexList[parentVertexIndex];
									global::UnityEngine.Vector3 vector26 = wposList[index15];
									global::UnityEngine.Vector3 vector27 = wposList[index16];
									global::UnityEngine.Quaternion quaternion11 = global::UnityEngine.Quaternion.Inverse(global::UnityEngine.Quaternion.LookRotation(wnorList[index16], wtanList[index16]));
									global::UnityEngine.Vector3 vector28 = quaternion11 * new global::UnityEngine.Vector3
									{
										x = vector26.x - vector27.x,
										y = vector26.y - vector27.y,
										z = vector26.z - vector27.z
									};
									global::UnityEngine.Quaternion quaternion12 = global::UnityEngine.Quaternion.LookRotation(wnorList[index15], wtanList[index15]);
									global::Unity.Mathematics.float3 float12 = vector28;
									global::Unity.Mathematics.quaternion quaternion13 = new global::UnityEngine.Quaternion
									{
										x = quaternion11.y * quaternion12.z + (quaternion11.w * quaternion12.x + quaternion11.x * quaternion12.w) - quaternion11.z * quaternion12.y,
										y = quaternion11.z * quaternion12.x + (quaternion11.w * quaternion12.y + quaternion11.y * quaternion12.w) - quaternion11.x * quaternion12.z,
										z = quaternion11.x * quaternion12.y + (quaternion11.w * quaternion12.z + quaternion11.z * quaternion12.w) - quaternion11.y * quaternion12.x,
										w = quaternion11.w * quaternion12.w - quaternion11.x * quaternion12.x - quaternion11.y * quaternion12.y - quaternion11.z * quaternion12.z
									};
									float x12 = float12.x;
									float y12 = float12.y;
									float z12 = float12.z;
									float x13 = quaternion13.value.x;
									float y13 = quaternion13.value.y;
									float z13 = quaternion13.value.z;
									w3 = quaternion13.value.w;
									z11 = z13;
									y11 = y13;
									x11 = x13;
									z10 = z12;
									y10 = y12;
									x10 = x12;
								}
								int count7 = vertexInfo3.childInfoList.Count;
								list32.Add(new LineWorker.LineRotationData
								{
									vertexIndex = vertexIndex,
									childCount = ((count7 > 0) ? count7 : 0),
									childStartDataIndex = ((count7 > 0) ? (num72 + 1) : 0),
									localPos = 
									{
										x = x10,
										y = y10,
										z = z10
									},
									localRot = 
									{
										value = 
										{
											x = x11,
											y = y11,
											z = z11,
											w = w3
										}
									}
								});
								global::System.Collections.Generic.List<global::MagicaCloth.ClothData.VertexInfo> childInfoList = vertexInfo3.childInfoList;
								int count8 = childInfoList.Count;
								foreach (VertexInfo item17 in childInfoList)
								{
									queue.Enqueue(item17);
								}
								if (queue.Count <= 0)
								{
									break;
								}
								num72 = count8 + num72;
								num73 += (flag6 ? 1 : 0);
								num74++;
								num75 = (short)((ushort)num75 + (ushort)1);
							}
							if (num73 + (flag6 ? 1 : 0) != 0 && num74 + 1 >= 2)
							{
								list29.AddRange(list32);
								list30.Add(new LineWorker.LineRotationRootInfo
								{
									startIndex = (ushort)(count6 & 0xFFFF),
									dataLength = (ushort)((ushort)num75 + (ushort)1)
								});
							}
						}
					}
					list31 = useVertexList;
				}
			}
			if (list29.Count >= 1)
			{
				lineRotationDataList = list29.ToArray();
				lineRotationRootInfoList = list30.ToArray();
			}
			global::System.Collections.Generic.List<global::MagicaCloth.TriangleBendConstraint.TriangleBendData> list35 = new global::System.Collections.Generic.List<global::MagicaCloth.TriangleBendConstraint.TriangleBendData>();
			if (clothParams.UseTriangleBend && triangleList.Count >= 1)
			{
				global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<int>> triangleEdgePair = MeshUtility.GetTriangleEdgePair(triangleList);
				foreach (global::System.Collections.Generic.KeyValuePair<uint, global::System.Collections.Generic.List<int>> item18 in triangleEdgePair)
				{
					DataUtility.UnpackPair(item18.Key, out var v5, out var v6);
					int num76 = useVertexList.IndexOf(v5);
					int num77 = (int)((uint)num76 >> 31);
					num77 |= (int)((((uint)(num77 << 31 >> 31) >> 7) & 1) << 7);
					int num78 = useVertexList.IndexOf(v6);
					if (num77 == 0)
					{
						int num79 = (int)((uint)num78 >> 31);
						switch (num79 | (int)((((uint)(num79 << 31 >> 31) >> 7) & 1) << 7))
						{
						case 129:
							continue;
						default:
							return;
						case 0:
							break;
						}
						bool flag7 = IsInvalidVertex(num76);
						if (flag7 && 129 != 0)
						{
							num77 = (flag7 ? 129 : 0);
						}
						else
						{
							bool flag8 = IsExtendVertex(num76);
							if (flag8 && 129 != 0)
							{
								num77 = (flag8 ? 129 : 0);
							}
							else
							{
								bool flag9 = IsInvalidVertex(num78);
								if (flag9 && 129 != 0)
								{
									num77 = (flag9 ? 129 : 0);
								}
								else
								{
									bool flag10 = IsExtendVertex(num78);
									if (flag10 && 129 != 0)
									{
										num77 = (flag10 ? 129 : 0);
									}
									else
									{
										bool flag11 = IsFixedVertex(num76);
										if (flag11 && 131 != 0)
										{
											if ((flag11 ? 131 : 0) != 131)
											{
												return;
											}
										}
										else
										{
											bool flag12 = IsExtendVertex(num76);
											if (!flag12 && 132 != 0)
											{
												if (((!flag12) ? 132 : 0) != 132)
												{
													return;
												}
												goto IL_a1ad;
											}
										}
										bool flag13 = IsFixedVertex(num78);
										if (flag13 && 129 != 0)
										{
											num77 = (flag13 ? 129 : 0);
										}
										else
										{
											bool flag14 = IsExtendVertex(num78);
											if (!flag14 || 129 == 0)
											{
												goto IL_a1ad;
											}
											num77 = (flag14 ? 129 : 0);
										}
									}
								}
							}
						}
					}
					if (num77 == 129)
					{
						continue;
					}
					return;
					IL_a1ad:
					if (item18.Value.Count + -1 < 1)
					{
						continue;
					}
					int num80 = 0;
					while (true)
					{
						int item2 = MeshUtility.RestTriangleVertex(item18.Value[num80], v5, v6, triangleList);
						int num81 = useVertexList.IndexOf(item2);
						int num82 = (int)((uint)num81 >> 31 << 31) >> 31;
						int num83 = (num82 & 7) | (int)((((uint)num82 >> 7) & 1) << 7);
						if (num83 == 0)
						{
							bool flag15 = IsInvalidVertex(num81);
							if (!flag15 || 135 == 0)
							{
								bool flag16 = IsExtendVertex(num81);
								if ((flag16 ? 135 : 0) != 135)
								{
									if (flag16 && 135 != 0)
									{
										return;
									}
									int count9 = item18.Value.Count;
									for (int num84 = num80 + 1; num84 < count9; count9 = item18.Value.Count, num84++)
									{
										int item3 = MeshUtility.RestTriangleVertex(item18.Value[num84], v5, v6, triangleList);
										int num85 = useVertexList.IndexOf(item3);
										int num86 = (int)((uint)num85 >> 31 << 31) >> 31;
										int num87 = (int)(((((uint)num86 >> 1) & 1) << 1) | ((((uint)num86 >> 3) & 1) << 3) | ((((uint)num86 >> 7) & 1) << 7));
										if (num87 == 0)
										{
											bool flag17 = IsInvalidVertex(num85);
											if (flag17 && 138 != 0)
											{
												num87 = (flag17 ? 138 : 0);
											}
											else
											{
												bool flag18 = IsExtendVertex(num85);
												if (!flag18 || 138 == 0)
												{
													RegistTriangleBend(num81, num85, num76, num78, wposList, clothParams, list35);
													continue;
												}
												num87 = (flag18 ? 138 : 0);
											}
										}
										if (num87 == 138)
										{
											continue;
										}
										return;
									}
								}
								goto IL_a672;
							}
							num83 = (flag15 ? 135 : 0);
						}
						if (num83 != 135)
						{
							return;
						}
						IL_a672:
						if (num80 + 1 >= item18.Value.Count + -1)
						{
							break;
						}
						num80++;
					}
				}
				if (clothParams.AlgorithmType == ClothParams.Algorithm.Algorithm_2)
				{
					if (clothParams.useTwistCorrection)
					{
						foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.HashSet<int>> vertexToTriangle in MeshUtility.GetVertexToTriangles(triangleList))
						{
							if (vertexToTriangle.Value.Count != 2)
							{
								continue;
							}
							global::System.Collections.Generic.List<int> list36 = new global::System.Collections.Generic.List<int>(vertexToTriangle.Value);
							if (list36.Count + -1 < 1)
							{
								continue;
							}
							int num88 = 0;
							while (true)
							{
								int num89 = list36[num88];
								int num90 = list36[num88 + 1];
								if (!MeshUtility.CheckAdjacentTriangle(num89, num90, triangleList))
								{
									MeshUtility.RestTriangleVertex(num89, vertexToTriangle.Key, triangleList, out var v7, out var v8);
									MeshUtility.RestTriangleVertex(num90, vertexToTriangle.Key, triangleList, out var v9, out var v10);
									int num91 = useVertexList.IndexOf(vertexToTriangle.Key);
									int num92 = useVertexList.IndexOf(v7);
									int num93 = useVertexList.IndexOf(v8);
									int num94 = useVertexList.IndexOf(v9);
									int num95 = useVertexList.IndexOf(v10);
									if (!((uint)num91 >> 31 != 0 || (uint)num92 >> 31 != 0 || (uint)num93 >> 31 != 0 || (uint)num94 >> 31 != 0 || (uint)num95 >> 31 != 0) && IsMoveVertex(num91))
									{
										RegistTriangleBend(num92, num95, num91, num93, wposList, clothParams, list35);
										RegistTriangleBend(num93, num94, num91, num95, wposList, clothParams, list35);
										RegistTriangleBend(num95, num92, num91, num94, wposList, clothParams, list35);
										RegistTriangleBend(num94, num93, num91, num92, wposList, clothParams, list35);
									}
								}
								if (num88 + 1 >= list36.Count + -1)
								{
									break;
								}
								num88++;
							}
						}
					}
					if (clothParams.AlgorithmType == ClothParams.Algorithm.Algorithm_2 && clothParams.useTwistCorrection && lineList.Count >= 1)
					{
						global::System.Collections.Generic.HashSet<int> hashSet5 = new global::System.Collections.Generic.HashSet<int>();
						if (triangleList.Count >= 1)
						{
							int num96 = 0;
							while (true)
							{
								int num97 = triangleList[num96];
								if (!hashSet5.Contains(num97))
								{
									bool flag19 = hashSet5.Add(num97);
									int num98 = lineList.IndexOf(num97);
									if ((uint)num98 >> 31 << 31 == 0)
									{
										int num99 = lineList[(((num98 & 1) == 0) ? 1 : (-1)) + num98];
										if (!triangleEdgePair.ContainsKey(DataUtility.PackPair(num97, num99)))
										{
											int num100 = num96 + ((int)((ulong)((long)(uint)num96 * 2863311531L) >> 33) - ((int)(((ulong)((long)(uint)num96 * 2863311531L) >> 33) & 0x3FFFFFFFL) << 2));
											int num101;
											switch (num100)
											{
											case 1:
												num101 = -1;
												break;
											default:
												num100 = -1;
												num101 = -2;
												break;
											case 0:
												num100 = 1;
												num101 = 2;
												break;
											}
											int item4 = triangleList[num100 + num96];
											int item5 = triangleList[num101 + num96];
											int num102 = useVertexList.IndexOf(num97);
											int num103 = useVertexList.IndexOf(item4);
											int num104 = useVertexList.IndexOf(item5);
											int num105 = useVertexList.IndexOf(num97);
											int num106 = useVertexList.IndexOf(num99);
											if (!((uint)num103 >> 31 != 0 || (uint)num102 >> 31 != 0 || (uint)num104 >> 31 != 0 || (uint)num105 >> 31 != 0 || (uint)num106 >> 31 != 0) && (IsMoveVertex(num102) || IsMoveVertex(num103) || IsMoveVertex(num104)))
											{
												RegistTriangleBend(num103, num104, num102, num106, wposList, clothParams, list35);
												RegistTriangleBend(num106, num103, num102, num104, wposList, clothParams, list35);
												RegistTriangleBend(num106, num104, num102, num103, wposList, clothParams, list35);
											}
										}
									}
								}
								if (num96 + 1 >= triangleList.Count)
								{
									break;
								}
								num96++;
							}
						}
					}
				}
			}
			if (list35.Count >= 1)
			{
				ReferenceDataBuilder<TriangleBendConstraint.TriangleBendData> referenceDataBuilder7 = new ReferenceDataBuilder<TriangleBendConstraint.TriangleBendData>();
				referenceDataBuilder7.Init(useVertexList.Count);
				foreach (TriangleBendConstraint.TriangleBendData item19 in list35)
				{
					if (item19.IsPositionBend())
					{
						int[] array = new int[3];
						int num107 = array.Length;
						array[0] = item19.vindex0;
						if (num107 == 1)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[1] = item19.vindex1;
						array[2] = item19.vindex2;
						referenceDataBuilder7.AddData(item19, array);
						continue;
					}
					int[] array2 = new int[4];
					int num108 = array2.Length;
					array2[0] = item19.vindex0;
					if (num108 == 1)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[1] = item19.vindex1;
					array2[2] = item19.vindex2;
					if (num108 == 3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[3] = item19.vindex3;
					referenceDataBuilder7.AddData(item19, array2);
				}
				(global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>, global::System.Collections.Generic.List<int>, global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>) indirectReferenceData = referenceDataBuilder7.GetIndirectReferenceData();
				if (list35.Count >= 1)
				{
					int num109 = 0;
					while (true)
					{
						TriangleBendConstraint.TriangleBendData triangleBendData = list35[num109];
						int writeIndex = indirectReferenceData.Item3[num109][0];
						int writeIndex2 = indirectReferenceData.Item3[num109][1];
						int writeIndex3 = indirectReferenceData.Item3[num109][2];
						TriangleBendConstraint.TriangleBendData triangleBendData2 = new TriangleBendConstraint.TriangleBendData
						{
							vindex0 = triangleBendData.vindex0,
							vindex1 = triangleBendData.vindex1,
							vindex2 = triangleBendData.vindex2,
							vindex3 = triangleBendData.vindex3,
							restAngle = triangleBendData.restAngle,
							direction = triangleBendData.direction,
							depth = triangleBendData.depth,
							writeIndex0 = writeIndex,
							writeIndex1 = writeIndex2,
							writeIndex2 = writeIndex3,
							writeIndex3 = triangleBendData.writeIndex3
						};
						int writeIndex4 = ((!triangleBendData2.IsPositionBend()) ? indirectReferenceData.Item3[num109][3] : (-1));
						list35[num109] = new TriangleBendConstraint.TriangleBendData
						{
							vindex0 = triangleBendData2.vindex0,
							vindex1 = triangleBendData2.vindex1,
							vindex2 = triangleBendData2.vindex2,
							vindex3 = triangleBendData2.vindex3,
							restAngle = triangleBendData2.restAngle,
							direction = triangleBendData2.direction,
							depth = triangleBendData2.depth,
							writeIndex0 = triangleBendData2.writeIndex0,
							writeIndex1 = triangleBendData2.writeIndex1,
							writeIndex2 = triangleBendData2.writeIndex2,
							writeIndex3 = writeIndex4
						};
						if (num109 + 1 >= list35.Count)
						{
							break;
						}
						num109++;
					}
				}
				triangleBendDataList = list35.ToArray();
				triangleBendReferenceList = indirectReferenceData.Item1.ToArray();
				triangleBendWriteBufferCount = indirectReferenceData.Item2.Count;
			}
			if (!clothParams.UsePenetration)
			{
				return;
			}
			ClothParams.PenetrationMode penetrationMode = clothParams.GetPenetrationMode();
			if ((uint)penetrationMode > 1u)
			{
				return;
			}
			global::System.Collections.Generic.List<global::MagicaCloth.PenetrationConstraint.PenetrationData> list37 = new global::System.Collections.Generic.List<global::MagicaCloth.PenetrationConstraint.PenetrationData>();
			global::System.Collections.Generic.List<int> list38 = useVertexList;
			int num110 = 0;
			short num111 = 0;
			while (num110 < list38.Count)
			{
				if (IsMoveVertex(num110))
				{
					global::UnityEngine.Vector3 pos = wposList[useVertexList[num110]];
					float num112 = vertexDepthList[num110];
					global::System.Collections.Generic.List<global::MagicaCloth.PenetrationConstraint.PenetrationData> list39 = new global::System.Collections.Generic.List<global::MagicaCloth.PenetrationConstraint.PenetrationData>();
					switch (penetrationMode)
					{
					case ClothParams.PenetrationMode.SurfacePenetration:
					{
						if (!(num112 <= clothParams.PenetrationMaxDepth))
						{
							break;
						}
						ClothParams.PenetrationAxis penetrationAxis = clothParams.GetPenetrationAxis();
						float x14;
						float y14;
						float z14;
						if ((uint)penetrationAxis <= 5u)
						{
							switch (penetrationAxis)
							{
							case ClothParams.PenetrationAxis.InverseZ:
								x14 = global::UnityEngine.Vector3.back.x;
								y14 = global::UnityEngine.Vector3.back.y;
								z14 = global::UnityEngine.Vector3.back.z;
								break;
							case ClothParams.PenetrationAxis.InverseY:
								x14 = global::UnityEngine.Vector3.down.x;
								y14 = global::UnityEngine.Vector3.down.y;
								z14 = global::UnityEngine.Vector3.down.z;
								break;
							case ClothParams.PenetrationAxis.InverseX:
								x14 = global::UnityEngine.Vector3.left.x;
								y14 = global::UnityEngine.Vector3.left.y;
								z14 = global::UnityEngine.Vector3.left.z;
								break;
							case ClothParams.PenetrationAxis.Z:
								x14 = global::UnityEngine.Vector3.forward.x;
								y14 = global::UnityEngine.Vector3.forward.y;
								z14 = global::UnityEngine.Vector3.forward.z;
								break;
							case ClothParams.PenetrationAxis.Y:
								x14 = global::UnityEngine.Vector3.up.x;
								y14 = global::UnityEngine.Vector3.up.y;
								z14 = global::UnityEngine.Vector3.up.z;
								break;
							default:
								x14 = global::UnityEngine.Vector3.right.x;
								y14 = global::UnityEngine.Vector3.right.y;
								z14 = global::UnityEngine.Vector3.right.z;
								break;
							}
						}
						else
						{
							x14 = global::UnityEngine.Vector3.zero.x;
							y14 = global::UnityEngine.Vector3.zero.y;
							z14 = global::UnityEngine.Vector3.zero.z;
						}
						global::Unity.Mathematics.float3 float15 = new global::UnityEngine.Vector3
						{
							x = x14,
							y = y14,
							z = z14
						};
						if (list39 == null)
						{
							throw new global::System.NullReferenceException();
						}
						list39.Add(new PenetrationConstraint.PenetrationData
						{
							vertexIndex = num111,
							localDir = 
							{
								x = float15.x,
								y = float15.y,
								z = float15.z
							}
						});
						break;
					}
					case ClothParams.PenetrationMode.ColliderPenetration:
					{
						if (num112 <= clothParams.PenetrationMaxDepth)
						{
							if (teamData.ColliderCount >= 1)
							{
								int num113 = 0;
								short num114 = 0;
								while (true)
								{
									ColliderComponent colliderComponent = teamData.ColliderList[num113];
									if (!(colliderComponent == null) && !teamData.PenetrationIgnoreColliderList.Contains(colliderComponent) && colliderComponent.CalcNearPoint(pos, out var p, out var _, out var d, skinning: false))
									{
										float num115 = clothParams.GetPenetrationConnectDistance().Evaluate(num112);
										if (!((float)global::System.Math.Sqrt((pos.z - p.z) * (pos.z - p.z) + ((pos.x - p.x) * (pos.x - p.x) + (pos.y - p.y) * (pos.y - p.y))) > num115))
										{
											global::Unity.Mathematics.float3 float13 = colliderComponent.transform.InverseTransformPoint(d);
											global::Unity.Mathematics.float3 float14 = colliderComponent.transform.InverseTransformDirection(new global::UnityEngine.Vector3
											{
												x = pos.x - d.x,
												y = pos.y - d.y,
												z = pos.z - d.z
											});
											list39.Add(new PenetrationConstraint.PenetrationData
											{
												vertexIndex = num111,
												colliderIndex = num114,
												localPos = 
												{
													x = float13.x,
													y = float13.y,
													z = float13.z
												},
												localDir = 
												{
													x = float14.x,
													y = float14.y,
													z = float14.z
												},
												distance = (float)global::System.Math.Sqrt((pos.z - p.z) * (pos.z - p.z) + ((pos.x - p.x) * (pos.x - p.x) + (pos.y - p.y) * (pos.y - p.y)))
											});
										}
									}
									if (num113 + 1 >= teamData.ColliderCount)
									{
										break;
									}
									num113++;
									num114 = (short)((ushort)num114 + (ushort)1);
								}
							}
							if (list39.Count >= 2)
							{
								list39.Sort((PenetrationConstraint.PenetrationData a, PenetrationConstraint.PenetrationData b) => (!(a.distance < b.distance)) ? 1 : (-1));
							}
						}
						int count10 = list39.Count;
						if (count10 > 1)
						{
							PenetrationConstraint.PenetrationData penetrationData = list39[0];
							count10 = list39.Count;
							if (count10 > 1)
							{
								int num116 = 1;
								do
								{
									if (list39[num116].distance > penetrationData.distance * 1.5f)
									{
										list39.RemoveAt(num116);
										count10 = list39.Count;
									}
									else
									{
										count10 = list39.Count;
										num116++;
									}
								}
								while (num116 < count10);
								if (count10 >= 3)
								{
									list39.RemoveRange(2, count10 + -2);
									count10 = list39.Count;
								}
							}
						}
						if (count10 < 1)
						{
							break;
						}
						int num117 = 0;
						while (true)
						{
							PenetrationConstraint.PenetrationData penetrationData2 = list39[num117];
							list39[num117] = new PenetrationConstraint.PenetrationData
							{
								vertexIndex = penetrationData2.vertexIndex,
								colliderIndex = penetrationData2.colliderIndex,
								localPos = penetrationData2.localPos,
								localDir = 
								{
									x = penetrationData2.localDir.x * (1f / (float)global::System.Math.Sqrt(penetrationData2.localDir.z * penetrationData2.localDir.z + (penetrationData2.localDir.x * penetrationData2.localDir.x + penetrationData2.localDir.y * penetrationData2.localDir.y))),
									y = penetrationData2.localDir.y * (1f / (float)global::System.Math.Sqrt(penetrationData2.localDir.z * penetrationData2.localDir.z + (penetrationData2.localDir.x * penetrationData2.localDir.x + penetrationData2.localDir.y * penetrationData2.localDir.y))),
									z = penetrationData2.localDir.z * (1f / (float)global::System.Math.Sqrt(penetrationData2.localDir.z * penetrationData2.localDir.z + (penetrationData2.localDir.x * penetrationData2.localDir.x + penetrationData2.localDir.y * penetrationData2.localDir.y)))
								},
								distance = (float)global::System.Math.Sqrt(penetrationData2.localDir.z * penetrationData2.localDir.z + (penetrationData2.localDir.x * penetrationData2.localDir.x + penetrationData2.localDir.y * penetrationData2.localDir.y))
							};
							if (num117 + 1 >= list39.Count)
							{
								break;
							}
							num117++;
						}
						break;
					}
					}
					foreach (PenetrationConstraint.PenetrationData item20 in list39)
					{
						list37.Add(item20);
					}
				}
				list38 = useVertexList;
				num110++;
				num111 = (short)((ushort)num111 + (ushort)1);
			}
			if (list37.Count < 1)
			{
				return;
			}
			ReferenceDataBuilder<PenetrationConstraint.PenetrationData> referenceDataBuilder8 = new ReferenceDataBuilder<PenetrationConstraint.PenetrationData>();
			referenceDataBuilder8.Init(useVertexList.Count);
			foreach (PenetrationConstraint.PenetrationData item21 in list37)
			{
				referenceDataBuilder8.AddData(data: item21, indexes: new int[1] { item21.vertexIndex });
			}
			(global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>, global::System.Collections.Generic.List<global::MagicaCloth.PenetrationConstraint.PenetrationData>) directReferenceData7 = referenceDataBuilder8.GetDirectReferenceData();
			penetrationDataList = directReferenceData7.Item2.ToArray();
			penetrationReferenceList = directReferenceData7.Item1.ToArray();
			this.penetrationMode = clothParams.GetPenetrationMode();
		}

		private void RegistTriangleBend(int v0, int v1, int v2, int v3, global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, ClothParams clothParams, global::System.Collections.Generic.List<global::MagicaCloth.TriangleBendConstraint.TriangleBendData> triangleBendData)
		{
			int index = useVertexList[v0];
			int index2 = useVertexList[v1];
			int index3 = useVertexList[v2];
			int index4 = useVertexList[v3];
			global::UnityEngine.Vector3 vector = wposList[index];
			global::UnityEngine.Vector3 vector2 = wposList[index2];
			global::UnityEngine.Vector3 vector3 = wposList[index3];
			global::UnityEngine.Vector3 vector4 = wposList[index4];
			if (!CalcTriangleBendRestAngle(vector, vector2, vector3, vector4, out var restAngle))
			{
				return;
			}
			float num = vertexDepthList[v2];
			float num2 = vertexDepthList[v3];
			switch (clothParams.AlgorithmType)
			{
			case ClothParams.Algorithm.Algorithm_1:
				triangleBendData.Add(new TriangleBendConstraint.TriangleBendData
				{
					vindex0 = v0,
					vindex1 = v1,
					vindex2 = v2,
					vindex3 = v3,
					restAngle = restAngle,
					depth = (num + num2) * 0.5f
				});
				break;
			case ClothParams.Algorithm.Algorithm_2:
				if (!(restAngle * 57.29578f >= 90f))
				{
					global::Unity.Mathematics.float3 float5 = new global::UnityEngine.Vector3
					{
						x = vector4.x - vector3.x,
						y = vector4.y - vector3.y,
						z = vector4.z - vector3.z
					};
					global::Unity.Mathematics.float3 float6 = vector;
					global::Unity.Mathematics.float3 float7 = vector3;
					global::Unity.Mathematics.float3 float8 = vector4;
					float num3 = (float7.x - float6.x) * (float8.y - float6.y) - (float7.y - float6.y) * (float8.x - float6.x);
					float num4 = (float7.y - float6.y) * (float8.z - float6.z) - (float7.z - float6.z) * (float8.y - float6.y);
					float num5 = (float7.z - float6.z) * (float8.x - float6.x) - (float7.x - float6.x) * (float8.z - float6.z);
					float num6 = 1f / (float)global::System.Math.Sqrt(num3 * num3 + (num4 * num4 + num5 * num5));
					global::Unity.Mathematics.float3 float9 = vector2;
					global::Unity.Mathematics.float3 float10 = vector4;
					global::Unity.Mathematics.float3 float11 = vector3;
					float num7 = (float10.x - float9.x) * (float11.y - float9.y) - (float10.y - float9.y) * (float11.x - float9.x);
					float num8 = num4 * num6;
					float num9 = num5 * num6;
					float num10 = (float10.y - float9.y) * (float11.z - float9.z) - (float10.z - float9.z) * (float11.y - float9.y);
					float num11 = (float10.z - float9.z) * (float11.x - float9.x) - (float10.x - float9.x) * (float11.z - float9.z);
					float num12 = num3 * num6;
					float num13 = 1f / (float)global::System.Math.Sqrt(num7 * num7 + (num10 * num10 + num11 * num11));
					float num14 = num10 * num13;
					float num15 = num11 * num13;
					float num16 = num7 * num13;
					float num17 = float5.z * (num8 * num15 - num9 * num14) + (float5.x * (num9 * num16 - num12 * num15) + float5.y * (num12 * num14 - num8 * num16));
					float num18 = ((num17 != 0f) ? num17 : 1f);
					triangleBendData.Add(new TriangleBendConstraint.TriangleBendData
					{
						vindex0 = v0,
						vindex1 = v1,
						vindex2 = v2,
						vindex3 = v3,
						restAngle = restAngle * (((!(0f < num18)) ? 0f : 1f) - ((!(num18 < 0f)) ? 0f : 1f)),
						direction = num18,
						depth = (num + num2) * 0.5f
					});
				}
				break;
			}
		}

		private global::System.Collections.Generic.List<int> SortTetra(int v0, int v1, int v2, int v3, global::System.Collections.Generic.List<float> meshVertexDepthList)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			list.Add(v0);
			list.Add(v1);
			list.Add(v2);
			list.Add(v3);
			list.Sort((int a, int b) => (!(meshVertexDepthList[a] < meshVertexDepthList[b])) ? 1 : (-1));
			return list;
		}

		private global::System.Collections.Generic.List<int> CheckTetraDirection(int v0, int v1, int v2, int v3, global::System.Collections.Generic.HashSet<ulong> trianglePackSet, global::System.Collections.Generic.List<float> meshVertexDepthList)
		{
			ulong item = DataUtility.PackTriple(v0, v1, v2);
			ulong item2 = DataUtility.PackTriple(v0, v2, v3);
			ulong item3 = DataUtility.PackTriple(v0, v3, v1);
			ulong item4 = DataUtility.PackTriple(v1, v2, v3);
			global::System.Collections.Generic.List<ulong> list = new global::System.Collections.Generic.List<ulong>();
			list.Add(item);
			int count = list.Count;
			list.Add(item2);
			int count2 = list.Count;
			list.Add(item3);
			int count3 = list.Count;
			list.Add(item4);
			int count4 = list.Count;
			if (count4 >= 1)
			{
				int num = 0;
				do
				{
					if (!trianglePackSet.Contains(list[num]))
					{
						list.RemoveAt(num);
						count4 = list.Count;
					}
					else
					{
						count4 = list.Count;
						num++;
					}
				}
				while (num < count4);
			}
			global::System.Collections.Generic.List<int> list3;
			if (count4 != 0)
			{
				if (count4 >= 2)
				{
					list.Sort((ulong a, ulong b) =>
					{
						DataUtility.UnpackTriple(a, out var v7, out var v8, out var v9);
						DataUtility.UnpackTriple(b, out var v10, out var v11, out var v12);
						float num3 = meshVertexDepthList[v7];
						float num4 = meshVertexDepthList[v8];
						float num5 = meshVertexDepthList[v9];
						float num6 = meshVertexDepthList[v10];
						float num7 = meshVertexDepthList[v11];
						float num8 = meshVertexDepthList[v12];
						return (!((num3 + num4 + num5) / 3f > (num6 + num7 + num8) / 3f)) ? 1 : (-1);
					});
				}
				global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
				list2.Add(v0);
				list2.Add(v1);
				list2.Add(v2);
				list2.Add(v3);
				DataUtility.UnpackTriple(list[0], out var v4, out var v5, out var v6);
				bool flag = list2.Remove(v4);
				bool flag2 = list2.Remove(v5);
				bool flag3 = list2.Remove(v6);
				int num2 = list2[0];
				if (meshVertexDepthList[num2] == 0f)
				{
					list3 = null;
				}
				else
				{
					list3 = new global::System.Collections.Generic.List<int>();
					list3.Add(v4);
					list3.Add(v5);
					list3.Add(v6);
					list3.Add(num2);
				}
			}
			else
			{
				list3 = null;
			}
			return list3;
		}

		private bool CalcTriangleBendRestAngle(global::UnityEngine.Vector3 p0, global::UnityEngine.Vector3 p1, global::UnityEngine.Vector3 p2, global::UnityEngine.Vector3 p3, out float restAngle)
		{
			restAngle = 0f;
			if (!((float)global::System.Math.Sqrt((p3.z - p2.z) * (p3.z - p2.z) + ((p3.x - p2.x) * (p3.x - p2.x) + (p3.y - p2.y) * (p3.y - p2.y))) < 1E-06f))
			{
				float num3;
				float num4;
				float num5;
				if ((float)global::System.Math.Sqrt(((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) * (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z))))) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) * (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z))))) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) * (((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z))))))) > 1E-05f)
				{
					float num = ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) / (float)global::System.Math.Sqrt(((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) * (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z))))) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) * (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z))))) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) * (((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))))));
					float num2 = ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) / (float)global::System.Math.Sqrt(((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) * (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z))))) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) * (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z))))) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) * (((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))))));
					num3 = ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) / (float)global::System.Math.Sqrt(((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) * (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z))))) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) * (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z))))) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))) * (((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) / (((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) * ((p2.x - p0.x) * (p3.y - p0.y) - (p2.y - p0.y) * (p3.x - p0.x)) + (((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) * ((p2.y - p0.y) * (p3.z - p0.z) - (p2.z - p0.z) * (p3.y - p0.y)) + ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)) * ((p2.z - p0.z) * (p3.x - p0.x) - (p2.x - p0.x) * (p3.z - p0.z)))))));
					num4 = num2;
					num5 = num;
				}
				else
				{
					num4 = global::UnityEngine.Vector3.zero.x;
					num3 = global::UnityEngine.Vector3.zero.y;
					num5 = global::UnityEngine.Vector3.zero.z;
				}
				float num8;
				float num9;
				float num10;
				if ((float)global::System.Math.Sqrt(((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) * (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x))))) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) * (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x))))) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) * (((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x))))))) > 1E-05f)
				{
					float num6 = ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) / (float)global::System.Math.Sqrt(((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) * (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x))))) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) * (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x))))) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) * (((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))))));
					float num7 = ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) / (float)global::System.Math.Sqrt(((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) * (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x))))) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) * (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x))))) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) * (((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))))));
					num8 = ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) / (float)global::System.Math.Sqrt(((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) * (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x))))) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) * (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x))))) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))) * (((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) / (((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) * ((p2.y - p1.y) * (p3.x - p1.x) - (p2.x - p1.x) * (p3.y - p1.y)) + (((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) * ((p2.z - p1.z) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.z - p1.z)) + ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)) * ((p2.x - p1.x) * (p3.z - p1.z) - (p2.z - p1.z) * (p3.x - p1.x)))))));
					num9 = num7;
					num10 = num6;
				}
				else
				{
					num9 = global::UnityEngine.Vector3.zero.x;
					num8 = global::UnityEngine.Vector3.zero.y;
					num10 = global::UnityEngine.Vector3.zero.z;
				}
				float num11 = num5 * num10 + (num4 * num9 + num3 * num8);
				float num12 = -1f;
				float num13 = num11;
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				float num16 = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 & num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 > num12)) ? num12 : num13))))));
				float num17 = 1f;
				float num18 = num16;
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				restAngle = global::ReSekai.Decompiler.NativeImports.acosf((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
			}
			return !((float)global::System.Math.Sqrt((p3.z - p2.z) * (p3.z - p2.z) + ((p3.x - p2.x) * (p3.x - p2.x) + (p3.y - p2.y) * (p3.y - p2.y))) < 1E-06f);
		}

		private global::System.Collections.Generic.List<float> GetMeshVertexDepthList(int vertexCount, global::System.Collections.Generic.List<float> depthList)
		{
			global::System.Collections.Generic.List<float> list = new global::System.Collections.Generic.List<float>();
			if (vertexCount >= 1)
			{
				int num = 0;
				while (true)
				{
					int num2 = useVertexList.IndexOf(num);
					list.Add(((uint)num2 >> 31 << 31 != 0) ? 0f : depthList[num2]);
					if (vertexCount == num + 1)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		private global::System.Collections.Generic.List<int> GetUseParentVertexList(int vertexCount, global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<int>> vlink, global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, global::System.Collections.Generic.List<float> depthList)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<int> list3 = new global::System.Collections.Generic.List<int>();
			if (vertexCount >= 1)
			{
				int num = 0;
				while (true)
				{
					list.Add(-1);
					int num2 = useVertexList.IndexOf(num);
					if ((uint)num2 >> 31 << 31 == 0)
					{
						list2.Add(num2);
						if (IsFixedVertex(num2))
						{
							list3.Add(num2);
						}
					}
					if (vertexCount == num + 1)
					{
						break;
					}
					num++;
				}
			}
			global::System.Collections.Generic.List<global::UnityEngine.Vector3> list4 = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::System.Collections.Generic.List<float> nearFixedDistList = new global::System.Collections.Generic.List<float>();
			global::System.Collections.Generic.List<float> list5 = depthList;
			for (int num3 = 0; num3 < list5.Count; num3++)
			{
				global::System.Collections.Generic.List<int> list6 = useVertexList;
				float x = global::UnityEngine.Vector3.zero.x;
				float y = global::UnityEngine.Vector3.zero.y;
				float z = global::UnityEngine.Vector3.zero.z;
				global::UnityEngine.Vector3 vector = wposList[list6[num3]];
				global::System.Collections.Generic.List<int>.Enumerator enumerator = list3.GetEnumerator();
				float num4 = 10000f;
				float item = 0f;
				try
				{
					while (enumerator.MoveNext())
					{
						int current = enumerator.Current;
						int index = useVertexList[current];
						global::UnityEngine.Vector3 vector2 = wposList[index];
						if ((float)global::System.Math.Sqrt((vector.z - vector2.z) * (vector.z - vector2.z) + ((vector.x - vector2.x) * (vector.x - vector2.x) + (vector.y - vector2.y) * (vector.y - vector2.y))) < num4)
						{
							global::UnityEngine.Vector3 vector3 = wposList[index];
							float num5 = (float)global::System.Math.Sqrt((vector.z - vector2.z) * (vector.z - vector2.z) + ((vector.x - vector2.x) * (vector.x - vector2.x) + (vector.y - vector2.y) * (vector.y - vector2.y)));
							float x2 = vector3.x;
							float y2 = vector3.y;
							float z2 = vector3.z;
							item = (float)global::System.Math.Sqrt((vector.z - vector2.z) * (vector.z - vector2.z) + ((vector.x - vector2.x) * (vector.x - vector2.x) + (vector.y - vector2.y) * (vector.y - vector2.y)));
							z = z2;
							y = y2;
							x = x2;
							num4 = num5;
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				list4.Add(new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				});
				nearFixedDistList.Add(item);
				list5 = depthList;
			}
			if (list3.Count >= 1)
			{
				list2.Sort((int a, int b) =>
				{
					if (depthList[a] > depthList[b])
					{
						return -1;
					}
					return (depthList[a] < depthList[b]) ? 1 : ((!(nearFixedDistList[a] > nearFixedDistList[b])) ? 1 : (-1));
				});
				global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
				foreach (int item2 in list2)
				{
					if (!IsMoveVertex(item2))
					{
						continue;
					}
					int num6 = useVertexList[item2];
					global::UnityEngine.Vector3 vector4 = wposList[num6];
					global::UnityEngine.Vector3 vector5 = list4[item2];
					float num9;
					float num10;
					float num11;
					if ((float)global::System.Math.Sqrt((vector5.z - vector4.z) * (vector5.z - vector4.z) + ((vector5.x - vector4.x) * (vector5.x - vector4.x) + (vector5.y - vector4.y) * (vector5.y - vector4.y))) > 1E-05f)
					{
						float num7 = (vector5.z - vector4.z) / (float)global::System.Math.Sqrt((vector5.z - vector4.z) * (vector5.z - vector4.z) + ((vector5.x - vector4.x) * (vector5.x - vector4.x) + (vector5.y - vector4.y) * (vector5.y - vector4.y)));
						float num8 = (vector5.x - vector4.x) / (float)global::System.Math.Sqrt((vector5.z - vector4.z) * (vector5.z - vector4.z) + ((vector5.x - vector4.x) * (vector5.x - vector4.x) + (vector5.y - vector4.y) * (vector5.y - vector4.y)));
						num9 = (vector5.y - vector4.y) / (float)global::System.Math.Sqrt((vector5.z - vector4.z) * (vector5.z - vector4.z) + ((vector5.x - vector4.x) * (vector5.x - vector4.x) + (vector5.y - vector4.y) * (vector5.y - vector4.y)));
						num10 = num8;
						num11 = num7;
					}
					else
					{
						num10 = global::UnityEngine.Vector3.zero.x;
						num9 = global::UnityEngine.Vector3.zero.y;
						num11 = global::UnityEngine.Vector3.zero.z;
					}
					global::System.Collections.Generic.HashSet<int>.Enumerator enumerator3 = vlink[num6].GetEnumerator();
					float num12 = -10000f;
					bool flag = true;
					int num13 = -1;
					bool flag2;
					int value;
					try
					{
						while (true)
						{
							flag2 = flag;
							value = num13;
							if (!enumerator3.MoveNext())
							{
								break;
							}
							int current3 = enumerator3.Current;
							global::System.Collections.Generic.List<int> list7 = useVertexList;
							flag2 = flag;
							value = num13;
							flag2 = flag;
							value = num13;
							int num14 = list7.IndexOf(current3);
							if ((uint)num14 >> 31 << 31 != 0)
							{
								continue;
							}
							global::System.Collections.Generic.List<float> list8 = depthList;
							flag2 = flag;
							value = num13;
							flag2 = flag;
							value = num13;
							float num15 = list8[num14];
							global::System.Collections.Generic.List<float> list9 = depthList;
							flag2 = flag;
							value = num13;
							flag2 = flag;
							value = num13;
							if (num15 > list9[item2])
							{
								continue;
							}
							int num16 = current3;
							do
							{
								flag2 = true;
								value = -1;
								flag2 = flag;
								value = num13;
								if ((uint)list[num16] >> 31 << 31 == 0)
								{
									flag2 = flag;
									value = num13;
									num16 = list[num16];
									continue;
								}
								if (num16 != num6)
								{
									flag2 = flag;
									value = num13;
									global::UnityEngine.Vector3 vector6 = wposList[current3];
									float num19;
									float num20;
									float num21;
									if ((float)global::System.Math.Sqrt((vector6.z - vector4.z) * (vector6.z - vector4.z) + ((vector6.x - vector4.x) * (vector6.x - vector4.x) + (vector6.y - vector4.y) * (vector6.y - vector4.y))) > 1E-05f)
									{
										float num17 = (vector6.z - vector4.z) / (float)global::System.Math.Sqrt((vector6.z - vector4.z) * (vector6.z - vector4.z) + ((vector6.x - vector4.x) * (vector6.x - vector4.x) + (vector6.y - vector4.y) * (vector6.y - vector4.y)));
										float num18 = (vector6.x - vector4.x) / (float)global::System.Math.Sqrt((vector6.z - vector4.z) * (vector6.z - vector4.z) + ((vector6.x - vector4.x) * (vector6.x - vector4.x) + (vector6.y - vector4.y) * (vector6.y - vector4.y)));
										num19 = (vector6.y - vector4.y) / (float)global::System.Math.Sqrt((vector6.z - vector4.z) * (vector6.z - vector4.z) + ((vector6.x - vector4.x) * (vector6.x - vector4.x) + (vector6.y - vector4.y) * (vector6.y - vector4.y)));
										num20 = num18;
										num21 = num17;
									}
									else
									{
										num20 = global::UnityEngine.Vector3.zero.x;
										num19 = global::UnityEngine.Vector3.zero.y;
										num21 = global::UnityEngine.Vector3.zero.z;
									}
									if (num11 * num21 + (num10 * num20 + num9 * num19) > num12)
									{
										float num22 = num11 * num21 + (num10 * num20 + num9 * num19);
										bool flag3 = (uint)num14 >> 31 != 0;
										num13 = current3;
										flag = flag3;
										num12 = num22;
									}
								}
								break;
							}
							while (num16 != num6);
						}
						flag2 = flag;
						value = num13;
					}
					finally
					{
						enumerator3.Dispose();
					}
					if (!flag2)
					{
						list[num6] = value;
					}
				}
			}
			global::System.Collections.Generic.List<int> list10 = new global::System.Collections.Generic.List<int>();
			foreach (int useVertex in useVertexList)
			{
				list10.Add(useVertexList.IndexOf(list[useVertex]));
			}
			return list10;
		}

		private global::System.Collections.Generic.List<int> GetUseRootVertexList(global::System.Collections.Generic.List<int> parentVertexList)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<int> list2 = useVertexList;
			for (int num = 0; num < list2.Count; num++)
			{
				int num2 = parentVertexList[num];
				if ((uint)num2 >> 31 << 31 == 0)
				{
					while (true)
					{
						int num3 = parentVertexList[num2];
						if ((uint)num3 >> 31 << 31 != 0)
						{
							break;
						}
						num2 = num3;
					}
				}
				else
				{
					num2 = -1;
				}
				list.Add(num2);
				list2 = useVertexList;
			}
			return list;
		}

		private global::System.Collections.Generic.List<global::MagicaCloth.ClothData.VertexInfo> GetUseVertexInfoList(global::System.Collections.Generic.List<int> parentVertexList)
		{
			global::System.Collections.Generic.List<global::MagicaCloth.ClothData.VertexInfo> list = new global::System.Collections.Generic.List<global::MagicaCloth.ClothData.VertexInfo>();
			global::System.Collections.Generic.List<int> list2 = useVertexList;
			int num = 0;
			int count;
			while (true)
			{
				count = list2.Count;
				if (num >= count)
				{
					break;
				}
				VertexInfo vertexInfo = new VertexInfo();
				vertexInfo.vertexIndex = num;
				list.Add(vertexInfo);
				list2 = useVertexList;
				num++;
			}
			if (count >= 1)
			{
				int num2 = 0;
				while (true)
				{
					int num3 = parentVertexList[num2];
					if ((uint)num3 >> 31 << 31 == 0)
					{
						VertexInfo vertexInfo2 = list[num2];
						VertexInfo vertexInfo3 = (vertexInfo2.parentInfo = list[num3]);
						vertexInfo2.parentVertexIndex = num3;
						vertexInfo3.childVertexList.Add(num2);
						vertexInfo3.childInfoList.Add(vertexInfo2);
					}
					if (num2 + 1 >= useVertexList.Count)
					{
						break;
					}
					num2++;
				}
				return list;
			}
			return list;
		}

		private global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>> GetUseRootLineList(global::System.Collections.Generic.List<int> parentVertexList)
		{
			global::System.Collections.Generic.List<global::MagicaCloth.ClothData.VertexInfo> useVertexInfoList = GetUseVertexInfoList(parentVertexList);
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>();
			foreach (VertexInfo item in useVertexInfoList)
			{
				if ((uint)item.parentVertexIndex >> 31 << 31 == 0 || 0 >= item.childVertexList.Count)
				{
					continue;
				}
				int num = 0;
				while (true)
				{
					global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
					global::System.Collections.Generic.Queue<global::MagicaCloth.ClothData.VertexInfo> queue = new global::System.Collections.Generic.Queue<global::MagicaCloth.ClothData.VertexInfo>();
					list2.Add(item.vertexIndex);
					queue.Enqueue(useVertexInfoList[item.childVertexList[num]]);
					if (queue.Count >= 1)
					{
						do
						{
							VertexInfo vertexInfo = queue.Dequeue();
							list2.Add(vertexInfo.vertexIndex);
							foreach (int childVertex in vertexInfo.childVertexList)
							{
								queue.Enqueue(useVertexInfoList[childVertex]);
							}
						}
						while (queue.Count > 0);
					}
					list.Add(list2);
					if (num + 1 >= item.childVertexList.Count)
					{
						break;
					}
					num++;
				}
			}
			return list;
		}
	}
}
