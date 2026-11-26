using System;
using System.Collections.Generic;
using ReSekai.Decompiler;

namespace MagicaCloth
{
	public class ReferenceDataBuilder<T> where T : struct
	{
		private int indexCount;

		private global::System.Collections.Generic.List<T> dataList = new global::System.Collections.Generic.List<T>();

		private global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>> indexToDataIndexList = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>();

		private global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>> dataIndexToIndexList = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>();

		public void Init(int indexCount)
		{
			this.indexCount = indexCount;
			if (indexCount < 1)
			{
				return;
			}
			int num = indexCount;
			while (true)
			{
				indexToDataIndexList.Add(new global::System.Collections.Generic.List<int>());
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		public void AddData(T data, params int[] indexes)
		{
			int count = dataList.Count;
			dataList.Add(data);
			dataIndexToIndexList.Add(new global::System.Collections.Generic.List<int>());
			int num = indexes.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>> list = indexToDataIndexList;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num4 = indexes[(nint)num2];
				list[num4].Add(count);
				dataIndexToIndexList[count].Add(num4);
				int num5 = indexes.Length;
				if (num2 + 1L >= num5)
				{
					break;
				}
				num2++;
				num3 = (uint)num5;
			}
		}

		public (global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>, global::System.Collections.Generic.List<T>) GetDirectReferenceData()
		{
			global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex> list = new global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>();
			global::System.Collections.Generic.List<T> list2 = new global::System.Collections.Generic.List<T>();
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>> list3 = indexToDataIndexList;
			int num = 0;
			int num2 = 0;
			while (num < list3.Count)
			{
				global::System.Collections.Generic.List<int> list4 = list3[num];
				int count = list4.Count;
				list.Add(new ReferenceDataIndex
				{
					startIndex = num2,
					count = count
				});
				foreach (int item2 in list4)
				{
					list2.Add(dataList[item2]);
				}
				int count2 = list4.Count;
				list3 = indexToDataIndexList;
				num++;
				num2 = count2 + num2;
			}
			(global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>, global::System.Collections.Generic.List<T>) tuple = default;
			tuple.Item1 = null;
			var (item, _) = (global::ReSekai.Decompiler.Unrecovered.Value<global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>>(151585656uL), global::ReSekai.Decompiler.Unrecovered.Value<global::System.Collections.Generic.List<T>>(151585656uL));
			return new global::System.ValueTuple<global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>, global::System.Collections.Generic.List<T>>
			{
				Item1 = item
			};
		}

		public (global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>, global::System.Collections.Generic.List<int>, global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>) GetIndirectReferenceData()
		{
			global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex> list = new global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>();
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>> list2 = indexToDataIndexList;
			int num = 0;
			int num2 = 0;
			while (num < list2.Count)
			{
				global::System.Collections.Generic.List<int> list3 = list2[num];
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				int count = list3.Count;
				list.Add(new ReferenceDataIndex
				{
					startIndex = num2,
					count = count
				});
				int count2 = list3.Count;
				list2 = indexToDataIndexList;
				num++;
				num2 = count2 + num2;
			}
			global::System.Collections.Generic.List<int> list4 = new global::System.Collections.Generic.List<int>();
			foreach (global::System.Collections.Generic.List<int> indexToDataIndex in indexToDataIndexList)
			{
				foreach (int item in indexToDataIndex)
				{
					list4.Add(item);
				}
			}
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>> list5 = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>();
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>> list6 = dataIndexToIndexList;
			for (int num3 = 0; num3 < list6.Count; num3++)
			{
				global::System.Collections.Generic.List<int> list7 = list6[num3];
				global::System.Collections.Generic.List<int> list8 = new global::System.Collections.Generic.List<int>();
				foreach (int item2 in list7)
				{
					ReferenceDataIndex referenceDataIndex = list[item2];
					list8.Add(indexToDataIndexList[item2].IndexOf(num3) + referenceDataIndex.startIndex);
				}
				list5.Add(list8);
				list6 = dataIndexToIndexList;
			}
			(global::System.Collections.Generic.List<global::MagicaCloth.ReferenceDataIndex>, global::System.Collections.Generic.List<int>, global::System.Collections.Generic.List<global::System.Collections.Generic.List<int>>) tuple = default;
			return (list, list4, list5);
		}
	}
}
