using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	[global::System.SerializableAttribute]
	public class MeshData : ShareDataObject
	{
		[global::System.SerializableAttribute]
		public struct VertexWeight
		{
			public global::UnityEngine.Vector3 localPos;

			public global::UnityEngine.Vector3 localNor;

			public global::UnityEngine.Vector3 localTan;

			public int parentIndex;

			public float weight;
		}

		[global::System.SerializableAttribute]
		public class ChildData : IDataHash
		{
			public int childDataHash;

			public int vertexCount;

			public uint[] vertexInfoList;

			public VertexWeight[] vertexWeightList;

			public int[] parentIndexList;

			public int VertexCount => vertexCount;

			public int GetDataHash()
			{
				int num = childDataHash;
				return vertexCount.GetDataHash() + num;
			}
		}

		private const int DATA_VERSION = 2;

		public bool isSkinning;

		public int vertexCount;

		public uint[] vertexInfoList;

		public VertexWeight[] vertexWeightList;

		public ulong[] vertexHashList;

		public global::UnityEngine.Vector2[] uvList;

		public int lineCount;

		public int[] lineList;

		public int triangleCount;

		public int[] triangleList;

		public int boneCount;

		public uint[] vertexToTriangleInfoList;

		public int[] vertexToTriangleIndexList;

		public global::System.Collections.Generic.List<global::MagicaCloth.MeshData.ChildData> childDataList = new global::System.Collections.Generic.List<global::MagicaCloth.MeshData.ChildData>();

		public global::UnityEngine.Vector3 baseScale;

		public int VertexCount => vertexCount;

		public int VertexHashCount => vertexHashList?.Length ?? 0;

		public int WeightCount => vertexWeightList?.Length ?? 0;

		public int LineCount => lineCount;

		public int TriangleCount => triangleCount;

		public int BoneCount => boneCount;

		public int ChildCount => childDataList.Count;

		public override int GetDataHash()
		{
			int num = isSkinning.GetDataHash();
			int num2 = vertexCount.GetDataHash() + num + lineCount.GetDataHash() + triangleCount.GetDataHash() + boneCount.GetDataHash() + ChildCount.GetDataHash() + vertexInfoList.GetDataCountHash() + vertexWeightList.GetDataCountHash() + uvList.GetDataCountHash() + lineList.GetDataCountHash() + triangleList.GetDataCountHash() + childDataList.GetDataHash();
			ulong[] array = vertexHashList;
			if (array == null)
			{
				return num2;
			}
			if (array.Length == 0)
			{
				return num2;
			}
			return array.GetDataCountHash() + num2;
		}

		public override int GetVersion()
		{
			return 2;
		}

		public override Define.Error VerifyData()
		{
			if (dataHash != 0)
			{
				return (vertexCount == 0) ? Define.Error.VertexCountZero : Define.Error.None;
			}
			return Define.Error.InvalidDataHash;
		}

		public global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<uint>> GetVirtualToChildVertexDict()
		{
			global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<uint>> dictionary = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<uint>>();
			global::System.Collections.Generic.List<global::MagicaCloth.MeshData.ChildData> list;
			int num2;
			if (vertexCount >= 1)
			{
				int num = 0;
				while (true)
				{
					dictionary.Add(num, new global::System.Collections.Generic.List<uint>());
					if (num + 1 >= vertexCount)
					{
						break;
					}
					num++;
				}
				list = childDataList;
				num2 = 0;
			}
			else
			{
				list = childDataList;
				num2 = 0;
			}
			while (num2 < list.Count)
			{
				ChildData childData = list[num2];
				if (childData.vertexCount >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						int[] parentIndexList = childData.parentIndexList;
						int num5 = parentIndexList.Length;
						if (num3 < num5)
						{
							if ((uint)num3 >= (uint)num5)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (dictionary == null)
							{
								throw new global::System.NullReferenceException();
							}
							dictionary[parentIndexList[(nint)num3]].Add(DataUtility.Pack16(num2, num4));
						}
						if (num3 + 1L >= childData.vertexCount)
						{
							break;
						}
						num3++;
						num4++;
					}
				}
				list = childDataList;
				num2++;
			}
			return dictionary;
		}

		public global::System.Collections.Generic.List<int> ExtendSelection(global::System.Collections.Generic.List<int> originalSelection, bool extendNext, bool extendWeight)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>(originalSelection);
			if (extendNext)
			{
				global::System.Collections.Generic.List<global::System.Collections.Generic.HashSet<int>> triangleToVertexLinkList = MeshUtility.GetTriangleToVertexLinkList(vertexCount, new global::System.Collections.Generic.List<int>(lineList), new global::System.Collections.Generic.List<int>(triangleList));
				global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
				if (vertexCount >= 1)
				{
					int num = 0;
					while (true)
					{
						if (list[num] == 0)
						{
							foreach (int item in triangleToVertexLinkList[num])
							{
								if (list[item] == 1 || list[item] == 2)
								{
									list[num] = 3;
								}
							}
						}
						if (num + 1 >= vertexCount)
						{
							break;
						}
						num++;
					}
				}
			}
			if (extendWeight)
			{
				global::System.Collections.Generic.HashSet<int> hashSet = new global::System.Collections.Generic.HashSet<int>();
				foreach (ChildData childData in childDataList)
				{
					if (childData.vertexCount < 1)
					{
						continue;
					}
					long num2 = 0L;
					while (true)
					{
						uint pack = childData.vertexInfoList[(nint)num2];
						int num3 = DataUtility.Unpack4_28Hi(pack);
						int num4 = DataUtility.Unpack4_28Low(pack);
						if (num3 >= 1)
						{
							bool flag = false;
							long num5 = 0L;
							int num6 = 0;
							while (true)
							{
								int num7 = num4 + num6;
								while (true)
								{
									VertexWeight[] array = childData.vertexWeightList;
									if ((uint)((uint)num4 + num5) >= (uint)array.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if (array[num7].weight > 0f)
									{
										if (list == null)
										{
											throw new global::System.NullReferenceException();
										}
										int parentIndex = array[num7].parentIndex;
										if (list[parentIndex] == 1 || list[parentIndex] == 2)
										{
											break;
										}
									}
									if ((uint)num3 == num5 + 1L)
									{
										goto IL_0515;
									}
									num5++;
									num7++;
									num6++;
								}
								if ((uint)num3 + -1L != num5)
								{
									flag = true;
									num5++;
									num6++;
									continue;
								}
								IL_052d:
								long num8 = (uint)num4;
								long num9 = (uint)num3;
								while (true)
								{
									VertexWeight[] array2 = childData.vertexWeightList;
									if ((uint)num8 >= (uint)array2.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if (array2[num4].weight > 0f)
									{
										if (list == null)
										{
											throw new global::System.NullReferenceException();
										}
										int parentIndex2 = array2[num4].parentIndex;
										if (list[parentIndex2] == 0)
										{
											bool flag2 = hashSet.Add(parentIndex2);
										}
									}
									if (num9 == 1L)
									{
										break;
									}
									num8++;
									num4++;
									num9 += -1L;
								}
								break;
								IL_0515:
								if (flag)
								{
									goto IL_052d;
								}
								break;
							}
						}
						if (num2 + 1L >= childData.vertexCount)
						{
							break;
						}
						num2++;
					}
				}
				foreach (int item2 in hashSet)
				{
					list[item2] = 3;
				}
			}
			return list;
		}
	}
}
