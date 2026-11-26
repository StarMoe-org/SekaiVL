using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine.Profiling;

namespace MagicaCloth
{
	public class PhysicsManagerCompute : PhysicsManagerAccess
	{
		[global::Unity.Burst.BurstCompileAttribute]
		internal struct ForceAndVelocityJob : global::Unity.Jobs.IJobParallelFor
		{
			public float updateDeltaTime;

			public float updatePower;

			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.CurveParam> teamMassList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.CurveParam> teamGravityList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.CurveParam> teamDragList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.CurveParam> teamDepthInfluenceList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.WindInfo> teamWindInfoList;

			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> depthList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldBasePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldBaseRotList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList;

			public global::Unity.Collections.NativeArray<float> frictionList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> velocityList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerWindData.WindData> windDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList;

			public unsafe void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if ((byte)(particleFlag.flag & 1) == 0)
				{
					return;
				}
				int num = *(int*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				PhysicsManagerTeamData.TeamData teamData = *(PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData));
				uint flag = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag;
				float dynamicFriction = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->dynamicFriction;
				float scaleRatio = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleRatio;
				float x = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleDirection.x;
				float time = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->time;
				float oldTime = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->oldTime;
				float nowTime = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->nowTime;
				float startTime = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->startTime;
				int updateCount = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount;
				float blendRatio = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->blendRatio;
				float x2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->externalForce.x;
				float y = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->externalForce.y;
				float z = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->externalForce.z;
				float forceMassInfluence = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->forceMassInfluence;
				float forceWindSynchronization = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->forceWindSynchronization;
				float velocityWeight = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->velocityWeight;
				float velocityRecoverySpeed = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->velocityRecoverySpeed;
				float x3 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->gravityDirection.x;
				float y2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->gravityDirection.y;
				float z2 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->gravityDirection.z;
				PhysicsManagerTeamData.ForceMode forceMode = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->forceMode;
				float x4 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->impactForce.x;
				float y3 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->impactForce.y;
				float z3 = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->impactForce.z;
				int num2 = runCount;
				if (num != 0 && updateCount <= num2)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(frictionList);
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldPosList);
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldBasePosList);
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBasePosList);
				float num3 = *(float*)((byte*)unsafeBufferPointerWithoutChecks2 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				float num4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float num5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldRotList);
				float num6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float num7 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
				float num8 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
				float z4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float num9 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
				float num10 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
				float z5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				global::Unity.Mathematics.float3 pos = *(global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3));
				float x6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float num11 = updateDeltaTime;
				float num12 = ((time - (startTime - num11) >= 1E-06f) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits((startTime + num11 * (float)num2 - (startTime - num11)) / (time - (startTime - num11))) & 0x7FFFFFFF) <= 2139095040u && !((startTime + num11 * (float)num2 - (startTime - num11)) / (time - (startTime - num11)) > 1f)) ? ((startTime + num11 * (float)num2 - (startTime - num11)) / (time - (startTime - num11))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits((startTime + num11 * (float)num2 - (startTime - num11)) / (time - (startTime - num11))) & 0x7FFFFFFF) <= 2139095040u && !((startTime + num11 * (float)num2 - (startTime - num11)) / (time - (startTime - num11)) > 1f)) ? ((startTime + num11 * (float)num2 - (startTime - num11)) / (time - (startTime - num11))) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits((startTime + num11 * (float)num2 - (startTime - num11)) / (time - (startTime - num11))) & 0x7FFFFFFF) <= 2139095040u && !((startTime + num11 * (float)num2 - (startTime - num11)) / (time - (startTime - num11)) > 1f)) ? ((startTime + num11 * (float)num2 - (startTime - num11)) / (time - (startTime - num11))) : 1f) : 0f) : 0f);
				global::ReSekai.Decompiler.Unrecovered.At(169083420uL);
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x5 + (x6 - x5) * num12,
					y = y4 + (y5 - y4) * num12,
					z = z4 + num12 * (z5 - z4)
				};
				*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
				{
					value = 
					{
						x = global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL))))),
						y = global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL))))),
						z = global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL))))),
						w = global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083608uL)))))
					}
				};
				float w;
				float z6;
				float y6;
				float x7;
				float z7;
				float y7;
				float x8;
				if (((particleFlag.flag >> 1) & 3) << 1 != 0)
				{
					void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
					void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList);
					num4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					num5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					num6 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					num7 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
					num8 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
					num9 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
					num10 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
					if (((particleFlag.flag >> 4) & 1) << 4 == 0)
					{
						float num13 = x5 + (x6 - x5) * num12;
						float num14 = y4 + (y5 - y4) * num12;
						float num15 = z4 + num12 * (z5 - z4);
						float num16 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL)))));
						float num17 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL)))));
						float num18 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL)))));
						w = global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083656uL)))));
						z6 = num18;
						y6 = num17;
						x7 = num16;
						z7 = num15;
						y7 = num14;
						x8 = num13;
					}
					else if (num != 0)
					{
						float num19 = x5 + (x6 - x5) * num12;
						float num20 = y4 + (y5 - y4) * num12;
						float num21 = z4 + num12 * (z5 - z4);
						float num22 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL)))));
						float num23 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL)))));
						float num24 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL)))));
						w = global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083660uL)))));
						z6 = num24;
						y6 = num23;
						x7 = num22;
						z7 = num21;
						y7 = num20;
						x8 = num19;
					}
					else
					{
						if (!((float)global::System.Math.Sqrt((num6 - (z4 + num12 * (z5 - z4))) * (num6 - (z4 + num12 * (z5 - z4))) + ((num4 - (x5 + (x6 - x5) * num12)) * (num4 - (x5 + (x6 - x5) * num12)) + (num5 - (y4 + (y5 - y4) * num12)) * (num5 - (y4 + (y5 - y4) * num12)))) <= 0.2f))
						{
							float num25 = x5 + (x6 - x5) * num12 + (num4 - (x5 + (x6 - x5) * num12)) * (0.2f / (float)global::System.Math.Sqrt((num6 - (z4 + num12 * (z5 - z4))) * (num6 - (z4 + num12 * (z5 - z4))) + ((num4 - (x5 + (x6 - x5) * num12)) * (num4 - (x5 + (x6 - x5) * num12)) + (num5 - (y4 + (y5 - y4) * num12)) * (num5 - (y4 + (y5 - y4) * num12)))));
							float num26 = y4 + (y5 - y4) * num12 + (num5 - (y4 + (y5 - y4) * num12)) * (0.2f / (float)global::System.Math.Sqrt((num6 - (z4 + num12 * (z5 - z4))) * (num6 - (z4 + num12 * (z5 - z4))) + ((num4 - (x5 + (x6 - x5) * num12)) * (num4 - (x5 + (x6 - x5) * num12)) + (num5 - (y4 + (y5 - y4) * num12)) * (num5 - (y4 + (y5 - y4) * num12)))));
							num6 = z4 + num12 * (z5 - z4) + (num6 - (z4 + num12 * (z5 - z4))) * (0.2f / (float)global::System.Math.Sqrt((num6 - (z4 + num12 * (z5 - z4))) * (num6 - (z4 + num12 * (z5 - z4))) + ((num4 - (x5 + (x6 - x5) * num12)) * (num4 - (x5 + (x6 - x5) * num12)) + (num5 - (y4 + (y5 - y4) * num12)) * (num5 - (y4 + (y5 - y4) * num12)))));
							num5 = num26;
							num4 = num25;
						}
						double num27 = global::ReSekai.Decompiler.NativeImports.acos(((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num10 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num9 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num7 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num8))) & 0x7FFFFFFF) <= 2139095040u && !(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num10 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num9 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num7 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num8)) > 1f)) ? (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num10 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num9 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num7 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num8))) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num10 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num9 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num7 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num8))) & 0x7FFFFFFF) <= 2139095040u && !(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num10 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num9 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num7 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num8)) > 1f)) ? (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num10 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num9 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num7 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num8))) : 1f) < -1f)) ? ((double)(((uint)(global::System.BitConverter.SingleToInt32Bits(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num10 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num9 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num7 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num8))) & 0x7FFFFFFF) <= 2139095040u && !(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num10 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num9 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num7 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num8)) > 1f)) ? (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num10 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num9 + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num7 + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169083976uL))))) * num8))) : 1f)) : (-1.0));
						if (!(((!((float)num27 + (float)num27 > (float)3.141592653589793)) ? ((float)num27 + (float)num27) : ((float)3.141592653589793 * 2f - ((float)num27 + (float)num27))) <= 0.17453292f))
						{
							global::ReSekai.Decompiler.Unrecovered.At(169084076uL);
							float num28 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL);
							float num29 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL);
							float num30 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL);
							float num31 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL);
							float num32 = x5 + (x6 - x5) * num12;
							float num33 = y4 + (y5 - y4) * num12;
							float num34 = z4 + num12 * (z5 - z4);
							float num35 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL)))));
							float num36 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL)))));
							float num37 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL)))));
							w = global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084108uL)))));
							z6 = num37;
							y6 = num36;
							x7 = num35;
							z7 = num34;
							y7 = num33;
							x8 = num32;
							num10 = num31;
							num9 = num30;
							num8 = num29;
							num7 = num28;
						}
						else
						{
							float num38 = x5 + (x6 - x5) * num12;
							float num39 = y4 + (y5 - y4) * num12;
							float num40 = z4 + num12 * (z5 - z4);
							float num41 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL)))));
							float num42 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL)))));
							float num43 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL)))));
							w = global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169084996uL)))));
							z6 = num43;
							y6 = num42;
							x7 = num41;
							z7 = num40;
							y7 = num39;
							x8 = num38;
						}
					}
					goto IL_3fd0;
				}
				void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDragList);
				void* unsafeBufferPointerWithoutChecks10 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(depthList);
				CurveParam curveParam = *(CurveParam*)((byte*)unsafeBufferPointerWithoutChecks9 + (num & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(CurveParam));
				float t = *(float*)((byte*)unsafeBufferPointerWithoutChecks10 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				float num44 = curveParam.Evaluate(t);
				float num45 = ((CurveParam)(*(CurveParam*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamGravityList) + (num & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(CurveParam)))).Evaluate(t);
				float num46 = ((CurveParam)(*(CurveParam*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamMassList) + (num & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(CurveParam)))).Evaluate(t);
				float num47 = ((CurveParam)(*(CurveParam*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDepthInfluenceList) + (num & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(CurveParam)))).Evaluate(t);
				void* unsafeBufferPointerWithoutChecks11 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(velocityList);
				float x9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks11 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				double num48 = global::System.Math.Pow(1f - num44, updatePower);
				float num49;
				float num50;
				float num51;
				float num52;
				float num53;
				float num54;
				if (forceMode > PhysicsManagerTeamData.ForceMode.VelocityChange)
				{
					if (forceMode != PhysicsManagerTeamData.ForceMode.VelocityAddWithoutMass)
					{
						if (forceMode == PhysicsManagerTeamData.ForceMode.VelocityChangeWithoutMass)
						{
							num49 = num46 * x4 + 0f;
							num50 = y3 * num46 + 0f;
							num51 = z3 * num46 + 0f;
							goto IL_3d3e;
						}
						num52 = x9 * velocityWeight * (float)num48;
						num53 = y8 * velocityWeight * (float)num48;
						num54 = z8 * velocityWeight * (float)num48;
						num49 = 0f;
						num50 = 0f;
						num51 = 0f;
					}
					else
					{
						num52 = x9 * velocityWeight * (float)num48;
						num53 = y8 * velocityWeight * (float)num48;
						num54 = z8 * velocityWeight * (float)num48;
						num49 = num46 * x4 + 0f;
						num50 = y3 * num46 + 0f;
						num51 = z3 * num46 + 0f;
					}
				}
				else if (forceMode != PhysicsManagerTeamData.ForceMode.VelocityAdd)
				{
					if (forceMode == PhysicsManagerTeamData.ForceMode.VelocityChange)
					{
						num49 = x4 + 0f;
						num50 = y3 + 0f;
						num51 = z3 + 0f;
						goto IL_3d3e;
					}
					num52 = x9 * velocityWeight * (float)num48;
					num53 = y8 * velocityWeight * (float)num48;
					num54 = z8 * velocityWeight * (float)num48;
					num49 = 0f;
					num50 = 0f;
					num51 = 0f;
				}
				else
				{
					num52 = x9 * velocityWeight * (float)num48;
					num53 = y8 * velocityWeight * (float)num48;
					num54 = z8 * velocityWeight * (float)num48;
					num49 = x4 + 0f;
					num50 = y3 + 0f;
					num51 = z3 + 0f;
				}
				IL_3dd1:
				float num55;
				float num56;
				float num57;
				if (((flag >> 20) & 1) << 4 == 0)
				{
					num55 = num49 + x2;
					num56 = num50 + y;
					num57 = num51 + z;
				}
				else
				{
					global::Unity.Mathematics.float3 float5 = Wind(num, in teamData, in pos);
					float num58 = num49 + x2 + num46 * float5.x;
					float num59 = num50 + y + num46 * float5.y;
					num57 = num51 + z + num46 * float5.z;
					num56 = num59;
					num55 = num58;
				}
				float num60 = updateDeltaTime;
				x8 = num4 + (num52 + (x3 * (num45 * num46) + 0f + num55 * num47) * scaleRatio / num46 * num60) * num60;
				y7 = num5 + (num53 + (y2 * (num45 * num46) + 0f + num56 * num47) * scaleRatio / num46 * num60) * num60;
				z7 = num6 + num60 * (num54 + num60 * ((z2 * (num45 * num46) + 0f + num47 * num57) * scaleRatio / num46));
				x7 = num7;
				y6 = num8;
				z6 = num9;
				w = num10;
				IL_3fd0:
				*(float*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(frictionList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = num3 * 0.6f;
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num4,
					y = num5,
					z = num6
				};
				*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
				{
					value = 
					{
						x = num7,
						y = num8,
						z = num9,
						w = num10
					}
				};
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x8,
					y = y7,
					z = z7
				};
				*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
				{
					value = 
					{
						x = x7,
						y = y6,
						z = z6,
						w = w
					}
				};
				return;
				IL_3d3e:
				num52 = 0f;
				num53 = 0f;
				num54 = 0f;
				goto IL_3dd1;
			}

			private unsafe global::Unity.Mathematics.float3 Wind(int teamId, in PhysicsManagerTeamData.TeamData teamData, in global::Unity.Mathematics.float3 pos)
			{
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamWindInfoList);
				global::Unity.Mathematics.int4 windDataIndexList = ((PhysicsManagerTeamData.WindInfo*)((byte*)unsafeBufferPointerWithoutChecks + teamId * (uint)sizeof(PhysicsManagerTeamData.WindInfo)))->windDataIndexList;
				global::Unity.Mathematics.float3x4 float3x5 = ((PhysicsManagerTeamData.WindInfo*)((byte*)unsafeBufferPointerWithoutChecks + teamId * (uint)sizeof(PhysicsManagerTeamData.WindInfo)))->windDirectionList;
				global::Unity.Mathematics.float4 windMainList = ((PhysicsManagerTeamData.WindInfo*)((byte*)unsafeBufferPointerWithoutChecks + teamId * (uint)sizeof(PhysicsManagerTeamData.WindInfo)))->windMainList;
				float forceWindSynchronization = teamData.forceWindSynchronization;
				float x = pos.x;
				float z = pos.z;
				int num = 0;
				float num2 = 0f;
				float num3 = 0f;
				float num4 = 0f;
				while (true)
				{
					int num5 = windDataIndexList[num];
					if ((uint)num5 >> 31 << 31 == 0)
					{
						void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(windDataList);
						float time = teamData.time;
						float turbulence = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(uint)num5 * (long)(uint)sizeof(PhysicsManagerWindData.WindData)))->turbulence;
						float frequency = ((PhysicsManagerWindData.WindData*)((byte*)unsafeBufferPointerWithoutChecks2 + (long)(uint)num5 * (long)(uint)sizeof(PhysicsManagerWindData.WindData)))->frequency;
						global::Unity.Mathematics.float3x4 float3x6 = float3x5;
						global::Unity.Mathematics.float3 float5 = PhysicsManagerWindData.CalcWindForce(mainDir: float3x6[num], main: windMainList[num], randomScale: teamData.forceWindRandomScale, time: time, noiseBasePos: new global::Unity.Mathematics.float2
						{
							x = x * (forceWindSynchronization * -2.9f + 3f),
							y = z * (forceWindSynchronization * -2.9f + 3f)
						}, turbulence: turbulence, frequency: frequency);
						float num6 = num2 + float5.x;
						float num7 = num3 + float5.y;
						float num8 = num4 + float5.z;
						float3x5 = float3x6;
						num4 = num8;
						num3 = num7;
						num2 = num6;
					}
					if (num + 1 == 4)
					{
						break;
					}
					num++;
				}
				float forceWindInfluence = teamData.forceWindInfluence;
				return new global::Unity.Mathematics.float3
				{
					x = num2 * forceWindInfluence,
					y = num3 * forceWindInfluence,
					z = num4 * forceWindInfluence
				};
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct FixPositionJob : global::Unity.Jobs.IJobParallelFor
		{
			public float updatePower;

			public float updateDeltaTime;

			public int runCount;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.CurveParam> teamMaxVelocityList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> depthList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<float> frictionList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> velocityList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldPosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldRotList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> localPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> collisionNormalList;

			public global::Unity.Collections.NativeArray<float> staticFrictionList;

			public unsafe void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if ((byte)(particleFlag.flag & 1) == 0 || ((particleFlag.flag >> 1) & 3) << 1 != 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				int num = runCount;
				int num2 = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				if (((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num2 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount <= num)
				{
					return;
				}
				float dynamicFriction = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num2 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->dynamicFriction;
				float staticFriction = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num2 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->staticFriction;
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList);
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList);
				float scaleRatio = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num2 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleRatio;
				float velocityWeight = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num2 * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->velocityWeight;
				float num3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float num4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float num5 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
				float y = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
				float z = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
				float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
				void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(frictionList);
				void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
				void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldPosList);
				void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(collisionNormalList);
				float num6 = *(float*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				void* unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(staticFrictionList);
				float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float num7 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float num8 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float num9 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float num10 = *(float*)((byte*)unsafeBufferPointerWithoutChecks9 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float));
				float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float num25;
				if (num6 > 0f && z3 * z3 + (x2 * x2 + y2 * y2) > 1E-06f)
				{
					float num11 = updateDeltaTime;
					float num12;
					if ((float)global::System.Math.Sqrt((num5 - z2 - z3 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) * (num5 - z2 - z3 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) + ((num3 - x3 - x2 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) * (num3 - x3 - x2 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) + (num4 - y3 - y2 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) * (num4 - y3 - y2 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))))) / num11 < staticFriction * scaleRatio)
					{
						num12 = num10 + updatePower * 0.02f;
					}
					else
					{
						float num13 = updatePower;
						float num14 = ((float)global::System.Math.Sqrt((num5 - z2 - z3 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) * (num5 - z2 - z3 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) + ((num3 - x3 - x2 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) * (num3 - x3 - x2 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) + (num4 - y3 - y2 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) * (num4 - y3 - y2 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))))) / num11 - staticFriction * scaleRatio) / 0.2f;
						float num15 = 0.05f;
						float num16 = num14;
						uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
						uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
						num12 = num10 - ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 & num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : ((!(num16 > num15)) ? num15 : num16)))))) * num13;
					}
					unsafeBufferPointerWithoutChecks9 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(staticFrictionList);
					float num19 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) : 0f);
					float num20 = num5 - (num5 - z2 - z3 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) : 0f);
					float num21 = num9 - (num5 - z2 - z3 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) : 0f);
					float num22 = num3 - (num3 - x3 - x2 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) : 0f);
					float num23 = num7 - (num3 - x3 - x2 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) : 0f);
					float num24 = num4 - (num4 - y3 - y2 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) : 0f);
					num8 -= (num4 - y3 - y2 * ((num5 - z2) * z3 + ((num3 - x3) * x2 + (num4 - y3) * y2))) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num12) & 0x7FFFFFFF) <= 2139095040u && !(num12 > 1f)) ? num12 : 1f) : 0f);
					num4 = num24;
					num7 = num23;
					num3 = num22;
					num9 = num21;
					num5 = num20;
					num25 = num19;
				}
				else
				{
					float num26 = updatePower;
					num25 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(num10 + num26 * -0.05f) & 0x7FFFFFFF) <= 2139095040u && !(num10 + num26 * -0.05f > 1f)) ? (num10 + num26 * -0.05f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(num10 + num26 * -0.05f) & 0x7FFFFFFF) <= 2139095040u && !(num10 + num26 * -0.05f > 1f)) ? (num10 + num26 * -0.05f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(num10 + num26 * -0.05f) & 0x7FFFFFFF) <= 2139095040u && !(num10 + num26 * -0.05f > 1f)) ? (num10 + num26 * -0.05f) : 1f) : 0f);
				}
				*(float*)((byte*)unsafeBufferPointerWithoutChecks9 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)) = num25;
				float num27 = updateDeltaTime;
				float num28;
				float num29;
				float num30;
				if (num6 > 1E-06f && z3 * z3 + (x2 * x2 + y2 * y2) > 1E-06f)
				{
					if (!(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight)) >= 1E-06f))
					{
						num28 = velocityWeight * ((num5 - num9) / num27);
						num29 = (num3 - num7) / num27 * velocityWeight;
						num30 = (num4 - num8) / num27 * velocityWeight;
					}
					else
					{
						float num31 = velocityWeight * ((num5 - num9) / num27) - velocityWeight * ((num5 - num9) / num27) * ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(dynamicFriction * num6 * 1.5f) & 0x7FFFFFFF) <= 2139095040u && !(dynamicFriction * num6 * 1.5f > 1f)) ? (dynamicFriction * num6 * 1.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(dynamicFriction * num6 * 1.5f) & 0x7FFFFFFF) <= 2139095040u && !(dynamicFriction * num6 * 1.5f > 1f)) ? (dynamicFriction * num6 * 1.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(dynamicFriction * num6 * 1.5f) & 0x7FFFFFFF) <= 2139095040u && !(dynamicFriction * num6 * 1.5f > 1f)) ? (dynamicFriction * num6 * 1.5f) : 1f) : 0f) * (1f - ((z3 * (velocityWeight * ((num5 - num9) / num27) * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))) + (x2 * ((num3 - num7) / num27 * velocityWeight * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))) + y2 * ((num4 - num8) / num27 * velocityWeight * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))))) * 0.5f + 0.5f) * ((z3 * (velocityWeight * ((num5 - num9) / num27) * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))) + (x2 * ((num3 - num7) / num27 * velocityWeight * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))) + y2 * ((num4 - num8) / num27 * velocityWeight * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))))) * 0.5f + 0.5f)));
						float num32 = (num3 - num7) / num27 * velocityWeight - (num3 - num7) / num27 * velocityWeight * ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(dynamicFriction * num6 * 1.5f) & 0x7FFFFFFF) <= 2139095040u && !(dynamicFriction * num6 * 1.5f > 1f)) ? (dynamicFriction * num6 * 1.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(dynamicFriction * num6 * 1.5f) & 0x7FFFFFFF) <= 2139095040u && !(dynamicFriction * num6 * 1.5f > 1f)) ? (dynamicFriction * num6 * 1.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(dynamicFriction * num6 * 1.5f) & 0x7FFFFFFF) <= 2139095040u && !(dynamicFriction * num6 * 1.5f > 1f)) ? (dynamicFriction * num6 * 1.5f) : 1f) : 0f) * (1f - ((z3 * (velocityWeight * ((num5 - num9) / num27) * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))) + (x2 * ((num3 - num7) / num27 * velocityWeight * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))) + y2 * ((num4 - num8) / num27 * velocityWeight * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))))) * 0.5f + 0.5f) * ((z3 * (velocityWeight * ((num5 - num9) / num27) * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))) + (x2 * ((num3 - num7) / num27 * velocityWeight * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))) + y2 * ((num4 - num8) / num27 * velocityWeight * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))))) * 0.5f + 0.5f)));
						num30 = (num4 - num8) / num27 * velocityWeight - (num4 - num8) / num27 * velocityWeight * ((((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(dynamicFriction * num6 * 1.5f) & 0x7FFFFFFF) <= 2139095040u && !(dynamicFriction * num6 * 1.5f > 1f)) ? (dynamicFriction * num6 * 1.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(dynamicFriction * num6 * 1.5f) & 0x7FFFFFFF) <= 2139095040u && !(dynamicFriction * num6 * 1.5f > 1f)) ? (dynamicFriction * num6 * 1.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(dynamicFriction * num6 * 1.5f) & 0x7FFFFFFF) <= 2139095040u && !(dynamicFriction * num6 * 1.5f > 1f)) ? (dynamicFriction * num6 * 1.5f) : 1f) : 0f) * (1f - ((z3 * (velocityWeight * ((num5 - num9) / num27) * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))) + (x2 * ((num3 - num7) / num27 * velocityWeight * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))) + y2 * ((num4 - num8) / num27 * velocityWeight * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))))) * 0.5f + 0.5f) * ((z3 * (velocityWeight * ((num5 - num9) / num27) * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))) + (x2 * ((num3 - num7) / num27 * velocityWeight * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))) + y2 * ((num4 - num8) / num27 * velocityWeight * (1f / (float)global::System.Math.Sqrt(velocityWeight * ((num5 - num9) / num27) * (velocityWeight * ((num5 - num9) / num27)) + ((num3 - num7) / num27 * velocityWeight * ((num3 - num7) / num27 * velocityWeight) + (num4 - num8) / num27 * velocityWeight * ((num4 - num8) / num27 * velocityWeight))))))) * 0.5f + 0.5f)));
						num29 = num32;
						num28 = num31;
					}
				}
				else
				{
					num28 = velocityWeight * ((num5 - num9) / num27);
					num29 = (num3 - num7) / num27 * velocityWeight;
					num30 = (num4 - num8) / num27 * velocityWeight;
				}
				void* unsafeBufferPointerWithoutChecks10 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamMaxVelocityList);
				void* unsafeBufferPointerWithoutChecks11 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(depthList);
				float num33 = ((CurveParam)(*(CurveParam*)((byte*)unsafeBufferPointerWithoutChecks10 + (num2 & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(CurveParam)))).Evaluate(*(float*)((byte*)unsafeBufferPointerWithoutChecks11 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(float)));
				if ((float)global::System.Math.Sqrt(num28 * num28 + (num29 * num29 + num30 * num30)) > 1E-06f && (float)global::System.Math.Sqrt(num28 * num28 + (num29 * num29 + num30 * num30)) > scaleRatio * num33)
				{
					float num34 = num29 * (scaleRatio * num33 / (float)global::System.Math.Sqrt(num28 * num28 + (num29 * num29 + num30 * num30)));
					float num35 = num30 * (scaleRatio * num33 / (float)global::System.Math.Sqrt(num28 * num28 + (num29 * num29 + num30 * num30)));
					num28 *= scaleRatio * num33 / (float)global::System.Math.Sqrt(num28 * num28 + (num29 * num29 + num30 * num30));
					num30 = num35;
					num29 = num34;
				}
				float num36 = updateDeltaTime;
				float x4;
				float y4;
				float z4;
				if (!((float)global::System.Math.Sqrt((num5 - z2) / num36 * ((num5 - z2) / num36) + ((num3 - x3) / num36 * ((num3 - x3) / num36) + (num4 - y3) / num36 * ((num4 - y3) / num36))) > 1E-06f))
				{
					x4 = (num3 - x3) / num36;
					y4 = (num4 - y3) / num36;
					z4 = (num5 - z2) / num36;
				}
				else if (!((float)global::System.Math.Sqrt((num5 - z2) / num36 * ((num5 - z2) / num36) + ((num3 - x3) / num36 * ((num3 - x3) / num36) + (num4 - y3) / num36 * ((num4 - y3) / num36))) > scaleRatio * num33))
				{
					x4 = (num3 - x3) / num36;
					y4 = (num4 - y3) / num36;
					z4 = (num5 - z2) / num36;
				}
				else
				{
					float num37 = (num3 - x3) / num36 * (scaleRatio * num33 / (float)global::System.Math.Sqrt((num5 - z2) / num36 * ((num5 - z2) / num36) + ((num3 - x3) / num36 * ((num3 - x3) / num36) + (num4 - y3) / num36 * ((num4 - y3) / num36))));
					float num38 = (num4 - y3) / num36 * (scaleRatio * num33 / (float)global::System.Math.Sqrt((num5 - z2) / num36 * ((num5 - z2) / num36) + ((num3 - x3) / num36 * ((num3 - x3) / num36) + (num4 - y3) / num36 * ((num4 - y3) / num36))));
					z4 = (num5 - z2) / num36 * (scaleRatio * num33 / (float)global::System.Math.Sqrt((num5 - z2) / num36 * ((num5 - z2) / num36) + ((num3 - x3) / num36 * ((num3 - x3) / num36) + (num4 - y3) / num36 * ((num4 - y3) / num36))));
					y4 = num38;
					x4 = num37;
				}
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(localPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = x4,
					y = y4,
					z = z4
				};
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(velocityList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num29,
					y = num30,
					z = num28
				};
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num3,
					y = num4,
					z = num5
				};
				*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
				{
					value = 
					{
						x = x * (1f / (float)global::System.Math.Sqrt(w * w + (z * z + (x * x + y * y)))),
						y = y * (1f / (float)global::System.Math.Sqrt(w * w + (z * z + (x * x + y * y)))),
						z = z * (1f / (float)global::System.Math.Sqrt(w * w + (z * z + (x * x + y * y)))),
						w = w * (1f / (float)global::System.Math.Sqrt(w * w + (z * z + (x * x + y * y))))
					}
				};
			}
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct PostUpdatePhysicsJob : global::Unity.Jobs.IJobParallelFor
		{
			public float updateDeltaTime;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldBasePosList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldBaseRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> velocityList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> localPosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldPosList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldRotList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList;

			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldSlowPosList;

			public unsafe void Execute(int index)
			{
				PhysicsManagerParticleData.ParticleFlag particleFlag = *(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag));
				if ((byte)(particleFlag.flag & 1) == 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBasePosList);
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBaseRotList);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
				float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
				float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks3 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
				float x2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
				float y2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
				int updateCount = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->updateCount;
				float blendRatio = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->blendRatio;
				float z2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
				float w = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
				float num2;
				float num3;
				float num4;
				if (((particleFlag.flag >> 1) & 3) << 1 != 0)
				{
					if (updateCount < 1)
					{
						num2 = x;
						num3 = y;
						num4 = z;
					}
					else
					{
						global::Unity.Mathematics.float3 float5 = *(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3));
						*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldPosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float5;
						global::Unity.Mathematics.quaternion quaternion2 = *(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nextRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion));
						*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion2;
						num2 = x;
						num3 = y;
						num4 = z;
					}
				}
				else
				{
					void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldSlowPosList);
					float addTime = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->addTime;
					num2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					num3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					num4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + index * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					if (addTime > 1E-06f)
					{
						float nowTime = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->nowTime;
						float num5 = updateDeltaTime;
						float time = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->time;
						if (time + (num5 - nowTime) - (time - addTime) > 1E-06f)
						{
							void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(localPosList);
							void* unsafeBufferPointerWithoutChecks7 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldPosList);
							float z3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
							float x3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
							float y3 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
							float z4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
							float x4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
							float y4 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks7 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
							num2 += (x4 + x3 * num5 - num2) * (addTime / (time + (num5 - nowTime) - (time - addTime)));
							num3 += (y4 + y3 * num5 - num3) * (addTime / (time + (num5 - nowTime) - (time - addTime)));
							num4 += addTime / (time + (num5 - nowTime) - (time - addTime)) * (z4 + num5 * z3 - num4);
						}
					}
					void* unsafeBufferPointerWithoutChecks8 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldRotList);
					float x5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
					float y5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
					float z5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
					float w2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks8 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldSlowPosList) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
					{
						x = num2,
						y = num3,
						z = num4
					};
					float num6 = x5 * (1f / (float)global::System.Math.Sqrt(w2 * w2 + (z5 * z5 + (x5 * x5 + y5 * y5))));
					float num7 = y5 * (1f / (float)global::System.Math.Sqrt(w2 * w2 + (z5 * z5 + (x5 * x5 + y5 * y5))));
					float num8 = z5 * (1f / (float)global::System.Math.Sqrt(w2 * w2 + (z5 * z5 + (x5 * x5 + y5 * y5))));
					w = w2 * (1f / (float)global::System.Math.Sqrt(w2 * w2 + (z5 * z5 + (x5 * x5 + y5 * y5))));
					z2 = num8;
					y2 = num7;
					x2 = num6;
				}
				if (blendRatio < 0.99f)
				{
					global::ReSekai.Decompiler.Unrecovered.At(169087772uL);
					float num9 = x + (num2 - x) * blendRatio;
					float num10 = y + (num3 - y) * blendRatio;
					float num11 = z + blendRatio * (num4 - z);
					float num12 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL)))));
					float num13 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL)))));
					float num14 = global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL)))));
					w = global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * (1f / (float)global::System.Math.Sqrt(global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) + (global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) + global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL) * global::ReSekai.Decompiler.Unrecovered.Value<float>(169087932uL)))));
					z2 = num14;
					y2 = num13;
					x2 = num12;
					num4 = num11;
					num3 = num10;
					num2 = num9;
				}
				*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList) + index * (uint)sizeof(global::Unity.Mathematics.float3)) = new global::Unity.Mathematics.float3
				{
					x = num2,
					y = num3,
					z = num4
				};
				*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
				{
					value = 
					{
						x = x2,
						y = y2,
						z = z2,
						w = w
					}
				};
				if (updateCount >= 1)
				{
					global::Unity.Mathematics.float3 float6 = *(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(basePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3));
					*(global::Unity.Mathematics.float3*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldBasePosList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)) = float6;
					global::Unity.Mathematics.quaternion quaternion3 = *(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(baseRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion));
					*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(oldBaseRotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = quaternion3;
				}
			}
		}

		private int solverIteration = 1;

		private global::System.Collections.Generic.List<global::MagicaCloth.PhysicsManagerConstraint> constraints = new global::System.Collections.Generic.List<global::MagicaCloth.PhysicsManagerConstraint>();

		private global::System.Collections.Generic.List<global::MagicaCloth.PhysicsManagerWorker> workers = new global::System.Collections.Generic.List<global::MagicaCloth.PhysicsManagerWorker>();

		private global::Unity.Jobs.JobHandle jobHandle;

		private bool runMasterJob;

		private int swapIndex;

		public ClampPositionConstraint ClampPosition { get; private set; }

		public ClampDistanceConstraint ClampDistance { get; private set; }

		public ClampRotationConstraint ClampRotation { get; private set; }

		public SpringConstraint Spring { get; private set; }

		public RestoreDistanceConstraint RestoreDistance { get; private set; }

		public RestoreRotationConstraint RestoreRotation { get; private set; }

		public TriangleBendConstraint TriangleBend { get; private set; }

		public ColliderCollisionConstraint Collision { get; private set; }

		public PenetrationConstraint Penetration { get; private set; }

		public ColliderExtrusionConstraint ColliderExtrusion { get; private set; }

		public TwistConstraint Twist { get; private set; }

		public CompositeRotationConstraint CompositeRotation { get; private set; }

		public RenderMeshWorker RenderMeshWorker { get; private set; }

		public VirtualMeshWorker VirtualMeshWorker { get; private set; }

		public MeshParticleWorker MeshParticleWorker { get; private set; }

		public SpringMeshWorker SpringMeshWorker { get; private set; }

		public AdjustRotationWorker AdjustRotationWorker { get; private set; }

		public LineWorker LineWorker { get; private set; }

		public TriangleWorker TriangleWorker { get; private set; }

		public BaseSkinningWorker BaseSkinningWorker { get; private set; }

		public global::UnityEngine.Profiling.CustomSampler SamplerCalcMesh { get; set; }

		public global::UnityEngine.Profiling.CustomSampler SamplerWriteMesh { get; set; }

		public global::Unity.Jobs.JobHandle MasterJob
		{
			get
			{
				return jobHandle;
			}
			set
			{
				jobHandle = value;
			}
		}

		public int SwapIndex => swapIndex;

		public override void Create()
		{
			ColliderExtrusionConstraint item = (ColliderExtrusion = new ColliderExtrusionConstraint());
			constraints.Add(item);
			PenetrationConstraint item2 = (Penetration = new PenetrationConstraint());
			constraints.Add(item2);
			ColliderCollisionConstraint item3 = (Collision = new ColliderCollisionConstraint());
			constraints.Add(item3);
			ClampDistanceConstraint item4 = (ClampDistance = new ClampDistanceConstraint());
			constraints.Add(item4);
			SpringConstraint item5 = (Spring = new SpringConstraint());
			constraints.Add(item5);
			TwistConstraint item6 = (Twist = new TwistConstraint());
			constraints.Add(item6);
			RestoreDistanceConstraint item7 = (RestoreDistance = new RestoreDistanceConstraint());
			constraints.Add(item7);
			RestoreRotationConstraint item8 = (RestoreRotation = new RestoreRotationConstraint());
			constraints.Add(item8);
			CompositeRotationConstraint item9 = (CompositeRotation = new CompositeRotationConstraint());
			constraints.Add(item9);
			TriangleBendConstraint item10 = (TriangleBend = new TriangleBendConstraint());
			constraints.Add(item10);
			ClampPositionConstraint item11 = (ClampPosition = new ClampPositionConstraint());
			constraints.Add(item11);
			ClampRotationConstraint item12 = (ClampRotation = new ClampRotationConstraint());
			constraints.Add(item12);
			foreach (PhysicsManagerConstraint constraint in constraints)
			{
				constraint.Manager = manager;
				constraint.Create();
			}
			RenderMeshWorker item13 = (RenderMeshWorker = new RenderMeshWorker());
			workers.Add(item13);
			VirtualMeshWorker item14 = (VirtualMeshWorker = new VirtualMeshWorker());
			workers.Add(item14);
			MeshParticleWorker item15 = (MeshParticleWorker = new MeshParticleWorker());
			workers.Add(item15);
			SpringMeshWorker item16 = (SpringMeshWorker = new SpringMeshWorker());
			workers.Add(item16);
			AdjustRotationWorker item17 = (AdjustRotationWorker = new AdjustRotationWorker());
			workers.Add(item17);
			LineWorker item18 = (LineWorker = new LineWorker());
			workers.Add(item18);
			TriangleWorker item19 = (TriangleWorker = new TriangleWorker());
			workers.Add(item19);
			BaseSkinningWorker item20 = (BaseSkinningWorker = new BaseSkinningWorker());
			workers.Add(item20);
			foreach (PhysicsManagerWorker worker in workers)
			{
				worker.Init(manager);
			}
			SamplerCalcMesh = global::UnityEngine.Profiling.CustomSampler.Create("CalcMesh");
			SamplerWriteMesh = global::UnityEngine.Profiling.CustomSampler.Create("WriteMesh");
		}

		public override void Dispose()
		{
			global::System.Collections.Generic.List<global::MagicaCloth.PhysicsManagerConstraint> list = constraints;
			if (list != null)
			{
				foreach (PhysicsManagerConstraint item in list)
				{
					item.Release();
				}
			}
			global::System.Collections.Generic.List<global::MagicaCloth.PhysicsManagerWorker> list2 = workers;
			if (list2 == null)
			{
				return;
			}
			foreach (PhysicsManagerWorker item2 in list2)
			{
				item2.Release();
			}
		}

		public void RemoveTeam(int teamId)
		{
			if (!CreateSingleton<MagicaPhysicsManager>.Instance.Team.IsValidData(teamId))
			{
				return;
			}
			global::System.Collections.Generic.List<global::MagicaCloth.PhysicsManagerConstraint> list = constraints;
			if (list != null)
			{
				foreach (PhysicsManagerConstraint item in list)
				{
					item.RemoveTeam(teamId);
				}
			}
			global::System.Collections.Generic.List<global::MagicaCloth.PhysicsManagerWorker> list2 = workers;
			if (list2 == null)
			{
				return;
			}
			foreach (PhysicsManagerWorker item2 in list2)
			{
				item2.RemoveGroup(teamId);
			}
		}

		internal void UpdateRestoreBone(PhysicsTeam.TeamUpdateMode updateMode)
		{
			if (manager.Team.ActiveTeamCount >= 1)
			{
				manager.Bone.ResetBoneFromTransform(updateMode == PhysicsTeam.TeamUpdateMode.UnityPhysics);
			}
		}

		internal void UpdateReadBone()
		{
			if (manager.Team.ActiveTeamCount >= 1)
			{
				manager.Bone.ReadBoneFromTransform();
			}
		}

		internal void UpdateTeamAlways()
		{
			manager.Team.PreUpdateTeamAlways();
		}

		internal void UpdateStartSimulation(UpdateTimeManager update)
		{
			if (!CreateSingleton<MagicaPhysicsManager>.Instance.IsActive)
			{
				return;
			}
			float deltaTime = update.DeltaTime;
			float physicsDeltaTime = update.PhysicsDeltaTime;
			float updatePower = update.UpdatePower;
			float updateIntervalTime = update.UpdateIntervalTime;
			if (manager.Team.ActiveTeamCount < 1)
			{
				return;
			}
			int num = manager.Team.CalcMaxUpdateCount(0, deltaTime, physicsDeltaTime, updateIntervalTime);
			manager.Team.PreUpdateTeamData(deltaTime, physicsDeltaTime, updateIntervalTime, 0, num);
			WarmupWorker();
			manager.Particle.UpdateBoneToParticle();
			global::Unity.Jobs.JobHandle jobHandle = VirtualMeshWorker.PreUpdate(this.jobHandle);
			MeshParticleWorker meshParticleWorker = MeshParticleWorker;
			this.jobHandle = jobHandle;
			global::Unity.Jobs.JobHandle jobHandle2 = meshParticleWorker.PreUpdate(jobHandle);
			BaseSkinningWorker baseSkinningWorker = BaseSkinningWorker;
			this.jobHandle = jobHandle2;
			global::Unity.Jobs.JobHandle jobHandle3 = baseSkinningWorker.PreUpdate(jobHandle2);
			MagicaPhysicsManager magicaPhysicsManager = manager;
			this.jobHandle = jobHandle3;
			magicaPhysicsManager.Particle.UpdateResetParticle();
			if (num >= 1)
			{
				int num2 = 0;
				while (true)
				{
					UpdatePhysics(0, num2, updatePower, updateIntervalTime);
					if (num == num2 + 1)
					{
						break;
					}
					num2++;
				}
			}
			PostUpdatePhysics(updateIntervalTime);
			global::Unity.Jobs.JobHandle jobHandle4 = TriangleWorker.PostUpdate(this.jobHandle);
			LineWorker lineWorker = LineWorker;
			this.jobHandle = jobHandle4;
			global::Unity.Jobs.JobHandle jobHandle5 = lineWorker.PostUpdate(jobHandle4);
			AdjustRotationWorker adjustRotationWorker = AdjustRotationWorker;
			this.jobHandle = jobHandle5;
			global::Unity.Jobs.JobHandle jobHandle6 = adjustRotationWorker.PostUpdate(jobHandle5);
			MagicaPhysicsManager magicaPhysicsManager2 = manager;
			this.jobHandle = jobHandle6;
			bool flag = magicaPhysicsManager2.Particle.UpdateParticleToBone();
			global::Unity.Jobs.JobHandle jobHandle7 = SpringMeshWorker.PostUpdate(this.jobHandle);
			MeshParticleWorker meshParticleWorker2 = MeshParticleWorker;
			this.jobHandle = jobHandle7;
			global::Unity.Jobs.JobHandle jobHandle8 = meshParticleWorker2.PostUpdate(jobHandle7);
			VirtualMeshWorker virtualMeshWorker = VirtualMeshWorker;
			this.jobHandle = jobHandle8;
			global::Unity.Jobs.JobHandle jobHandle9 = virtualMeshWorker.PostUpdate(jobHandle8);
			RenderMeshWorker renderMeshWorker = RenderMeshWorker;
			this.jobHandle = jobHandle9;
			global::Unity.Jobs.JobHandle jobHandle10 = renderMeshWorker.PostUpdate(jobHandle9);
			MagicaPhysicsManager magicaPhysicsManager3 = manager;
			this.jobHandle = jobHandle10;
			magicaPhysicsManager3.Bone.ConvertWorldToLocal();
			manager.Team.PostUpdateTeamData();
		}

		internal void UpdateCompleteSimulation()
		{
			jobHandle.Complete();
			jobHandle = default;
			runMasterJob = true;
		}

		internal void UpdateWriteBone()
		{
			manager.Bone.WriteBoneToTransform(manager.IsDelay ? 1 : 0);
		}

		internal void MeshCalculation()
		{
			manager.Mesh.ClearWritingList();
			if (manager.Mesh.VirtualMeshCount >= 1 && runMasterJob)
			{
				manager.Mesh.MeshCalculation(manager.IsDelay ? 1 : 0);
			}
		}

		internal void NormalWritingMesh()
		{
			if (manager.Mesh.VirtualMeshCount >= 1 && runMasterJob)
			{
				manager.Mesh.NormalWriting(manager.IsDelay ? 1 : 0);
			}
		}

		internal void UpdateReadWriteBone()
		{
			if (manager.Team.ActiveTeamCount >= 1)
			{
				manager.Bone.ReadBoneFromTransform();
				if (runMasterJob)
				{
					manager.Bone.WriteBoneToTransform(manager.IsDelay ? 1 : 0);
				}
			}
		}

		internal void UpdateSyncBuffer()
		{
			manager.Bone.writeBoneIndexList.SyncBuffer();
			manager.Bone.writeBonePosList.SyncBuffer();
			manager.Bone.writeBoneRotList.SyncBuffer();
			manager.Bone.boneFlagList.SyncBuffer();
			jobHandle = default;
			manager.Bone.CopyBoneBuffer();
			jobHandle.Complete();
			jobHandle = default;
		}

		internal void UpdateSwapBuffer()
		{
			manager.Mesh.renderPosList.SwapBuffer();
			manager.Mesh.renderNormalList.SwapBuffer();
			manager.Mesh.renderTangentList.SwapBuffer();
			manager.Mesh.renderBoneWeightList.SwapBuffer();
			int num = swapIndex;
			MagicaPhysicsManager magicaPhysicsManager = manager;
			swapIndex = num ^ 1;
			magicaPhysicsManager.Mesh.SetDelayedCalculatedFlag();
		}

		public void InitJob()
		{
			jobHandle = default;
		}

		public void ScheduleJob()
		{
			global::Unity.Jobs.JobHandle.ScheduleBatchedJobs();
		}

		public void CompleteJob()
		{
			jobHandle.Complete();
			jobHandle = default;
		}

		private void UpdatePhysics(int updateCount, int runCount, float updatePower, float updateDeltaTime)
		{
			if (manager.Particle.Count == 0)
			{
				return;
			}
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager.Team.teamDataList;
			MagicaPhysicsManager magicaPhysicsManager = manager;
			if (magicaPhysicsManager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
			FixedNativeList<CurveParam> teamMassList = magicaPhysicsManager.Team.teamMassList;
			MagicaPhysicsManager magicaPhysicsManager2 = manager;
			if (magicaPhysicsManager2 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.CurveParam> teamMassList2 = teamMassList.ToJobArray();
			FixedNativeList<CurveParam> teamGravityList = magicaPhysicsManager2.Team.teamGravityList;
			MagicaPhysicsManager magicaPhysicsManager3 = manager;
			if (magicaPhysicsManager3 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.CurveParam> teamGravityList2 = teamGravityList.ToJobArray();
			FixedNativeList<CurveParam> teamDragList = magicaPhysicsManager3.Team.teamDragList;
			MagicaPhysicsManager magicaPhysicsManager4 = manager;
			if (magicaPhysicsManager4 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.CurveParam> teamDragList2 = teamDragList.ToJobArray();
			FixedNativeList<CurveParam> teamDepthInfluenceList = magicaPhysicsManager4.Team.teamDepthInfluenceList;
			MagicaPhysicsManager magicaPhysicsManager5 = manager;
			if (magicaPhysicsManager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.CurveParam> teamDepthInfluenceList2 = teamDepthInfluenceList.ToJobArray();
			FixedNativeList<PhysicsManagerTeamData.WindInfo> teamWindInfoList = magicaPhysicsManager5.Team.teamWindInfoList;
			MagicaPhysicsManager magicaPhysicsManager6 = manager;
			if (magicaPhysicsManager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.WindInfo> teamWindInfoList2 = teamWindInfoList.ToJobArray();
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = magicaPhysicsManager6.Particle.flagList;
			MagicaPhysicsManager magicaPhysicsManager7 = manager;
			if (magicaPhysicsManager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
			FixedChunkNativeArray<int> teamIdList = magicaPhysicsManager7.Particle.teamIdList;
			MagicaPhysicsManager magicaPhysicsManager8 = manager;
			if (magicaPhysicsManager8 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> teamIdList2 = teamIdList.ToJobArray();
			FixedChunkNativeArray<float> depthList = magicaPhysicsManager8.Particle.depthList;
			MagicaPhysicsManager magicaPhysicsManager9 = manager;
			if (magicaPhysicsManager9 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> depthList2 = depthList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> snapBasePosList = magicaPhysicsManager9.Particle.snapBasePosList;
			MagicaPhysicsManager magicaPhysicsManager10 = manager;
			if (magicaPhysicsManager10 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList2 = snapBasePosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList = magicaPhysicsManager10.Particle.snapBaseRotList;
			MagicaPhysicsManager magicaPhysicsManager11 = manager;
			if (magicaPhysicsManager11 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList2 = snapBaseRotList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> basePosList = magicaPhysicsManager11.Particle.basePosList;
			MagicaPhysicsManager magicaPhysicsManager12 = manager;
			if (magicaPhysicsManager12 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList2 = basePosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> baseRotList = magicaPhysicsManager12.Particle.baseRotList;
			MagicaPhysicsManager magicaPhysicsManager13 = manager;
			if (magicaPhysicsManager13 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList2 = baseRotList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> oldBasePosList = magicaPhysicsManager13.Particle.oldBasePosList;
			MagicaPhysicsManager magicaPhysicsManager14 = manager;
			if (magicaPhysicsManager14 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldBasePosList2 = oldBasePosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> oldBaseRotList = magicaPhysicsManager14.Particle.oldBaseRotList;
			MagicaPhysicsManager magicaPhysicsManager15 = manager;
			if (magicaPhysicsManager15 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldBaseRotList2 = oldBaseRotList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = magicaPhysicsManager15.Particle.InNextPosList;
			MagicaPhysicsManager magicaPhysicsManager16 = manager;
			if (magicaPhysicsManager16 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> inNextRotList = magicaPhysicsManager16.Particle.InNextRotList;
			MagicaPhysicsManager magicaPhysicsManager17 = manager;
			if (magicaPhysicsManager17 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList = inNextRotList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> oldPosList = magicaPhysicsManager17.Particle.oldPosList;
			MagicaPhysicsManager magicaPhysicsManager18 = manager;
			if (magicaPhysicsManager18 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldPosList2 = oldPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> oldRotList = magicaPhysicsManager18.Particle.oldRotList;
			MagicaPhysicsManager magicaPhysicsManager19 = manager;
			if (magicaPhysicsManager19 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldRotList2 = oldRotList.ToJobArray();
			FixedChunkNativeArray<float> frictionList = magicaPhysicsManager19.Particle.frictionList;
			MagicaPhysicsManager magicaPhysicsManager20 = manager;
			if (magicaPhysicsManager20 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> frictionList2 = frictionList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = magicaPhysicsManager20.Particle.posList;
			MagicaPhysicsManager magicaPhysicsManager21 = manager;
			if (magicaPhysicsManager21 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> rotList = magicaPhysicsManager21.Particle.rotList;
			MagicaPhysicsManager magicaPhysicsManager22 = manager;
			if (magicaPhysicsManager22 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList2 = rotList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> velocityList = magicaPhysicsManager22.Particle.velocityList;
			MagicaPhysicsManager magicaPhysicsManager23 = manager;
			if (magicaPhysicsManager23 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> velocityList2 = velocityList.ToJobArray();
			FixedNativeList<PhysicsManagerWindData.WindData> windDataList = magicaPhysicsManager23.Wind.windDataList;
			MagicaPhysicsManager magicaPhysicsManager24 = manager;
			if (magicaPhysicsManager24 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerWindData.WindData> windDataList2 = windDataList.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.float3> bonePosList = magicaPhysicsManager24.Bone.bonePosList;
			MagicaPhysicsManager magicaPhysicsManager25 = manager;
			if (magicaPhysicsManager25 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> bonePosList2 = bonePosList.ToJobArray();
			FixedNativeList<global::Unity.Mathematics.quaternion> boneRotList = magicaPhysicsManager25.Bone.boneRotList;
			MagicaPhysicsManager magicaPhysicsManager26 = manager;
			if (magicaPhysicsManager26 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> boneRotList2 = boneRotList.ToJobArray();
			global::Unity.Jobs.JobHandle jobHandle = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: magicaPhysicsManager26.Particle.flagList?.Length ?? 0, dependsOn: this.jobHandle, jobData: new ForceAndVelocityJob
			{
				updateDeltaTime = updateDeltaTime,
				updatePower = updatePower,
				runCount = runCount,
				teamDataList = teamDataList2,
				teamMassList = teamMassList2,
				teamGravityList = teamGravityList2,
				teamDragList = teamDragList2,
				teamDepthInfluenceList = teamDepthInfluenceList2,
				teamWindInfoList = teamWindInfoList2,
				flagList = flagList2,
				teamIdList = teamIdList2,
				depthList = depthList2,
				snapBasePosList = snapBasePosList2,
				snapBaseRotList = snapBaseRotList2,
				basePosList = basePosList2,
				baseRotList = baseRotList2,
				oldBasePosList = oldBasePosList2,
				oldBaseRotList = oldBaseRotList2,
				nextPosList = nextPosList,
				nextRotList = nextRotList,
				frictionList = frictionList2,
				posList = posList2,
				rotList = rotList2,
				oldPosList = oldPosList2,
				oldRotList = oldRotList2,
				velocityList = velocityList2,
				windDataList = windDataList2,
				bonePosList = bonePosList2,
				boneRotList = boneRotList2
			}, innerloopBatchCount: 64);
			global::System.Collections.Generic.List<global::MagicaCloth.PhysicsManagerConstraint> list = constraints;
			this.jobHandle = jobHandle;
			if (list != null && solverIteration >= 1)
			{
				int num = 0;
				while (true)
				{
					foreach (PhysicsManagerConstraint item in list)
					{
						if (item != null)
						{
							for (int num2 = 0; num2 < item.GetIterationCount(); num2++)
							{
								this.jobHandle = item.SolverConstraint(runCount, updateDeltaTime, updatePower, num2, this.jobHandle);
							}
						}
					}
					if (num + 1 >= solverIteration)
					{
						break;
					}
					list = constraints;
					num++;
				}
			}
			FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList3 = manager.Team.teamDataList;
			MagicaPhysicsManager magicaPhysicsManager27 = manager;
			if (magicaPhysicsManager27 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList4 = teamDataList3.ToJobArray();
			FixedNativeList<CurveParam> teamMaxVelocityList = magicaPhysicsManager27.Team.teamMaxVelocityList;
			MagicaPhysicsManager magicaPhysicsManager28 = manager;
			if (magicaPhysicsManager28 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.CurveParam> teamMaxVelocityList2 = teamMaxVelocityList.ToJobArray();
			FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList3 = magicaPhysicsManager28.Particle.flagList;
			MagicaPhysicsManager magicaPhysicsManager29 = manager;
			if (magicaPhysicsManager29 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList4 = flagList3.ToJobArray();
			FixedChunkNativeArray<int> teamIdList3 = magicaPhysicsManager29.Particle.teamIdList;
			MagicaPhysicsManager magicaPhysicsManager30 = manager;
			if (magicaPhysicsManager30 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<int> teamIdList4 = teamIdList3.ToJobArray();
			FixedChunkNativeArray<float> depthList3 = magicaPhysicsManager30.Particle.depthList;
			MagicaPhysicsManager magicaPhysicsManager31 = manager;
			if (magicaPhysicsManager31 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> depthList4 = depthList3.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList2 = magicaPhysicsManager31.Particle.InNextPosList;
			MagicaPhysicsManager magicaPhysicsManager32 = manager;
			if (magicaPhysicsManager32 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList2 = inNextPosList2.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> inNextRotList2 = magicaPhysicsManager32.Particle.InNextRotList;
			MagicaPhysicsManager magicaPhysicsManager33 = manager;
			if (magicaPhysicsManager33 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList2 = inNextRotList2.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> oldPosList3 = magicaPhysicsManager33.Particle.oldPosList;
			MagicaPhysicsManager magicaPhysicsManager34 = manager;
			if (magicaPhysicsManager34 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldPosList4 = oldPosList3.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> oldRotList3 = magicaPhysicsManager34.Particle.oldRotList;
			MagicaPhysicsManager magicaPhysicsManager35 = manager;
			if (magicaPhysicsManager35 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldRotList4 = oldRotList3.ToJobArray();
			FixedChunkNativeArray<float> frictionList3 = magicaPhysicsManager35.Particle.frictionList;
			MagicaPhysicsManager magicaPhysicsManager36 = manager;
			if (magicaPhysicsManager36 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> frictionList4 = frictionList3.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> velocityList3 = magicaPhysicsManager36.Particle.velocityList;
			MagicaPhysicsManager magicaPhysicsManager37 = manager;
			if (magicaPhysicsManager37 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> velocityList4 = velocityList3.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> rotList3 = magicaPhysicsManager37.Particle.rotList;
			MagicaPhysicsManager magicaPhysicsManager38 = manager;
			if (magicaPhysicsManager38 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList4 = rotList3.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList3 = magicaPhysicsManager38.Particle.posList;
			MagicaPhysicsManager magicaPhysicsManager39 = manager;
			if (magicaPhysicsManager39 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList4 = posList3.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> localPosList = magicaPhysicsManager39.Particle.localPosList;
			MagicaPhysicsManager magicaPhysicsManager40 = manager;
			if (magicaPhysicsManager40 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> localPosList2 = localPosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> collisionNormalList = magicaPhysicsManager40.Particle.collisionNormalList;
			MagicaPhysicsManager magicaPhysicsManager41 = manager;
			if (magicaPhysicsManager41 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> collisionNormalList2 = collisionNormalList.ToJobArray();
			FixedChunkNativeArray<float> staticFrictionList = magicaPhysicsManager41.Particle.staticFrictionList;
			MagicaPhysicsManager magicaPhysicsManager42 = manager;
			if (magicaPhysicsManager42 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<float> staticFrictionList2 = staticFrictionList.ToJobArray();
			this.jobHandle = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: magicaPhysicsManager42.Particle.flagList?.Length ?? 0, dependsOn: this.jobHandle, jobData: new FixPositionJob
			{
				updatePower = updatePower,
				updateDeltaTime = updateDeltaTime,
				runCount = runCount,
				teamDataList = teamDataList4,
				teamMaxVelocityList = teamMaxVelocityList2,
				flagList = flagList4,
				teamIdList = teamIdList4,
				depthList = depthList4,
				nextPosList = nextPosList2,
				nextRotList = nextRotList2,
				frictionList = frictionList4,
				velocityList = velocityList4,
				rotList = rotList4,
				oldPosList = oldPosList4,
				oldRotList = oldRotList4,
				posList = posList4,
				localPosList = localPosList2,
				collisionNormalList = collisionNormalList2,
				staticFrictionList = staticFrictionList2
			}, innerloopBatchCount: 64);
		}

		private void PostUpdatePhysics(float updateDeltaTime)
		{
			if (manager.Particle.Count != 0)
			{
				FixedNativeList<PhysicsManagerTeamData.TeamData> teamDataList = manager.Team.teamDataList;
				MagicaPhysicsManager magicaPhysicsManager = manager;
				if (magicaPhysicsManager is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList2 = teamDataList.ToJobArray();
				FixedChunkNativeArray<PhysicsManagerParticleData.ParticleFlag> flagList = magicaPhysicsManager.Particle.flagList;
				MagicaPhysicsManager magicaPhysicsManager2 = manager;
				if (magicaPhysicsManager2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList2 = flagList.ToJobArray();
				FixedChunkNativeArray<int> teamIdList = magicaPhysicsManager2.Particle.teamIdList;
				MagicaPhysicsManager magicaPhysicsManager3 = manager;
				if (magicaPhysicsManager3 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<int> teamIdList2 = teamIdList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> snapBasePosList = magicaPhysicsManager3.Particle.snapBasePosList;
				MagicaPhysicsManager magicaPhysicsManager4 = manager;
				if (magicaPhysicsManager4 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList2 = snapBasePosList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList = magicaPhysicsManager4.Particle.snapBaseRotList;
				MagicaPhysicsManager magicaPhysicsManager5 = manager;
				if (magicaPhysicsManager5 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList2 = snapBaseRotList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> basePosList = magicaPhysicsManager5.Particle.basePosList;
				MagicaPhysicsManager magicaPhysicsManager6 = manager;
				if (magicaPhysicsManager6 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> basePosList2 = basePosList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> baseRotList = magicaPhysicsManager6.Particle.baseRotList;
				MagicaPhysicsManager magicaPhysicsManager7 = manager;
				if (magicaPhysicsManager7 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> baseRotList2 = baseRotList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> oldBasePosList = magicaPhysicsManager7.Particle.oldBasePosList;
				MagicaPhysicsManager magicaPhysicsManager8 = manager;
				if (magicaPhysicsManager8 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldBasePosList2 = oldBasePosList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> oldBaseRotList = magicaPhysicsManager8.Particle.oldBaseRotList;
				MagicaPhysicsManager magicaPhysicsManager9 = manager;
				if (magicaPhysicsManager9 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldBaseRotList2 = oldBaseRotList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> oldPosList = magicaPhysicsManager9.Particle.oldPosList;
				MagicaPhysicsManager magicaPhysicsManager10 = manager;
				if (magicaPhysicsManager10 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldPosList2 = oldPosList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> oldRotList = magicaPhysicsManager10.Particle.oldRotList;
				MagicaPhysicsManager magicaPhysicsManager11 = manager;
				if (magicaPhysicsManager11 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> oldRotList2 = oldRotList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> velocityList = magicaPhysicsManager11.Particle.velocityList;
				MagicaPhysicsManager magicaPhysicsManager12 = manager;
				if (magicaPhysicsManager12 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> velocityList2 = velocityList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> localPosList = magicaPhysicsManager12.Particle.localPosList;
				MagicaPhysicsManager magicaPhysicsManager13 = manager;
				if (magicaPhysicsManager13 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> localPosList2 = localPosList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = magicaPhysicsManager13.Particle.posList;
				MagicaPhysicsManager magicaPhysicsManager14 = manager;
				if (magicaPhysicsManager14 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> rotList = magicaPhysicsManager14.Particle.rotList;
				MagicaPhysicsManager magicaPhysicsManager15 = manager;
				if (magicaPhysicsManager15 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList2 = rotList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> inNextPosList = magicaPhysicsManager15.Particle.InNextPosList;
				MagicaPhysicsManager magicaPhysicsManager16 = manager;
				if (magicaPhysicsManager16 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> nextPosList = inNextPosList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.quaternion> inNextRotList = magicaPhysicsManager16.Particle.InNextRotList;
				MagicaPhysicsManager magicaPhysicsManager17 = manager;
				if (magicaPhysicsManager17 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> nextRotList = inNextRotList.ToJobArray();
				FixedChunkNativeArray<global::Unity.Mathematics.float3> oldSlowPosList = magicaPhysicsManager17.Particle.oldSlowPosList;
				MagicaPhysicsManager magicaPhysicsManager18 = manager;
				if (magicaPhysicsManager18 is null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> oldSlowPosList2 = oldSlowPosList.ToJobArray();
				jobHandle = global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: magicaPhysicsManager18.Particle.flagList?.Length ?? 0, dependsOn: jobHandle, jobData: new PostUpdatePhysicsJob
				{
					updateDeltaTime = updateDeltaTime,
					teamDataList = teamDataList2,
					flagList = flagList2,
					teamIdList = teamIdList2,
					snapBasePosList = snapBasePosList2,
					snapBaseRotList = snapBaseRotList2,
					basePosList = basePosList2,
					baseRotList = baseRotList2,
					oldBasePosList = oldBasePosList2,
					oldBaseRotList = oldBaseRotList2,
					velocityList = velocityList2,
					localPosList = localPosList2,
					oldPosList = oldPosList2,
					oldRotList = oldRotList2,
					posList = posList2,
					rotList = rotList2,
					nextPosList = nextPosList,
					nextRotList = nextRotList,
					oldSlowPosList = oldSlowPosList2
				}, innerloopBatchCount: 64);
			}
		}

		private void WarmupWorker()
		{
			global::System.Collections.Generic.List<global::MagicaCloth.PhysicsManagerWorker> list = workers;
			if (list == null || list.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				list[num].Warmup();
				list = workers;
				if (num + 1 >= list.Count)
				{
					break;
				}
				num++;
			}
		}
	}
}
