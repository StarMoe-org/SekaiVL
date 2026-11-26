using System;
using System.Collections.Generic;
using Unity.Collections;

namespace MagicaCloth
{
	public class ExNativeMultiHashMap<TKey, TValue> where TKey : struct, global::System.IEquatable<TKey> where TValue : struct
	{
		private global::Unity.Collections.NativeParallelMultiHashMap<TKey, TValue> nativeMultiHashMap;

		private int nativeLength;

		private global::System.Collections.Generic.Dictionary<TKey, int> useKeyDict = new global::System.Collections.Generic.Dictionary<TKey, int>();

		private int NativeCount => nativeMultiHashMap.Count();

		public bool IsCreated => nativeMultiHashMap.IsCreated;

		public int Count => nativeLength;

		public global::Unity.Collections.NativeParallelMultiHashMap<TKey, TValue> Map => nativeMultiHashMap;

		public ExNativeMultiHashMap()
		{
			global::Unity.Collections.AllocatorManager.AllocatorHandle allocator = global::Unity.Collections.Allocator.Persistent;
			global::Unity.Collections.NativeParallelMultiHashMap<TKey, TValue> nativeParallelMultiHashMap = default;
			nativeMultiHashMap = new global::Unity.Collections.NativeParallelMultiHashMap<TKey, TValue>(1, allocator);
			nativeLength = nativeMultiHashMap.Count();
		}

		public void Dispose()
		{
			if (nativeMultiHashMap.IsCreated)
			{
				nativeMultiHashMap.Dispose();
			}
			nativeLength = 0;
		}

		public void Add(TKey key, TValue value)
		{
			nativeMultiHashMap.Add(key, value);
			bool flag = useKeyDict.ContainsKey(key);
			global::System.Collections.Generic.Dictionary<TKey, int> dictionary = useKeyDict;
			dictionary[key] = ((!flag) ? 1 : (dictionary[key] + 1));
			nativeLength = nativeMultiHashMap.Count();
		}

		public void Remove(TKey key, TValue value)
		{
			//IL_0059: Expected I4, but got VT
			if (nativeMultiHashMap.TryGetFirstValue(key, out var item, out var it))
			{
				TValue val = item;
				global::Unity.Collections.NativeParallelMultiHashMapIterator<TKey> it2 = it;
				while (true)
				{
					if (!((int)(object)val).Equals(value))
					{
						if (!nativeMultiHashMap.TryGetNextValue(out var item2, ref it2))
						{
							break;
						}
						val = item2;
						continue;
					}
					nativeMultiHashMap.Remove(it2);
					if (useKeyDict[key] != 1)
					{
						nativeLength = nativeMultiHashMap.Count();
						return;
					}
					bool flag = useKeyDict.Remove(key);
					break;
				}
			}
			nativeLength = nativeMultiHashMap.Count();
		}

		public void Remove(global::System.Func<TKey, TValue, bool> func)
		{
			global::System.Collections.Generic.List<TKey> list = new global::System.Collections.Generic.List<TKey>();
			foreach (TKey key in useKeyDict.Keys)
			{
				if (!nativeMultiHashMap.TryGetFirstValue(key, out var item, out var it))
				{
					continue;
				}
				TValue arg = item;
				global::Unity.Collections.NativeParallelMultiHashMapIterator<TKey> it2 = it;
				while (true)
				{
					if (func(key, arg))
					{
						nativeMultiHashMap.Remove(it2);
						if (useKeyDict[key] == 1)
						{
							list.Add(key);
						}
					}
					if (!nativeMultiHashMap.TryGetNextValue(out var item2, ref it2))
					{
						break;
					}
					arg = item2;
				}
			}
			foreach (TKey item3 in list)
			{
				bool flag = useKeyDict.Remove(item3);
			}
			nativeLength = nativeMultiHashMap.Count();
		}

		public void Replace(global::System.Func<TKey, TValue, bool> func, global::System.Func<TValue, TValue> datafunc)
		{
			//IL_011b: Expected I4, but got VT
			//IL_012e: Expected VT, but got I4
			foreach (TKey key in useKeyDict.Keys)
			{
				if (!nativeMultiHashMap.TryGetFirstValue(key, out var item, out var it))
				{
					continue;
				}
				TValue val = item;
				global::Unity.Collections.NativeParallelMultiHashMapIterator<TKey> it2 = it;
				while (true)
				{
					if (!func(key, val))
					{
						if (!nativeMultiHashMap.TryGetNextValue(out var item2, ref it2))
						{
							break;
						}
						val = item2;
						continue;
					}
					int num = (int)(object)datafunc(val);
					bool flag = nativeMultiHashMap.SetValue((TValue)(object)num, it2);
					return;
				}
			}
			nativeLength = nativeMultiHashMap.Count();
		}

		public void Process(global::System.Action<TKey, TValue> act)
		{
			foreach (TKey key in useKeyDict.Keys)
			{
				if (!nativeMultiHashMap.TryGetFirstValue(key, out var item, out var it))
				{
					continue;
				}
				TValue arg = item;
				global::Unity.Collections.NativeParallelMultiHashMapIterator<TKey> it2 = it;
				while (true)
				{
					act(key, arg);
					if (!nativeMultiHashMap.TryGetNextValue(out var item2, ref it2))
					{
						break;
					}
					arg = item2;
				}
			}
		}

		public void Process(TKey key, global::System.Action<TValue> act)
		{
			if (!nativeMultiHashMap.TryGetFirstValue(key, out var item, out var it))
			{
				return;
			}
			TValue obj = item;
			global::Unity.Collections.NativeParallelMultiHashMapIterator<TKey> it2 = it;
			while (true)
			{
				act(obj);
				if (!nativeMultiHashMap.TryGetNextValue(out var item2, ref it2))
				{
					break;
				}
				obj = item2;
			}
		}

		public bool Contains(TKey key, TValue value)
		{
			//IL_0062: Expected I4, but got VT
			if (nativeMultiHashMap.TryGetFirstValue(key, out var item, out var it))
			{
				TValue val = item;
				global::Unity.Collections.NativeParallelMultiHashMapIterator<TKey> it2 = it;
				bool flag;
				while (true)
				{
					flag = ((int)(object)val).Equals(value);
					if (flag)
					{
						return flag;
					}
					if (!nativeMultiHashMap.TryGetNextValue(out var item2, ref it2))
					{
						break;
					}
					val = item2;
				}
				return flag;
			}
			return false;
		}

		public bool Contains(TKey key)
		{
			return useKeyDict.ContainsKey(key);
		}

		public void Remove(TKey key)
		{
			int num = nativeMultiHashMap.Remove(key);
			bool flag = useKeyDict.Remove(key);
			nativeLength = nativeMultiHashMap.Count();
		}

		public void Clear()
		{
			nativeMultiHashMap.Clear();
			global::System.Collections.Generic.Dictionary<TKey, int> dictionary = useKeyDict;
			nativeLength = 0;
			dictionary.Clear();
		}
	}
}
