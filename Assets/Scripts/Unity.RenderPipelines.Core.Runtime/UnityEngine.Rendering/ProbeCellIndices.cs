using System;
using ReSekai.Decompiler;

namespace UnityEngine.Rendering
{
	internal class ProbeCellIndices
	{
		internal struct IndexMetaData
		{
			private static uint[] s_PackedValues = new uint[3];

			internal global::UnityEngine.Vector3Int minLocalIdx;

			internal global::UnityEngine.Vector3Int maxLocalIdx;

			internal int firstChunkIndex;

			internal int minSubdiv;

			internal void Pack(out uint[] vals)
			{
				vals = s_PackedValues;
				uint[] array = vals;
				long num = 0L;
				int num2;
				while (true)
				{
					num2 = array.Length;
					array[(nint)num] = 0u;
					if (num + 1L == 3L)
					{
						break;
					}
					num++;
				}
				int num3 = firstChunkIndex;
				array[0] = (uint)(num3 & 0x1FFFFFFF);
				array[0] = (uint)((num3 & 0x1FFFFFFF) | ((minSubdiv & 7) << 29));
				if (num2 == 1)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[1] = (array[1] = (array[1] = (uint)(((global::UnityEngine.Vector3Int)minLocalIdx).x & 0x3FF)) | (uint)((((global::UnityEngine.Vector3Int)minLocalIdx).y & 0x3FF) << 10)) | (uint)((((global::UnityEngine.Vector3Int)minLocalIdx).z & 0x3FF) << 20);
				array[2] = (array[2] = (array[2] = (uint)(((global::UnityEngine.Vector3Int)maxLocalIdx).x & 0x3FF)) | (uint)((((global::UnityEngine.Vector3Int)maxLocalIdx).y & 0x3FF) << 10)) | (uint)((((global::UnityEngine.Vector3Int)maxLocalIdx).z & 0x3FF) << 20);
			}
		}

		private const int kUintPerEntry = 3;

		private global::UnityEngine.ComputeBuffer m_IndexOfIndicesBuffer;

		private uint[] m_IndexOfIndicesData;

		private global::UnityEngine.Vector3Int m_CellCount;

		private global::UnityEngine.Vector3Int m_CellMin;

		private int m_CellSizeInMinBricks;

		private bool m_NeedUpdateComputeBuffer;

		internal int estimatedVMemCost { get; private set; }

		internal global::UnityEngine.Vector3Int GetCellIndexDimension()
		{
			return m_CellCount;
		}

		internal global::UnityEngine.Vector3Int GetCellMinPosition()
		{
			return m_CellMin;
		}

		private int GetFlatIndex(global::UnityEngine.Vector3Int normalizedPos)
		{
			int x = ((global::UnityEngine.Vector3Int)m_CellCount).x;
			int y = ((global::UnityEngine.Vector3Int)m_CellCount).y;
			return normalizedPos.x + (normalizedPos.y + y * normalizedPos.z) * x;
		}

