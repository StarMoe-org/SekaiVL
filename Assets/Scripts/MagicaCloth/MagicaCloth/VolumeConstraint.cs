using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class VolumeConstraint : PhysicsManagerConstraint
	{
		[global::System.SerializableAttribute]
		public struct VolumeData
		{
			public int vindex0;

			public int vindex1;

			public int vindex2;

			public int vindex3;

			public global::Unity.Mathematics.float3x3 ivMat;

			public float depth;

			public int direction;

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
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public CurveParam stretchStiffness;

			public CurveParam shearStiffness;

			public ChunkData dataChunk;

			public ChunkData groupIndexChunk;

			public ChunkData refDataChunk;

			public ChunkData writeDataChunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct VolumeCalcJob : global::Unity.Jobs.IJobParallelFor
		{
			public float updatePower;

			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.VolumeConstraint.GroupData> groupDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.VolumeConstraint.VolumeData> dataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<short> groupIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> writeBuffer;

			public unsafe void Execute(int index)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(dataList);
				int vindex = ((VolumeData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(VolumeData)))->vindex0;
				int vindex2 = ((VolumeData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(VolumeData)))->vindex1;
				global::Unity.Mathematics.float3 c = ((VolumeData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(VolumeData)))->ivMat.c2;
				global::Unity.Mathematics.float3x3 float3x5 = ((VolumeData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(VolumeData)))->ivMat;
				global::Unity.Mathematics.float3 c2 = ((VolumeData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(VolumeData)))->ivMat.c1;
				global::Unity.Mathematics.float3 c3 = ((VolumeData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(VolumeData)))->ivMat.c0;
				int vindex3 = ((VolumeData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(VolumeData)))->vindex2;
				int vindex4 = ((VolumeData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(VolumeData)))->vindex3;
				if (vindex < 1 || vindex2 < 1)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupIndexList);
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupDataList);
				float depth = ((VolumeData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(VolumeData)))->depth;
				short num = *(short*)((byte*)unsafeBufferPointerWithoutChecks2 + (index & 0x7FFFFFFFFFFFFFFFL) * (uint)sizeof(short));
				int writeIndex = ((VolumeData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(VolumeData)))->writeIndex0;
				int writeIndex2 = ((VolumeData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(VolumeData)))->writeIndex1;
				int writeIndex3 = ((VolumeData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(VolumeData)))->writeIndex2;
				int writeIndex4 = ((VolumeData*)((byte*)unsafeBufferPointerWithoutChecks + index * (uint)sizeof(VolumeData)))->writeIndex3;
				int teamId = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + num * (uint)sizeof(GroupData)))->teamId;
				int active = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + num * (uint)sizeof(GroupData)))->active;
				CurveParam stretchStiffness = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + num * (uint)sizeof(GroupData)))->stretchStiffness;
				CurveParam shearStiffness = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + num * (uint)sizeof(GroupData)))->shearStiffness;
				int chunkNo = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + num * (uint)sizeof(GroupData)))->writeDataChunk.chunkNo;
				int startIndex = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + num * (uint)sizeof(GroupData)))->writeDataChunk.startIndex;
				if (teamId == 0 || active == 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				if ((byte)(sbyte)((byte)((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + teamId * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag & (byte)1) == (byte)0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + teamId * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				int startIndex2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks4 + teamId * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex;
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + vindex) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + vindex) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + vindex) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + vindex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + vindex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + vindex2) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + vindex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + vindex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + vindex3) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + vindex4) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + vindex4) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (startIndex2 + vindex4) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				double num2 = global::System.Math.Pow(1f - stretchStiffness.Evaluate(depth), updatePower);
				double num3 = global::System.Math.Pow(1f - shearStiffness.Evaluate(depth), updatePower);
				global::Unity.Mathematics.float3x3 float3x6 = default;
				float3x6[0] = c3;
				global::Unity.Mathematics.float3x3 float3x7 = float3x6;
				float3x7[1] = c2;
				global::Unity.Mathematics.float3x3 float3x8 = float3x7;
				float3x8[2] = c;
				int num4 = 0;
				int num5 = 1;
				global::Unity.Mathematics.float3x3 float3x9 = float3x8;
				float num6 = 0f;
				float num7 = 0f;
				float num8 = 0f;
				float num9 = 0f;
				float num10 = 0f;
				float num11 = 0f;
				float num12 = 0f;
				float num13 = 0f;
				float num14 = 0f;
				float num15 = 0f;
				float num16 = 0f;
				float num17 = 0f;
				while (true)
				{
					int num18 = 0;
					global::Unity.Mathematics.float3x3 float3x11;
					global::Unity.Mathematics.float3x3 float3x16;
					while (true)
					{
						global::Unity.Mathematics.float3x3 float3x10 = float3x9;
						ref global::Unity.Mathematics.float3 reference = ref float3x10[num4];
						float x5 = reference.x;
						float y5 = reference.y;
						float z5 = reference.z;
						float3x11 = float3x10;
						ref global::Unity.Mathematics.float3 reference2 = ref float3x11[num18];
						float x6 = reference2.x;
						float y6 = reference2.y;
						float z6 = reference2.z;
						global::Unity.Mathematics.float3x4 float3x12 = default;
						float3x12[0] = default;
						global::Unity.Mathematics.float3x4 float3x13 = float3x12;
						int num19 = 0;
						global::Unity.Mathematics.float3x4 float3x18;
						while (true)
						{
							global::Unity.Mathematics.float3x4 float3x14 = float3x13;
							ref global::Unity.Mathematics.float3 reference3 = ref float3x14[num19 + 1];
							global::Unity.Mathematics.float3x3 float3x15 = float3x5;
							float num20 = float3x15[num4][num19];
							float3x16 = float3x15;
							float num21 = float3x16[num18][num19];
							reference3 = new global::Unity.Mathematics.float3
							{
								x = ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) * num20 + ((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * num21,
								y = ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6) * num20 + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * num21,
								z = ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) * num20 + ((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * num21
							};
							global::Unity.Mathematics.float3x4 float3x17 = float3x14;
							ref global::Unity.Mathematics.float3 reference4 = ref float3x17[0];
							float x7 = reference4.x;
							float y7 = reference4.y;
							float z7 = reference4.z;
							float3x18 = float3x17;
							ref global::Unity.Mathematics.float3 reference5 = ref float3x18[num19 + 1];
							float x8 = reference5.x;
							float y8 = reference5.y;
							float z8 = reference5.z;
							reference4 = new global::Unity.Mathematics.float3
							{
								x = x7 - x8,
								y = y7 - y8,
								z = z7 - z8
							};
							if (num19 + 1 == 3)
							{
								break;
							}
							float3x13 = float3x18;
							num19++;
							float3x5 = float3x16;
						}
						global::Unity.Mathematics.float3x4 float3x19 = float3x18;
						ref global::Unity.Mathematics.float3 reference6 = ref float3x19[0];
						float x9 = reference6.x;
						float y9 = reference6.y;
						float z9 = reference6.z;
						global::Unity.Mathematics.float3x4 float3x20 = float3x19;
						ref global::Unity.Mathematics.float3 reference7 = ref float3x20[1];
						float x10 = reference7.x;
						float y10 = reference7.y;
						float z10 = reference7.z;
						global::Unity.Mathematics.float3x4 float3x21 = float3x20;
						ref global::Unity.Mathematics.float3 reference8 = ref float3x21[2];
						float x11 = reference8.x;
						float y11 = reference8.y;
						float z11 = reference8.z;
						global::Unity.Mathematics.float3x4 float3x22 = float3x21;
						ref global::Unity.Mathematics.float3 reference9 = ref float3x22[3];
						float x12 = reference9.x;
						float y12 = reference9.y;
						float z12 = reference9.z;
						if (!(global::System.Math.Abs(z9 * z9 + (x9 * x9 + y9 * y9) + (z10 * z10 + (x10 * x10 + y10 * y10)) + (z11 * z11 + (x11 * x11 + y11 * y11)) + (z12 * z12 + (x12 * x12 + y12 * y12))) < 1E-06f))
						{
							global::Unity.Mathematics.float3x4 float3x23 = float3x22;
							ref global::Unity.Mathematics.float3 reference10 = ref float3x23[0];
							float x13 = reference10.x;
							float y13 = reference10.y;
							float z13 = reference10.z;
							global::Unity.Mathematics.float3x4 float3x24 = float3x23;
							ref global::Unity.Mathematics.float3 reference11 = ref float3x24[1];
							float x14 = reference11.x;
							float y14 = reference11.y;
							float z14 = reference11.z;
							global::Unity.Mathematics.float3x4 float3x25 = float3x24;
							ref global::Unity.Mathematics.float3 reference12 = ref float3x25[2];
							float x15 = reference12.x;
							float y15 = reference12.y;
							float z15 = reference12.z;
							ref global::Unity.Mathematics.float3 reference13 = ref ((global::Unity.Mathematics.float3x4)float3x25)[3];
							float x16 = reference13.x;
							float y16 = reference13.y;
							float z16 = reference13.z;
							float num22 = num7 - x13 * ((1f - (float)((num4 != num18) ? num3 : num2)) * (((num4 != num18) ? (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6))) : (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6)) + -1f)) / (z9 * z9 + (x9 * x9 + y9 * y9) + (z10 * z10 + (x10 * x10 + y10 * y10)) + (z11 * z11 + (x11 * x11 + y11 * y11)) + (z12 * z12 + (x12 * x12 + y12 * y12)))));
							float num23 = num11 - y13 * ((1f - (float)((num4 != num18) ? num3 : num2)) * (((num4 != num18) ? (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6))) : (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6)) + -1f)) / (z9 * z9 + (x9 * x9 + y9 * y9) + (z10 * z10 + (x10 * x10 + y10 * y10)) + (z11 * z11 + (x11 * x11 + y11 * y11)) + (z12 * z12 + (x12 * x12 + y12 * y12)))));
							float num24 = num15 - (1f - (float)((num4 != num18) ? num3 : num2)) * (((num4 != num18) ? (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6))) : (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6)) + -1f)) / (z9 * z9 + (x9 * x9 + y9 * y9) + (z10 * z10 + (x10 * x10 + y10 * y10)) + (z11 * z11 + (x11 * x11 + y11 * y11)) + (z12 * z12 + (x12 * x12 + y12 * y12)))) * z13;
							float num25 = num6 - x14 * ((1f - (float)((num4 != num18) ? num3 : num2)) * (((num4 != num18) ? (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6))) : (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6)) + -1f)) / (z9 * z9 + (x9 * x9 + y9 * y9) + (z10 * z10 + (x10 * x10 + y10 * y10)) + (z11 * z11 + (x11 * x11 + y11 * y11)) + (z12 * z12 + (x12 * x12 + y12 * y12)))));
							float num26 = num10 - y14 * ((1f - (float)((num4 != num18) ? num3 : num2)) * (((num4 != num18) ? (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6))) : (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6)) + -1f)) / (z9 * z9 + (x9 * x9 + y9 * y9) + (z10 * z10 + (x10 * x10 + y10 * y10)) + (z11 * z11 + (x11 * x11 + y11 * y11)) + (z12 * z12 + (x12 * x12 + y12 * y12)))));
							float num27 = num14 - (1f - (float)((num4 != num18) ? num3 : num2)) * (((num4 != num18) ? (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6))) : (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6)) + -1f)) / (z9 * z9 + (x9 * x9 + y9 * y9) + (z10 * z10 + (x10 * x10 + y10 * y10)) + (z11 * z11 + (x11 * x11 + y11 * y11)) + (z12 * z12 + (x12 * x12 + y12 * y12)))) * z14;
							float num28 = num8 - x15 * ((1f - (float)((num4 != num18) ? num3 : num2)) * (((num4 != num18) ? (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6))) : (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6)) + -1f)) / (z9 * z9 + (x9 * x9 + y9 * y9) + (z10 * z10 + (x10 * x10 + y10 * y10)) + (z11 * z11 + (x11 * x11 + y11 * y11)) + (z12 * z12 + (x12 * x12 + y12 * y12)))));
							float num29 = num12 - y15 * ((1f - (float)((num4 != num18) ? num3 : num2)) * (((num4 != num18) ? (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6))) : (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6)) + -1f)) / (z9 * z9 + (x9 * x9 + y9 * y9) + (z10 * z10 + (x10 * x10 + y10 * y10)) + (z11 * z11 + (x11 * x11 + y11 * y11)) + (z12 * z12 + (x12 * x12 + y12 * y12)))));
							float num30 = num16 - (1f - (float)((num4 != num18) ? num3 : num2)) * (((num4 != num18) ? (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6))) : (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6)) + -1f)) / (z9 * z9 + (x9 * x9 + y9 * y9) + (z10 * z10 + (x10 * x10 + y10 * y10)) + (z11 * z11 + (x11 * x11 + y11 * y11)) + (z12 * z12 + (x12 * x12 + y12 * y12)))) * z15;
							float num31 = num9 - x16 * ((1f - (float)((num4 != num18) ? num3 : num2)) * (((num4 != num18) ? (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6))) : (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6)) + -1f)) / (z9 * z9 + (x9 * x9 + y9 * y9) + (z10 * z10 + (x10 * x10 + y10 * y10)) + (z11 * z11 + (x11 * x11 + y11 * y11)) + (z12 * z12 + (x12 * x12 + y12 * y12)))));
							float num32 = num13 - y16 * ((1f - (float)((num4 != num18) ? num3 : num2)) * (((num4 != num18) ? (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6))) : (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6)) + -1f)) / (z9 * z9 + (x9 * x9 + y9 * y9) + (z10 * z10 + (x10 * x10 + y10 * y10)) + (z11 * z11 + (x11 * x11 + y11 * y11)) + (z12 * z12 + (x12 * x12 + y12 * y12)))));
							num17 -= (1f - (float)((num4 != num18) ? num3 : num2)) * (((num4 != num18) ? (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6))) : (((z2 + num14 - (z + num15)) * x5 + (z3 + num16 - (z + num15)) * y5 + (z4 + num17 - (z + num15)) * z5) * ((z2 + num14 - (z + num15)) * x6 + (z3 + num16 - (z + num15)) * y6 + (z4 + num17 - (z + num15)) * z6) + (((x2 + num6 - (x + num7)) * x5 + (x3 + num8 - (x + num7)) * y5 + (x4 + num9 - (x + num7)) * z5) * ((x2 + num6 - (x + num7)) * x6 + (x3 + num8 - (x + num7)) * y6 + (x4 + num9 - (x + num7)) * z6) + ((y2 + num10 - (y + num11)) * x5 + (y3 + num12 - (y + num11)) * y5 + (y4 + num13 - (y + num11)) * z5) * ((y2 + num10 - (y + num11)) * x6 + (y3 + num12 - (y + num11)) * y6 + (y4 + num13 - (y + num11)) * z6)) + -1f)) / (z9 * z9 + (x9 * x9 + y9 * y9) + (z10 * z10 + (x10 * x10 + y10 * y10)) + (z11 * z11 + (x11 * x11 + y11 * y11)) + (z12 * z12 + (x12 * x12 + y12 * y12)))) * z16;
							num13 = num32;
							num9 = num31;
							num16 = num30;
							num12 = num29;
							num8 = num28;
							num14 = num27;
							num10 = num26;
							num6 = num25;
							num15 = num24;
							num11 = num23;
							num7 = num22;
						}
						if (num18 + 1 == num5)
						{
							break;
						}
						float3x9 = float3x11;
						num18++;
						float3x5 = float3x16;
					}
					if (num4 + 1 == 3)
					{
						break;
					}
					num4++;
					num5++;
					float3x9 = float3x11;
					float3x5 = float3x16;
				}
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBuffer) + (startIndex + writeIndex) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num7,
					y = num11,
					z = num15
				};
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBuffer) + (startIndex + writeIndex2) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num6,
					y = num10,
					z = num14
				};
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBuffer) + (startIndex + writeIndex3) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num8,
					y = num12,
					z = num16
				};
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(writeBuffer) + (startIndex + writeIndex4) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num9 + 0f,
					y = num13 + 0f,
					z = num17 + 0f
				};
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct VolumeSumJob : global::Unity.Jobs.IJobParallelFor
		{
			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.VolumeConstraint.GroupData> groupDataList;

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

			public unsafe void Execute(int pindex)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (pindex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if ((particleFlag.flag & 7) != 1)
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
				short volumeGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->volumeGroupIndex;
				if ((uint)volumeGroupIndex >> 31 << 31 != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupDataList);
				if (((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)volumeGroupIndex * (long)(uint)sizeof(GroupData)))->active == 0)
				{
					return;
				}
				long num2 = (pindex - ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->particleChunk.startIndex + ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)volumeGroupIndex * (long)(uint)sizeof(GroupData)))->refDataChunk.startIndex) & 0x1FFFFFFFFFFFFFFFL;
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(refDataList);
				int count = ((ReferenceDataIndex*)((byte*)unsafeBufferPointerWithoutChecks4 + num2 * (uint)sizeof(ReferenceDataIndex)))->count;
				if (count < 1)
				{
					return;
				}
				int startIndex = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)volumeGroupIndex * (long)(uint)sizeof(GroupData)))->writeDataChunk.startIndex;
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

		private FixedChunkNativeArray<VolumeData> dataList;

		private FixedChunkNativeArray<short> groupIndexList;

		private FixedChunkNativeArray<ReferenceDataIndex> refDataList;

		private FixedChunkNativeArray<global::Unity.Mathematics.float3> writeBuffer;

		private FixedNativeList<GroupData> groupList;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<VolumeData>();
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

		public int AddGroup(int teamId, bool active, BezierParam stretchStiffness, BezierParam shearStiffness, VolumeData[] dataArray, ReferenceDataIndex[] refDataArray, int writeBufferCount)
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
				CurveParam stretchStiffness2 = default;
				stretchStiffness2.Setup(stretchStiffness);
				CurveParam shearStiffness2 = default;
				shearStiffness2.Setup(shearStiffness);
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
					stretchStiffness = stretchStiffness2,
					shearStiffness = shearStiffness2,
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
			if ((uint)teamData.volumeGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.volumeGroupIndex];
				dataList.RemoveChunk(groupData.dataChunk);
				refDataList.RemoveChunk(groupData.refDataChunk);
				writeBuffer.RemoveChunk(groupData.writeDataChunk);
				groupIndexList.RemoveChunk(groupData.groupIndexChunk);
				groupList.Remove(teamData.volumeGroupIndex);
			}
		}

		public void ChangeParam(int teamId, bool active, BezierParam stretchStiffness, BezierParam shearStiffness)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.volumeGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.volumeGroupIndex];
				CurveParam stretchStiffness2 = groupData.stretchStiffness;
				stretchStiffness2.Setup(stretchStiffness);
				CurveParam shearStiffness2 = groupData.shearStiffness;
				shearStiffness2.Setup(shearStiffness);
				groupList[teamData.volumeGroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					active = (active ? 1 : 0),
					stretchStiffness = stretchStiffness2,
					shearStiffness = shearStiffness2,
					dataChunk = groupData.dataChunk,
					groupIndexChunk = groupData.groupIndexChunk,
					refDataChunk = groupData.refDataChunk,
					writeDataChunk = groupData.writeDataChunk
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
			FixedNativeList<GroupData> fixedNativeList = groupList;
			FixedChunkNativeArray<VolumeData> fixedChunkNativeArray = dataList;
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
			global::Unity.Collections.NativeArray<global::MagicaCloth.VolumeConstraint.GroupData> groupDataList = fixedNativeList.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.VolumeConstraint.VolumeData> nativeArray = fixedChunkNativeArray.ToJobArray();
			global::Unity.Collections.NativeArray<short> nativeArray2 = fixedChunkNativeArray2.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager.Team.teamDataList;
			MagicaPhysicsManager manager2 = Manager;
			if (manager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager2.Particle.InNextPosList;
			FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray3 = writeBuffer;
			if (fixedChunkNativeArray3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedChunkNativeArray<VolumeData> fixedChunkNativeArray4 = dataList;
			if (fixedChunkNativeArray4 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray3 = fixedChunkNativeArray3.ToJobArray();
			global::Unity.Jobs.JobHandle dependsOn = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: fixedChunkNativeArray4.Length, jobData: new VolumeCalcJob
			{
				updatePower = updatePower,
				runCount = runCount,
				groupDataList = groupDataList,
				dataList = nativeArray,
				groupIndexList = nativeArray2,
				teamDataList = teamDataList2,
				nextPosList = nextPosList,
				writeBuffer = nativeArray3
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
			FixedNativeList<GroupData> fixedNativeList2 = groupList;
			FixedChunkNativeArray<ReferenceDataIndex> fixedChunkNativeArray5 = refDataList;
			if (fixedChunkNativeArray5 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedChunkNativeArray<global::Unity.Mathematics.float3> fixedChunkNativeArray6 = writeBuffer;
			if (fixedChunkNativeArray6 == null)
			{
				throw new global::System.NullReferenceException();
			}
			MagicaPhysicsManager manager3 = Manager;
			if (manager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.VolumeConstraint.GroupData> groupDataList2 = fixedNativeList2.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.ReferenceDataIndex> nativeArray4 = fixedChunkNativeArray5.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nativeArray5 = fixedChunkNativeArray6.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList3 = manager3.Team.teamDataList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList4 = teamDataList3.ToJobArray();
			FixedChunkNativeArray<int> teamIdList = manager4.Particle.teamIdList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> teamIdList2 = teamIdList.ToJobArray();
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = manager5.Particle.flagList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList2 = manager6.Particle.InNextPosList;
			MagicaPhysicsManager manager7 = Manager;
			if (manager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> inoutNextPosList = inNextPosList2.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager7.Particle.Length, jobData: new VolumeSumJob
			{
				runCount = runCount,
				groupDataList = groupDataList2,
				refDataList = nativeArray4,
				writeBuffer = nativeArray5,
				teamDataList = teamDataList4,
				teamIdList = teamIdList2,
				flagList = flagList2,
				inoutNextPosList = inoutNextPosList
			}, innerloopBatchCount: 64, dependsOn: dependsOn);
		}
	}
}
