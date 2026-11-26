using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace MagicaCloth
{
	public class FixedNativeList<T> : global::System.IDisposable where T : struct
	{
		private global::Unity.Collections.NativeArray<T> nativeArray0;

		private global::Unity.Collections.NativeArray<T> nativeArray1;

		private int nativeLength;

		private global::System.Collections.Generic.Queue<int> emptyStack = new global::System.Collections.Generic.Queue<int>();

		private global::System.Collections.Generic.HashSet<int> useIndexSet = new global::System.Collections.Generic.HashSet<int>();

		private int useLength;

		public int Length => nativeLength;

		public int Count => useIndexSet.Count;

		public unsafe T this[int index]
		{
			get
			{
				return System.Runtime.CompilerServices.Unsafe.Read<T>((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray0) + index * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>());
			}
			set
			{
				System.Runtime.CompilerServices.Unsafe.Write((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray0) + index * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>(), value);
			}
		}

		public FixedNativeList()
		{
			global::Unity.Collections.NativeArray<T> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<T>(8, global::Unity.Collections.Allocator.Persistent);
			useLength = 0;
			nativeArray0 = nativeArray;
			nativeLength = ((global::Unity.Collections.NativeArray<T>)nativeArray0).Length;
		}

		public unsafe void Dispose()
		{
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray0) != null)
			{
				nativeArray0.Dispose();
			}
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray1) != null)
			{
				nativeArray1.Dispose();
			}
			global::System.Collections.Generic.Queue<int> queue = emptyStack;
			nativeLength = 0;
			queue.Clear();
			useIndexSet.Clear();
			useLength = 0;
		}

		public unsafe int Add(T element)
		{
			global::System.Collections.Generic.Queue<int> queue = emptyStack;
			int num;
			if (queue.Count >= 1)
			{
				num = queue.Dequeue();
				System.Runtime.CompilerServices.Unsafe.Write((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray0) + num * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>(), element);
			}
			else
			{
				int num2 = ((global::Unity.Collections.NativeArray<T>)nativeArray0).Length;
				num = useLength;
				if (num2 <= num)
				{
					long num3 = (uint)num2;
					while (num2 <= num)
					{
						num2 = (int)(num3 & 0x7FFFFFFFL) << 1;
						num3 = (num3 & 0x7FFFFFFFL) << 1;
					}
					global::Unity.Collections.NativeArray<T> nativeArray = default;
					nativeArray = new global::Unity.Collections.NativeArray<T>(num2, global::Unity.Collections.Allocator.Persistent);
					nativeArray.CopyFromFast(nativeArray0);
					nativeArray0.Dispose();
					nativeArray0 = nativeArray;
					num = useLength;
				}
				System.Runtime.CompilerServices.Unsafe.Write((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray0) + num * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>(), element);
				int length = ((global::Unity.Collections.NativeArray<T>)nativeArray0).Length;
				int num4 = useLength;
				nativeLength = length;
				useLength = num4 + 1;
			}
			bool flag = useIndexSet.Add(num);
			return num;
		}

		public unsafe void Remove(int index)
		{
			if (useIndexSet.Contains(index))
			{
				System.Runtime.CompilerServices.Unsafe.Write((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray0) + index * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>(), default(T));
				emptyStack.Enqueue(index);
				useIndexSet.Remove(index);
			}
		}

		public bool Exists(int index)
		{
			return useIndexSet.Contains(index);
		}

		public void Clear()
		{
			global::System.Collections.Generic.Queue<int> queue = emptyStack;
			nativeLength = 0;
			queue.Clear();
			useIndexSet.Clear();
			useLength = 0;
		}

		public global::Unity.Collections.NativeArray<T> ToJobArray()
		{
			return nativeArray0;
		}

		public global::Unity.Collections.NativeArray<T> ToJobArray(int bufferIndex)
		{
			global::Unity.Collections.NativeArray<T> nativeArray = nativeArray0;
			global::Unity.Collections.NativeArray<T> nativeArray2 = nativeArray1;
			return (bufferIndex != 0) ? nativeArray2 : nativeArray;
		}

		public unsafe void SyncBuffer()
		{
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray1) != null)
			{
				if (((global::Unity.Collections.NativeArray<T>)nativeArray1).Length == ((global::Unity.Collections.NativeArray<T>)nativeArray0).Length)
				{
					return;
				}
				nativeArray1.Dispose();
			}
			int length = ((global::Unity.Collections.NativeArray<T>)nativeArray0).Length;
			global::Unity.Collections.NativeArray<T> nativeArray = default;
			nativeArray1 = new global::Unity.Collections.NativeArray<T>(length, global::Unity.Collections.Allocator.Persistent, global::Unity.Collections.NativeArrayOptions.UninitializedMemory);
		}
	}
}
