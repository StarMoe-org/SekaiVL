using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace MagicaCloth
{
	public static class NativeArrayExtension
	{
		public static void CopyToFast<T, T2>(this global::Unity.Collections.NativeArray<T> nativeArray, int startIndex, T2[] array) where T : struct where T2 : struct
		{
			T2[] from = array;
			global::Unity.Collections.NativeArray<T>.Copy(nativeArray, startIndex, global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.As<T2[], T[]>(ref from), 0, from.Length);
		}

		public static void CopyToFast<T>(this global::Unity.Collections.NativeArray<T> nativeArray, int startIndex, global::Unity.Collections.NativeArray<T> array) where T : struct
		{
			global::Unity.Collections.NativeArray<T>.Copy(nativeArray, startIndex, array, 0, array.Length);
		}

		public static void CopyBlock<T>(this global::Unity.Collections.NativeArray<T> nativeArray, int sourceIndex, int destinationIndex, int count) where T : struct
		{
			global::Unity.Collections.NativeArray<T>.Copy(nativeArray, sourceIndex, nativeArray, destinationIndex, count);
		}

		public static void CopyFromFast<T>(this global::Unity.Collections.NativeArray<T> nativeArray, global::Unity.Collections.NativeArray<T> array) where T : struct
		{
			global::Unity.Collections.NativeArray<T>.Copy(array, 0, nativeArray, 0, array.Length);
		}

		public static void CopyFromFast<T, T2>(this global::Unity.Collections.NativeArray<T> nativeArray, int startIndex, T2[] array) where T : struct where T2 : struct
		{
			T2[] from = array;
			global::Unity.Collections.NativeArray<T>.Copy(global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.As<T2[], T[]>(ref from), 0, nativeArray, startIndex, from.Length);
		}

		public unsafe static void SetValue<T>(this global::Unity.Collections.NativeArray<T> nativeArray, int startIndex, int count, T value) where T : struct
		{
			if (count < 1)
			{
				return;
			}
			int num = startIndex;
			int num2 = count;
			while (true)
			{
				System.Runtime.CompilerServices.Unsafe.Write((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (num & 0x1FFFFFFFFFFFFFFFL) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>(), value);
				if (num2 == 1)
				{
					break;
				}
				num++;
				num2 += -1;
			}
		}
	}
}
