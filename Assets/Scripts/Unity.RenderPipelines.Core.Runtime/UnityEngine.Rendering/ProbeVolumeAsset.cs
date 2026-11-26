using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.Rendering
{
	[global::UnityEngine.PreferBinarySerialization]
	internal class ProbeVolumeAsset : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		internal enum AssetVersion
		{
			First = 0,
			AddProbeVolumesAtlasEncodingModes = 1,
			PV2 = 2,
			ChunkBasedIndex = 3,
			BinaryRuntimeDebugSplit = 4,
			BinaryTextureData = 5,
			Max = 6,
			Current = BinaryTextureData
		}

		[global::System.SerializableAttribute]
		internal struct CellCounts
		{
			public int bricksCount;

			public int probesCount;

			public int offsetsCount;

			public int chunksCount;

			public void Add(CellCounts o)
			{
				CellCounts cellCounts = this;
				this = new CellCounts
				{
					bricksCount = cellCounts.bricksCount + o.bricksCount,
					probesCount = cellCounts.probesCount + o.probesCount,
					offsetsCount = cellCounts.offsetsCount + o.offsetsCount,
					chunksCount = cellCounts.chunksCount + o.chunksCount
				};
			}
		}

		[global::UnityEngine.SerializeField]
		protected internal int m_Version = 5;

		[global::UnityEngine.SerializeField]
		internal ProbeReferenceVolume.Cell[] cells;

		[global::UnityEngine.SerializeField]
		internal CellCounts[] cellCounts;

		[global::UnityEngine.SerializeField]
		internal CellCounts totalCellCounts;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.Vector3Int maxCellPosition;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.Vector3Int minCellPosition;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.Bounds globalBounds;

		[global::UnityEngine.SerializeField]
		internal ProbeVolumeSHBands bands;

		[global::UnityEngine.SerializeField]
		internal int chunkSizeInBricks;

		[global::UnityEngine.SerializeField]
		private string m_AssetFullPath = "UNINITIALIZED!";

		[global::UnityEngine.SerializeField]
		internal int cellSizeInBricks;

		[global::UnityEngine.SerializeField]
		internal int simplificationLevels;

		[global::UnityEngine.SerializeField]
		internal float minDistanceBetweenProbes;

		public int Version => m_Version;

		internal int maxSubdivision => simplificationLevels + 1;

		internal float minBrickSize
		{
			get
			{
				float num = minDistanceBetweenProbes * 3f;
				float num2 = 0.01f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3)))));
			}
		}

		internal bool CompatibleWith(ProbeVolumeAsset otherAsset)
		{
			if (simplificationLevels == otherAsset.simplificationLevels)
			{
				float num = minDistanceBetweenProbes;
				float num2 = otherAsset.minDistanceBetweenProbes;
				float num3 = num * 3f;
				float num4 = 0.01f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				float num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 > num4)) ? num4 : num5))))));
				float num9 = num2 * 3f;
				float num10 = 0.01f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				if (num8 != ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 > num10)) ? num10 : num11)))))))
				{
					return false;
				}
				if (cellSizeInBricks != otherAsset.cellSizeInBricks)
				{
					return false;
				}
				return chunkSizeInBricks == otherAsset.chunkSizeInBricks;
			}
			return false;
		}

		internal bool IsInvalid()
		{
			if (((global::UnityEngine.Vector3Int)maxCellPosition).x >= ((global::UnityEngine.Vector3Int)minCellPosition).x)
			{
				if (((global::UnityEngine.Vector3Int)maxCellPosition).y < ((global::UnityEngine.Vector3Int)minCellPosition).y)
				{
					return true;
				}
				return ((global::UnityEngine.Vector3Int)maxCellPosition).z < ((global::UnityEngine.Vector3Int)minCellPosition).z;
			}
			return true;
		}

		public string GetSerializedFullPath()
		{
			return m_AssetFullPath;
		}

		private static int AlignUp16(int count)
		{
			return ((count != (int)((uint)((count >= 0) ? count : (count + 15)) >> 4 << 4)) ? (16 - (count - (int)((uint)((count >= 0) ? count : (count + 15)) >> 4 << 4))) : 0) + count;
		}

		private global::Unity.Collections.NativeArray<T> GetSubArray<T>(global::Unity.Collections.NativeArray<byte> input, int count, ref int offset) where T : struct
		{
			int num = offset;
			global::Unity.Collections.NativeArray<T> result;
			if (num + count > input.Length)
			{
				result = default;
			}
			else
			{
				result = ((global::Unity.Collections.NativeArray<byte>)input).GetSubArray(num, count).Reinterpret<T>(0);
				offset = AlignUp16(offset + count);
			}
			return result;
		}

		internal unsafe bool ResolveSharedCellData(global::UnityEngine.TextAsset cellSharedDataAsset, global::UnityEngine.TextAsset cellSupportDataAsset)
		{
			if (cellSharedDataAsset == null)
			{
				return false;
			}
			int num = chunkSizeInBricks;
			int count = ((num & 0x3FFFFFF) << 6) * totalCellCounts.chunksCount;
			global::Unity.Collections.NativeArray<byte> data = cellSharedDataAsset.GetData<byte>();
			int bricksCount = totalCellCounts.bricksCount;
			int offset = 0;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.ProbeBrickIndex.Brick> subArray = GetSubArray<ProbeBrickIndex.Brick>(data, bricksCount, ref offset);
			global::Unity.Collections.NativeArray<byte> subArray2 = GetSubArray<byte>(data, count, ref offset);
			if (offset != ((data.Length != (int)((uint)((data.Length >= 0) ? data.Length : (data.Length + 15)) >> 4 << 4)) ? (16 - (data.Length - (int)((uint)((data.Length >= 0) ? data.Length : (data.Length + 15)) >> 4 << 4))) : 0) + data.Length)
			{
				return false;
			}
			global::Unity.Collections.NativeArray<float> nativeArray;
			global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> nativeArray2;
			global::Unity.Collections.NativeArray<float> nativeArray3;
			global::Unity.Collections.NativeArray<global::UnityEngine.Vector3> nativeArray4;
			int num2;
			if ((bool)cellSupportDataAsset)
			{
				global::Unity.Collections.NativeArray<byte> data2 = cellSupportDataAsset.GetData<byte>();
				if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(data2) == null)
				{
					nativeArray = default;
					nativeArray2 = default;
					nativeArray3 = default;
					nativeArray4 = default;
					num2 = 0;
				}
				else
				{
					int offset2 = 0;
					nativeArray4 = GetSubArray<global::UnityEngine.Vector3>(data2, count, ref offset2);
					nativeArray3 = GetSubArray<float>(data2, count, ref offset2);
					nativeArray = GetSubArray<float>(data2, count, ref offset2);
					nativeArray2 = GetSubArray<global::UnityEngine.Vector3>(data2, count, ref offset2);
					if (offset2 != ((data2.Length != (int)((uint)((data2.Length >= 0) ? data2.Length : (data2.Length + 15)) >> 4 << 4)) ? (16 - (data2.Length - (int)((uint)((data2.Length >= 0) ? data2.Length : (data2.Length + 15)) >> 4 << 4))) : 0) + data2.Length)
					{
						return false;
					}
					num2 = 1;
				}
			}
			else
			{
				nativeArray = default;
				nativeArray2 = default;
				nativeArray3 = default;
				nativeArray4 = default;
				num2 = 0;
			}
			ProbeReferenceVolume.Cell[] array = cells;
			int num3 = 0;
			long num4 = 0L;
			int num5 = 0;
			int num6 = 0;
			while (true)
			{
				int num7 = array.Length;
				if (num3 >= num7)
				{
					break;
				}
				int num8 = (num & 0x3FFFFFF) << 6;
				int start = num6 * num8;
				if ((uint)num3 >= (uint)num7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				CellCounts[] array2 = cellCounts;
				if ((uint)num3 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				ProbeReferenceVolume.Cell cell = array[(nint)num4];
				int bricksCount2 = array2[(nint)num4].bricksCount;
				int chunksCount = array2[(nint)num4].chunksCount;
				int length = num8 * chunksCount;
				cell.bricks = subArray.GetSubArray(num5, bricksCount2);
				cell.validityNeighMaskData = subArray2.GetSubArray(start, length);
				if (num2 != 0)
				{
					cell.probePositions = nativeArray4.GetSubArray(start, length);
					cell.touchupVolumeInteraction = nativeArray3.GetSubArray(start, length);
					cell.offsetVectors = nativeArray2.GetSubArray(start, length);
					cell.validity = nativeArray.GetSubArray(start, length);
				}
				array = cells;
				num3++;
				num4++;
				num5 += bricksCount2;
				num6 += chunksCount;
			}
			return true;
		}

		internal bool ResolvePerScenarioCellData(global::UnityEngine.TextAsset cellDataAsset, global::UnityEngine.TextAsset cellOptionalDataAsset, int stateIndex)
		{
			if (!(cellDataAsset == null))
			{
				int num = chunkSizeInBricks * 256;
				int count = totalCellCounts.chunksCount * num;
				global::Unity.Collections.NativeArray<byte> data = cellDataAsset.GetData<byte>();
				int offset = 0;
				global::Unity.Collections.NativeArray<ushort> subArray = GetSubArray<ushort>(data, count, ref offset);
				global::Unity.Collections.NativeArray<byte> subArray2 = GetSubArray<byte>(data, count, ref offset);
				global::Unity.Collections.NativeArray<byte> subArray3 = GetSubArray<byte>(data, count, ref offset);
				if (AlignUp16(data.Length) == offset)
				{
					bool flag = cellOptionalDataAsset;
					global::Unity.Collections.NativeArray<byte> input = default;
					if (flag)
					{
						input = cellOptionalDataAsset.GetData<byte>();
					}
					bool isCreated = input.IsCreated;
					offset = 0;
					global::Unity.Collections.NativeArray<byte> subArray4 = GetSubArray<byte>(input, count, ref offset);
					global::Unity.Collections.NativeArray<byte> subArray5 = GetSubArray<byte>(input, count, ref offset);
					global::Unity.Collections.NativeArray<byte> subArray6 = GetSubArray<byte>(input, count, ref offset);
					global::Unity.Collections.NativeArray<byte> subArray7 = GetSubArray<byte>(input, count, ref offset);
					if (!isCreated || AlignUp16(input.Length) == offset)
					{
						int num2 = 0;
						int num3 = 0;
						while (num2 < cells.Length)
						{
							int chunksCount = cellCounts[num2].chunksCount;
							ProbeReferenceVolume.Cell.PerScenarioData perScenarioData = default;
							int start = num3 * num;
							int length = chunksCount * num;
							perScenarioData.shL0L1RxData = subArray.GetSubArray(start, length);
							perScenarioData.shL1GL1RyData = subArray2.GetSubArray(start, length);
							perScenarioData.shL1BL1RzData = subArray3.GetSubArray(start, length);
							if (isCreated)
							{
								perScenarioData.shL2Data_0 = subArray4.GetSubArray(start, length);
								perScenarioData.shL2Data_1 = subArray5.GetSubArray(start, length);
								perScenarioData.shL2Data_2 = subArray6.GetSubArray(start, length);
								perScenarioData.shL2Data_3 = subArray7.GetSubArray(start, length);
							}
							if (stateIndex == 0)
							{
								cells[num2].scenario0 = perScenarioData;
							}
							else
							{
								cells[num2].scenario1 = perScenarioData;
							}
							num2++;
							num3 += chunksCount;
						}
						return true;
					}
				}
			}
			return false;
		}
	}
}
