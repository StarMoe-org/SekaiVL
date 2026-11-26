using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaReductionMesh
{
	public class Utility
	{
		public static uint PackPair(int v0, int v1)
		{
			return (uint)((v0 <= v1) ? ((v1 & 0xFFFF) | ((v0 & 0xFFFF) << 16)) : ((v0 & 0xFFFF) | ((v1 & 0xFFFF) << 16)));
		}

		public static void UnpackPair(uint pack, out int v0, out int v1)
		{
			v0 = (int)(pack >> 16);
			v1 = (int)(pack & 0xFFFF);
		}

		public static ulong PackTriple(int v0, int v1, int v2)
		{
			global::System.Collections.Generic.List<ulong> list = new global::System.Collections.Generic.List<ulong>();
			list.Add((ulong)v0);
			int count = list.Count;
			list.Add((ulong)v1);
			int count2 = list.Count;
			list.Add((ulong)v2);
			list.Sort();
			ulong num = list[0];
			return ((list[1] & 0xFFFFFFFFFFFFL) << 16) | ((num & 0xFFFFFFFFL) << 32) | list[2];
		}

		public static void UnpackTriple(ulong pack, out int v0, out int v1, out int v2)
		{
			v0 = (int)((pack >> 32) & 0xFFFFL);
			v1 = (int)((pack >> 16) & 0xFFFFL);
			v2 = (int)(pack & 0xFFFFL);
		}

		public static ulong PackQuater(int v0, int v1, int v2, int v3)
		{
			global::System.Collections.Generic.List<ulong> list = new global::System.Collections.Generic.List<ulong>();
			list.Add((ulong)v0);
			int count = list.Count;
			list.Add((ulong)v1);
			int count2 = list.Count;
			list.Add((ulong)v2);
			int count3 = list.Count;
			list.Add((ulong)v3);
			list.Sort();
			ulong num = list[0];
			return ((list[1] & 0xFFFFFFFFL) << 32) | ((num & 0xFFFFL) << 48) | ((list[2] & 0xFFFFFFFFFFFFL) << 16) | list[3];
		}

		public static void UnpackQuater(ulong pack, out int v0, out int v1, out int v2, out int v3)
		{
			v0 = (int)(pack >> 48);
			v1 = (int)((pack >> 32) & 0xFFFFL);
			v2 = (int)((pack >> 16) & 0xFFFFL);
			v3 = (int)(pack & 0xFFFFL);
		}

		public static uint Pack16(int hi, int low)
		{
			return (uint)((low & 0xFFFF) | ((hi & 0xFFFF) << 16));
		}

		public static int Unpack16Hi(uint pack)
		{
			return (int)(pack >> 16);
		}

		public static int Unpack16Low(uint pack)
		{
			return (int)(pack & 0xFFFF);
		}

		public static ulong Pack32(int hi, int low)
		{
			return (uint)low | ((ulong)(uint)hi << 32);
		}

		public static int Unpack32Hi(ulong pack)
		{
			return (int)(pack >> 32);
		}

		public static int Unpack32Low(ulong pack)
		{
			return (int)(pack & 0xFFFFFFFFL);
		}

		public static void CalcFinalDataWorldPositionNormalTangent(FinalData final, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector4> wtanList)
		{
			wposList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wnorList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wtanList = new global::System.Collections.Generic.List<global::UnityEngine.Vector4>();
			if (final.VertexCount == 0 || final.BoneCount == 0)
			{
				return;
			}
			int vertexCount = final.VertexCount;
			float[] array = new float[4];
			int[] array2 = new int[4];
			if (vertexCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::UnityEngine.BoneWeight> boneWeights = final.boneWeights;
				float num2 = global::UnityEngine.Vector3.zero.x;
				float num3 = global::UnityEngine.Vector3.zero.y;
				float num4 = global::UnityEngine.Vector3.zero.z;
				array[0] = boneWeights[num].weight0;
				array[1] = final.boneWeights[num].weight1;
				array[2] = final.boneWeights[num].weight2;
				array[3] = final.boneWeights[num].weight3;
				array2[0] = final.boneWeights[num].boneIndex0;
				array2[1] = final.boneWeights[num].boneIndex1;
				array2[2] = final.boneWeights[num].boneIndex2;
				array2[3] = final.boneWeights[num].boneIndex3;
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
						global::System.Collections.Generic.List<global::UnityEngine.Transform> bones = final.bones;
						if (bones == null)
						{
							throw new global::System.NullReferenceException();
						}
						int index = array2[(nint)num5];
						global::UnityEngine.Transform transform = bones[index];
						global::UnityEngine.Vector3 vector = transform.TransformPoint(final.bindPoses[index].MultiplyPoint3x4(final.vertices[num]));
						global::UnityEngine.Vector3 vector2 = transform.TransformVector(final.bindPoses[index].MultiplyVector(final.normals[num]));
						float num15;
						float num16;
						float num17;
						if ((float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)) > 1E-05f)
						{
							float num13 = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
							float num14 = vector2.y / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
							num15 = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
							num16 = num14;
							num17 = num13;
						}
						else
						{
							num17 = global::UnityEngine.Vector3.zero.x;
							num16 = global::UnityEngine.Vector3.zero.y;
							num15 = global::UnityEngine.Vector3.zero.z;
						}
						global::UnityEngine.Matrix4x4 matrix4x = final.bindPoses[index];
						global::UnityEngine.Vector4 vector3 = final.tangents[num];
						global::UnityEngine.Vector3 vector4 = transform.TransformVector(matrix4x.MultiplyVector(new global::UnityEngine.Vector3
						{
							x = vector3.x,
							y = vector3.y,
							z = vector3.z
						}));
						float num20;
						float num21;
						float num22;
						if ((float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y)) > 1E-05f)
						{
							float num18 = vector4.x / (float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y));
							float num19 = vector4.y / (float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y));
							num20 = vector4.z / (float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y));
							num21 = num19;
							num22 = num18;
						}
						else
						{
							num22 = global::UnityEngine.Vector3.zero.x;
							num21 = global::UnityEngine.Vector3.zero.y;
							num20 = global::UnityEngine.Vector3.zero.z;
						}
						float num23 = num2 + num12 * vector.x;
						float num24 = num3 + num12 * vector.y;
						float num25 = num4 + num12 * vector.z;
						float num26 = num6 + num12 * num17;
						float num27 = num7 + num12 * num16;
						float num28 = num8 + num12 * num15;
						float num29 = num9 + num12 * num22;
						float num30 = num10 + num12 * num21;
						num11 += num12 * num20;
						num10 = num30;
						num9 = num29;
						num8 = num28;
						num7 = num27;
						num6 = num26;
						num4 = num25;
						num3 = num24;
						num2 = num23;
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
				wnorList.Add(new global::UnityEngine.Vector3
				{
					x = num6,
					y = num7,
					z = num8
				});
				global::System.Collections.Generic.List<global::UnityEngine.Vector4> tangents = final.tangents;
				global::System.Collections.Generic.List<global::UnityEngine.Vector4> list = wtanList;
				global::UnityEngine.Vector4 vector5 = tangents[num];
				list.Add(new global::UnityEngine.Vector4
				{
					x = num9,
					y = num10,
					z = num11,
					w = vector5.w
				});
				if (num + 1 == vertexCount)
				{
					break;
				}
				num++;
			}
		}

		public static void CalcFinalDataChildWorldPositionNormalTangent(FinalData final, int meshIndex, global::System.Collections.Generic.List<global::UnityEngine.Vector3> sposList, global::System.Collections.Generic.List<global::UnityEngine.Vector3> snorList, global::System.Collections.Generic.List<global::UnityEngine.Vector4> stanList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector4> wtanList)
		{
			wposList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wnorList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wtanList = new global::System.Collections.Generic.List<global::UnityEngine.Vector4>();
			global::System.Collections.Generic.List<global::UnityEngine.Quaternion> list = new global::System.Collections.Generic.List<global::UnityEngine.Quaternion>();
			if (sposList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					global::UnityEngine.Vector3 forward = snorList[num];
					global::UnityEngine.Vector4 vector = stanList[num];
					list.Add(global::UnityEngine.Quaternion.LookRotation(forward, new global::UnityEngine.Vector3
					{
						x = vector.x,
						y = vector.y,
						z = vector.z
					}));
					if (num + 1 >= sposList.Count)
					{
						break;
					}
					num++;
				}
			}
			FinalData.MeshInfo meshInfo = final.meshList[meshIndex];
			float[] array = new float[4];
			int[] array2 = new int[4];
			if (meshInfo.VertexCount < 1)
			{
				return;
			}
			int num2 = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::UnityEngine.BoneWeight> boneWeights = meshInfo.boneWeights;
				float num3 = global::UnityEngine.Vector3.zero.x;
				float num4 = global::UnityEngine.Vector3.zero.y;
				float num5 = global::UnityEngine.Vector3.zero.z;
				array[0] = boneWeights[num2].weight0;
				array[1] = meshInfo.boneWeights[num2].weight1;
				array[2] = meshInfo.boneWeights[num2].weight2;
				array[3] = meshInfo.boneWeights[num2].weight3;
				array2[0] = meshInfo.boneWeights[num2].boneIndex0;
				array2[1] = meshInfo.boneWeights[num2].boneIndex1;
				array2[2] = meshInfo.boneWeights[num2].boneIndex2;
				array2[3] = meshInfo.boneWeights[num2].boneIndex3;
				long num6 = 0L;
				float num7 = num3;
				float num8 = num4;
				float num9 = num5;
				float num10 = num3;
				float num11 = num4;
				float num12 = num5;
				while (true)
				{
					float num13 = array[(nint)num6];
					if (num13 > 0f)
					{
						if ((uint)num6 >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						int index = array2[(nint)num6];
						global::UnityEngine.Quaternion quaternion = list[index];
						global::UnityEngine.Vector3 vector2 = quaternion * final.vertexBindPoses[index].MultiplyPoint3x4(meshInfo.vertices[num2]);
						global::UnityEngine.Vector3 vector3 = sposList[index];
						global::UnityEngine.Vector3 vector4 = quaternion * final.vertexBindPoses[index].MultiplyVector(meshInfo.normals[num2]);
						float num16;
						float num17;
						float num18;
						if ((float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y)) > 1E-05f)
						{
							float num14 = vector4.x / (float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y));
							float num15 = vector4.y / (float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y));
							num16 = vector4.z / (float)global::System.Math.Sqrt(vector4.z * vector4.z + (vector4.x * vector4.x + vector4.y * vector4.y));
							num17 = num15;
							num18 = num14;
						}
						else
						{
							num18 = global::UnityEngine.Vector3.zero.x;
							num17 = global::UnityEngine.Vector3.zero.y;
							num16 = global::UnityEngine.Vector3.zero.z;
						}
						global::UnityEngine.Matrix4x4 matrix4x = final.vertexBindPoses[index];
						global::UnityEngine.Vector4 vector5 = meshInfo.tangents[num2];
						global::UnityEngine.Vector3 vector6 = quaternion * matrix4x.MultiplyVector(new global::UnityEngine.Vector3
						{
							x = vector5.x,
							y = vector5.y,
							z = vector5.z
						});
						float num21;
						float num22;
						float num23;
						if ((float)global::System.Math.Sqrt(vector6.z * vector6.z + (vector6.x * vector6.x + vector6.y * vector6.y)) > 1E-05f)
						{
							float num19 = vector6.x / (float)global::System.Math.Sqrt(vector6.z * vector6.z + (vector6.x * vector6.x + vector6.y * vector6.y));
							float num20 = vector6.y / (float)global::System.Math.Sqrt(vector6.z * vector6.z + (vector6.x * vector6.x + vector6.y * vector6.y));
							num21 = vector6.z / (float)global::System.Math.Sqrt(vector6.z * vector6.z + (vector6.x * vector6.x + vector6.y * vector6.y));
							num22 = num20;
							num23 = num19;
						}
						else
						{
							num23 = global::UnityEngine.Vector3.zero.x;
							num22 = global::UnityEngine.Vector3.zero.y;
							num21 = global::UnityEngine.Vector3.zero.z;
						}
						float num24 = num3 + num13 * (vector2.x + vector3.x);
						float num25 = num4 + num13 * (vector2.y + vector3.y);
						float num26 = num5 + num13 * (vector2.z + vector3.z);
						float num27 = num7 + num13 * num18;
						float num28 = num8 + num13 * num17;
						float num29 = num9 + num13 * num16;
						float num30 = num10 + num13 * num23;
						float num31 = num11 + num13 * num22;
						num12 += num13 * num21;
						num11 = num31;
						num10 = num30;
						num9 = num29;
						num8 = num28;
						num7 = num27;
						num5 = num26;
						num4 = num25;
						num3 = num24;
					}
					if (num6 + 1L == 4L)
					{
						break;
					}
					num6++;
				}
				wposList.Add(new global::UnityEngine.Vector3
				{
					x = num3,
					y = num4,
					z = num5
				});
				wnorList.Add(new global::UnityEngine.Vector3
				{
					x = num7,
					y = num8,
					z = num9
				});
				wtanList.Add(new global::UnityEngine.Vector4
				{
					x = num10,
					y = num11,
					z = num12,
					w = -1f
				});
				if (num2 + 1 >= meshInfo.VertexCount)
				{
					break;
				}
				num2++;
			}
		}

		public static void CalcLocalPositionNormalTangent(global::UnityEngine.Transform root, global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, global::System.Collections.Generic.List<global::UnityEngine.Vector4> wtanList)
		{
			if (wposList.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					wposList[num] = root.InverseTransformPoint(wposList[num]);
					if (num + 1 >= wposList.Count)
					{
						break;
					}
					num++;
				}
			}
			if (wnorList.Count >= 1)
			{
				int num2 = 0;
				while (true)
				{
					wnorList[num2] = root.InverseTransformDirection(wnorList[num2]);
					if (num2 + 1 >= wnorList.Count)
					{
						break;
					}
					num2++;
				}
			}
			if (wtanList.Count < 1)
			{
				return;
			}
			int num3 = 0;
			while (true)
			{
				global::UnityEngine.Vector4 vector = wtanList[num3];
				global::UnityEngine.Vector4 vector2 = wtanList[num3];
				global::UnityEngine.Vector3 vector3 = root.InverseTransformDirection(new global::UnityEngine.Vector3
				{
					x = vector.x,
					y = vector.y,
					z = vector.z
				});
				wtanList[num3] = new global::UnityEngine.Vector4
				{
					x = vector3.x,
					y = vector3.y,
					z = vector3.z,
					w = vector2.w
				};
				if (num3 + 1 >= wtanList.Count)
				{
					break;
				}
				num3++;
			}
		}
	}
}
