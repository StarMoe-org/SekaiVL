using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class RestoreDistanceConstraint : PhysicsManagerConstraint
	{
		[global::System.SerializableAttribute]
		public struct RestoreDistanceData
		{
			public ushort vertexIndex;

			public ushort targetVertexIndex;

			public float length;

			public bool IsValid()
			{
				if (vertexIndex != 0)
				{
					return true;
				}
				return targetVertexIndex != 0;
			}
		}

		public struct RestoreDistanceGroupData
		{
			public int teamId;

			public CurveParam mass;

			public float velocityInfluence;

			public CurveParam structStiffness;

			public ChunkData structDataChunk;

			public ChunkData structRefChunk;

			public int useBend;

			public CurveParam bendStiffness;

			public ChunkData bendDataChunk;

			public ChunkData bendRefChunk;

			public int useNear;

			public CurveParam nearStiffness;

			public ChunkData nearDataChunk;

			public ChunkData nearRefChunk;

			public bool IsValid(int type)
			{
				if (type != 0)
				{
					return ((type != 1) ? useNear : useBend) == 1;
				}
				return true;
			}

			public CurveParam GetStiffness(int type)
			{
				float sval;
				float eval;
				float cval;
				int useCurve;
				switch (type)
				{
				case 0:
					sval = structStiffness.sval;
					eval = structStiffness.eval;
					cval = structStiffness.cval;
					useCurve = structStiffness.useCurve;
					break;
				default:
					sval = nearStiffness.sval;
					eval = nearStiffness.eval;
					cval = nearStiffness.cval;
					useCurve = nearStiffness.useCurve;
					break;
				case 1:
					sval = bendStiffness.sval;
					eval = bendStiffness.eval;
					cval = bendStiffness.cval;
					useCurve = bendStiffness.useCurve;
					break;
				}
				return new CurveParam
				{
					sval = sval,
					eval = eval,
					cval = cval,
					useCurve = useCurve
				};
			}

			public ChunkData GetDataChunk(int type)
			{
				int chunkNo;
				int startIndex;
				int dataLength;
				int useLength;
				switch (type)
				{
				case 0:
					chunkNo = structDataChunk.chunkNo;
					startIndex = structDataChunk.startIndex;
					dataLength = structDataChunk.dataLength;
					useLength = structDataChunk.useLength;
					break;
				default:
					chunkNo = nearDataChunk.chunkNo;
					startIndex = nearDataChunk.startIndex;
					dataLength = nearDataChunk.dataLength;
					useLength = nearDataChunk.useLength;
					break;
				case 1:
					chunkNo = bendDataChunk.chunkNo;
					startIndex = bendDataChunk.startIndex;
					dataLength = bendDataChunk.dataLength;
					useLength = bendDataChunk.useLength;
					break;
				}
				return new ChunkData
				{
					chunkNo = chunkNo,
					startIndex = startIndex,
					dataLength = dataLength,
					useLength = useLength
				};
			}

			public ChunkData GetRefChunk(int type)
			{
				int chunkNo;
				int startIndex;
				int dataLength;
				int useLength;
				switch (type)
				{
				case 0:
					chunkNo = structRefChunk.chunkNo;
					startIndex = structRefChunk.startIndex;
					dataLength = structRefChunk.dataLength;
					useLength = structRefChunk.useLength;
					break;
				default:
					chunkNo = nearRefChunk.chunkNo;
					startIndex = nearRefChunk.startIndex;
					dataLength = nearRefChunk.dataLength;
					useLength = nearRefChunk.useLength;
					break;
				case 1:
					chunkNo = bendRefChunk.chunkNo;
					startIndex = bendRefChunk.startIndex;
					dataLength = bendRefChunk.dataLength;
					useLength = bendRefChunk.useLength;
					break;
				}
				return new ChunkData
				{
					chunkNo = chunkNo,
					startIndex = startIndex,
					dataLength = dataLength,
					useLength = useLength
				};
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct DistanceJob : global::Unity.Jobs.IJobParallelFor
		{
			public float updatePower;

			public int runCount;

			public int type;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.RestoreDistanceConstraint.RestoreDistanceData> restoreDistanceDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.RestoreDistanceConstraint.RestoreDistanceGroupData> restoreDistanceGroupDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.ReferenceDataIndex> refDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> depthList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> frictionList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> outNextPosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			public unsafe void Execute(int index)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(outNextPosList);
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				global::Unity.Mathematics.float3 float5 = *(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3));
				float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + (index & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if (!particleFlag.IsValid() || particleFlag.IsFixed())
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks3 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				short restoreDistanceGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->restoreDistanceGroupIndex;
				if ((uint)restoreDistanceGroupIndex >> 31 << 31 != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				uint flag = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag;
				int startIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex;
				float scaleRatio = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleRatio;
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(restoreDistanceGroupDataList);
				CurveParam mass = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->mass;
				int useCurve = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->mass.useCurve;
				float velocityInfluence = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->velocityInfluence;
				float sval = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->structStiffness.sval;
				float eval = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->structStiffness.eval;
				float cval = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->structStiffness.cval;
				int useCurve2 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->structStiffness.useCurve;
				int chunkNo = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->structDataChunk.chunkNo;
				int num2 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->structDataChunk.startIndex;
				int chunkNo2 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->structRefChunk.chunkNo;
				int num3 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->structRefChunk.startIndex;
				int useBend = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->useBend;
				float sval2 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->bendStiffness.sval;
				float eval2 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->bendStiffness.eval;
				float cval2 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->bendStiffness.cval;
				int useCurve3 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->bendStiffness.useCurve;
				int chunkNo3 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->bendDataChunk.chunkNo;
				int startIndex2 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->bendDataChunk.startIndex;
				int dataLength = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->bendDataChunk.dataLength;
				int startIndex3 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->bendRefChunk.startIndex;
				int dataLength2 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->bendRefChunk.dataLength;
				int useLength = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->bendRefChunk.useLength;
				int useNear = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->useNear;
				float sval3 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->nearStiffness.sval;
				float eval3 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->nearStiffness.eval;
				float cval3 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->nearStiffness.cval;
				int useCurve4 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->nearStiffness.useCurve;
				int chunkNo4 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->nearDataChunk.chunkNo;
				int startIndex4 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->nearDataChunk.startIndex;
				int chunkNo5 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->nearRefChunk.chunkNo;
				int startIndex5 = ((RestoreDistanceGroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreDistanceGroupIndex * (long)(uint)sizeof(RestoreDistanceGroupData)))->nearRefChunk.startIndex;
				switch (type)
				{
				default:
					if (useNear != 1)
					{
						return;
					}
					num3 = startIndex5;
					sval = sval3;
					eval = eval3;
					cval = cval3;
					useCurve2 = useCurve4;
					num2 = startIndex4;
					break;
				case 1:
					if (useBend != 1)
					{
						return;
					}
					num3 = startIndex3;
					sval = sval2;
					eval = eval2;
					cval = cval2;
					useCurve2 = useCurve3;
					num2 = startIndex2;
					break;
				case 0:
					break;
				}
				long num4 = (index - startIndex + num3) & 0x1FFFFFFFFFFFFFFFL;
				void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(refDataList);
				int count = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks6 + num4 * (uint)sizeof(ReferenceDataIndex)))->count;
				if (count < 1)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(depthList);
				void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(frictionList);
				float t = *(float*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				int startIndex6 = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks6 + num4 * (uint)sizeof(ReferenceDataIndex)))->startIndex;
				float num5 = *(float*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				float num6 = new CurveParam
				{
					sval = sval,
					eval = eval,
					cval = cval,
					useCurve = useCurve2
				}.Evaluate(t);
				float num7 = updatePower;
				float num8 = mass.Evaluate(t);
				void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList);
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks9 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				int num9 = 0;
				float num10 = 0f;
				float num11 = 0f;
				float num12 = 0f;
				while (true)
				{
					long num13 = (startIndex6 + num2 + num9) & 0x1FFFFFFFFFFFFFFFL;
					void* unsafeBufferPointerWithoutChecks10 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(restoreDistanceDataList);
					ushort vertexIndex = ((RestoreDistanceData*)((byte*)unsafeBufferPointerWithoutChecks10 + num13 * (uint)sizeof(RestoreDistanceData)))->vertexIndex;
					ushort targetVertexIndex = ((RestoreDistanceData*)((byte*)unsafeBufferPointerWithoutChecks10 + num13 * (uint)sizeof(RestoreDistanceData)))->targetVertexIndex;
					if ((ushort)(vertexIndex | targetVertexIndex) != 0)
					{
						float length = ((RestoreDistanceData*)((byte*)unsafeBufferPointerWithoutChecks10 + num13 * (uint)sizeof(RestoreDistanceData)))->length;
						void* unsafeBufferPointerWithoutChecks11 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
						float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (targetVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (targetVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (targetVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						if (!((float)global::System.Math.Sqrt((z3 - z) * (z3 - z) + ((x3 - x) * (x3 - x) + (y3 - y) * (y3 - y))) < 1E-05f))
						{
							float num14;
							if (((flag >> 3) & 1) << 3 == 0)
							{
								num14 = scaleRatio * length;
							}
							else
							{
								void* unsafeBufferPointerWithoutChecks12 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList);
								float x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks12 + (targetVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
								float y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks12 + (targetVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
								float z4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks12 + (targetVertexIndex + startIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
								num14 = (scaleRatio * length + (float)global::System.Math.Sqrt((z4 - z2) * (z4 - z2) + ((x4 - x2) * (x4 - x2) + (y4 - y2) * (y4 - y2)))) * 0.5f;
							}
							float num15 = mass.Evaluate(*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(depthList) + ((targetVertexIndex + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)));
							float num16 = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(frictionList) + ((targetVertexIndex + startIndex) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
							float num17 = num10 + (x3 - x) * (((float)global::System.Math.Sqrt((z3 - z) * (z3 - z) + ((x3 - x) * (x3 - x) + (y3 - y) * (y3 - y))) - num14) * ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num6 * num7) & 0x7FFFFFFF) <= 2139095040u && !(num6 * num7 > 1f)) ? (num6 * num7) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num6 * num7) & 0x7FFFFFFF) <= 2139095040u && !(num6 * num7 > 1f)) ? (num6 * num7) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num6 * num7) & 0x7FFFFFFF) <= 2139095040u && !(num6 * num7 > 1f)) ? (num6 * num7) : 1f) : 0f) * ((num15 + num16 * 5f) / (num5 * 5f + num8 + (num15 + num16 * 5f)))) / (float)global::System.Math.Sqrt((z3 - z) * (z3 - z) + ((x3 - x) * (x3 - x) + (y3 - y) * (y3 - y))));
							float num18 = num11 + (y3 - y) * (((float)global::System.Math.Sqrt((z3 - z) * (z3 - z) + ((x3 - x) * (x3 - x) + (y3 - y) * (y3 - y))) - num14) * ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num6 * num7) & 0x7FFFFFFF) <= 2139095040u && !(num6 * num7 > 1f)) ? (num6 * num7) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num6 * num7) & 0x7FFFFFFF) <= 2139095040u && !(num6 * num7 > 1f)) ? (num6 * num7) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num6 * num7) & 0x7FFFFFFF) <= 2139095040u && !(num6 * num7 > 1f)) ? (num6 * num7) : 1f) : 0f) * ((num15 + num16 * 5f) / (num5 * 5f + num8 + (num15 + num16 * 5f)))) / (float)global::System.Math.Sqrt((z3 - z) * (z3 - z) + ((x3 - x) * (x3 - x) + (y3 - y) * (y3 - y))));
							num12 += (z3 - z) * (((float)global::System.Math.Sqrt((z3 - z) * (z3 - z) + ((x3 - x) * (x3 - x) + (y3 - y) * (y3 - y))) - num14) * ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num6 * num7) & 0x7FFFFFFF) <= 2139095040u && !(num6 * num7 > 1f)) ? (num6 * num7) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num6 * num7) & 0x7FFFFFFF) <= 2139095040u && !(num6 * num7 > 1f)) ? (num6 * num7) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num6 * num7) & 0x7FFFFFFF) <= 2139095040u && !(num6 * num7 > 1f)) ? (num6 * num7) : 1f) : 0f) * ((num15 + num16 * 5f) / (num5 * 5f + num8 + (num15 + num16 * 5f)))) / (float)global::System.Math.Sqrt((z3 - z) * (z3 - z) + ((x3 - x) * (x3 - x) + (y3 - y) * (y3 - y))));
							num11 = num18;
							num10 = num17;
						}
					}
					if (count == num9 + 1)
					{
						break;
					}
					num9++;
				}
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(outNextPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x + num10 / (float)count,
					y = y + num11 / (float)count,
					z = z + num12 / (float)count
				};
				void* unsafeBufferPointerWithoutChecks13 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
				float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks13 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks13 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks13 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks13 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x5 + (x + num10 / (float)count - x) * (1f - velocityInfluence),
					y = y5 + (y + num11 / (float)count - y) * (1f - velocityInfluence),
					z = (z + num12 / (float)count - z) * (1f - velocityInfluence) + z5
				};
			}
		}

		public const int StructType = 0;

		public const int BendType = 1;

		public const int NearType = 2;

		public const int TypeCount = 3;

		private FixedChunkNativeArray<RestoreDistanceData>[] dataList;

		private FixedChunkNativeArray<ReferenceDataIndex>[] refDataList;

		public FixedNativeList<RestoreDistanceGroupData> groupList;

		public override void Create()
		{
			groupList = new FixedNativeList<RestoreDistanceGroupData>();
			dataList = new FixedChunkNativeArray<RestoreDistanceData>[3];
			refDataList = new FixedChunkNativeArray<ReferenceDataIndex>[3];
			long num = -3L;
			long num2 = 0L;
			while (true)
			{
				FixedChunkNativeArray<RestoreDistanceData>[] array = dataList;
				FixedChunkNativeArray<RestoreDistanceData> fixedChunkNativeArray = new FixedChunkNativeArray<RestoreDistanceData>();
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (fixedChunkNativeArray != null)
				{
					object obj = fixedChunkNativeArray;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				if ((uint)(num + 3L) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2] = fixedChunkNativeArray;
				FixedChunkNativeArray<ReferenceDataIndex>[] array2 = refDataList;
				FixedChunkNativeArray<ReferenceDataIndex> fixedChunkNativeArray2 = new FixedChunkNativeArray<ReferenceDataIndex>();
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (fixedChunkNativeArray2 != null)
				{
					object obj2 = fixedChunkNativeArray2;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				if ((uint)(num + 3L) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)num2] = fixedChunkNativeArray2;
				if ((ulong)num >= ulong.MaxValue)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public override void Release()
		{
			groupList.Dispose();
			long num = 4L;
			while (true)
			{
				dataList[(nint)(num + -4L)].Dispose();
				refDataList[(nint)(num + -4L)].Dispose();
				if (num + 1L == 7L)
				{
					break;
				}
				num++;
			}
			dataList = null;
			refDataList = null;
		}

		public int AddGroup(int teamId, BezierParam mass, float velocityInfluence, BezierParam structStiffness, RestoreDistanceData[] structDataArray, ReferenceDataIndex[] structRefDataArray, bool useBend, BezierParam bendStiffness, RestoreDistanceData[] bendDataArray, ReferenceDataIndex[] bendRefDataArray, bool useNear, BezierParam nearStiffness, RestoreDistanceData[] nearDataArray, ReferenceDataIndex[] nearRefDataArray)
		{
			if (structDataArray != null)
			{
				if (structRefDataArray == null)
				{
					return -1;
				}
				if (structDataArray.Length == 0)
				{
					return -1;
				}
				if (structRefDataArray.Length == 0)
				{
					return -1;
				}
				PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
				CurveParam mass2 = default;
				mass2.Setup(mass);
				CurveParam structStiffness2 = default;
				structStiffness2.Setup(structStiffness);
				ChunkData structDataChunk = dataList[0].AddChunk(structDataArray.Length);
				ChunkData structRefChunk = refDataList[0].AddChunk(structRefDataArray.Length);
				dataList[0].ToJobArray().CopyFromFast(structDataChunk.startIndex, structDataArray);
				refDataList[0].ToJobArray().CopyFromFast(structRefChunk.startIndex, structRefDataArray);
				int useNear2;
				ChunkData bendRefChunk;
				ChunkData bendDataChunk;
				CurveParam bendStiffness2;
				int useBend2;
				ChunkData nearDataChunk;
				if (bendDataArray == null)
				{
					bool num = useBend;
					bool num2 = useNear;
					nearDataChunk = default;
					useNear2 = (num2 ? 1 : 0);
					bendRefChunk = default;
					bendDataChunk = default;
					bendStiffness2 = default;
					useBend2 = (num ? 1 : 0);
				}
				else if (bendDataArray.Length == 0)
				{
					bool num3 = useBend;
					bool num4 = useNear;
					nearDataChunk = default;
					useNear2 = (num4 ? 1 : 0);
					bendRefChunk = default;
					bendDataChunk = default;
					bendStiffness2 = default;
					useBend2 = (num3 ? 1 : 0);
				}
				else
				{
					bendStiffness2 = default;
					bendStiffness2.Setup(bendStiffness);
					bendDataChunk = dataList[1].AddChunk(bendDataArray.Length);
					FixedChunkNativeArray<ReferenceDataIndex>[] array = refDataList;
					int num5 = array.Length;
					bendRefChunk = array[1].AddChunk(bendRefDataArray.Length);
					dataList[1].ToJobArray().CopyFromFast(bendDataChunk.startIndex, bendDataArray);
					refDataList[1].ToJobArray().CopyFromFast(bendRefChunk.startIndex, bendRefDataArray);
					bool num6 = useBend;
					bool num7 = useNear;
					nearDataChunk = default;
					useNear2 = (num7 ? 1 : 0);
					useBend2 = (num6 ? 1 : 0);
				}
				CurveParam nearStiffness2;
				ChunkData nearRefChunk;
				if (nearDataArray == null)
				{
					nearRefChunk = default;
					nearStiffness2 = default;
					return groupList.Add(new RestoreDistanceGroupData
					{
						teamId = teamId,
						mass = mass2,
						velocityInfluence = velocityInfluence,
						structStiffness = structStiffness2,
						structDataChunk = structDataChunk,
						structRefChunk = structRefChunk,
						useBend = useBend2,
						bendStiffness = bendStiffness2,
						bendDataChunk = bendDataChunk,
						bendRefChunk = bendRefChunk,
						useNear = useNear2,
						nearStiffness = nearStiffness2,
						nearDataChunk = nearDataChunk,
						nearRefChunk = nearRefChunk
					});
				}
				if (nearDataArray.Length == 0)
				{
					nearRefChunk = default;
					nearStiffness2 = default;
					return groupList.Add(new RestoreDistanceGroupData
					{
						teamId = teamId,
						mass = mass2,
						velocityInfluence = velocityInfluence,
						structStiffness = structStiffness2,
						structDataChunk = structDataChunk,
						structRefChunk = structRefChunk,
						useBend = useBend2,
						bendStiffness = bendStiffness2,
						bendDataChunk = bendDataChunk,
						bendRefChunk = bendRefChunk,
						useNear = useNear2,
						nearStiffness = nearStiffness2,
						nearDataChunk = nearDataChunk,
						nearRefChunk = nearRefChunk
					});
				}
				nearStiffness2 = default;
				nearStiffness2.Setup(nearStiffness);
				nearDataChunk = dataList[2].AddChunk(nearDataArray.Length);
				FixedChunkNativeArray<ReferenceDataIndex>[] array2 = refDataList;
				int num8 = array2.Length;
				nearRefChunk = array2[2].AddChunk(nearRefDataArray.Length);
				dataList[2].ToJobArray().CopyFromFast(nearDataChunk.startIndex, nearDataArray);
				refDataList[2].ToJobArray().CopyFromFast(nearRefChunk.startIndex, nearRefDataArray);
				return groupList.Add(new RestoreDistanceGroupData
				{
					teamId = teamId,
					mass = mass2,
					velocityInfluence = velocityInfluence,
					structStiffness = structStiffness2,
					structDataChunk = structDataChunk,
					structRefChunk = structRefChunk,
					useBend = useBend2,
					bendStiffness = bendStiffness2,
					bendDataChunk = bendDataChunk,
					bendRefChunk = bendRefChunk,
					useNear = useNear2,
					nearStiffness = nearStiffness2,
					nearDataChunk = nearDataChunk,
					nearRefChunk = nearRefChunk
				});
			}
			return -1;
		}

		public override void RemoveTeam(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.restoreDistanceGroupIndex >> 31 << 31 != 0)
			{
				return;
			}
			RestoreDistanceGroupData restoreDistanceGroupData = groupList[teamData.restoreDistanceGroupIndex];
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int useLength2;
				int startIndex3;
				int chunkNo3;
				int num3;
				int useLength3;
				int startIndex4;
				int chunkNo4;
				int num4;
				switch (num)
				{
				case 0:
				{
					int dataLength5 = restoreDistanceGroupData.structDataChunk.dataLength;
					int chunkNo7 = restoreDistanceGroupData.structDataChunk.chunkNo;
					int startIndex7 = restoreDistanceGroupData.structDataChunk.startIndex;
					int useLength5 = restoreDistanceGroupData.structDataChunk.useLength;
					int dataLength6 = restoreDistanceGroupData.structRefChunk.dataLength;
					int chunkNo8 = restoreDistanceGroupData.structRefChunk.chunkNo;
					int startIndex8 = restoreDistanceGroupData.structRefChunk.startIndex;
					useLength2 = restoreDistanceGroupData.structRefChunk.useLength;
					startIndex3 = startIndex8;
					chunkNo3 = chunkNo8;
					num3 = dataLength6;
					useLength3 = useLength5;
					startIndex4 = startIndex7;
					chunkNo4 = chunkNo7;
					num4 = dataLength5;
					break;
				}
				case 1:
				{
					int dataLength3 = restoreDistanceGroupData.bendDataChunk.dataLength;
					int chunkNo5 = restoreDistanceGroupData.bendDataChunk.chunkNo;
					int startIndex5 = restoreDistanceGroupData.bendDataChunk.startIndex;
					int useLength4 = restoreDistanceGroupData.bendDataChunk.useLength;
					int dataLength4 = restoreDistanceGroupData.bendRefChunk.dataLength;
					int chunkNo6 = restoreDistanceGroupData.bendRefChunk.chunkNo;
					int startIndex6 = restoreDistanceGroupData.bendRefChunk.startIndex;
					useLength2 = restoreDistanceGroupData.bendRefChunk.useLength;
					startIndex3 = startIndex6;
					chunkNo3 = chunkNo6;
					num3 = dataLength4;
					useLength3 = useLength4;
					startIndex4 = startIndex5;
					chunkNo4 = chunkNo5;
					num4 = dataLength3;
					break;
				}
				default:
				{
					int dataLength = restoreDistanceGroupData.nearDataChunk.dataLength;
					int chunkNo = restoreDistanceGroupData.nearDataChunk.chunkNo;
					int startIndex = restoreDistanceGroupData.nearDataChunk.startIndex;
					int useLength = restoreDistanceGroupData.nearDataChunk.useLength;
					int dataLength2 = restoreDistanceGroupData.nearRefChunk.dataLength;
					int chunkNo2 = restoreDistanceGroupData.nearRefChunk.chunkNo;
					int startIndex2 = restoreDistanceGroupData.nearRefChunk.startIndex;
					useLength2 = restoreDistanceGroupData.nearRefChunk.useLength;
					startIndex3 = startIndex2;
					chunkNo3 = chunkNo2;
					num3 = dataLength2;
					useLength3 = useLength;
					startIndex4 = startIndex;
					chunkNo4 = chunkNo;
					num4 = dataLength;
					break;
				}
				}
				if (num4 >= 1)
				{
					dataList[(nint)num2].RemoveChunk(new ChunkData
					{
						chunkNo = chunkNo4,
						startIndex = startIndex4,
						dataLength = num4,
						useLength = useLength3
					});
				}
				if (num3 >= 1)
				{
					refDataList[(nint)num2].RemoveChunk(new ChunkData
					{
						chunkNo = chunkNo3,
						startIndex = startIndex3,
						dataLength = num3,
						useLength = useLength2
					});
				}
				if (num2 + 1L == 3L)
				{
					break;
				}
				num++;
				num2++;
			}
			groupList.Remove(teamData.restoreDistanceGroupIndex);
		}

		public void ChangeParam(int teamId, BezierParam mass, float velocityInfluence, BezierParam structStiffness, bool useBend, BezierParam bendStiffness, bool useNear, BezierParam nearStiffness)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.restoreDistanceGroupIndex >> 31 << 31 == 0)
			{
				RestoreDistanceGroupData restoreDistanceGroupData = groupList[teamData.restoreDistanceGroupIndex];
				CurveParam mass2 = restoreDistanceGroupData.mass;
				mass2.Setup(mass);
				CurveParam structStiffness2 = restoreDistanceGroupData.structStiffness;
				structStiffness2.Setup(structStiffness);
				CurveParam bendStiffness2 = restoreDistanceGroupData.bendStiffness;
				bendStiffness2.Setup(bendStiffness);
				CurveParam nearStiffness2 = restoreDistanceGroupData.nearStiffness;
				nearStiffness2.Setup(nearStiffness);
				groupList[teamData.restoreDistanceGroupIndex] = new RestoreDistanceGroupData
				{
					teamId = restoreDistanceGroupData.teamId,
					mass = mass2,
					velocityInfluence = velocityInfluence,
					structStiffness = structStiffness2,
					structDataChunk = restoreDistanceGroupData.structDataChunk,
					structRefChunk = restoreDistanceGroupData.structRefChunk,
					useBend = (useBend ? 1 : 0),
					bendStiffness = bendStiffness2,
					bendDataChunk = restoreDistanceGroupData.bendDataChunk,
					bendRefChunk = restoreDistanceGroupData.bendRefChunk,
					useNear = (useNear ? 1 : 0),
					nearStiffness = nearStiffness2,
					nearDataChunk = restoreDistanceGroupData.nearDataChunk,
					nearRefChunk = restoreDistanceGroupData.nearRefChunk
				};
			}
		}

		public override int GetIterationCount()
		{
			return iteration;
		}

		public override global::Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, global::Unity.Jobs.JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			int num = 6;
			long num2 = 6L;
			global::Unity.Jobs.JobHandle jobHandle2 = jobHandle;
			while (true)
			{
				FixedChunkNativeArray<RestoreDistanceData>[] array = dataList;
				if ((uint)(num + -4) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (array[(nint)(num2 + -4L)].Count != 0)
				{
					FixedChunkNativeArray<RestoreDistanceData>[] array2 = dataList;
					if ((uint)(num + -4) >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					FixedChunkNativeArray<RestoreDistanceData> fixedChunkNativeArray = array2[(nint)(num2 + -4L)];
					if (fixedChunkNativeArray == null)
					{
						throw new global::System.NullReferenceException();
					}
					FixedNativeList<RestoreDistanceGroupData> fixedNativeList = groupList;
					if (fixedNativeList == null)
					{
						throw new global::System.NullReferenceException();
					}
					FixedChunkNativeArray<ReferenceDataIndex>[] array3 = refDataList;
					if ((uint)(num + -4) >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					FixedChunkNativeArray<ReferenceDataIndex> fixedChunkNativeArray2 = array3[(nint)(num2 + -4L)];
					if (fixedChunkNativeArray2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					MagicaPhysicsManager manager = Manager;
					if (manager is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Unity.Collections.NativeArray<global::MagicaCloth.RestoreDistanceConstraint.RestoreDistanceData> restoreDistanceDataList = fixedChunkNativeArray.ToJobArray();
					global::Unity.Collections.NativeArray<global::MagicaCloth.RestoreDistanceConstraint.RestoreDistanceGroupData> restoreDistanceGroupDataList = fixedNativeList.ToJobArray();
					global::Unity.Collections.NativeArray<global::MagicaCloth.ReferenceDataIndex> nativeArray = fixedChunkNativeArray2.ToJobArray();
					FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager.Team.teamDataList;
					MagicaPhysicsManager manager2 = Manager;
					if (manager2 is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
					FixedChunkNativeArray<int> teamIdList = manager2.Particle.teamIdList;
					MagicaPhysicsManager manager3 = Manager;
					if (manager3 is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Unity.Collections.NativeArray<int> teamIdList2 = teamIdList.ToJobArray();
					FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = manager3.Particle.flagList;
					MagicaPhysicsManager manager4 = Manager;
					if (manager4 is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
					FixedChunkNativeArray<float> depthList = manager4.Particle.depthList;
					MagicaPhysicsManager manager5 = Manager;
					if (manager5 is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Unity.Collections.NativeArray<float> depthList2 = depthList.ToJobArray();
					FixedChunkNativeArray<float> frictionList = manager5.Particle.frictionList;
					MagicaPhysicsManager manager6 = Manager;
					if (manager6 is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Unity.Collections.NativeArray<float> frictionList2 = frictionList.ToJobArray();
					FixedChunkNativeArray<global::Unity.Mathematics.float3> basePosList = manager6.Particle.basePosList;
					MagicaPhysicsManager manager7 = Manager;
					if (manager7 is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList2 = basePosList.ToJobArray();
					FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager7.Particle.InNextPosList;
					MagicaPhysicsManager manager8 = Manager;
					if (manager8 is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
					FixedChunkNativeArray<global::Unity.Mathematics.float3> outNextPosList = manager8.Particle.OutNextPosList;
					MagicaPhysicsManager manager9 = Manager;
					if (manager9 is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> outNextPosList2 = outNextPosList.ToJobArray();
					FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager9.Particle.posList;
					MagicaPhysicsManager manager10 = Manager;
					if (manager10 is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
					jobHandle2 = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager10.Particle.Length, jobData: new DistanceJob
					{
						updatePower = updatePower,
						runCount = runCount,
						type = num + -4,
						restoreDistanceDataList = restoreDistanceDataList,
						restoreDistanceGroupDataList = restoreDistanceGroupDataList,
						refDataList = nativeArray,
						teamDataList = teamDataList2,
						teamIdList = teamIdList2,
						flagList = flagList2,
						depthList = depthList2,
						frictionList = frictionList2,
						basePosList = basePosList2,
						nextPosList = nextPosList,
						outNextPosList = outNextPosList2,
						posList = posList2
					}, innerloopBatchCount: 64, dependsOn: jobHandle2);
					Manager.Particle.SwitchingNextPosList();
				}
				if (num == 4)
				{
					break;
				}
				num += -1;
				num2 += -1L;
			}
			return jobHandle2;
		}
	}
}
