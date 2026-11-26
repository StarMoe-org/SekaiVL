using System;
using System.Collections.Generic;
using Unity.Collections;

namespace MagicaCloth
{
	public class ExNativeHashMap<TKey, TValue> where TKey : struct, global::System.IEquatable<TKey> where TValue : struct
	{
		private global::Unity.Collections.NativeParallelHashMap<TKey, TValue> nativeHashMap;

		private int nativeLength;

		private global::System.Collections.Generic.HashSet<TKey> useKeySet = new global::System.Collections.Generic.HashSet<TKey>();

		private int NativeCount => nativeHashMap.Count();

		public int Count => nativeLength;

		public global::Unity.Collections.NativeParallelHashMap<TKey, TValue> Map => nativeHashMap;

		public global::System.Collections.Generic.HashSet<TKey> UseKeySet => useKeySet;

		public ExNativeHashMap()
		{
			global::Unity.Collections.AllocatorManager.AllocatorHandle allocator = global::Unity.Collections.Allocator.Persistent;
			global::Unity.Collections.NativeParallelHashMap<TKey, TValue> nativeParallelHashMap = default;
			nativeHashMap = new global::Unity.Collections.NativeParallelHashMap<TKey, TValue>(1, allocator);
			nativeLength = NativeCount;
		}

		public void Dispose()
		{
			if (nativeHashMap.IsCreated)
			{
				nativeHashMap.Dispose();
			}
		}

		public void Add(TKey key, TValue value)
		{
			if (!nativeHashMap.TryAdd(key, value))
			{
				bool flag = nativeHashMap.Remove(key);
				bool flag2 = nativeHashMap.TryAdd(key, value);
			}
			bool flag3 = useKeySet.Add(key);
			nativeLength = NativeCount;
		}

		public TValue Get(TKey key)
		{
			TValue item = default;
			bool flag = nativeHashMap.TryGetValue(key, out item);
			return item;
		}

		public void Remove(global::System.Func<TKey, TValue, bool> func)
		{
			global::System.Collections.Generic.HashSet<TKey>.Enumerator enumerator = default;
			TKey val = default;
			TValue item = default;
			global::System.Collections.Generic.List<TKey>.Enumerator enumerator2 = default;
			val = default;
			global::System.Collections.Generic.List<TKey> list = new global::System.Collections.Generic.List<TKey>();
			foreach (TKey item2 in useKeySet)
			{
				if (nativeHashMap.TryGetValue(item2, out item))
				{
					if (func == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (func(item2, item))
					{
						bool flag = nativeHashMap.Remove(item2);
						list.Add(item2);
					}
				}
			}
			foreach (TKey item3 in list)
			{
				bool flag2 = useKeySet.Remove(item3);
			}
			nativeLength = NativeCount;
		}

		public void Replace(global::System.Func<TKey, TValue, bool> func, global::System.Func<TValue, TValue> datafunc)
		{
			global::System.Collections.Generic.HashSet<TKey>.Enumerator enumerator = default;
			TKey val = default;
			TValue item = default;
			TValue val2 = default;
			foreach (TKey item2 in useKeySet)
			{
				if (!nativeHashMap.TryGetValue(item2, out item))
				{
					continue;
				}
				if (func == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!func(item2, item))
				{
					continue;
				}
				if (datafunc == null)
				{
					throw new global::System.NullReferenceException();
				}
				val2 = datafunc(item);
				bool flag = nativeHashMap.Remove(item2);
				bool flag2 = nativeHashMap.TryAdd(item2, val2);
				break;
			}
		}

		public void Remove(TKey key)
		{
			bool flag = nativeHashMap.Remove(key);
			global::System.Collections.Generic.HashSet<TKey> hashSet = useKeySet;
			nativeLength = 0;
			bool flag2 = hashSet.Remove(key);
		}

		public void Clear()
		{
			nativeHashMap.Clear();
			global::System.Collections.Generic.HashSet<TKey> hashSet = useKeySet;
			nativeLength = 0;
			hashSet.Clear();
		}
	}
}
