using System;
using System.Collections.Generic;
using System.Linq;
using ReSekai.Decompiler;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaReductionMesh
{
	public class MeshData : ReductionMeshAccess
	{
		public class WeightData
		{
			public int boneIndex;

			public float boneWeight;
		}

		public class Vertex
		{
			public int meshIndex;

			public int vertexIndex;

			public global::UnityEngine.Vector3 wpos;

			public global::UnityEngine.Vector3 wnor;

			public global::UnityEngine.Vector3 wtan;

			public float tanw;

			public global::UnityEngine.Vector2 uv;

			public int parentIndex;

			public global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData> boneWeightList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData>();
		}

		public class MeshInfo
		{
			public int index;

			public global::UnityEngine.Mesh mesh;

			public int vertexCount;

			public global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex> vertexList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex>();
		}

		public class ShareVertex
		{
			public int sindex;

			public global::UnityEngine.Vector3 wpos;

			public global::UnityEngine.Vector3 wnor;

			public global::UnityEngine.Vector3 wtan;

			public float tanw;

			public global::UnityEngine.Vector2 uv;

			public global::UnityEngine.Matrix4x4 worldToLocalMatrix;

			public global::UnityEngine.Matrix4x4 bindpose;

			public global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData> boneWeightList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData>();

			public global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex> vertexList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex>();

			public global::System.Collections.Generic.HashSet<global::MagicaReductionMesh.MeshData.ShareVertex> linkShareVertexSet = new global::System.Collections.Generic.HashSet<global::MagicaReductionMesh.MeshData.ShareVertex>();

			public global::System.Collections.Generic.HashSet<global::MagicaReductionMesh.MeshData.Triangle> linkTriangleSet = new global::System.Collections.Generic.HashSet<global::MagicaReductionMesh.MeshData.Triangle>();

			public void AddLink(ShareVertex mv)
			{
				linkShareVertexSet.Add(mv);
			}

			public void ReplaseLink(ShareVertex old, ShareVertex mv)
			{
				if (linkShareVertexSet.Contains(old))
				{
					bool flag = linkShareVertexSet.Remove(old);
					linkShareVertexSet.Add(mv);
				}
			}

			public void RecalcCoordinate()
			{
				wpos = global::UnityEngine.Vector3.zero;
				wnor = global::UnityEngine.Vector3.zero;
				wtan = global::UnityEngine.Vector3.zero;
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex> list = vertexList;
				uv = global::UnityEngine.Vector2.zero;
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex>.Enumerator enumerator = list.GetEnumerator();
				int num = 0;
				try
				{
					while (enumerator.MoveNext())
					{
						Vertex current = enumerator.Current;
						if (current == null)
						{
							throw new global::System.NullReferenceException();
						}
						float z = wpos.z;
						float x = wpos.x;
						float y = wpos.y;
						float x2 = current.wpos.x;
						float y2 = current.wpos.y;
						float z2 = current.wpos.z;
						wpos = new global::UnityEngine.Vector3
						{
							x = x + x2,
							y = y + y2,
							z = z + z2
						};
						num++;
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				if (num >= 1)
				{
					float x3 = wpos.x;
					float y3 = wpos.y;
					float z3 = wpos.z;
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex> list2 = vertexList;
					wpos = new global::UnityEngine.Vector3
					{
						x = x3 / (float)num,
						y = y3 / (float)num,
						z = z3 / (float)num
					};
					global::UnityEngine.Vector3 vector = list2[0].wnor;
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex> list3 = vertexList;
					wnor = vector;
					global::UnityEngine.Vector3 vector2 = list3[0].wtan;
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex> list4 = vertexList;
					wtan = vector2;
					uv = list4[0].uv;
				}
			}

			public void CalcNormalTangentFromTriangle()
			{
				if (linkTriangleSet.Count < 1)
				{
					return;
				}
				global::System.Collections.Generic.HashSet<global::MagicaReductionMesh.MeshData.Triangle> hashSet = linkTriangleSet;
				wnor = global::UnityEngine.Vector3.zero;
				wtan = global::UnityEngine.Vector3.zero;
				foreach (Triangle item in hashSet)
				{
					if (item == null)
					{
						throw new global::System.NullReferenceException();
					}
					float x = wnor.x;
					float y = wnor.y;
					float x2 = item.wnor.x;
					float y2 = item.wnor.y;
					float z = wnor.z;
					float z2 = item.wnor.z;
					wnor = new global::UnityEngine.Vector3
					{
						x = x + x2,
						y = y + y2,
						z = z + z2
					};
					float x3 = wtan.x;
					float y3 = wtan.y;
					float z3 = wtan.z;
					float x4 = item.wtan.x;
					float y4 = item.wtan.y;
					float z4 = item.wtan.z;
					wtan = new global::UnityEngine.Vector3
					{
						x = x3 + x4,
						y = y3 + y4,
						z = z3 + z4
					};
				}
				float x5 = wnor.x;
				float y5 = wnor.y;
				float z5 = wnor.z;
				float z7;
				float y7;
				float x7;
				if ((float)global::System.Math.Sqrt(z5 * z5 + (x5 * x5 + y5 * y5)) > 1E-05f)
				{
					float x6 = wnor.x;
					float y6 = wnor.y;
					float z6 = wnor.z;
					float num = x6 / (float)global::System.Math.Sqrt(z5 * z5 + (x5 * x5 + y5 * y5));
					float num2 = y6 / (float)global::System.Math.Sqrt(z5 * z5 + (x5 * x5 + y5 * y5));
					z7 = z6 / (float)global::System.Math.Sqrt(z5 * z5 + (x5 * x5 + y5 * y5));
					y7 = num2;
					x7 = num;
				}
				else
				{
					x7 = global::UnityEngine.Vector3.zero.x;
					y7 = global::UnityEngine.Vector3.zero.y;
					z7 = global::UnityEngine.Vector3.zero.z;
				}
				wnor = new global::UnityEngine.Vector3
				{
					x = x7,
					y = y7,
					z = z7
				};
				float x8 = wtan.x;
				float y8 = wtan.y;
				float z8 = wtan.z;
				float z10;
				float y10;
				float x10;
				if ((float)global::System.Math.Sqrt(z8 * z8 + (x8 * x8 + y8 * y8)) > 1E-05f)
				{
					float x9 = wtan.x;
					float y9 = wtan.y;
					float z9 = wtan.z;
					float num3 = x9 / (float)global::System.Math.Sqrt(z8 * z8 + (x8 * x8 + y8 * y8));
					float num4 = y9 / (float)global::System.Math.Sqrt(z8 * z8 + (x8 * x8 + y8 * y8));
					z10 = z9 / (float)global::System.Math.Sqrt(z8 * z8 + (x8 * x8 + y8 * y8));
					y10 = num4;
					x10 = num3;
				}
				else
				{
					x10 = global::UnityEngine.Vector3.zero.x;
					y10 = global::UnityEngine.Vector3.zero.y;
					z10 = global::UnityEngine.Vector3.zero.z;
				}
				wtan = new global::UnityEngine.Vector3
				{
					x = x10,
					y = y10,
					z = z10
				};
			}

			public global::UnityEngine.Vector3 CalcLocalPos(global::UnityEngine.Vector3 pos)
			{
				global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Inverse(global::UnityEngine.Quaternion.LookRotation(wnor, wtan));
				float x = wpos.x;
				float y = wpos.y;
				float z = wpos.z;
				return quaternion2 * new global::UnityEngine.Vector3
				{
					x = pos.x - x,
					y = pos.y - y,
					z = pos.z - z
				};
			}

			public global::UnityEngine.Vector3 CalcLocalDir(global::UnityEngine.Vector3 dir)
			{
				return global::UnityEngine.Quaternion.Inverse(global::UnityEngine.Quaternion.LookRotation(wnor, wtan)) * dir;
			}

			public global::UnityEngine.Matrix4x4 CalcWorldToLocalMatrix()
			{
				return worldToLocalMatrix = global::UnityEngine.Matrix4x4.TRS(q: global::UnityEngine.Quaternion.LookRotation(wnor, wtan), pos: wpos, s: global::UnityEngine.Vector3.one).inverse;
			}

			public void CalcBoneWeight(ReductionMesh.ReductionWeightMode weightMode, float weightPow)
			{
				switch (weightMode)
				{
				case ReductionMesh.ReductionWeightMode.Distance:
					CalcBoneWeight_Distance(weightPow);
					break;
				case ReductionMesh.ReductionWeightMode.Average:
					CalcBoneWeight_Average();
					break;
				case ReductionMesh.ReductionWeightMode.DistanceAverage:
					CalcBoneWeight_DistanceAverage(weightPow);
					break;
				}
			}

			private void CalcBoneWeight_DistanceAverage(float weightPow)
			{
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex>.Enumerator enumerator = vertexList.GetEnumerator();
				float num = 0f;
				try
				{
					while (enumerator.MoveNext())
					{
						Vertex current = enumerator.Current;
						if (current == null)
						{
							throw new global::System.NullReferenceException();
						}
						float x = wpos.x;
						float y = wpos.y;
						float z = wpos.z;
						float x2 = current.wpos.x;
						float y2 = current.wpos.y;
						float z2 = current.wpos.z;
						num = ((!(num > (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))))) ? ((float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)))) : num);
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData> list = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData>();
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex>.Enumerator enumerator2 = vertexList.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						float num7;
						if (num > 1E-06f)
						{
							float x3 = enumerator2.Current.wpos.x;
							float y3 = enumerator2.Current.wpos.y;
							float z3 = enumerator2.Current.wpos.z;
							float x4 = wpos.x;
							float y4 = wpos.y;
							float z4 = wpos.z;
							float value;
							if (!(1f - (float)global::System.Math.Sqrt((z4 - z3) * (z4 - z3) + ((x4 - x3) * (x4 - x3) + (y4 - y3) * (y4 - y3))) / (num + num) < 0f))
							{
								float num2 = 1f - (float)global::System.Math.Sqrt((z4 - z3) * (z4 - z3) + ((x4 - x3) * (x4 - x3) + (y4 - y3) * (y4 - y3))) / (num + num);
								float num3 = 1f;
								float num4 = num2;
								uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
								uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
								value = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
							}
							else
							{
								value = 0f;
							}
							num7 = global::ReSekai.Decompiler.NativeImports.powf(value, weightPow);
						}
						else
						{
							num7 = 1f;
						}
						foreach (WeightData boneWeight2 in enumerator2.Current.boneWeightList)
						{
							WeightData w = boneWeight2;
							WeightData weightData = list.Find((WeightData wdata) =>
							{
								WeightData weightData2 = w;
								return wdata.boneIndex == weightData2.boneIndex;
							});
							if (weightData == null)
							{
								weightData = new WeightData();
								weightData.boneIndex = w.boneIndex;
								list.Add(weightData);
							}
							float boneWeight = w.boneWeight;
							weightData.boneWeight += num7 * boneWeight;
						}
					}
				}
				catch (global::System.Exception ex)
				{
					enumerator2.Dispose();
					if (ex == null)
					{
						throw new global::System.NullReferenceException();
					}
					throw;
				}
				enumerator2.Dispose();
				if (list.Count >= 2)
				{
					list.Sort((WeightData a, WeightData b) => (!(a.boneWeight - b.boneWeight > 0f)) ? 1 : (-1));
					int count = list.Count;
					if (count >= 5)
					{
						list.RemoveRange(4, count + -4);
					}
					AdjustWeight(list);
					if (list.Count < 1)
					{
						AdjustWeight(list);
						boneWeightList = list;
						return;
					}
					int num8 = 0;
					int count2;
					do
					{
						if (list[num8].boneWeight < 0.01f)
						{
							list.RemoveAt(num8);
							count2 = list.Count;
						}
						else
						{
							count2 = list.Count;
							num8++;
						}
					}
					while (num8 < count2);
				}
				AdjustWeight(list);
				boneWeightList = list;
			}

			private void CalcBoneWeight_Average()
			{
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData> list = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData>();
				foreach (Vertex vertex in vertexList)
				{
					foreach (WeightData boneWeight in vertex.boneWeightList)
					{
						WeightData w = boneWeight;
						WeightData weightData = list.Find((WeightData wdata) =>
						{
							WeightData weightData3 = w;
							return wdata.boneIndex == weightData3.boneIndex;
						});
						if (weightData == null)
						{
							weightData = new WeightData();
							weightData.boneIndex = w.boneIndex;
							list.Add(weightData);
						}
						WeightData weightData2 = w;
						weightData.boneWeight += weightData2.boneWeight;
					}
				}
				list.Sort((WeightData a, WeightData b) => (!(a.boneWeight - b.boneWeight > 0f)) ? 1 : (-1));
				int count = list.Count;
				if (count >= 5)
				{
					list.RemoveRange(4, count + -4);
				}
				AdjustWeight(list);
				if (list.Count >= 1)
				{
					int num = 0;
					int count2;
					do
					{
						if (list[num].boneWeight < 0.01f)
						{
							list.RemoveAt(num);
							count2 = list.Count;
						}
						else
						{
							count2 = list.Count;
							num++;
						}
					}
					while (num < count2);
				}
				AdjustWeight(list);
				boneWeightList = list;
			}

			private void AdjustWeight(global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData> sumlist)
			{
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData>.Enumerator enumerator = sumlist.GetEnumerator();
				float num = 0f;
				try
				{
					while (enumerator.MoveNext())
					{
						num += enumerator.Current.boneWeight;
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				foreach (WeightData item in sumlist)
				{
					float boneWeight = item.boneWeight;
					item.boneWeight = 1f / num * boneWeight;
				}
			}

			private void CalcBoneWeight_Distance(float weightPow)
			{
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex>.Enumerator enumerator = vertexList.GetEnumerator();
				float num = 0f;
				try
				{
					while (enumerator.MoveNext())
					{
						Vertex current = enumerator.Current;
						if (current == null)
						{
							throw new global::System.NullReferenceException();
						}
						float x = current.wpos.x;
						float y = current.wpos.y;
						float z = current.wpos.z;
						float x2 = wpos.x;
						float y2 = wpos.y;
						float z2 = wpos.z;
						num = ((!(num > (float)global::System.Math.Sqrt((z2 - z) * (z2 - z) + ((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y))))) ? ((float)global::System.Math.Sqrt((z2 - z) * (z2 - z) + ((x2 - x) * (x2 - x) + (y2 - y) * (y2 - y)))) : num);
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData> list = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData>();
				foreach (Vertex vertex in vertexList)
				{
					float num7;
					if (num > 0f)
					{
						float x3 = vertex.wpos.x;
						float y3 = vertex.wpos.y;
						float z3 = vertex.wpos.z;
						float x4 = wpos.x;
						float y4 = wpos.y;
						float z4 = wpos.z;
						float value;
						if (!(1f - (float)global::System.Math.Sqrt((z4 - z3) * (z4 - z3) + ((x4 - x3) * (x4 - x3) + (y4 - y3) * (y4 - y3))) / num + 0.001f < 0f))
						{
							float num2 = 1f - (float)global::System.Math.Sqrt((z4 - z3) * (z4 - z3) + ((x4 - x3) * (x4 - x3) + (y4 - y3) * (y4 - y3))) / num + 0.001f;
							float num3 = 1f;
							float num4 = num2;
							uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
							uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
							value = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
						}
						else
						{
							value = 0f;
						}
						num7 = global::ReSekai.Decompiler.NativeImports.powf(value, weightPow);
					}
					else
					{
						num7 = 1f;
					}
					foreach (WeightData boneWeight4 in vertex.boneWeightList)
					{
						WeightData w = boneWeight4;
						WeightData weightData = list.Find((WeightData wdata) =>
						{
							WeightData weightData3 = w;
							return wdata.boneIndex == weightData3.boneIndex;
						});
						if (weightData == null)
						{
							weightData = new WeightData();
							weightData.boneIndex = w.boneIndex;
							list.Add(weightData);
						}
						float boneWeight = w.boneWeight;
						float boneWeight2 = weightData.boneWeight;
						WeightData weightData2 = weightData;
						float boneWeight3;
						if (!(boneWeight2 + num7 * boneWeight < 0f))
						{
							float num8 = boneWeight2 + num7 * boneWeight;
							float num9 = 1f;
							float num10 = num8;
							uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
							uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
							boneWeight3 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
						}
						else
						{
							boneWeight3 = 0f;
						}
						weightData2.boneWeight = boneWeight3;
					}
				}
				list.Sort((WeightData a, WeightData b) => (!(a.boneWeight - b.boneWeight > 0f)) ? 1 : (-1));
				int count = list.Count;
				if (count >= 5)
				{
					list.RemoveRange(4, count + -4);
				}
				AdjustWeight(list);
				boneWeightList = list;
			}

			public global::UnityEngine.BoneWeight GetBoneWeight()
			{
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData> list = boneWeightList;
				global::UnityEngine.BoneWeight result = default;
				for (int num = 0; num < list.Count; num++)
				{
					WeightData weightData = list[num];
					if ((uint)num <= 3u)
					{
						switch (num)
						{
						case 3:
							result.boneIndex3 = weightData.boneIndex;
							result.weight3 = weightData.boneWeight;
							break;
						case 2:
							result.boneIndex2 = weightData.boneIndex;
							result.weight2 = weightData.boneWeight;
							break;
						case 1:
							result.boneIndex1 = weightData.boneIndex;
							result.weight1 = weightData.boneWeight;
							break;
						default:
							result.boneIndex0 = weightData.boneIndex;
							result.weight0 = weightData.boneWeight;
							break;
						}
					}
					list = boneWeightList;
				}
				return result;
			}
		}

		public class Triangle
		{
			public int tindex;

			public global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> shareVertexList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex>();

			public global::UnityEngine.Vector3 wnor;

			public global::UnityEngine.Vector3 wtan;

			public bool flipLock;

			public void GetEdge(out uint edge0, out uint edge1, out uint edge2)
			{
				ShareVertex shareVertex = shareVertexList[0];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
				int sindex = shareVertex.sindex;
				int sindex2 = list[1].sindex;
				edge0 = (uint)((sindex <= sindex2) ? ((sindex2 & 0xFFFF) | ((sindex & 0xFFFF) << 16)) : ((sindex & 0xFFFF) | ((sindex2 & 0xFFFF) << 16)));
				ShareVertex shareVertex2 = shareVertexList[1];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = shareVertexList;
				int sindex3 = shareVertex2.sindex;
				int sindex4 = list2[2].sindex;
				edge1 = (uint)((sindex3 <= sindex4) ? ((sindex4 & 0xFFFF) | ((sindex3 & 0xFFFF) << 16)) : ((sindex3 & 0xFFFF) | ((sindex4 & 0xFFFF) << 16)));
				ShareVertex shareVertex3 = shareVertexList[2];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list3 = shareVertexList;
				int sindex5 = shareVertex3.sindex;
				int sindex6 = list3[0].sindex;
				edge2 = (uint)((sindex5 <= sindex6) ? ((sindex6 & 0xFFFF) | ((sindex5 & 0xFFFF) << 16)) : ((sindex5 & 0xFFFF) | ((sindex6 & 0xFFFF) << 16)));
			}

			public global::UnityEngine.Vector3 CalcTriangleNormal()
			{
				ShareVertex shareVertex = shareVertexList[1];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x = shareVertex.wpos.x;
				float y = shareVertex.wpos.y;
				float z = shareVertex.wpos.z;
				ShareVertex shareVertex2 = list[0];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = shareVertexList;
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x2 = shareVertex2.wpos.x;
				float y2 = shareVertex2.wpos.y;
				float z2 = shareVertex2.wpos.z;
				ShareVertex shareVertex3 = list2[2];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list3 = shareVertexList;
				if (list3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x3 = shareVertex3.wpos.x;
				float y3 = shareVertex3.wpos.y;
				float z3 = shareVertex3.wpos.z;
				ShareVertex shareVertex4 = list3[0];
				float x4 = shareVertex4.wpos.x;
				float y4 = shareVertex4.wpos.y;
				float z4 = shareVertex4.wpos.z;
				float z5;
				float y5;
				float x5;
				if ((float)global::System.Math.Sqrt(((x - x2) * 1000f * ((y3 - y4) * 1000f) - (y - y2) * 1000f * ((x3 - x4) * 1000f)) * ((x - x2) * 1000f * ((y3 - y4) * 1000f) - (y - y2) * 1000f * ((x3 - x4) * 1000f)) + (((y - y2) * 1000f * ((z3 - z4) * 1000f) - (z - z2) * 1000f * ((y3 - y4) * 1000f)) * ((y - y2) * 1000f * ((z3 - z4) * 1000f) - (z - z2) * 1000f * ((y3 - y4) * 1000f)) + ((z - z2) * 1000f * ((x3 - x4) * 1000f) - (x - x2) * 1000f * ((z3 - z4) * 1000f)) * ((z - z2) * 1000f * ((x3 - x4) * 1000f) - (x - x2) * 1000f * ((z3 - z4) * 1000f)))) > 1E-05f)
				{
					float num = ((y - y2) * 1000f * ((z3 - z4) * 1000f) - (z - z2) * 1000f * ((y3 - y4) * 1000f)) / (float)global::System.Math.Sqrt(((x - x2) * 1000f * ((y3 - y4) * 1000f) - (y - y2) * 1000f * ((x3 - x4) * 1000f)) * ((x - x2) * 1000f * ((y3 - y4) * 1000f) - (y - y2) * 1000f * ((x3 - x4) * 1000f)) + (((y - y2) * 1000f * ((z3 - z4) * 1000f) - (z - z2) * 1000f * ((y3 - y4) * 1000f)) * ((y - y2) * 1000f * ((z3 - z4) * 1000f) - (z - z2) * 1000f * ((y3 - y4) * 1000f)) + ((z - z2) * 1000f * ((x3 - x4) * 1000f) - (x - x2) * 1000f * ((z3 - z4) * 1000f)) * ((z - z2) * 1000f * ((x3 - x4) * 1000f) - (x - x2) * 1000f * ((z3 - z4) * 1000f))));
					float num2 = ((z - z2) * 1000f * ((x3 - x4) * 1000f) - (x - x2) * 1000f * ((z3 - z4) * 1000f)) / (float)global::System.Math.Sqrt(((x - x2) * 1000f * ((y3 - y4) * 1000f) - (y - y2) * 1000f * ((x3 - x4) * 1000f)) * ((x - x2) * 1000f * ((y3 - y4) * 1000f) - (y - y2) * 1000f * ((x3 - x4) * 1000f)) + (((y - y2) * 1000f * ((z3 - z4) * 1000f) - (z - z2) * 1000f * ((y3 - y4) * 1000f)) * ((y - y2) * 1000f * ((z3 - z4) * 1000f) - (z - z2) * 1000f * ((y3 - y4) * 1000f)) + ((z - z2) * 1000f * ((x3 - x4) * 1000f) - (x - x2) * 1000f * ((z3 - z4) * 1000f)) * ((z - z2) * 1000f * ((x3 - x4) * 1000f) - (x - x2) * 1000f * ((z3 - z4) * 1000f))));
					z5 = ((x - x2) * 1000f * ((y3 - y4) * 1000f) - (y - y2) * 1000f * ((x3 - x4) * 1000f)) / (float)global::System.Math.Sqrt(((x - x2) * 1000f * ((y3 - y4) * 1000f) - (y - y2) * 1000f * ((x3 - x4) * 1000f)) * ((x - x2) * 1000f * ((y3 - y4) * 1000f) - (y - y2) * 1000f * ((x3 - x4) * 1000f)) + (((y - y2) * 1000f * ((z3 - z4) * 1000f) - (z - z2) * 1000f * ((y3 - y4) * 1000f)) * ((y - y2) * 1000f * ((z3 - z4) * 1000f) - (z - z2) * 1000f * ((y3 - y4) * 1000f)) + ((z - z2) * 1000f * ((x3 - x4) * 1000f) - (x - x2) * 1000f * ((z3 - z4) * 1000f)) * ((z - z2) * 1000f * ((x3 - x4) * 1000f) - (x - x2) * 1000f * ((z3 - z4) * 1000f))));
					y5 = num2;
					x5 = num;
				}
				else
				{
					x5 = global::UnityEngine.Vector3.zero.x;
					y5 = global::UnityEngine.Vector3.zero.y;
					z5 = global::UnityEngine.Vector3.zero.z;
				}
				wnor = new global::UnityEngine.Vector3
				{
					x = x5,
					y = y5,
					z = z5
				};
				float x6 = wnor.x;
				float y6 = wnor.y;
				float z6 = wnor.z;
				if ((float)global::System.Math.Sqrt(x6 * x6 + y6 * y6 + z6 * z6) <= 0.001f)
				{
					global::UnityEngine.Debug.LogError($"CalcTriangleNormal Invalid! ({shareVertexList[0].sindex},{shareVertexList[1].sindex},{shareVertexList[2].sindex})");
				}
				return wnor;
			}

			public void Flip()
			{
				ShareVertex value = shareVertexList[1];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
				list[1] = list[2];
				shareVertexList[2] = value;
				float x = wnor.x;
				float y = wnor.y;
				float z = wnor.z;
				wnor = new global::UnityEngine.Vector3
				{
					x = -x,
					y = -y,
					z = -z
				};
			}

			public global::UnityEngine.Vector3 CalcTriangleTangent()
			{
				ShareVertex shareVertex = shareVertexList[0];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x = shareVertex.wpos.x;
				float y = shareVertex.wpos.y;
				float z = shareVertex.wpos.z;
				ShareVertex shareVertex2 = list[1];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = shareVertexList;
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x2 = shareVertex2.wpos.x;
				float y2 = shareVertex2.wpos.y;
				float z2 = shareVertex2.wpos.z;
				ShareVertex shareVertex3 = list2[2];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list3 = shareVertexList;
				if (list3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x3 = shareVertex3.wpos.x;
				float y3 = shareVertex3.wpos.y;
				float z3 = shareVertex3.wpos.z;
				ShareVertex shareVertex4 = list3[0];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list4 = shareVertexList;
				float x4 = shareVertex4.uv.x;
				float y4 = shareVertex4.uv.y;
				ShareVertex shareVertex5 = list4[1];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list5 = shareVertexList;
				float x5 = shareVertex5.uv.x;
				float y5 = shareVertex5.uv.y;
				ShareVertex shareVertex6 = list5[2];
				float x6 = shareVertex6.uv.x;
				float y6 = shareVertex6.uv.y;
				float x7;
				float y7;
				float z4;
				if ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4) == 0f)
				{
					x7 = global::UnityEngine.Vector3.zero.x;
					y7 = global::UnityEngine.Vector3.zero.y;
					z4 = global::UnityEngine.Vector3.zero.z;
					global::UnityEngine.Debug.LogError("Calc tangent area = 0!");
				}
				else
				{
					float num = -((x2 - x) * (y6 - y4) - (x3 - x) * (y5 - y4)) * (1f / ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)));
					float num2 = -((y2 - y) * (y6 - y4) - (y3 - y) * (y5 - y4)) * (1f / ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)));
					z4 = 1f / ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * -((z2 - z) * (y6 - y4) - (z3 - z) * (y5 - y4));
					y7 = num2;
					x7 = num;
				}
				wtan = new global::UnityEngine.Vector3
				{
					x = x7,
					y = y7,
					z = z4
				};
				return new global::UnityEngine.Vector3
				{
					x = x7,
					y = y7,
					z = z4
				};
			}

			public ShareVertex GetNonEdgeVertex(int edgev0, int edgev1)
			{
				return shareVertexList.Find((ShareVertex sv) =>
				{
					int sindex = sv.sindex;
					return sindex != edgev0 && sindex != edgev1;
				});
			}

			public ulong GetTriangleHash()
			{
				ShareVertex shareVertex = shareVertexList[0];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
				int sindex = shareVertex.sindex;
				ShareVertex shareVertex2 = list[1];
				return Utility.PackTriple(sindex, shareVertex2.sindex, shareVertexList[2].sindex);
			}

			public static float GetTriangleArea(ShareVertex sv0, ShareVertex sv1, ShareVertex sv2)
			{
				float y = sv1.wpos.y;
				float z = sv1.wpos.z;
				float x = sv1.wpos.x;
				float x2 = sv0.wpos.x;
				float y2 = sv0.wpos.y;
				float z2 = sv0.wpos.z;
				float x3 = sv2.wpos.x;
				float y3 = sv2.wpos.y;
				float z3 = sv2.wpos.z;
				return (float)global::System.Math.Sqrt(((x - x2) * (y3 - y2) - (y - y2) * (x3 - x2)) * ((x - x2) * (y3 - y2) - (y - y2) * (x3 - x2)) + (((y - y2) * (z3 - z2) - (z - z2) * (y3 - y2)) * ((y - y2) * (z3 - z2) - (z - z2) * (y3 - y2)) + ((z - z2) * (x3 - x2) - (x - x2) * (z3 - z2)) * ((z - z2) * (x3 - x2) - (x - x2) * (z3 - z2))));
			}

			public override string ToString()
			{
				object[] array = new object[4]
				{
					tindex,
					shareVertexList[0].sindex,
					shareVertexList[1].sindex,
					null
				};
				object obj = shareVertexList[2].sindex;
				if (obj != null)
				{
					array[3] = obj;
					return string.Format("<{0}>({1},{2},{3})", array);
				}
				array[3] = obj;
				return string.Format("<{0}>({1},{2},{3})", array);
			}
		}

		private class Line
		{
			public global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> shareVertexList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex>();
		}

		public enum UvWrapMode
		{
			None,
			Sphere
		}

		public class Square
		{
			public ulong shash;

			public global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Triangle> triangleList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Triangle>();

			public float angle;

			public override string ToString()
			{
				object[] array = new object[4]
				{
					shash,
					triangleList[0],
					triangleList[1],
					null
				};
				object obj = angle;
				if (obj != null)
				{
					array[3] = obj;
					return string.Format("[{0}] {1} - {2} ang:{3}", array);
				}
				array[3] = obj;
				return string.Format("[{0}] {1} - {2} ang:{3}", array);
			}
		}

		public class Tetra
		{
			public global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> shareVertexList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex>();

			public global::UnityEngine.Vector3 circumCenter;

			public float circumRadius;

			public global::UnityEngine.Vector3 tetraCenter;

			public float tetraSize;

			public Tetra()
			{
			}

			public Tetra(ShareVertex a, ShareVertex b, ShareVertex c, ShareVertex d)
			{
				shareVertexList.Add(a);
				shareVertexList.Add(b);
				shareVertexList.Add(c);
				shareVertexList.Add(d);
				CalcSize();
			}

			public ulong GetTetraHash()
			{
				ShareVertex shareVertex = shareVertexList[0];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
				int sindex = shareVertex.sindex;
				ShareVertex shareVertex2 = list[1];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = shareVertexList;
				int sindex2 = shareVertex2.sindex;
				ShareVertex shareVertex3 = list2[2];
				return Utility.PackQuater(sindex, sindex2, shareVertex3.sindex, shareVertexList[3].sindex);
			}

			public void CalcCircumcircle()
			{
				ShareVertex shareVertex = shareVertexList[0];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
				float x = shareVertex.wpos.x;
				float y = shareVertex.wpos.y;
				float z = shareVertex.wpos.z;
				ShareVertex shareVertex2 = list[1];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = shareVertexList;
				float x2 = shareVertex2.wpos.x;
				float y2 = shareVertex2.wpos.y;
				float z2 = shareVertex2.wpos.z;
				ShareVertex shareVertex3 = list2[2];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list3 = shareVertexList;
				float x3 = shareVertex3.wpos.x;
				float y3 = shareVertex3.wpos.y;
				float z3 = shareVertex3.wpos.z;
				ShareVertex shareVertex4 = list3[3];
				float x4 = shareVertex4.wpos.x;
				float y4 = shareVertex4.wpos.y;
				float z4 = shareVertex4.wpos.z;
				float num = global::Unity.Mathematics.math.determinant(new global::Unity.Mathematics.float4x4
				{
					c0 = 
					{
						x = x,
						y = y,
						z = z,
						w = 1f
					},
					c1 = 
					{
						x = x2,
						y = y2,
						z = z2,
						w = 1f
					},
					c2 = 
					{
						x = x3,
						y = y3,
						z = z3,
						w = 1f
					},
					c3 = 
					{
						x = x4,
						y = y4,
						z = z4,
						w = 1f
					}
				});
				float num2 = global::Unity.Mathematics.math.determinant(new global::Unity.Mathematics.float4x4
				{
					c0 = 
					{
						x = x * x + y * y + z * z,
						y = y,
						z = z,
						w = 1f
					},
					c1 = 
					{
						x = x2 * x2 + y2 * y2 + z2 * z2,
						y = y2,
						z = z2,
						w = 1f
					},
					c2 = 
					{
						x = x3 * x3 + y3 * y3 + z3 * z3,
						y = y3,
						z = z3,
						w = 1f
					},
					c3 = 
					{
						x = x4 * x4 + y4 * y4 + z4 * z4,
						y = y4,
						z = z4,
						w = 1f
					}
				});
				float num3 = global::Unity.Mathematics.math.determinant(new global::Unity.Mathematics.float4x4
				{
					c0 = 
					{
						x = x * x + y * y + z * z,
						y = x,
						z = z,
						w = 1f
					},
					c1 = 
					{
						x = x2 * x2 + y2 * y2 + z2 * z2,
						y = x2,
						z = z2,
						w = 1f
					},
					c2 = 
					{
						x = x3 * x3 + y3 * y3 + z3 * z3,
						y = x3,
						z = z3,
						w = 1f
					},
					c3 = 
					{
						x = x4 * x4 + y4 * y4 + z4 * z4,
						y = x4,
						z = z4,
						w = 1f
					}
				});
				float num4 = global::Unity.Mathematics.math.determinant(new global::Unity.Mathematics.float4x4
				{
					c0 = 
					{
						x = x * x + y * y + z * z,
						y = x,
						z = y,
						w = 1f
					},
					c1 = 
					{
						x = x2 * x2 + y2 * y2 + z2 * z2,
						y = x2,
						z = y2,
						w = 1f
					},
					c2 = 
					{
						x = x3 * x3 + y3 * y3 + z3 * z3,
						y = x3,
						z = y3,
						w = 1f
					},
					c3 = 
					{
						x = x4 * x4 + y4 * y4 + z4 * z4,
						y = x4,
						z = y4,
						w = 1f
					}
				});
				float num5 = global::Unity.Mathematics.math.determinant(new global::Unity.Mathematics.float4x4
				{
					c0 = 
					{
						x = x * x + y * y + z * z,
						y = x,
						z = y,
						w = z
					},
					c1 = 
					{
						x = x2 * x2 + y2 * y2 + z2 * z2,
						y = x2,
						z = y2,
						w = z2
					},
					c2 = 
					{
						x = x3 * x3 + y3 * y3 + z3 * z3,
						y = x3,
						z = y3,
						w = z3
					},
					c3 = 
					{
						x = x4 * x4 + y4 * y4 + z4 * z4,
						y = x4,
						z = y4,
						w = z4
					}
				});
				circumCenter.x = num2 / (num + num);
				circumCenter.y = -num3 / (num + num);
				circumCenter.z = num4 / (num + num);
				circumRadius = (float)global::System.Math.Sqrt(num2 * num2 + num3 * num3 + num4 * num4 + num * -4f * num5) / (global::System.Math.Abs(num) + global::System.Math.Abs(num));
			}

			public bool IntersectCircumcircle(global::UnityEngine.Vector3 pos)
			{
				float x = circumCenter.x;
				float y = circumCenter.y;
				float z = circumCenter.z;
				float num = circumRadius;
				return (float)global::System.Math.Sqrt((pos.z - z) * (pos.z - z) + ((pos.x - x) * (pos.x - x) + (pos.y - y) * (pos.y - y))) <= num;
			}

			public bool CheckSame(Tetra tri)
			{
				if (tri == null)
				{
					throw new global::System.NullReferenceException();
				}
				float y = circumCenter.y;
				float z = circumCenter.z;
				float x = circumCenter.x;
				float x2 = tri.circumCenter.x;
				float y2 = tri.circumCenter.y;
				float z2 = tri.circumCenter.z;
				if ((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)) < 9.9999994E-11f)
				{
					return circumRadius == tri.circumRadius;
				}
				return false;
			}

			public bool ContainsPoint(ShareVertex p1)
			{
				return shareVertexList.Contains(p1);
			}

			public bool ContainsPoint(ShareVertex p1, ShareVertex p2, ShareVertex p3, ShareVertex p4)
			{
				if (!shareVertexList.Contains(p1))
				{
					if (shareVertexList.Contains(p2))
					{
						return true;
					}
					if (shareVertexList.Contains(p3))
					{
						return true;
					}
					return shareVertexList.Contains(p4);
				}
				return true;
			}

			public void CalcSize()
			{
				ShareVertex shareVertex = shareVertexList[0];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
				float x = shareVertex.wpos.x;
				float y = shareVertex.wpos.y;
				float z = shareVertex.wpos.z;
				ShareVertex shareVertex2 = list[1];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = shareVertexList;
				float z2 = shareVertex2.wpos.z;
				float x2 = shareVertex2.wpos.x;
				float y2 = shareVertex2.wpos.y;
				ShareVertex shareVertex3 = list2[2];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list3 = shareVertexList;
				float x3 = shareVertex3.wpos.x;
				float y3 = shareVertex3.wpos.y;
				float z3 = shareVertex3.wpos.z;
				ShareVertex shareVertex4 = list3[3];
				float x4 = shareVertex4.wpos.x;
				float y4 = shareVertex4.wpos.y;
				float z4 = shareVertex4.wpos.z;
				tetraCenter = new global::UnityEngine.Vector3
				{
					x = (x + x2 + x3 + x4) * 0.25f,
					y = (y + y2 + y3 + y4) * 0.25f,
					z = (z + z2 + z3 + z4) * 0.25f
				};
				float x5 = tetraCenter.x;
				float y5 = tetraCenter.y;
				float z5 = tetraCenter.z;
				float x6 = tetraCenter.x;
				float y6 = tetraCenter.y;
				float z6 = tetraCenter.z;
				if (1 == 0)
				{
				}
				float x7 = tetraCenter.x;
				float y7 = tetraCenter.y;
				float z7 = tetraCenter.z;
				tetraSize = ((((!((float)global::System.Math.Sqrt((z - (z + z2 + z3 + z4) * 0.25f) * (z - (z + z2 + z3 + z4) * 0.25f) + ((x - (x + x2 + x3 + x4) * 0.25f) * (x - (x + x2 + x3 + x4) * 0.25f) + (y - (y + y2 + y3 + y4) * 0.25f) * (y - (y + y2 + y3 + y4) * 0.25f))) > (float)global::System.Math.Sqrt((z2 - z5) * (z2 - z5) + ((x2 - x5) * (x2 - x5) + (y2 - y5) * (y2 - y5))))) ? ((float)global::System.Math.Sqrt((z2 - z5) * (z2 - z5) + ((x2 - x5) * (x2 - x5) + (y2 - y5) * (y2 - y5)))) : ((float)global::System.Math.Sqrt((z - (z + z2 + z3 + z4) * 0.25f) * (z - (z + z2 + z3 + z4) * 0.25f) + ((x - (x + x2 + x3 + x4) * 0.25f) * (x - (x + x2 + x3 + x4) * 0.25f) + (y - (y + y2 + y3 + y4) * 0.25f) * (y - (y + y2 + y3 + y4) * 0.25f))))) > ((!((float)global::System.Math.Sqrt((z3 - z6) * (z3 - z6) + ((x3 - x6) * (x3 - x6) + (y3 - y6) * (y3 - y6))) > (float)global::System.Math.Sqrt((z4 - z7) * (z4 - z7) + ((x4 - x7) * (x4 - x7) + (y4 - y7) * (y4 - y7))))) ? ((float)global::System.Math.Sqrt((z4 - z7) * (z4 - z7) + ((x4 - x7) * (x4 - x7) + (y4 - y7) * (y4 - y7)))) : ((float)global::System.Math.Sqrt((z3 - z6) * (z3 - z6) + ((x3 - x6) * (x3 - x6) + (y3 - y6) * (y3 - y6)))))) ? ((!((float)global::System.Math.Sqrt((z - (z + z2 + z3 + z4) * 0.25f) * (z - (z + z2 + z3 + z4) * 0.25f) + ((x - (x + x2 + x3 + x4) * 0.25f) * (x - (x + x2 + x3 + x4) * 0.25f) + (y - (y + y2 + y3 + y4) * 0.25f) * (y - (y + y2 + y3 + y4) * 0.25f))) > (float)global::System.Math.Sqrt((z2 - z5) * (z2 - z5) + ((x2 - x5) * (x2 - x5) + (y2 - y5) * (y2 - y5))))) ? ((float)global::System.Math.Sqrt((z2 - z5) * (z2 - z5) + ((x2 - x5) * (x2 - x5) + (y2 - y5) * (y2 - y5)))) : ((float)global::System.Math.Sqrt((z - (z + z2 + z3 + z4) * 0.25f) * (z - (z + z2 + z3 + z4) * 0.25f) + ((x - (x + x2 + x3 + x4) * 0.25f) * (x - (x + x2 + x3 + x4) * 0.25f) + (y - (y + y2 + y3 + y4) * 0.25f) * (y - (y + y2 + y3 + y4) * 0.25f))))) : ((!((float)global::System.Math.Sqrt((z3 - z6) * (z3 - z6) + ((x3 - x6) * (x3 - x6) + (y3 - y6) * (y3 - y6))) > (float)global::System.Math.Sqrt((z4 - z7) * (z4 - z7) + ((x4 - x7) * (x4 - x7) + (y4 - y7) * (y4 - y7))))) ? ((float)global::System.Math.Sqrt((z4 - z7) * (z4 - z7) + ((x4 - x7) * (x4 - x7) + (y4 - y7) * (y4 - y7)))) : ((float)global::System.Math.Sqrt((z3 - z6) * (z3 - z6) + ((x3 - x6) * (x3 - x6) + (y3 - y6) * (y3 - y6))))));
			}

			public bool Verification()
			{
				ShareVertex shareVertex = shareVertexList[0];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
				float z = shareVertex.wpos.z;
				float x = shareVertex.wpos.x;
				float y = shareVertex.wpos.y;
				ShareVertex shareVertex2 = list[1];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = shareVertexList;
				float x2 = shareVertex2.wpos.x;
				float y2 = shareVertex2.wpos.y;
				float z2 = shareVertex2.wpos.z;
				ShareVertex shareVertex3 = list2[2];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list3 = shareVertexList;
				float x3 = shareVertex3.wpos.x;
				float y3 = shareVertex3.wpos.y;
				float z3 = shareVertex3.wpos.z;
				ShareVertex shareVertex4 = list3[3];
				float x4 = shareVertex4.wpos.x;
				float y4 = shareVertex4.wpos.y;
				float z4 = shareVertex4.wpos.z;
				if (!((float)global::System.Math.Sqrt(((x - x2) * (y - y3) - (y - y2) * (x - x3)) * ((x - x2) * (y - y3) - (y - y2) * (x - x3)) + (((y - y2) * (z - z3) - (z - z2) * (y - y3)) * ((y - y2) * (z - z3) - (z - z2) * (y - y3)) + ((z - z2) * (x - x3) - (x - x2) * (z - z3)) * ((z - z2) * (x - x3) - (x - x2) * (z - z3)))) < 1E-05f))
				{
					float num3;
					float num4;
					float num5;
					if ((float)global::System.Math.Sqrt(((x - x2) * (y - y3) - (y - y2) * (x - x3)) * ((x - x2) * (y - y3) - (y - y2) * (x - x3)) + (((y - y2) * (z - z3) - (z - z2) * (y - y3)) * ((y - y2) * (z - z3) - (z - z2) * (y - y3)) + ((z - z2) * (x - x3) - (x - x2) * (z - z3)) * ((z - z2) * (x - x3) - (x - x2) * (z - z3)))) > 1E-05f)
					{
						float num = ((x - x2) * (y - y3) - (y - y2) * (x - x3)) / (float)global::System.Math.Sqrt(((x - x2) * (y - y3) - (y - y2) * (x - x3)) * ((x - x2) * (y - y3) - (y - y2) * (x - x3)) + (((y - y2) * (z - z3) - (z - z2) * (y - y3)) * ((y - y2) * (z - z3) - (z - z2) * (y - y3)) + ((z - z2) * (x - x3) - (x - x2) * (z - z3)) * ((z - z2) * (x - x3) - (x - x2) * (z - z3))));
						float num2 = ((y - y2) * (z - z3) - (z - z2) * (y - y3)) / (float)global::System.Math.Sqrt(((x - x2) * (y - y3) - (y - y2) * (x - x3)) * ((x - x2) * (y - y3) - (y - y2) * (x - x3)) + (((y - y2) * (z - z3) - (z - z2) * (y - y3)) * ((y - y2) * (z - z3) - (z - z2) * (y - y3)) + ((z - z2) * (x - x3) - (x - x2) * (z - z3)) * ((z - z2) * (x - x3) - (x - x2) * (z - z3))));
						num3 = ((z - z2) * (x - x3) - (x - x2) * (z - z3)) / (float)global::System.Math.Sqrt(((x - x2) * (y - y3) - (y - y2) * (x - x3)) * ((x - x2) * (y - y3) - (y - y2) * (x - x3)) + (((y - y2) * (z - z3) - (z - z2) * (y - y3)) * ((y - y2) * (z - z3) - (z - z2) * (y - y3)) + ((z - z2) * (x - x3) - (x - x2) * (z - z3)) * ((z - z2) * (x - x3) - (x - x2) * (z - z3))));
						num4 = num2;
						num5 = num;
					}
					else
					{
						num4 = global::UnityEngine.Vector3.zero.x;
						num3 = global::UnityEngine.Vector3.zero.y;
						num5 = global::UnityEngine.Vector3.zero.z;
					}
					float num6 = tetraSize;
					return !(global::System.Math.Abs((z4 - z) * num5 + ((x4 - x) * num4 + (y4 - y) * num3)) < num6 * 0.2f);
				}
				return false;
			}
		}

		private class LinkInfo
		{
			public ShareVertex sv;

			public float length;

			public int count;
		}

		internal class VertexLengthInfo
		{
			public ShareVertex sv;

			public float length;
		}

		public global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex> originalVertexList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex>();

		public global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.MeshInfo> meshInfoList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.MeshInfo>();

		public global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> shareVertexList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex>();

		private global::System.Collections.Generic.Dictionary<ulong, global::MagicaReductionMesh.MeshData.Triangle> triangleDict = new global::System.Collections.Generic.Dictionary<ulong, global::MagicaReductionMesh.MeshData.Triangle>();

		private global::System.Collections.Generic.Dictionary<uint, global::MagicaReductionMesh.MeshData.Line> lineDict = new global::System.Collections.Generic.Dictionary<uint, global::MagicaReductionMesh.MeshData.Line>();

		public global::System.Collections.Generic.List<global::UnityEngine.Transform> boneList = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();

		private global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Tetra> tetraList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Tetra>();

		private float weightPow = 1.5f;

		private int maxWeightCount = 4;

		private float sameSurfaceAngle = 80f;

		private bool removeSameTrianglePair = true;

		private float removeSameTrianglePairAngle = 10f;

		public int VertexCount => shareVertexList.Count;

		public int LineCount => lineDict.Count;

		public int TriangleCount => triangleDict.Count;

		public int TetraCount => tetraList.Count;

		public int MeshCount => meshInfoList.Count;

		public float WeightPow
		{
			get
			{
				return weightPow;
			}
			set
			{
				weightPow = value;
			}
		}

		public int MaxWeightCount
		{
			get
			{
				return maxWeightCount;
			}
			set
			{
				maxWeightCount = value;
			}
		}

		public float SameSurfaceAngle
		{
			get
			{
				return sameSurfaceAngle;
			}
			set
			{
				sameSurfaceAngle = value;
			}
		}

		public bool RemoveSameTrianglePair
		{
			get
			{
				return removeSameTrianglePair;
			}
			set
			{
				removeSameTrianglePair = value;
			}
		}

		public float RemoveSameTrianglePairAngle
		{
			get
			{
				return removeSameTrianglePairAngle;
			}
			set
			{
				removeSameTrianglePairAngle = value;
			}
		}

		public int AddMesh(bool isSkinning, global::UnityEngine.Mesh mesh, global::System.Collections.Generic.List<global::UnityEngine.Transform> bones, global::UnityEngine.Matrix4x4[] bindPoseList, global::UnityEngine.BoneWeight[] boneWeightList)
		{
			int num = meshInfoList.Count();
			MeshInfo meshInfo = new MeshInfo();
			meshInfo.mesh = mesh;
			meshInfo.index = num;
			meshInfo.vertexCount = mesh.vertexCount;
			meshInfoList.Add(meshInfo);
			CalcMeshWorldPositionNormalTangent(isSkinning, mesh, bones, bindPoseList, boneWeightList, out var wposList, out var wnorList, out var wtanList);
			int count = wnorList.Count;
			int count2 = wtanList.Count;
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			if (bones != null)
			{
				foreach (global::UnityEngine.Transform bone in bones)
				{
					int num2 = boneList.IndexOf(bone);
					if ((uint)num2 >> 31 << 31 != 0)
					{
						boneList.Add(bone);
						num2 = boneList.Count + -1;
					}
					list.Add(num2);
				}
			}
			global::UnityEngine.Vector2[] uv = mesh.uv;
			bool flag = uv == null || wposList.Count != uv.Length;
			int count3 = shareVertexList.Count;
			if (0L < wposList.Count)
			{
				int num3 = 0;
				long num4 = 0L;
				while (true)
				{
					Vertex vertex = new Vertex();
					vertex.meshIndex = num;
					vertex.vertexIndex = num3;
					vertex.wpos = wposList[num3];
					if (count >= 1)
					{
						vertex.wnor = wnorList[num3];
					}
					if (count2 >= 1)
					{
						global::UnityEngine.Vector4 vector = wtanList[num3];
						vertex.wtan = new global::UnityEngine.Vector3
						{
							x = vector.x,
							y = vector.y,
							z = vector.z
						};
						vertex.tanw = wtanList[num3].w;
					}
					if (!flag)
					{
						vertex.uv = uv[(nint)num4];
					}
					originalVertexList.Add(vertex);
					meshInfo.vertexList.Add(vertex);
					if (isSkinning)
					{
						if ((uint)num4 >= (uint)boneWeightList.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.BoneWeight boneWeight = boneWeightList[(nint)num4];
						if (boneWeight.weight0 > 0f)
						{
							WeightData weightData = new WeightData();
							weightData.boneIndex = list[boneWeight.boneIndex0];
							weightData.boneWeight = boneWeight.weight0;
							vertex.boneWeightList.Add(weightData);
						}
						if (boneWeight.weight1 > 0f)
						{
							WeightData weightData2 = new WeightData();
							weightData2.boneIndex = list[boneWeight.boneIndex1];
							weightData2.boneWeight = boneWeight.weight1;
							vertex.boneWeightList.Add(weightData2);
						}
						if (boneWeight.weight2 > 0f)
						{
							WeightData weightData3 = new WeightData();
							weightData3.boneIndex = list[boneWeight.boneIndex2];
							weightData3.boneWeight = boneWeight.weight2;
							vertex.boneWeightList.Add(weightData3);
						}
						if (boneWeight.weight3 > 0f)
						{
							WeightData weightData4 = new WeightData();
							weightData4.boneIndex = list[boneWeight.boneIndex3];
							weightData4.boneWeight = boneWeight.weight3;
							vertex.boneWeightList.Add(weightData4);
						}
					}
					else
					{
						WeightData weightData4 = new WeightData();
						global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData> boneWeightList2 = vertex.boneWeightList;
						weightData4.boneIndex = 0;
						weightData4.boneWeight = 1f;
						boneWeightList2.Add(weightData4);
					}
					ShareVertex shareVertex = new ShareVertex();
					global::UnityEngine.Vector3 wpos = vertex.wpos;
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex> vertexList = shareVertex.vertexList;
					shareVertex.wpos = wpos;
					shareVertex.wnor = vertex.wnor;
					shareVertex.wtan = vertex.wtan;
					shareVertex.tanw = -1f;
					shareVertex.uv = vertex.uv;
					shareVertex.sindex = count3 + num3;
					vertexList.Add(vertex);
					vertex.parentIndex = shareVertex.sindex;
					shareVertex.CalcBoneWeight(parent.WeightMode, weightPow);
					shareVertexList.Add(shareVertex);
					if (num4 + 1L < wposList.Count)
					{
						num3++;
						num4++;
						continue;
					}
					break;
				}
			}
			int[] triangles = mesh.triangles;
			int num5 = triangles.Length;
			if (num5 >= 3)
			{
				if ((long)(uint)num5 == 0L)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num6 = 0L;
				int num7 = num5;
				int num8 = 0;
				while (true)
				{
					if ((uint)(num6 + 1L) >= (uint)num7)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num6 + 2L) >= (uint)num7)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = shareVertexList;
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num9 = triangles[num8];
					int num10 = triangles[num8 + 1];
					int num11 = triangles[num8 + 2];
					ShareVertex shareVertex2 = list2[num9 + count3];
					ShareVertex shareVertex3 = shareVertexList[num10 + count3];
					ShareVertex shareVertex4 = shareVertexList[num11 + count3];
					ulong key = Utility.PackTriple(shareVertex2.sindex, shareVertex3.sindex, shareVertex4.sindex);
					if (!triangleDict.ContainsKey(key))
					{
						shareVertex2.AddLink(shareVertex3);
						shareVertex2.AddLink(shareVertex4);
						shareVertex3.AddLink(shareVertex2);
						shareVertex3.AddLink(shareVertex4);
						shareVertex4.AddLink(shareVertex2);
						shareVertex4.AddLink(shareVertex3);
						Triangle triangle = new Triangle();
						triangle.shareVertexList.Add(shareVertex2);
						triangle.shareVertexList.Add(shareVertex3);
						triangle.shareVertexList.Add(shareVertex4);
						triangleDict.Add(key, triangle);
					}
					if (((ulong)((long)(uint)num5 * 2863311531L) >> 33) + ((ulong)((long)(uint)num5 * 2863311531L) >> 33 << 1) == (ulong)(num6 + 3L))
					{
						return num;
					}
					num7 = triangles.Length;
					if ((uint)(num6 + 3L) >= (uint)num7)
					{
						break;
					}
					num6 += 3L;
					num8 += 3;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			return num;
		}

		public int AddMesh(global::UnityEngine.Transform root, global::System.Collections.Generic.List<global::UnityEngine.Vector3> posList, global::System.Collections.Generic.List<global::UnityEngine.Vector3> norList = null, global::System.Collections.Generic.List<global::UnityEngine.Vector4> tanList = null, global::System.Collections.Generic.List<global::UnityEngine.Vector2> uvList = null, global::System.Collections.Generic.List<int> triangleList = null)
		{
			int num = meshInfoList.Count();
			MeshInfo meshInfo = new MeshInfo();
			meshInfo.mesh = null;
			meshInfo.index = num;
			meshInfo.vertexCount = posList.Count;
			meshInfoList.Add(meshInfo);
			if ((uint)boneList.IndexOf(root) >> 31 << 31 != 0)
			{
				boneList.Add(root);
				if (boneList == null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
			int count = posList.Count;
			int count2 = list.Count;
			if (count >= 1)
			{
				int num2 = 0;
				while (true)
				{
					Vertex vertex = new Vertex();
					vertex.meshIndex = num;
					vertex.vertexIndex = num2;
					vertex.wpos = posList[num2];
					float z;
					float y2;
					float x2;
					if (norList != null)
					{
						global::UnityEngine.Vector3 vector = norList[num2];
						float x = vector.x;
						float y = vector.y;
						z = vector.z;
						y2 = y;
						x2 = x;
					}
					else
					{
						x2 = global::UnityEngine.Vector3.up.x;
						y2 = global::UnityEngine.Vector3.up.y;
						z = global::UnityEngine.Vector3.up.z;
					}
					vertex.wnor = new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z
					};
					float tanw;
					if (tanList != null)
					{
						global::UnityEngine.Vector4 vector2 = tanList[num2];
						vertex.wtan = new global::UnityEngine.Vector3
						{
							x = vector2.x,
							y = vector2.y,
							z = vector2.z
						};
						tanw = tanList[num2].w;
					}
					else
					{
						vertex.wtan = new global::UnityEngine.Vector3
						{
							x = 1f
						};
						tanw = -1f;
					}
					vertex.tanw = tanw;
					float y3;
					float x4;
					if (uvList != null)
					{
						global::UnityEngine.Vector2 vector3 = uvList[num2];
						float x3 = vector3.x;
						y3 = vector3.y;
						x4 = x3;
					}
					else
					{
						x4 = global::UnityEngine.Vector2.zero.x;
						y3 = global::UnityEngine.Vector2.zero.y;
					}
					vertex.uv = new global::UnityEngine.Vector2
					{
						x = x4,
						y = y3
					};
					originalVertexList.Add(vertex);
					meshInfo.vertexList.Add(vertex);
					WeightData weightData = new WeightData();
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData> boneWeightList = vertex.boneWeightList;
					weightData.boneIndex = 0;
					weightData.boneWeight = 1f;
					boneWeightList.Add(weightData);
					ShareVertex shareVertex = new ShareVertex();
					global::UnityEngine.Vector3 wpos = vertex.wpos;
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex> vertexList = shareVertex.vertexList;
					shareVertex.wpos = wpos;
					shareVertex.wnor = vertex.wnor;
					shareVertex.wtan = vertex.wtan;
					shareVertex.tanw = -1f;
					global::UnityEngine.Vector2 uv = vertex.uv;
					shareVertex.sindex = count2 + num2;
					shareVertex.uv = uv;
					vertexList.Add(vertex);
					vertex.parentIndex = shareVertex.sindex;
					shareVertex.CalcBoneWeight(parent.WeightMode, weightPow);
					shareVertexList.Add(shareVertex);
					if (num2 + 1 >= posList.Count)
					{
						break;
					}
					num2++;
				}
			}
			if (triangleList != null)
			{
				int count3 = triangleList.Count;
				if (count3 < 3)
				{
					return num;
				}
				int num3 = 2;
				uint num4 = (uint)((int)((ulong)(count3 * 1431655766L) >> 32) + (int)((ulong)(count3 * 1431655766L) >> 63));
				while (true)
				{
					int num5 = triangleList[num3 + -2];
					int num6 = triangleList[num3 + -1];
					int num7 = triangleList[num3];
					ShareVertex shareVertex2 = shareVertexList[num5 + count2];
					ShareVertex shareVertex3 = shareVertexList[num6 + count2];
					ShareVertex shareVertex4 = shareVertexList[num7 + count2];
					ulong key = Utility.PackTriple(shareVertex2.sindex, shareVertex3.sindex, shareVertex4.sindex);
					if (!triangleDict.ContainsKey(key))
					{
						shareVertex2.AddLink(shareVertex3);
						shareVertex2.AddLink(shareVertex4);
						shareVertex3.AddLink(shareVertex2);
						shareVertex3.AddLink(shareVertex4);
						shareVertex4.AddLink(shareVertex2);
						shareVertex4.AddLink(shareVertex3);
						Triangle triangle = new Triangle();
						triangle.shareVertexList.Add(shareVertex2);
						triangle.shareVertexList.Add(shareVertex3);
						triangle.shareVertexList.Add(shareVertex4);
						triangleDict.Add(key, triangle);
					}
					if (num4 == 1)
					{
						break;
					}
					num3 += 3;
					num4 += uint.MaxValue;
				}
				return num;
			}
			return num;
		}

		public void CombineVertex(ShareVertex sv0, ShareVertex sv1)
		{
			sv0.vertexList.AddRange(sv1.vertexList);
			bool flag = sv0.linkShareVertexSet.Remove(sv1);
			foreach (ShareVertex item in sv1.linkShareVertexSet)
			{
				if (item != sv0)
				{
					bool flag2 = sv0.linkShareVertexSet.Add(item);
				}
			}
			foreach (ShareVertex item2 in sv0.linkShareVertexSet)
			{
				item2.ReplaseLink(sv1, sv0);
			}
			bool flag3 = shareVertexList.Remove(sv1);
			sv0.RecalcCoordinate();
		}

		public void UpdateMeshData(bool createTetra)
		{
			CalcVertexIndex();
			CalcUV(UvWrapMode.Sphere);
			CreateTriangleAndLine();
			CalcShareVertexWeight();
			AdjustTriangleNormal();
			CalcVertexNormalFromTriangle();
			if (createTetra)
			{
				CreateTetraMesh();
			}
		}

		private void CalcVertexIndex()
		{
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
			for (int num = 0; num < list.Count; num++)
			{
				ShareVertex shareVertex = list[num];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Vertex> vertexList = shareVertex.vertexList;
				shareVertex.sindex = num;
				foreach (Vertex item in vertexList)
				{
					item.parentIndex = num;
				}
				list = shareVertexList;
			}
		}

		private void CalcUV(UvWrapMode wrapMode)
		{
			if (wrapMode != UvWrapMode.Sphere)
			{
				return;
			}
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
			if (list == null)
			{
				throw new global::System.NullReferenceException();
			}
			float num = global::UnityEngine.Vector3.zero.x;
			float num2 = global::UnityEngine.Vector3.zero.y;
			float num3 = global::UnityEngine.Vector3.zero.z;
			foreach (ShareVertex item in list)
			{
				if (item == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x = item.wpos.x;
				float y = item.wpos.y;
				float z = item.wpos.z;
				num += x;
				num2 += y;
				num3 += z;
			}
			int vertexCount = VertexCount;
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex>.Enumerator enumerator2 = shareVertexList.GetEnumerator();
			float num4 = 0f;
			try
			{
				while (enumerator2.MoveNext())
				{
					ShareVertex current2 = enumerator2.Current;
					if (current2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					float x2 = current2.wpos.x;
					float y2 = current2.wpos.y;
					float z2 = current2.wpos.z;
					float num7;
					float num8;
					float num9;
					if ((float)global::System.Math.Sqrt((x2 - num / (float)vertexCount) * (x2 - num / (float)vertexCount) + (y2 - num2 / (float)vertexCount) * (y2 - num2 / (float)vertexCount) + (z2 - num3 / (float)vertexCount) * (z2 - num3 / (float)vertexCount)) > 1E-05f)
					{
						float num5 = (x2 - num / (float)vertexCount) / (float)global::System.Math.Sqrt((x2 - num / (float)vertexCount) * (x2 - num / (float)vertexCount) + (y2 - num2 / (float)vertexCount) * (y2 - num2 / (float)vertexCount) + (z2 - num3 / (float)vertexCount) * (z2 - num3 / (float)vertexCount));
						float num6 = (z2 - num3 / (float)vertexCount) / (float)global::System.Math.Sqrt((x2 - num / (float)vertexCount) * (x2 - num / (float)vertexCount) + (y2 - num2 / (float)vertexCount) * (y2 - num2 / (float)vertexCount) + (z2 - num3 / (float)vertexCount) * (z2 - num3 / (float)vertexCount));
						num7 = (y2 - num2 / (float)vertexCount) / (float)global::System.Math.Sqrt((x2 - num / (float)vertexCount) * (x2 - num / (float)vertexCount) + (y2 - num2 / (float)vertexCount) * (y2 - num2 / (float)vertexCount) + (z2 - num3 / (float)vertexCount) * (z2 - num3 / (float)vertexCount));
						num8 = num6;
						num9 = num5;
					}
					else
					{
						num9 = global::UnityEngine.Vector3.zero.x;
						num7 = global::UnityEngine.Vector3.zero.y;
						num8 = global::UnityEngine.Vector3.zero.z;
					}
					float num10 = global::ReSekai.Decompiler.NativeImports.atan2f(num9, num8);
					float num11 = (((num10 + (float)3.141592653589793) / ((float)3.141592653589793 * 2f) < 0f) ? 0f : ((!((num10 + (float)3.141592653589793) / ((float)3.141592653589793 * 2f) > 1f)) ? ((num10 + (float)3.141592653589793) / ((float)3.141592653589793 * 2f)) : 1f));
					float x3 = global::UnityEngine.Vector3.up.x;
					float y3 = global::UnityEngine.Vector3.up.y;
					float z3 = global::UnityEngine.Vector3.up.z;
					float num12 = (((num8 * z3 + (num9 * x3 + num7 * y3) + -1f) * -0.5f < 0f) ? 0f : ((!((num8 * z3 + (num9 * x3 + num7 * y3) + -1f) * -0.5f > 1f)) ? ((num8 * z3 + (num9 * x3 + num7 * y3) + -1f) * -0.5f) : 1f));
					current2.uv = new global::UnityEngine.Vector2
					{
						x = num4 + ((float)global::System.Math.Sqrt((x2 - num / (float)vertexCount) * (x2 - num / (float)vertexCount) + (y2 - num2 / (float)vertexCount) * (y2 - num2 / (float)vertexCount) + (z2 - num3 / (float)vertexCount) * (z2 - num3 / (float)vertexCount)) * 0.01f + num11),
						y = num4 + ((float)global::System.Math.Sqrt((x2 - num / (float)vertexCount) * (x2 - num / (float)vertexCount) + (y2 - num2 / (float)vertexCount) * (y2 - num2 / (float)vertexCount) + (z2 - num3 / (float)vertexCount) * (z2 - num3 / (float)vertexCount)) * 0.01f + num12)
					};
					num4 += 0.001234f;
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
		}

		private void CreateTriangleAndLine()
		{
			triangleDict.Clear();
			lineDict.Clear();
			global::System.Collections.Generic.HashSet<uint> hashSet = new global::System.Collections.Generic.HashSet<uint>();
			foreach (ShareVertex shareVertex3 in shareVertexList)
			{
				foreach (ShareVertex item3 in shareVertex3.linkShareVertexSet)
				{
					int sindex = item3.sindex;
					int sindex2 = shareVertex3.sindex;
					bool flag = hashSet.Add((uint)((sindex2 <= sindex) ? ((sindex & 0xFFFF) | ((sindex2 & 0xFFFF) << 16)) : ((sindex2 & 0xFFFF) | ((sindex & 0xFFFF) << 16))));
				}
			}
			foreach (ShareVertex shareVertex4 in shareVertexList)
			{
				ShareVertex[] array = shareVertex4.linkShareVertexSet.ToArray();
				int num = array.Length;
				if ((long)((ulong)(uint)(num + -1) << 32) < 1L)
				{
					continue;
				}
				long num2 = 0L;
				int num3 = 0;
				int num4 = 1;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (num3 + 1 < num)
					{
						ShareVertex shareVertex = array[(nint)num2];
						int num5 = 4;
						long num6 = 4L;
						while (true)
						{
							if ((uint)(num3 + num5 + -3) >= (uint)num)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::System.Collections.Generic.HashSet<global::MagicaReductionMesh.MeshData.ShareVertex> linkShareVertexSet = shareVertex.linkShareVertexSet;
							if (linkShareVertexSet == null)
							{
								throw new global::System.NullReferenceException();
							}
							ShareVertex shareVertex2 = array[(nint)((num4 & 0x1FFFFFFFFFFFFFFFL) + (num6 & 0x1FFFFFFFFFFFFFFFL) + -4L)];
							if (linkShareVertexSet.Contains(shareVertex2) && shareVertex2.linkShareVertexSet.Contains(shareVertex) && !(Triangle.GetTriangleArea(shareVertex4, shareVertex, shareVertex2) < 1E-06f))
							{
								ulong key = Utility.PackTriple(shareVertex4.sindex, shareVertex.sindex, shareVertex2.sindex);
								if (!triangleDict.ContainsKey(key))
								{
									Triangle triangle = new Triangle();
									triangle.shareVertexList.Add(shareVertex4);
									triangle.shareVertexList.Add(shareVertex);
									triangle.shareVertexList.Add(shareVertex2);
									triangleDict.Add(key, triangle);
									int sindex3 = shareVertex.sindex;
									int sindex4 = shareVertex2.sindex;
									int sindex5 = shareVertex4.sindex;
									bool flag2 = hashSet.Remove((uint)((sindex5 <= sindex3) ? ((sindex3 & 0xFFFF) | ((sindex5 & 0xFFFF) << 16)) : ((sindex5 & 0xFFFF) | ((sindex3 & 0xFFFF) << 16))));
									bool flag3 = hashSet.Remove((uint)((sindex3 <= sindex4) ? ((sindex4 & 0xFFFF) | ((sindex3 & 0xFFFF) << 16)) : ((sindex3 & 0xFFFF) | ((sindex4 & 0xFFFF) << 16))));
									bool flag4 = hashSet.Remove((uint)((sindex4 <= sindex5) ? ((sindex5 & 0xFFFF) | ((sindex4 & 0xFFFF) << 16)) : ((sindex4 & 0xFFFF) | ((sindex5 & 0xFFFF) << 16))));
								}
							}
							num = array.Length;
							if (num3 + (num5 + 1) + -3 >= num)
							{
								break;
							}
							num5++;
							num6++;
						}
					}
					if (num2 + 1L >= num + -1)
					{
						break;
					}
					num2++;
					num3++;
					num4++;
				}
			}
			if (removeSameTrianglePair)
			{
				foreach (global::System.Collections.Generic.KeyValuePair<ulong, global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Square>> item4 in GetSquareDict())
				{
					global::System.Collections.Generic.HashSet<global::MagicaReductionMesh.MeshData.Square> hashSet2 = new global::System.Collections.Generic.HashSet<global::MagicaReductionMesh.MeshData.Square>();
					if (item4.Value.Count + -1 >= 1)
					{
						int num7 = 0;
						while (true)
						{
							Square square = item4.Value[num7];
							if (!hashSet2.Contains(square) && num7 + 1 < item4.Value.Count)
							{
								int num8 = num7 + 1;
								while (true)
								{
									Square square2 = item4.Value[num8];
									if (!hashSet2.Contains(square2) && square.triangleList.FindAll(square2.triangleList.Contains).Count <= 0)
									{
										float angle = square.angle;
										float angle2 = square2.angle;
										if (removeSameTrianglePairAngle >= global::System.Math.Abs(angle - angle2))
										{
											bool flag5 = hashSet2.Add(square2);
										}
									}
									if (num8 + 1 >= item4.Value.Count)
									{
										break;
									}
									num8++;
								}
							}
							if (num7 + 1 >= item4.Value.Count + -1)
							{
								break;
							}
							num7++;
						}
					}
					foreach (Square item5 in hashSet2)
					{
						bool flag6 = item4.Value.Remove(item5);
						foreach (Triangle triangle2 in item5.triangleList)
						{
							RemoveTriangle(triangle2.GetTriangleHash());
						}
					}
				}
			}
			foreach (uint item6 in hashSet)
			{
				if (!lineDict.ContainsKey(item6))
				{
					ShareVertex item = shareVertexList[(int)(item6 >> 16)];
					ShareVertex item2 = shareVertexList[(int)(item6 & 0xFFFF)];
					Line line = new Line();
					line.shareVertexList.Add(item);
					line.shareVertexList.Add(item2);
					lineDict.Add(item6, line);
				}
			}
			global::System.Collections.Generic.Dictionary<ulong, global::MagicaReductionMesh.MeshData.Triangle>.ValueCollection.Enumerator enumerator8 = triangleDict.Values.GetEnumerator();
			int num9 = 0;
			try
			{
				while (enumerator8.MoveNext())
				{
					enumerator8.Current.tindex = num9;
					num9++;
				}
			}
			finally
			{
				enumerator8.Dispose();
			}
			foreach (ShareVertex shareVertex5 in shareVertexList)
			{
				shareVertex5.linkTriangleSet.Clear();
			}
			foreach (Triangle value in triangleDict.Values)
			{
				foreach (ShareVertex shareVertex6 in value.shareVertexList)
				{
					bool flag7 = shareVertex6.linkTriangleSet.Add(value);
				}
			}
		}

		private void CalcShareVertexWeight()
		{
			foreach (ShareVertex shareVertex in shareVertexList)
			{
				shareVertex.CalcBoneWeight(parent.WeightMode, weightPow);
			}
		}

		private void AdjustTriangleNormal()
		{
			global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<ulong>> edgeToTriangleDict = GetEdgeToTriangleDict();
			global::System.Collections.Generic.List<ulong> list = new global::System.Collections.Generic.List<ulong>();
			foreach (ulong key in triangleDict.Keys)
			{
				list.Add(key);
			}
			global::System.Collections.Generic.HashSet<ulong> hashSet = new global::System.Collections.Generic.HashSet<ulong>();
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<ulong>> list2 = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<ulong>>();
			if (list.Count < 1)
			{
				return;
			}
			do
			{
				global::System.Collections.Generic.List<ulong> list3 = new global::System.Collections.Generic.List<ulong>();
				global::System.Collections.Generic.Queue<ulong> queue = new global::System.Collections.Generic.Queue<ulong>();
				queue.Enqueue(list[0]);
				int num = 0;
				int num2 = 0;
				while (queue.Count > 0)
				{
					ulong num3 = queue.Dequeue();
					if (hashSet.Contains(num3))
					{
						continue;
					}
					list3.Add(num3);
					bool flag = list.Remove(num3);
					bool flag2 = hashSet.Add(num3);
					Triangle triangle = triangleDict[num3];
					global::UnityEngine.Vector3 vector = triangle.CalcTriangleNormal();
					global::UnityEngine.Vector3 vector2 = triangle.CalcTriangleTangent();
					triangle.GetEdge(out var edge, out var edge2, out var edge3);
					uint[] array = new uint[3];
					int num4 = array.Length;
					array[0] = edge;
					array[1] = edge2;
					array[2] = edge3;
					if (num4 < 1)
					{
						continue;
					}
					long num5 = 0L;
					uint num6 = (uint)num4;
					while (true)
					{
						if ((uint)num5 >= num6)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (edgeToTriangleDict == null)
						{
							throw new global::System.NullReferenceException();
						}
						uint num7 = array[(nint)num5];
						global::System.Collections.Generic.List<ulong> list4 = edgeToTriangleDict[num7];
						if (list4.Count != 0)
						{
							foreach (ulong item in list4)
							{
								if (item == num3 || hashSet.Contains(item))
								{
									continue;
								}
								Triangle triangle2 = triangleDict[item];
								if (CalcTwoTriangleAngle(triangle, triangle2, num7) > sameSurfaceAngle)
								{
									continue;
								}
								global::UnityEngine.Vector3 vector3 = triangle2.CalcTriangleNormal();
								if (!((float)global::System.Math.Sqrt((vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * (vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y))) < 1E-15f))
								{
									float num13;
									if (!((vector.z * vector3.z + (vector.x * vector3.x + vector.y * vector3.y)) / (float)global::System.Math.Sqrt((vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * (vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y))) < -1f))
									{
										float num8 = (vector.z * vector3.z + (vector.x * vector3.x + vector.y * vector3.y)) / (float)global::System.Math.Sqrt((vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * (vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)));
										float num9 = 1f;
										float num10 = num8;
										uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
										uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
										num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
									}
									else
									{
										num13 = -1f;
									}
									double num14 = global::ReSekai.Decompiler.NativeImports.acos(num13);
									if ((float)num14 * 57.29578f >= 90f && !triangle2.flipLock)
									{
										triangle2.Flip();
										if ((float)num14 * 57.29578f == 180f)
										{
											triangle2.flipLock = true;
										}
									}
								}
								bool flag3 = CheckTwoTriangleOpen(triangle, triangle2, num7);
								queue.Enqueue(item);
								int num15 = num + (((!flag3) ? 1 : 0) & 1);
								num2 += (flag3 ? 1 : 0);
								num = num15;
							}
						}
						int num16 = array.Length;
						if (num5 + 1L >= num16)
						{
							break;
						}
						num5++;
						num6 = (uint)num16;
					}
				}
				if (num > num2)
				{
					foreach (ulong item2 in list3)
					{
						Triangle triangle3 = triangleDict[item2];
						triangle3.Flip();
						global::UnityEngine.Vector3 vector4 = triangle3.CalcTriangleTangent();
					}
				}
				list2.Add(list3);
			}
			while (list.Count > 0);
		}

		private bool CheckTwoTriangleOpen(Triangle tri1, Triangle tri2, uint edge)
		{
			ShareVertex nonEdgeVertex = tri2.GetNonEdgeVertex((int)(edge >> 16), (int)(edge & 0xFFFF));
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
			if (list == null)
			{
				throw new global::System.NullReferenceException();
			}
			float x = nonEdgeVertex.wpos.x;
			float y = nonEdgeVertex.wpos.y;
			float z = nonEdgeVertex.wpos.z;
			ShareVertex shareVertex = list[(int)(edge >> 16)];
			float x2 = shareVertex.wpos.x;
			float y2 = shareVertex.wpos.y;
			float z2 = shareVertex.wpos.z;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))) > 1E-05f)
			{
				float num = (z - z2) / (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)));
				float num2 = (x - x2) / (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)));
				num3 = (y - y2) / (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num4 = global::UnityEngine.Vector3.zero.x;
				num3 = global::UnityEngine.Vector3.zero.y;
				num5 = global::UnityEngine.Vector3.zero.z;
			}
			float x3 = tri1.wnor.x;
			float y3 = tri1.wnor.y;
			return num5 * tri1.wnor.z + (num4 * x3 + num3 * y3) <= 0f;
		}

		private float CalcTwoTriangleAngle(Triangle tri1, Triangle tri2, uint edge)
		{
			ShareVertex shareVertex = shareVertexList[(int)(edge >> 16)];
			ShareVertex nonEdgeVertex = tri1.GetNonEdgeVertex((int)(edge >> 16), (int)(edge & 0xFFFF));
			ShareVertex nonEdgeVertex2 = tri2.GetNonEdgeVertex((int)(edge >> 16), (int)(edge & 0xFFFF));
			ShareVertex shareVertex2 = shareVertexList[(int)(edge & 0xFFFF)];
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
			if (list == null)
			{
				throw new global::System.NullReferenceException();
			}
			float x = shareVertex2.wpos.x;
			float y = shareVertex2.wpos.y;
			float z = shareVertex2.wpos.z;
			ShareVertex shareVertex3 = list[(int)(edge >> 16)];
			if (nonEdgeVertex == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = shareVertexList;
			if (list2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float x2 = shareVertex3.wpos.x;
			float y2 = shareVertex3.wpos.y;
			float z2 = shareVertex3.wpos.z;
			float x3 = nonEdgeVertex.wpos.x;
			float y3 = nonEdgeVertex.wpos.y;
			float z3 = nonEdgeVertex.wpos.z;
			ShareVertex shareVertex4 = list2[(int)(edge >> 16)];
			if (shareVertex4 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list3 = shareVertexList;
			if (list3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float x4 = nonEdgeVertex2.wpos.x;
			float y4 = nonEdgeVertex2.wpos.y;
			float x5 = shareVertex4.wpos.x;
			float y5 = shareVertex4.wpos.y;
			float z4 = shareVertex4.wpos.z;
			float z5 = nonEdgeVertex2.wpos.z;
			ShareVertex shareVertex5 = list3[(int)(edge >> 16)];
			float x6 = shareVertex5.wpos.x;
			float y6 = shareVertex5.wpos.y;
			float z6 = shareVertex5.wpos.z;
			if ((float)global::System.Math.Sqrt((((x - x2) * (y3 - y5) - (y - y2) * (x3 - x5)) * ((x - x2) * (y3 - y5) - (y - y2) * (x3 - x5)) + (((y - y2) * (z3 - z4) - (z - z2) * (y3 - y5)) * ((y - y2) * (z3 - z4) - (z - z2) * (y3 - y5)) + ((z - z2) * (x3 - x5) - (x - x2) * (z3 - z4)) * ((z - z2) * (x3 - x5) - (x - x2) * (z3 - z4)))) * (((y - y2) * (x4 - x6) - (x - x2) * (y4 - y6)) * ((y - y2) * (x4 - x6) - (x - x2) * (y4 - y6)) + (((z - z2) * (y4 - y6) - (y - y2) * (z5 - z6)) * ((z - z2) * (y4 - y6) - (y - y2) * (z5 - z6)) + ((z5 - z6) * (x - x2) - (z - z2) * (x4 - x6)) * ((z5 - z6) * (x - x2) - (z - z2) * (x4 - x6))))) < 1E-15f)
			{
				return 0f;
			}
			float num6;
			if (!((((x - x2) * (y3 - y5) - (y - y2) * (x3 - x5)) * ((y - y2) * (x4 - x6) - (x - x2) * (y4 - y6)) + (((y - y2) * (z3 - z4) - (z - z2) * (y3 - y5)) * ((z - z2) * (y4 - y6) - (y - y2) * (z5 - z6)) + ((z - z2) * (x3 - x5) - (x - x2) * (z3 - z4)) * ((z5 - z6) * (x - x2) - (z - z2) * (x4 - x6)))) / (float)global::System.Math.Sqrt((((x - x2) * (y3 - y5) - (y - y2) * (x3 - x5)) * ((x - x2) * (y3 - y5) - (y - y2) * (x3 - x5)) + (((y - y2) * (z3 - z4) - (z - z2) * (y3 - y5)) * ((y - y2) * (z3 - z4) - (z - z2) * (y3 - y5)) + ((z - z2) * (x3 - x5) - (x - x2) * (z3 - z4)) * ((z - z2) * (x3 - x5) - (x - x2) * (z3 - z4)))) * (((y - y2) * (x4 - x6) - (x - x2) * (y4 - y6)) * ((y - y2) * (x4 - x6) - (x - x2) * (y4 - y6)) + (((z - z2) * (y4 - y6) - (y - y2) * (z5 - z6)) * ((z - z2) * (y4 - y6) - (y - y2) * (z5 - z6)) + ((z5 - z6) * (x - x2) - (z - z2) * (x4 - x6)) * ((z5 - z6) * (x - x2) - (z - z2) * (x4 - x6))))) < -1f))
			{
				float num = (((x - x2) * (y3 - y5) - (y - y2) * (x3 - x5)) * ((y - y2) * (x4 - x6) - (x - x2) * (y4 - y6)) + (((y - y2) * (z3 - z4) - (z - z2) * (y3 - y5)) * ((z - z2) * (y4 - y6) - (y - y2) * (z5 - z6)) + ((z - z2) * (x3 - x5) - (x - x2) * (z3 - z4)) * ((z5 - z6) * (x - x2) - (z - z2) * (x4 - x6)))) / (float)global::System.Math.Sqrt((((x - x2) * (y3 - y5) - (y - y2) * (x3 - x5)) * ((x - x2) * (y3 - y5) - (y - y2) * (x3 - x5)) + (((y - y2) * (z3 - z4) - (z - z2) * (y3 - y5)) * ((y - y2) * (z3 - z4) - (z - z2) * (y3 - y5)) + ((z - z2) * (x3 - x5) - (x - x2) * (z3 - z4)) * ((z - z2) * (x3 - x5) - (x - x2) * (z3 - z4)))) * (((y - y2) * (x4 - x6) - (x - x2) * (y4 - y6)) * ((y - y2) * (x4 - x6) - (x - x2) * (y4 - y6)) + (((z - z2) * (y4 - y6) - (y - y2) * (z5 - z6)) * ((z - z2) * (y4 - y6) - (y - y2) * (z5 - z6)) + ((z5 - z6) * (x - x2) - (z - z2) * (x4 - x6)) * ((z5 - z6) * (x - x2) - (z - z2) * (x4 - x6)))));
				float num2 = 1f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
			}
			else
			{
				num6 = -1f;
			}
			return (float)global::ReSekai.Decompiler.NativeImports.acos(num6) * 57.29578f;
		}

		private global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<ulong>> GetEdgeToTriangleDict()
		{
			global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<ulong>> dictionary = new global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<ulong>>();
			global::System.Collections.Generic.List<uint> list = new global::System.Collections.Generic.List<uint>();
			foreach (global::System.Collections.Generic.KeyValuePair<ulong, global::MagicaReductionMesh.MeshData.Triangle> item in triangleDict)
			{
				ShareVertex shareVertex = item.Value.shareVertexList[0];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = item.Value.shareVertexList;
				int sindex = shareVertex.sindex;
				ShareVertex shareVertex2 = list2[1];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list3 = item.Value.shareVertexList;
				int sindex2 = shareVertex2.sindex;
				int sindex3 = list3[2].sindex;
				list.Clear();
				list.Add((uint)((sindex2 >= sindex) ? ((sindex2 & 0xFFFF) | ((sindex & 0xFFFF) << 16)) : ((sindex & 0xFFFF) | ((sindex2 & 0xFFFF) << 16))));
				list.Add((uint)((sindex3 >= sindex2) ? ((sindex3 & 0xFFFF) | ((sindex2 & 0xFFFF) << 16)) : ((sindex2 & 0xFFFF) | ((sindex3 & 0xFFFF) << 16))));
				list.Add((uint)((sindex >= sindex3) ? ((sindex & 0xFFFF) | ((sindex3 & 0xFFFF) << 16)) : ((sindex3 & 0xFFFF) | ((sindex & 0xFFFF) << 16))));
				foreach (uint item2 in list)
				{
					if (!dictionary.ContainsKey(item2))
					{
						dictionary.Add(item2, new global::System.Collections.Generic.List<ulong>());
					}
					dictionary[item2].Add(item.Key);
				}
			}
			return dictionary;
		}

		private void CalcVertexNormalFromTriangle()
		{
			foreach (ShareVertex shareVertex in shareVertexList)
			{
				shareVertex.CalcNormalTangentFromTriangle();
			}
		}

		private void RemoveTriangle(ulong thash)
		{
			if (!triangleDict.ContainsKey(thash))
			{
				return;
			}
			Triangle triangle = triangleDict[thash];
			foreach (ShareVertex shareVertex in triangle.shareVertexList)
			{
				bool flag = shareVertex.linkTriangleSet.Remove(triangle);
			}
			bool flag2 = triangleDict.Remove(thash);
		}

		private global::System.Collections.Generic.Dictionary<ulong, global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Square>> GetSquareDict()
		{
			global::System.Collections.Generic.Dictionary<ulong, global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Square>> dictionary = new global::System.Collections.Generic.Dictionary<ulong, global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Square>>();
			foreach (global::System.Collections.Generic.KeyValuePair<uint, global::System.Collections.Generic.List<ulong>> item in GetEdgeToTriangleDict())
			{
				int count = item.Value.Count;
				if (count + -1 < 1)
				{
					continue;
				}
				int num = 0;
				while (true)
				{
					if (num + 1 < count)
					{
						int num2 = num + 1;
						while (true)
						{
							Triangle triangle = triangleDict[item.Value[num]];
							Triangle triangle2 = triangleDict[item.Value[num2]];
							int sindex = triangle.GetNonEdgeVertex((int)(item.Key >> 16), (int)(item.Key & 0xFFFF)).sindex;
							int sindex2 = triangle2.GetNonEdgeVertex((int)(item.Key >> 16), (int)(item.Key & 0xFFFF)).sindex;
							ulong num3 = Utility.PackQuater(sindex, sindex2, (int)(item.Key >> 16), (int)(item.Key & 0xFFFF));
							ShareVertex shareVertex = shareVertexList[sindex];
							global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
							if (list == null)
							{
								throw new global::System.NullReferenceException();
							}
							float x = shareVertex.wpos.x;
							float y = shareVertex.wpos.y;
							float z = shareVertex.wpos.z;
							ShareVertex shareVertex2 = list[(int)(item.Key >> 16)];
							global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = shareVertexList;
							if (list2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							float x2 = shareVertex2.wpos.x;
							float y2 = shareVertex2.wpos.y;
							float z2 = shareVertex2.wpos.z;
							ShareVertex shareVertex3 = list2[sindex2];
							global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list3 = shareVertexList;
							if (list3 == null)
							{
								throw new global::System.NullReferenceException();
							}
							float x3 = shareVertex3.wpos.x;
							float y3 = shareVertex3.wpos.y;
							float z3 = shareVertex3.wpos.z;
							ShareVertex shareVertex4 = list3[(int)(item.Key >> 16)];
							global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list4 = shareVertexList;
							if (list4 == null)
							{
								throw new global::System.NullReferenceException();
							}
							float x4 = shareVertex4.wpos.x;
							float y4 = shareVertex4.wpos.y;
							float z4 = shareVertex4.wpos.z;
							ShareVertex shareVertex5 = list4[(int)(item.Key & 0xFFFF)];
							global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list5 = shareVertexList;
							if (list5 == null)
							{
								throw new global::System.NullReferenceException();
							}
							float x5 = shareVertex5.wpos.x;
							float y5 = shareVertex5.wpos.y;
							float z5 = shareVertex5.wpos.z;
							ShareVertex shareVertex6 = list5[(int)(item.Key >> 16)];
							float x6 = shareVertex6.wpos.x;
							float y6 = shareVertex6.wpos.y;
							float z6 = shareVertex6.wpos.z;
							if (!((float)global::System.Math.Sqrt((((x - x2) * (y5 - y6) - (y - y2) * (x5 - x6)) * ((x - x2) * (y5 - y6) - (y - y2) * (x5 - x6)) + (((y - y2) * (z5 - z6) - (z - z2) * (y5 - y6)) * ((y - y2) * (z5 - z6) - (z - z2) * (y5 - y6)) + ((z - z2) * (x5 - x6) - (x - x2) * (z5 - z6)) * ((z - z2) * (x5 - x6) - (x - x2) * (z5 - z6)))) * (((x3 - x4) * (y5 - y6) - (y3 - y4) * (x5 - x6)) * ((x3 - x4) * (y5 - y6) - (y3 - y4) * (x5 - x6)) + (((y3 - y4) * (z5 - z6) - (z3 - z4) * (y5 - y6)) * ((y3 - y4) * (z5 - z6) - (z3 - z4) * (y5 - y6)) + ((z3 - z4) * (x5 - x6) - (x3 - x4) * (z5 - z6)) * ((z3 - z4) * (x5 - x6) - (x3 - x4) * (z5 - z6))))) < 1E-15f))
							{
								float num9;
								if (!((((x - x2) * (y5 - y6) - (y - y2) * (x5 - x6)) * ((x3 - x4) * (y5 - y6) - (y3 - y4) * (x5 - x6)) + (((y - y2) * (z5 - z6) - (z - z2) * (y5 - y6)) * ((y3 - y4) * (z5 - z6) - (z3 - z4) * (y5 - y6)) + ((z - z2) * (x5 - x6) - (x - x2) * (z5 - z6)) * ((z3 - z4) * (x5 - x6) - (x3 - x4) * (z5 - z6)))) / (float)global::System.Math.Sqrt((((x - x2) * (y5 - y6) - (y - y2) * (x5 - x6)) * ((x - x2) * (y5 - y6) - (y - y2) * (x5 - x6)) + (((y - y2) * (z5 - z6) - (z - z2) * (y5 - y6)) * ((y - y2) * (z5 - z6) - (z - z2) * (y5 - y6)) + ((z - z2) * (x5 - x6) - (x - x2) * (z5 - z6)) * ((z - z2) * (x5 - x6) - (x - x2) * (z5 - z6)))) * (((x3 - x4) * (y5 - y6) - (y3 - y4) * (x5 - x6)) * ((x3 - x4) * (y5 - y6) - (y3 - y4) * (x5 - x6)) + (((y3 - y4) * (z5 - z6) - (z3 - z4) * (y5 - y6)) * ((y3 - y4) * (z5 - z6) - (z3 - z4) * (y5 - y6)) + ((z3 - z4) * (x5 - x6) - (x3 - x4) * (z5 - z6)) * ((z3 - z4) * (x5 - x6) - (x3 - x4) * (z5 - z6))))) < -1f))
								{
									float num4 = (((x - x2) * (y5 - y6) - (y - y2) * (x5 - x6)) * ((x3 - x4) * (y5 - y6) - (y3 - y4) * (x5 - x6)) + (((y - y2) * (z5 - z6) - (z - z2) * (y5 - y6)) * ((y3 - y4) * (z5 - z6) - (z3 - z4) * (y5 - y6)) + ((z - z2) * (x5 - x6) - (x - x2) * (z5 - z6)) * ((z3 - z4) * (x5 - x6) - (x3 - x4) * (z5 - z6)))) / (float)global::System.Math.Sqrt((((x - x2) * (y5 - y6) - (y - y2) * (x5 - x6)) * ((x - x2) * (y5 - y6) - (y - y2) * (x5 - x6)) + (((y - y2) * (z5 - z6) - (z - z2) * (y5 - y6)) * ((y - y2) * (z5 - z6) - (z - z2) * (y5 - y6)) + ((z - z2) * (x5 - x6) - (x - x2) * (z5 - z6)) * ((z - z2) * (x5 - x6) - (x - x2) * (z5 - z6)))) * (((x3 - x4) * (y5 - y6) - (y3 - y4) * (x5 - x6)) * ((x3 - x4) * (y5 - y6) - (y3 - y4) * (x5 - x6)) + (((y3 - y4) * (z5 - z6) - (z3 - z4) * (y5 - y6)) * ((y3 - y4) * (z5 - z6) - (z3 - z4) * (y5 - y6)) + ((z3 - z4) * (x5 - x6) - (x3 - x4) * (z5 - z6)) * ((z3 - z4) * (x5 - x6) - (x3 - x4) * (z5 - z6)))));
									float num5 = 1f;
									float num6 = num4;
									uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
									uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
									num9 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
								}
								else
								{
									num9 = -1f;
								}
								double num10 = global::ReSekai.Decompiler.NativeImports.acos(num9);
								if (!((float)num10 * 57.29578f <= 135f))
								{
									Square square = new Square();
									global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Triangle> triangleList = square.triangleList;
									square.shash = num3;
									square.angle = (float)num10 * 57.29578f;
									triangleList.Add(triangle);
									square.triangleList.Add(triangle2);
									if (!dictionary.ContainsKey(num3))
									{
										dictionary.Add(num3, new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Square>());
									}
									dictionary[num3].Add(square);
								}
							}
							count = item.Value.Count;
							if (num2 + 1 >= count)
							{
								break;
							}
							num2++;
						}
					}
					if (num + 1 >= count + -1)
					{
						break;
					}
					num++;
				}
			}
			return dictionary;
		}

		private void RemoveOverlappingSquareTriangles()
		{
			using global::System.Collections.Generic.Dictionary<ulong, global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Square>>.Enumerator enumerator = GetSquareDict().GetEnumerator();
			while (enumerator.MoveNext())
			{
			}
		}

		private void CreateTetraMesh()
		{
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Tetra> list = tetraList;
			int count = list.Count;
			list.Clear();
			if (VertexCount < 4)
			{
				return;
			}
			global::UnityEngine.Bounds bounds = CalcBounding();
			ShareVertex shareVertex = new ShareVertex();
			ShareVertex shareVertex2 = new ShareVertex();
			ShareVertex shareVertex3 = new ShareVertex();
			ShareVertex shareVertex4 = new ShareVertex();
			shareVertex.wpos = new global::UnityEngine.Vector3
			{
				x = bounds.center.x + 0f,
				y = bounds.center.y - ((!(((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x) > bounds.extents.z)) ? bounds.extents.z : ((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x)) * 100f,
				z = bounds.center.z + 0f
			};
			shareVertex2.wpos = new global::UnityEngine.Vector3
			{
				x = bounds.center.x - ((!(((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x) > bounds.extents.z)) ? bounds.extents.z : ((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x)) * 100f,
				y = bounds.center.y + ((!(((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x) > bounds.extents.z)) ? bounds.extents.z : ((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x)) * 100f,
				z = bounds.center.z + ((!(((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x) > bounds.extents.z)) ? bounds.extents.z : ((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x)) * 100f
			};
			shareVertex3.wpos = new global::UnityEngine.Vector3
			{
				x = bounds.center.x + ((!(((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x) > bounds.extents.z)) ? bounds.extents.z : ((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x)) * 100f,
				y = bounds.center.y + ((!(((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x) > bounds.extents.z)) ? bounds.extents.z : ((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x)) * 100f,
				z = bounds.center.z + ((!(((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x) > bounds.extents.z)) ? bounds.extents.z : ((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x)) * 100f
			};
			shareVertex4.wpos = new global::UnityEngine.Vector3
			{
				x = bounds.center.x + 0f,
				y = bounds.center.y + ((!(((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x) > bounds.extents.z)) ? bounds.extents.z : ((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x)) * 100f,
				z = bounds.center.z - ((!(((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x) > bounds.extents.z)) ? bounds.extents.z : ((!(bounds.extents.x > bounds.extents.y)) ? bounds.extents.y : bounds.extents.x)) * 100f
			};
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = shareVertexList;
			int num = (shareVertex.sindex = list2.Count);
			shareVertex2.sindex = num + 1;
			shareVertex3.sindex = num + 2;
			shareVertex4.sindex = num + 3;
			list2.Add(shareVertex);
			shareVertexList.Add(shareVertex2);
			shareVertexList.Add(shareVertex3);
			shareVertexList.Add(shareVertex4);
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Tetra> list3 = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Tetra>();
			Tetra tetra = new Tetra(shareVertex, shareVertex2, shareVertex3, shareVertex4);
			tetra.CalcCircumcircle();
			list3.Add(tetra);
			global::System.Collections.Generic.Dictionary<ulong, global::MagicaReductionMesh.MeshData.Tetra> dictionary = new global::System.Collections.Generic.Dictionary<ulong, global::MagicaReductionMesh.MeshData.Tetra>();
			dictionary.Add(tetra.GetTetraHash(), tetra);
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list4 = shareVertexList;
			for (int num2 = 0; num2 < list4.Count + -4; num2++)
			{
				ShareVertex shareVertex5 = list4[num2];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Tetra> list5 = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.Tetra>();
				if (list3.Count >= 1)
				{
					int num3 = 0;
					while (true)
					{
						Tetra tetra2 = list3[num3];
						if (!tetra2.ContainsPoint(shareVertex5) && tetra2.IntersectCircumcircle(shareVertex5.wpos))
						{
							Tetra item = new Tetra(tetra2.shareVertexList[0], tetra2.shareVertexList[1], tetra2.shareVertexList[2], shareVertex5);
							Tetra item2 = new Tetra(tetra2.shareVertexList[0], tetra2.shareVertexList[2], tetra2.shareVertexList[3], shareVertex5);
							Tetra item3 = new Tetra(tetra2.shareVertexList[0], tetra2.shareVertexList[3], tetra2.shareVertexList[1], shareVertex5);
							Tetra item4 = new Tetra(tetra2.shareVertexList[1], tetra2.shareVertexList[2], tetra2.shareVertexList[3], shareVertex5);
							list5.Add(item);
							list5.Add(item2);
							list5.Add(item3);
							list5.Add(item4);
							bool flag = dictionary.Remove(tetra2.GetTetraHash());
							list3.RemoveAt(num3);
							if (num3 >= list3.Count)
							{
								break;
							}
						}
						else
						{
							if (num3 + 1 >= list3.Count)
							{
								break;
							}
							num3++;
						}
					}
				}
				foreach (Tetra item6 in list5)
				{
					ulong tetraHash = item6.GetTetraHash();
					if (dictionary.ContainsKey(tetraHash))
					{
						Tetra item5 = dictionary[tetraHash];
						bool flag2 = dictionary.Remove(tetraHash);
						bool flag3 = list3.Remove(item5);
					}
					else
					{
						item6.CalcCircumcircle();
						dictionary.Add(tetraHash, item6);
						list3.Add(item6);
					}
				}
				list4 = shareVertexList;
			}
			if (list3.Count >= 1)
			{
				int num4 = 0;
				int count2;
				do
				{
					Tetra tetra3 = list3[num4];
					if (tetra3.ContainsPoint(shareVertex, shareVertex2, shareVertex3, shareVertex4))
					{
						bool flag4 = dictionary.Remove(tetra3.GetTetraHash());
						list3.RemoveAt(num4);
						count2 = list3.Count;
					}
					else
					{
						count2 = list3.Count;
						num4++;
					}
				}
				while (num4 < count2);
			}
			bool flag5 = shareVertexList.Remove(shareVertex);
			bool flag6 = shareVertexList.Remove(shareVertex2);
			bool flag7 = shareVertexList.Remove(shareVertex3);
			bool flag8 = shareVertexList.Remove(shareVertex4);
			if (list3.Count >= 1)
			{
				int num5 = 0;
				int count3;
				do
				{
					if (!list3[num5].Verification())
					{
						list3.RemoveAt(num5);
						count3 = list3.Count;
					}
					else
					{
						count3 = list3.Count;
						num5++;
					}
				}
				while (num5 < count3);
			}
			tetraList = list3;
		}

		private global::UnityEngine.Bounds CalcBounding()
		{
			ShareVertex shareVertex = shareVertexList[0];
			float num = shareVertex.wpos.x;
			float num2 = shareVertex.wpos.y;
			float num3 = shareVertex.wpos.z;
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
			if (list == null)
			{
				throw new global::System.NullReferenceException();
			}
			float z = global::UnityEngine.Vector3.one.z;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex>.Enumerator enumerator = list.GetEnumerator();
			global::UnityEngine.Bounds result = new global::UnityEngine.Bounds
			{
				center = new global::UnityEngine.Vector3
				{
					x = num,
					y = num2,
					z = num3
				},
				extents = new global::UnityEngine.Vector3
				{
					x = x * 0.01f * 0.5f,
					y = y * 0.01f * 0.5f,
					z = z * 0.01f * 0.5f
				}
			};
			float num4 = x * 0.01f * 0.5f;
			float num5 = y * 0.01f * 0.5f;
			float num6 = z * 0.01f * 0.5f;
			try
			{
				while (enumerator.MoveNext())
				{
					ShareVertex current = enumerator.Current;
					if (current == null)
					{
						throw new global::System.NullReferenceException();
					}
					float z2 = current.wpos.z;
					float x2 = current.wpos.x;
					float y2 = current.wpos.y;
					global::UnityEngine.Bounds bounds = new global::UnityEngine.Bounds
					{
						center = new global::UnityEngine.Vector3
						{
							x = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num - num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num - num4) ^ global::System.BitConverter.SingleToInt32Bits(x2)) & ~((x2 > num - num4) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x2) ^ ((global::System.BitConverter.SingleToInt32Bits(x2) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num)) & ((num4 + num > x2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num - num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num - num4) ^ global::System.BitConverter.SingleToInt32Bits(x2)) & ~((x2 > num - num4) ? (-1) : 0)))) * 0.5f,
							y = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num2 - num5) ^ ((global::System.BitConverter.SingleToInt32Bits(num2 - num5) ^ global::System.BitConverter.SingleToInt32Bits(y2)) & ~((y2 > num2 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y2) ^ ((global::System.BitConverter.SingleToInt32Bits(y2) ^ global::System.BitConverter.SingleToInt32Bits(num5 + num2)) & ((num5 + num2 > y2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num2 - num5) ^ ((global::System.BitConverter.SingleToInt32Bits(num2 - num5) ^ global::System.BitConverter.SingleToInt32Bits(y2)) & ~((y2 > num2 - num5) ? (-1) : 0)))) * 0.5f,
							z = ((!(num3 - num6 < z2)) ? z2 : (num3 - num6)) + (((!(num3 + num6 > z2)) ? z2 : (num3 + num6)) - ((!(num3 - num6 < z2)) ? z2 : (num3 - num6))) * 0.5f
						},
						extents = new global::UnityEngine.Vector3
						{
							x = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x2) ^ ((global::System.BitConverter.SingleToInt32Bits(x2) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num)) & ((num4 + num > x2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num - num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num - num4) ^ global::System.BitConverter.SingleToInt32Bits(x2)) & ~((x2 > num - num4) ? (-1) : 0)))) * 0.5f,
							y = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y2) ^ ((global::System.BitConverter.SingleToInt32Bits(y2) ^ global::System.BitConverter.SingleToInt32Bits(num5 + num2)) & ((num5 + num2 > y2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num2 - num5) ^ ((global::System.BitConverter.SingleToInt32Bits(num2 - num5) ^ global::System.BitConverter.SingleToInt32Bits(y2)) & ~((y2 > num2 - num5) ? (-1) : 0)))) * 0.5f,
							z = (((!(num3 + num6 > z2)) ? z2 : (num3 + num6)) - ((!(num3 - num6 < z2)) ? z2 : (num3 - num6))) * 0.5f
						}
					};
					float num7 = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num - num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num - num4) ^ global::System.BitConverter.SingleToInt32Bits(x2)) & ~((x2 > num - num4) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x2) ^ ((global::System.BitConverter.SingleToInt32Bits(x2) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num)) & ((num4 + num > x2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num - num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num - num4) ^ global::System.BitConverter.SingleToInt32Bits(x2)) & ~((x2 > num - num4) ? (-1) : 0)))) * 0.5f;
					float num8 = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(x2) ^ ((global::System.BitConverter.SingleToInt32Bits(x2) ^ global::System.BitConverter.SingleToInt32Bits(num4 + num)) & ((num4 + num > x2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num - num4) ^ ((global::System.BitConverter.SingleToInt32Bits(num - num4) ^ global::System.BitConverter.SingleToInt32Bits(x2)) & ~((x2 > num - num4) ? (-1) : 0)))) * 0.5f;
					float num9 = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num2 - num5) ^ ((global::System.BitConverter.SingleToInt32Bits(num2 - num5) ^ global::System.BitConverter.SingleToInt32Bits(y2)) & ~((y2 > num2 - num5) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y2) ^ ((global::System.BitConverter.SingleToInt32Bits(y2) ^ global::System.BitConverter.SingleToInt32Bits(num5 + num2)) & ((num5 + num2 > y2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num2 - num5) ^ ((global::System.BitConverter.SingleToInt32Bits(num2 - num5) ^ global::System.BitConverter.SingleToInt32Bits(y2)) & ~((y2 > num2 - num5) ? (-1) : 0)))) * 0.5f;
					float num10 = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(y2) ^ ((global::System.BitConverter.SingleToInt32Bits(y2) ^ global::System.BitConverter.SingleToInt32Bits(num5 + num2)) & ((num5 + num2 > y2) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num2 - num5) ^ ((global::System.BitConverter.SingleToInt32Bits(num2 - num5) ^ global::System.BitConverter.SingleToInt32Bits(y2)) & ~((y2 > num2 - num5) ? (-1) : 0)))) * 0.5f;
					float num11 = ((!(num3 - num6 < z2)) ? z2 : (num3 - num6)) + (((!(num3 + num6 > z2)) ? z2 : (num3 + num6)) - ((!(num3 - num6 < z2)) ? z2 : (num3 - num6))) * 0.5f;
					num6 = (((!(num3 + num6 > z2)) ? z2 : (num3 + num6)) - ((!(num3 - num6 < z2)) ? z2 : (num3 - num6))) * 0.5f;
					num3 = num11;
					num5 = num10;
					num2 = num9;
					num4 = num8;
					num = num7;
					result = bounds;
				}
				return result;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public FinalData GetFinalData(global::UnityEngine.Transform root)
		{
			FinalData finalData = new FinalData();
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = shareVertexList;
			for (int num = 0; num < list.Count; num++)
			{
				ShareVertex shareVertex = list[num];
				global::UnityEngine.Vector3 item = root.InverseTransformPoint(shareVertex.wpos);
				global::UnityEngine.Vector3 vector = root.InverseTransformDirection(shareVertex.wnor);
				float z;
				float y;
				float x;
				if ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) > 1E-05f)
				{
					float num2 = vector.x / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
					float num3 = vector.y / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
					z = vector.z / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
					y = num3;
					x = num2;
				}
				else
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
				}
				global::UnityEngine.Vector3 vector2 = root.InverseTransformDirection(shareVertex.wtan);
				float z2;
				float y2;
				float x2;
				if ((float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)) > 1E-05f)
				{
					float num4 = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
					float num5 = vector2.y / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
					z2 = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
					y2 = num5;
					x2 = num4;
				}
				else
				{
					x2 = global::UnityEngine.Vector3.zero.x;
					y2 = global::UnityEngine.Vector3.zero.y;
					z2 = global::UnityEngine.Vector3.zero.z;
				}
				global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices = finalData.vertices;
				float tanw = shareVertex.tanw;
				vertices.Add(item);
				finalData.normals.Add(new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				});
				finalData.tangents.Add(new global::UnityEngine.Vector4
				{
					x = x2,
					y = y2,
					z = z2,
					w = tanw
				});
				finalData.uvs.Add(shareVertex.uv);
				finalData.vertexToTriangleCountList.Add(0);
				finalData.vertexToTriangleStartList.Add(0);
				global::UnityEngine.Matrix4x4 matrix4x = shareVertex.CalcWorldToLocalMatrix();
				list = shareVertexList;
			}
			foreach (ShareVertex item4 in list)
			{
				finalData.boneWeights.Add(item4.GetBoneWeight());
			}
			finalData.bones = new global::System.Collections.Generic.List<global::UnityEngine.Transform>(boneList);
			global::UnityEngine.Matrix4x4 localToWorldMatrix = root.localToWorldMatrix;
			foreach (global::UnityEngine.Transform bone in finalData.bones)
			{
				if ((bool)bone)
				{
					global::UnityEngine.Matrix4x4 item2 = bone.worldToLocalMatrix * localToWorldMatrix;
					finalData.bindPoses.Add(item2);
					continue;
				}
				global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> bindPoses = finalData.bindPoses;
				float m = global::UnityEngine.Matrix4x4.identity.m02;
				float m2 = global::UnityEngine.Matrix4x4.identity.m12;
				float m3 = global::UnityEngine.Matrix4x4.identity.m22;
				float m4 = global::UnityEngine.Matrix4x4.identity.m32;
				global::UnityEngine.Matrix4x4 identity = global::UnityEngine.Matrix4x4.identity;
				float m5 = global::UnityEngine.Matrix4x4.identity.m03;
				float m6 = global::UnityEngine.Matrix4x4.identity.m13;
				float m7 = global::UnityEngine.Matrix4x4.identity.m23;
				float m8 = global::UnityEngine.Matrix4x4.identity.m33;
				float m9 = global::UnityEngine.Matrix4x4.identity.m00;
				float m10 = global::UnityEngine.Matrix4x4.identity.m10;
				float m11 = global::UnityEngine.Matrix4x4.identity.m20;
				float m12 = global::UnityEngine.Matrix4x4.identity.m30;
				float m13 = global::UnityEngine.Matrix4x4.identity.m01;
				float m14 = global::UnityEngine.Matrix4x4.identity.m11;
				float m15 = global::UnityEngine.Matrix4x4.identity.m21;
				float m16 = global::UnityEngine.Matrix4x4.identity.m31;
				bindPoses.Add(identity);
			}
			foreach (ShareVertex shareVertex13 in shareVertexList)
			{
				global::UnityEngine.Matrix4x4 item3 = (shareVertex13.bindpose = shareVertex13.worldToLocalMatrix * localToWorldMatrix);
				finalData.vertexBindPoses.Add(item3);
			}
			foreach (Triangle value in triangleDict.Values)
			{
				int num6 = 0;
				while (true)
				{
					ShareVertex shareVertex2 = value.shareVertexList[num6];
					finalData.triangles.Add(shareVertex2.sindex);
					if (num6 + 1 == 3)
					{
						break;
					}
					num6++;
				}
			}
			if (VertexCount >= 1)
			{
				int num7 = 0;
				while (true)
				{
					ShareVertex shareVertex3 = shareVertexList[num7];
					int count = shareVertex3.linkTriangleSet.Count;
					if (count != 0)
					{
						finalData.vertexToTriangleCountList[num7] = count;
						global::System.Collections.Generic.List<int> vertexToTriangleIndexList = finalData.vertexToTriangleIndexList;
						finalData.vertexToTriangleStartList[num7] = vertexToTriangleIndexList.Count;
						foreach (Triangle item5 in shareVertex3.linkTriangleSet)
						{
							finalData.vertexToTriangleIndexList.Add(item5.tindex);
						}
					}
					if (num7 + 1 >= VertexCount)
					{
						break;
					}
					num7++;
				}
			}
			foreach (Line value2 in lineDict.Values)
			{
				int index = 0;
				bool flag = true;
				while (true)
				{
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = value2.shareVertexList;
					finalData.lines.Add(list2[index].sindex);
					if (!flag)
					{
						break;
					}
					index = 1;
					flag = false;
				}
			}
			foreach (Tetra tetra in tetraList)
			{
				int num8 = 0;
				while (true)
				{
					ShareVertex shareVertex4 = tetra.shareVertexList[num8];
					finalData.tetras.Add(shareVertex4.sindex);
					if (num8 + 1 == 4)
					{
						break;
					}
					num8++;
				}
				finalData.tetraSizes.Add(tetra.tetraSize);
			}
			global::System.Collections.Generic.Dictionary<ulong, global::MagicaReductionMesh.MeshData.Triangle>.ValueCollection.Enumerator enumerator8 = triangleDict.Values.GetEnumerator();
			int num9 = 0;
			float num10 = 0f;
			float num11;
			try
			{
				while (true)
				{
					num11 = num10;
					if (!enumerator8.MoveNext())
					{
						break;
					}
					Triangle current8 = enumerator8.Current;
					num11 = num10;
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list3 = current8.shareVertexList;
					num11 = num10;
					num11 = num10;
					ShareVertex shareVertex5 = list3[0];
					num11 = num10;
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list4 = current8.shareVertexList;
					num11 = num10;
					float x3 = shareVertex5.wpos.x;
					float y3 = shareVertex5.wpos.y;
					float z3 = shareVertex5.wpos.z;
					num11 = num10;
					ShareVertex shareVertex6 = list4[1];
					num11 = num10;
					float x4 = shareVertex6.wpos.x;
					float y4 = shareVertex6.wpos.y;
					float z4 = shareVertex6.wpos.z;
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list5 = current8.shareVertexList;
					num11 = num10 + (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4)));
					num11 = num10 + (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4)));
					ShareVertex shareVertex7 = list5[1];
					num11 = num10 + (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4)));
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list6 = current8.shareVertexList;
					num11 = num10 + (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4)));
					float x5 = shareVertex7.wpos.x;
					float y5 = shareVertex7.wpos.y;
					float z5 = shareVertex7.wpos.z;
					num11 = num10 + (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4)));
					ShareVertex shareVertex8 = list6[2];
					num11 = num10 + (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4)));
					float x6 = shareVertex8.wpos.x;
					float y6 = shareVertex8.wpos.y;
					float z6 = shareVertex8.wpos.z;
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list7 = current8.shareVertexList;
					num11 = num10 + (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4))) + (float)global::System.Math.Sqrt((z5 - z6) * (z5 - z6) + ((x5 - x6) * (x5 - x6) + (y5 - y6) * (y5 - y6)));
					num11 = num10 + (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4))) + (float)global::System.Math.Sqrt((z5 - z6) * (z5 - z6) + ((x5 - x6) * (x5 - x6) + (y5 - y6) * (y5 - y6)));
					ShareVertex shareVertex9 = list7[2];
					num11 = num10 + (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4))) + (float)global::System.Math.Sqrt((z5 - z6) * (z5 - z6) + ((x5 - x6) * (x5 - x6) + (y5 - y6) * (y5 - y6)));
					global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list8 = current8.shareVertexList;
					num11 = num10 + (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4))) + (float)global::System.Math.Sqrt((z5 - z6) * (z5 - z6) + ((x5 - x6) * (x5 - x6) + (y5 - y6) * (y5 - y6)));
					if (list8 == null)
					{
						throw new global::System.NullReferenceException();
					}
					float x7 = shareVertex9.wpos.x;
					float y7 = shareVertex9.wpos.y;
					float z7 = shareVertex9.wpos.z;
					num11 = num10 + (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4))) + (float)global::System.Math.Sqrt((z5 - z6) * (z5 - z6) + ((x5 - x6) * (x5 - x6) + (y5 - y6) * (y5 - y6)));
					ShareVertex shareVertex10 = list8[0];
					num11 = num10 + (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4))) + (float)global::System.Math.Sqrt((z5 - z6) * (z5 - z6) + ((x5 - x6) * (x5 - x6) + (y5 - y6) * (y5 - y6)));
					if (shareVertex10 == null)
					{
						throw new global::System.NullReferenceException();
					}
					float x8 = shareVertex10.wpos.x;
					float y8 = shareVertex10.wpos.y;
					float z8 = shareVertex10.wpos.z;
					int num12 = num9 + 3;
					num10 = num10 + (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4))) + (float)global::System.Math.Sqrt((z5 - z6) * (z5 - z6) + ((x5 - x6) * (x5 - x6) + (y5 - y6) * (y5 - y6))) + (float)global::System.Math.Sqrt((z7 - z8) * (z7 - z8) + ((x7 - x8) * (x7 - x8) + (y7 - y8) * (y7 - y8)));
					num9 = num12;
				}
				num11 = num10;
			}
			finally
			{
				enumerator8.Dispose();
			}
			foreach (Line value3 in lineDict.Values)
			{
				ShareVertex shareVertex11 = value3.shareVertexList[0];
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list9 = value3.shareVertexList;
				if (list9 == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x9 = shareVertex11.wpos.x;
				float y9 = shareVertex11.wpos.y;
				float z9 = shareVertex11.wpos.z;
				ShareVertex shareVertex12 = list9[1];
				if (shareVertex12 == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x10 = shareVertex12.wpos.x;
				float y10 = shareVertex12.wpos.y;
				float z10 = shareVertex12.wpos.z;
				float num13 = num11 + (float)global::System.Math.Sqrt((z9 - z10) * (z9 - z10) + ((x9 - x10) * (x9 - x10) + (y9 - y10) * (y9 - y10)));
				num9++;
				num11 = num13;
			}
			if (VertexCount >= 1)
			{
				int num14 = 0;
				while (true)
				{
					finalData.vertexToMeshIndexList.Add(new FinalData.MeshIndexData());
					if (num14 + 1 >= VertexCount)
					{
						break;
					}
					num14++;
				}
				CreateOriginalMeshInfo(finalData, root, num11 / (float)num9 * 1.5f);
				return finalData;
			}
			CreateOriginalMeshInfo(finalData, root, num11 / (float)num9 * 1.5f);
			return finalData;
		}

		private void CreateOriginalMeshInfo(FinalData final, global::UnityEngine.Transform root, float weightLength)
		{
			foreach (MeshInfo meshInfo3 in meshInfoList)
			{
				FinalData.MeshInfo meshInfo = new FinalData.MeshInfo();
				meshInfo.mesh = meshInfo3.mesh;
				meshInfo.meshIndex = meshInfo3.index;
				foreach (Vertex vertex8 in meshInfo3.vertexList)
				{
					global::UnityEngine.Vector3 item = root.InverseTransformPoint(vertex8.wpos);
					global::UnityEngine.Vector3 vector = root.InverseTransformDirection(vertex8.wnor);
					float z;
					float y;
					float x;
					if ((float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) > 1E-05f)
					{
						float num = vector.x / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
						float num2 = vector.y / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
						z = vector.z / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
						y = num2;
						x = num;
					}
					else
					{
						x = global::UnityEngine.Vector3.zero.x;
						y = global::UnityEngine.Vector3.zero.y;
						z = global::UnityEngine.Vector3.zero.z;
					}
					global::UnityEngine.Vector3 vector2 = root.InverseTransformDirection(vertex8.wtan);
					float z2;
					float y2;
					float x2;
					if ((float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)) > 1E-05f)
					{
						float num3 = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
						float num4 = vector2.y / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
						z2 = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
						y2 = num4;
						x2 = num3;
					}
					else
					{
						x2 = global::UnityEngine.Vector3.zero.x;
						y2 = global::UnityEngine.Vector3.zero.y;
						z2 = global::UnityEngine.Vector3.zero.z;
					}
					global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices = meshInfo.vertices;
					float tanw = vertex8.tanw;
					vertices.Add(item);
					meshInfo.normals.Add(new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					});
					meshInfo.tangents.Add(new global::UnityEngine.Vector4
					{
						x = x2,
						y = y2,
						z = z2,
						w = tanw
					});
					meshInfo.parents.Add(vertex8.parentIndex);
					meshInfo.boneWeights.Add(default);
				}
				final.meshList.Add(meshInfo);
			}
			foreach (Vertex originalVertex in originalVertexList)
			{
				Vertex vt = originalVertex;
				Vertex vertex = vt;
				ShareVertex sv = shareVertexList[vertex.parentIndex];
				Vertex vertex2 = vt;
				float num5 = weightLength;
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list = SearchNearPointList(vertex2.wpos, sv, num5 + num5, 100).FindAll((ShareVertex shareVertex2) =>
				{
					Vertex vertex7 = vt;
					if (shareVertex2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					float x5 = vertex7.wpos.x;
					float y5 = vertex7.wpos.y;
					float z5 = vertex7.wpos.z;
					float x6 = shareVertex2.wpos.x;
					float y6 = shareVertex2.wpos.y;
					float z6 = shareVertex2.wpos.z;
					float num17 = weightLength;
					return (float)global::System.Math.Sqrt((z5 - z6) * (z5 - z6) + ((x5 - x6) * (x5 - x6) + (y5 - y6) * (y5 - y6))) <= num17;
				});
				int count = list.Count;
				int num6 = maxWeightCount;
				if (count > num6)
				{
					list.RemoveRange(num6, count - num6);
				}
				float num7 = weightLength;
				global::System.Collections.Generic.List<float> list2 = new global::System.Collections.Generic.List<float>();
				foreach (ShareVertex item3 in list)
				{
					float item2;
					if (!(num7 > 0f))
					{
						item2 = 1f;
					}
					else
					{
						Vertex vertex3 = vt;
						if (item3 == null)
						{
							throw new global::System.NullReferenceException();
						}
						float x3 = vertex3.wpos.x;
						float y3 = vertex3.wpos.y;
						float z3 = vertex3.wpos.z;
						float x4 = item3.wpos.x;
						float y4 = item3.wpos.y;
						float z4 = item3.wpos.z;
						float power = weightPow;
						float value;
						if (!(1f - (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4))) / num7 + 0.001f < 0f))
						{
							float num8 = 1f - (float)global::System.Math.Sqrt((z3 - z4) * (z3 - z4) + ((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4))) / num7 + 0.001f;
							float num9 = 1f;
							float num10 = num8;
							uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
							uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
							value = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
						}
						else
						{
							value = 0f;
						}
						item2 = global::ReSekai.Decompiler.NativeImports.powf(value, power);
					}
					list2.Add(item2);
				}
				global::System.Collections.Generic.List<float>.Enumerator enumerator5 = list2.GetEnumerator();
				float num13 = 0f;
				try
				{
					while (enumerator5.MoveNext())
					{
						num13 += enumerator5.Current;
					}
				}
				finally
				{
					enumerator5.Dispose();
				}
				if (list2.Count >= 1)
				{
					int num14 = 0;
					while (true)
					{
						float num15 = list2[num14];
						list2[num14] = 1f / num13 * num15;
						if (num14 + 1 >= list2.Count)
						{
							break;
						}
						num14++;
					}
				}
				global::UnityEngine.BoneWeight value2;
				if (list.Count < 1)
				{
					value2 = default;
				}
				else
				{
					value2 = default;
					int num16 = 0;
					while (true)
					{
						ShareVertex shareVertex = list[num16];
						if ((uint)num16 <= 3u)
						{
							switch (num16)
							{
							case 3:
								value2.boneIndex3 = shareVertex.sindex;
								value2.weight3 = list2[3];
								break;
							case 2:
								value2.boneIndex2 = shareVertex.sindex;
								value2.weight2 = list2[2];
								break;
							case 1:
								value2.boneIndex1 = shareVertex.sindex;
								value2.weight1 = list2[1];
								break;
							default:
								value2.boneIndex0 = shareVertex.sindex;
								value2.weight0 = list2[0];
								break;
							}
							if (list2[num16] > 0f)
							{
								Vertex vertex4 = vt;
								AddVertexToMeshIndexData(final, shareVertex.sindex, vertex4.meshIndex, vertex4.vertexIndex);
							}
						}
						if (num16 + 1 >= list.Count)
						{
							break;
						}
						num16++;
					}
				}
				Vertex vertex5 = vt;
				FinalData.MeshInfo meshInfo2 = final.meshList[vertex5.meshIndex];
				Vertex vertex6 = vt;
				meshInfo2.boneWeights[vertex6.vertexIndex] = value2;
			}
		}

		private void AddVertexToMeshIndexData(FinalData final, int sindex, int meshIndex, int meshVertexIndex)
		{
			final.vertexToMeshIndexList[sindex].meshIndexPackList.Add((uint)((meshVertexIndex & 0xFFFF) | ((meshIndex & 0xFFFF) << 16)));
		}

		private global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> SearchNearPointList(global::UnityEngine.Vector3 basePos, ShareVertex sv, float weightLength, int maxCount)
		{
			LinkInfo linkInfo = new LinkInfo();
			linkInfo.sv = sv;
			linkInfo.length = 0f;
			linkInfo.count = 0;
			global::System.Collections.Generic.Stack<global::MagicaReductionMesh.MeshData.LinkInfo> stack = new global::System.Collections.Generic.Stack<global::MagicaReductionMesh.MeshData.LinkInfo>();
			stack.Push(linkInfo);
			global::System.Collections.Generic.HashSet<global::MagicaReductionMesh.MeshData.ShareVertex> hashSet = new global::System.Collections.Generic.HashSet<global::MagicaReductionMesh.MeshData.ShareVertex>();
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.VertexLengthInfo> list = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.VertexLengthInfo>();
			if (stack.Count >= 1)
			{
				do
				{
					LinkInfo linkInfo2 = stack.Pop();
					if (hashSet.Contains(linkInfo2.sv))
					{
						continue;
					}
					VertexLengthInfo vertexLengthInfo = new VertexLengthInfo();
					vertexLengthInfo.sv = linkInfo2.sv;
					ShareVertex sv2 = linkInfo2.sv;
					float x = sv2.wpos.x;
					float y = sv2.wpos.y;
					float z = sv2.wpos.z;
					vertexLengthInfo.length = (float)global::System.Math.Sqrt((basePos.z - z) * (basePos.z - z) + ((basePos.x - x) * (basePos.x - x) + (basePos.y - y) * (basePos.y - y)));
					list.Add(vertexLengthInfo);
					bool flag = hashSet.Add(linkInfo2.sv);
					if (linkInfo2.count > 1)
					{
						continue;
					}
					foreach (ShareVertex item in linkInfo2.sv.linkShareVertexSet)
					{
						if (!hashSet.Contains(item))
						{
							float x2 = item.wpos.x;
							float y2 = item.wpos.y;
							float z2 = item.wpos.z;
							if (!((float)global::System.Math.Sqrt((basePos.z - z2) * (basePos.z - z2) + ((basePos.x - x2) * (basePos.x - x2) + (basePos.y - y2) * (basePos.y - y2))) > weightLength))
							{
								LinkInfo linkInfo3 = new LinkInfo();
								linkInfo3.sv = item;
								linkInfo3.length = (float)global::System.Math.Sqrt((basePos.z - z2) * (basePos.z - z2) + ((basePos.x - x2) * (basePos.x - x2) + (basePos.y - y2) * (basePos.y - y2)));
								linkInfo3.count = linkInfo2.count + 1;
								stack.Push(linkInfo3);
							}
						}
					}
				}
				while (stack.Count >= 1);
			}
			list.Sort((VertexLengthInfo a, VertexLengthInfo b) => (!(a.length < b.length)) ? 1 : (-1));
			global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex> list2 = new global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.ShareVertex>();
			if (maxCount >= 1)
			{
				if (list.Count < 1)
				{
					return list2;
				}
				int num = 1;
				while (true)
				{
					list2.Add(list[num + -1].sv);
					if (num >= maxCount)
					{
						return list2;
					}
					if (num >= list.Count)
					{
						break;
					}
					num++;
				}
				return list2;
			}
			return list2;
		}

		public void CalcMeshWorldPositionNormalTangent(bool isSkinning, global::UnityEngine.Mesh mesh, global::System.Collections.Generic.List<global::UnityEngine.Transform> bones, global::UnityEngine.Matrix4x4[] bindPoseList, global::UnityEngine.BoneWeight[] boneWeightList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector4> wtanList)
		{
			wposList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wnorList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wtanList = new global::System.Collections.Generic.List<global::UnityEngine.Vector4>();
			if (mesh == null)
			{
				return;
			}
			int vertexCount = mesh.vertexCount;
			global::UnityEngine.Vector3[] vertices = mesh.vertices;
			global::UnityEngine.Vector3[] normals = mesh.normals;
			global::UnityEngine.Vector4[] tangents = mesh.tangents;
			bool flag = normals == null || normals.Length == 0;
			bool flag2 = tangents == null || tangents.Length == 0;
			if (isSkinning)
			{
				float[] array = new float[4];
				int[] array2 = new int[4];
				if (vertexCount < 1)
				{
					return;
				}
				long num = 0L;
				while (true)
				{
					if ((uint)num >= (uint)boneWeightList.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float num2 = global::UnityEngine.Vector3.zero.x;
					float num3 = global::UnityEngine.Vector3.zero.y;
					float num4 = global::UnityEngine.Vector3.zero.z;
					array[0] = boneWeightList[(nint)num].weight0;
					if ((uint)num >= (uint)boneWeightList.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[1] = boneWeightList[(nint)num].weight1;
					if ((uint)num >= (uint)boneWeightList.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[2] = boneWeightList[(nint)num].weight2;
					if ((uint)num >= (uint)boneWeightList.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[3] = boneWeightList[(nint)num].weight3;
					if ((uint)num >= (uint)boneWeightList.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[0] = boneWeightList[(nint)num].boneIndex0;
					if ((uint)num >= (uint)boneWeightList.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[1] = boneWeightList[(nint)num].boneIndex1;
					if ((uint)num >= (uint)boneWeightList.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[2] = boneWeightList[(nint)num].boneIndex2;
					if ((uint)num >= (uint)boneWeightList.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[3] = boneWeightList[(nint)num].boneIndex3;
					long num5 = 0L;
					float num6 = num2;
					float num7 = num3;
					float num8 = num4;
					float num9 = num2;
					float num10 = num3;
					float num11 = num4;
					while (true)
					{
						float num12 = array[(nint)num5];
						if (num12 > 0f)
						{
							if ((uint)num5 >= (uint)array2.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (bones == null)
							{
								throw new global::System.NullReferenceException();
							}
							int num13 = array2[(nint)num5];
							global::UnityEngine.Transform transform = bones[num13];
							if (bindPoseList == null)
							{
								throw new global::System.NullReferenceException();
							}
							if ((uint)num >= (uint)vertices.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)num13 >= (uint)bindPoseList.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.Vector3 point = vertices[(nint)num];
							global::UnityEngine.Vector3 vector = transform.TransformPoint(bindPoseList[num13].MultiplyPoint3x4(point));
							if (!flag)
							{
								if ((uint)num >= (uint)normals.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num13 >= (uint)bindPoseList.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								global::UnityEngine.Vector3 vector2 = normals[(nint)num];
								global::UnityEngine.Vector3 vector3 = transform.TransformVector(bindPoseList[num13].MultiplyVector(vector2));
								float num16;
								float num17;
								float num18;
								if ((float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y)) > 1E-05f)
								{
									float num14 = vector3.x / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
									float num15 = vector3.y / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
									num16 = vector3.z / (float)global::System.Math.Sqrt(vector3.z * vector3.z + (vector3.x * vector3.x + vector3.y * vector3.y));
									num17 = num15;
									num18 = num14;
								}
								else
								{
									num18 = global::UnityEngine.Vector3.zero.x;
									num17 = global::UnityEngine.Vector3.zero.y;
									num16 = global::UnityEngine.Vector3.zero.z;
								}
								num6 += num12 * num18;
								num7 += num12 * num17;
								num8 += num12 * num16;
							}
							if (flag2)
							{
								float num19 = num2 + num12 * vector.x;
								float num20 = num3 + num12 * vector.y;
								num4 += num12 * vector.z;
								num3 = num20;
								num2 = num19;
							}
							else
							{
								if ((uint)num >= (uint)tangents.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num13 >= (uint)bindPoseList.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								float z = tangents[(nint)num].z;
								float y = tangents[(nint)num].y;
								float x = tangents[(nint)num].x;
								global::UnityEngine.Vector3 vector4 = transform.TransformVector(bindPoseList[num13].MultiplyVector(new global::UnityEngine.Vector3
								{
									x = x,
									y = y,
									z = z
								}));
								float num23;
								float num24;
								float num25;
								if ((float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y)) > 1E-05f)
								{
									float num21 = vector4.x / (float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y));
									float num22 = vector4.y / (float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y));
									num23 = vector4.z / (float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y));
									num24 = num22;
									num25 = num21;
								}
								else
								{
									num25 = global::UnityEngine.Vector3.zero.x;
									num24 = global::UnityEngine.Vector3.zero.y;
									num23 = global::UnityEngine.Vector3.zero.z;
								}
								float num26 = num2 + num12 * vector.x;
								float num27 = num3 + num12 * vector.y;
								float num28 = num4 + num12 * vector.z;
								float num29 = num9 + num12 * num25;
								float num30 = num10 + num12 * num24;
								num11 += num12 * num23;
								num10 = num30;
								num9 = num29;
								num4 = num28;
								num3 = num27;
								num2 = num26;
							}
						}
						if (num5 + 1L == 4L)
						{
							break;
						}
						num5++;
					}
					wposList.Add(new global::UnityEngine.Vector3
					{
						x = num2,
						y = num3,
						z = num4
					});
					if (!flag)
					{
						wnorList.Add(new global::UnityEngine.Vector3
						{
							x = num6,
							y = num7,
							z = num8
						});
					}
					if (!flag2)
					{
						if ((uint)num >= (uint)tangents.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::System.Collections.Generic.List<global::UnityEngine.Vector4> list = wtanList;
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						float w = tangents[(nint)num].w;
						list.Add(new global::UnityEngine.Vector4
						{
							x = num9,
							y = num10,
							z = num11,
							w = w
						});
					}
					if (num + 1L == (uint)vertexCount)
					{
						break;
					}
					num++;
				}
				return;
			}
			global::UnityEngine.Transform transform2 = bones[0];
			if (vertexCount < 1)
			{
				return;
			}
			long num31 = 0L;
			while (true)
			{
				if ((uint)num31 >= (uint)vertices.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (transform2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Vector3 item = transform2.TransformPoint(vertices[(nint)num31]);
				wposList.Add(item);
				if (!flag)
				{
					global::UnityEngine.Vector3 vector5 = transform2.TransformDirection(normals[(nint)num31]);
					float z2;
					float y2;
					float x2;
					if ((float)global::System.Math.Sqrt(vector5.z * vector5.z + (vector5.x * vector5.x + vector5.y * vector5.y)) > 1E-05f)
					{
						float num32 = vector5.x / (float)global::System.Math.Sqrt(vector5.z * vector5.z + (vector5.x * vector5.x + vector5.y * vector5.y));
						float num33 = vector5.y / (float)global::System.Math.Sqrt(vector5.z * vector5.z + (vector5.x * vector5.x + vector5.y * vector5.y));
						z2 = vector5.z / (float)global::System.Math.Sqrt(vector5.z * vector5.z + (vector5.x * vector5.x + vector5.y * vector5.y));
						y2 = num33;
						x2 = num32;
					}
					else
					{
						x2 = global::UnityEngine.Vector3.zero.x;
						y2 = global::UnityEngine.Vector3.zero.y;
						z2 = global::UnityEngine.Vector3.zero.z;
					}
					wnorList.Add(new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z2
					});
				}
				if (!flag2)
				{
					float x3 = tangents[(nint)num31].x;
					float y3 = tangents[(nint)num31].y;
					float z3 = tangents[(nint)num31].z;
					global::UnityEngine.Vector3 vector6 = transform2.TransformDirection(new global::UnityEngine.Vector3
					{
						x = x3,
						y = y3,
						z = z3
					});
					float z4;
					float y4;
					float x4;
					if ((float)global::System.Math.Sqrt(vector6.z * vector6.z + (vector6.x * vector6.x + vector6.y * vector6.y)) > 1E-05f)
					{
						float num34 = vector6.x / (float)global::System.Math.Sqrt(vector6.z * vector6.z + (vector6.x * vector6.x + vector6.y * vector6.y));
						float num35 = vector6.y / (float)global::System.Math.Sqrt(vector6.z * vector6.z + (vector6.x * vector6.x + vector6.y * vector6.y));
						z4 = vector6.z / (float)global::System.Math.Sqrt(vector6.z * vector6.z + (vector6.x * vector6.x + vector6.y * vector6.y));
						y4 = num35;
						x4 = num34;
					}
					else
					{
						x4 = global::UnityEngine.Vector3.zero.x;
						y4 = global::UnityEngine.Vector3.zero.y;
						z4 = global::UnityEngine.Vector3.zero.z;
					}
					if ((uint)num31 >= (uint)tangents.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.List<global::UnityEngine.Vector4> list2 = wtanList;
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					float w2 = tangents[(nint)num31].w;
					list2.Add(new global::UnityEngine.Vector4
					{
						x = x4,
						y = y4,
						z = z4,
						w = w2
					});
				}
				if ((uint)vertexCount == num31 + 1L)
				{
					break;
				}
				num31++;
			}
		}
	}
}
