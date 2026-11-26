using System;
using System.Collections.Generic;

namespace MagicaCloth
{
	[global::System.SerializableAttribute]
	public class SelectionData : ShareDataObject
	{
		[global::System.SerializableAttribute]
		public class DeformerSelection : IDataHash
		{
			public global::System.Collections.Generic.List<int> selectData = new global::System.Collections.Generic.List<int>();

			public global::System.Collections.Generic.List<ulong> vertexHashList = new global::System.Collections.Generic.List<ulong>();

			public int GetDataHash()
			{
				return selectData.GetDataHash();
			}

			public bool Compare(DeformerSelection data)
			{
				global::System.Collections.Generic.List<int> list = selectData;
				global::System.Collections.Generic.List<int> list2 = data.selectData;
				int count = list.Count;
				if (count == list2.Count)
				{
					if (count >= 1)
					{
						int num = 0;
						while (true)
						{
							if (list[num] != data.selectData[num])
							{
								return false;
							}
							list = selectData;
							if (num + 1 >= list.Count)
							{
								break;
							}
							num++;
						}
					}
					global::System.Collections.Generic.List<ulong> list3 = vertexHashList;
					global::System.Collections.Generic.List<ulong> list4 = data.vertexHashList;
					int count2 = list3.Count;
					if (count2 != list4.Count)
					{
						return false;
					}
					if (count2 >= 1)
					{
						bool flag = count2 > 0;
						int num2 = 0;
						int count3;
						while (true)
						{
							if (list3[num2] != data.vertexHashList[num2])
							{
								return !flag;
							}
							list3 = vertexHashList;
							count3 = list3.Count;
							if (num2 + 1 >= count3)
							{
								break;
							}
							int num3 = num2 + 1;
							flag = num2 + 1 < count3;
							num2 = num3;
						}
						return !(num2 + 1 < count3);
					}
					return !(count2 > 0);
				}
				return false;
			}
		}

		private const int DATA_VERSION = 2;

		public const int Invalid = 0;

		public const int Move = 1;

		public const int Fixed = 2;

		public const int Extend = 3;

		public global::System.Collections.Generic.List<global::MagicaCloth.SelectionData.DeformerSelection> selectionList = new global::System.Collections.Generic.List<global::MagicaCloth.SelectionData.DeformerSelection>();

		public int DeformerCount => selectionList.Count;

		public override int GetDataHash()
		{
			return selectionList.GetDataHash();
		}

		public override int GetVersion()
		{
			return 2;
		}

		public override Define.Error VerifyData()
		{
			if (dataHash != 0)
			{
				return (selectionList.Count == 0) ? Define.Error.SelectionCountZero : Define.Error.None;
			}
			return Define.Error.InvalidDataHash;
		}

		public bool Compare(SelectionData sel)
		{
			global::System.Collections.Generic.List<global::MagicaCloth.SelectionData.DeformerSelection> list = selectionList;
			global::System.Collections.Generic.List<global::MagicaCloth.SelectionData.DeformerSelection> list2 = sel.selectionList;
			int count = list.Count;
			if (count == list2.Count)
			{
				if (count >= 1)
				{
					bool flag = count > 0;
					int num = 0;
					int count2;
					while (true)
					{
						if (!list[num].Compare(sel.selectionList[num]))
						{
							return !flag;
						}
						list = selectionList;
						count2 = list.Count;
						if (num + 1 >= count2)
						{
							break;
						}
						int num2 = num + 1;
						flag = num + 1 < count2;
						num = num2;
					}
					return !(num + 1 < count2);
				}
				return !(count > 0);
			}
			return false;
		}

		public global::System.Collections.Generic.List<int> GetSelectionData(MeshData meshData, global::System.Collections.Generic.List<global::MagicaCloth.MeshData> childMeshDataList)
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			if (meshData != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<uint>> virtualToChildVertexDict = meshData.GetVirtualToChildVertexDict();
				global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<ulong, int>> selectionVertexHashList = GetSelectionVertexHashList();
				int vertexCount = meshData.vertexCount;
				if (vertexCount >= 1)
				{
					int num = 0;
					while (true)
					{
						list.Add(GetSelection(meshData, num, virtualToChildVertexDict, childMeshDataList, selectionVertexHashList));
						if (vertexCount == num + 1)
						{
							break;
						}
						num++;
					}
				}
			}
			else
			{
				global::System.Collections.Generic.List<global::MagicaCloth.SelectionData.DeformerSelection> list2 = selectionList;
				if (list2.Count >= 1)
				{
					list = new global::System.Collections.Generic.List<int>(list2[0].selectData);
				}
			}
			return list;
		}

