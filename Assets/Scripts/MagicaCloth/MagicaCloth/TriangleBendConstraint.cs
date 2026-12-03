using System;
using ReSekai.Decompiler;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class TriangleBendConstraint : PhysicsManagerConstraint
	{
		[global::System.SerializableAttribute]
		public struct TriangleBendData
		{
			public int vindex0;

			public int vindex1;

			public int vindex2;

			public int vindex3;

			public float restAngle;

			public float direction;

			public float depth;

			public int writeIndex0;

			public int writeIndex1;

			public int writeIndex2;

			public int writeIndex3;

			public bool IsValid()
			{
				if (vindex0 >= 1)
				{
					return vindex1 > 0;
				}
				return false;
			}

			public bool IsPositionBend()
			{
				return (uint)vindex3 >> 31 != 0;
			}
		}

		public struct TriangleBendGroupData
		{
			public int teamId;

			public int active;

			public int algorithm;

			public CurveParam stiffness;

			public ChunkData dataChunk;

			public ChunkData groupIndexChunk;

			public ChunkData refDataChunk;

			public ChunkData writeDataChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct TriangleBendCalcJob : global::Unity.Jobs.IJobParallelFor
		{
			public float updatePower;

			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleBendConstraint.TriangleBendGroupData> triangleBendGroupDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleBendConstraint.TriangleBendData> triangleBendList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<short> groupIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> writeBuffer;

			public unsafe void Execute(int index)
			{
				TriangleBendData* ptr = (TriangleBendData*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(triangleBendList) + index * (uint)sizeof(TriangleBendData));
				int vindex = ptr->vindex0;
				if (vindex < 1)
				{
					return;
				}
				int vindex2 = ptr->vindex1;
				if (vindex2 < 1)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupIndexList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(triangleBendGroupDataList);
				int vindex3 = ptr->vindex2;
				int vindex4 = ptr->vindex3;
				short num = *(short*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(short));
				float restAngle = ptr->restAngle;
				float depth = ptr->depth;
				int writeIndex = ptr->writeIndex0;
				int writeIndex2 = ptr->writeIndex1;
				int writeIndex3 = ptr->writeIndex2;
				int writeIndex4 = ptr->writeIndex3;
				TriangleBendGroupData* ptr2 = (TriangleBendGroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(TriangleBendGroupData));
				int teamId = ptr2->teamId;
				int active = ptr2->active;
				int algorithm = ptr2->algorithm;
				float sval = ptr2->stiffness.sval;
				CurveParam stiffness = ptr2->stiffness;
				int startIndex = ptr2->writeDataChunk.startIndex;
				int dataLength = ptr2->writeDataChunk.dataLength;
				if (teamId == 0 || active == 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				if ((byte)(sbyte)((byte)((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks3 + teamId * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag & (byte)1) == (byte)0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks3 + teamId * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				int startIndex2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks3 + teamId * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex;
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				float num2;
				float num3;
				float num4;
				if ((uint)vindex4 >> 31 << 31 == 0)
				{
					num2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + ((vindex4 < 0) ? (-1) : (startIndex2 + vindex4)) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					num3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + ((vindex4 < 0) ? (-1) : (startIndex2 + vindex4)) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					num4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + ((vindex4 < 0) ? (-1) : (startIndex2 + vindex4)) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				}
				else
				{
					num4 = 0f;
					num3 = 0f;
					num2 = 0f;
				}
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (startIndex2 + vindex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (startIndex2 + vindex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (startIndex2 + vindex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (startIndex2 + vindex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (startIndex2 + vindex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (startIndex2 + vindex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (startIndex2 + vindex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (startIndex2 + vindex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (startIndex2 + vindex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				double num5 = global::System.Math.Pow(1f - stiffness.Evaluate(depth), updatePower);
				int num11;
				float x4;
				float y4;
				float z4;
				float x5;
				float y5;
				float z5;
				float x6;
				float y6;
				float z6;
				float x7;
				float y7;
				float z7;
				if ((uint)vindex4 >> 31 << 31 == 0)
				{
					float num6 = (float)global::System.Math.Sqrt((num4 - z) * (num4 - z) + ((num3 - y2) * (num3 - y2) + (num2 - x2) * (num2 - x2)));
					if (num6 > 1E-06f)
					{
						float num7 = (y2 - y) * (num4 - z2) - (z - z2) * (num3 - y);
						float num8 = (z - z2) * (num2 - x) - (x2 - x) * (num4 - z2);
						float num9 = (x2 - x) * (num3 - y) - (y2 - y) * (num2 - x);
						float num10 = num9 * num9 + (num7 * num7 + num8 * num8);
						if (!(num10 > 0f))
						{
							num11 = 1;
							x4 = 0f;
							y4 = 0f;
							z4 = 0f;
							x5 = 0f;
							y5 = 0f;
							z5 = 0f;
							x6 = 0f;
							y6 = 0f;
							z6 = 0f;
							x7 = 0f;
							y7 = 0f;
							z7 = 0f;
						}
						else
						{
							float num12 = (y2 - y3) * (num2 - x3) - (x2 - x3) * (num3 - y3);
							float num13 = (z - z3) * (num3 - y3) - (y2 - y3) * (num4 - z3);
							float num14 = (x2 - x3) * (num4 - z3) - (z - z3) * (num2 - x3);
							float num15 = num12 * num12 + (num13 * num13 + num14 * num14);
							if (!(num15 > 0f))
							{
								x4 = 0f;
								y4 = 0f;
								z4 = 0f;
								x5 = 0f;
								y5 = 0f;
								z5 = 0f;
								x6 = 0f;
								y6 = 0f;
								z6 = 0f;
								num11 = 1;
								x7 = 0f;
								y7 = 0f;
								z7 = 0f;
							}
							else
							{
								if (1 == 0)
								{
								}
								float num16 = num7 / num10;
								float num17 = (y3 - num3) * (num3 - y2) + (x3 - num2) * (num2 - x2);
								float num18 = num8 / num10;
								float num19 = num9 / num10;
								float num20 = 1f / num6;
								float num21 = 1f / (float)global::System.Math.Sqrt(num19 * num19 + (num16 * num16 + num18 * num18));
								if (1 == 0)
								{
								}
								float num22 = num13 / num15;
								float num23 = num14 / num15;
								float num24 = num12 / num15;
								float num25 = ((z2 - num4) * (num4 - z) + ((y - num3) * (num3 - y2) + (x - num2) * (num2 - x2))) * num20;
								float num26 = ((z3 - num4) * (num4 - z) + num17) * num20;
								float num27 = ((z - z2) * (num4 - z) + ((y2 - y) * (num3 - y2) + (x2 - x) * (num2 - x2))) * num20;
								float num28 = ((z - z3) * (num4 - z) + ((y2 - y3) * (num3 - y2) + (x2 - x3) * (num2 - x2))) * num20;
								float num29 = num16 * num21;
								float num30 = num18 * num21;
								float num31 = num19 * num21;
								float num32 = 1f / (float)global::System.Math.Sqrt(num24 * num24 + (num22 * num22 + num23 * num23));
								float num33 = num22 * num32;
								float num34 = num23 * num32;
								float num35 = num24 * num32;
								float num36 = num31 * num35 + (num29 * num33 + num30 * num34);
								float num37 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num36) & 0x7FFFFFFF) <= 2139095040u && !(num36 > 1f)) ? num36 : 1f);
								float num38 = num16 * num25 + num22 * num26;
								float num39 = num18 * num25 + num23 * num26;
								float num40 = num6 * num19;
								float num41 = num19 * num25 + num24 * num26;
								float num42 = num16 * num27 + num22 * num28;
								float num43 = num6 * num16;
								float num44 = num6 * num18;
								float num45 = num6 * num22;
								float num46 = num6 * num23;
								float num47 = num6 * num24;
								float num48 = num18 * num27 + num23 * num28;
								float num49 = num19 * num27 + num24 * num28;
								double num50 = global::ReSekai.Decompiler.NativeImports.acos((!((num37 < -1f) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num37) & 0x7FFFFFFF) > 2139095040u))) ? ((double)num37) : (-1.0));
								float num51 = (num4 - z) * (num29 * num34 - num30 * num33) + ((num2 - x2) * (num30 * num35 - num31 * num34) + (num3 - y2) * (num31 * num33 - num29 * num35));
								float num52 = ((!(num51 > 0f)) ? 0f : 1f) - ((!(num51 < 0f)) ? 0f : 1f);
								float num53 = ((algorithm != 1) ? ((float)num50) : (num52 * (float)num50)) - restAngle;
								float num63;
								if (algorithm == 1)
								{
									float num54 = global::System.Math.Abs(num53) / (float)3.141592653589793;
									float num55 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num54) & 0x7FFFFFFF) <= 2139095040u && !(num54 > 1f)) ? num54 : 1f);
									double num56 = global::System.Math.Pow((!((num55 < 0f) | ((uint)(global::System.BitConverter.SingleToInt32Bits(num55) & 0x7FFFFFFF) > 2139095040u))) ? ((double)num55) : 0.0, 0.5);
									float num57 = 1f - (float)num5;
									float num58 = (float)num56;
									float num59 = 0.1f;
									float num60 = num58;
									uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
									uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
									num63 = num57 * ((num60 == num59) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 & num62)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num62)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num61)) : ((!(num60 > num59)) ? num59 : num60))))));
								}
								else
								{
									num63 = 1f - (float)num5;
								}
								float num64 = num53 / (num49 * num49 + (num42 * num42 + num48 * num48) + (num40 * num40 + (num43 * num43 + num44 * num44) + (num47 * num47 + (num45 * num45 + num46 * num46)) + (num41 * num41 + (num38 * num38 + num39 * num39)))) * num63;
								float num65 = ((algorithm != 1) ? (num52 * num64) : num64);
								x4 = num43 * num65;
								y4 = num44 * num65;
								z4 = num40 * num65;
								x5 = num45 * num65;
								y5 = num46 * num65;
								z5 = num6 * (num12 / num15) * num65;
								x6 = (num16 * (((z2 - num4) * (num4 - z) + ((y - num3) * (num3 - y2) + (x - num2) * (num2 - x2))) * num20) + num13 / num15 * (((z3 - num4) * (num4 - z) + num17) * num20)) * num65;
								y6 = (num18 * (((z2 - num4) * (num4 - z) + ((y - num3) * (num3 - y2) + (x - num2) * (num2 - x2))) * num20) + num14 / num15 * (((z3 - num4) * (num4 - z) + num17) * num20)) * num65;
								z6 = (num19 * (((z2 - num4) * (num4 - z) + ((y - num3) * (num3 - y2) + (x - num2) * (num2 - x2))) * num20) + num12 / num15 * (((z3 - num4) * (num4 - z) + num17) * num20)) * num65;
								num11 = 1;
								x7 = (num16 * (((z - z2) * (num4 - z) + ((y2 - y) * (num3 - y2) + (x2 - x) * (num2 - x2))) * num20) + num13 / num15 * (((z - z3) * (num4 - z) + ((y2 - y3) * (num3 - y2) + (x2 - x3) * (num2 - x2))) * num20)) * num65;
								y7 = (num18 * (((z - z2) * (num4 - z) + ((y2 - y) * (num3 - y2) + (x2 - x) * (num2 - x2))) * num20) + num14 / num15 * (((z - z3) * (num4 - z) + ((y2 - y3) * (num3 - y2) + (x2 - x3) * (num2 - x2))) * num20)) * num65;
								z7 = num49 * num65;
							}
						}
					}
					else
					{
						num11 = 1;
						x4 = 0f;
						y4 = 0f;
						z4 = 0f;
						x5 = 0f;
						y5 = 0f;
						z5 = 0f;
						x6 = 0f;
						y6 = 0f;
						z6 = 0f;
						x7 = 0f;
						y7 = 0f;
						z7 = 0f;
					}
				}
				else
				{
					num11 = 0;
					x4 = 0f;
					y4 = 0f;
					z4 = 0f;
					x5 = 0f;
					y5 = 0f;
					z5 = 0f;
					x6 = 0f;
					y6 = 0f;
					z6 = 0f;
					x7 = 0f;
					y7 = 0f;
					z7 = 0f;
				}
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBuffer) + (startIndex + writeIndex) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x4,
					y = y4,
					z = z4
				};
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBuffer) + (startIndex + writeIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x5,
					y = y5,
					z = z5
				};
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBuffer) + (startIndex + writeIndex3) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x6,
					y = y6,
					z = z6
				};
				if (num11 != 0)
				{
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBuffer) + (startIndex + writeIndex4) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = x7,
						y = y7,
						z = z7
					};
				}
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct TriangleBendSumJob : global::Unity.Jobs.IJobParallelFor
		{
			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleBendConstraint.TriangleBendGroupData> triangleBendGroupDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ReferenceDataIndex> refDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> writeBuffer;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> inoutNextPosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			public unsafe void Execute(int pindex)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (pindex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if (!particleFlag.IsValid() || particleFlag.IsFixed())
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (pindex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if ((byte)(sbyte)((byte)((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag & (byte)1) == (byte)0)
				{
					return;
				}
				short triangleBendGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->triangleBendGroupIndex;
				if ((uint)triangleBendGroupIndex >> 31 << 31 != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(triangleBendGroupDataList);
				if (((TriangleBendGroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)triangleBendGroupIndex * (long)(uint)sizeof(TriangleBendGroupData)))->active == 0)
				{
					return;
				}
				long num2 = (pindex - ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex + ((TriangleBendGroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)triangleBendGroupIndex * (long)(uint)sizeof(TriangleBendGroupData)))->refDataChunk.startIndex) & 0x1FFFFFFFFFFFFFFFL;
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(refDataList);
				int count = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks4 + num2 * (uint)sizeof(ReferenceDataIndex)))->count;
				if (count < 1)
				{
					return;
				}
				int startIndex = ((TriangleBendGroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)triangleBendGroupIndex * (long)(uint)sizeof(TriangleBendGroupData)))->writeDataChunk.startIndex;
				int startIndex2 = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks4 + num2 * (uint)sizeof(ReferenceDataIndex)))->startIndex;
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBuffer);
				int num3 = 0;
				float num4 = 0f;
				float num5 = 0f;
				float num6 = 0f;
				float x;
				float y;
				float z;
				while (true)
				{
					x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + startIndex + num3) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + startIndex + num3) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + startIndex + num3) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					if (count == num3 + 1)
					{
						break;
					}
					num3++;
					num4 += x;
					num5 += y;
					num6 += z;
				}
				void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(inoutNextPosList);
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + pindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + pindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + pindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + pindex * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = (num4 + x) / (float)count + x2,
					y = (num5 + y) / (float)count + y2,
					z = (num6 + z) / (float)count + z2
				};
				void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
				float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + pindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + pindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + pindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + pindex * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = (num4 + x) / (float)count * 0.5f + x3,
					y = (num5 + y) / (float)count * 0.5f + y3,
					z = (num6 + z) / (float)count * 0.5f + z3
				};
			}
		}

		private FixedChunkNativeArray<TriangleBendData> dataList;

		private FixedChunkNativeArray<short> groupIndexList;

		private FixedChunkNativeArray<ReferenceDataIndex> refDataList;

		private FixedChunkNativeArray<global::Unity.Mathematics.float3> writeBuffer;

		private FixedNativeList<TriangleBendGroupData> groupList;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<TriangleBendData>();
			groupIndexList = new FixedChunkNativeArray<short>();
			refDataList = new FixedChunkNativeArray<ReferenceDataIndex>();
			writeBuffer = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			groupList = new FixedNativeList<TriangleBendGroupData>();
		}

		public override void Release()
		{
			dataList.Dispose();
			groupIndexList.Dispose();
			refDataList.Dispose();
			writeBuffer.Dispose();
			groupList.Dispose();
		}

		public int AddGroup(int teamId, bool active, ClothParams.Algorithm algorithm, BezierParam stiffness, TriangleBendData[] dataArray, ReferenceDataIndex[] refDataArray, int writeBufferCount)
		{
			int num;
			if (dataArray == null)
			{
				num = -1;
			}
			else
			{
				if (refDataArray == null)
				{
					return -1;
				}
				if (dataArray.Length == 0)
				{
					return -1;
				}
				if (writeBufferCount == 0)
				{
					return -1;
				}
				if (refDataArray.Length == 0)
				{
					return -1;
				}
				PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
				CurveParam stiffness2 = default;
				stiffness2.Setup(stiffness);
				ChunkData dataChunk = dataList.AddChunk(dataArray.Length);
				ChunkData chunkData = groupIndexList.AddChunk(dataArray.Length);
				ChunkData refDataChunk = refDataList.AddChunk(refDataArray.Length);
				ChunkData writeDataChunk = writeBuffer.AddChunk(writeBufferCount);
				dataList.ToJobArray().CopyFromFast(dataChunk.startIndex, dataArray);
				refDataList.ToJobArray().CopyFromFast(refDataChunk.startIndex, refDataArray);
				num = groupList.Add(new TriangleBendGroupData
				{
					teamId = teamId,
					active = (active ? 1 : 0),
					algorithm = (int)algorithm,
					stiffness = stiffness2,
					dataChunk = dataChunk,
					groupIndexChunk = chunkData,
					refDataChunk = refDataChunk,
					writeDataChunk = writeDataChunk
				});
				groupIndexList.Fill(chunkData, (short)(ushort)(num & 0xFFFF));
			}
			return num;
		}

		public override void RemoveTeam(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.triangleBendGroupIndex >> 31 << 31 == 0)
			{
				TriangleBendGroupData triangleBendGroupData = groupList[teamData.triangleBendGroupIndex];
				dataList.RemoveChunk(triangleBendGroupData.dataChunk);
				refDataList.RemoveChunk(triangleBendGroupData.refDataChunk);
				writeBuffer.RemoveChunk(triangleBendGroupData.writeDataChunk);
				groupIndexList.RemoveChunk(triangleBendGroupData.groupIndexChunk);
				groupList.Remove(teamData.triangleBendGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, BezierParam stiffness)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.triangleBendGroupIndex >> 31 << 31 == 0)
			{
				TriangleBendGroupData triangleBendGroupData = groupList[teamData.triangleBendGroupIndex];
				CurveParam stiffness2 = triangleBendGroupData.stiffness;
				stiffness2.Setup(stiffness);
				groupList[teamData.triangleBendGroupIndex] = new TriangleBendGroupData
				{
					teamId = triangleBendGroupData.teamId,
					active = (active ? 1 : 0),
					algorithm = triangleBendGroupData.algorithm,
					stiffness = stiffness2,
					dataChunk = triangleBendGroupData.dataChunk,
					groupIndexChunk = triangleBendGroupData.groupIndexChunk,
					refDataChunk = triangleBendGroupData.refDataChunk,
					writeDataChunk = triangleBendGroupData.writeDataChunk
				};
			}
		}

		public override global::Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, global::Unity.Jobs.JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			FixedNativeList<TriangleBendGroupData> fixedNativeList = groupList;
			FixedChunkNativeArray<TriangleBendData> fixedChunkNativeArray = dataList;
			if (fixedChunkNativeArray == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedChunkNativeArray<short> fixedChunkNativeArray2 = groupIndexList;
			if (fixedChunkNativeArray2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			MagicaPhysicsManager manager = Manager;
			if (manager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleBendConstraint.TriangleBendGroupData> triangleBendGroupDataList = fixedNativeList.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleBendConstraint.TriangleBendData> triangleBendList = fixedChunkNativeArray.ToJobArray();
			global::Unity.Collections.NativeArray<short> nativeArray = fixedChunkNativeArray2.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager.Team.teamDataList;
			MagicaPhysicsManager manager2 = Manager;
			if (manager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager2.Particle.InNextPosList;
			MagicaPhysicsManager manager3 = Manager;
			if (manager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> basePosList = manager3.Particle.basePosList;
			FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray3 = writeBuffer;
			if (fixedChunkNativeArray3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			int length = dataList.Length;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList2 = basePosList.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray2 = fixedChunkNativeArray3.ToJobArray();
			global::Unity.Jobs.JobHandle dependsOn = new TriangleBendCalcJob
			{
				updatePower = updatePower,
				runCount = runCount,
				triangleBendGroupDataList = triangleBendGroupDataList,
				triangleBendList = triangleBendList,
				groupIndexList = nativeArray,
				teamDataList = teamDataList2,
				nextPosList = nextPosList,
				basePosList = basePosList2,
				writeBuffer = nativeArray2
			}.Schedule(length, 64, jobHandle);
			FixedNativeList<TriangleBendGroupData> fixedNativeList2 = groupList;
			FixedChunkNativeArray<ReferenceDataIndex> fixedChunkNativeArray4 = refDataList;
			if (fixedChunkNativeArray4 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray5 = writeBuffer;
			if (fixedChunkNativeArray5 == null)
			{
				throw new global::System.NullReferenceException();
			}
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.TriangleBendConstraint.TriangleBendGroupData> triangleBendGroupDataList2 = fixedNativeList2.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.ReferenceDataIndex> nativeArray3 = fixedChunkNativeArray4.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray4 = fixedChunkNativeArray5.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList3 = manager4.Team.teamDataList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList4 = teamDataList3.ToJobArray();
			FixedChunkNativeArray<int> teamIdList = manager5.Particle.teamIdList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> teamIdList2 = teamIdList.ToJobArray();
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = manager6.Particle.flagList;
			MagicaPhysicsManager manager7 = Manager;
			if (manager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList2 = manager7.Particle.InNextPosList;
			MagicaPhysicsManager manager8 = Manager;
			if (manager8 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> inoutNextPosList = inNextPosList2.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager8.Particle.posList;
			MagicaPhysicsManager manager9 = Manager;
			if (manager9 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager9.Particle.Length, jobData: new TriangleBendSumJob
			{
				runCount = runCount,
				triangleBendGroupDataList = triangleBendGroupDataList2,
				refDataList = nativeArray3,
				writeBuffer = nativeArray4,
				teamDataList = teamDataList4,
				teamIdList = teamIdList2,
				flagList = flagList2,
				inoutNextPosList = inoutNextPosList,
				posList = posList2
			}, innerloopBatchCount: 64, dependsOn: dependsOn);
		}
	}
}
