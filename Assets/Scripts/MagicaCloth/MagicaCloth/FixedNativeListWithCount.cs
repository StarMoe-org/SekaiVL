using System;
using System.Collections.Generic;
using Unity.Collections;

namespace MagicaCloth
{
	public class FixedNativeListWithCount<T> : global::System.IDisposable where T : unmanaged
	{
		private global::Unity.Collections.NativeList<T> nativeList;

		private int nativeLength;

		private global::System.Collections.Generic.Queue<int> emptyStack = new global::System.Collections.Generic.Queue<int>();

		private global::System.Collections.Generic.HashSet<int> useIndexSet = new global::System.Collections.Generic.HashSet<int>();

		private global::System.Collections.Generic.Dictionary<T, int> indexDict = new global::System.Collections.Generic.Dictionary<T, int>();

		private global::System.Collections.Generic.Dictionary<T, int> countDict = new global::System.Collections.Generic.Dictionary<T, int>();

		private T emptyElement;

		public int Length => nativeLength;

		public int Count => useIndexSet.Count;

		public T this[int index]
		{
			get
			{
				return nativeList[index];
			}
			set
			{
				nativeList[index] = value;
			}
		}

		public FixedNativeListWithCount()
		{
			global::Unity.Collections.AllocatorManager.AllocatorHandle allocator = global::Unity.Collections.Allocator.Persistent;
			global::Unity.Collections.NativeList<T> nativeList = default;
			this.nativeList = new global::Unity.Collections.NativeList<T>(allocator);
			nativeLength = this.nativeList.Length;
			emptyElement = new T();
		}

		public FixedNativeListWithCount(int capacity)
		{
			global::Unity.Collections.AllocatorManager.AllocatorHandle allocator = global::Unity.Collections.Allocator.Persistent;
			global::Unity.Collections.NativeList<T> nativeList = default;
			this.nativeList = new global::Unity.Collections.NativeList<T>(capacity, allocator);
			nativeLength = this.nativeList.Length;
		}

		public void Dispose()
		{
			if (nativeList.IsCreated)
			{
				nativeList.Dispose();
			}
			global::System.Collections.Generic.Queue<int> queue = emptyStack;
			nativeLength = 0;
			queue.Clear();
			useIndexSet.Clear();
			indexDict.Clear();
			countDict.Clear();
		}

		public void SetEmptyElement(T empty)
		{
			emptyElement = empty;
		}

		public int Add(T element)
		{
			int num;
			global::System.Collections.Generic.Dictionary<T, int> dictionary;
			int value;
			if (indexDict.ContainsKey(element))
			{
				num = indexDict[element];
				dictionary = countDict;
				value = dictionary[element] + 1;
			}
			else
			{
				global::System.Collections.Generic.Queue<int> queue = emptyStack;
				if (queue.Count >= 1)
				{
					num = queue.Dequeue();
					nativeList[num] = element;
				}
				else
				{
					num = nativeList.Length;
					nativeList.Add((T)element);
					nativeLength = nativeList.Length;
				}
				bool flag = useIndexSet.Add(num);
				indexDict[element] = num;
				dictionary = countDict;
				value = 1;
			}
			dictionary[element] = value;
			return num;
		}

		public void Remove(T element)
		{
			if (indexDict.ContainsKey(element))
			{
				int num = countDict[element];
				if (num > 1)
				{
					countDict[element] = num + -1;
					return;
				}
				int num2 = indexDict[element];
				T value = emptyElement;
				nativeList[num2] = value;
				emptyStack.Enqueue(num2);
				bool flag = useIndexSet.Remove(num2);
				bool flag2 = indexDict.Remove(element);
				countDict.Remove(element);
			}
		}

		public bool Exist(T element)
		{
			return indexDict.ContainsKey(element);
		}

		public int GetUseCount(T element)
		{
			if (countDict.ContainsKey(element))
			{
				return countDict[element];
			}
			return 0;
		}

		public void Clear()
		{
			nativeList.Clear();
			global::System.Collections.Generic.Queue<int> queue = emptyStack;
			nativeLength = 0;
			queue.Clear();
			useIndexSet.Clear();
			indexDict.Clear();
			countDict.Clear();
		}

		public global::Unity.Collections.NativeArray<T> ToJobArray()
		{
			return nativeList.AsArray();
		}
	}
}