		private int GetSelection(MeshData meshData, int vindex, global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<uint>> dict, global::System.Collections.Generic.List<global::MagicaCloth.MeshData> childMeshDataList, global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<ulong, int>> hashList)
		{
			int num;
			if (meshData != null)
			{
				if (meshData.ChildCount >= 1)
				{
					if (dict.ContainsKey(vindex))
					{
						global::System.Collections.Generic.List<uint>.Enumerator enumerator = dict[vindex].GetEnumerator();
						num = 0;
						try
						{
							while (enumerator.MoveNext())
							{
								uint current = enumerator.Current;
								int num2 = DataUtility.Unpack16Hi(current);
								int num3 = DataUtility.Unpack16Low(current);
								global::System.Collections.Generic.List<global::MagicaCloth.SelectionData.DeformerSelection> list = selectionList;
								if (num2 >= list.Count || num3 >= list[num2].selectData.Count)
								{
									continue;
								}
								if (childMeshDataList != null && num2 < childMeshDataList.Count)
								{
									MeshData meshData2 = childMeshDataList[num2];
									if (meshData2 != null)
									{
										ulong[] vertexHashList = meshData2.vertexHashList;
										if (vertexHashList != null)
										{
											if (num3 < vertexHashList.Length)
											{
												ulong num4 = vertexHashList[num3];
												if (num4 != 0L && num2 < hashList.Count && hashList[num2].ContainsKey(num4))
												{
													num3 = hashList[num2][num4];
												}
											}
										}
										else if ((uint)num3 >> 31 << 31 != 0)
										{
											throw new global::System.NullReferenceException();
										}
									}
								}
								int num5 = selectionList[num2].selectData[num3];
								num = ((num5 <= num) ? num : num5);
							}
						}
						finally
						{
							enumerator.Dispose();
						}
					}
					else
					{
						num = 0;
					}
					return num;
				}
				num = 0;
			}
			else
			{
				num = 0;
			}
			global::System.Collections.Generic.List<global::MagicaCloth.SelectionData.DeformerSelection> list2 = selectionList;
			if (list2.Count > 0)
			{
				if (list2[0].selectData.Count <= vindex)
				{
					return num;
				}
				num = selectionList[0].selectData[vindex];
			}
			return num;
		}

		public void SetSelectionData(MeshData meshData, global::System.Collections.Generic.List<int> selects, global::System.Collections.Generic.List<global::MagicaCloth.MeshData> childMeshDataList)
		{
			global::System.Collections.Generic.List<global::MagicaCloth.SelectionData.DeformerSelection> list = selectionList;
			int count = list.Count;
			list.Clear();
			if (meshData != null && meshData.ChildCount >= 1)
			{
				if (meshData.ChildCount >= 1)
				{
					int num = 0;
					while (true)
					{
						DeformerSelection deformerSelection = new DeformerSelection();
						int num2 = meshData.childDataList[num].vertexCount;
						if (num2 >= 1)
						{
							while (true)
							{
								deformerSelection.selectData.Add(0);
								deformerSelection.vertexHashList.Add(0uL);
								if (num2 == 1)
								{
									break;
								}
								num2 += -1;
							}
						}
						selectionList.Add(deformerSelection);
						if (num + 1 >= meshData.ChildCount)
						{
							break;
						}
						num++;
					}
				}
			}
			else
			{
				DeformerSelection deformerSelection2 = new DeformerSelection();
				int num3 = selects.Count;
				if (num3 >= 1)
				{
					while (true)
					{
						deformerSelection2.selectData.Add(0);
						deformerSelection2.vertexHashList.Add(0uL);
						if (num3 == 1)
						{
							break;
						}
						num3 += -1;
					}
					selectionList.Add(deformerSelection2);
				}
				else
				{
					selectionList.Add(deformerSelection2);
				}
			}
			if (selects.Count >= 1)
			{
				int num4 = 0;
				while (true)
				{
					int value = selects[num4];
					if (meshData != null && meshData.ChildCount >= 1)
					{
						global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<uint>> virtualToChildVertexDict = meshData.GetVirtualToChildVertexDict();
						if (virtualToChildVertexDict.ContainsKey(num4))
						{
							foreach (uint item in virtualToChildVertexDict[num4])
							{
								int num5 = DataUtility.Unpack16Hi(item);
								int num6 = DataUtility.Unpack16Low(item);
								selectionList[num5].selectData[num6] = value;
								if (num5 >= childMeshDataList.Count)
								{
									continue;
								}
								MeshData meshData2 = childMeshDataList[num5];
								if (meshData2 != null && num6 < (meshData2.vertexHashList?.Length ?? 0))
								{
									DeformerSelection deformerSelection3 = selectionList[num5];
									if (deformerSelection3 == null)
									{
										throw new global::System.NullReferenceException();
									}
									ulong[] vertexHashList = meshData2.vertexHashList;
									if ((uint)num6 >= (uint)vertexHashList.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									global::System.Collections.Generic.List<ulong> vertexHashList2 = deformerSelection3.vertexHashList;
									if (vertexHashList2 == null)
									{
										throw new global::System.NullReferenceException();
									}
									vertexHashList2[num6] = vertexHashList[num6];
								}
							}
						}
					}
					else
					{
						selectionList[0].selectData[num4] = value;
					}
					if (num4 + 1 >= selects.Count)
					{
						break;
					}
					num4++;
				}
				CreateVerifyData();
			}
			else
			{
				CreateVerifyData();
			}
		}

		private global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<ulong, int>> GetSelectionVertexHashList()
		{
			global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<ulong, int>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.Dictionary<ulong, int>>();
			foreach (DeformerSelection selection in selectionList)
			{
				global::System.Collections.Generic.Dictionary<ulong, int> dictionary = new global::System.Collections.Generic.Dictionary<ulong, int>();
				global::System.Collections.Generic.List<ulong> vertexHashList = selection.vertexHashList;
				if (0 < vertexHashList.Count)
				{
					int num = 0;
					while (true)
					{
						dictionary[vertexHashList[num]] = num;
						vertexHashList = selection.vertexHashList;
						if (num + 1 < vertexHashList.Count)
						{
							num++;
							continue;
						}
						break;
					}
				}
				list.Add(dictionary);
			}
			return list;
		}
	}
}
