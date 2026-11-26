using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class RestoreRotationConstraint : PhysicsManagerConstraint
	{
		[global::System.SerializableAttribute]
		public struct RotationData
		{
			public ushort vertexIndex;

			public ushort targetVertexIndex;

			public global::Unity.Mathematics.float3 localPos;

			public bool IsValid()
			{
				if (vertexIndex != 0)
				{
					return true;
				}
				return targetVertexIndex != 0;
			}
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public CurveParam restorePower;

			public float velocityInfluence;

			public ChunkData dataChunk;

			public ChunkData refChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct RotationJob : global::Unity.Jobs.IJobParallelFor
		{
			public float updatePower;

			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.RestoreRotationConstraint.RotationData> dataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.RestoreRotationConstraint.GroupData> groupList;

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
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> frictionList;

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
				if ((byte)(sbyte)((byte)((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag & (byte)1) == (byte)0)
				{
					return;
				}
				short restoreRotationGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->restoreRotationGroupIndex;
				if ((uint)restoreRotationGroupIndex >> 31 << 31 != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				float x2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleDirection.x;
				float y2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleDirection.y;
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupList);
				int startIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex;
				float z2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleDirection.z;
				int teamId = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreRotationGroupIndex * (long)(uint)sizeof(GroupData)))->teamId;
				int active = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreRotationGroupIndex * (long)(uint)sizeof(GroupData)))->active;
				CurveParam restorePower = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreRotationGroupIndex * (long)(uint)sizeof(GroupData)))->restorePower;
				float velocityInfluence = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreRotationGroupIndex * (long)(uint)sizeof(GroupData)))->velocityInfluence;
				int chunkNo = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreRotationGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.chunkNo;
				int startIndex2 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreRotationGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.startIndex;
				int dataLength = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreRotationGroupIndex * (long)(uint)sizeof(GroupData)))->dataChunk.dataLength;
				int startIndex3 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreRotationGroupIndex * (long)(uint)sizeof(GroupData)))->refChunk.startIndex;
				int dataLength2 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks5 + (long)(ushort)restoreRotationGroupIndex * (long)(uint)sizeof(GroupData)))->refChunk.dataLength;
				if (active == 0)
				{
					return;
				}
				long num2 = (index - startIndex + startIndex3) & 0x1FFFFFFFFFFFFFFFL;
				void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(refDataList);
				int count = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks6 + num2 * (uint)sizeof(ReferenceDataIndex)))->count;
				if (count < 1)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(depthList);
				int startIndex4 = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks6 + num2 * (uint)sizeof(ReferenceDataIndex)))->startIndex;
				double num3 = global::System.Math.Pow(1f - restorePower.Evaluate(*(float*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float))), updatePower);
				int num4 = 0;
				float num5 = 0f;
				float num6 = 0f;
				float num7 = 0f;
				while (true)
				{
					long num8 = (startIndex2 + startIndex4 + num4) & 0xFFFFFFFFFFFFFFFL;
					void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
					ushort vertexIndex = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks8 + num8 * (uint)sizeof(RotationData)))->vertexIndex;
					ushort targetVertexIndex = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks8 + num8 * (uint)sizeof(RotationData)))->targetVertexIndex;
					if ((ushort)(targetVertexIndex | vertexIndex) != 0)
					{
						float x3 = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks8 + num8 * (uint)sizeof(RotationData)))->localPos.x;
						void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList);
						float y3 = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks8 + num8 * (uint)sizeof(RotationData)))->localPos.y;
						float z3 = ((RotationData*)((byte*)unsafeBufferPointerWithoutChecks8 + num8 * (uint)sizeof(RotationData)))->localPos.z;
						void* unsafeBufferPointerWithoutChecks10 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
						float x4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + ((startIndex + targetVertexIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
						float y4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + ((startIndex + targetVertexIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
						float z4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + ((startIndex + targetVertexIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
						float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks9 + ((startIndex + targetVertexIndex) & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
						float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + (startIndex + targetVertexIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
						float y5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + (startIndex + targetVertexIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
						float z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks10 + (startIndex + targetVertexIndex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
						global::Unity.Mathematics.quaternion quaternion2 = MathUtility.FromToRotation(new global::Unity.Mathematics.float3
						{
							x = x - x5,
							y = y - y5,
							z = z - z5
						}, new global::Unity.Mathematics.float3
						{
							x = x2 * x3 + w * (z2 * z3 * y4 - y2 * y3 * z4 + (z2 * z3 * y4 - y2 * y3 * z4)) + (y4 * (y2 * y3 * x4 - x2 * x3 * y4 + (y2 * y3 * x4 - x2 * x3 * y4)) - z4 * (x2 * x3 * z4 - z2 * z3 * x4 + (x2 * x3 * z4 - z2 * z3 * x4))),
							y = y2 * y3 + w * (x2 * x3 * z4 - z2 * z3 * x4 + (x2 * x3 * z4 - z2 * z3 * x4)) + (z4 * (z2 * z3 * y4 - y2 * y3 * z4 + (z2 * z3 * y4 - y2 * y3 * z4)) - x4 * (y2 * y3 * x4 - x2 * x3 * y4 + (y2 * y3 * x4 - x2 * x3 * y4))),
							z = z2 * z3 + w * (y2 * y3 * x4 - x2 * x3 * y4 + (y2 * y3 * x4 - x2 * x3 * y4)) + (x4 * (x2 * x3 * z4 - z2 * z3 * x4 + (x2 * x3 * z4 - z2 * z3 * x4)) - y4 * (z2 * z3 * y4 - y2 * y3 * z4 + (z2 * z3 * y4 - y2 * y3 * z4)))
						}, 1f - (float)num3);
						float num9 = num5 + (x5 + (x - x5 + ((z - z5) * quaternion2.value.y - quaternion2.value.z * (y - y5) + ((z - z5) * quaternion2.value.y - quaternion2.value.z * (y - y5))) * quaternion2.value.w + (quaternion2.value.y * (quaternion2.value.x * (y - y5) - quaternion2.value.y * (x - x5) + (quaternion2.value.x * (y - y5) - quaternion2.value.y * (x - x5))) - quaternion2.value.z * (quaternion2.value.z * (x - x5) - (z - z5) * quaternion2.value.x + (quaternion2.value.z * (x - x5) - (z - z5) * quaternion2.value.x)))) - x);
						float num10 = num6 + (y5 + (y - y5 + (quaternion2.value.z * (x - x5) - (z - z5) * quaternion2.value.x + (quaternion2.value.z * (x - x5) - (z - z5) * quaternion2.value.x)) * quaternion2.value.w + (quaternion2.value.z * ((z - z5) * quaternion2.value.y - quaternion2.value.z * (y - y5) + ((z - z5) * quaternion2.value.y - quaternion2.value.z * (y - y5))) - quaternion2.value.x * (quaternion2.value.x * (y - y5) - quaternion2.value.y * (x - x5) + (quaternion2.value.x * (y - y5) - quaternion2.value.y * (x - x5))))) - y);
						num7 += z5 + (z - z5 + quaternion2.value.w * (quaternion2.value.x * (y - y5) - quaternion2.value.y * (x - x5) + (quaternion2.value.x * (y - y5) - quaternion2.value.y * (x - x5))) + (quaternion2.value.x * (quaternion2.value.z * (x - x5) - (z - z5) * quaternion2.value.x + (quaternion2.value.z * (x - x5) - (z - z5) * quaternion2.value.x)) - quaternion2.value.y * ((z - z5) * quaternion2.value.y - quaternion2.value.z * (y - y5) + ((z - z5) * quaternion2.value.y - quaternion2.value.z * (y - y5))))) - z;
						num6 = num10;
						num5 = num9;
					}
					if (count == num4 + 1)
					{
						break;
					}
					num4++;
				}
				float num11 = *(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(frictionList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(outNextPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x + num5 * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) : 0f) / (float)count,
					y = y + num6 * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) : 0f) / (float)count,
					z = z + num7 * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) : 0f) / (float)count
				};
				void* unsafeBufferPointerWithoutChecks11 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
				float x6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				*(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x6 + (x + num5 * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) : 0f) / (float)count - x) * (1f - velocityInfluence),
					y = y6 + (y + num6 * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) : 0f) / (float)count - y) * (1f - velocityInfluence),
					z = z6 + (1f - velocityInfluence) * (z + num7 * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num11 * -0.5f + 1f) & 0x7FFFFFFF) <= 2139095040u && !(num11 * -0.5f + 1f > 1f)) ? (num11 * -0.5f + 1f) : 1f) : 0f) / (float)count - z)
				};
			}
		}

		private FixedChunkNativeArray<RotationData> dataList;

		private FixedChunkNativeArray<ReferenceDataIndex> refDataList;

		public FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<RotationData>();
			refDataList = new FixedChunkNativeArray<ReferenceDataIndex>();
			groupList = new FixedNativeList<GroupData>();
		}

		public override void Release()
		{
			dataList.Dispose();
			refDataList.Dispose();
			groupList.Dispose();
		}

		public int AddGroup(int teamId, bool active, BezierParam power, float velocityInfluence, RotationData[] dataArray, ReferenceDataIndex[] refDataArray)
		{
			if (dataArray != null)
			{
				if (refDataArray == null)
				{
					return -1;
				}
				if (dataArray.Length == 0)
				{
					return -1;
				}
				if (refDataArray.Length == 0)
				{
					return -1;
				}
				PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
				CurveParam restorePower = default;
				restorePower.Setup(power);
				ChunkData dataChunk = dataList.AddChunk(dataArray.Length);
				ChunkData refChunk = refDataList.AddChunk(refDataArray.Length);
				dataList.ToJobArray().CopyFromFast(dataChunk.startIndex, dataArray);
				refDataList.ToJobArray().CopyFromFast(refChunk.startIndex, refDataArray);
				return groupList.Add(new GroupData
				{
					teamId = teamId,
					active = (active ? 1 : 0),
					restorePower = restorePower,
					velocityInfluence = velocityInfluence,
					dataChunk = dataChunk,
					refChunk = refChunk
				});
			}
			return -1;
		}

		public override void RemoveTeam(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.restoreRotationGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.restoreRotationGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				refDataList.RemoveChunk(groupData.refChunk);
				groupList.Remove(teamData.restoreRotationGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, BezierParam power, float velocityInfluence)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.restoreRotationGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.restoreRotationGroupIndex];
				CurveParam restorePower = groupData.restorePower;
				restorePower.Setup(power);
				groupList[teamData.restoreRotationGroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					active = (active ? 1 : 0),
					restorePower = restorePower,
					velocityInfluence = velocityInfluence,
					dataChunk = groupData.dataChunk,
					refChunk = groupData.refChunk
				};
			}
		}

		public override global::Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, global::Unity.Jobs.JobHandle jobHandle)
		{
			global::Unity.Jobs.JobHandle result;
			if (groupList.Count == 0)
			{
				result = jobHandle;
			}
			else
			{
				FixedChunkNativeArray<RotationData> fixedChunkNativeArray = dataList;
				FixedNativeList<GroupData> fixedNativeList = groupList;
				if (fixedNativeList == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixedChunkNativeArray<ReferenceDataIndex> fixedChunkNativeArray2 = refDataList;
				if (fixedChunkNativeArray2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				MagicaPhysicsManager manager = Manager;
				if (manager is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.RestoreRotationConstraint.RotationData> nativeArray = fixedChunkNativeArray.ToJobArray();
				global::Unity.Collections.NativeArray<global::MagicaCloth.RestoreRotationConstraint.GroupData> nativeArray2 = fixedNativeList.ToJobArray();
				global::Unity.Collections.NativeArray<global::MagicaCloth.ReferenceDataIndex> nativeArray3 = fixedChunkNativeArray2.ToJobArray();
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
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> baseRotList = manager5.Particle.baseRotList;
				MagicaPhysicsManager manager6 = Manager;
				if (manager6 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList2 = baseRotList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager6.Particle.InNextPosList;
				MagicaPhysicsManager manager7 = Manager;
				if (manager7 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
				FixedChunkNativeArray<float> frictionList = manager7.Particle.frictionList;
				MagicaPhysicsManager manager8 = Manager;
				if (manager8 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<float> frictionList2 = frictionList.ToJobArray();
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
				result = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager10.Particle.Length, jobData: new RotationJob
				{
					updatePower = updatePower,
					runCount = runCount,
					dataList = nativeArray,
					groupList = nativeArray2,
					refDataList = nativeArray3,
					teamDataList = teamDataList2,
					teamIdList = teamIdList2,
					flagList = flagList2,
					depthList = depthList2,
					baseRotList = baseRotList2,
					nextPosList = nextPosList,
					frictionList = frictionList2,
					outNextPosList = outNextPosList2,
					posList = posList2
				}, innerloopBatchCount: 64, dependsOn: jobHandle);
				Manager.Particle.SwitchingNextPosList();
			}
			return result;
		}
	}
}
