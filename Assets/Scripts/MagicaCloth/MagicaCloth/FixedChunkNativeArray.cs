using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace MagicaCloth
{
	public class FixedChunkNativeArray<T> : global::System.IDisposable where T : struct
	{
		private global::Unity.Collections.NativeArray<T> nativeArray0;

		private global::Unity.Collections.NativeArray<T> nativeArray1;

		private int nativeLength;

		private global::System.Collections.Generic.List<global::MagicaCloth.ChunkData> emptyChunkList = new global::System.Collections.Generic.List<global::MagicaCloth.ChunkData>();

		private global::System.Collections.Generic.List<global::MagicaCloth.ChunkData> useChunkList = new global::System.Collections.Generic.List<global::MagicaCloth.ChunkData>();

		private int chunkSeed;

		private int initLength = 64;

		private T emptyElement;

		private int useLength;

		public int Length => nativeLength;

		public int ChunkCount => useChunkList.Count;

		public int Count
		{
			get
			{
				global::System.Collections.Generic.List<global::MagicaCloth.ChunkData>.Enumerator enumerator = useChunkList.GetEnumerator();
				int num = 0;
				try
				{
					while (enumerator.MoveNext())
					{
						num += enumerator.Current.dataLength;
					}
					return num;
				}
				finally
				{
					enumerator.Dispose();
				}
			}
		}

		public unsafe T this[int index]
		{
			get
			{
				return System.Runtime.CompilerServices.Unsafe.Read<T>((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray0) + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>());
			}
			set
			{
				System.Runtime.CompilerServices.Unsafe.Write((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray0) + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>(), value);
			}
		}

		public FixedChunkNativeArray()
		{
			int length = initLength;
			global::Unity.Collections.NativeArray<T> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<T>(length, global::Unity.Collections.Allocator.Persistent);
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
			global::System.Collections.Generic.List<global::MagicaCloth.ChunkData> list = emptyChunkList;
			nativeLength = 0;
			useLength = 0;
			list.Clear();
			useChunkList.Clear();
		}

		public void SetEmptyElement(T empty)
		{
			emptyElement = empty;
		}

		public ChunkData AddChunk(int length)
		{
			global::System.Collections.Generic.List<global::MagicaCloth.ChunkData> list = emptyChunkList;
			int num = 0;
			int num3;
			int dataLength;
			int startIndex2;
			int chunkNo2;
			while (true)
			{
				if (num < list.Count)
				{
					ChunkData chunkData = list[num];
					if (chunkData.dataLength < length)
					{
						list = emptyChunkList;
						num++;
						continue;
					}
					if (chunkData.dataLength - length >= 1)
					{
						int num2 = chunkSeed;
						global::System.Collections.Generic.List<global::MagicaCloth.ChunkData> list2 = emptyChunkList;
						chunkSeed = num2 + 1;
						list2[num] = new ChunkData
						{
							chunkNo = num2 + 1,
							startIndex = chunkData.startIndex + length,
							dataLength = chunkData.dataLength - length
						};
					}
					else
					{
						emptyChunkList.RemoveAt(num);
					}
					useChunkList.Add(new ChunkData
					{
						chunkNo = chunkData.chunkNo,
						startIndex = chunkData.startIndex,
						dataLength = length,
						useLength = chunkData.useLength
					});
					int chunkNo = chunkData.chunkNo;
					int startIndex = chunkData.startIndex;
					num3 = chunkData.useLength;
					dataLength = length;
					startIndex2 = startIndex;
					chunkNo2 = chunkNo;
					break;
				}
				int num4 = chunkSeed;
				global::System.Collections.Generic.List<global::MagicaCloth.ChunkData> list3 = useChunkList;
				chunkSeed = num4 + 1;
				startIndex2 = useLength;
				list3.Add(new ChunkData
				{
					chunkNo = num4 + 1,
					startIndex = useLength,
					dataLength = length
				});
				int num5 = useLength;
				int num6 = ((global::Unity.Collections.NativeArray<T>)nativeArray0).Length;
				useLength = num5 + length;
				if (num6 >= num5 + length)
				{
					chunkNo2 = num4 + 1;
					dataLength = length;
					num3 = 0;
					break;
				}
				while (((num6 >= 4096) ? 4096 : num6) + num6 < num5 + length)
				{
					num6 = ((num6 >= 4096) ? 4096 : num6) + num6;
				}
				global::Unity.Collections.NativeArray<T> nativeArray = default;
				nativeArray = new global::Unity.Collections.NativeArray<T>(((num6 >= 4096) ? 4096 : num6) + num6, global::Unity.Collections.Allocator.Persistent);
				NativeArrayExtension.CopyFromFast(nativeArray: nativeArray, array: nativeArray0);
				nativeArray0.Dispose();
				nativeArray0 = nativeArray;
				nativeLength = ((global::Unity.Collections.NativeArray<T>)nativeArray0).Length;
				chunkNo2 = num4 + 1;
				dataLength = length;
				num3 = 0;
				break;
			}
			return new ChunkData
			{
				chunkNo = chunkNo2,
				startIndex = startIndex2,
				dataLength = dataLength,
				useLength = num3
			};
		}

		public unsafe ChunkData Add(T data)
		{
			ChunkData result = AddChunk(1);
			System.Runtime.CompilerServices.Unsafe.Write((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray0) + (result.startIndex & 0x1FFFFFFFFFFFFFFFL) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>(), data);
			return result;
		}

		public void RemoveChunk(int chunkNo)
		{
			global::System.Collections.Generic.List<global::MagicaCloth.ChunkData> list = useChunkList;
			int num = 0;
			while (true)
			{
				if (num >= list.Count)
				{
					return;
				}
				if (list[num].chunkNo == chunkNo)
				{
					break;
				}
				list = useChunkList;
				num++;
			}
			ChunkData chunkData = useChunkList[num];
			useChunkList.RemoveAt(num);
			nativeArray0.SetValue(value: emptyElement, startIndex: chunkData.startIndex, count: chunkData.dataLength);
			global::System.Collections.Generic.List<global::MagicaCloth.ChunkData> list2 = emptyChunkList;
			int startIndex = chunkData.startIndex;
			int dataLength = chunkData.dataLength;
			int chunkNo2 = chunkData.chunkNo;
			int num2 = chunkData.useLength;
			int num3 = 0;
			int num4 = num2;
			int chunkNo3 = chunkNo2;
			int num5 = dataLength;
			int num6 = startIndex;
			while (num3 < list2.Count)
			{
				ChunkData chunkData2 = list2[num3];
				if (chunkData2.startIndex + chunkData2.dataLength != num6)
				{
					if (num6 + num5 != chunkData2.startIndex)
					{
						list2 = emptyChunkList;
						num3++;
						continue;
					}
					emptyChunkList.RemoveAt(num3);
					list2 = emptyChunkList;
					if (list2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					num5 = chunkData2.dataLength + num5;
					continue;
				}
				emptyChunkList.RemoveAt(num3);
				list2 = emptyChunkList;
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int startIndex2 = chunkData2.startIndex;
				int num7 = chunkData2.dataLength + num5;
				int chunkNo4 = chunkData2.chunkNo;
				num4 = chunkData2.useLength;
				chunkNo3 = chunkNo4;
				num5 = num7;
				num6 = startIndex2;
			}
			list2.Add(new ChunkData
			{
				chunkNo = chunkNo3,
				startIndex = num6,
				dataLength = num5,
				useLength = num4
			});
		}

		public void RemoveChunk(ChunkData chunk)
		{
			ChunkData chunkData = chunk;
			if (chunkData.IsValid())
			{
				RemoveChunk(chunkData.chunkNo);
			}
		}

		public void Fill(ChunkData chunk, T data)
		{
			nativeArray0.SetValue(chunk.startIndex, chunk.dataLength, data);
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

		public unsafe void SwapBuffer()
		{
			global::Unity.Collections.NativeArray<T> nativeArray = nativeArray1;
			nativeArray1 = nativeArray0;
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) != null)
			{
				int length = ((global::Unity.Collections.NativeArray<T>)nativeArray0).Length;
				if (nativeArray.Length == length)
				{
					goto IL_00cd;
				}
				nativeArray.Dispose();
			}
			nativeArray = new global::Unity.Collections.NativeArray<T>(((global::Unity.Collections.NativeArray<T>)nativeArray0).Length, global::Unity.Collections.Allocator.Persistent, global::Unity.Collections.NativeArrayOptions.UninitializedMemory);
			NativeArrayExtension.CopyFromFast(nativeArray: nativeArray, array: nativeArray0);
			IL_00cd:
			nativeArray0 = nativeArray;
		}

		public override string ToString()
		{
			int num = nativeLength;
			string text = string.Concat(string.Concat(string.Concat(string.Empty + "nativeList length=" + num + "\n", "use chunk count=", ChunkCount.ToString(), "\n"), "empty chunk count=", emptyChunkList.Count.ToString(), "\n"), "<< use chunks >>\n");
			foreach (ChunkData useChunk in useChunkList)
			{
				text += useChunk.ToString();
			}
			string text2 = text + "<< empty chunks >>\n";
			foreach (ChunkData emptyChunk in emptyChunkList)
			{
				text2 += emptyChunk.ToString();
			}
			return text2;
		}
	}
}
