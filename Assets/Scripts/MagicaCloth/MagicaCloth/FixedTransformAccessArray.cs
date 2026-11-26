using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Jobs;

namespace MagicaCloth
{
	public class FixedTransformAccessArray : global::System.IDisposable
	{
		private global::UnityEngine.Jobs.TransformAccessArray transformArray;

		private int nativeLength;

		private global::System.Collections.Generic.Queue<int> emptyStack = new global::System.Collections.Generic.Queue<int>();

		private global::System.Collections.Generic.Dictionary<int, int> useIndexDict = new global::System.Collections.Generic.Dictionary<int, int>();

		private global::System.Collections.Generic.Dictionary<int, int> indexDict = new global::System.Collections.Generic.Dictionary<int, int>();

		private global::System.Collections.Generic.Dictionary<int, int> referenceDict = new global::System.Collections.Generic.Dictionary<int, int>();

		public int Count => useIndexDict.Count;

		public int Length => nativeLength;

		public global::UnityEngine.Transform this[int index] => transformArray[index];

		public FixedTransformAccessArray(int desiredJobCount = -1)
		{
			global::UnityEngine.Jobs.TransformAccessArray transformAccessArray = default;
			transformArray = new global::UnityEngine.Jobs.TransformAccessArray(0, desiredJobCount);
			nativeLength = transformArray.length;
		}

		public FixedTransformAccessArray(int capacity, int desiredJobCount)
		{
			global::UnityEngine.Jobs.TransformAccessArray transformAccessArray = default;
			transformArray = new global::UnityEngine.Jobs.TransformAccessArray(capacity, desiredJobCount);
			nativeLength = transformArray.length;
		}

		public int Add(global::UnityEngine.Transform element)
		{
			int instanceID = element.GetInstanceID();
			if (referenceDict.ContainsKey(instanceID))
			{
				global::System.Collections.Generic.Dictionary<int, int> dictionary = referenceDict;
				dictionary[instanceID] += 1;
				return indexDict[instanceID];
			}
			global::System.Collections.Generic.Queue<int> queue = emptyStack;
			int num;
			if (queue.Count >= 1)
			{
				num = queue.Dequeue();
				transformArray[num] = element;
			}
			else
			{
				num = transformArray.length;
				transformArray.Add(element);
			}
			useIndexDict.Add(num, instanceID);
			indexDict.Add(instanceID, num);
			referenceDict.Add(instanceID, 1);
			nativeLength = transformArray.length;
			return num;
		}

		public void Remove(int index)
		{
			if (useIndexDict.ContainsKey(index))
			{
				int key = useIndexDict[index];
				int num = referenceDict[key];
				if (num + -1 >= 1)
				{
					referenceDict[key] = num + -1;
					return;
				}
				transformArray[index] = null;
				emptyStack.Enqueue(index);
				bool flag = useIndexDict.Remove(index);
				bool flag2 = indexDict.Remove(key);
				bool flag3 = referenceDict.Remove(key);
				nativeLength = transformArray.length;
			}
		}

		public bool Exist(int index)
		{
			return useIndexDict.ContainsKey(index);
		}

		public bool Exist(global::UnityEngine.Transform element)
		{
			if (element == null)
			{
				return false;
			}
			return indexDict.ContainsKey(element.GetInstanceID());
		}

		public int GetIndex(global::UnityEngine.Transform element)
		{
			if (!(element == null))
			{
				int instanceID = element.GetInstanceID();
				if (!indexDict.ContainsKey(instanceID))
				{
					return -1;
				}
				return indexDict[instanceID];
			}
			return -1;
		}

		public void Clear()
		{
			foreach (int key in useIndexDict.Keys)
			{
				emptyStack.Enqueue(key);
			}
			useIndexDict.Clear();
			int num = nativeLength;
			if (num >= 1)
			{
				int num2 = 0;
				while (true)
				{
					transformArray[num2] = null;
					if (num == num2 + 1)
					{
						break;
					}
					num2++;
				}
			}
			indexDict.Clear();
			referenceDict.Clear();
			nativeLength = 0;
		}

		public void Dispose()
		{
			if (transformArray.isCreated)
			{
				transformArray.Dispose();
			}
			emptyStack.Clear();
			useIndexDict.Clear();
			indexDict.Clear();
			referenceDict.Clear();
			nativeLength = 0;
		}

		public global::UnityEngine.Jobs.TransformAccessArray GetTransformAccessArray()
		{
			return transformArray;
		}
	}
}
