using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class AdjustRotationWorker : PhysicsManagerWorker
	{
		[global::System.SerializableAttribute]
		public struct AdjustRotationData
		{
			public int keyIndex;

			public int targetIndex;

			public global::Unity.Mathematics.float3 localPos;

			public bool IsValid()
			{
				if (keyIndex != 0)
				{
					return true;
				}
				return targetIndex != 0;
			}
		}

		public struct GroupData
		{
			public int teamId;

			public int active;

			public int adjustMode;

			public global::Unity.Mathematics.float3 axisRotationPower;

			public ChunkData chunk;
		}

		[global::Unity.Burst.BurstCompileAttribute]
		internal struct AdjustRotationJob : global::Unity.Jobs.IJobParallelFor
		{
			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.AdjustRotationWorker.AdjustRotationData> dataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.AdjustRotationWorker.GroupData> groupList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeParallelMultiHashMap<int, int> particleMap;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerTeamData.TeamData> teamDataList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<int> teamIdList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::MagicaCloth.PhysicsManagerParticleData.ParticleFlag> flagList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList;

			[global::Unity.Collections.ReadOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList;

			[global::Unity.Collections.WriteOnlyAttribute]
			public global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList;

			public unsafe void Execute(int index)
			{
				if (!((PhysicsManagerParticleData.ParticleFlag)(*(PhysicsManagerParticleData.ParticleFlag*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(flagList) + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(PhysicsManagerParticleData.ParticleFlag)))).IsValid())
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamIdList);
				void* unsafeBufferPointerWithoutChecks2 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(teamDataList);
				int num = *(int*)((byte*)unsafeBufferPointerWithoutChecks + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int));
				uint flag = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->flag;
				if (((flag & 1) | (((flag >> 8) & 1) << 8)) != 1)
				{
					return;
				}
				short adjustRotationGroupIndex = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->adjustRotationGroupIndex;
				if ((uint)adjustRotationGroupIndex >> 31 << 31 != 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks3 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(groupList);
				if (((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)adjustRotationGroupIndex * (long)(uint)sizeof(GroupData)))->active == 0)
				{
					return;
				}
				void* unsafeBufferPointerWithoutChecks4 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBaseRotList);
				int adjustMode = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)adjustRotationGroupIndex * (long)(uint)sizeof(GroupData)))->adjustMode;
				float num2 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.x;
				float num3 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.y;
				float num4 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.z;
				float num5 = ((global::Unity.Mathematics.quaternion*)((byte*)unsafeBufferPointerWithoutChecks4 + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)))->value.w;
				if (adjustMode != 0)
				{
					void* unsafeBufferPointerWithoutChecks5 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(posList);
					void* unsafeBufferPointerWithoutChecks6 = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(snapBasePosList);
					float scaleRatio = ((PhysicsManagerTeamData.TeamData*)((byte*)unsafeBufferPointerWithoutChecks2 + num * (uint)sizeof(PhysicsManagerTeamData.TeamData)))->scaleRatio;
					float y = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					float x = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks5 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float x2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->x;
					float y2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->y;
					float z2 = ((global::Unity.Mathematics.float3*)((byte*)unsafeBufferPointerWithoutChecks6 + (index & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.float3)))->z;
					float y3 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)adjustRotationGroupIndex * (long)(uint)sizeof(GroupData)))->axisRotationPower.y;
					float z3 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)adjustRotationGroupIndex * (long)(uint)sizeof(GroupData)))->axisRotationPower.z;
					float num22;
					float num23;
					float num24;
					float num25;
					if (adjustMode != 3)
					{
						float x3 = ((GroupData*)((byte*)unsafeBufferPointerWithoutChecks3 + (long)(ushort)adjustRotationGroupIndex * (long)(uint)sizeof(GroupData)))->axisRotationPower.x;
						switch (adjustMode)
						{
						case 1:
						{
							global::Unity.Mathematics.float3 float7 = global::Unity.Mathematics.math.sin(new global::Unity.Mathematics.float3
							{
								x = y3 * ((y - y2) / scaleRatio + num5 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3)))) * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio))) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio))) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio))))) * -0.5f,
								y = x3 * ((x - x2) / scaleRatio + num5 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3)))) * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio))) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio))) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio))))) * 0.5f
							});
							global::Unity.Mathematics.float3 float8 = global::Unity.Mathematics.math.cos(new global::Unity.Mathematics.float3
							{
								x = y3 * ((y - y2) / scaleRatio + num5 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3)))) * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio))) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio))) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio))))) * -0.5f,
								y = x3 * ((x - x2) / scaleRatio + num5 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3)))) * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio))) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio))) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio))))) * 0.5f
							});
							float x6 = float7.x;
							float num26 = float7.y * float7.z;
							float z5 = float8.z;
							float num27 = float8.x * float8.y;
							float y5 = float8.y;
							float num28 = float7.z * float8.x;
							float num29 = float7.y * float7.x;
							float x7 = float8.x;
							float num30 = float7.x * float8.y;
							float num31 = float7.y * float8.x;
							float num12 = float7.z * float7.x;
							float num13 = num31;
							float num14 = num30;
							float num15 = x7;
							float num16 = num29;
							float num17 = num28;
							float num18 = y5;
							float num19 = num27;
							float num20 = z5;
							float num21 = num26;
							num22 = x6 * num21 + num20 * num19;
							num23 = num18 * num17 - num16 * num20;
							num24 = num21 * num15 + num20 * num14;
							num25 = num20 * num13 - num12 * num18;
							break;
						}
						default:
							num24 = global::Unity.Mathematics.quaternion.identity.value.x;
							num25 = global::Unity.Mathematics.quaternion.identity.value.y;
							num23 = global::Unity.Mathematics.quaternion.identity.value.z;
							num22 = global::Unity.Mathematics.quaternion.identity.value.w;
							break;
						case 2:
						{
							global::Unity.Mathematics.float3 float5 = global::Unity.Mathematics.math.sin(new global::Unity.Mathematics.float3
							{
								x = z3 * ((z - z2) / scaleRatio + num5 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3)))) * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio))) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio))) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio))))) * 0.5f,
								z = x3 * ((x - x2) / scaleRatio + num5 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3)))) * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio))) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio))) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio))))) * -0.5f
							});
							global::Unity.Mathematics.float3 float6 = global::Unity.Mathematics.math.cos(new global::Unity.Mathematics.float3
							{
								x = z3 * ((z - z2) / scaleRatio + num5 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3)))) * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio))) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio))) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio))))) * 0.5f,
								z = x3 * ((x - x2) / scaleRatio + num5 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3)))) * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio))) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio))) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio))))) * -0.5f
							});
							float x4 = float5.x;
							float num6 = float5.y * float5.z;
							float z4 = float6.z;
							float num7 = float6.x * float6.y;
							float y4 = float6.y;
							float num8 = float5.z * float6.x;
							float num9 = float5.y * float5.x;
							float x5 = float6.x;
							float num10 = float5.x * float6.y;
							float num11 = float5.y * float6.x;
							float num12 = float5.z * float5.x;
							float num13 = num11;
							float num14 = num10;
							float num15 = x5;
							float num16 = num9;
							float num17 = num8;
							float num18 = y4;
							float num19 = num7;
							float num20 = z4;
							float num21 = num6;
							num22 = x4 * num21 + num20 * num19;
							num23 = num18 * num17 - num16 * num20;
							num24 = num21 * num15 + num20 * num14;
							num25 = num20 * num13 - num12 * num18;
							break;
						}
						}
					}
					else
					{
						global::Unity.Mathematics.float3 float9 = global::Unity.Mathematics.math.sin(new global::Unity.Mathematics.float3
						{
							y = z3 * ((z - z2) / scaleRatio + num5 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3)))) * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio))) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio))) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio))))) * 0.5f,
							z = y3 * ((y - y2) / scaleRatio + num5 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3)))) * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio))) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio))) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio))))) * -0.5f
						});
						global::Unity.Mathematics.float3 float10 = global::Unity.Mathematics.math.cos(new global::Unity.Mathematics.float3
						{
							y = z3 * ((z - z2) / scaleRatio + num5 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3)))) * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio))) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio))) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio))))) * 0.5f,
							z = y3 * ((y - y2) / scaleRatio + num5 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3)))) * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((x - x2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((z - z2) / scaleRatio))) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((z - z2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num4 * ((y - y2) / scaleRatio))) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio) + (1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num2 * ((y - y2) / scaleRatio) - 1f / (num5 * num5 + (num4 * num4 + (num2 * num2 + num3 * num3))) * -num3 * ((x - x2) / scaleRatio))))) * -0.5f
						});
						float x8 = float9.x;
						float num32 = float9.y * float9.z;
						float z6 = float10.z;
						float num33 = float10.x * float10.y;
						float y6 = float10.y;
						float num34 = float9.z * float10.x;
						float num35 = float9.y * float9.x;
						float x9 = float10.x;
						float num36 = float9.x * float10.y;
						float num37 = float9.y * float10.x;
						float num12 = float9.z * float9.x;
						float num13 = num37;
						float num14 = num36;
						float num15 = x9;
						float num16 = num35;
						float num17 = num34;
						float num18 = y6;
						float num19 = num33;
						float num20 = z6;
						float num21 = num32;
						num22 = x8 * num21 + num20 * num19;
						num23 = num18 * num17 - num16 * num20;
						num24 = num21 * num15 + num20 * num14;
						num25 = num20 * num13 - num12 * num18;
					}
					float num38 = (num2 * num22 + num3 * num23 + num5 * num24 - num4 * num25) * (1f / (float)global::System.Math.Sqrt((num5 * num22 - (num3 * num25 + num2 * num24) - num4 * num23) * (num5 * num22 - (num3 * num25 + num2 * num24) - num4 * num23) + ((num5 * num23 + (num4 * num22 + num2 * num25) - num3 * num24) * (num5 * num23 + (num4 * num22 + num2 * num25) - num3 * num24) + ((num2 * num22 + num3 * num23 + num5 * num24 - num4 * num25) * (num2 * num22 + num3 * num23 + num5 * num24 - num4 * num25) + (num5 * num25 + (num3 * num22 + num4 * num24) - num2 * num23) * (num5 * num25 + (num3 * num22 + num4 * num24) - num2 * num23)))));
					float num39 = (num5 * num25 + (num3 * num22 + num4 * num24) - num2 * num23) * (1f / (float)global::System.Math.Sqrt((num5 * num22 - (num3 * num25 + num2 * num24) - num4 * num23) * (num5 * num22 - (num3 * num25 + num2 * num24) - num4 * num23) + ((num5 * num23 + (num4 * num22 + num2 * num25) - num3 * num24) * (num5 * num23 + (num4 * num22 + num2 * num25) - num3 * num24) + ((num2 * num22 + num3 * num23 + num5 * num24 - num4 * num25) * (num2 * num22 + num3 * num23 + num5 * num24 - num4 * num25) + (num5 * num25 + (num3 * num22 + num4 * num24) - num2 * num23) * (num5 * num25 + (num3 * num22 + num4 * num24) - num2 * num23)))));
					float num40 = (num5 * num23 + (num4 * num22 + num2 * num25) - num3 * num24) * (1f / (float)global::System.Math.Sqrt((num5 * num22 - (num3 * num25 + num2 * num24) - num4 * num23) * (num5 * num22 - (num3 * num25 + num2 * num24) - num4 * num23) + ((num5 * num23 + (num4 * num22 + num2 * num25) - num3 * num24) * (num5 * num23 + (num4 * num22 + num2 * num25) - num3 * num24) + ((num2 * num22 + num3 * num23 + num5 * num24 - num4 * num25) * (num2 * num22 + num3 * num23 + num5 * num24 - num4 * num25) + (num5 * num25 + (num3 * num22 + num4 * num24) - num2 * num23) * (num5 * num25 + (num3 * num22 + num4 * num24) - num2 * num23)))));
					num5 = (num5 * num22 - (num3 * num25 + num2 * num24) - num4 * num23) * (1f / (float)global::System.Math.Sqrt((num5 * num22 - (num3 * num25 + num2 * num24) - num4 * num23) * (num5 * num22 - (num3 * num25 + num2 * num24) - num4 * num23) + ((num5 * num23 + (num4 * num22 + num2 * num25) - num3 * num24) * (num5 * num23 + (num4 * num22 + num2 * num25) - num3 * num24) + ((num2 * num22 + num3 * num23 + num5 * num24 - num4 * num25) * (num2 * num22 + num3 * num23 + num5 * num24 - num4 * num25) + (num5 * num25 + (num3 * num22 + num4 * num24) - num2 * num23) * (num5 * num25 + (num3 * num22 + num4 * num24) - num2 * num23)))));
					num4 = num40;
					num3 = num39;
					num2 = num38;
				}
				*(global::Unity.Mathematics.quaternion*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rotList) + (index & 0xFFFFFFFFFFFFFFFL) * (uint)sizeof(global::Unity.Mathematics.quaternion)) = new global::Unity.Mathematics.quaternion
				{
					value = 
					{
						x = num2,
						y = num3,
						z = num4,
						w = num5
					}
				};
			}
		}

		private const int AdjustMode_Fixed = 0;

		private const int AdjustMode_XYMove = 1;

		private const int AdjustMode_XZMove = 2;

		private const int AdjustMode_YZMove = 3;

		private FixedChunkNativeArray<AdjustRotationData> dataList;

		public FixedNativeList<GroupData> groupList;

		private ExNativeMultiHashMap<int, int> particleMap;

		public override void Create()
		{
			dataList = new FixedChunkNativeArray<AdjustRotationData>();
			groupList = new FixedNativeList<GroupData>();
			particleMap = new ExNativeMultiHashMap<int, int>();
		}

		public override void Release()
		{
			dataList.Dispose();
			groupList.Dispose();
			particleMap.Dispose();
		}

		public int AddGroup(int teamId, bool active, int adjustMode, global::Unity.Mathematics.float3 axisRotationPower, AdjustRotationData[] dataArray)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			int chunkNo;
			int startIndex;
			int dataLength;
			int useLength;
			if (dataArray != null)
			{
				int num = dataArray.Length;
				if (num == 0)
				{
					chunkNo = 0;
					startIndex = 0;
					dataLength = 0;
					useLength = 0;
				}
				else
				{
					ChunkData chunkData = dataList.AddChunk(num);
					dataList.ToJobArray().CopyFromFast(chunkData.startIndex, dataArray);
					int num2 = dataArray.Length;
					if (num2 < 1)
					{
						int chunkNo2 = chunkData.chunkNo;
						int startIndex2 = chunkData.startIndex;
						int dataLength2 = chunkData.dataLength;
						useLength = chunkData.useLength;
						dataLength = dataLength2;
						startIndex = startIndex2;
						chunkNo = chunkNo2;
					}
					else
					{
						long num3 = 0L;
						uint num4 = (uint)num2;
						int num5 = 0;
						while (true)
						{
							if ((uint)num3 >= num4)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							ExNativeMultiHashMap<int, int> exNativeMultiHashMap = particleMap;
							if (exNativeMultiHashMap == null)
							{
								throw new global::System.NullReferenceException();
							}
							exNativeMultiHashMap.Add(dataArray[(nint)num3].keyIndex + teamData.particleChunk.startIndex, chunkData.startIndex + num5);
							int num6 = dataArray.Length;
							if (num3 + 1L >= num6)
							{
								break;
							}
							num3++;
							num4 = (uint)num6;
							num5++;
						}
						int chunkNo3 = chunkData.chunkNo;
						int startIndex3 = chunkData.startIndex;
						int dataLength3 = chunkData.dataLength;
						useLength = chunkData.useLength;
						dataLength = dataLength3;
						startIndex = startIndex3;
						chunkNo = chunkNo3;
					}
				}
			}
			else
			{
				chunkNo = 0;
				startIndex = 0;
				dataLength = 0;
				useLength = 0;
			}
			return groupList.Add(new GroupData
			{
				teamId = teamId,
				active = (active ? 1 : 0),
				adjustMode = adjustMode,
				axisRotationPower = axisRotationPower,
				chunk = 
				{
					chunkNo = chunkNo,
					startIndex = startIndex,
					dataLength = dataLength,
					useLength = useLength
				}
			});
		}

		public override void RemoveGroup(int teamId)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.adjustRotationGroupIndex >> 31 << 31 != 0)
			{
				return;
			}
			GroupData groupData = groupList[teamData.adjustRotationGroupIndex];
			if (groupData.chunk.dataLength >= 1)
			{
				int startIndex = groupData.chunk.startIndex;
				int num = groupData.chunk.dataLength;
				int num2 = startIndex;
				while (true)
				{
					AdjustRotationData adjustRotationData = dataList[num2];
					particleMap.Remove(adjustRotationData.keyIndex + teamData.particleChunk.startIndex, num2);
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
				}
				dataList.RemoveChunk(groupData.chunk);
			}
			groupList.Remove(teamData.adjustRotationGroupIndex);
		}

		public void ChangeParam(int teamId, bool active, int adjustMode, global::Unity.Mathematics.float3 axisRotationPower)
		{
			PhysicsManagerTeamData.TeamData teamData = CreateSingleton<MagicaPhysicsManager>.Instance.Team.teamDataList[teamId];
			if ((uint)teamData.adjustRotationGroupIndex >> 31 << 31 == 0)
			{
				GroupData groupData = groupList[teamData.adjustRotationGroupIndex];
				groupList[teamData.adjustRotationGroupIndex] = new GroupData
				{
					teamId = groupData.teamId,
					active = (active ? 1 : 0),
					adjustMode = adjustMode,
					axisRotationPower = axisRotationPower,
					chunk = groupData.chunk
				};
			}
		}

		public override void Warmup()
		{
		}

		public override global::Unity.Jobs.JobHandle PreUpdate(global::Unity.Jobs.JobHandle jobHandle)
		{
			return jobHandle;
		}

		public override global::Unity.Jobs.JobHandle PostUpdate(global::Unity.Jobs.JobHandle jobHandle)
		{
			if (groupList.Count == 0)
			{
				return jobHandle;
			}
			FixedChunkNativeArray<AdjustRotationData> fixedChunkNativeArray = dataList;
			FixedNativeList<GroupData> fixedNativeList = groupList;
			if (fixedNativeList == null)
			{
				throw new global::System.NullReferenceException();
			}
			ExNativeMultiHashMap<int, int> exNativeMultiHashMap = particleMap;
			if (exNativeMultiHashMap == null)
			{
				throw new global::System.NullReferenceException();
			}
			MagicaPhysicsManager manager = Manager;
			if (manager is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::MagicaCloth.AdjustRotationWorker.AdjustRotationData> nativeArray = fixedChunkNativeArray.ToJobArray();
			global::Unity.Collections.NativeArray<global::MagicaCloth.AdjustRotationWorker.GroupData> nativeArray2 = fixedNativeList.ToJobArray();
			global::Unity.Collections.NativeParallelMultiHashMap<int, int> map = exNativeMultiHashMap.Map;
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
			FixedChunkNativeArray<global::Unity.Mathematics.float3> snapBasePosList = manager4.Particle.snapBasePosList;
			MagicaPhysicsManager manager5 = Manager;
			if (manager5 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> snapBasePosList2 = snapBasePosList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList = manager5.Particle.snapBaseRotList;
			MagicaPhysicsManager manager6 = Manager;
			if (manager6 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> snapBaseRotList2 = snapBaseRotList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.float3> posList = manager6.Particle.posList;
			MagicaPhysicsManager manager7 = Manager;
			if (manager7 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.float3> posList2 = posList.ToJobArray();
			FixedChunkNativeArray<global::Unity.Mathematics.quaternion> rotList = manager7.Particle.rotList;
			MagicaPhysicsManager manager8 = Manager;
			if (manager8 is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Unity.Collections.NativeArray<global::Unity.Mathematics.quaternion> rotList2 = rotList.ToJobArray();
			return global::Unity.Jobs.IJobParallelForExtensions.Schedule(arrayLength: manager8.Particle.Length, jobData: new AdjustRotationJob
			{
				dataList = nativeArray,
				groupList = nativeArray2,
				particleMap = map,
				teamDataList = teamDataList2,
				teamIdList = teamIdList2,
				flagList = flagList2,
				snapBasePosList = snapBasePosList2,
				snapBaseRotList = snapBaseRotList2,
				posList = posList2,
				rotList = rotList2
			}, innerloopBatchCount: 64, dependsOn: jobHandle);
		}
	}
}