		internal ProbeCellIndices(global::UnityEngine.Vector3Int cellMin, global::UnityEngine.Vector3Int cellMax, int cellSizeInMinBricks)
		{
			int z = global::UnityEngine.Vector3Int.one.z;
			int x = global::UnityEngine.Vector3Int.one.x;
			int y = global::UnityEngine.Vector3Int.one.y;
			m_CellMin = cellMin;
			m_CellSizeInMinBricks = cellSizeInMinBricks;
			m_CellCount = new global::UnityEngine.Vector3Int(x + cellMax.x - cellMin.x, y + cellMax.y - cellMin.y, z + (cellMax.z - cellMin.z));
			m_IndexOfIndicesBuffer = new global::UnityEngine.ComputeBuffer((z + (cellMax.z - cellMin.z)) * (x + cellMax.x - cellMin.x) * (y + cellMax.y - cellMin.y), 12);
			m_IndexOfIndicesData = new uint[(z + (cellMax.z - cellMin.z)) * (x + cellMax.x - cellMin.x) * (y + cellMax.y - cellMin.y) + ((((((((z & 0x7FFFFFFF) + (((cellMax.z & 0x7FFFFFFF) - (cellMin.z & 0x7FFFFFFF)) & 0x7FFFFFFF)) & 0x7FFFFFFF) * (((((x & 0x7FFFFFFF) + (cellMax.x & 0x7FFFFFFF)) & 0x7FFFFFFF) - (cellMin.x & 0x7FFFFFFF)) & 0x7FFFFFFF)) & 0x7FFFFFFF) * (((((y & 0x7FFFFFFF) + (cellMax.y & 0x7FFFFFFF)) & 0x7FFFFFFF) - (cellMin.y & 0x7FFFFFFF)) & 0x7FFFFFFF)) & 0x7FFFFFFF) << 1)];
			m_NeedUpdateComputeBuffer = false;
			estimatedVMemCost = (((((((((z & 0x3FFFFFFF) + (((cellMax.z & 0x3FFFFFFF) - (cellMin.z & 0x3FFFFFFF)) & 0x3FFFFFFF)) & 0x3FFFFFFF) * (((((x & 0x3FFFFFFF) + (cellMax.x & 0x3FFFFFFF)) & 0x3FFFFFFF) - (cellMin.x & 0x3FFFFFFF)) & 0x3FFFFFFF)) & 0x3FFFFFFF) * (((((y & 0x3FFFFFFF) + (cellMax.y & 0x3FFFFFFF)) & 0x3FFFFFFF) - (cellMin.y & 0x3FFFFFFF)) & 0x3FFFFFFF)) & 0x3FFFFFFF) + ((((((((z & 0x1FFFFFFF) + (((cellMax.z & 0x1FFFFFFF) - (cellMin.z & 0x1FFFFFFF)) & 0x1FFFFFFF)) & 0x1FFFFFFF) * (((((x & 0x1FFFFFFF) + (cellMax.x & 0x1FFFFFFF)) & 0x1FFFFFFF) - (cellMin.x & 0x1FFFFFFF)) & 0x1FFFFFFF)) & 0x1FFFFFFF) * (((((y & 0x1FFFFFFF) + (cellMax.y & 0x1FFFFFFF)) & 0x1FFFFFFF) - (cellMin.y & 0x1FFFFFFF)) & 0x1FFFFFFF)) & 0x1FFFFFFF) << 1)) & 0x3FFFFFFF) << 2;
		}

		internal int GetFlatIdxForCell(global::UnityEngine.Vector3Int cellPosition)
		{
			int x = ((global::UnityEngine.Vector3Int)m_CellMin).x;
			int y = ((global::UnityEngine.Vector3Int)m_CellMin).y;
			int z = ((global::UnityEngine.Vector3Int)m_CellMin).z;
			int x2 = ((global::UnityEngine.Vector3Int)m_CellCount).x;
			int y2 = ((global::UnityEngine.Vector3Int)m_CellCount).y;
			return cellPosition.x - x + (cellPosition.y - y + y2 * (cellPosition.z - z)) * x2;
		}

