using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ReSekai.Decompiler;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class PhysicsManagerTeamData : PhysicsManagerAccess
	{
		public enum ForceMode
		{
			None = 0,
			VelocityAdd = 1,
			VelocityChange = 2,
			VelocityAddWithoutMass = 10,
			VelocityChangeWithoutMass = 11
		}

		public struct TeamData
		{
			public ChunkData particleChunk;

			public ChunkData colliderChunk;

			public ChunkData skinningBoneChunk;

			public uint flag;

			public float dynamicFriction;

			public float staticFriction;

			public float selfCollisionRange;

			public int boneIndex;

			public global::Unity.Mathematics.float3 initScale;

			public float scaleRatio;

			public global::Unity.Mathematics.float3 scaleDirection;

			public global::Unity.Mathematics.float4 quaternionScale;

			public float time;

			public float oldTime;

			public float addTime;

			public float timeScale;

			public float nowTime;

			public float startTime;

			public int updateCount;

			public float blendRatio;

			public global::Unity.Mathematics.float3 externalForce;

			public float forceMassInfluence;

			public float forceWindInfluence;

			public float forceWindRandomScale;

			public float forceWindSynchronization;

			public float velocityWeight;

			public float velocityRecoverySpeed;

			public global::Unity.Mathematics.float3 gravityDirection;

			public ForceMode forceMode;

			public global::Unity.Mathematics.float3 impactForce;

			public int calcCount;

			public short restoreDistanceGroupIndex;

			public short triangleBendGroupIndex;

			public short clampDistanceGroupIndex;

			public short clampDistance2GroupIndex;

			public short clampPositionGroupIndex;

			public short clampRotationGroupIndex;

			public short restoreRotationGroupIndex;

			public short adjustRotationGroupIndex;

			public short springGroupIndex;

			public short volumeGroupIndex;

			public short airLineGroupIndex;

			public short lineWorkerGroupIndex;

			public short triangleWorkerGroupIndex;

			public short selfCollisionGroupIndex;

			public short edgeCollisionGroupIndex;

			public short penetrationGroupIndex;

			public short baseSkinningGroupIndex;

			public short twistGroupIndex;

			public short compositeRotationGroupIndex;

			[MethodImpl((MethodImplOptions)256)]
			public bool IsActive()
			{
				return (flag & 1) != 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsRunning()
			{
				return updateCount > 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsUpdate(int runCount)
			{
				return updateCount > runCount;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsInterpolate()
			{
				return (byte)(sbyte)((byte)(sbyte)((uint)(byte)flag >> (1 & 7)) & (byte)1) != (byte)0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsPhysicsUpdate()
			{
				return (byte)(sbyte)((uint)(byte)flag >> (7 & 7)) != (byte)0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsFlag(uint flag)
			{
				return (this.flag & flag) != 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void SetFlag(uint flag, bool sw)
			{
				uint num = this.flag;
				this.flag = ((!sw) ? (num & ~flag) : (num | flag));
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsReset()
			{
				return (byte)(sbyte)((byte)(flag >> 16) & (byte)3) != 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public bool IsPause()
			{
				return (byte)(sbyte)((byte)(flag >> 8) & (byte)1) != (byte)0;
			}
		}

		public struct WorldInfluence
		{
			public CurveParam moveInfluence;

			public CurveParam rotInfluence;

			public float maxMoveSpeed;

			public float maxRotationSpeed;

			public global::Unity.Mathematics.float3 nowPosition;

			public global::Unity.Mathematics.float3 oldPosition;

			public global::Unity.Mathematics.float3 moveOffset;

			public float moveIgnoreRatio;

			public global::Unity.Mathematics.quaternion nowRotation;

			public global::Unity.Mathematics.quaternion oldRotation;

			public global::Unity.Mathematics.quaternion rotationOffset;

			public float rotationIgnoreRatio;

			public int resetTeleport;

			public float teleportDistance;

			public float teleportRotation;

			public ClothParams.TeleportMode teleportMode;

			public float stabilizationTime;

			public float clampRotationLimit;
		}

		public struct WindInfo
		{
			public int windCount;

			public global::Unity.Mathematics.int4 windDataIndexList;

			public global::Unity.Mathematics.float3x4 windDirectionList;

			public global::Unity.Mathematics.float4 windMainList;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct PreProcessTeamDataJob : global::Unity.Jobs.IJobParallelFor
		{
			public float deltaTime;

			public float physicsDeltaTime;

			public float updateDeltaTime;

			public float globalTimeScale;

			public int maxUpdateCount;

			public float unityTimeScale;

			public float elapsedTime;

			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamData;

			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.WorldInfluence> teamWorldInfluenceList;

			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.WindInfo> teamWindInfoList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList;

			public int windCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerWindData.WindData> windData;

			public void Execute(int teamId)
			{
				throw global::ReSekai.Decompiler.Unrecovered.Fail(169143320uL);
			}

			private void UpdateTime(ref TeamData tdata, bool reset, float dtime)
			{
				float num = globalTimeScale;
				float timeScale = tdata.timeScale;
				float nowTime = tdata.nowTime;
				uint flag = tdata.flag;
				int num2 = (int)(((flag >> 8) & 1) << 8);
				float time = tdata.time;
				tdata.time = time + ((num2 != 0) ? 0f : (timeScale * num)) * dtime;
				tdata.addTime = ((num2 != 0) ? 0f : (timeScale * num)) * dtime;
				float num3 = updateDeltaTime;
				float num7;
				int num8;
				if (nowTime + ((num2 != 0) ? 0f : (timeScale * num)) * dtime >= num3)
				{
					float num4 = nowTime + ((num2 != 0) ? 0f : (timeScale * num)) * dtime;
					int num5 = 0;
					float num6 = num4;
					while (num6 - num3 >= num3)
					{
						num6 -= num3;
						num5++;
					}
					tdata.updateCount = num5 + 1;
					num7 = num6 - num3;
					num8 = num5 + 1;
				}
				else
				{
					float num9 = nowTime + ((num2 != 0) ? 0f : (timeScale * num)) * dtime;
					num8 = 0;
					num7 = num9;
				}
				if (reset)
				{
					tdata.oldTime = time + ((((flag >> 8) & 1) << 8 != 0) ? 0f : (timeScale * num)) * dtime;
					num8 = ((((flag >> 7) & 1) << 7 != 0) ? num8 : ((num8 <= 1) ? 1 : num8));
				}
				int num10 = (int)(((flag >> 8) & 1) << 8);
				int num11 = maxUpdateCount;
				tdata.updateCount = ((num8 >= num11) ? num11 : num8);
				tdata.nowTime = num7;
				tdata.startTime = time + ((num10 != 0) ? 0f : (timeScale * num)) * dtime - num7 - num3 * (float)((((num8 >= num11) ? num11 : num8) + -1) & ~((int)((uint)(((num8 >= num11) ? num11 : num8) + -1) >> 31 << 31) >> 31));
				tdata.flag = ((((num10 != 0) ? 0f : (timeScale * num)) < 0.99f) ? (flag | 2) : ((!(unityTimeScale < 0.99f)) ? ((flag & 1) | (flag >> 2 << 2)) : (flag | 2)));
			}

			private unsafe void Wind(ref TeamData tdata, global::Unity.Mathematics.float3 pos, int teamId)
			{
				float z5 = default;
				float y5 = default;
				float x5 = default;
				int num;
				WindInfo windInfo2;
				if (windCount < 1)
				{
					WindInfo windInfo = new WindInfo
					{
						windDataIndexList = 
						{
							x = -1,
							y = -1,
							z = -1,
							w = -1
						}
					};
					num = 0;
					windInfo2 = windInfo;
				}
				else if (!(tdata.forceWindInfluence >= 0.01f))
				{
					WindInfo windInfo3 = new WindInfo
					{
						windDataIndexList = 
						{
							x = -1,
							y = -1,
							z = -1,
							w = -1
						}
					};
					num = 0;
					windInfo2 = windInfo3;
				}
				else
				{
					int num2;
					global::Unity.Mathematics.float4 windMainList;
					global::Unity.Mathematics.float3x4 float3x5;
					global::Unity.Mathematics.int4 windDataIndexList;
					int num5;
					if (((global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerWindData.WindData>)windData).Length >= 1)
					{
						global::Unity.Mathematics.int4 int5 = new global::Unity.Mathematics.int4
						{
							x = -1,
							y = -1,
							z = -1,
							w = -1
						};
						num2 = 0;
						windMainList = default;
						float3x5 = default;
						int num3 = 0;
						windDataIndexList = int5;
						float num4 = float.MaxValue;
						num5 = 0;
						long num6 = 0L;
						while (true)
						{
							void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(windData);
							uint flag = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->flag;
							PhysicsManagerWindData.WindType windType = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->windType;
							PhysicsManagerWindData.ShapeType shapeType = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->shapeType;
							int transformIndex = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->transformIndex;
							float x = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->areaSize.x;
							float y = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->areaSize.y;
							float z = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->areaSize.z;
							float num7 = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->main;
							float x2 = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->direction.x;
							float y2 = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->direction.y;
							float z2 = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->direction.z;
							PhysicsManagerWindData.DirectionType directionType = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->directionType;
							float areaVolume = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->areaVolume;
							float areaLength = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->areaLength;
							CurveParam attenuation = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks + num6 * (uint)sizeof(PhysicsManagerWindData.WindData)))->attenuation;
							float x3;
							float y3;
							float z3;
							float x4;
							float y4;
							float z4;
							float w;
							if ((byte)(flag & 1) != 0 && (num5 < 3 || ((flag >> 1) & 1) << 1 == 0))
							{
								void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(bonePosList);
								void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneRotList);
								x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
								y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
								z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks2 + transformIndex * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
								x4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + (transformIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
								y4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + (transformIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
								z4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + (transformIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
								w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks3 + (transformIndex & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
								if (shapeType != PhysicsManagerWindData.ShapeType.Sphere)
								{
									if (shapeType == PhysicsManagerWindData.ShapeType.Box && !(z < global::System.Math.Abs(pos.z - z3 + w * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4)))) * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4 * (pos.y - y3) - (pos.x - x3) * (-y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) + (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4 * (pos.y - y3) - (pos.x - x3) * (-y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))))) + (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4 * ((pos.x - x3) * (-z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) - (pos.z - z3) * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4) + ((pos.x - x3) * (-z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) - (pos.z - z3) * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4))) - -y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4)))) * ((pos.z - z3) * (-y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) - (pos.y - y3) * (-z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) + ((pos.z - z3) * (-y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) - (pos.y - y3) * (-z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4)))))))))) && !(global::System.Math.Abs(pos.y - y3 + ((pos.x - x3) * (-z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) - (pos.z - z3) * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4) + ((pos.x - x3) * (-z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) - (pos.z - z3) * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4))) * (w * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) + (-z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4)))) * ((pos.z - z3) * (-y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) - (pos.y - y3) * (-z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) + ((pos.z - z3) * (-y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) - (pos.y - y3) * (-z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))))) - 1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4 * (pos.y - y3) - (pos.x - x3) * (-y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) + (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4 * (pos.y - y3) - (pos.x - x3) * (-y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))))))) > y) && !(global::System.Math.Abs(pos.x - x3 + ((pos.z - z3) * (-y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) - (pos.y - y3) * (-z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) + ((pos.z - z3) * (-y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) - (pos.y - y3) * (-z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))))) * (w * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) + (-y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4)))) * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4 * (pos.y - y3) - (pos.x - x3) * (-y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) + (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4 * (pos.y - y3) - (pos.x - x3) * (-y4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))))) - -z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4)))) * ((pos.x - x3) * (-z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) - (pos.z - z3) * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4) + ((pos.x - x3) * (-z4 * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))))) - (pos.z - z3) * (1f / (w * w + (z4 * z4 + (x4 * x4 + y4 * y4))) * -x4))))) > x))
									{
										goto IL_14f5;
									}
								}
								else if (!((float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))) > x))
								{
									goto IL_14f5;
								}
							}
							goto IL_257c;
							IL_23ed:
							if (!(num7 < 0.01f))
							{
								int num8 = (int)(((flag >> 1) & 1) << 1);
								windDataIndexList[(num8 != 0) ? (num5 + 1) : 0] = num3;
								global::Unity.Mathematics.float3x4 float3x6 = float3x5;
								float3x6[(num8 != 0) ? (num5 + 1) : 0] = new global::Unity.Mathematics.float3
								{
									x = x5,
									y = y5,
									z = z5
								};
								windMainList[(num8 != 0) ? (num5 + 1) : 0] = num7;
								if (num8 != 0)
								{
									num5++;
									float3x5 = float3x6;
								}
								else
								{
									num4 = areaVolume;
									float3x5 = float3x6;
									num2 = 1;
								}
							}
							IL_257c:
							if (num6 + 1L >= ((global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerWindData.WindData>)windData).Length)
							{
								break;
							}
							num6++;
							num3++;
							continue;
							IL_14f5:
							if (!(areaVolume > num4) || ((flag >> 1) & 1) << 1 != 0)
							{
								if (directionType != PhysicsManagerWindData.DirectionType.Radial)
								{
									if (directionType == PhysicsManagerWindData.DirectionType.OneDirection)
									{
										x5 = x2 + w * (y4 * z2 - z4 * y2 + (y4 * z2 - z4 * y2)) + (y4 * (x4 * y2 - y4 * x2 + (x4 * y2 - y4 * x2)) - z4 * (z4 * x2 - x4 * z2 + (z4 * x2 - x4 * z2)));
										y5 = y2 + w * (z4 * x2 - x4 * z2 + (z4 * x2 - x4 * z2)) + (z4 * (y4 * z2 - z4 * y2 + (y4 * z2 - z4 * y2)) - x4 * (x4 * y2 - y4 * x2 + (x4 * y2 - y4 * x2)));
										z5 = z2 + w * (x4 * y2 - y4 * x2 + (x4 * y2 - y4 * x2)) + (x4 * (z4 * x2 - x4 * z2 + (z4 * x2 - x4 * z2)) - y4 * (y4 * z2 - z4 * y2 + (y4 * z2 - z4 * y2)));
										goto IL_23ed;
									}
								}
								else if (!((float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))) < 1E-06f))
								{
									if (windType != PhysicsManagerWindData.WindType.Area)
									{
										float num9 = (pos.x - x3) * (1f / (float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))));
										float num10 = (pos.y - y3) * (1f / (float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))));
										z5 = (pos.z - z3) * (1f / (float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))));
										y5 = num10;
										x5 = num9;
									}
									else if (directionType != PhysicsManagerWindData.DirectionType.Radial)
									{
										float num11 = (pos.x - x3) * (1f / (float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))));
										float num12 = (pos.y - y3) * (1f / (float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))));
										z5 = (pos.z - z3) * (1f / (float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))));
										y5 = num12;
										x5 = num11;
									}
									else if (!(areaLength > 0.01f))
									{
										float num13 = (pos.x - x3) * (1f / (float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))));
										float num14 = (pos.y - y3) * (1f / (float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))));
										z5 = (pos.z - z3) * (1f / (float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))));
										y5 = num14;
										x5 = num13;
									}
									else
									{
										float num15 = num7 * attenuation.Evaluate(((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))) / areaLength) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))) / areaLength > 1f)) ? ((float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))) / areaLength) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))) / areaLength) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))) / areaLength > 1f)) ? ((float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))) / areaLength) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits((float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))) / areaLength) & 0x7FFFFFFF) <= 2139095040u && !((float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))) / areaLength > 1f)) ? ((float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))) / areaLength) : 1f) : 0f);
										float num16 = (pos.x - x3) * (1f / (float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))));
										float num17 = (pos.y - y3) * (1f / (float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))));
										z5 = (pos.z - z3) * (1f / (float)global::System.Math.Sqrt((pos.z - z3) * (pos.z - z3) + ((pos.x - x3) * (pos.x - x3) + (pos.y - y3) * (pos.y - y3))));
										y5 = num17;
										x5 = num16;
										num7 = num15;
									}
									goto IL_23ed;
								}
							}
							goto IL_257c;
						}
					}
					else
					{
						global::Unity.Mathematics.int4 int6 = new global::Unity.Mathematics.int4
						{
							x = -1,
							y = -1,
							z = -1,
							w = -1
						};
						windMainList = default;
						float3x5 = default;
						windDataIndexList = int6;
						num5 = 0;
						num2 = 0;
					}
					WindInfo windInfo4 = new WindInfo
					{
						windCount = num2 + num5,
						windDataIndexList = windDataIndexList,
						windDirectionList = float3x5,
						windMainList = windMainList
					};
					num = num2 + num5;
					windInfo2 = windInfo4;
				}
				*(WindInfo*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamWindInfoList) + teamId * (uint)sizeof(WindInfo)) = windInfo2;
				uint flag2 = tdata.flag;
				tdata.flag = (uint)((int)(flag2 & 0xFFFFF) | ((((num > 0) ? 1 : 0) & 1) << 20)) | (flag2 >> 21 << 21);
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct PostProcessTeamDataJob : global::Unity.Jobs.IJobParallelFor
		{
			public int fixedUpdateCount;

			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamData;

			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.WorldInfluence> teamWorldInfluenceList;

			public unsafe void Execute(int index)
			{
				ref TeamData team = ref global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.ArrayElementAsRef<TeamData>(global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamData), index);
				ChunkData colliderChunk = team.colliderChunk;
				ChunkData skinningBoneChunk = team.skinningBoneChunk;
				ChunkData particleChunk = team.particleChunk;
				uint num = team.flag;
				global::Unity.Mathematics.float4 quaternionScale = team.quaternionScale;
				float x = team.scaleDirection.x;
				float y = team.scaleDirection.y;
				float z = team.scaleDirection.z;
				float x2 = team.quaternionScale.x;
				float x3 = team.initScale.x;
				float y2 = team.initScale.y;
				float z2 = team.initScale.z;
				float scaleRatio = team.scaleRatio;
				float dynamicFriction = team.dynamicFriction;
				float staticFriction = team.staticFriction;
				float selfCollisionRange = team.selfCollisionRange;
				int boneIndex = team.boneIndex;
				float oldTime = team.time;
				float oldTime2 = team.oldTime;
				float addTime = team.addTime;
				float timeScale = team.timeScale;
				float nowTime = team.nowTime;
				float startTime = team.startTime;
				float z3 = team.gravityDirection.z;
				float velocityWeight = team.velocityWeight;
				float velocityRecoverySpeed = team.velocityRecoverySpeed;
				float x4 = team.gravityDirection.x;
				float y3 = team.gravityDirection.y;
				float forceMassInfluence = team.forceMassInfluence;
				float forceWindInfluence = team.forceWindInfluence;
				float forceWindRandomScale = team.forceWindRandomScale;
				float forceWindSynchronization = team.forceWindSynchronization;
				float blendRatio = team.blendRatio;
				float x5 = team.externalForce.x;
				float y4 = team.externalForce.y;
				float z4 = team.externalForce.z;
				int updateCount = team.updateCount;
				ForceMode forceMode = team.forceMode;
				float x6 = team.impactForce.x;
				float y5 = team.impactForce.y;
				float z5 = team.impactForce.z;
				int num2 = team.calcCount;
				short baseSkinningGroupIndex = team.baseSkinningGroupIndex;
				short twistGroupIndex = team.twistGroupIndex;
				short compositeRotationGroupIndex = team.compositeRotationGroupIndex;
				short springGroupIndex = team.springGroupIndex;
				short volumeGroupIndex = team.volumeGroupIndex;
				short airLineGroupIndex = team.airLineGroupIndex;
				short lineWorkerGroupIndex = team.lineWorkerGroupIndex;
				short triangleWorkerGroupIndex = team.triangleWorkerGroupIndex;
				short selfCollisionGroupIndex = team.selfCollisionGroupIndex;
				short edgeCollisionGroupIndex = team.edgeCollisionGroupIndex;
				short penetrationGroupIndex = team.penetrationGroupIndex;
				short restoreDistanceGroupIndex = team.restoreDistanceGroupIndex;
				short triangleBendGroupIndex = team.triangleBendGroupIndex;
				short clampDistanceGroupIndex = team.clampDistanceGroupIndex;
				short clampDistance2GroupIndex = team.clampDistance2GroupIndex;
				short clampPositionGroupIndex = team.clampPositionGroupIndex;
				short clampRotationGroupIndex = team.clampRotationGroupIndex;
				short restoreRotationGroupIndex = team.restoreRotationGroupIndex;
				short adjustRotationGroupIndex = team.adjustRotationGroupIndex;
				if ((num & 1) != 0)
				{
					ref WorldInfluence influence = ref global::Unity.Collections.LowLevel.Unsafe.UnsafeUtility.ArrayElementAsRef<WorldInfluence>(global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamWorldInfluenceList), index);
					CurveParam moveInfluence = influence.moveInfluence;
					CurveParam rotInfluence = influence.rotInfluence;
					float maxMoveSpeed = influence.maxMoveSpeed;
					float maxRotationSpeed = influence.maxRotationSpeed;
					global::Unity.Mathematics.float3 nowPosition = influence.nowPosition;
					global::Unity.Mathematics.float3 moveOffset = influence.moveOffset;
					float z6 = influence.moveOffset.z;
					float moveIgnoreRatio = influence.moveIgnoreRatio;
					global::Unity.Mathematics.quaternion nowRotation = influence.nowRotation;
					global::Unity.Mathematics.quaternion rotationOffset = influence.rotationOffset;
					float rotationIgnoreRatio = influence.rotationIgnoreRatio;
					int resetTeleport = influence.resetTeleport;
					float teleportDistance = influence.teleportDistance;
					float teleportRotation = influence.teleportRotation;
					ClothParams.TeleportMode teleportMode = influence.teleportMode;
					float stabilizationTime = influence.stabilizationTime;
					float clampRotationLimit = influence.clampRotationLimit;
					global::Unity.Mathematics.float3 nowPosition2 = influence.nowPosition;
					if (updateCount >= 1)
					{
						num = (num & 0x1FFFF) | (((num >> 18) & 1) << 18) | (num >> 20 << 20);
						forceMode = ForceMode.None;
						x6 = 0f;
						y5 = 0f;
						z5 = 0f;
						num2++;
					}
					else
					{
						oldTime = oldTime2;
					}
					team.colliderChunk = colliderChunk;
					team.skinningBoneChunk = skinningBoneChunk;
					team.particleChunk = particleChunk;
					team.flag = num;
					team.quaternionScale = quaternionScale;
					team.initScale.x = x3;
					team.initScale.y = y2;
					team.initScale.z = z2;
					team.scaleRatio = scaleRatio;
					team.scaleDirection.x = x;
					team.scaleDirection.y = y;
					team.scaleDirection.z = z;
					team.quaternionScale.x = x2;
					team.dynamicFriction = dynamicFriction;
					team.staticFriction = staticFriction;
					team.selfCollisionRange = selfCollisionRange;
					team.boneIndex = boneIndex;
					team.oldTime = oldTime;
					team.addTime = addTime;
					team.timeScale = timeScale;
					team.nowTime = nowTime;
					team.startTime = startTime;
					team.gravityDirection.z = z3;
					team.forceMassInfluence = forceMassInfluence;
					team.forceWindInfluence = forceWindInfluence;
					team.forceWindRandomScale = forceWindRandomScale;
					team.forceWindSynchronization = forceWindSynchronization;
					team.velocityWeight = velocityWeight;
					team.velocityRecoverySpeed = velocityRecoverySpeed;
					team.gravityDirection.x = x4;
					team.gravityDirection.y = y3;
					team.blendRatio = blendRatio;
					team.externalForce.x = x5;
					team.externalForce.y = y4;
					team.externalForce.z = z4;
					team.forceMode = forceMode;
					team.impactForce = new global::Unity.Mathematics.float3
					{
						x = x6,
						y = y5,
						z = z5
					};
					team.calcCount = num2;
					team.baseSkinningGroupIndex = baseSkinningGroupIndex;
					team.twistGroupIndex = twistGroupIndex;
					team.compositeRotationGroupIndex = compositeRotationGroupIndex;
					team.restoreDistanceGroupIndex = restoreDistanceGroupIndex;
					team.triangleBendGroupIndex = triangleBendGroupIndex;
					team.clampDistanceGroupIndex = clampDistanceGroupIndex;
					team.clampDistance2GroupIndex = clampDistance2GroupIndex;
					team.clampPositionGroupIndex = clampPositionGroupIndex;
					team.clampRotationGroupIndex = clampRotationGroupIndex;
					team.restoreRotationGroupIndex = restoreRotationGroupIndex;
					team.adjustRotationGroupIndex = adjustRotationGroupIndex;
					team.springGroupIndex = springGroupIndex;
					team.volumeGroupIndex = volumeGroupIndex;
					team.airLineGroupIndex = airLineGroupIndex;
					team.lineWorkerGroupIndex = lineWorkerGroupIndex;
					team.triangleWorkerGroupIndex = triangleWorkerGroupIndex;
					team.selfCollisionGroupIndex = selfCollisionGroupIndex;
					team.edgeCollisionGroupIndex = edgeCollisionGroupIndex;
					team.penetrationGroupIndex = penetrationGroupIndex;
					*(WorldInfluence*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamWorldInfluenceList) + index * (uint)sizeof(WorldInfluence)) = new WorldInfluence
					{
						moveInfluence = moveInfluence,
						rotInfluence = rotInfluence,
						maxMoveSpeed = maxMoveSpeed,
						maxRotationSpeed = maxRotationSpeed,
						nowPosition = nowPosition,
						oldPosition = nowPosition2,
						moveOffset = moveOffset,
						moveIgnoreRatio = moveIgnoreRatio,
						nowRotation = nowRotation,
						oldRotation = nowRotation,
						rotationOffset = rotationOffset,
						rotationIgnoreRatio = rotationIgnoreRatio,
						resetTeleport = resetTeleport,
						teleportDistance = teleportDistance,
						teleportRotation = teleportRotation,
						teleportMode = teleportMode,
						stabilizationTime = stabilizationTime,
						clampRotationLimit = clampRotationLimit
					};
				}
			}
		}

		public const uint Flag_Enable = 1u;

		public const uint Flag_Interpolate = 2u;

		public const uint Flag_FixedNonRotation = 4u;

		public const uint Flag_AnimatedPose = 8u;

		public const uint Flag_IgnoreClampPositionVelocity = 16u;

		public const uint Flag_Collision = 32u;

		public const uint Flag_AfterCollision = 64u;

		public const uint Flag_UpdatePhysics = 128u;

		public const uint Flag_Pause = 256u;

		public const uint Flag_Reset_WorldInfluence = 65536u;

		public const uint Flag_Reset_Position = 131072u;

		public const uint Flag_Reset_Keep = 524288u;

		public const uint Flag_Wind = 1048576u;

		public FixedNativeList<TeamData> teamDataList;

		public FixedNativeList<CurveParam> teamMassList;

		public FixedNativeList<CurveParam> teamGravityList;

		public FixedNativeList<CurveParam> teamDragList;

		public FixedNativeList<CurveParam> teamMaxVelocityList;

		public FixedNativeList<CurveParam> teamDepthInfluenceList;

		public FixedNativeList<WorldInfluence> teamWorldInfluenceList;

		public FixedNativeList<WindInfo> teamWindInfoList;

		public FixedMultiNativeList<int> colliderList;

		public FixedMultiNativeList<int> skinningBoneList;

		private global::System.Collections.Generic.Dictionary<int, global::MagicaCloth.PhysicsTeam> teamComponentDict = new global::System.Collections.Generic.Dictionary<int, global::MagicaCloth.PhysicsTeam>();

		private int activeTeamCount;

		private int normalUpdateCount;

		private int physicsUpdateCount;

		public int TeamCount => teamDataList.Count + -1;

		public int TeamLength => teamDataList.Length;

		public int ActiveTeamCount => activeTeamCount;

		public int ColliderCount => colliderList?.Count ?? 0;

		public int NormalUpdateCount => normalUpdateCount;

		public int PhysicsUpdateCount => physicsUpdateCount;

		public int PauseCount
		{
			get
			{
				FixedNativeList<TeamData> fixedNativeList = teamDataList;
				int num = 0;
				int num2 = 0;
				while (num < fixedNativeList.Length)
				{
					TeamData teamData = fixedNativeList[num];
					fixedNativeList = teamDataList;
					if (fixedNativeList == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num3 = num + 1;
					num2 = (((((((byte)(teamData.flag & 1) == 0) ? 1 : 0) & 1) | (((((byte)((teamData.flag >> 8) & 1) == 0) ? 1 : 0) & 1) << 8)) == 0) ? (num2 + 1) : num2);
					num = num3;
				}
				return num2;
			}
		}

		public override void Create()
		{
			teamDataList = new FixedNativeList<TeamData>();
			teamMassList = new FixedNativeList<CurveParam>();
			teamGravityList = new FixedNativeList<CurveParam>();
			teamDragList = new FixedNativeList<CurveParam>();
			teamMaxVelocityList = new FixedNativeList<CurveParam>();
			teamDepthInfluenceList = new FixedNativeList<CurveParam>();
			teamWorldInfluenceList = new FixedNativeList<WorldInfluence>();
			teamWindInfoList = new FixedNativeList<WindInfo>();
			colliderList = new FixedMultiNativeList<int>();
			skinningBoneList = new FixedMultiNativeList<int>();
			CreateTeam(null, 1u);
		}

		public override void Dispose()
		{
			if (teamDataList != null)
			{
				skinningBoneList.Dispose();
				colliderList.Dispose();
				teamMassList.Dispose();
				teamGravityList.Dispose();
				teamDragList.Dispose();
				teamMaxVelocityList.Dispose();
				teamDepthInfluenceList.Dispose();
				teamWorldInfluenceList.Dispose();
				teamWindInfoList.Dispose();
				teamDataList.Dispose();
				teamComponentDict.Clear();
			}
		}

		public int CreateTeam(PhysicsTeam team, uint flag)
		{
			uint flag2 = ((team != null) ? ((team.UpdateMode != PhysicsTeam.TeamUpdateMode.UnityPhysics) ? (flag | 0x10000) : (flag | 0x10080)) : (flag | 0x10000));
			bool flag3 = team != null;
			FixedNativeList<TeamData> fixedNativeList = teamDataList;
			if (fixedNativeList == null)
			{
				throw new global::System.NullReferenceException();
			}
			int num = fixedNativeList.Add(new TeamData
			{
				flag = flag2,
				boneIndex = (flag3 ? 1 : 0) + -1,
				scaleRatio = 1f,
				scaleDirection = 
				{
					x = 1f,
					y = 1f,
					z = 1f
				},
				quaternionScale = 
				{
					x = 1f,
					y = 1f,
					z = 1f,
					w = 1f
				},
				timeScale = 1f,
				blendRatio = 1f,
				forceMassInfluence = 1f,
				forceWindInfluence = 1f,
				gravityDirection = 
				{
					y = 1f
				},
				restoreDistanceGroupIndex = -1,
				triangleBendGroupIndex = -1,
				clampDistanceGroupIndex = -1,
				clampDistance2GroupIndex = -1,
				clampPositionGroupIndex = -1,
				clampRotationGroupIndex = -1,
				restoreRotationGroupIndex = -1,
				adjustRotationGroupIndex = -1,
				springGroupIndex = -1,
				volumeGroupIndex = -1,
				airLineGroupIndex = -1,
				lineWorkerGroupIndex = -1,
				triangleWorkerGroupIndex = -1,
				selfCollisionGroupIndex = -1,
				edgeCollisionGroupIndex = -1,
				penetrationGroupIndex = -1,
				baseSkinningGroupIndex = -1,
				twistGroupIndex = -1,
				compositeRotationGroupIndex = -1
			});
			FixedNativeList<CurveParam> fixedNativeList2 = teamMassList;
			CurveParam curveParam = default;
			int num2 = fixedNativeList2.Add(new CurveParam(1f));
			int num3 = teamGravityList.Add(default);
			int num4 = teamDragList.Add(default);
			int num5 = teamMaxVelocityList.Add(default);
			int num6 = teamDepthInfluenceList.Add(default);
			float num7;
			CurveParam moveInfluence;
			CurveParam rotInfluence;
			if (!(team == null))
			{
				num7 = 0f;
				rotInfluence = default;
				moveInfluence = default;
			}
			else
			{
				moveInfluence = default;
				moveInfluence = new CurveParam(1f);
				rotInfluence = default;
				rotInfluence = new CurveParam(1f);
				num7 = 10000f;
			}
			int num8 = teamWorldInfluenceList.Add(new WorldInfluence
			{
				moveInfluence = moveInfluence,
				rotInfluence = rotInfluence,
				maxMoveSpeed = num7,
				maxRotationSpeed = num7
			});
			int num9 = teamWindInfoList.Add(default);
			teamComponentDict.Add(num, team);
			return num;
		}

		public void RemoveTeam(int teamId)
		{
			if ((uint)teamId >> 31 << 31 == 0)
			{
				teamDataList.Remove(teamId);
				teamMassList.Remove(teamId);
				teamGravityList.Remove(teamId);
				teamDragList.Remove(teamId);
				teamMaxVelocityList.Remove(teamId);
				teamDepthInfluenceList.Remove(teamId);
				teamWorldInfluenceList.Remove(teamId);
				teamWindInfoList.Remove(teamId);
				teamComponentDict.Remove(teamId);
			}
		}

		public void SetEnable(int teamId, bool sw)
		{
			if ((uint)teamId >> 31 << 31 == 0)
			{
				SetFlag(teamId, 196609u, sw);
			}
		}

		public bool IsValid(int teamId)
		{
			return (uint)teamId >> 31 == 0;
		}

		public bool IsValidData(int teamId)
		{
			if ((uint)teamId >> 31 << 31 == 0)
			{
				return teamComponentDict.ContainsKey(teamId);
			}
			return false;
		}

		public bool IsActive(int teamId)
		{
			if ((uint)teamId >> 31 << 31 == 0)
			{
				return (byte)(teamDataList[teamId].flag & 1) != 0;
			}
			return false;
		}

		public void SetFlag(int teamId, uint flag, bool sw)
		{
			if ((uint)teamId >> 31 << 31 != 0)
			{
				return;
			}
			TeamData teamData = teamDataList[teamId];
			if ((teamData.flag & 1) != ((sw ? ((byte)(teamData.flag & 1) != 0 || (flag & 1) != 0) : ((byte)(teamData.flag & 1) != 0 && (flag & 1) == 0)) ? 1u : 0u))
			{
				int num = activeTeamCount;
				int num2 = num;
				bool num3;
				if (sw)
				{
					if ((byte)(teamData.flag & 1) != 0)
					{
						goto IL_01ad;
					}
					num3 = (flag & 1) != 0;
				}
				else
				{
					if ((byte)(teamData.flag & 1) == 0)
					{
						goto IL_01b7;
					}
					num3 = (flag & 1) == 0;
				}
				if (!num3)
				{
					goto IL_01b7;
				}
				IL_01ad:
				int num4 = 1;
				activeTeamCount = num2 + num4;
				goto IL_01cb;
				IL_01b7:
				num4 = -1;
				activeTeamCount = num2 + num4;
			}
			IL_01cb:
			teamDataList[teamId] = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = teamData.colliderChunk,
				skinningBoneChunk = teamData.skinningBoneChunk,
				flag = ((!sw) ? (teamData.flag & ~flag) : (teamData.flag | flag)),
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount,
				blendRatio = teamData.blendRatio,
				externalForce = teamData.externalForce,
				forceMassInfluence = teamData.forceMassInfluence,
				forceWindInfluence = teamData.forceWindInfluence,
				forceWindRandomScale = teamData.forceWindRandomScale,
				forceWindSynchronization = teamData.forceWindSynchronization,
				velocityWeight = teamData.velocityWeight,
				velocityRecoverySpeed = teamData.velocityRecoverySpeed,
				gravityDirection = teamData.gravityDirection,
				forceMode = teamData.forceMode,
				impactForce = teamData.impactForce,
				calcCount = teamData.calcCount,
				restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
				adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
				springGroupIndex = teamData.springGroupIndex,
				volumeGroupIndex = teamData.volumeGroupIndex,
				airLineGroupIndex = teamData.airLineGroupIndex,
				lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
				twistGroupIndex = teamData.twistGroupIndex,
				compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
			};
		}

		public bool IsFlag(int teamId, uint flag)
		{
			if ((uint)teamId >> 31 << 31 == 0)
			{
				return (teamDataList[teamId].flag & flag) != 0;
			}
			return false;
		}

		public void SetParticleChunk(int teamId, ChunkData chunk)
		{
			TeamData teamData = teamDataList[teamId];
			teamDataList[teamId] = new TeamData
			{
				particleChunk = chunk,
				colliderChunk = teamData.colliderChunk,
				skinningBoneChunk = teamData.skinningBoneChunk,
				flag = teamData.flag,
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount,
				blendRatio = teamData.blendRatio,
				externalForce = teamData.externalForce,
				forceMassInfluence = teamData.forceMassInfluence,
				forceWindInfluence = teamData.forceWindInfluence,
				forceWindRandomScale = teamData.forceWindRandomScale,
				forceWindSynchronization = teamData.forceWindSynchronization,
				velocityWeight = teamData.velocityWeight,
				velocityRecoverySpeed = teamData.velocityRecoverySpeed,
				gravityDirection = teamData.gravityDirection,
				forceMode = teamData.forceMode,
				impactForce = teamData.impactForce,
				calcCount = teamData.calcCount,
				restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
				adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
				springGroupIndex = teamData.springGroupIndex,
				volumeGroupIndex = teamData.volumeGroupIndex,
				airLineGroupIndex = teamData.airLineGroupIndex,
				lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
				twistGroupIndex = teamData.twistGroupIndex,
				compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
			};
		}

		public void SetFriction(int teamId, float dynamicFriction, float staticFriction)
		{
			TeamData teamData = teamDataList[teamId];
			teamDataList[teamId] = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = teamData.colliderChunk,
				skinningBoneChunk = teamData.skinningBoneChunk,
				flag = teamData.flag,
				dynamicFriction = dynamicFriction,
				staticFriction = staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount,
				blendRatio = teamData.blendRatio,
				externalForce = teamData.externalForce,
				forceMassInfluence = teamData.forceMassInfluence,
				forceWindInfluence = teamData.forceWindInfluence,
				forceWindRandomScale = teamData.forceWindRandomScale,
				forceWindSynchronization = teamData.forceWindSynchronization,
				velocityWeight = teamData.velocityWeight,
				velocityRecoverySpeed = teamData.velocityRecoverySpeed,
				gravityDirection = teamData.gravityDirection,
				forceMode = teamData.forceMode,
				impactForce = teamData.impactForce,
				calcCount = teamData.calcCount,
				restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
				adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
				springGroupIndex = teamData.springGroupIndex,
				volumeGroupIndex = teamData.volumeGroupIndex,
				airLineGroupIndex = teamData.airLineGroupIndex,
				lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
				twistGroupIndex = teamData.twistGroupIndex,
				compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
			};
		}

		public void SetMass(int teamId, BezierParam mass)
		{
			FixedNativeList<CurveParam> fixedNativeList = teamMassList;
			CurveParam curveParam = default;
			fixedNativeList[teamId] = new CurveParam(mass);
		}

		public void SetGravity(int teamId, BezierParam gravity)
		{
			FixedNativeList<CurveParam> fixedNativeList = teamGravityList;
			CurveParam curveParam = default;
			fixedNativeList[teamId] = new CurveParam(gravity);
		}

		public void SetGravityDirection(int teamId, global::Unity.Mathematics.float3 dir)
		{
			TeamData teamData = teamDataList[teamId];
			float z;
			float y2;
			float x2;
			if (!(dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y) >= 1E-06f))
			{
				float x = dir.x;
				float y = dir.y;
				z = dir.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				float num = dir.x * (1f / (float)global::System.Math.Sqrt(dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y)));
				float num2 = dir.y * (1f / (float)global::System.Math.Sqrt(dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y)));
				z = dir.z * (1f / (float)global::System.Math.Sqrt(dir.z * dir.z + (dir.x * dir.x + dir.y * dir.y)));
				y2 = num2;
				x2 = num;
			}
			teamDataList[teamId] = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = teamData.colliderChunk,
				skinningBoneChunk = teamData.skinningBoneChunk,
				flag = teamData.flag,
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount,
				blendRatio = teamData.blendRatio,
				externalForce = teamData.externalForce,
				forceMassInfluence = teamData.forceMassInfluence,
				forceWindInfluence = teamData.forceWindInfluence,
				forceWindRandomScale = teamData.forceWindRandomScale,
				forceWindSynchronization = teamData.forceWindSynchronization,
				velocityWeight = teamData.velocityWeight,
				velocityRecoverySpeed = teamData.velocityRecoverySpeed,
				gravityDirection = 
				{
					x = x2,
					y = y2,
					z = z
				},
				forceMode = teamData.forceMode,
				impactForce = teamData.impactForce,
				calcCount = teamData.calcCount,
				restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
				adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
				springGroupIndex = teamData.springGroupIndex,
				volumeGroupIndex = teamData.volumeGroupIndex,
				airLineGroupIndex = teamData.airLineGroupIndex,
				lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
				twistGroupIndex = teamData.twistGroupIndex,
				compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
			};
		}

		public void SetDrag(int teamId, BezierParam drag)
		{
			FixedNativeList<CurveParam> fixedNativeList = teamDragList;
			CurveParam curveParam = default;
			fixedNativeList[teamId] = new CurveParam(drag);
		}

		public void SetMaxVelocity(int teamId, BezierParam maxVelocity)
		{
			FixedNativeList<CurveParam> fixedNativeList = teamMaxVelocityList;
			CurveParam curveParam = default;
			fixedNativeList[teamId] = new CurveParam(maxVelocity);
		}

		public void SetExternalForce(int teamId, float massInfluence, float windInfluence, float windRandomScale, float windSynchronization)
		{
			TeamData teamData = teamDataList[teamId];
			teamDataList[teamId] = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = teamData.colliderChunk,
				skinningBoneChunk = teamData.skinningBoneChunk,
				flag = teamData.flag,
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount,
				blendRatio = teamData.blendRatio,
				externalForce = teamData.externalForce,
				forceMassInfluence = massInfluence,
				forceWindInfluence = windInfluence,
				forceWindRandomScale = windRandomScale,
				forceWindSynchronization = windSynchronization,
				velocityWeight = teamData.velocityWeight,
				velocityRecoverySpeed = teamData.velocityRecoverySpeed,
				gravityDirection = teamData.gravityDirection,
				forceMode = teamData.forceMode,
				impactForce = teamData.impactForce,
				calcCount = teamData.calcCount,
				restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
				adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
				springGroupIndex = teamData.springGroupIndex,
				volumeGroupIndex = teamData.volumeGroupIndex,
				airLineGroupIndex = teamData.airLineGroupIndex,
				lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
				twistGroupIndex = teamData.twistGroupIndex,
				compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
			};
		}

		public void SetDepthInfluence(int teamId, BezierParam depthInfluence)
		{
			FixedNativeList<CurveParam> fixedNativeList = teamDepthInfluenceList;
			CurveParam curveParam = default;
			fixedNativeList[teamId] = new CurveParam(depthInfluence);
		}

		public void SetWorldInfluence(int teamId, float maxSpeed, float maxRotatinSpeed, BezierParam moveInfluence, BezierParam rotInfluence, bool resetTeleport, float teleportDistance, float teleportRotation, float resetStabilizationTime, ClothParams.TeleportMode teleportMode, bool useClampRotation, BezierParam clampRotation)
		{
			WorldInfluence worldInfluence = teamWorldInfluenceList[teamId];
			CurveParam curveParam = default;
			curveParam = new CurveParam(moveInfluence);
			CurveParam curveParam2 = default;
			curveParam2 = new CurveParam(rotInfluence);
			float clampRotationLimit = CalcClampRotationLimit(useClampRotation, clampRotation);
			teamWorldInfluenceList[teamId] = new WorldInfluence
			{
				moveInfluence = curveParam,
				rotInfluence = curveParam2,
				maxMoveSpeed = maxSpeed,
				maxRotationSpeed = maxRotatinSpeed,
				nowPosition = worldInfluence.nowPosition,
				oldPosition = worldInfluence.oldPosition,
				moveOffset = worldInfluence.moveOffset,
				moveIgnoreRatio = worldInfluence.moveIgnoreRatio,
				nowRotation = worldInfluence.nowRotation,
				oldRotation = worldInfluence.oldRotation,
				rotationOffset = worldInfluence.rotationOffset,
				rotationIgnoreRatio = worldInfluence.rotationIgnoreRatio,
				resetTeleport = (resetTeleport ? 1 : 0),
				teleportDistance = teleportDistance,
				teleportRotation = teleportRotation,
				teleportMode = teleportMode,
				stabilizationTime = resetStabilizationTime,
				clampRotationLimit = clampRotationLimit
			};
		}

		private float CalcClampRotationLimit(bool useClampRotation, BezierParam clampRotation)
		{
			float num = ((!useClampRotation) ? 180f : clampRotation.Evaluate(0.5f));
			return (float)global::System.Math.Pow(((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num / 90f) & 0x7FFFFFFF) <= 2139095040u && !(num / 90f > 1f)) ? (num / 90f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num / 90f) & 0x7FFFFFFF) <= 2139095040u && !(num / 90f > 1f)) ? (num / 90f) : 1f) < 0f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(num / 90f) & 0x7FFFFFFF) <= 2139095040u && !(num / 90f > 1f)) ? (num / 90f) : 1f)) : 0.0, 0.5);
		}

		public void SetWorldInfluence(int teamId, float maxSpeed, float maxRotationSpeed, BezierParam moveInfluence, BezierParam rotInfluence)
		{
			WorldInfluence worldInfluence = teamWorldInfluenceList[teamId];
			CurveParam curveParam = default;
			curveParam = new CurveParam(moveInfluence);
			CurveParam curveParam2 = default;
			curveParam2 = new CurveParam(rotInfluence);
			teamWorldInfluenceList[teamId] = new WorldInfluence
			{
				moveInfluence = curveParam,
				rotInfluence = curveParam2,
				maxMoveSpeed = maxSpeed,
				maxRotationSpeed = maxRotationSpeed,
				nowPosition = worldInfluence.nowPosition,
				oldPosition = worldInfluence.oldPosition,
				moveOffset = worldInfluence.moveOffset,
				moveIgnoreRatio = worldInfluence.moveIgnoreRatio,
				nowRotation = worldInfluence.nowRotation,
				oldRotation = worldInfluence.oldRotation,
				rotationOffset = worldInfluence.rotationOffset,
				rotationIgnoreRatio = worldInfluence.rotationIgnoreRatio,
				resetTeleport = worldInfluence.resetTeleport,
				teleportDistance = worldInfluence.teleportDistance,
				teleportRotation = worldInfluence.teleportRotation,
				teleportMode = worldInfluence.teleportMode,
				stabilizationTime = worldInfluence.stabilizationTime,
				clampRotationLimit = worldInfluence.clampRotationLimit
			};
		}

		public void SetAfterTeleport(int teamId, bool resetTeleport, float teleportDistance, float teleportRotation, ClothParams.TeleportMode teleportMode)
		{
			WorldInfluence worldInfluence = teamWorldInfluenceList[teamId];
			teamWorldInfluenceList[teamId] = new WorldInfluence
			{
				moveInfluence = worldInfluence.moveInfluence,
				rotInfluence = worldInfluence.rotInfluence,
				maxMoveSpeed = worldInfluence.maxMoveSpeed,
				maxRotationSpeed = worldInfluence.maxRotationSpeed,
				nowPosition = worldInfluence.nowPosition,
				oldPosition = worldInfluence.oldPosition,
				moveOffset = worldInfluence.moveOffset,
				moveIgnoreRatio = worldInfluence.moveIgnoreRatio,
				nowRotation = worldInfluence.nowRotation,
				oldRotation = worldInfluence.oldRotation,
				rotationOffset = worldInfluence.rotationOffset,
				rotationIgnoreRatio = worldInfluence.rotationIgnoreRatio,
				resetTeleport = (resetTeleport ? 1 : 0),
				teleportDistance = teleportDistance,
				teleportRotation = teleportRotation,
				teleportMode = teleportMode,
				stabilizationTime = worldInfluence.stabilizationTime,
				clampRotationLimit = worldInfluence.clampRotationLimit
			};
		}

		public void SetStabilizationTime(int teamId, float resetStabilizationTime)
		{
			WorldInfluence worldInfluence = teamWorldInfluenceList[teamId];
			teamWorldInfluenceList[teamId] = new WorldInfluence
			{
				moveInfluence = worldInfluence.moveInfluence,
				rotInfluence = worldInfluence.rotInfluence,
				maxMoveSpeed = worldInfluence.maxMoveSpeed,
				maxRotationSpeed = worldInfluence.maxRotationSpeed,
				nowPosition = worldInfluence.nowPosition,
				oldPosition = worldInfluence.oldPosition,
				moveOffset = worldInfluence.moveOffset,
				moveIgnoreRatio = worldInfluence.moveIgnoreRatio,
				nowRotation = worldInfluence.nowRotation,
				oldRotation = worldInfluence.oldRotation,
				rotationOffset = worldInfluence.rotationOffset,
				rotationIgnoreRatio = worldInfluence.rotationIgnoreRatio,
				resetTeleport = worldInfluence.resetTeleport,
				teleportDistance = worldInfluence.teleportDistance,
				teleportRotation = worldInfluence.teleportRotation,
				teleportMode = worldInfluence.teleportMode,
				stabilizationTime = resetStabilizationTime,
				clampRotationLimit = worldInfluence.clampRotationLimit
			};
		}

		public void ResetWorldInfluenceTarget(int teamId, global::UnityEngine.Transform target)
		{
			global::Unity.Mathematics.float3 float5 = target.position;
			global::Unity.Mathematics.quaternion quaternion2 = target.rotation;
			WorldInfluence worldInfluence = teamWorldInfluenceList[teamId];
			teamWorldInfluenceList[teamId] = new WorldInfluence
			{
				moveInfluence = worldInfluence.moveInfluence,
				rotInfluence = worldInfluence.rotInfluence,
				maxMoveSpeed = worldInfluence.maxMoveSpeed,
				maxRotationSpeed = worldInfluence.maxRotationSpeed,
				nowPosition = float5,
				oldPosition = float5,
				moveOffset = worldInfluence.moveOffset,
				moveIgnoreRatio = worldInfluence.moveIgnoreRatio,
				nowRotation = quaternion2,
				oldRotation = quaternion2,
				rotationOffset = worldInfluence.rotationOffset,
				rotationIgnoreRatio = worldInfluence.rotationIgnoreRatio,
				resetTeleport = worldInfluence.resetTeleport,
				teleportDistance = worldInfluence.teleportDistance,
				teleportRotation = worldInfluence.teleportRotation,
				teleportMode = worldInfluence.teleportMode,
				stabilizationTime = worldInfluence.stabilizationTime,
				clampRotationLimit = worldInfluence.clampRotationLimit
			};
		}

		public void SetClampRotation(int teamId, bool useClampRotation, BezierParam clampRotation)
		{
			WorldInfluence worldInfluence = teamWorldInfluenceList[teamId];
			global::ReSekai.Decompiler.Unrecovered.At(169133020uL);
			float clampRotationLimit = CalcClampRotationLimit(useClampRotation, clampRotation);
			teamWorldInfluenceList[teamId] = new WorldInfluence
			{
				moveInfluence = worldInfluence.moveInfluence,
				rotInfluence = worldInfluence.rotInfluence,
				maxMoveSpeed = worldInfluence.maxMoveSpeed,
				maxRotationSpeed = worldInfluence.maxRotationSpeed,
				nowPosition = worldInfluence.nowPosition,
				oldPosition = worldInfluence.oldPosition,
				moveOffset = worldInfluence.moveOffset,
				moveIgnoreRatio = worldInfluence.moveIgnoreRatio,
				nowRotation = worldInfluence.nowRotation,
				oldRotation = worldInfluence.oldRotation,
				rotationOffset = worldInfluence.rotationOffset,
				rotationIgnoreRatio = worldInfluence.rotationIgnoreRatio,
				resetTeleport = worldInfluence.resetTeleport,
				teleportDistance = worldInfluence.teleportDistance,
				teleportRotation = worldInfluence.teleportRotation,
				teleportMode = worldInfluence.teleportMode,
				stabilizationTime = worldInfluence.stabilizationTime,
				clampRotationLimit = clampRotationLimit
			};
		}

		public void SetSelfCollisionRange(int teamId, float range)
		{
			TeamData teamData = teamDataList[teamId];
			teamDataList[teamId] = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = teamData.colliderChunk,
				skinningBoneChunk = teamData.skinningBoneChunk,
				flag = teamData.flag,
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = range,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount,
				blendRatio = teamData.blendRatio,
				externalForce = teamData.externalForce,
				forceMassInfluence = teamData.forceMassInfluence,
				forceWindInfluence = teamData.forceWindInfluence,
				forceWindRandomScale = teamData.forceWindRandomScale,
				forceWindSynchronization = teamData.forceWindSynchronization,
				velocityWeight = teamData.velocityWeight,
				velocityRecoverySpeed = teamData.velocityRecoverySpeed,
				gravityDirection = teamData.gravityDirection,
				forceMode = teamData.forceMode,
				impactForce = teamData.impactForce,
				calcCount = teamData.calcCount,
				restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
				adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
				springGroupIndex = teamData.springGroupIndex,
				volumeGroupIndex = teamData.volumeGroupIndex,
				airLineGroupIndex = teamData.airLineGroupIndex,
				lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
				twistGroupIndex = teamData.twistGroupIndex,
				compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
			};
		}

		public void SetBoneIndex(int teamId, int boneIndex, global::UnityEngine.Vector3 initScale)
		{
			TeamData teamData = teamDataList[teamId];
			global::Unity.Mathematics.float3 initScale2 = initScale;
			teamDataList[teamId] = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = teamData.colliderChunk,
				skinningBoneChunk = teamData.skinningBoneChunk,
				flag = teamData.flag,
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = boneIndex,
				initScale = initScale2,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount,
				blendRatio = teamData.blendRatio,
				externalForce = teamData.externalForce,
				forceMassInfluence = teamData.forceMassInfluence,
				forceWindInfluence = teamData.forceWindInfluence,
				forceWindRandomScale = teamData.forceWindRandomScale,
				forceWindSynchronization = teamData.forceWindSynchronization,
				velocityWeight = teamData.velocityWeight,
				velocityRecoverySpeed = teamData.velocityRecoverySpeed,
				gravityDirection = teamData.gravityDirection,
				forceMode = teamData.forceMode,
				impactForce = teamData.impactForce,
				calcCount = teamData.calcCount,
				restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
				adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
				springGroupIndex = teamData.springGroupIndex,
				volumeGroupIndex = teamData.volumeGroupIndex,
				airLineGroupIndex = teamData.airLineGroupIndex,
				lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
				twistGroupIndex = teamData.twistGroupIndex,
				compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
			};
		}

		internal void AddColliderParticle(int teamId, int particleIndex)
		{
			TeamData teamData = teamDataList[teamId];
			ChunkData chunk = teamData.colliderChunk;
			if (!chunk.IsValid())
			{
				chunk = colliderList.AddChunk(4);
			}
			ChunkData colliderChunk = colliderList.AddData(chunk, particleIndex);
			teamDataList[teamId] = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = colliderChunk,
				skinningBoneChunk = teamData.skinningBoneChunk,
				flag = teamData.flag,
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount,
				blendRatio = teamData.blendRatio,
				externalForce = teamData.externalForce,
				forceMassInfluence = teamData.forceMassInfluence,
				forceWindInfluence = teamData.forceWindInfluence,
				forceWindRandomScale = teamData.forceWindRandomScale,
				forceWindSynchronization = teamData.forceWindSynchronization,
				velocityWeight = teamData.velocityWeight,
				velocityRecoverySpeed = teamData.velocityRecoverySpeed,
				gravityDirection = teamData.gravityDirection,
				forceMode = teamData.forceMode,
				impactForce = teamData.impactForce,
				calcCount = teamData.calcCount,
				restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
				adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
				springGroupIndex = teamData.springGroupIndex,
				volumeGroupIndex = teamData.volumeGroupIndex,
				airLineGroupIndex = teamData.airLineGroupIndex,
				lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
				twistGroupIndex = teamData.twistGroupIndex,
				compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
			};
		}

		internal void RemoveColliderParticle(int teamId, int particleIndex)
		{
			TeamData teamData = teamDataList[teamId];
			ChunkData colliderChunk = teamData.colliderChunk;
			if (colliderChunk.IsValid())
			{
				ChunkData colliderChunk2 = colliderList.RemoveData(colliderChunk, particleIndex);
				teamDataList[teamId] = new TeamData
				{
					particleChunk = teamData.particleChunk,
					colliderChunk = colliderChunk2,
					skinningBoneChunk = teamData.skinningBoneChunk,
					flag = teamData.flag,
					dynamicFriction = teamData.dynamicFriction,
					staticFriction = teamData.staticFriction,
					selfCollisionRange = teamData.selfCollisionRange,
					boneIndex = teamData.boneIndex,
					initScale = teamData.initScale,
					scaleRatio = teamData.scaleRatio,
					scaleDirection = teamData.scaleDirection,
					quaternionScale = teamData.quaternionScale,
					time = teamData.time,
					oldTime = teamData.oldTime,
					addTime = teamData.addTime,
					timeScale = teamData.timeScale,
					nowTime = teamData.nowTime,
					startTime = teamData.startTime,
					updateCount = teamData.updateCount,
					blendRatio = teamData.blendRatio,
					externalForce = teamData.externalForce,
					forceMassInfluence = teamData.forceMassInfluence,
					forceWindInfluence = teamData.forceWindInfluence,
					forceWindRandomScale = teamData.forceWindRandomScale,
					forceWindSynchronization = teamData.forceWindSynchronization,
					velocityWeight = teamData.velocityWeight,
					velocityRecoverySpeed = teamData.velocityRecoverySpeed,
					gravityDirection = teamData.gravityDirection,
					forceMode = teamData.forceMode,
					impactForce = teamData.impactForce,
					calcCount = teamData.calcCount,
					restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
					triangleBendGroupIndex = teamData.triangleBendGroupIndex,
					clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
					clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
					clampPositionGroupIndex = teamData.clampPositionGroupIndex,
					clampRotationGroupIndex = teamData.clampRotationGroupIndex,
					restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
					adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
					springGroupIndex = teamData.springGroupIndex,
					volumeGroupIndex = teamData.volumeGroupIndex,
					airLineGroupIndex = teamData.airLineGroupIndex,
					lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
					triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
					selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
					edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
					penetrationGroupIndex = teamData.penetrationGroupIndex,
					baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
					twistGroupIndex = teamData.twistGroupIndex,
					compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
				};
			}
		}

		internal void RemoveCollider(int teamId, ColliderComponent collider)
		{
			if (!(collider == null) && teamComponentDict.ContainsKey(teamId))
			{
				teamComponentDict[teamId].TeamData.RemoveCollider(collider);
			}
		}

		public void ResetFuturePredictionCollidere(int teamId)
		{
			ChunkData colliderChunk = teamDataList[teamId].colliderChunk;
			if (colliderChunk.IsValid())
			{
				colliderList.Process(act: (int pindex) =>
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Particle.ResetFuturePredictionTransform(pindex);
				}, chunk: colliderChunk);
			}
		}

		public void AddSkinningBoneIndex(int teamId, global::System.Collections.Generic.List<global::UnityEngine.Transform> boneList)
		{
			if (boneList.Count == 0)
			{
				return;
			}
			TeamData teamData = teamDataList[teamId];
			ChunkData chunkData = teamData.skinningBoneChunk;
			if (!chunkData.IsValid())
			{
				chunkData = skinningBoneList.AddChunk(boneList.Count);
			}
			foreach (global::UnityEngine.Transform bone in boneList)
			{
				if ((bool)bone)
				{
					int data = Bone.AddBone(bone);
					chunkData = skinningBoneList.AddData(chunkData, data);
				}
			}
			teamDataList[teamId] = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = teamData.colliderChunk,
				skinningBoneChunk = chunkData,
				flag = teamData.flag,
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount,
				blendRatio = teamData.blendRatio,
				externalForce = teamData.externalForce,
				forceMassInfluence = teamData.forceMassInfluence,
				forceWindInfluence = teamData.forceWindInfluence,
				forceWindRandomScale = teamData.forceWindRandomScale,
				forceWindSynchronization = teamData.forceWindSynchronization,
				velocityWeight = teamData.velocityWeight,
				velocityRecoverySpeed = teamData.velocityRecoverySpeed,
				gravityDirection = teamData.gravityDirection,
				forceMode = teamData.forceMode,
				impactForce = teamData.impactForce,
				calcCount = teamData.calcCount,
				restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
				adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
				springGroupIndex = teamData.springGroupIndex,
				volumeGroupIndex = teamData.volumeGroupIndex,
				airLineGroupIndex = teamData.airLineGroupIndex,
				lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
				twistGroupIndex = teamData.twistGroupIndex,
				compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
			};
		}

		public void RemoveSkinningBoneIndex(int teamId)
		{
			TeamData teamData = teamDataList[teamId];
			ChunkData skinningBoneChunk = teamData.skinningBoneChunk;
			if (!skinningBoneChunk.IsValid())
			{
				return;
			}
			FixedMultiNativeList<int> fixedMultiNativeList = skinningBoneList;
			int num;
			if (skinningBoneChunk.dataLength < 1)
			{
				num = ((fixedMultiNativeList == null) ? 1 : 0) & 1;
			}
			else
			{
				bool flag = fixedMultiNativeList == null;
				int num2 = 0;
				bool flag2 = flag;
				while (true)
				{
					if (flag2)
					{
						throw new global::System.NullReferenceException();
					}
					int boneIndex = fixedMultiNativeList[skinningBoneChunk.startIndex + num2];
					bool flag3 = Bone.RemoveBone(boneIndex);
					fixedMultiNativeList = skinningBoneList;
					if (num2 + 1 >= skinningBoneChunk.dataLength)
					{
						break;
					}
					bool flag4 = fixedMultiNativeList == null;
					num2++;
					flag2 = flag4;
				}
				num = ((fixedMultiNativeList == null) ? 1 : 0) & 1;
			}
			if (num != 0)
			{
				throw new global::System.NullReferenceException();
			}
			fixedMultiNativeList.RemoveChunk(skinningBoneChunk);
			teamDataList[teamId] = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = teamData.colliderChunk,
				flag = teamData.flag,
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount,
				blendRatio = teamData.blendRatio,
				externalForce = teamData.externalForce,
				forceMassInfluence = teamData.forceMassInfluence,
				forceWindInfluence = teamData.forceWindInfluence,
				forceWindRandomScale = teamData.forceWindRandomScale,
				forceWindSynchronization = teamData.forceWindSynchronization,
				velocityWeight = teamData.velocityWeight,
				velocityRecoverySpeed = teamData.velocityRecoverySpeed,
				gravityDirection = teamData.gravityDirection,
				forceMode = teamData.forceMode,
				impactForce = teamData.impactForce,
				calcCount = teamData.calcCount,
				restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
				adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
				springGroupIndex = teamData.springGroupIndex,
				volumeGroupIndex = teamData.volumeGroupIndex,
				airLineGroupIndex = teamData.airLineGroupIndex,
				lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
				twistGroupIndex = teamData.twistGroupIndex,
				compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
			};
		}

		public void SetTimeScale(int teamId, float timeScale)
		{
			TeamData teamData = teamDataList[teamId];
			FixedNativeList<TeamData> fixedNativeList = teamDataList;
			TeamData value = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = teamData.colliderChunk,
				skinningBoneChunk = teamData.skinningBoneChunk,
				flag = teamData.flag,
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime
			};
			float timeScale2;
			if (!(timeScale < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(timeScale);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				timeScale2 = ((timeScale == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(timeScale < num)) ? num : timeScale))))));
			}
			else
			{
				timeScale2 = 0f;
			}
			value.timeScale = timeScale2;
			value.nowTime = teamData.nowTime;
			value.startTime = teamData.startTime;
			value.updateCount = teamData.updateCount;
			value.blendRatio = teamData.blendRatio;
			value.externalForce = teamData.externalForce;
			value.forceMassInfluence = teamData.forceMassInfluence;
			value.forceWindInfluence = teamData.forceWindInfluence;
			value.forceWindRandomScale = teamData.forceWindRandomScale;
			value.forceWindSynchronization = teamData.forceWindSynchronization;
			value.velocityWeight = teamData.velocityWeight;
			value.velocityRecoverySpeed = teamData.velocityRecoverySpeed;
			value.gravityDirection = teamData.gravityDirection;
			value.forceMode = teamData.forceMode;
			value.impactForce = teamData.impactForce;
			value.calcCount = teamData.calcCount;
			value.restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex;
			value.triangleBendGroupIndex = teamData.triangleBendGroupIndex;
			value.clampDistanceGroupIndex = teamData.clampDistanceGroupIndex;
			value.clampDistance2GroupIndex = teamData.clampDistance2GroupIndex;
			value.clampPositionGroupIndex = teamData.clampPositionGroupIndex;
			value.clampRotationGroupIndex = teamData.clampRotationGroupIndex;
			value.restoreRotationGroupIndex = teamData.restoreRotationGroupIndex;
			value.adjustRotationGroupIndex = teamData.adjustRotationGroupIndex;
			value.springGroupIndex = teamData.springGroupIndex;
			value.volumeGroupIndex = teamData.volumeGroupIndex;
			value.airLineGroupIndex = teamData.airLineGroupIndex;
			value.lineWorkerGroupIndex = teamData.lineWorkerGroupIndex;
			value.triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex;
			value.selfCollisionGroupIndex = teamData.selfCollisionGroupIndex;
			value.edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex;
			value.penetrationGroupIndex = teamData.penetrationGroupIndex;
			value.baseSkinningGroupIndex = teamData.baseSkinningGroupIndex;
			value.twistGroupIndex = teamData.twistGroupIndex;
			value.compositeRotationGroupIndex = teamData.compositeRotationGroupIndex;
			fixedNativeList[teamId] = value;
		}

		public float GetTimeScale(int teamId)
		{
			return teamDataList[teamId].timeScale;
		}

		public void SetBlendRatio(int teamId, float blendRatio)
		{
			TeamData teamData = teamDataList[teamId];
			FixedNativeList<TeamData> fixedNativeList = teamDataList;
			TeamData value = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = teamData.colliderChunk,
				skinningBoneChunk = teamData.skinningBoneChunk,
				flag = teamData.flag,
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount
			};
			float blendRatio2;
			if (!(blendRatio < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(blendRatio);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				blendRatio2 = ((blendRatio == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(blendRatio < num)) ? num : blendRatio))))));
			}
			else
			{
				blendRatio2 = 0f;
			}
			value.blendRatio = blendRatio2;
			value.externalForce = teamData.externalForce;
			value.forceMassInfluence = teamData.forceMassInfluence;
			value.forceWindInfluence = teamData.forceWindInfluence;
			value.forceWindRandomScale = teamData.forceWindRandomScale;
			value.forceWindSynchronization = teamData.forceWindSynchronization;
			value.velocityWeight = teamData.velocityWeight;
			value.velocityRecoverySpeed = teamData.velocityRecoverySpeed;
			value.gravityDirection = teamData.gravityDirection;
			value.forceMode = teamData.forceMode;
			value.impactForce = teamData.impactForce;
			value.calcCount = teamData.calcCount;
			value.restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex;
			value.triangleBendGroupIndex = teamData.triangleBendGroupIndex;
			value.clampDistanceGroupIndex = teamData.clampDistanceGroupIndex;
			value.clampDistance2GroupIndex = teamData.clampDistance2GroupIndex;
			value.clampPositionGroupIndex = teamData.clampPositionGroupIndex;
			value.clampRotationGroupIndex = teamData.clampRotationGroupIndex;
			value.restoreRotationGroupIndex = teamData.restoreRotationGroupIndex;
			value.adjustRotationGroupIndex = teamData.adjustRotationGroupIndex;
			value.springGroupIndex = teamData.springGroupIndex;
			value.volumeGroupIndex = teamData.volumeGroupIndex;
			value.airLineGroupIndex = teamData.airLineGroupIndex;
			value.lineWorkerGroupIndex = teamData.lineWorkerGroupIndex;
			value.triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex;
			value.selfCollisionGroupIndex = teamData.selfCollisionGroupIndex;
			value.edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex;
			value.penetrationGroupIndex = teamData.penetrationGroupIndex;
			value.baseSkinningGroupIndex = teamData.baseSkinningGroupIndex;
			value.twistGroupIndex = teamData.twistGroupIndex;
			value.compositeRotationGroupIndex = teamData.compositeRotationGroupIndex;
			fixedNativeList[teamId] = value;
		}

		public float GetBlendRatio(int teamId)
		{
			return teamDataList[teamId].blendRatio;
		}

		public void SetImpactForce(int teamId, global::Unity.Mathematics.float3 force, ForceMode mode)
		{
			TeamData teamData = teamDataList[teamId];
			teamDataList[teamId] = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = teamData.colliderChunk,
				skinningBoneChunk = teamData.skinningBoneChunk,
				flag = teamData.flag,
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount,
				blendRatio = teamData.blendRatio,
				externalForce = teamData.externalForce,
				forceMassInfluence = teamData.forceMassInfluence,
				forceWindInfluence = teamData.forceWindInfluence,
				forceWindRandomScale = teamData.forceWindRandomScale,
				forceWindSynchronization = teamData.forceWindSynchronization,
				velocityWeight = teamData.velocityWeight,
				velocityRecoverySpeed = teamData.velocityRecoverySpeed,
				gravityDirection = teamData.gravityDirection,
				forceMode = mode,
				impactForce = force,
				calcCount = teamData.calcCount,
				restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
				adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
				springGroupIndex = teamData.springGroupIndex,
				volumeGroupIndex = teamData.volumeGroupIndex,
				airLineGroupIndex = teamData.airLineGroupIndex,
				lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
				twistGroupIndex = teamData.twistGroupIndex,
				compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
			};
		}

		public void ResetStabilizationTime(int teamId, float resetStabilizationTime = -1f)
		{
			TeamData teamData = teamDataList[teamId];
			float velocityRecoverySpeed = ((!(resetStabilizationTime >= 0f)) ? teamWorldInfluenceList[teamId].stabilizationTime : resetStabilizationTime);
			teamDataList[teamId] = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = teamData.colliderChunk,
				skinningBoneChunk = teamData.skinningBoneChunk,
				flag = teamData.flag,
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount,
				blendRatio = teamData.blendRatio,
				externalForce = teamData.externalForce,
				forceMassInfluence = teamData.forceMassInfluence,
				forceWindInfluence = teamData.forceWindInfluence,
				forceWindRandomScale = teamData.forceWindRandomScale,
				forceWindSynchronization = teamData.forceWindSynchronization,
				velocityRecoverySpeed = velocityRecoverySpeed,
				gravityDirection = teamData.gravityDirection,
				forceMode = teamData.forceMode,
				impactForce = teamData.impactForce,
				calcCount = teamData.calcCount,
				restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
				adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
				springGroupIndex = teamData.springGroupIndex,
				volumeGroupIndex = teamData.volumeGroupIndex,
				airLineGroupIndex = teamData.airLineGroupIndex,
				lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
				twistGroupIndex = teamData.twistGroupIndex,
				compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
			};
		}

		public void SetUpdateMode(int teamId, PhysicsTeam.TeamUpdateMode updateMode)
		{
			TeamData teamData = teamDataList[teamId];
			uint flag = updateMode switch
			{
				PhysicsTeam.TeamUpdateMode.Normal => (teamData.flag & 0x7F) | (teamData.flag >> 8 << 8), 
				PhysicsTeam.TeamUpdateMode.UnityPhysics => teamData.flag | 0x80, 
				_ => teamData.flag, 
			};
			teamDataList[teamId] = new TeamData
			{
				particleChunk = teamData.particleChunk,
				colliderChunk = teamData.colliderChunk,
				skinningBoneChunk = teamData.skinningBoneChunk,
				flag = flag,
				dynamicFriction = teamData.dynamicFriction,
				staticFriction = teamData.staticFriction,
				selfCollisionRange = teamData.selfCollisionRange,
				boneIndex = teamData.boneIndex,
				initScale = teamData.initScale,
				scaleRatio = teamData.scaleRatio,
				scaleDirection = teamData.scaleDirection,
				quaternionScale = teamData.quaternionScale,
				time = teamData.time,
				oldTime = teamData.oldTime,
				addTime = teamData.addTime,
				timeScale = teamData.timeScale,
				nowTime = teamData.nowTime,
				startTime = teamData.startTime,
				updateCount = teamData.updateCount,
				blendRatio = teamData.blendRatio,
				externalForce = teamData.externalForce,
				forceMassInfluence = teamData.forceMassInfluence,
				forceWindInfluence = teamData.forceWindInfluence,
				forceWindRandomScale = teamData.forceWindRandomScale,
				forceWindSynchronization = teamData.forceWindSynchronization,
				velocityWeight = teamData.velocityWeight,
				velocityRecoverySpeed = teamData.velocityRecoverySpeed,
				gravityDirection = teamData.gravityDirection,
				forceMode = teamData.forceMode,
				impactForce = teamData.impactForce,
				calcCount = teamData.calcCount,
				restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
				adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
				springGroupIndex = teamData.springGroupIndex,
				volumeGroupIndex = teamData.volumeGroupIndex,
				airLineGroupIndex = teamData.airLineGroupIndex,
				lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
				twistGroupIndex = teamData.twistGroupIndex,
				compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
			};
		}

		public void ChangeUseUnityPhysics(int teamId, bool sw)
		{
			TeamData teamData = teamDataList[teamId];
			if ((uint)teamData.boneIndex >> 31 << 31 == 0)
			{
				Bone.ChangeUnityPhysicsCount(teamData.boneIndex, sw);
			}
			if (teamComponentDict[teamId].GetComponentType() != ComponentType.MeshCloth && teamData.particleChunk.dataLength >= 1)
			{
				int startIndex = teamData.particleChunk.startIndex;
				int num = teamData.particleChunk.dataLength;
				int num2 = startIndex;
				while (true)
				{
					ChangeParticleUseUnityPhysics(num2, sw);
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
				}
			}
			if (teamData.colliderChunk.useLength < 1)
			{
				return;
			}
			int startIndex2 = teamData.colliderChunk.startIndex;
			int num3 = teamData.colliderChunk.useLength;
			int num4 = startIndex2;
			while (true)
			{
				ChangeParticleUseUnityPhysics(colliderList[num4], sw);
				if (num3 == 1)
				{
					break;
				}
				num4++;
				num3 += -1;
			}
		}

		private void ChangeParticleUseUnityPhysics(int pindex, bool unityPhysics)
		{
			PhysicsManagerParticleData.ParticleFlag value = Particle.flagList[pindex];
			if (value.IsReadTransform())
			{
				value.SetFlag(524288u, unityPhysics);
				Particle.flagList[pindex] = value;
				int num = Particle.transformIndexList[pindex];
				if ((uint)num >> 31 << 31 == 0)
				{
					Bone.ChangeUnityPhysicsCount(num, unityPhysics);
				}
			}
		}

		internal unsafe void ChangeBoneFlag(int teamId, PhysicsTeam.TeamCullingMode cullingMode, bool isCalculation)
		{
			TeamData teamData = teamDataList[teamId];
			FixedNativeList<byte> boneFlagList = Bone.boneFlagList;
			void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(boneFlagList.ToJobArray());
			int length = boneFlagList.ToJobArray().Length;
			global::Unity.Collections.NativeArray<byte> nativeArray = boneFlagList.ToJobArray();
			global::Unity.Collections.NativeArray<byte> nativeArray2 = Bone.boneFlagList.ToJobArray(1);
			bool isDelay = UpdateTime.IsDelay;
			bool flag;
			int num;
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2) == null)
			{
				flag = false;
				num = 0;
			}
			else if (!isDelay)
			{
				flag = false;
				num = 0;
			}
			else
			{
				bool flag2 = nativeArray2.Length == length;
				num = ((nativeArray2.Length == length) ? 1 : 0) & 1;
				flag = flag2;
			}
			long num3;
			switch (cullingMode)
			{
			case PhysicsTeam.TeamCullingMode.Off:
				num3 = 48L;
				num = 0;
				break;
			default:
				num3 = 0L;
				break;
			case PhysicsTeam.TeamCullingMode.Pause:
			{
				long num4 = ((!isCalculation) ? 0L : 48L);
				num = ((teamData.calcCount > 3 && flag) ? 1 : 0) & 1;
				num3 = num4;
				break;
			}
			case PhysicsTeam.TeamCullingMode.Reset:
			{
				long num2 = ((!isCalculation) ? 16L : 48L);
				num = 0;
				num3 = num2;
				break;
			}
			}
			if (teamData.particleChunk.dataLength < 1)
			{
				return;
			}
			int startIndex = teamData.particleChunk.startIndex;
			int num5 = teamData.particleChunk.dataLength;
			int num6 = startIndex;
			while (true)
			{
				int num7 = Particle.transformIndexList[num6];
				if ((uint)num7 >> 31 << 31 == 0)
				{
					byte b = ((byte*)unsafeBufferPointerWithoutChecks)[(long)(uint)num7 * (long)(uint)sizeof(byte)];
					((byte*)unsafeBufferPointerWithoutChecks)[(long)(uint)num7 * (long)(uint)sizeof(byte)] = (byte)((byte)(b & (byte)0xF) | (byte)((byte)(((ulong)num3 >> 4) & 0xFL) << (4 & 7)));
					if (num != 0)
					{
						((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray2))[(long)(uint)num7 * (long)(uint)sizeof(byte)] = (byte)((byte)(b & (byte)0xF) | (byte)((byte)(((ulong)num3 >> 4) & 0xFL) << (4 & 7)));
					}
				}
				if (num5 == 1)
				{
					break;
				}
				num6++;
				num5 += -1;
			}
		}

		internal void EarlyUpdateTeamAlways()
		{
			foreach (PhysicsTeam value in teamComponentDict.Values)
			{
				if (value != null && value.isActiveAndEnabled && value.CullingMode != PhysicsTeam.TeamCullingMode.Off && (uint)value.GetComponentType() >> 1 << 1 == 1000)
				{
					value.UpdateCullingMode(value);
				}
			}
		}

		internal void PreUpdateTeamAlways()
		{
			MagicaPhysicsManager magicaPhysicsManager = manager;
			normalUpdateCount = 0;
			physicsUpdateCount = 0;
			if (!magicaPhysicsManager.IsActive)
			{
				return;
			}
			global::UnityEngine.Behaviour behaviour;
			if (global::UnityEngine.Camera.main != null)
			{
				global::UnityEngine.Camera main = global::UnityEngine.Camera.main;
				if (main is null)
				{
					throw new global::System.NullReferenceException();
				}
				behaviour = main;
			}
			else
			{
				behaviour = manager;
			}
			global::UnityEngine.Transform transform = behaviour.transform;
			foreach (PhysicsTeam value in teamComponentDict.Values)
			{
				BaseCloth baseCloth = ((value is null || !(value is BaseCloth)) ? null : (value as BaseCloth));
				if (baseCloth == null)
				{
					continue;
				}
				ClothParams clothParams = baseCloth.Params;
				float distanceBlendRatio;
				if (clothParams.UseDistanceDisable)
				{
					global::UnityEngine.Transform disableReferenceObject = clothParams.DisableReferenceObject;
					bool flag = disableReferenceObject == null;
					global::UnityEngine.Vector3 position = value.transform.position;
					global::UnityEngine.Vector3 position2 = ((!flag) ? disableReferenceObject : transform).position;
					ClothParams clothParams2 = baseCloth.Params;
					float disableDistance = clothParams2.DisableDistance;
					float disableFadeDistance = clothParams2.DisableFadeDistance;
					float num = disableDistance - (disableFadeDistance + 1E-06f);
					float num2 = 0f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					if (disableDistance == ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))))))
					{
						distanceBlendRatio = 0f;
					}
					else
					{
						float num6 = (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) - disableDistance;
						float num7 = disableDistance - (disableFadeDistance + 1E-06f);
						float num8 = 0f;
						float num9 = num7;
						uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
						uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
						if (num6 / (((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) - disableDistance) < 0f)
						{
							distanceBlendRatio = 0f;
						}
						else
						{
							float num12 = (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) - disableDistance;
							float num13 = disableDistance - (disableFadeDistance + 1E-06f);
							float num14 = 0f;
							float num15 = num13;
							uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
							uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
							float num18 = num12 / (((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 & num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num16)) : ((!(num15 > num14)) ? num14 : num15)))))) - disableDistance);
							float num19 = 1f;
							float num20 = num18;
							uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
							uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
							distanceBlendRatio = ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(num20 < num19)) ? num19 : num20))))));
						}
					}
				}
				else
				{
					distanceBlendRatio = 1f;
				}
				baseCloth.Setup.DistanceBlendRatio = distanceBlendRatio;
				baseCloth.UpdateBlend();
				if (baseCloth.Status.IsActive)
				{
					switch (baseCloth.UpdateMode)
					{
					case PhysicsTeam.TeamUpdateMode.Normal:
						normalUpdateCount++;
						break;
					case PhysicsTeam.TeamUpdateMode.UnityPhysics:
						physicsUpdateCount++;
						break;
					}
				}
			}
		}

		internal int CalcMaxUpdateCount(int ups, float deltaTime, float physicsDeltaTime, float updateDeltaTime)
		{
			MagicaPhysicsManager magicaPhysicsManager = manager;
			UpdateTimeManager.UpdateMode updateMode = magicaPhysicsManager.UpdateTime.GetUpdateMode();
			float globalTimeScale = magicaPhysicsManager.GetGlobalTimeScale();
			global::System.Collections.Generic.Dictionary<int, global::MagicaCloth.PhysicsTeam>.Enumerator enumerator = teamComponentDict.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.KeyValuePair<int, global::MagicaCloth.PhysicsTeam> current = enumerator.Current;
					bool flag = current.Value == null;
					if (current.Key < 1 || flag)
					{
						continue;
					}
					TeamData teamData = teamDataList[current.Key];
					int num2;
					if (updateMode == UpdateTimeManager.UpdateMode.OncePerFrame && ((teamData.flag >> 7) & 1) << 7 == 0)
					{
						num2 = 1;
					}
					else
					{
						int num3;
						if ((teamData.nowTime + ((((teamData.flag >> 7) & 1) << 7 == 0) ? deltaTime : physicsDeltaTime) * ((((teamData.flag >> 8) & 1) << 8 != 0) ? 0f : (globalTimeScale * teamData.timeScale))) / updateDeltaTime == float.PositiveInfinity)
						{
							num3 = int.MinValue;
						}
						else
						{
							float num4 = (teamData.nowTime + ((((teamData.flag >> 7) & 1) << 7 == 0) ? deltaTime : physicsDeltaTime) * ((((teamData.flag >> 8) & 1) << 8 != 0) ? 0f : (globalTimeScale * teamData.timeScale))) / updateDeltaTime;
							num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
						}
						num2 = num3;
					}
					num = ((num > ((((((((teamData.flag >> 16) & 3) << 16 == 0) ? 1 : 0) & 1) | (int)((teamData.flag >> 7) & 1) | (((num2 > 1) ? 1 : 0) & 1)) == 0) ? 1 : num2)) ? num : ((((((((teamData.flag >> 16) & 3) << 16 == 0) ? 1 : 0) & 1) | (int)((teamData.flag >> 7) & 1) | (((num2 > 1) ? 1 : 0) & 1)) == 0) ? 1 : num2));
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return (num >= 4) ? 4 : num;
		}

		internal void PreUpdateTeamData(float deltaTime, float physicsDeltaTime, float updateDeltaTime, int ups, int maxUpdateCount)
		{
			bool isUnscaledUpdate = manager.UpdateTime.IsUnscaledUpdate;
			float globalTimeScale = manager.GetGlobalTimeScale();
			float timeScale = global::UnityEngine.Time.timeScale;
			float time = global::UnityEngine.Time.time;
			FixedNativeList<TeamData> fixedNativeList = teamDataList;
			FixedNativeList<WorldInfluence> fixedNativeList2 = teamWorldInfluenceList;
			if (fixedNativeList2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			FixedNativeList<WindInfo> fixedNativeList3 = teamWindInfoList;
			if (fixedNativeList3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamData = fixedNativeList.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.WorldInfluence> nativeArray = fixedNativeList2.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.WindInfo> nativeArray2 = fixedNativeList3.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList = Bone.bonePosList.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList = Bone.boneRotList.ToJobArray();
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> boneSclList = Bone.boneSclList.ToJobArray();
			int count = Wind.windDataList.Count;
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerWindData.WindData> windData = Wind.windDataList.ToJobArray();
			Compute.MasterJob = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: teamDataList.Length, dependsOn: Compute.MasterJob, jobData: new PreProcessTeamDataJob
			{
				deltaTime = ((!isUnscaledUpdate) ? updateDeltaTime : deltaTime),
				physicsDeltaTime = physicsDeltaTime,
				updateDeltaTime = updateDeltaTime,
				globalTimeScale = globalTimeScale,
				maxUpdateCount = maxUpdateCount,
				unityTimeScale = timeScale,
				elapsedTime = time,
				teamData = teamData,
				teamWorldInfluenceList = nativeArray,
				teamWindInfoList = nativeArray2,
				bonePosList = bonePosList,
				boneRotList = boneRotList,
				boneSclList = boneSclList,
				windCount = count,
				windData = windData
			}, innerloopBatchCount: 2);
		}

		internal void PostUpdateTeamData()
		{
			UpdateTimeManager updateTime = UpdateTime;
			FixedNativeList<TeamData> fixedNativeList = teamDataList;
			FixedNativeList<WorldInfluence> fixedNativeList2 = teamWorldInfluenceList;
			if (fixedNativeList2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			int fixedUpdateCount = updateTime.FixedUpdateCount;
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamData = fixedNativeList.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.WorldInfluence> nativeArray = fixedNativeList2.ToJobArray();
			Compute.MasterJob = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: teamDataList.Length, dependsOn: Compute.MasterJob, jobData: new PostProcessTeamDataJob
			{
				fixedUpdateCount = fixedUpdateCount,
				teamData = teamData,
				teamWorldInfluenceList = nativeArray
			}, innerloopBatchCount: 8);
		}
	}
}
