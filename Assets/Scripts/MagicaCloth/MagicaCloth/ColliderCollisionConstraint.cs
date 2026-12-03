using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class ColliderCollisionConstraint : PhysicsManagerConstraint
	{
		[global::Unity.Burst.BurstCompileAttribute]
		internal struct CollisionJob : global::Unity.Jobs.IJobParallelFor
		{
			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> radiusList;

			[global::Unity.Collections.NativeDisableParallelForRestrictionAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> localPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> transformIndexList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> colliderList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			public global::Unity.Collections.NativeArray<float> frictionList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> collisionLinkIdList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> collisionNormalList;

			public unsafe void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if (!particleFlag.IsValid() || particleFlag.IsFixed() || particleFlag.IsCollider())
				{
					return;
				}
				int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				uint flag = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag;
				if ((((((flag & 1) == 0) ? 1 : 0) & 1) | ((((((flag >> 5) & 1) == 0) ? 1 : 0) & 1) << 5)) != 0 || ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= runCount)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				float scaleRatio = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleRatio;
				global::Unity.Mathematics.float3 nextpos = *(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + index * (uint)sizeof(global::Unity.Mathematics.float3));
				float x = ((global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(radiusList) + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				int num2 = 0;
				bool flag2 = true;
				float num3 = 100f;
				int num4 = 0;
				float x2 = 0f;
				float y = 0f;
				float z = 0f;
				while (true)
				{
					int num5 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + (long)(uint)num2 * (long)(uint)sizeof(PhysicsManagerTeamData.TeamData)))->colliderChunk.useLength;
					if (num5 >= 1)
					{
						int num6 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + (long)(uint)num2 * (long)(uint)sizeof(PhysicsManagerTeamData.TeamData)))->colliderChunk.startIndex;
						while (true)
						{
							int num7 = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(colliderList) + (num6 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
							PhysicsManagerParticleData.ParticleFlag particleFlag2 = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (num7 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
							if (!particleFlag2.IsValid())
							{
								goto IL_063a;
							}
							float num8;
							global::Unity.Mathematics.float3 float5;
							float x3;
							float y2;
							float z2;
							if (particleFlag2.IsFlag(32u))
							{
								num8 = PlaneColliderDetection(ref nextpos, scaleRatio * x, num7, out var normal);
								float5 = normal;
							}
							else
							{
								if (particleFlag2.IsFlag(64u))
								{
									x3 = 1f;
									y2 = 0f;
								}
								else
								{
									if (!particleFlag2.IsFlag(128u))
									{
										if (particleFlag2.IsFlag(256u))
										{
											x3 = 0f;
											y2 = 0f;
											z2 = 1f;
											goto IL_050b;
										}
										if (particleFlag2.IsFlag(512u))
										{
											goto IL_063a;
										}
										num8 = SphereColliderDetection(ref nextpos, scaleRatio * x, num7, out var normal2);
										float5 = normal2;
										goto IL_05c3;
									}
									x3 = 0f;
									y2 = 1f;
								}
								z2 = 0f;
								goto IL_050b;
							}
							IL_05c3:
							if (num8 < num3 && num8 <= 0.03f)
							{
								float num9 = num8;
								float x4 = float5.x;
								float y3 = float5.y;
								z = float5.z;
								y = y3;
								x2 = x4;
								num4 = num7;
								num3 = num9;
							}
							IL_063a:
							if (num5 == 1)
							{
								break;
							}
							num6++;
							num5 += -1;
							continue;
							IL_050b:
							num8 = CapsuleColliderDetection(ref nextpos, scaleRatio * x, num7, new global::Unity.Mathematics.float3
							{
								x = x3,
								y = y2,
								z = z2
							}, out var normal3);
							float5 = normal3;
							goto IL_05c3;
						}
					}
					if (num < 1 || !flag2)
					{
						break;
					}
					unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
					num2 = num;
					flag2 = false;
				}
				if (num4 >= 1)
				{
					void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(frictionList);
					float num10 = *(float*)((byte*)unsafeBufferPointerWithoutChecks3 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
					*(float*)((byte*)unsafeBufferPointerWithoutChecks3 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = (((uint)(global::System.BitConverter.SingleToInt32Bits(num10) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num3 / 0.03f) & 0x7FFFFFFF) <= 2139095040u && !(num3 / 0.03f > 1f)) ? (num3 / 0.03f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num3 / 0.03f) & 0x7FFFFFFF) <= 2139095040u && !(num3 / 0.03f > 1f)) ? (num3 / 0.03f) : 1f) < 0f)) ? (1f - (((uint)(global::System.BitConverter.SingleToInt32Bits(num3 / 0.03f) & 0x7FFFFFFF) <= 2139095040u && !(num3 / 0.03f > 1f)) ? (num3 / 0.03f) : 1f)) : 1f) > num10)) ? num10 : (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num3 / 0.03f) & 0x7FFFFFFF) <= 2139095040u && !(num3 / 0.03f > 1f)) ? (num3 / 0.03f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num3 / 0.03f) & 0x7FFFFFFF) <= 2139095040u && !(num3 / 0.03f > 1f)) ? (num3 / 0.03f) : 1f) < 0f)) ? (1f - (((uint)(global::System.BitConverter.SingleToInt32Bits(num3 / 0.03f) & 0x7FFFFFFF) <= 2139095040u && !(num3 / 0.03f > 1f)) ? (num3 / 0.03f) : 1f)) : 1f));
				}
				*(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(collisionLinkIdList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num4;
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(collisionNormalList) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x2,
					y = y,
					z = z
				};
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = nextpos;
			}

			private unsafe float SphereColliderDetection(ref global::Unity.Mathematics.float3 nextpos, float radius, int cindex, out global::Unity.Mathematics.float3 normal)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(radiusList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformIndexList);
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneSclList);
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + num * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float x4 = nextpos.x;
				float y2 = nextpos.y;
				float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float z3 = nextpos.z;
				normal = new global::Unity.Mathematics.float3
				{
					x = (x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))),
					y = (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))),
					z = (z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))
				};
				float num2 = nextpos.x;
				float num3 = nextpos.y;
				float num4 = nextpos.z;
				float result;
				if (!((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))))))) < 0f))
				{
					result = (float)global::System.Math.Sqrt((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))))) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))))) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))))))));
				}
				else
				{
					float num5 = num2 - (x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))))))));
					float num6 = num3 - (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))))))));
					float num7 = num4 - (z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))))))));
					result = -(float)global::System.Math.Sqrt((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))))) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))))) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num4 - (z + (x * global::System.Math.Abs(x3) + radius) * ((z3 - z2) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num2 - (x2 + (x * global::System.Math.Abs(x3) + radius) * ((x4 - x5) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))) + (y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3)))) * (num3 - (y + (x * global::System.Math.Abs(x3) + radius) * ((y2 - y3) * (1f / (float)global::System.Math.Sqrt((z3 - z2) * (z3 - z2) + ((x4 - x5) * (x4 - x5) + (y2 - y3) * (y2 - y3))))))))))));
					num4 = num7;
					num3 = num6;
					num2 = num5;
				}
				nextpos = new global::Unity.Mathematics.float3
				{
					x = num2,
					y = num3,
					z = num4
				};
				return result;
			}

			private unsafe float CapsuleColliderDetection(ref global::Unity.Mathematics.float3 nextpos, float radius, int cindex, global::Unity.Mathematics.float3 dir, out global::Unity.Mathematics.float3 normal)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformIndexList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (cindex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(radiusList);
				float x = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
				float y = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
				float z = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
				float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneSclList);
				float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + num * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList);
				float num2 = 1f / (w * w + (z * z + (x * x + y * y)));
				float num3 = num2 * -x;
				float x4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks5 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
				float y4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks5 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
				float z4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks5 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
				float w2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks5 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
				float num4 = dir.z * global::System.Math.Abs(z3) + (dir.x * global::System.Math.Abs(x3) + dir.y * global::System.Math.Abs(y3));
				float num5 = num2 * -y;
				float num6 = x2 * num4;
				float num7 = y2 * num4;
				float num8 = dir.x * num6;
				float num9 = dir.y * num6;
				float num10 = dir.z * num6;
				void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
				float num11 = w * num2;
				float num12 = num2 * -z;
				float num13 = x * num9 - num8 * y;
				float num14 = num10 * y - num9 * z;
				float num15 = num8 * z - x * num10;
				float num16 = x4 * num9 - y4 * num8;
				float num17 = z4 * num8 - x4 * num10;
				float num18 = num14 + num14;
				float num19 = num15 + num15;
				float num20 = num13 + num13;
				float num21 = y4 * num10 - z4 * num9;
				float num22 = num17 + num17;
				float num23 = num16 + num16;
				float num24 = num21 + num21;
				float num25 = num8 + w * num18 + (y * num20 - z * num19);
				float num26 = num9 + w * num19 + (z * num18 - x * num20);
				float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float x6 = nextpos.x;
				float y6 = nextpos.y;
				float z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float num27 = num10 + w * num20 + (x * num19 - y * num18);
				float z6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z7 = nextpos.z;
				float num28 = num8 + w2 * num24 + (y4 * num23 - z4 * num22);
				float num29 = num10 + w2 * num23 + (x4 * num22 - y4 * num24);
				float num30 = x5 - num25;
				float num31 = y5 - num26;
				float num32 = num9 + w2 * num22 + (z4 * num24 - x4 * num23);
				float num33 = z6 - num27;
				float num34 = z5 - num29;
				float num35 = x5 + num25 - num30;
				float num36 = y5 + num26 - num31;
				float num37 = x7 - num28;
				float num38 = z6 + num27 - num33;
				float num39 = ((z7 - num33) * num38 + ((x6 - num30) * num35 + (y6 - num31) * num36)) / (num38 * num38 + (num35 * num35 + num36 * num36));
				float num40 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num39) & 0x7FFFFFFF) <= 2139095040u && !(num39 > 1f)) ? num39 : 1f);
				float num41 = y7 - num32;
				float num42 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num40) & 0x7FFFFFFF) <= 2139095040u && !(num40 < 0f)) ? num40 : 0f);
				float num43 = x6 - (num30 + num35 * num42);
				float num44 = y6 - (num31 + num36 * num42);
				float num45 = z7 - (num33 + num38 * num42);
				float num46 = num3 * num44 - num5 * num43;
				float num47 = num5 * num45 - num12 * num44;
				float num48 = num12 * num43 - num3 * num45;
				float num49 = num47 + num47;
				float num50 = num48 + num48;
				float num51 = num46 + num46;
				float num52 = num43 + num11 * num49 + (num5 * num51 - num12 * num50);
				float num53 = num44 + num11 * num50 + (num12 * num49 - num3 * num51);
				float num54 = num45 + num11 * num51 + (num3 * num50 - num5 * num49);
				float num55 = x4 * num53 - y4 * num52;
				float num56 = y4 * num54 - z4 * num53;
				float num57 = z4 * num52 - x4 * num54;
				float num58 = num56 + num56;
				float num59 = num57 + num57;
				float num60 = num55 + num55;
				float num61 = num52 + w2 * num58 + (y4 * num60 - z4 * num59);
				float num62 = num53 + w2 * num59 + (z4 * num58 - x4 * num60);
				float num63 = num54 + w2 * num60 + (x4 * num59 - y4 * num58);
				float num64 = 1f / (float)global::System.Math.Sqrt(num63 * num63 + (num61 * num61 + num62 * num62));
				float num65 = num7 + (z2 * num4 - num7) * num42 + radius;
				float num66 = num61 * num64;
				float num67 = num62 * num64;
				float num68 = num63 * num64;
				normal = new global::Unity.Mathematics.float3
				{
					x = num66,
					y = num67,
					z = num68
				};
				float num69 = nextpos.x;
				float num70 = nextpos.y;
				float num71 = nextpos.z;
				float num72 = num68 * (num71 - (num34 + (z5 + num29 - num34) * num42 + num65 * num68)) + (num66 * (num69 - (num37 + (x7 + num28 - num37) * num42 + num65 * num66)) + num67 * (num70 - (num41 + (y7 + num32 - num41) * num42 + num65 * num67)));
				float num73 = num66 * num72;
				float num74 = num67 * num72;
				float num75 = num68 * num72;
				float num76 = (float)global::System.Math.Sqrt(num75 * num75 + (num73 * num73 + num74 * num74));
				if (num72 < 0f)
				{
					float num77 = num69 - num73;
					float num78 = num70 - num74;
					float num79 = num71 - num75;
					num76 = -num76;
					num71 = num79;
					num70 = num78;
					num69 = num77;
				}
				nextpos = new global::Unity.Mathematics.float3
				{
					x = num69,
					y = num70,
					z = num71
				};
				return num76;
			}

			private unsafe float PlaneColliderDetection(ref global::Unity.Mathematics.float3 nextpos, float radius, int cindex, out global::Unity.Mathematics.float3 normal)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList);
				float y = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
				float z = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
				float x = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
				float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + cindex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				normal = new global::Unity.Mathematics.float3
				{
					x = (y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f))),
					y = (z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f))),
					z = w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))
				};
				float num = nextpos.x;
				float num2 = nextpos.y;
				float num3 = nextpos.z;
				float result;
				if (!((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f))))) < 0f))
				{
					result = (float)global::System.Math.Sqrt((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * ((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * ((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f))))))) + (((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) * (((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f))))) + ((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))) * (((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))));
				}
				else
				{
					float num4 = num - ((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f))));
					float num5 = num2 - ((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f))));
					float num6 = num3 - (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * ((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f))))));
					result = -(float)global::System.Math.Sqrt((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * ((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * ((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f))))))) + (((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) * (((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f))))) + ((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))) * (((w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * (num3 - (z2 + (w * (x - y * 0f + (x - y * 0f)) + 0f + (x * (z * 0f - x * 0f + (z * 0f - x * 0f)) - y * (y * 0f - z + (y * 0f - z)))) * radius)) + ((num - (x2 + radius * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))))) * ((y * 0f - z + (y * 0f - z)) * w + 0f + (y * (x - y * 0f + (x - y * 0f)) - z * (z * 0f - x * 0f + (z * 0f - x * 0f)))) + (num2 - (y2 + radius * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))) * ((z * 0f - x * 0f + (z * 0f - x * 0f)) * w + 1f + (z * (y * 0f - z + (y * 0f - z)) - x * (x - y * 0f + (x - y * 0f)))))));
					num3 = num6;
					num2 = num5;
					num = num4;
				}
				nextpos = new global::Unity.Mathematics.float3
				{
					x = num,
					y = num2,
					z = num3
				};
				return result;
			}
		}

		public override void Create()
		{
		}

		public override void RemoveTeam(int teamId)
		{
		}

		public void ChangeParam(int teamId, bool useCollision)
		{
			Manager.Team.SetFlag(teamId, 32u, useCollision);
		}

		public override void Release()
		{
		}

		public override global::Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, global::Unity.Jobs.JobHandle jobHandle)
		{
			if (Manager.Particle.ColliderCount < 1)
			{
				return jobHandle;
			}
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = Manager.Particle.flagList;
			MagicaPhysicsManager manager = Manager;
			if (manager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
			FixedChunkNativeArray<int> teamIdList = manager.Particle.teamIdList;
			MagicaPhysicsManager manager2 = Manager;
			if (manager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> teamIdList2 = teamIdList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> radiusList = manager2.Particle.radiusList;
			MagicaPhysicsManager manager3 = Manager;
			if (manager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> radiusList2 = radiusList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = manager3.Particle.InNextPosList;
			MagicaPhysicsManager manager4 = Manager;
			if (manager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> inNextRotList = manager4.Particle.InNextRotList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList = inNextRotList.ToJobArray();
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
			FixedChunkNativeArray<global::Unity.Mathematics.float3> localPosList = manager7.Particle.localPosList;
			MagicaPhysicsManager manager8 = Manager;
			if (manager8 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> localPosList2 = localPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> basePosList = manager8.Particle.basePosList;
			MagicaPhysicsManager manager9 = Manager;
			if (manager9 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList2 = basePosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> baseRotList = manager9.Particle.baseRotList;
			MagicaPhysicsManager manager10 = Manager;
			if (manager10 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList2 = baseRotList.ToJobArray();
			FixedChunkNativeArray<int> transformIndexList = manager10.Particle.transformIndexList;
			MagicaPhysicsManager manager11 = Manager;
			if (manager11 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> transformIndexList2 = transformIndexList.ToJobArray();
			FixedMultiNativeList<int> colliderList = manager11.Team.colliderList;
			MagicaPhysicsManager manager12 = Manager;
			if (manager12 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> colliderList2 = colliderList.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.float3> boneSclList = manager12.Bone.boneSclList;
			MagicaPhysicsManager manager13 = Manager;
			if (manager13 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList2 = boneSclList.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager13.Team.teamDataList;
			MagicaPhysicsManager manager14 = Manager;
			if (manager14 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
			FixedChunkNativeArray<float> frictionList = manager14.Particle.frictionList;
			MagicaPhysicsManager manager15 = Manager;
			if (manager15 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> frictionList2 = frictionList.ToJobArray();
			FixedChunkNativeArray<int> collisionLinkIdList = manager15.Particle.collisionLinkIdList;
			MagicaPhysicsManager manager16 = Manager;
			if (manager16 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> collisionLinkIdList2 = collisionLinkIdList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> collisionNormalList = manager16.Particle.collisionNormalList;
			MagicaPhysicsManager manager17 = Manager;
			if (manager17 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> collisionNormalList2 = collisionNormalList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager17.Particle.Length, jobData: new CollisionJob
			{
				runCount = runCount,
				flagList = flagList2,
				teamIdList = teamIdList2,
				radiusList = radiusList2,
				nextPosList = nextPosList,
				nextRotList = nextRotList,
				posList = posList2,
				rotList = rotList2,
				localPosList = localPosList2,
				basePosList = basePosList2,
				baseRotList = baseRotList2,
				transformIndexList = transformIndexList2,
				colliderList = colliderList2,
				boneSclList = boneSclList2,
				teamDataList = teamDataList2,
				frictionList = frictionList2,
				collisionLinkIdList = collisionLinkIdList2,
				collisionNormalList = collisionNormalList2
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
		}
	}
}
