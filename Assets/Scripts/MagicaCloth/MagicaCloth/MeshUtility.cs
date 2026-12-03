using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public static class MeshUtility
	{
		private class TetraVertex
		{
			public int index;

			public global::UnityEngine.Vector3 pos;

			public TetraVertex()
			{
			}

			public TetraVertex(global::UnityEngine.Vector3 pos, int index)
			{
				this.pos = pos;
				this.index = index;
			}
		}

		private class Tetra
		{
			public global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> vertexList = new global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex>();

			public global::UnityEngine.Vector3 circumCenter;

			public float circumRadius;

			public global::UnityEngine.Vector3 tetraCenter;

			public float tetraSize;

			public Tetra()
			{
			}

			public Tetra(TetraVertex a, TetraVertex b, TetraVertex c, TetraVertex d)
			{
				vertexList.Add(a);
				vertexList.Add(b);
				vertexList.Add(c);
				vertexList.Add(d);
				CalcSize();
			}

			public ulong GetTetraHash()
			{
				TetraVertex tetraVertex = vertexList[0];
				global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> list = vertexList;
				int index = tetraVertex.index;
				TetraVertex tetraVertex2 = list[1];
				global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> list2 = vertexList;
				int index2 = tetraVertex2.index;
				TetraVertex tetraVertex3 = list2[2];
				return DataUtility.PackQuater(index, index2, tetraVertex3.index, vertexList[3].index);
			}

			public void CalcCircumcircle()
			{
				TetraVertex tetraVertex = vertexList[0];
				global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> list = vertexList;
				float x = tetraVertex.pos.x;
				float y = tetraVertex.pos.y;
				float z = tetraVertex.pos.z;
				TetraVertex tetraVertex2 = list[1];
				global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> list2 = vertexList;
				float x2 = tetraVertex2.pos.x;
				float y2 = tetraVertex2.pos.y;
				float z2 = tetraVertex2.pos.z;
				TetraVertex tetraVertex3 = list2[2];
				global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> list3 = vertexList;
				float x3 = tetraVertex3.pos.x;
				float y3 = tetraVertex3.pos.y;
				float z3 = tetraVertex3.pos.z;
				TetraVertex tetraVertex4 = list3[3];
				float x4 = tetraVertex4.pos.x;
				float y4 = tetraVertex4.pos.y;
				float z4 = tetraVertex4.pos.z;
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

			public bool ContainsPoint(TetraVertex p1)
			{
				return vertexList.Contains(p1);
			}

			public bool ContainsPoint(TetraVertex p1, TetraVertex p2, TetraVertex p3, TetraVertex p4)
			{
				if (!vertexList.Contains(p1))
				{
					if (vertexList.Contains(p2))
					{
						return true;
					}
					if (vertexList.Contains(p3))
					{
						return true;
					}
					return vertexList.Contains(p4);
				}
				return true;
			}

			public void CalcSize()
			{
				TetraVertex tetraVertex = vertexList[0];
				global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> list = vertexList;
				float x = tetraVertex.pos.x;
				float y = tetraVertex.pos.y;
				float z = tetraVertex.pos.z;
				TetraVertex tetraVertex2 = list[1];
				global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> list2 = vertexList;
				float z2 = tetraVertex2.pos.z;
				float x2 = tetraVertex2.pos.x;
				float y2 = tetraVertex2.pos.y;
				TetraVertex tetraVertex3 = list2[2];
				global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> list3 = vertexList;
				float x3 = tetraVertex3.pos.x;
				float y3 = tetraVertex3.pos.y;
				float z3 = tetraVertex3.pos.z;
				TetraVertex tetraVertex4 = list3[3];
				float x4 = tetraVertex4.pos.x;
				float y4 = tetraVertex4.pos.y;
				float z4 = tetraVertex4.pos.z;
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
				TetraVertex tetraVertex = vertexList[0];
				global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> list = vertexList;
				float z = tetraVertex.pos.z;
				float x = tetraVertex.pos.x;
				float y = tetraVertex.pos.y;
				TetraVertex tetraVertex2 = list[1];
				global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> list2 = vertexList;
				float x2 = tetraVertex2.pos.x;
				float y2 = tetraVertex2.pos.y;
				float z2 = tetraVertex2.pos.z;
				TetraVertex tetraVertex3 = list2[2];
				global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> list3 = vertexList;
				float x3 = tetraVertex3.pos.x;
				float y3 = tetraVertex3.pos.y;
				float z3 = tetraVertex3.pos.z;
				TetraVertex tetraVertex4 = list3[3];
				float x4 = tetraVertex4.pos.x;
				float y4 = tetraVertex4.pos.y;
				float z4 = tetraVertex4.pos.z;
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

		public static global::UnityEngine.GameObject ReplaceSkinnedMeshRendererToMeshRenderer(global::UnityEngine.SkinnedMeshRenderer sren, bool replaceSkinnedMeshRenderer)
		{
			global::UnityEngine.GameObject gameObject = sren.gameObject;
			sren.enabled = false;
			if (!replaceSkinnedMeshRenderer)
			{
				global::UnityEngine.GameObject gameObject2 = new global::UnityEngine.GameObject(gameObject.name + "[work mesh]");
				global::UnityEngine.Transform transform = gameObject2.transform;
				transform.SetParent(gameObject.transform);
				transform.localPosition = global::UnityEngine.Vector3.zero;
				transform.localRotation = global::UnityEngine.Quaternion.identity;
				transform.localScale = global::UnityEngine.Vector3.one;
				gameObject = gameObject2;
			}
			gameObject.AddComponent<global::UnityEngine.MeshFilter>().sharedMesh = sren.sharedMesh;
			global::UnityEngine.MeshRenderer meshRenderer = gameObject.AddComponent<global::UnityEngine.MeshRenderer>();
			meshRenderer.sharedMaterials = sren.sharedMaterials;
			meshRenderer.lightProbeUsage = sren.lightProbeUsage;
			meshRenderer.probeAnchor = sren.probeAnchor;
			meshRenderer.reflectionProbeUsage = sren.reflectionProbeUsage;
			meshRenderer.shadowCastingMode = sren.shadowCastingMode;
			meshRenderer.receiveShadows = sren.receiveShadows;
			meshRenderer.motionVectorGenerationMode = sren.motionVectorGenerationMode;
			meshRenderer.allowOcclusionWhenDynamic = sren.allowOcclusionWhenDynamic;
			if (replaceSkinnedMeshRenderer)
			{
				UnityEngine.Object.Destroy(sren);
			}
			return gameObject;
		}

		public static bool CalcMeshWorldPositionNormalTangent(MeshData meshData, global::System.Collections.Generic.List<global::UnityEngine.Transform> boneList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wtanList)
		{
			wposList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wnorList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wtanList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			bool flag = meshData == null;
			if (boneList == null)
			{
				return false;
			}
			if (flag)
			{
				return false;
			}
			if (meshData.isSkinning)
			{
				float[] array = new float[4];
				int[] array2 = new int[4];
				if (meshData.vertexCount < 1)
				{
					return true;
				}
				long num = 0L;
				while (true)
				{
					uint num2 = meshData.vertexInfoList[(nint)num];
					float num3 = global::UnityEngine.Vector3.zero.x;
					float num4 = global::UnityEngine.Vector3.zero.y;
					float num5 = global::UnityEngine.Vector3.zero.z;
					float z;
					float y;
					float x;
					float z2;
					float y2;
					float x2;
					if (num2 >> 28 != 0)
					{
						long num6 = num2 & 0xFFFFFFF;
						int num7 = -1;
						long num8 = 0L;
						float num9 = num3;
						float num10 = num4;
						float num11 = num5;
						float num12 = num3;
						float num13 = num4;
						float num14 = num5;
						float weight;
						global::UnityEngine.Vector3 vector;
						global::UnityEngine.Vector3 vector2;
						global::UnityEngine.Vector3 vector3;
						while (true)
						{
							long num15 = (num2 & 0xFFFFFFF) + num7 + 1L;
							MeshData.VertexWeight[] vertexWeightList = meshData.vertexWeightList;
							if ((uint)num6 >= (uint)vertexWeightList.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::UnityEngine.Vector3 localTan = vertexWeightList[(nint)num15].localTan;
							int parentIndex = vertexWeightList[(nint)num15].parentIndex;
							global::UnityEngine.Vector3 localPos = vertexWeightList[(nint)num15].localPos;
							global::UnityEngine.Vector3 localNor = vertexWeightList[(nint)num15].localNor;
							weight = vertexWeightList[(nint)num15].weight;
							global::UnityEngine.Transform transform = boneList[parentIndex];
							vector = transform.TransformPoint(localPos);
							vector2 = transform.TransformDirection(localNor);
							vector3 = transform.TransformDirection(localTan);
							if ((long)(num2 >> 28) * 44L == num8 + 44L)
							{
								break;
							}
							long num16 = num6 + 1L;
							int num17 = num7 + 1;
							long num18 = num8 + 44L;
							float num19 = num3 + weight * vector.x;
							float num20 = num4 + weight * vector.y;
							float num21 = num5 + weight * vector.z;
							float num22 = num9 + weight * vector2.x;
							float num23 = num10 + weight * vector2.y;
							float num24 = num11 + weight * vector2.z;
							float num25 = num12 + weight * vector3.x;
							float num26 = num13 + weight * vector3.y;
							num14 += weight * vector3.z;
							num13 = num26;
							num12 = num25;
							num11 = num24;
							num10 = num23;
							num9 = num22;
							num5 = num21;
							num4 = num20;
							num3 = num19;
							num8 = num18;
							num7 = num17;
							num6 = num16;
						}
						float num27 = num3 + weight * vector.x;
						float num28 = num4 + weight * vector.y;
						float num29 = num5 + weight * vector.z;
						float num30 = num9 + weight * vector2.x;
						float num31 = num10 + weight * vector2.y;
						float num32 = num11 + weight * vector2.z;
						float num33 = num12 + weight * vector3.x;
						float num34 = num13 + weight * vector3.y;
						z = num14 + weight * vector3.z;
						y = num34;
						x = num33;
						z2 = num32;
						y2 = num31;
						x2 = num30;
						num5 = num29;
						num4 = num28;
						num3 = num27;
					}
					else
					{
						x2 = num3;
						y2 = num4;
						z2 = num5;
						x = num3;
						y = num4;
						z = num5;
					}
					wposList.Add(new global::UnityEngine.Vector3
					{
						x = num3,
						y = num4,
						z = num5
					});
					wnorList.Add(new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z2
					});
					wtanList.Add(new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					});
					if (num + 1L >= meshData.vertexCount)
					{
						break;
					}
					num++;
				}
				return true;
			}
			global::UnityEngine.Transform transform2 = boneList[0];
			if (meshData.vertexCount < 1)
			{
				return true;
			}
			long num35 = 0L;
			while (true)
			{
				MeshData.VertexWeight[] vertexWeightList2 = meshData.vertexWeightList;
				if ((uint)num35 >= (uint)vertexWeightList2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (transform2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Vector3 localTan2 = vertexWeightList2[(nint)num35].localTan;
				global::UnityEngine.Vector3 localPos2 = vertexWeightList2[(nint)num35].localPos;
				global::UnityEngine.Vector3 localNor2 = vertexWeightList2[(nint)num35].localNor;
				global::UnityEngine.Vector3 item = transform2.TransformPoint(localPos2);
				global::UnityEngine.Vector3 item2 = transform2.TransformDirection(localNor2);
				global::UnityEngine.Vector3 item3 = transform2.TransformDirection(localTan2);
				wposList.Add(item);
				wnorList.Add(item2);
				wtanList.Add(item3);
				if (num35 + 1L >= meshData.vertexCount)
				{
					break;
				}
				num35++;
			}
			return true;
		}

		public static bool CalcMeshWorldPositionNormalTangent(global::UnityEngine.Renderer ren, global::UnityEngine.Mesh mesh, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wtanList)
		{
			wposList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wnorList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wtanList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			if (!(ren == null))
			{
				if (mesh == null)
				{
					return false;
				}
				int vertexCount = mesh.vertexCount;
				global::UnityEngine.Vector3[] vertices = mesh.vertices;
				global::UnityEngine.Vector3[] normals = mesh.normals;
				bool flag = normals == null || normals.Length == 0;
				global::UnityEngine.Vector4[] tangents = mesh.tangents;
				bool flag2 = tangents == null || tangents.Length == 0;
				if (ren is not null)
				{
					if (ren is global::UnityEngine.MeshRenderer)
					{
						global::UnityEngine.Transform transform = (ren as global::UnityEngine.MeshRenderer).transform;
						if (vertexCount < 1)
						{
							return true;
						}
						long num = 0L;
						while (true)
						{
							if ((uint)num >= (uint)vertices.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (transform is null)
							{
								throw new global::System.NullReferenceException();
							}
							global::UnityEngine.Vector3 item = transform.TransformPoint(vertices[(nint)num]);
							wposList.Add(item);
							if (!flag)
							{
								global::UnityEngine.Vector3 vector = transform.TransformDirection(normals[(nint)num]);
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
								wnorList.Add(new global::UnityEngine.Vector3
								{
									x = x,
									y = y,
									z = z
								});
							}
							if (!flag2)
							{
								float x2 = tangents[(nint)num].x;
								float y2 = tangents[(nint)num].y;
								float z2 = tangents[(nint)num].z;
								global::UnityEngine.Vector3 vector2 = transform.TransformDirection(new global::UnityEngine.Vector3
								{
									x = x2,
									y = y2,
									z = z2
								});
								float z3;
								float y3;
								float x3;
								if ((float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)) > 1E-05f)
								{
									float num4 = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
									float num5 = vector2.y / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
									z3 = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
									y3 = num5;
									x3 = num4;
								}
								else
								{
									x3 = global::UnityEngine.Vector3.zero.x;
									y3 = global::UnityEngine.Vector3.zero.y;
									z3 = global::UnityEngine.Vector3.zero.z;
								}
								wtanList.Add(new global::UnityEngine.Vector3
								{
									x = x3,
									y = y3,
									z = z3
								});
							}
							if ((uint)vertexCount == num + 1L)
							{
								break;
							}
							num++;
						}
						return true;
					}
					if (!(ren is global::UnityEngine.SkinnedMeshRenderer))
					{
						return true;
					}
					global::UnityEngine.Transform[] bones = (ren as global::UnityEngine.SkinnedMeshRenderer).bones;
					global::UnityEngine.Matrix4x4[] bindposes = mesh.bindposes;
					global::UnityEngine.BoneWeight[] boneWeights = mesh.boneWeights;
					float[] array = new float[4];
					int[] array2 = new int[4];
					if (vertexCount < 1)
					{
						return true;
					}
					long num6 = 0L;
					while (true)
					{
						if ((uint)num6 >= (uint)boneWeights.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						float num7 = global::UnityEngine.Vector3.zero.x;
						float num8 = global::UnityEngine.Vector3.zero.y;
						float num9 = global::UnityEngine.Vector3.zero.z;
						array[0] = boneWeights[(nint)num6].weight0;
						if ((uint)num6 >= (uint)boneWeights.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[1] = boneWeights[(nint)num6].weight1;
						if ((uint)num6 >= (uint)boneWeights.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[2] = boneWeights[(nint)num6].weight2;
						if ((uint)num6 >= (uint)boneWeights.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[3] = boneWeights[(nint)num6].weight3;
						if ((uint)num6 >= (uint)boneWeights.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[0] = boneWeights[(nint)num6].boneIndex0;
						if ((uint)num6 >= (uint)boneWeights.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[1] = boneWeights[(nint)num6].boneIndex1;
						if ((uint)num6 >= (uint)boneWeights.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[2] = boneWeights[(nint)num6].boneIndex2;
						if ((uint)num6 >= (uint)boneWeights.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[3] = boneWeights[(nint)num6].boneIndex3;
						long num10 = 0L;
						float num11 = num7;
						float num12 = num8;
						float num13 = num9;
						float num14 = num7;
						float num15 = num8;
						float num16 = num9;
						while (true)
						{
							float num17 = array[(nint)num10];
							if (num17 > 0f)
							{
								if ((uint)num10 >= (uint)array2.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (bones == null)
								{
									throw new global::System.NullReferenceException();
								}
								int num18 = array2[(nint)num10];
								if ((uint)num18 >= (uint)bones.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (bindposes == null)
								{
									throw new global::System.NullReferenceException();
								}
								if ((uint)num6 >= (uint)vertices.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num18 >= (uint)bindposes.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								global::UnityEngine.Transform transform2 = bones[num18];
								global::UnityEngine.Vector3 point = vertices[(nint)num6];
								global::UnityEngine.Vector3 vector3 = transform2.TransformPoint(bindposes[num18].MultiplyPoint3x4(point));
								if (!flag)
								{
									if ((uint)num6 >= (uint)normals.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if ((uint)num18 >= (uint)bindposes.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									global::UnityEngine.Vector3 vector4 = normals[(nint)num6];
									global::UnityEngine.Vector3 vector5 = transform2.TransformVector(bindposes[num18].MultiplyVector(vector4));
									float num21;
									float num22;
									float num23;
									if ((float)global::System.Math.Sqrt(vector5.z * vector5.z + (vector5.x * vector5.x + vector5.y * vector5.y)) > 1E-05f)
									{
										float num19 = vector5.x / (float)global::System.Math.Sqrt(vector5.z * vector5.z + (vector5.x * vector5.x + vector5.y * vector5.y));
										float num20 = vector5.y / (float)global::System.Math.Sqrt(vector5.z * vector5.z + (vector5.x * vector5.x + vector5.y * vector5.y));
										num21 = vector5.z / (float)global::System.Math.Sqrt(vector5.z * vector5.z + (vector5.x * vector5.x + vector5.y * vector5.y));
										num22 = num20;
										num23 = num19;
									}
									else
									{
										num23 = global::UnityEngine.Vector3.zero.x;
										num22 = global::UnityEngine.Vector3.zero.y;
										num21 = global::UnityEngine.Vector3.zero.z;
									}
									num11 += num17 * num23;
									num12 += num17 * num22;
									num13 += num17 * num21;
								}
								if (flag2)
								{
									float num24 = num7 + num17 * vector3.x;
									float num25 = num8 + num17 * vector3.y;
									num9 += num17 * vector3.z;
									num8 = num25;
									num7 = num24;
								}
								else
								{
									if ((uint)num6 >= (uint)tangents.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if ((uint)num18 >= (uint)bindposes.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									float z4 = tangents[(nint)num6].z;
									float y4 = tangents[(nint)num6].y;
									float x4 = tangents[(nint)num6].x;
									global::UnityEngine.Vector3 vector6 = transform2.TransformVector(bindposes[num18].MultiplyVector(new global::UnityEngine.Vector3
									{
										x = x4,
										y = y4,
										z = z4
									}));
									float num28;
									float num29;
									float num30;
									if ((float)global::System.Math.Sqrt(vector6.z * vector6.z + (vector6.x * vector6.x + vector6.y * vector6.y)) > 1E-05f)
									{
										float num26 = vector6.x / (float)global::System.Math.Sqrt(vector6.z * vector6.z + (vector6.x * vector6.x + vector6.y * vector6.y));
										float num27 = vector6.y / (float)global::System.Math.Sqrt(vector6.z * vector6.z + (vector6.x * vector6.x + vector6.y * vector6.y));
										num28 = vector6.z / (float)global::System.Math.Sqrt(vector6.z * vector6.z + (vector6.x * vector6.x + vector6.y * vector6.y));
										num29 = num27;
										num30 = num26;
									}
									else
									{
										num30 = global::UnityEngine.Vector3.zero.x;
										num29 = global::UnityEngine.Vector3.zero.y;
										num28 = global::UnityEngine.Vector3.zero.z;
									}
									float num31 = num7 + num17 * vector3.x;
									float num32 = num8 + num17 * vector3.y;
									float num33 = num9 + num17 * vector3.z;
									float num34 = num14 + num17 * num30;
									float num35 = num15 + num17 * num29;
									num16 += num17 * num28;
									num15 = num35;
									num14 = num34;
									num9 = num33;
									num8 = num32;
									num7 = num31;
								}
							}
							if (num10 + 1L == 4L)
							{
								break;
							}
							num10++;
						}
						wposList.Add(new global::UnityEngine.Vector3
						{
							x = num7,
							y = num8,
							z = num9
						});
						if (!flag)
						{
							wnorList.Add(new global::UnityEngine.Vector3
							{
								x = num11,
								y = num12,
								z = num13
							});
						}
						if (!flag2)
						{
							wtanList.Add(new global::UnityEngine.Vector3
							{
								x = num14,
								y = num15,
								z = num16
							});
						}
						if (num6 + 1L == (uint)vertexCount)
						{
							break;
						}
						num6++;
					}
					return true;
				}
				return true;
			}
			return false;
		}

		public static bool CalcMeshLocalNormalTangent(global::System.Collections.Generic.List<int> selectList, global::UnityEngine.Vector3[] vlist, global::UnityEngine.Vector2[] uvlist, int[] triangles, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> lnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> ltanList)
		{
			lnorList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			ltanList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			int num = triangles.Length;
			int num2 = vlist.Length;
			if (num2 >= 1)
			{
				int num3 = num2;
				while (true)
				{
					lnorList.Add(global::UnityEngine.Vector3.zero);
					ltanList.Add(global::UnityEngine.Vector3.zero);
					if (num3 == 1)
					{
						break;
					}
					num3 += -1;
				}
			}
			if (num >= 3)
			{
				long num4 = 0L;
				int num5 = 0;
				while (true)
				{
					int num6 = triangles.Length;
					if ((uint)num4 >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num4 + 1L) >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num4 + 2L) >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num7 = triangles[num5];
					int num8 = vlist.Length;
					if ((uint)num7 >= (uint)num8)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num9 = triangles[num5 + 1];
					if ((uint)num9 >= (uint)num8)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num10 = triangles[num5 + 2];
					if ((uint)num10 >= (uint)num8)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num11 = uvlist.Length;
					if ((uint)num7 >= (uint)num11)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num9 >= (uint)num11)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num10 >= (uint)num11)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float x = vlist[num7].x;
					float y = vlist[num7].y;
					float z = vlist[num7].z;
					float x2 = vlist[num9].x;
					float y2 = vlist[num9].y;
					float z2 = vlist[num9].z;
					float x3 = vlist[num10].x;
					float y3 = vlist[num10].y;
					float z3 = vlist[num10].z;
					float x4 = uvlist[num7].x;
					float y4 = uvlist[num7].y;
					float x5 = uvlist[num9].x;
					float y5 = uvlist[num9].y;
					float x6 = uvlist[num10].x;
					float y6 = uvlist[num10].y;
					if (selectList != null)
					{
						int num12 = selectList[num7];
						int num13 = selectList[num9];
						int num14 = selectList[num10];
						if (num12 == 0 || num13 == 0 || num14 == 0)
						{
							goto IL_11b8;
						}
					}
					float num17;
					float num18;
					float num19;
					if ((float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)))) > 1E-05f)
					{
						float num15 = (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f))));
						float num16 = ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f))));
						num17 = (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) / (float)global::System.Math.Sqrt((1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) * (1000f * (x2 - x) * (1000f * (y3 - y)) - 1000f * (y2 - y) * (1000f * (x3 - x))) + ((1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) * (1000f * (y2 - y) * ((z3 - z) * 1000f) - (z2 - z) * 1000f * (1000f * (y3 - y))) + ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f)) * ((z2 - z) * 1000f * (1000f * (x3 - x)) - 1000f * (x2 - x) * ((z3 - z) * 1000f))));
						num18 = num16;
						num19 = num15;
					}
					else
					{
						num19 = global::UnityEngine.Vector3.zero.x;
						num18 = global::UnityEngine.Vector3.zero.y;
						num17 = global::UnityEngine.Vector3.zero.z;
					}
					global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = lnorList;
					global::UnityEngine.Vector3 vector = list[num7];
					list[num7] = new global::UnityEngine.Vector3
					{
						x = num19 + vector.x,
						y = num18 + vector.y,
						z = num17 + vector.z
					};
					global::System.Collections.Generic.List<global::UnityEngine.Vector3> list2 = lnorList;
					global::UnityEngine.Vector3 vector2 = list2[num9];
					list2[num9] = new global::UnityEngine.Vector3
					{
						x = num19 + vector2.x,
						y = num18 + vector2.y,
						z = num17 + vector2.z
					};
					global::System.Collections.Generic.List<global::UnityEngine.Vector3> list3 = lnorList;
					global::UnityEngine.Vector3 vector3 = list3[num10];
					list3[num10] = new global::UnityEngine.Vector3
					{
						x = num19 + vector3.x,
						y = num18 + vector3.y,
						z = num17 + vector3.z
					};
					float num20;
					float num21;
					float num22;
					if ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4) == 0f)
					{
						num20 = global::UnityEngine.Vector3.zero.x;
						num21 = global::UnityEngine.Vector3.zero.y;
						num22 = global::UnityEngine.Vector3.zero.z;
						global::UnityEngine.Debug.LogError("area = 0!");
					}
					else
					{
						float num23 = -((x2 - x) * (y6 - y4) - (x3 - x) * (y5 - y4)) * (1f / ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)));
						float num24 = -((y2 - y) * (y6 - y4) - (y3 - y) * (y5 - y4)) * (1f / ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)));
						num22 = 1f / ((x5 - x4) * (y6 - y4) - (y5 - y4) * (x6 - x4)) * -((z2 - z) * (y6 - y4) - (z3 - z) * (y5 - y4));
						num21 = num24;
						num20 = num23;
					}
					global::System.Collections.Generic.List<global::UnityEngine.Vector3> list4 = ltanList;
					global::UnityEngine.Vector3 vector4 = list4[num7];
					list4[num7] = new global::UnityEngine.Vector3
					{
						x = num20 + vector4.x,
						y = num21 + vector4.y,
						z = num22 + vector4.z
					};
					global::System.Collections.Generic.List<global::UnityEngine.Vector3> list5 = ltanList;
					global::UnityEngine.Vector3 vector5 = list5[num9];
					list5[num9] = new global::UnityEngine.Vector3
					{
						x = num20 + vector5.x,
						y = num21 + vector5.y,
						z = num22 + vector5.z
					};
					global::System.Collections.Generic.List<global::UnityEngine.Vector3> list6 = ltanList;
					global::UnityEngine.Vector3 vector6 = list6[num10];
					list6[num10] = new global::UnityEngine.Vector3
					{
						x = num20 + vector6.x,
						y = num21 + vector6.y,
						z = num22 + vector6.z
					};
					IL_11b8:
					if ((long)(uint)((int)((ulong)(num * 1431655766L) >> 32) + (int)((ulong)(num * 1431655766L) >> 63)) * 3L == num4 + 3L)
					{
						break;
					}
					num4 += 3L;
					num5 += 3;
				}
			}
			if (num2 >= 1)
			{
				int num25 = 0;
				while (true)
				{
					global::UnityEngine.Vector3 vector7 = lnorList[num25];
					float x7 = global::UnityEngine.Vector3.zero.x;
					float y7 = global::UnityEngine.Vector3.zero.y;
					float z4 = global::UnityEngine.Vector3.zero.z;
					global::System.Collections.Generic.List<global::UnityEngine.Vector3> list8;
					float z7;
					float y10;
					float x10;
					if (!((vector7.z - z4) * (vector7.z - z4) + ((vector7.x - x7) * (vector7.x - x7) + (vector7.y - y7) * (vector7.y - y7)) < 9.9999994E-11f))
					{
						global::UnityEngine.Vector3 vector8 = ltanList[num25];
						float x8 = global::UnityEngine.Vector3.zero.x;
						float y8 = global::UnityEngine.Vector3.zero.y;
						float z5 = global::UnityEngine.Vector3.zero.z;
						if (!((vector8.z - z5) * (vector8.z - z5) + ((vector8.x - x8) * (vector8.x - x8) + (vector8.y - y8) * (vector8.y - y8)) < 9.9999994E-11f))
						{
							global::System.Collections.Generic.List<global::UnityEngine.Vector3> list7 = ltanList;
							global::UnityEngine.Vector3 vector9 = list7[num25];
							float z6;
							float y9;
							float x9;
							if ((float)global::System.Math.Sqrt(vector9.z * vector9.z + (vector9.x * vector9.x + vector9.y * vector9.y)) > 1E-05f)
							{
								float num26 = vector9.x / (float)global::System.Math.Sqrt(vector9.z * vector9.z + (vector9.x * vector9.x + vector9.y * vector9.y));
								float num27 = vector9.y / (float)global::System.Math.Sqrt(vector9.z * vector9.z + (vector9.x * vector9.x + vector9.y * vector9.y));
								z6 = vector9.z / (float)global::System.Math.Sqrt(vector9.z * vector9.z + (vector9.x * vector9.x + vector9.y * vector9.y));
								y9 = num27;
								x9 = num26;
							}
							else
							{
								x9 = global::UnityEngine.Vector3.zero.x;
								y9 = global::UnityEngine.Vector3.zero.y;
								z6 = global::UnityEngine.Vector3.zero.z;
							}
							list7[num25] = new global::UnityEngine.Vector3
							{
								x = x9,
								y = y9,
								z = z6
							};
							list8 = lnorList;
							global::UnityEngine.Vector3 vector10 = list8[num25];
							if ((float)global::System.Math.Sqrt(vector10.z * vector10.z + (vector10.x * vector10.x + vector10.y * vector10.y)) > 1E-05f)
							{
								float num28 = vector10.x / (float)global::System.Math.Sqrt(vector10.z * vector10.z + (vector10.x * vector10.x + vector10.y * vector10.y));
								float num29 = vector10.y / (float)global::System.Math.Sqrt(vector10.z * vector10.z + (vector10.x * vector10.x + vector10.y * vector10.y));
								z7 = vector10.z / (float)global::System.Math.Sqrt(vector10.z * vector10.z + (vector10.x * vector10.x + vector10.y * vector10.y));
								y10 = num29;
								x10 = num28;
							}
							else
							{
								x10 = global::UnityEngine.Vector3.zero.x;
								y10 = global::UnityEngine.Vector3.zero.y;
								z7 = global::UnityEngine.Vector3.zero.z;
							}
							goto IL_1833;
						}
					}
					ltanList[num25] = new global::UnityEngine.Vector3
					{
						y = 1f
					};
					list8 = lnorList;
					x10 = 1f;
					y10 = 0f;
					z7 = 0f;
					IL_1833:
					list8[num25] = new global::UnityEngine.Vector3
					{
						x = x10,
						y = y10,
						z = z7
					};
					if (num2 == num25 + 1)
					{
						break;
					}
					num25++;
				}
				return true;
			}
			return true;
		}

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<int>> GetTriangleToVertexLinkList(int vcnt, global::System.Collections.Generic.List<int> lineList, global::System.Collections.Generic.List<int> triangleList)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<int>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<int>>();
			if (vcnt >= 1)
			{
				int num = vcnt;
				while (true)
				{
					list.Add(new global::System.Collections.Generic.HashSet<int>());
					if (num == 1)
					{
						break;
					}
					num += -1;
				}
			}
			if (lineList != null)
			{
				int count = lineList.Count;
				if (count >= 1 && (uint)count >> 1 != 0)
				{
					int num2 = 1;
					int num3 = (int)((uint)count >> 1);
					while (true)
					{
						int num4 = lineList[num2 + -1];
						int num5 = lineList[num2];
						bool flag = list[num4].Add(num5);
						bool flag2 = list[num5].Add(num4);
						if (num3 == 1)
						{
							break;
						}
						num2 += 2;
						num3 += -1;
					}
				}
			}
			if (triangleList != null)
			{
				int count2 = triangleList.Count;
				if (count2 < 1)
				{
					return list;
				}
				if (count2 < 3)
				{
					return list;
				}
				int num6 = 2;
				int num7 = (int)((ulong)((long)(uint)count2 * 2863311531L) >> 33);
				while (true)
				{
					int num8 = triangleList[num6 + -2];
					int num9 = triangleList[num6 + -1];
					int num10 = triangleList[num6];
					bool flag3 = list[num8].Add(num9);
					bool flag4 = list[num8].Add(num10);
					bool flag5 = list[num9].Add(num8);
					bool flag6 = list[num9].Add(num10);
					bool flag7 = list[num10].Add(num8);
					bool flag8 = list[num10].Add(num9);
					if (num7 == 1)
					{
						break;
					}
					num6 += 3;
					num7 += -1;
				}
				return list;
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<int>> GetVertexLinkList(int vcnt, global::System.Collections.Generic.HashSet<uint> lineSet)
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<int>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<int>>();
			global::System.Collections.Generic.HashSet<uint>.Enumerator enumerator;
			if (vcnt >= 1)
			{
				int num = vcnt;
				while (true)
				{
					list.Add(new global::System.Collections.Generic.HashSet<int>());
					if (num == 1)
					{
						break;
					}
					num += -1;
				}
				enumerator = lineSet.GetEnumerator();
			}
			else
			{
				enumerator = lineSet.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					uint current = enumerator.Current;
					bool flag = list[(int)(current >> 16)].Add((int)(current & 0xFFFF));
					bool flag2 = list[(int)(current & 0xFFFF)].Add((int)(current >> 16));
				}
				return list;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public static global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<int>> GetVertexToTriangles(global::System.Collections.Generic.List<int> triangleList)
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<int>> dictionary = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.HashSet<int>>();
			if (triangleList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					int key = triangleList[num];
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, new global::System.Collections.Generic.HashSet<int>());
					}
					bool flag = dictionary[key].Add((int)((ulong)((long)(uint)num * 2863311531L) >> 33));
					if (num + 1 >= triangleList.Count)
					{
						break;
					}
					num++;
				}
				return dictionary;
			}
			return dictionary;
		}

		public static int RestTriangleVertex(int tindex, int v0, int v1, global::System.Collections.Generic.List<int> triangleList)
		{
			int num = 0;
			int num2;
			while (true)
			{
				num2 = triangleList[tindex * 3 + num];
				if (num2 != v0 && num2 != v1)
				{
					break;
				}
				if (num + 1 != 3)
				{
					num++;
					continue;
				}
				num2 = 0;
				break;
			}
			return num2;
		}

		public static void RestTriangleVertex(int tindex, int v0, global::System.Collections.Generic.List<int> triangleList, out int v1, out int v2)
		{
			int num = triangleList[tindex * 3];
			int num2 = triangleList[tindex * 3 + 1];
			int num3 = triangleList[tindex * 3 + 2];
			if (num != v0)
			{
				if (num2 == v0)
				{
					num2 = num;
				}
				else if (num3 == v0)
				{
					num3 = num2;
					num2 = num;
				}
				else
				{
					global::UnityEngine.Debug.LogError("RestTriangleVertex() failed!");
					num2 = -1;
					num3 = -1;
				}
			}
			v1 = num2;
			v2 = num3;
		}

		public static bool CheckAdjacentTriangle(int tindex0, int tindex1, global::System.Collections.Generic.List<int> triangleList)
		{
			int num = tindex0 * 3;
			int num2 = 0;
			int num3 = 0;
			int num4;
			int num6;
			while (true)
			{
				num4 = triangleList[num];
				int num5 = 0;
				while (true)
				{
					num6 = triangleList[tindex1 * 3 + num5];
					if (num5 + 1 == 3)
					{
						break;
					}
					int num7 = num5 + 1;
					num3 = ((num4 == num6) ? (num3 + 1) : num3);
					num5 = num7;
				}
				if (num2 + 1 == 3)
				{
					break;
				}
				int num8 = num + 1;
				int num9 = num2 + 1;
				num3 = ((num4 == num6) ? (num3 + 1) : num3);
				num2 = num9;
				num = num8;
			}
			return ((num4 == num6) ? (num3 + 1) : num3) > 1;
		}

		public static global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<int>> GetTriangleEdgePair(global::System.Collections.Generic.List<int> triangleList)
		{
			global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<int>> dictionary = new global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<int>>();
			if (triangleList != null)
			{
				int count = triangleList.Count;
				if (count < 3)
				{
					return dictionary;
				}
				int num = 2;
				int num2 = 0;
				while (true)
				{
					int v = triangleList[num + -2];
					int num3 = triangleList[num + -1];
					int v2 = triangleList[num];
					AddTriangleEdge(v, num3, num2, dictionary);
					AddTriangleEdge(v, v2, num2, dictionary);
					AddTriangleEdge(num3, v2, num2, dictionary);
					if ((int)((ulong)((long)(uint)count * 2863311531L) >> 33) == num2 + 1)
					{
						break;
					}
					num += 3;
					num2++;
				}
				return dictionary;
			}
			return dictionary;
		}

		private static void AddTriangleEdge(int v0, int v1, int tindex, global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<int>> triangleEdgeDict)
		{
			int num = v1 & 0xFFFF;
			int num2 = v0 & 0xFFFF;
			uint num3 = (uint)(num | (num2 << 16));
			uint num4 = (uint)(num2 | (num << 16));
			global::System.Collections.Generic.List<int> list;
			if (triangleEdgeDict.ContainsKey((v0 <= v1) ? num3 : num4))
			{
				list = triangleEdgeDict[(v0 <= v1) ? num3 : num4];
			}
			else
			{
				list = new global::System.Collections.Generic.List<int>();
				triangleEdgeDict.Add((v0 <= v1) ? num3 : num4, list);
			}
			list.Add(tindex);
		}

		public static global::System.Collections.Generic.List<ulong> GetTrianglePackList(global::System.Collections.Generic.List<int> triangleList)
		{
			global::System.Collections.Generic.List<ulong> list = new global::System.Collections.Generic.List<ulong>();
			if (triangleList != null)
			{
				int count = triangleList.Count;
				if (count < 1)
				{
					return list;
				}
				if (count < 3)
				{
					return list;
				}
				int num = 2;
				int num2 = (int)((ulong)((long)(uint)count * 2863311531L) >> 33);
				while (true)
				{
					list.Add(DataUtility.PackTriple(triangleList[num + -2], triangleList[num + -1], triangleList[num]));
					if (num2 == 1)
					{
						break;
					}
					num += 3;
					num2 += -1;
				}
				return list;
			}
			return list;
		}

		public static float ClosestPtBoneLine(global::UnityEngine.Vector3 pos, global::UnityEngine.Transform bone, float lineWidth, out global::UnityEngine.Vector3 d)
		{
			d = bone.position;
			float num;
			if (bone.childCount != 0)
			{
				if (bone.childCount >= 1)
				{
					float y = pos.y;
					float z = pos.z;
					num = 10000f;
					float z2 = z;
					float y2 = y;
					int num2 = 0;
					while (true)
					{
						global::UnityEngine.Transform child = bone.GetChild(num2);
						global::UnityEngine.Vector3 position = bone.position;
						global::UnityEngine.Vector3 position2 = child.position;
						global::Unity.Mathematics.float3 float5 = new global::UnityEngine.Vector3
						{
							x = pos.x,
							y = y2,
							z = z2
						};
						global::Unity.Mathematics.float3 float6 = position;
						global::Unity.Mathematics.float3 float7 = position2;
						global::UnityEngine.Vector3 vector = new global::Unity.Mathematics.float3
						{
							x = float6.x + (float7.x - float6.x) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) : 0f),
							y = float6.y + (float7.y - float6.y) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) : 0f),
							z = float6.z + (float7.z - float6.z) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) : 0f)
						};
						float num3 = (float)global::System.Math.Sqrt((pos.z - vector.z) * (pos.z - vector.z) + ((pos.x - vector.x) * (pos.x - vector.x) + (pos.y - vector.y) * (pos.y - vector.y))) - lineWidth;
						float num4 = 0f;
						float num5 = num3;
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
						uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
						if (((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5)))))) < num)
						{
							d = new global::Unity.Mathematics.float3
							{
								x = float6.x + (float7.x - float6.x) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) : 0f),
								y = float6.y + (float7.y - float6.y) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) : 0f),
								z = float6.z + (float7.z - float6.z) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) & 0x7FFFFFFF) <= 2139095040u && !(((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y))) > 1f)) ? (((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)))) : 1f) : 0f)
							};
							float num8 = (float)global::System.Math.Sqrt((pos.z - vector.z) * (pos.z - vector.z) + ((pos.x - vector.x) * (pos.x - vector.x) + (pos.y - vector.y) * (pos.y - vector.y))) - lineWidth;
							float num9 = 0f;
							float num10 = num8;
							uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
							uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
							num = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10))))));
						}
						if (num2 + 1 >= bone.childCount)
						{
							break;
						}
						int num13 = num2 + 1;
						float y3 = pos.y;
						z2 = pos.z;
						y2 = y3;
						num2 = num13;
					}
				}
				else
				{
					num = 10000f;
				}
			}
			else
			{
				global::UnityEngine.Vector3 position3 = bone.position;
				float num14 = (float)global::System.Math.Sqrt((pos.z - position3.z) * (pos.z - position3.z) + ((pos.x - position3.x) * (pos.x - position3.x) + (pos.y - position3.y) * (pos.y - position3.y))) - lineWidth;
				float num15 = 0f;
				float num16 = num14;
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				num = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 & num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : ((!(num16 > num15)) ? num15 : num16))))));
			}
			return num;
		}

		public static global::System.Collections.Generic.List<global::UnityEngine.Transform> GetUseBoneTransformList(global::UnityEngine.Transform[] bones, global::UnityEngine.Mesh mesh)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			if ((bool)mesh)
			{
				global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
				global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
				global::UnityEngine.BoneWeight[] boneWeights = mesh.boneWeights;
				int num = boneWeights.Length;
				global::System.Collections.Generic.HashSet<int>.Enumerator enumerator;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.BoneWeight boneWeight = boneWeights[(nint)num2];
						if (boneWeight.weight0 > 0f)
						{
							bool flag = hashSet.Add(boneWeight.boneIndex0);
						}
						if (boneWeight.weight1 > 0f)
						{
							bool flag2 = hashSet.Add(boneWeight.boneIndex1);
						}
						if (boneWeight.weight2 > 0f)
						{
							bool flag3 = hashSet.Add(boneWeight.boneIndex2);
						}
						if (boneWeight.weight3 > 0f)
						{
							bool flag4 = hashSet.Add(boneWeight.boneIndex3);
						}
						int num4 = boneWeights.Length;
						if (num2 + 1L >= num4)
						{
							break;
						}
						num2++;
						num3 = (uint)num4;
					}
					enumerator = hashSet.GetEnumerator();
				}
				else
				{
					enumerator = hashSet.GetEnumerator();
				}
				try
				{
					while (enumerator.MoveNext())
					{
						int current = enumerator.Current;
						if ((uint)current >= (uint)bones.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						list.Add(bones[current]);
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return list;
		}

		public static void CalcTetraMesh(global::System.Collections.Generic.List<global::UnityEngine.Vector3> posList, out int tetraCount, out global::System.Collections.Generic.List<int> tetraIndexList, out global::System.Collections.Generic.List<float> tetraSizeList)
		{
			tetraCount = 0;
			tetraIndexList = new global::System.Collections.Generic.List<int>();
			tetraSizeList = new global::System.Collections.Generic.List<float>();
			global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> list = new global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex>();
			if (posList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					list.Add(new TetraVertex(posList[num], num));
					if (num + 1 >= posList.Count)
					{
						break;
					}
					num++;
				}
			}
			global::UnityEngine.Vector3 vector = posList[0];
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			global::System.Collections.Generic.List<global::UnityEngine.Vector3>.Enumerator enumerator = posList.GetEnumerator();
			float x2 = vector.x;
			float y2 = vector.y;
			float num2 = x * 0.01f * 0.5f;
			float num3 = y * 0.01f * 0.5f;
			float num4 = z * 0.01f * 0.5f;
			float num5 = vector.z;
			float num6 = num4;
			float num7 = num3;
			float num8 = num2;
			float num9 = y2;
			float num10 = x2;
			try
			{
				while (enumerator.MoveNext())
				{
					global::UnityEngine.Vector3 current = enumerator.Current;
					float num11 = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num10 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num10 - num8) ^ global::System.BitConverter.SingleToInt32Bits(current.x)) & ~((current.x > num10 - num8) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(current.x) ^ ((global::System.BitConverter.SingleToInt32Bits(current.x) ^ global::System.BitConverter.SingleToInt32Bits(num8 + num10)) & ((num8 + num10 > current.x) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num10 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num10 - num8) ^ global::System.BitConverter.SingleToInt32Bits(current.x)) & ~((current.x > num10 - num8) ? (-1) : 0)))) * 0.5f;
					float num12 = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num7) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num7) ^ global::System.BitConverter.SingleToInt32Bits(current.y)) & ~((current.y > num9 - num7) ? (-1) : 0))) + (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(current.y) ^ ((global::System.BitConverter.SingleToInt32Bits(current.y) ^ global::System.BitConverter.SingleToInt32Bits(num7 + num9)) & ((num7 + num9 > current.y) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num7) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num7) ^ global::System.BitConverter.SingleToInt32Bits(current.y)) & ~((current.y > num9 - num7) ? (-1) : 0)))) * 0.5f;
					float num13 = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(current.x) ^ ((global::System.BitConverter.SingleToInt32Bits(current.x) ^ global::System.BitConverter.SingleToInt32Bits(num8 + num10)) & ((num8 + num10 > current.x) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num10 - num8) ^ ((global::System.BitConverter.SingleToInt32Bits(num10 - num8) ^ global::System.BitConverter.SingleToInt32Bits(current.x)) & ~((current.x > num10 - num8) ? (-1) : 0)))) * 0.5f;
					float num14 = (global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(current.y) ^ ((global::System.BitConverter.SingleToInt32Bits(current.y) ^ global::System.BitConverter.SingleToInt32Bits(num7 + num9)) & ((num7 + num9 > current.y) ? (-1) : 0))) - global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(num9 - num7) ^ ((global::System.BitConverter.SingleToInt32Bits(num9 - num7) ^ global::System.BitConverter.SingleToInt32Bits(current.y)) & ~((current.y > num9 - num7) ? (-1) : 0)))) * 0.5f;
					float num15 = (((!(num6 + num5 > current.z)) ? current.z : (num6 + num5)) - ((!(num5 - num6 < current.z)) ? current.z : (num5 - num6))) * 0.5f;
					num5 = ((!(num5 - num6 < current.z)) ? current.z : (num5 - num6)) + (((!(num6 + num5 > current.z)) ? current.z : (num6 + num5)) - ((!(num5 - num6 < current.z)) ? current.z : (num5 - num6))) * 0.5f;
					num6 = num15;
					num7 = num14;
					num8 = num13;
					num9 = num12;
					num10 = num11;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			TetraVertex tetraVertex = new TetraVertex();
			TetraVertex tetraVertex2 = new TetraVertex();
			TetraVertex tetraVertex3 = new TetraVertex();
			TetraVertex tetraVertex4 = new TetraVertex();
			tetraVertex.pos = new global::UnityEngine.Vector3
			{
				x = num10 + 0f,
				y = num9 - ((!(((!(num8 > num7)) ? num7 : num8) > num6)) ? num6 : ((!(num8 > num7)) ? num7 : num8)) * 100f,
				z = num5 + 0f
			};
			tetraVertex2.pos = new global::UnityEngine.Vector3
			{
				x = num10 - ((!(((!(num8 > num7)) ? num7 : num8) > num6)) ? num6 : ((!(num8 > num7)) ? num7 : num8)) * 100f,
				y = num9 + ((!(((!(num8 > num7)) ? num7 : num8) > num6)) ? num6 : ((!(num8 > num7)) ? num7 : num8)) * 100f,
				z = num5 + ((!(((!(num8 > num7)) ? num7 : num8) > num6)) ? num6 : ((!(num8 > num7)) ? num7 : num8)) * 100f
			};
			tetraVertex3.pos = new global::UnityEngine.Vector3
			{
				x = num10 + ((!(((!(num8 > num7)) ? num7 : num8) > num6)) ? num6 : ((!(num8 > num7)) ? num7 : num8)) * 100f,
				y = num9 + ((!(((!(num8 > num7)) ? num7 : num8) > num6)) ? num6 : ((!(num8 > num7)) ? num7 : num8)) * 100f,
				z = num5 + ((!(((!(num8 > num7)) ? num7 : num8) > num6)) ? num6 : ((!(num8 > num7)) ? num7 : num8)) * 100f
			};
			tetraVertex4.pos = new global::UnityEngine.Vector3
			{
				x = num10 + 0f,
				y = num9 + ((!(((!(num8 > num7)) ? num7 : num8) > num6)) ? num6 : ((!(num8 > num7)) ? num7 : num8)) * 100f,
				z = num5 - ((!(((!(num8 > num7)) ? num7 : num8) > num6)) ? num6 : ((!(num8 > num7)) ? num7 : num8)) * 100f
			};
			int num16 = (tetraVertex.index = list.Count);
			tetraVertex2.index = num16 + 1;
			tetraVertex3.index = num16 + 2;
			tetraVertex4.index = num16 + 3;
			list.Add(tetraVertex);
			list.Add(tetraVertex2);
			list.Add(tetraVertex3);
			list.Add(tetraVertex4);
			global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.Tetra> list2 = new global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.Tetra>();
			Tetra tetra = new Tetra(tetraVertex, tetraVertex2, tetraVertex3, tetraVertex4);
			tetra.CalcCircumcircle();
			list2.Add(tetra);
			global::System.Collections.Generic.Dictionary<ulong, global::MagicaCloth.MeshUtility.Tetra> dictionary = new global::System.Collections.Generic.Dictionary<ulong, global::MagicaCloth.MeshUtility.Tetra>();
			dictionary.Add(tetra.GetTetraHash(), tetra);
			if (list.Count + -4 >= 1)
			{
				int num17 = 0;
				while (true)
				{
					TetraVertex tetraVertex5 = list[num17];
					global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.Tetra> list3 = new global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.Tetra>();
					if (list2.Count >= 1)
					{
						int num18 = 0;
						while (true)
						{
							Tetra tetra2 = list2[num18];
							if (!tetra2.ContainsPoint(tetraVertex5) && tetra2.IntersectCircumcircle(tetraVertex5.pos))
							{
								Tetra item = new Tetra(tetra2.vertexList[0], tetra2.vertexList[1], tetra2.vertexList[2], tetraVertex5);
								Tetra item2 = new Tetra(tetra2.vertexList[0], tetra2.vertexList[2], tetra2.vertexList[3], tetraVertex5);
								Tetra item3 = new Tetra(tetra2.vertexList[0], tetra2.vertexList[3], tetra2.vertexList[1], tetraVertex5);
								Tetra item4 = new Tetra(tetra2.vertexList[1], tetra2.vertexList[2], tetra2.vertexList[3], tetraVertex5);
								list3.Add(item);
								list3.Add(item2);
								list3.Add(item3);
								list3.Add(item4);
								bool flag = dictionary.Remove(tetra2.GetTetraHash());
								list2.RemoveAt(num18);
								if (num18 >= list2.Count)
								{
									break;
								}
							}
							else
							{
								if (num18 + 1 >= list2.Count)
								{
									break;
								}
								num18++;
							}
						}
					}
					foreach (Tetra item6 in list3)
					{
						ulong tetraHash = item6.GetTetraHash();
						if (dictionary.ContainsKey(tetraHash))
						{
							Tetra item5 = dictionary[tetraHash];
							bool flag2 = dictionary.Remove(tetraHash);
							bool flag3 = list2.Remove(item5);
						}
						else
						{
							item6.CalcCircumcircle();
							dictionary.Add(tetraHash, item6);
							list2.Add(item6);
						}
					}
					if (num17 + 1 >= list.Count + -4)
					{
						break;
					}
					num17++;
				}
			}
			if (list2.Count >= 1)
			{
				int num19 = 0;
				int count;
				do
				{
					Tetra tetra3 = list2[num19];
					if (tetra3.ContainsPoint(tetraVertex, tetraVertex2, tetraVertex3, tetraVertex4))
					{
						bool flag4 = dictionary.Remove(tetra3.GetTetraHash());
						list2.RemoveAt(num19);
						count = list2.Count;
					}
					else
					{
						count = list2.Count;
						num19++;
					}
				}
				while (num19 < count);
			}
			bool flag5 = list.Remove(tetraVertex);
			bool flag6 = list.Remove(tetraVertex2);
			bool flag7 = list.Remove(tetraVertex3);
			bool flag8 = list.Remove(tetraVertex4);
			int count2 = list2.Count;
			if (count2 >= 1)
			{
				int num20 = 0;
				do
				{
					if (!list2[num20].Verification())
					{
						list2.RemoveAt(num20);
						count2 = list2.Count;
					}
					else
					{
						count2 = list2.Count;
						num20++;
					}
				}
				while (num20 < count2);
			}
			tetraCount = count2;
			foreach (Tetra item7 in list2)
			{
				int num21 = 0;
				while (true)
				{
					global::System.Collections.Generic.List<global::MagicaCloth.MeshUtility.TetraVertex> vertexList = item7.vertexList;
					tetraIndexList.Add(vertexList[num21].index);
					if (num21 + 1 == 4)
					{
						break;
					}
					num21++;
				}
				tetraSizeList.Add(item7.tetraSize);
			}
		}

		public static global::UnityEngine.Transform GetReplaceBone<T>(global::UnityEngine.Transform now, global::System.Collections.Generic.Dictionary<T, global::UnityEngine.Transform> boneReplaceDict) where T : class
		{
			object obj;
			if (typeof(T) == typeof(string))
			{
				string name = now.name;
				if (boneReplaceDict == null)
				{
					throw new global::System.NullReferenceException();
				}
				T val2;
				if (name is T val)
				{
					val2 = val;
					if (val2 == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val2 = null;
				}
				if (boneReplaceDict.ContainsKey(val2))
				{
					obj = now.name;
					goto IL_0195;
				}
			}
			else
			{
				if (boneReplaceDict == null)
				{
					throw new global::System.NullReferenceException();
				}
				T val4;
				if (now is T val3)
				{
					val4 = val3;
					if (val4 == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val4 = null;
				}
				if (boneReplaceDict.ContainsKey(val4))
				{
					obj = now;
					goto IL_0195;
				}
			}
			return now;
			IL_0195:
			T val6;
			if (obj is T val5)
			{
				val6 = val5;
				if (val6 == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val6 = null;
			}
			return boneReplaceDict[val6];
		}
	}
}
