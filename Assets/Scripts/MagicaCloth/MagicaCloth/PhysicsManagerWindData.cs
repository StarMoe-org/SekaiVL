using System;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class PhysicsManagerWindData : PhysicsManagerAccess
	{
		public enum WindType
		{
			None,
			Direction,
			Area
		}

		public enum ShapeType
		{
			Box,
			Sphere
		}

		public enum DirectionType
		{
			OneDirection,
			Radial
		}

		public struct WindData
		{
			public uint flag;

			public WindType windType;

			public ShapeType shapeType;

			public int transformIndex;

			public global::Unity.Mathematics.float3 areaSize;

			public float main;

			public float turbulence;

			public float frequency;

			public global::Unity.Mathematics.float3 direction;

			public DirectionType directionType;

			public float areaVolume;

			public float areaLength;

			public CurveParam attenuation;

			public bool IsFlag(uint flag)
			{
				return (this.flag & flag) != 0;
			}

			public void SetFlag(uint flag, bool sw)
			{
				uint num = this.flag;
				this.flag = ((!sw) ? (num & ~flag) : (num | flag));
			}

			public void SetEnable(bool sw)
			{
				flag = (byte)((sw ? 1 : 0) & 1) | (flag >> 1 << 1);
			}

			public bool IsActive()
			{
				return (flag & 1) != 0;
			}
		}

		public const uint Flag_Enable = 1u;

		public const uint Flag_Addition = 2u;

		public FixedNativeList<WindData> windDataList;

		public int Count => windDataList?.Count ?? 0;

		public override void Create()
		{
			windDataList = new FixedNativeList<WindData>();
		}

		public override void Dispose()
		{
			windDataList?.Dispose();
		}

		public int CreateWind(WindType windType, ShapeType shapeType, global::Unity.Mathematics.float3 areaSize, bool addition, float main, float turbulence, float frequency, global::Unity.Mathematics.float3 direction, DirectionType directinType, float areaVolume, float areaLength, BezierParam attenuation)
		{
			CurveParam attenuation2 = default;
			attenuation2.Setup(attenuation);
			FixedNativeList<WindData> fixedNativeList = windDataList;
			if (fixedNativeList == null)
			{
				throw new global::System.NullReferenceException();
			}
			return fixedNativeList.Add(new WindData
			{
				flag = ((!addition) ? 1u : 3u),
				windType = windType,
				shapeType = shapeType,
				transformIndex = -1,
				areaSize = areaSize,
				main = main,
				turbulence = turbulence,
				frequency = frequency,
				direction = direction,
				directionType = directinType,
				areaVolume = areaVolume,
				areaLength = areaLength,
				attenuation = attenuation2
			});
		}

		public void RemoveWind(int windId)
		{
			if ((uint)windId >> 31 << 31 == 0)
			{
				windDataList.Remove(windId);
			}
		}

		public void SetEnable(int windId, bool sw, global::UnityEngine.Transform target)
		{
			if ((uint)windId >> 31 << 31 == 0)
			{
				WindData windData = windDataList[windId];
				int transformIndex;
				if (sw)
				{
					transformIndex = ((windData.transformIndex == -1) ? Bone.AddBone(target) : windData.transformIndex);
				}
				else if ((uint)windData.transformIndex >> 31 << 31 != 0)
				{
					transformIndex = windData.transformIndex;
				}
				else
				{
					bool flag = Bone.RemoveBone(windData.transformIndex);
					transformIndex = -1;
				}
				windDataList[windId] = new WindData
				{
					flag = ((byte)((sw ? 1 : 0) & 1) | (windData.flag >> 1 << 1)),
					windType = windData.windType,
					shapeType = windData.shapeType,
					transformIndex = transformIndex,
					areaSize = windData.areaSize,
					main = windData.main,
					turbulence = windData.turbulence,
					frequency = windData.frequency,
					direction = windData.direction,
					directionType = windData.directionType,
					areaVolume = windData.areaVolume,
					areaLength = windData.areaLength,
					attenuation = windData.attenuation
				};
			}
		}

		public bool IsActive(int windId)
		{
			if ((uint)windId >> 31 << 31 == 0)
			{
				return (byte)(windDataList[windId].flag & 1) != 0;
			}
			return false;
		}

		public void SetFlag(int windId, uint flag, bool sw)
		{
			if ((uint)windId >> 31 << 31 == 0)
			{
				WindData windData = windDataList[windId];
				windDataList[windId] = new WindData
				{
					flag = ((!sw) ? (windData.flag & ~flag) : (windData.flag | flag)),
					windType = windData.windType,
					shapeType = windData.shapeType,
					transformIndex = windData.transformIndex,
					areaSize = windData.areaSize,
					main = windData.main,
					turbulence = windData.turbulence,
					frequency = windData.frequency,
					direction = windData.direction,
					directionType = windData.directionType,
					areaVolume = windData.areaVolume,
					areaLength = windData.areaLength,
					attenuation = windData.attenuation
				};
			}
		}

		public void SetParameter(int windId, global::Unity.Mathematics.float3 areaSize, bool addition, float main, float turbulence, float frequency, global::Unity.Mathematics.float3 direction, float areaVolume, float areaLength, BezierParam attenuation)
		{
			if ((uint)windId >> 31 << 31 == 0)
			{
				WindData windData = windDataList[windId];
				CurveParam attenuation2 = windData.attenuation;
				attenuation2.Setup(attenuation);
				windDataList[windId] = new WindData
				{
					flag = ((uint)((int)(windData.flag & 1) | ((byte)((addition ? 1 : 0) & 1) << 1)) | (windData.flag >> 2 << 2)),
					windType = windData.windType,
					shapeType = windData.shapeType,
					transformIndex = windData.transformIndex,
					areaSize = areaSize,
					main = main,
					turbulence = turbulence,
					frequency = frequency,
					direction = direction,
					directionType = windData.directionType,
					areaVolume = areaVolume,
					areaLength = areaLength,
					attenuation = attenuation2
				};
			}
		}

		internal static global::Unity.Mathematics.float3 CalcWindForce(float time, global::Unity.Mathematics.float2 noiseBasePos, global::Unity.Mathematics.float3 mainDir, float main, float turbulence, float frequency, float randomScale)
		{
			float num = global::Unity.Mathematics.noise.snoise(new global::Unity.Mathematics.float2
			{
				x = noiseBasePos.x + (main / 30f + main / 30f + 1f) * frequency * time,
				y = noiseBasePos.y
			});
			float num2 = global::Unity.Mathematics.noise.snoise(new global::Unity.Mathematics.float2
			{
				x = noiseBasePos.y,
				y = noiseBasePos.x + (main / 30f + main / 30f + 1f) * frequency * time
			});
			global::Unity.Mathematics.float3 float5 = global::Unity.Mathematics.math.sin(new global::Unity.Mathematics.float3
			{
				x = (main / 30f * 15f + 15f) * num * ((float)3.141592653589793 / 180f) * turbulence * 0.5f,
				y = (main / 30f * 15f + 15f) * num2 * ((float)3.141592653589793 / 180f) * turbulence * 0.5f
			});
			global::Unity.Mathematics.float3 float6 = global::Unity.Mathematics.math.cos(new global::Unity.Mathematics.float3
			{
				x = (main / 30f * 15f + 15f) * num * ((float)3.141592653589793 / 180f) * turbulence * 0.5f,
				y = (main / 30f * 15f + 15f) * num2 * ((float)3.141592653589793 / 180f) * turbulence * 0.5f
			});
			global::Unity.Mathematics.float3 float7 = MathUtility.AxisToEuler(mainDir);
			global::Unity.Mathematics.float3 float8 = global::Unity.Mathematics.math.sin(new global::Unity.Mathematics.float3
			{
				x = float7.x * 0.5f,
				y = float7.y * 0.5f,
				z = float7.z * 0.5f
			});
			global::Unity.Mathematics.float3 float9 = global::Unity.Mathematics.math.cos(new global::Unity.Mathematics.float3
			{
				x = float7.x * 0.5f,
				y = float7.y * 0.5f,
				z = float7.z * 0.5f
			});
			float num3 = global::Unity.Mathematics.noise.cnoise(new global::Unity.Mathematics.float2
			{
				x = noiseBasePos.x * 6.36913f + (main / 30f + 1f) * time * frequency,
				y = noiseBasePos.y * 6.36913f
			});
			global::Unity.Mathematics.float3 result = default;
			float num4 = num3 * randomScale;
			float num5 = -1f;
			float num6 = num4;
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			result.x = (((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : ((!(num6 > num5)) ? num5 : num6)))))) * main + main) * (((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) - ((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) * ((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) - ((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * 0f + ((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) - ((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * 0f)) + 0f + (((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) * (((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) * 0f - ((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) * 0f + (((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) * 0f - ((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) * 0f)) - ((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * (((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * 0f - ((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) + (((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * 0f - ((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z))))));
			float num9 = num3 * randomScale;
			float num10 = -1f;
			float num11 = num9;
			uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
			uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
			result.y = (((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : ((!(num11 > num10)) ? num10 : num11)))))) * main + main) * (((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) - ((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) * (((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * 0f - ((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) + (((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * 0f - ((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)))) + 0f + (((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * ((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) - ((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * 0f + ((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) - ((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * 0f)) - ((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) * (((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) * 0f - ((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) * 0f + (((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) * 0f - ((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) * 0f))));
			float num14 = num3 * randomScale;
			float num15 = -1f;
			float num16 = num14;
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
			uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			result.z = (((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 & num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : ((!(num16 > num15)) ? num15 : num16)))))) * main + main) * (((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) - ((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) * (((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) * 0f - ((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) * 0f + (((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) * 0f - ((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) * 0f)) + 1f + (((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) * (((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * 0f - ((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) + (((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * 0f - ((float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) + (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) - (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)))) - ((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) * ((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) - ((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * 0f + ((float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y) + (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z)) - (float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y)) - ((float6.y * (float5.z * float6.x) - float5.y * float5.x * float6.z) * (float8.x * (float8.y * float8.z) + float9.z * (float9.x * float9.y)) + ((float5.x * (float5.y * float5.z) + float6.z * (float6.x * float6.y)) * (float9.y * (float8.z * float9.x) - float8.y * float8.x * float9.z) + (float6.z * (float5.y * float6.x) - float5.z * float5.x * float6.y) * (float8.y * float8.z * float9.x + float9.z * (float8.x * float9.y))) - (float5.y * float5.z * float6.x + float6.z * (float5.x * float6.y)) * (float9.z * (float8.y * float9.x) - float8.z * float8.x * float9.y)) * 0f))));
			return result;
		}
	}
}