		internal void UpdateCell(int cellFlatIdx, ProbeBrickIndex.CellIndexUpdateInfo cellUpdateInfo)
		{
			int num = cellFlatIdx + ((cellFlatIdx & 0x7FFFFFFF) << 1);
			float num2 = global::ReSekai.Decompiler.NativeImports.powf(3f, cellUpdateInfo.minSubdivInCell);
			IndexMetaData indexMetaData = default;
			int num3 = ((global::UnityEngine.Vector3Int)cellUpdateInfo.minValidBrickIndexForCellAtMaxRes).x;
			int num4;
			if (num2 == float.PositiveInfinity)
			{
				num4 = int.MinValue;
			}
			else
			{
				float num5 = num2;
				num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			int num6 = num4;
			int num7 = num3;
			int x = num6 switch
			{
				0 => 0, 
				-1 => -num7, 
				_ => num7 / num6, 
			};
			int num8 = ((global::UnityEngine.Vector3Int)cellUpdateInfo.minValidBrickIndexForCellAtMaxRes).y;
			int num9;
			if (num2 == float.PositiveInfinity)
			{
				num9 = int.MinValue;
			}
			else
			{
				float num10 = num2;
				num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
			}
			int num11 = num9;
			int num12 = num8;
			int y = num11 switch
			{
				0 => 0, 
				-1 => -num12, 
				_ => num12 / num11, 
			};
			int num13 = ((global::UnityEngine.Vector3Int)cellUpdateInfo.minValidBrickIndexForCellAtMaxRes).z;
			int num14;
			if (num2 == float.PositiveInfinity)
			{
				num14 = int.MinValue;
			}
			else
			{
				float num15 = num2;
				num14 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
			}
			int num16 = num14;
			int num17 = num13;
			indexMetaData.minLocalIdx = new global::UnityEngine.Vector3Int(x, y, num16 switch
			{
				0 => 0, 
				-1 => -num17, 
				_ => num17 / num16, 
			});
			int num18 = ((global::UnityEngine.Vector3Int)cellUpdateInfo.maxValidBrickIndexForCellAtMaxResPlusOne).x;
			int num19;
			if (num2 == float.PositiveInfinity)
			{
				num19 = int.MinValue;
			}
			else
			{
				float num20 = num2;
				num19 = ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0);
			}
			int num21 = num19;
			int num22 = num18;
			int x2 = num21 switch
			{
				0 => 0, 
				-1 => -num22, 
				_ => num22 / num21, 
			};
			int num23 = ((global::UnityEngine.Vector3Int)cellUpdateInfo.maxValidBrickIndexForCellAtMaxResPlusOne).y;
			int num24;
			if (num2 == float.PositiveInfinity)
			{
				num24 = int.MinValue;
			}
			else
			{
				float num25 = num2;
				num24 = ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0);
			}
			int num26 = num24;
			int num27 = num23;
			int y2 = num26 switch
			{
				0 => 0, 
				-1 => -num27, 
				_ => num27 / num26, 
			};
			int num28 = ((global::UnityEngine.Vector3Int)cellUpdateInfo.maxValidBrickIndexForCellAtMaxResPlusOne).z;
			int num29;
			if (num2 == float.PositiveInfinity)
			{
				num29 = int.MinValue;
			}
			else
			{
				float num30 = num2;
				num29 = ((num30 == num30) ? ((!(num30 < 2.1474836E+09f)) ? int.MaxValue : ((num30 > -2.1474836E+09f) ? ((int)num30) : int.MinValue)) : 0);
			}
			int num31 = num29;
			int num32 = num28;
			indexMetaData.maxLocalIdx = new global::UnityEngine.Vector3Int(x2, y2, num31 switch
			{
				0 => 0, 
				-1 => -num32, 
				_ => num32 / num31, 
			});
			indexMetaData.firstChunkIndex = cellUpdateInfo.firstChunkIndex;
			indexMetaData.minSubdiv = cellUpdateInfo.minSubdivInCell;
			((IndexMetaData)indexMetaData).Pack(out var vals);
			uint[] indexOfIndicesData = m_IndexOfIndicesData;
			int num33 = vals.Length;
			long num34 = 0L;
			int num35 = num;
			while (true)
			{
				int num36 = cellFlatIdx + ((cellFlatIdx & 0x7FFFFFFF) << 1);
				if ((uint)num34 >= (uint)num33)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)((uint)num36 + num34) >= (uint)indexOfIndicesData.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				indexOfIndicesData[num35] = vals[(nint)num34];
				if (num34 + 1L == 3L)
				{
					break;
				}
				num34++;
				num35++;
			}
			m_NeedUpdateComputeBuffer = true;
		}

		internal void MarkCellAsUnloaded(int cellFlatIdx)
		{
			int num = cellFlatIdx + ((cellFlatIdx & 0x7FFFFFFF) << 1);
			uint[] indexOfIndicesData = m_IndexOfIndicesData;
			int num2 = indexOfIndicesData.Length;
			long num3 = 0L;
			int num4 = num;
			while (true)
			{
				if ((uint)((uint)(cellFlatIdx + ((cellFlatIdx & 0x7FFFFFFF) << 1)) + num3) >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				indexOfIndicesData[num4] = uint.MaxValue;
				if (num3 + 1L == 3L)
				{
					break;
				}
				num3++;
				num4++;
			}
			m_NeedUpdateComputeBuffer = true;
		}

		internal void PushComputeData()
		{
			m_IndexOfIndicesBuffer.SetData(m_IndexOfIndicesData);
			m_NeedUpdateComputeBuffer = false;
		}

		internal void GetRuntimeResources(ref ProbeReferenceVolume.RuntimeResources rr)
		{
			if (m_NeedUpdateComputeBuffer)
			{
				PushComputeData();
			}
			rr.cellIndices = m_IndexOfIndicesBuffer;
		}

		internal void Cleanup()
		{
			CoreUtils.SafeRelease(m_IndexOfIndicesBuffer);
			m_IndexOfIndicesBuffer = null;
		}
	}
}
