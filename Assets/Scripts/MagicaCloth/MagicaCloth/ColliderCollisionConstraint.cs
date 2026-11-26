using System;
using ReSekai.Decompiler;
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
				global::Unity.Mathematics.float3 nextpos = *(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3));
				float x = ((global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(radiusList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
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
								goto IL_0654;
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
											goto IL_0525;
										}
										if (particleFlag2.IsFlag(512u))
										{
											goto IL_0654;
										}
										num8 = SphereColliderDetection(ref nextpos, scaleRatio * x, num7, out var normal2);
										float5 = normal2;
										goto IL_05dd;
									}
									x3 = 0f;
									y2 = 1f;
								}
								z2 = 0f;
								goto IL_0525;
							}
							IL_05dd:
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
							IL_0654:
							if (num5 == 1)
							{
								break;
							}
							num6++;
							num5 += -1;
							continue;
							IL_0525:
							num8 = CapsuleColliderDetection(ref nextpos, scaleRatio * x, num7, new global::Unity.Mathematics.float3
							{
								x = x3,
								y = y2,
								z = z2
							}, out var normal3);
							float5 = normal3;
							goto IL_05dd;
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
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(collisionNormalList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x2,
					y = y,
					z = z
				};
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = nextpos;
			}

			private unsafe float SphereColliderDetection(ref global::Unity.Mathematics.float3 nextpos, float radius, int cindex, out global::Unity.Mathematics.float3 normal)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(radiusList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(transformIndexList);
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks + (cindex & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks2 + (cindex & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneSclList);
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + (cindex & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + (cindex & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + (cindex & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + num * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float x4 = nextpos.x;
				float y2 = nextpos.y;
				float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (cindex & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (cindex & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (cindex & 0x1FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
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

			private float CapsuleColliderDetection(ref global::Unity.Mathematics.float3 nextpos, float radius, int cindex, global::Unity.Mathematics.float3 dir, out global::Unity.Mathematics.float3 normal)
			{
				throw global::ReSekai.Decompiler.Unrecovered.TimeOut(169001220uL);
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
