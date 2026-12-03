using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class EdgeCollisionConstraint : PhysicsManagerConstraint
	{
		[global::System.SerializableAttribute]
		public struct EdgeCollisionData
		{
			public ushort vindex0;

			public ushort vindex1;

			public int writeIndex0;

			public int writeIndex1;

			public bool IsValid()
			{
				if (vindex0 != 0)
				{
					return vindex1 != 0;
				}
				return false;
			}
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public float edgeRadius;

			public ChunkData dataChunk;

			public ChunkData groupIndexChunk;

			public ChunkData refDataChunk;

			public ChunkData writeDataChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct EdgeCollisionCalcJob : global::Unity.Jobs.IJobParallelFor
		{
			public float updatePower;

			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.EdgeCollisionConstraint.GroupData> groupDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.EdgeCollisionConstraint.EdgeCollisionData> dataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<short> groupIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> colliderList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> radiusList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> localPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> transformIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> writeBuffer;

			public unsafe void Execute(int index)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
				ushort vindex = ((EdgeCollisionData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(EdgeCollisionData)))->vindex0;
				if (vindex == 0)
				{
					return;
				}
				ushort vindex2 = ((EdgeCollisionData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(EdgeCollisionData)))->vindex1;
				if (vindex2 == 0)
				{
					return;
				}
				short num = *(short*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupIndexList) + (index & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(short));
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupDataList);
				int teamId = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(GroupData)))->teamId;
				if (teamId == 0 || ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(GroupData)))->active == 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				if ((byte)(sbyte)((byte)((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks3 + teamId * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag & (byte)1) == (byte)0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks3 + teamId * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				int writeIndex = ((EdgeCollisionData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(EdgeCollisionData)))->writeIndex0;
				int writeIndex2 = ((EdgeCollisionData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(EdgeCollisionData)))->writeIndex1;
				float edgeRadius = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(GroupData)))->edgeRadius;
				int startIndex = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(GroupData)))->writeDataChunk.startIndex;
				int startIndex2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks3 + teamId * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex;
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				global::Unity.Mathematics.float3 nextpos = *(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (startIndex2 + vindex) * (uint)sizeof(global::Unity.Mathematics.float3));
				global::Unity.Mathematics.float3 nextpos2 = *(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (startIndex2 + vindex2) * (uint)sizeof(global::Unity.Mathematics.float3));
				global::Unity.Mathematics.float3 corr = default;
				global::Unity.Mathematics.float3 corr2 = default;
				int num2 = 0;
				int num3 = 0;
				while (true)
				{
					int num4 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks3 + num3 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->colliderChunk.useLength;
					if (num4 >= 1)
					{
						int num5 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks3 + num3 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->colliderChunk.startIndex;
						while (true)
						{
							int num6 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(colliderList) + (num5 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
							PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (num6 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
							if (particleFlag.IsValid() && !particleFlag.IsFlag(32u))
							{
								float x;
								float y;
								float z;
								if (particleFlag.IsFlag(64u))
								{
									x = 1f;
									y = 0f;
									z = 0f;
								}
								else if (particleFlag.IsFlag(128u))
								{
									x = 0f;
									y = 1f;
									z = 0f;
								}
								else
								{
									if (!particleFlag.IsFlag(256u))
									{
										if (!particleFlag.IsFlag(512u))
										{
											bool flag = SphereColliderDetection(nextpos, nextpos2, ref corr2, ref corr, edgeRadius, num6);
										}
										goto IL_0652;
									}
									x = 0f;
									y = 0f;
									z = 1f;
								}
								bool flag2 = CapsuleColliderDetection(nextpos, nextpos2, ref corr2, ref corr, edgeRadius, num6, new global::Unity.Mathematics.float3
								{
									x = x,
									y = y,
									z = z
								});
							}
							IL_0652:
							if (num4 == 1)
							{
								break;
							}
							num5++;
							num4 += -1;
						}
					}
					if (num2 + 1 == 2)
					{
						break;
					}
					unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
					num3 = teamId;
					num2++;
				}
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBuffer) + (startIndex + writeIndex) * (uint)sizeof(global::Unity.Mathematics.float3)) = corr2;
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBuffer) + (startIndex + writeIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)) = corr;
			}

			private unsafe bool SphereColliderDetection(global::Unity.Mathematics.float3 nextpos0, global::Unity.Mathematics.float3 nextpos1, ref global::Unity.Mathematics.float3 corr0, ref global::Unity.Mathematics.float3 corr1, float radius, int cindex)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformIndexList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneSclList);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (cindex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(radiusList);
				float num2 = ((nextpos1.z - nextpos0.z) * (z - nextpos0.z) + ((nextpos1.x - nextpos0.x) * (x2 - nextpos0.x) + (nextpos1.y - nextpos0.y) * (y - nextpos0.y))) / ((nextpos1.z - nextpos0.z) * (nextpos1.z - nextpos0.z) + ((nextpos1.x - nextpos0.x) * (nextpos1.x - nextpos0.x) + (nextpos1.y - nextpos0.y) * (nextpos1.y - nextpos0.y)));
				float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float num3 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num2) & 0x7FFFFFFF) <= 2139095040u && !(num2 > 1f)) ? num2 : 1f);
				float x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float num4 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num3) & 0x7FFFFFFF) <= 2139095040u && !(num3 < 0f)) ? num3 : 0f);
				float num5 = nextpos0.x + (nextpos1.x - nextpos0.x) * num4 - x2;
				float num6 = nextpos0.y + (nextpos1.y - nextpos0.y) * num4 - y;
				float num7 = nextpos0.z + (nextpos1.z - nextpos0.z) * num4 - z;
				float num8 = 1f / (float)global::System.Math.Sqrt(num7 * num7 + (num5 * num5 + num6 * num6));
				float num9 = num5 * num8;
				float num10 = num6 * num8;
				float num11 = num7 * num8;
				float num12 = x4 + (x3 * x + radius) * num9;
				float num13 = y2 + (x3 * x + radius) * num10;
				float num14 = z2 + (x3 * x + radius) * num11;
				float num15 = num11 * (nextpos0.z - num14) + (num9 * (nextpos0.x - num12) + num10 * (nextpos0.y - num13));
				float num18;
				float num19;
				float num20;
				if (num15 < 0f)
				{
					float num16 = nextpos0.x - num9 * num15;
					float num17 = nextpos0.y - num10 * num15;
					num18 = nextpos0.z - num11 * num15;
					num19 = num17;
					num20 = num16;
				}
				else
				{
					float x5 = nextpos0.x;
					float y3 = nextpos0.y;
					num18 = nextpos0.z;
					num19 = y3;
					num20 = x5;
				}
				float num21 = num11 * (nextpos1.z - num14) + (num9 * (nextpos1.x - num12) + num10 * (nextpos1.y - num13));
				float num24;
				float num25;
				float num26;
				if (num21 < 0f)
				{
					float num22 = nextpos1.x - num9 * num21;
					float num23 = nextpos1.y - num10 * num21;
					num24 = nextpos1.z - num11 * num21;
					num25 = num23;
					num26 = num22;
				}
				else
				{
					float x6 = nextpos1.x;
					float y4 = nextpos1.y;
					num24 = nextpos1.z;
					num25 = y4;
					num26 = x6;
				}
				if (num15 < 0f)
				{
					float x7 = corr0.x;
					float y5 = corr0.y;
					float z3 = corr0.z;
					corr0 = new global::Unity.Mathematics.float3
					{
						x = num20 - nextpos0.x + x7,
						y = num19 - nextpos0.y + y5,
						z = num18 - nextpos0.z + z3
					};
				}
				if (num21 < 0f)
				{
					float x8 = corr1.x;
					float y6 = corr1.y;
					float z4 = corr1.z;
					corr1 = new global::Unity.Mathematics.float3
					{
						x = num26 - nextpos1.x + x8,
						y = num25 - nextpos1.y + y6,
						z = num24 - nextpos1.z + z4
					};
				}
				return (num15 < 0f) | (num21 < 0f);
			}

			private unsafe bool CapsuleColliderDetection(global::Unity.Mathematics.float3 nextpos0, global::Unity.Mathematics.float3 nextpos1, ref global::Unity.Mathematics.float3 corr0, ref global::Unity.Mathematics.float3 corr1, float radius, int cindex, global::Unity.Mathematics.float3 dir)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList);
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(radiusList);
				float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformIndexList);
				float x2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks5 + (cindex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				float y2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
				float z2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
				float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
				void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneSclList);
				void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList);
				float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + num * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + num * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + num * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float y5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
				float z5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
				float x5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
				float num2 = dir.z * z4 + (dir.x * x4 + dir.y * y4);
				float num3 = x3 * num2;
				float w2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks7 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
				float num4 = dir.z * num3;
				float num5 = y3 * num2;
				float num6 = dir.y * num3;
				float num7 = z5 * (dir.x * num3) - x5 * num4;
				float num8 = x5 * num6 - y5 * (dir.x * num3);
				float num9 = num4 * y5 - z5 * num6;
				float num10 = num7 + num7;
				float x6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float num11 = num9 + num9;
				float num12 = num8 + num8;
				float num13 = dir.x * num3 + w2 * num11 + (num12 * y5 - num10 * z5);
				float num14 = num6 + w2 * num10 + (num11 * z5 - x5 * num12);
				float num15 = num4 + w2 * num12 + (x5 * num10 - num11 * y5);
				float num16 = MathUtility.ClosestPtSegmentSegment(new global::Unity.Mathematics.float3
				{
					x = x6 - num13,
					y = y6 - num14,
					z = z6 - num15
				}, new global::Unity.Mathematics.float3
				{
					x = x6 + num13,
					y = y6 + num14,
					z = z6 + num15
				}, nextpos0, nextpos1, out var s, out var _, out var c, out var c2);
				float num17 = x2 * num6 - y2 * (dir.x * num3);
				float num18 = num17 + num17;
				float num19 = 1f / (w2 * w2 + (z5 * z5 + (x5 * x5 + y5 * y5)));
				float num20 = w2 * num19;
				float num21 = num19 * -x5;
				float num22 = num4 + w * num18 + (x2 * (z2 * (dir.x * num3) - x2 * num4 + (z2 * (dir.x * num3) - x2 * num4)) - y2 * (y2 * num4 - z2 * num6 + (y2 * num4 - z2 * num6)));
				float num23 = num21 * (c2.y - c.y) - -y5 * num19 * (c2.x - c.x);
				float num24 = num23 + num23;
				float num25 = c2.z - c.z + num20 * num24 + (num21 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) - -y5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))));
				float num26 = x2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) - y2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z)))));
				float num27 = num26 + num26;
				float num28 = z - num22;
				float num29 = num25 + w * num27 + (x2 * (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)) - y2 * (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))));
				float num30 = 1f / (float)global::System.Math.Sqrt(num29 * num29 + ((c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z)))) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) * w + (y2 * num27 - z2 * (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)))) * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z)))) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) * w + (y2 * num27 - z2 * (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)))) + (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24) + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)) * w + (z2 * (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) - x2 * num27)) * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24) + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)) * w + (z2 * (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) - x2 * num27))));
				float num31 = num5 + (z3 * num2 - num5) * s + radius;
				float num32 = num29 * num30;
				float num33 = num31 * num32 + (num28 + (z + num22 - num28) * s);
				float num34 = num32 * (nextpos0.z - num33) + ((c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z)))) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) * w + (y2 * num27 - z2 * (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)))) * num30 * (nextpos0.x - ((c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z)))) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) * w + (y2 * num27 - z2 * (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)))) * num30 * num31 + (x - (dir.x * num3 + (y2 * num4 - z2 * num6 + (y2 * num4 - z2 * num6)) * w + (y2 * num18 - z2 * (z2 * (dir.x * num3) - x2 * num4 + (z2 * (dir.x * num3) - x2 * num4)))) + (x + (dir.x * num3 + (y2 * num4 - z2 * num6 + (y2 * num4 - z2 * num6)) * w + (y2 * num18 - z2 * (z2 * (dir.x * num3) - x2 * num4 + (z2 * (dir.x * num3) - x2 * num4)))) - (x - (dir.x * num3 + (y2 * num4 - z2 * num6 + (y2 * num4 - z2 * num6)) * w + (y2 * num18 - z2 * (z2 * (dir.x * num3) - x2 * num4 + (z2 * (dir.x * num3) - x2 * num4)))))) * s))) + (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24) + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)) * w + (z2 * (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) - x2 * num27)) * num30 * (nextpos0.y - ((c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24) + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)) * w + (z2 * (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) - x2 * num27)) * num30 * num31 + (y - (num6 + (z2 * (dir.x * num3) - x2 * num4 + (z2 * (dir.x * num3) - x2 * num4)) * w + (z2 * (y2 * num4 - z2 * num6 + (y2 * num4 - z2 * num6)) - x2 * num18)) + (y + (num6 + (z2 * (dir.x * num3) - x2 * num4 + (z2 * (dir.x * num3) - x2 * num4)) * w + (z2 * (y2 * num4 - z2 * num6 + (y2 * num4 - z2 * num6)) - x2 * num18)) - (y - (num6 + (z2 * (dir.x * num3) - x2 * num4 + (z2 * (dir.x * num3) - x2 * num4)) * w + (z2 * (y2 * num4 - z2 * num6 + (y2 * num4 - z2 * num6)) - x2 * num18)))) * s))));
				float num37;
				float num38;
				float num39;
				if (num34 < 0f)
				{
					float num35 = nextpos0.x - num34 * ((c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z)))) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) * w + (y2 * num27 - z2 * (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)))) * num30);
					float num36 = nextpos0.y - num34 * ((c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24) + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)) * w + (z2 * (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) - x2 * num27)) * num30);
					num37 = nextpos0.z - num32 * num34;
					num38 = num36;
					num39 = num35;
				}
				else
				{
					float x7 = nextpos0.x;
					float y7 = nextpos0.y;
					num37 = nextpos0.z;
					num38 = y7;
					num39 = x7;
				}
				float num40 = num32 * (nextpos1.z - num33) + ((c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z)))) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) * w + (y2 * num27 - z2 * (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)))) * num30 * (nextpos1.x - ((c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z)))) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) * w + (y2 * num27 - z2 * (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)))) * num30 * num31 + (x - (dir.x * num3 + (y2 * num4 - z2 * num6 + (y2 * num4 - z2 * num6)) * w + (y2 * num18 - z2 * (z2 * (dir.x * num3) - x2 * num4 + (z2 * (dir.x * num3) - x2 * num4)))) + (x + (dir.x * num3 + (y2 * num4 - z2 * num6 + (y2 * num4 - z2 * num6)) * w + (y2 * num18 - z2 * (z2 * (dir.x * num3) - x2 * num4 + (z2 * (dir.x * num3) - x2 * num4)))) - (x - (dir.x * num3 + (y2 * num4 - z2 * num6 + (y2 * num4 - z2 * num6)) * w + (y2 * num18 - z2 * (z2 * (dir.x * num3) - x2 * num4 + (z2 * (dir.x * num3) - x2 * num4)))))) * s))) + (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24) + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)) * w + (z2 * (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) - x2 * num27)) * num30 * (nextpos1.y - ((c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24) + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)) * w + (z2 * (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) - x2 * num27)) * num30 * num31 + (y - (num6 + (z2 * (dir.x * num3) - x2 * num4 + (z2 * (dir.x * num3) - x2 * num4)) * w + (z2 * (y2 * num4 - z2 * num6 + (y2 * num4 - z2 * num6)) - x2 * num18)) + (y + (num6 + (z2 * (dir.x * num3) - x2 * num4 + (z2 * (dir.x * num3) - x2 * num4)) * w + (z2 * (y2 * num4 - z2 * num6 + (y2 * num4 - z2 * num6)) - x2 * num18)) - (y - (num6 + (z2 * (dir.x * num3) - x2 * num4 + (z2 * (dir.x * num3) - x2 * num4)) * w + (z2 * (y2 * num4 - z2 * num6 + (y2 * num4 - z2 * num6)) - x2 * num18)))) * s))));
				float num43;
				float num44;
				float num45;
				if (num40 < 0f)
				{
					float num41 = nextpos1.x - num40 * ((c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z)))) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) * w + (y2 * num27 - z2 * (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)))) * num30);
					float num42 = nextpos1.y - num40 * ((c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24) + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25 + (z2 * (c2.x - c.x + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) * num20 + (-y5 * num19 * num24 - -z5 * num19 * (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))))) - x2 * num25)) * w + (z2 * (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)) + (y2 * num25 - z2 * (c2.y - c.y + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z) + (-z5 * num19 * (c2.x - c.x) - num21 * (c2.z - c.z))) * num20 + (-z5 * num19 * (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y) + (-y5 * num19 * (c2.z - c.z) - -z5 * num19 * (c2.y - c.y))) - num21 * num24)))) - x2 * num27)) * num30);
					num43 = nextpos1.z - num32 * num40;
					num44 = num42;
					num45 = num41;
				}
				else
				{
					float x8 = nextpos1.x;
					float y8 = nextpos1.y;
					num43 = nextpos1.z;
					num44 = y8;
					num45 = x8;
				}
				if (num34 < 0f)
				{
					float x9 = corr0.x;
					float y9 = corr0.y;
					float z7 = corr0.z;
					corr0 = new global::Unity.Mathematics.float3
					{
						x = num39 - nextpos0.x + x9,
						y = num38 - nextpos0.y + y9,
						z = num37 - nextpos0.z + z7
					};
				}
				if (num40 < 0f)
				{
					float x10 = corr1.x;
					float y10 = corr1.y;
					float z8 = corr1.z;
					corr1 = new global::Unity.Mathematics.float3
					{
						x = num45 - nextpos1.x + x10,
						y = num44 - nextpos1.y + y10,
						z = num43 - nextpos1.z + z8
					};
				}
				return (num34 < 0f) | (num40 < 0f);
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct EdgeCollisionSumJob : global::Unity.Jobs.IJobParallelFor
		{
			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.EdgeCollisionConstraint.GroupData> groupDataList;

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

			public global::Unity.Collections.NativeArray<float> frictionList;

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
				short edgeCollisionGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->edgeCollisionGroupIndex;
				if ((uint)edgeCollisionGroupIndex >> 31 << 31 != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupDataList);
				if (((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)edgeCollisionGroupIndex * (long)(uint)sizeof(GroupData)))->active == 0)
				{
					return;
				}
				long num2 = (pindex - ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex + ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)edgeCollisionGroupIndex * (long)(uint)sizeof(GroupData)))->refDataChunk.startIndex) & 0x1FFFFFFFFFFFFFFFL;
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(refDataList);
				int count = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks4 + num2 * (uint)sizeof(ReferenceDataIndex)))->count;
				if (count < 1)
				{
					return;
				}
				int startIndex = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)edgeCollisionGroupIndex * (long)(uint)sizeof(GroupData)))->writeDataChunk.startIndex;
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
			}
		}

		private FixedChunkNativeArray<EdgeCollisionData> dataList;

		private FixedChunkNativeArray<short> groupIndexList;

		private FixedChunkNativeArray<ReferenceDataIndex> refDataList;

		private FixedChunkNativeArray<global::Unity.Mathematics.float3> writeBuffer;

		private FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<EdgeCollisionData>();
			groupIndexList = new FixedChunkNativeArray<short>();
			refDataList = new FixedChunkNativeArray<ReferenceDataIndex>();
			writeBuffer = new FixedChunkNativeArray<global::Unity.Mathematics.float3>();
			groupList = new FixedNativeList<GroupData>();
		}

		public override void Release()
		{
			dataList.Dispose();
			groupIndexList.Dispose();
			refDataList.Dispose();
			writeBuffer.Dispose();
			groupList.Dispose();
		}

		public int AddGroup(int teamId, bool active, float edgeRadius, EdgeCollisionData[] dataArray, ReferenceDataIndex[] refDataArray, int writeBufferCount)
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
				ChunkData dataChunk = dataList.AddChunk(dataArray.Length);
				ChunkData chunkData = groupIndexList.AddChunk(dataArray.Length);
				ChunkData refDataChunk = refDataList.AddChunk(refDataArray.Length);
				ChunkData writeDataChunk = writeBuffer.AddChunk(writeBufferCount);
				dataList.ToJobArray().CopyFromFast(dataChunk.startIndex, dataArray);
				refDataList.ToJobArray().CopyFromFast(refDataChunk.startIndex, refDataArray);
				num = groupList.Add(new GroupData
				{
					teamId = teamId,
					active = (active ? 1 : 0),
					edgeRadius = edgeRadius,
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
			if ((uint)teamData.edgeCollisionGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.edgeCollisionGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				refDataList.RemoveChunk(groupData.refDataChunk);
				writeBuffer.RemoveChunk(groupData.writeDataChunk);
				groupIndexList.RemoveChunk(groupData.groupIndexChunk);
				groupList.Remove(teamData.edgeCollisionGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, float edgeRadius)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.edgeCollisionGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.edgeCollisionGroupIndex];
				groupList[teamData.edgeCollisionGroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					active = (active ? 1 : 0),
					edgeRadius = edgeRadius,
					dataChunk = groupData.dataChunk,
					groupIndexChunk = groupData.groupIndexChunk,
					refDataChunk = groupData.refDataChunk,
					writeDataChunk = groupData.writeDataChunk
				};
			}
		}

		public override global::Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, global::Unity.Jobs.JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			FixedNativeList<GroupData> fixedNativeList = groupList;
			FixedChunkNativeArray<EdgeCollisionData> fixedChunkNativeArray = dataList;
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
			global::Unity.Collections.NativeArray<global::MagicaCloth.EdgeCollisionConstraint.GroupData> groupDataList = fixedNativeList.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.EdgeCollisionConstraint.EdgeCollisionData> nativeArray = fixedChunkNativeArray.ToJobArray();
			global::Unity.Collections.NativeArray<short> nativeArray2 = fixedChunkNativeArray2.ToJobArray();
			FixedMultiNativeList<int> colliderList = manager.Team.colliderList;
			MagicaPhysicsManager manager2 = Manager;
			if (manager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> colliderList2 = colliderList.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager2.Team.teamDataList;
			MagicaPhysicsManager manager3 = Manager;
			if (manager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = manager3.Particle.flagList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> radiusList = manager4.Particle.radiusList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> radiusList2 = radiusList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager5.Particle.posList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> rotList = manager6.Particle.rotList;
			MagicaPhysicsManager manager7 = Manager;
			if (manager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList2 = rotList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager7.Particle.InNextPosList;
			MagicaPhysicsManager manager8 = Manager;
			if (manager8 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> inNextRotList = manager8.Particle.InNextRotList;
			MagicaPhysicsManager manager9 = Manager;
			if (manager9 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList = inNextRotList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> localPosList = manager9.Particle.localPosList;
			MagicaPhysicsManager manager10 = Manager;
			if (manager10 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> localPosList2 = localPosList.ToJobArray();
			FixedChunkNativeArray<int> transformIndexList = manager10.Particle.transformIndexList;
			MagicaPhysicsManager manager11 = Manager;
			if (manager11 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> transformIndexList2 = transformIndexList.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.float3> boneSclList = manager11.Bone.boneSclList;
			FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray3 = writeBuffer;
			if (fixedChunkNativeArray3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			int length = dataList.Length;
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList2 = boneSclList.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray3 = fixedChunkNativeArray3.ToJobArray();
			global::Unity.Jobs.JobHandle dependsOn = new EdgeCollisionCalcJob
			{
				updatePower = updatePower,
				runCount = runCount,
				groupDataList = groupDataList,
				dataList = nativeArray,
				groupIndexList = nativeArray2,
				colliderList = colliderList2,
				teamDataList = teamDataList2,
				flagList = flagList2,
				radiusList = radiusList2,
				posList = posList2,
				rotList = rotList2,
				nextPosList = nextPosList,
				nextRotList = nextRotList,
				localPosList = localPosList2,
				transformIndexList = transformIndexList2,
				boneSclList = boneSclList2,
				writeBuffer = nativeArray3
			}.Schedule(length, 64, jobHandle);
			FixedNativeList<GroupData> fixedNativeList2 = groupList;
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
			MagicaPhysicsManager manager12 = Manager;
			if (manager12 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.EdgeCollisionConstraint.GroupData> groupDataList2 = fixedNativeList2.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.ReferenceDataIndex> nativeArray4 = fixedChunkNativeArray4.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray5 = fixedChunkNativeArray5.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList3 = manager12.Team.teamDataList;
			MagicaPhysicsManager manager13 = Manager;
			if (manager13 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList4 = teamDataList3.ToJobArray();
			FixedChunkNativeArray<int> teamIdList = manager13.Particle.teamIdList;
			MagicaPhysicsManager manager14 = Manager;
			if (manager14 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> teamIdList2 = teamIdList.ToJobArray();
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList3 = manager14.Particle.flagList;
			MagicaPhysicsManager manager15 = Manager;
			if (manager15 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList4 = flagList3.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList2 = manager15.Particle.InNextPosList;
			MagicaPhysicsManager manager16 = Manager;
			if (manager16 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> inoutNextPosList = inNextPosList2.ToJobArray();
			FixedChunkNativeArray<float> frictionList = manager16.Particle.frictionList;
			MagicaPhysicsManager manager17 = Manager;
			if (manager17 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> frictionList2 = frictionList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager17.Particle.Length, jobData: new EdgeCollisionSumJob
			{
				runCount = runCount,
				groupDataList = groupDataList2,
				refDataList = nativeArray4,
				writeBuffer = nativeArray5,
				teamDataList = teamDataList4,
				teamIdList = teamIdList2,
				flagList = flagList4,
				inoutNextPosList = inoutNextPosList,
				frictionList = frictionList2
			}, innerloopBatchCount: 64, dependsOn: dependsOn);
		}
	}
}
