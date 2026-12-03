using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace MagicaCloth
{
	public class FixedMultiNativeList<T> : global::System.IDisposable where T : struct
	{
		private global::Unity.Collections.NativeArray<T> nativeArray;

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

		public unsafe T this[int index] => System.Runtime.CompilerServices.Unsafe.Read<T>((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>());

		public FixedMultiNativeList()
		{
			int length = initLength;
			global::Unity.Collections.NativeArray<T> nativeArray = default;
			nativeArray = new global::Unity.Collections.NativeArray<T>(length, global::Unity.Collections.Allocator.Persistent);
			useLength = 0;
			this.nativeArray = nativeArray;
			nativeLength = ((global::Unity.Collections.NativeArray<T>)this.nativeArray).Length;
		}

		public unsafe void Dispose()
		{
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) != null)
			{
				nativeArray.Dispose();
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
				int num6 = ((global::Unity.Collections.NativeArray<T>)this.nativeArray).Length;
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
				NativeArrayExtension.CopyFromFast(nativeArray: nativeArray, array: this.nativeArray);
				this.nativeArray.Dispose();
				this.nativeArray = nativeArray;
				nativeLength = ((global::Unity.Collections.NativeArray<T>)this.nativeArray).Length;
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
			nativeArray.SetValue(value: emptyElement, startIndex: chunkData.startIndex, count: chunkData.dataLength);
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
			RemoveChunk(chunk.chunkNo);
		}

		public unsafe ChunkData AddData(ChunkData chunk, T data)
		{
			int num;
			int dataLength2;
			int startIndex3;
			int chunkNo2;
			int num2;
			if (chunk.useLength != chunk.dataLength)
			{
				int startIndex = chunk.startIndex;
				int chunkNo = chunk.chunkNo;
				int startIndex2 = chunk.startIndex;
				int dataLength = chunk.dataLength;
				num = chunk.useLength;
				dataLength2 = dataLength;
				startIndex3 = startIndex2;
				chunkNo2 = chunkNo;
				num2 = startIndex;
			}
			else
			{
				ChunkData chunkData = AddChunk(((chunk.useLength >= 4096) ? 4096 : chunk.useLength) + chunk.useLength);
				nativeArray.CopyBlock(chunk.startIndex, chunkData.startIndex, chunk.useLength);
				RemoveChunk(chunk.chunkNo);
				int startIndex4 = chunkData.startIndex;
				int chunkNo3 = chunkData.chunkNo;
				int startIndex5 = chunkData.startIndex;
				int dataLength3 = chunkData.dataLength;
				num = chunk.useLength;
				dataLength2 = dataLength3;
				startIndex3 = startIndex5;
				chunkNo2 = chunkNo3;
				num2 = startIndex4;
			}
			System.Runtime.CompilerServices.Unsafe.Write((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + ((num2 + chunk.useLength) & 0x3FFFFFFFFFFFFFFFL) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>(), data);
			return new ChunkData
			{
				chunkNo = chunkNo2,
				startIndex = startIndex3,
				dataLength = dataLength2,
				useLength = num + 1
			};
		}

		public unsafe ChunkData RemoveData(ChunkData chunk, T data)
		{
			//IL_00cd: Expected I4, but got VT
			//IL_025d: Expected VT, but got I4
			int num;
			int dataLength2;
			if (chunk.useLength < 1)
			{
				int dataLength = chunk.dataLength;
				num = chunk.useLength;
				dataLength2 = dataLength;
				return new ChunkData
				{
					chunkNo = chunk.chunkNo,
					startIndex = chunk.startIndex,
					dataLength = dataLength2,
					useLength = num
				};
			}
			int num2 = chunk.useLength;
			num = chunk.useLength;
			int num3 = num2;
			T val = data;
			int num4 = 0;
			while (true)
			{
				object obj = System.Runtime.CompilerServices.Unsafe.Read<T>((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + ((chunk.startIndex + num4) & 0x3FFFFFFFFFFFFFFFL) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>());
				int num5 = (int)(object)val;
				if (num5.Equals(obj))
				{
					if (num4 < num3 + -1)
					{
						void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray);
						T val2 = System.Runtime.CompilerServices.Unsafe.Read<T>((byte*)unsafeBufferPointerWithoutChecks + ((num3 + chunk.startIndex + -1) & 0x3FFFFFFFFFFFFFFFL) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>());
						System.Runtime.CompilerServices.Unsafe.Write((byte*)unsafeBufferPointerWithoutChecks + ((chunk.startIndex + num4) & 0x3FFFFFFFFFFFFFFFL) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>(), val2);
						T val3 = emptyElement;
						System.Runtime.CompilerServices.Unsafe.Write((byte*)unsafeBufferPointerWithoutChecks + ((num3 + chunk.startIndex + -1) & 0x3FFFFFFFFFFFFFFFL) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>(), val3);
					}
					num = num3 + -1;
				}
				if (num4 + 1 >= num)
				{
					break;
				}
				num4++;
				val = (T)(object)num5;
				num3 = num;
			}
			dataLength2 = chunk.dataLength;
			return new ChunkData
			{
				chunkNo = chunk.chunkNo,
				startIndex = chunk.startIndex,
				dataLength = dataLength2,
				useLength = num
			};
		}

		public ChunkData ClearData(ChunkData chunk)
		{
			NativeArrayExtension.SetValue(nativeArray: nativeArray, startIndex: chunk.startIndex, count: chunk.dataLength, value: emptyElement);
			return new ChunkData
			{
				chunkNo = chunk.chunkNo,
				startIndex = chunk.startIndex,
				dataLength = chunk.dataLength
			};
		}

		public unsafe void Process(ChunkData chunk, global::System.Action<T> act)
		{
			if (chunk.useLength < 1)
			{
				return;
			}
			int startIndex = chunk.startIndex;
			int num = chunk.useLength;
			int num2 = startIndex;
			while (true)
			{
				act(System.Runtime.CompilerServices.Unsafe.Read<T>((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + (num2 & 0x3FFFFFFFFFFFFFFFL) * (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<T>()));
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public global::Unity.Collections.NativeArray<T> ToJobArray()
		{
			return nativeArray;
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
