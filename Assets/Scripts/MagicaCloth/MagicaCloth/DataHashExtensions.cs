using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public static class DataHashExtensions
	{
		public const int NullHash = 397610387;

		public const int NumberHash = 932781045;

		public static int GetDataHash(this object data)
		{
			if (data == null)
			{
				return 397610387;
			}
			if (data is UnityEngine.Object)
			{
				UnityEngine.Object obj = data as UnityEngine.Object;
				if (!(obj != null))
				{
					return 397610387;
				}
				bool flag = data is global::UnityEngine.Transform;
				if ((!flag || !flag) && !(data is global::UnityEngine.GameObject))
				{
					if (data is global::UnityEngine.Mesh)
					{
						int dataHash = ((global::UnityEngine.Mesh)obj).vertexCount.GetDataHash();
						return ((global::UnityEngine.Mesh)obj).triangles.Length.GetDataHash() + dataHash + ((global::UnityEngine.Mesh)obj).subMeshCount.GetDataHash() + ((global::UnityEngine.Mesh)obj).isReadable.GetDataHash();
					}
					return data.GetHashCode() + 932781045;
				}
				return obj.name.GetHashCode();
			}
			return data.GetHashCode() + 932781045;
		}

		public static int GetDataHash(this IDataHash data)
		{
			return data.GetDataHash();
		}

		public static int GetDataHash<T>(this T[] data)
		{
			T val = default;
			if (data != null)
			{
				int num = data.Length;
				if (num < 1)
				{
					return 0;
				}
				long num2 = 0L;
				uint num3 = (uint)num;
				long num4 = 0L;
				int num5 = 0;
				int num6;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					val = data[(nint)num2];
					num6 = ((!(val is IDataHash dataHash)) ? val.GetDataHash() : dataHash.GetDataHash()) + (((int)(num4 & 0x7FFFFFFL) << 5) - num5);
					int num7 = data.Length;
					if (num2 + 1L >= num7)
					{
						break;
					}
					num2++;
					num3 = (uint)num7;
					num4 = (uint)num6;
					num5 = num6;
				}
				return num6;
			}
			return 0;
		}

		public static int GetDataHash<T>(this global::System.Collections.Generic.List<T> data)
		{
			if (data == null)
			{
				return 0;
			}
			global::System.Collections.Generic.List<T>.Enumerator enumerator = data.GetEnumerator();
			int num = 0;
			long num2 = 0L;
			try
			{
				while (true)
				{
					int num3 = num;
					if (!enumerator.MoveNext())
					{
						break;
					}
					T current = enumerator.Current;
					num3 = ((int)(num2 & 0x7FFFFFFL) << 5) - num;
					num = ((!(current is IDataHash dataHash)) ? current.GetDataHash() : dataHash.GetDataHash()) + (((int)(num2 & 0x7FFFFFFL) << 5) - num);
					num2 = (uint)num;
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		public static int GetDataCountHash<T>(this T[] data)
		{
			if (data != null)
			{
				return data.Length.GetDataHash();
			}
			return 397610387;
		}

		public static int GetDataCountHash<T>(this global::System.Collections.Generic.List<T> data)
		{
			if (data != null)
			{
				return data.Count.GetDataHash();
			}
			return 397610387;
		}

		public static ulong GetVectorDataHash(global::UnityEngine.Vector3 v)
		{
			global::Unity.Mathematics.float3 float5 = v;
			return (ulong)((((long)(uint)global::System.BitConverter.SingleToInt32Bits(float5.y) + 1513705375L) ^ (long)((ulong)((long)(uint)global::System.BitConverter.SingleToInt32Bits(float5.y) + 1513705375L) >> 17)) * 1254033427L + (((long)(uint)global::System.BitConverter.SingleToInt32Bits(float5.x) + 1759446883L) ^ ((((long)(uint)global::System.BitConverter.SingleToInt32Bits(float5.x) + 1759446883L) & 0x7FFFFFFFFFFFFL) << 13)) * 2601761069L + (((long)(uint)global::System.BitConverter.SingleToInt32Bits(float5.z) + 3767841571L) ^ ((((long)(uint)global::System.BitConverter.SingleToInt32Bits(float5.z) + 3767841571L) & 0x1FFFFFFFFFFFFL) << 15)) * 2248573027L + 3612677113L);
		}
	}
}
