using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaReductionMesh
{
	public class DebugData : ReductionMeshAccess
	{
		public void DispMeshInfo(string header = "")
		{
			global::UnityEngine.Debug.Log(header + ((!string.IsNullOrEmpty(header)) ? "\n" : "") + " Mesh:" + MeshData.MeshCount + " VertexCnt:" + MeshData.VertexCount + " TriangleCnt:" + MeshData.TriangleCount + " LineCnt:" + MeshData.LineCount + " TetraCnt:" + MeshData.TetraCount);
		}

		public static void DebugDrawShared(FinalData final, bool drawTriangle = true, bool drawLine = true, bool drawTetra = true, bool drawVertexNormal = true, bool drawVertexTangent = true, bool drawNumber = false, int maxPolygonCount = int.MaxValue, int layer = -1, int tetraIndex = -1, float tetraSize = 1f, global::System.Collections.Generic.List<int> drawNumberList = null, float axisSize = 0.01f)
		{
			if (final == null)
			{
				return;
			}
			Utility.CalcFinalDataWorldPositionNormalTangent(final, out var wposList, out var wnorList, out var wtanList);
			if (drawTriangle)
			{
				int triangleCount = final.TriangleCount;
				if (triangleCount >= 1 && maxPolygonCount >= 1)
				{
					int num = (((uint)(triangleCount + -1) >= (uint)(maxPolygonCount + -1)) ? maxPolygonCount : triangleCount);
					int num2 = 2;
					while (true)
					{
						int num3 = final.triangles[num2 + -2];
						int num4 = final.triangles[num2 + -1];
						int num5 = final.triangles[num2];
						if (drawNumberList == null || drawNumberList.Count < 1 || drawNumberList.Contains(num3) || drawNumberList.Contains(num4) || drawNumberList.Contains(num5))
						{
							global::UnityEngine.Vector3 vector = wposList[num3];
							global::UnityEngine.Vector3 vector2 = wposList[num4];
							global::UnityEngine.Vector3 to = wposList[num5];
							global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
							{
								r = 1f,
								b = 1f,
								a = 1f
							};
							global::UnityEngine.Gizmos.DrawLine(vector, vector2);
							global::UnityEngine.Gizmos.DrawLine(vector2, to);
							global::UnityEngine.Gizmos.DrawLine(vector, to);
						}
						if (num == 1)
						{
							break;
						}
						num2 += 3;
						num += -1;
					}
				}
			}
			if (drawLine)
			{
				global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
				{
					g = 1f,
					b = 1f,
					a = 1f
				};
				int num6 = final.LineCount;
				if (num6 >= 1)
				{
					int num7 = 1;
					while (true)
					{
						int index = final.lines[num7 + -1];
						int index2 = final.lines[num7];
						global::UnityEngine.Gizmos.DrawLine(wposList[index], wposList[index2]);
						if (num6 == 1)
						{
							break;
						}
						num7 += 2;
						num6 += -1;
					}
				}
			}
			if (drawTetra)
			{
				global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
				{
					g = 1f,
					a = 1f
				};
				int tetraCount = final.TetraCount;
				if (tetraCount >= 1)
				{
					int num8 = 0;
					while (true)
					{
						DrawTetra(final, num8, wposList, tetraSize);
						if (tetraCount == num8 + 1)
						{
							break;
						}
						num8++;
					}
				}
			}
			if ((uint)tetraIndex >> 31 << 31 == 0 && final.TetraCount > tetraIndex)
			{
				global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
				{
					r = 1f,
					a = 1f
				};
				DrawTetra(final, tetraIndex, wposList, tetraSize);
			}
			if (drawVertexNormal)
			{
				global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
				{
					b = 1f,
					a = 1f
				};
				if (drawNumberList != null && drawNumberList.Count >= 1)
				{
					foreach (int drawNumber2 in drawNumberList)
					{
						global::UnityEngine.Vector3 vector3 = wposList[drawNumber2];
						global::UnityEngine.Vector3 vector4 = wnorList[drawNumber2];
						global::UnityEngine.Gizmos.DrawLine(vector3, new global::UnityEngine.Vector3
						{
							x = vector3.x + vector4.x * axisSize,
							y = vector3.y + vector4.y * axisSize,
							z = vector3.z + vector4.z * axisSize
						});
					}
				}
				else if (final.VertexCount >= 1)
				{
					int num9 = 0;
					while (true)
					{
						global::UnityEngine.Vector3 vector5 = wposList[num9];
						global::UnityEngine.Vector3 vector6 = wnorList[num9];
						global::UnityEngine.Gizmos.DrawLine(vector5, new global::UnityEngine.Vector3
						{
							x = vector5.x + vector6.x * axisSize,
							y = vector5.y + vector6.y * axisSize,
							z = vector5.z + vector6.z * axisSize
						});
						if (num9 + 1 >= final.VertexCount)
						{
							break;
						}
						num9++;
					}
				}
			}
			if (!drawVertexTangent)
			{
				return;
			}
			global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
			{
				r = 1f,
				a = 1f
			};
			if (drawNumberList != null && drawNumberList.Count >= 1)
			{
				foreach (int drawNumber3 in drawNumberList)
				{
					global::UnityEngine.Vector3 vector7 = wposList[drawNumber3];
					global::UnityEngine.Vector4 vector8 = wtanList[drawNumber3];
					global::UnityEngine.Gizmos.DrawLine(vector7, new global::UnityEngine.Vector3
					{
						x = vector7.x + vector8.x * axisSize,
						y = vector7.y + vector8.y * axisSize,
						z = vector7.z + vector8.z * axisSize
					});
				}
				return;
			}
			if (final.VertexCount < 1)
			{
				return;
			}
			int num10 = 0;
			while (true)
			{
				global::UnityEngine.Vector3 vector9 = wposList[num10];
				global::UnityEngine.Vector4 vector10 = wtanList[num10];
				global::UnityEngine.Gizmos.DrawLine(vector9, new global::UnityEngine.Vector3
				{
					x = vector9.x + vector10.x * axisSize,
					y = vector9.y + vector10.y * axisSize,
					z = vector9.z + vector10.z * axisSize
				});
				if (num10 + 1 >= final.VertexCount)
				{
					break;
				}
				num10++;
			}
		}

		private static void DrawTetra(FinalData final, int tetraIndex, global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, float tetraSize)
		{
			if (!(final.tetraSizes[tetraIndex] > tetraSize))
			{
				int index = final.tetras[(tetraIndex & 0x3FFFFFFF) << 2];
				int index2 = final.tetras[1 | ((tetraIndex & 0x3FFFFFFF) << 2)];
				int index3 = final.tetras[2 | ((tetraIndex & 0x3FFFFFFF) << 2)];
				int index4 = final.tetras[3 | ((tetraIndex & 0x3FFFFFFF) << 2)];
				global::UnityEngine.Vector3 vector = wposList[index];
				global::UnityEngine.Vector3 vector2 = wposList[index2];
				global::UnityEngine.Vector3 vector3 = wposList[index3];
				global::UnityEngine.Vector3 vector4 = wposList[index4];
				global::UnityEngine.Gizmos.DrawLine(vector, vector2);
				global::UnityEngine.Gizmos.DrawLine(vector, vector3);
				global::UnityEngine.Gizmos.DrawLine(vector, vector4);
				global::UnityEngine.Gizmos.DrawLine(vector2, vector3);
				global::UnityEngine.Gizmos.DrawLine(vector3, vector4);
				global::UnityEngine.Gizmos.DrawLine(vector4, vector2);
			}
		}

		public static void DebugDrawChild(FinalData final, bool drawPosition = false, bool drawNormal = false, bool drawTriangle = false, bool drawNumber = false, int maxVertexCount = int.MaxValue, float positionSize = 0.001f, float axisSize = 0.01f)
		{
			if (final == null || (!drawPosition && !drawNormal && !drawTriangle && !drawNumber))
			{
				return;
			}
			Utility.CalcFinalDataWorldPositionNormalTangent(final, out var wposList, out var wnorList, out var wtanList);
			if (final.MeshCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				Utility.CalcFinalDataChildWorldPositionNormalTangent(final, num, wposList, wnorList, wtanList, out var wposList2, out var wnorList2, out var _);
				if (wposList2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num2 = 0;
				while (num2 < maxVertexCount && num2 < wposList2.Count)
				{
					global::UnityEngine.Vector3 vector = wposList2[num2];
					if (drawPosition)
					{
						global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
						{
							r = 1f,
							a = 1f
						};
						global::UnityEngine.Gizmos.DrawSphere(vector, positionSize);
					}
					if (drawNormal)
					{
						global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
						{
							b = 1f,
							a = 1f
						};
						global::UnityEngine.Vector3 vector2 = wnorList2[num2];
						global::UnityEngine.Gizmos.DrawLine(vector, new global::UnityEngine.Vector3
						{
							x = vector.x + vector2.x * axisSize,
							y = vector.y + vector2.y * axisSize,
							z = vector.z + vector2.z * axisSize
						});
					}
					if (wposList2 != null)
					{
						num2++;
						continue;
					}
					throw new global::System.NullReferenceException();
				}
				if (drawTriangle)
				{
					global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
					{
						r = 1f,
						b = 1f,
						a = 1f
					};
					int[] triangles = final.meshList[num].mesh.triangles;
					int num3 = triangles.Length;
					if (num3 >= 3)
					{
						long num4 = 0L;
						uint num5 = (uint)num3;
						int num6 = 0;
						while (true)
						{
							if ((uint)(num4 * 3L) >= num5)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)(num4 * 3L + 1L) >= num5)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)(num4 * 3L + 2L) >= num5)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (wposList2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							int index = triangles[num6 * 3];
							int index2 = triangles[num6 * 3 + 1];
							int index3 = triangles[num6 * 3 + 2];
							global::UnityEngine.Vector3 vector3 = wposList2[index];
							global::UnityEngine.Vector3 vector4 = wposList2[index2];
							global::UnityEngine.Vector3 vector5 = wposList2[index3];
							global::UnityEngine.Gizmos.DrawLine(vector3, vector4);
							global::UnityEngine.Gizmos.DrawLine(vector4, vector5);
							global::UnityEngine.Gizmos.DrawLine(vector5, vector3);
							int num7 = triangles.Length;
							if (num4 + 1L >= (int)((ulong)(num7 * 1431655766L) >> 32) + (int)((ulong)(num7 * 1431655766L) >> 63))
							{
								break;
							}
							num4++;
							num5 = (uint)num7;
							num6++;
						}
					}
				}
				if (num + 1 >= final.MeshCount)
				{
					break;
				}
				num++;
			}
		}
	}
}
