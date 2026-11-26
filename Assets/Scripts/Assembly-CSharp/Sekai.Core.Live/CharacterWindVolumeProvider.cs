using System;
using ReSekai.Decompiler;
using UTJ;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class CharacterWindVolumeProvider : global::UnityEngine.MonoBehaviour
	{
		private const float TAU = (float)3.141592653589793 * 2f;

		private static readonly float MinPeakDistance = 0.0001f;

		private static readonly float FullWeightThreshold = 0.0001f;

		private static readonly float PeriodThreshold = 0.001f;

		private static readonly float SpinPeriodThreshold = 0.001f;

		private const string RootBoneNameSuffix = "_01";

		private global::UTJ.SpringManager springManager;

		private global::UTJ.SpringBone[] springBones;

		private bool[] boneIsAnimatedStates;

		private bool[] isRootBones;

		private bool isActive;

		internal CharacterWindVolumeParams windParams;

		private const float PeriodRandomnessRange = 0.75f;

		private const float NoiseBasePeriod = 4f;

		private const float NoiseFrequency2Ratio = 2.3f;

		private const float NoiseFrequency3Ratio = 4.9f;

		private const float NoiseWeight1 = 1f;

		private const float NoiseWeight2 = 0.5f;

		private const float NoiseWeight3 = 0.25f;

		private const float NoiseWeightTotal = 1.75f;

		private const float NoisePhaseOffset2 = 1.7f;

		private const float NoisePhaseOffset3 = 4.2f;

		private float currentTime;

		private float spinTime;

		private float noisePhase1;

		private float noisePhase2;

		private float noisePhase3;

		private float phaseSpeedMultiplier;

		public void SetWindActive(bool active)
		{
			isActive = active;
		}

		public void SetParams(in CharacterWindVolumeParams newParams)
		{
			windParams = newParams;
		}

		public void SetSpringManager(global::UTJ.SpringManager manager)
		{
			springManager = manager;
			if (manager == null)
			{
				springBones = null;
				boneIsAnimatedStates = null;
			}
			else
			{
				springBones = manager.springBones;
				boneIsAnimatedStates = manager.BoneIsAnimatedStates;
				global::UTJ.SpringBone[] array = springBones;
				if (array != null)
				{
					bool[] array2 = boneIsAnimatedStates;
					if (array2 == null)
					{
						springBones = null;
						boneIsAnimatedStates = null;
					}
					else if (array2.Length != array.Length)
					{
						springBones = null;
						boneIsAnimatedStates = null;
					}
				}
				else
				{
					springBones = null;
					boneIsAnimatedStates = null;
				}
			}
			CacheIsRootBones();
		}

		private bool IsBoneCacheConsistent()
		{
			global::UTJ.SpringBone[] array = springBones;
			if (array != null)
			{
				bool[] array2 = boneIsAnimatedStates;
				if (array2 == null)
				{
					return false;
				}
				return array2.Length == array.Length;
			}
			return false;
		}

		private void LateUpdate()
		{
			if (this.springManager == null)
			{
				return;
			}
			global::UTJ.SpringManager springManager = this.springManager;
			if (isActive)
			{
				if (springManager.isPaused || springBones == null)
				{
					return;
				}
				springManager.SetSumOfForcesOnBone(active: false);
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float slowMotionScale = this.springManager.SlowMotionScale;
				UpdatePhaseSpeedMultiplier(deltaTime * slowMotionScale);
				global::UTJ.SpringManager springManager2 = this.springManager;
				global::UTJ.SpringBone[] array = springBones;
				float y = springManager2.gravity.y;
				float z = springManager2.gravity.z;
				float dynamicRatio = springManager2.dynamicRatio;
				float x = springManager2.gravity.x;
				int num = 0;
				long num2 = 0L;
				int num3 = -32;
				while (true)
				{
					if (num >= array.Length)
					{
						return;
					}
					global::UTJ.SpringBone springBone = array[(nint)num2];
					global::UnityEngine.Vector3 forceOnBone = GetForceOnBone(springBone, deltaTime * slowMotionScale);
					bool[] array2 = isRootBones;
					if ((uint)num >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					float num4;
					float num5;
					float num6;
					if (!array2[(nint)(num3 + 32L)])
					{
						float x2 = forceOnBone.x;
						float y2 = forceOnBone.y;
						num4 = forceOnBone.z;
						num5 = y2;
						num6 = x2;
					}
					else
					{
						float rootBoneInfluence = windParams.rootBoneInfluence;
						float num7 = forceOnBone.x * rootBoneInfluence;
						float num8 = forceOnBone.y * rootBoneInfluence;
						num4 = forceOnBone.z * rootBoneInfluence;
						num5 = num8;
						num6 = num7;
					}
					springBone.UpdateSpring(deltaTime * slowMotionScale, new global::UnityEngine.Vector3
					{
						x = x + num6,
						y = y + num5,
						z = z + num4
					});
					bool[] array3 = boneIsAnimatedStates;
					if ((uint)num >= (uint)array3.Length)
					{
						break;
					}
					springBone.SatisfyConstraintsAndComputeRotation(deltaTime * slowMotionScale, array3[(nint)(num3 + 32L)] ? dynamicRatio : 1f);
					array = springBones;
					num++;
					num2++;
					num3++;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			springManager.SetSumOfForcesOnBone(active: true);
		}

		private void CacheIsRootBones()
		{
			global::UTJ.SpringBone[] array = springBones;
			if (array != null)
			{
				isRootBones = new bool[array.Length];
				global::UTJ.SpringBone[] array2 = springBones;
				long num = 0L;
				int num2 = -32;
				while (true)
				{
					int num3 = array2.Length;
					if (num >= num3)
					{
						return;
					}
					if ((uint)num >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					bool[] array3 = isRootBones;
					bool flag = array2[(nint)num] != null && springBones[(nint)num].name.EndsWith("_01", global::System.StringComparison.Ordinal);
					if ((uint)num >= (uint)array3.Length)
					{
						break;
					}
					array3[(nint)(num2 + 32L)] = flag;
					array2 = springBones;
					num++;
					num2++;
				}
				throw new global::System.IndexOutOfRangeException();
			}
			isRootBones = null;
		}

		private global::UnityEngine.Vector3 GetForceOnBone(global::UTJ.SpringBone springBone, float timeStep)
		{
			float weight = windParams.weight;
			float strength = windParams.strength;
			float x;
			float y;
			float z;
			if (!(weight * strength <= FullWeightThreshold))
			{
				if (windParams.period <= PeriodThreshold)
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
				}
				else
				{
					float num = phaseSpeedMultiplier;
					float num2 = currentTime;
					float period = windParams.period;
					currentTime = ((num2 + num * timeStep - period * (float)global::System.Math.Floor((num2 + num * timeStep) / period) < 0f) ? 0f : ((!(num2 + num * timeStep - period * (float)global::System.Math.Floor((num2 + num * timeStep) / period) > period)) ? (num2 + num * timeStep - period * (float)global::System.Math.Floor((num2 + num * timeStep) / period)) : period));
					global::UnityEngine.Vector3 up = transform.up;
					float spinPeriod = windParams.spinPeriod;
					float spinPeriodThreshold = SpinPeriodThreshold;
					float num3;
					float num4;
					float num5;
					if (!(global::System.Math.Abs(spinPeriod) > spinPeriodThreshold))
					{
						float z2 = up.z;
						float x2 = up.x;
						num3 = up.y;
						num4 = x2;
						num5 = z2;
					}
					else
					{
						float num6 = spinTime;
						float spinPeriod2 = windParams.spinPeriod;
						spinTime = ((num * timeStep + num6 - spinPeriod2 * (float)global::System.Math.Floor((num * timeStep + num6) / spinPeriod2) < 0f) ? 0f : ((!(num * timeStep + num6 - spinPeriod2 * (float)global::System.Math.Floor((num * timeStep + num6) / spinPeriod2) > spinPeriod2)) ? (num * timeStep + num6 - spinPeriod2 * (float)global::System.Math.Floor((num * timeStep + num6) / spinPeriod2)) : spinPeriod2));
						float num7 = global::ReSekai.Decompiler.NativeImports.cosf(((num * timeStep + num6 - spinPeriod2 * (float)global::System.Math.Floor((num * timeStep + num6) / spinPeriod2) < 0f) ? 0f : ((!(num * timeStep + num6 - spinPeriod2 * (float)global::System.Math.Floor((num * timeStep + num6) / spinPeriod2) > spinPeriod2)) ? (num * timeStep + num6 - spinPeriod2 * (float)global::System.Math.Floor((num * timeStep + num6) / spinPeriod2)) : spinPeriod2)) * ((float)3.141592653589793 * 2f) / spinPeriod2);
						global::UnityEngine.Vector3 right = transform.right;
						float num8 = global::ReSekai.Decompiler.NativeImports.sinf(((num * timeStep + num6 - spinPeriod2 * (float)global::System.Math.Floor((num * timeStep + num6) / spinPeriod2) < 0f) ? 0f : ((!(num * timeStep + num6 - spinPeriod2 * (float)global::System.Math.Floor((num * timeStep + num6) / spinPeriod2) > spinPeriod2)) ? (num * timeStep + num6 - spinPeriod2 * (float)global::System.Math.Floor((num * timeStep + num6) / spinPeriod2)) : spinPeriod2)) * ((float)3.141592653589793 * 2f) / spinPeriod2);
						global::UnityEngine.Vector3 up2 = transform.up;
						float num9 = num7 * right.z + num8 * up2.z;
						float num10 = num7 * right.x + num8 * up2.x;
						num3 = num7 * right.y + num8 * up2.y;
						num4 = num10;
						num5 = num9;
					}
					float amplitude = windParams.amplitude;
					float peakDistance = windParams.peakDistance;
					float minPeakDistance = MinPeakDistance;
					global::UnityEngine.Vector3 vector = transform.InverseTransformPoint(springBone.transform.position);
					float num11 = global::ReSekai.Decompiler.NativeImports.sinf((float)3.141592653589793 * 2f / ((!(peakDistance > minPeakDistance)) ? minPeakDistance : peakDistance) * vector.x);
					float num12 = global::ReSekai.Decompiler.NativeImports.cosf((float)3.141592653589793 * 2f / ((!(peakDistance > minPeakDistance)) ? minPeakDistance : peakDistance) * vector.z);
					float num13 = global::ReSekai.Decompiler.NativeImports.sinf(((num2 + num * timeStep - period * (float)global::System.Math.Floor((num2 + num * timeStep) / period) < 0f) ? 0f : ((!(num2 + num * timeStep - period * (float)global::System.Math.Floor((num2 + num * timeStep) / period) > period)) ? (num2 + num * timeStep - period * (float)global::System.Math.Floor((num2 + num * timeStep) / period)) : period)) * ((float)3.141592653589793 * 2f) / period + (num11 + num12));
					global::UnityEngine.Vector3 forward = transform.forward;
					float num16;
					float num17;
					float num18;
					if ((float)global::System.Math.Sqrt((num5 * amplitude * num13 + forward.z) * (num5 * amplitude * num13 + forward.z) + ((num4 * amplitude * num13 + forward.x) * (num4 * amplitude * num13 + forward.x) + (num3 * amplitude * num13 + forward.y) * (num3 * amplitude * num13 + forward.y))) > 1E-05f)
					{
						float num14 = (num4 * amplitude * num13 + forward.x) / (float)global::System.Math.Sqrt((num5 * amplitude * num13 + forward.z) * (num5 * amplitude * num13 + forward.z) + ((num4 * amplitude * num13 + forward.x) * (num4 * amplitude * num13 + forward.x) + (num3 * amplitude * num13 + forward.y) * (num3 * amplitude * num13 + forward.y)));
						float num15 = (num3 * amplitude * num13 + forward.y) / (float)global::System.Math.Sqrt((num5 * amplitude * num13 + forward.z) * (num5 * amplitude * num13 + forward.z) + ((num4 * amplitude * num13 + forward.x) * (num4 * amplitude * num13 + forward.x) + (num3 * amplitude * num13 + forward.y) * (num3 * amplitude * num13 + forward.y)));
						num16 = (num5 * amplitude * num13 + forward.z) / (float)global::System.Math.Sqrt((num5 * amplitude * num13 + forward.z) * (num5 * amplitude * num13 + forward.z) + ((num4 * amplitude * num13 + forward.x) * (num4 * amplitude * num13 + forward.x) + (num3 * amplitude * num13 + forward.y) * (num3 * amplitude * num13 + forward.y)));
						num17 = num15;
						num18 = num14;
					}
					else
					{
						num18 = global::UnityEngine.Vector3.zero.x;
						num17 = global::UnityEngine.Vector3.zero.y;
						num16 = global::UnityEngine.Vector3.zero.z;
					}
					float additionalWindAngle = windParams.additionalWindAngle;
					global::UnityEngine.Vector3 vector2 = global::UnityEngine.Quaternion.Euler(0f, additionalWindAngle, 0f) * global::UnityEngine.Vector3.forward;
					float weight2 = windParams.weight;
					float additionalWindStrength = windParams.additionalWindStrength;
					float num21;
					float num22;
					float num23;
					if ((float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)) > 1E-05f)
					{
						float num19 = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
						float num20 = vector2.y / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
						num21 = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
						num22 = num20;
						num23 = num19;
					}
					else
					{
						num23 = global::UnityEngine.Vector3.zero.x;
						num22 = global::UnityEngine.Vector3.zero.y;
						num21 = global::UnityEngine.Vector3.zero.z;
					}
					float windInfluence = springBone.windInfluence;
					x = (weight * strength * num18 + weight2 * additionalWindStrength * num23) * windInfluence;
					y = (weight * strength * num17 + weight2 * additionalWindStrength * num22) * windInfluence;
					z = windInfluence * (weight * strength * num16 + weight2 * additionalWindStrength * num21);
				}
			}
			else
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		private void UpdatePhaseSpeedMultiplier(float timeStep)
		{
			float periodRandomness = windParams.periodRandomness;
			float num;
			if (periodRandomness <= 0f)
			{
				num = 1f;
			}
			else
			{
				float num2 = noisePhase3;
				float num3 = noisePhase1;
				float num4 = noisePhase2;
				float num5 = timeStep * ((float)3.141592653589793 / 2f) + num3 - (float)global::System.Math.Floor((timeStep * ((float)3.141592653589793 / 2f) + num3) / ((float)3.141592653589793 * 2f)) * ((float)3.141592653589793 * 2f);
				float num6 = (float)3.141592653589793 * 2f;
				float num7 = num5;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				noisePhase1 = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7)))))) & ~((timeStep * ((float)3.141592653589793 / 2f) + num3 - (float)global::System.Math.Floor((timeStep * ((float)3.141592653589793 / 2f) + num3) / ((float)3.141592653589793 * 2f)) * ((float)3.141592653589793 * 2f) < 0f) ? (-1) : 0));
				float num10 = timeStep * ((float)3.141592653589793 / 2f) * 2.3f + num4 - (float)global::System.Math.Floor((timeStep * ((float)3.141592653589793 / 2f) * 2.3f + num4) / ((float)3.141592653589793 * 2f)) * ((float)3.141592653589793 * 2f);
				float num11 = (float)3.141592653589793 * 2f;
				float num12 = num10;
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				noisePhase2 = global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12)))))) & ~((timeStep * ((float)3.141592653589793 / 2f) * 2.3f + num4 - (float)global::System.Math.Floor((timeStep * ((float)3.141592653589793 / 2f) * 2.3f + num4) / ((float)3.141592653589793 * 2f)) * ((float)3.141592653589793 * 2f) < 0f) ? (-1) : 0));
				float num20;
				if (!(timeStep * ((float)3.141592653589793 / 2f) * 4.9f + num2 - (float)global::System.Math.Floor((timeStep * ((float)3.141592653589793 / 2f) * 4.9f + num2) / ((float)3.141592653589793 * 2f)) * ((float)3.141592653589793 * 2f) < 0f))
				{
					float num15 = timeStep * ((float)3.141592653589793 / 2f) * 4.9f + num2 - (float)global::System.Math.Floor((timeStep * ((float)3.141592653589793 / 2f) * 4.9f + num2) / ((float)3.141592653589793 * 2f)) * ((float)3.141592653589793 * 2f);
					float num16 = (float)3.141592653589793 * 2f;
					float num17 = num15;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
				}
				else
				{
					num20 = 0f;
				}
				noisePhase3 = num20;
				float num21 = timeStep * ((float)3.141592653589793 / 2f) + num3 - (float)global::System.Math.Floor((timeStep * ((float)3.141592653589793 / 2f) + num3) / ((float)3.141592653589793 * 2f)) * ((float)3.141592653589793 * 2f);
				float num22 = (float)3.141592653589793 * 2f;
				float num23 = num21;
				uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
				uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
				float num26 = global::ReSekai.Decompiler.NativeImports.sinf(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 < num22)) ? num22 : num23)))))) & ~((timeStep * ((float)3.141592653589793 / 2f) + num3 - (float)global::System.Math.Floor((timeStep * ((float)3.141592653589793 / 2f) + num3) / ((float)3.141592653589793 * 2f)) * ((float)3.141592653589793 * 2f) < 0f) ? (-1) : 0)));
				float num27 = timeStep * ((float)3.141592653589793 / 2f) * 2.3f + num4 - (float)global::System.Math.Floor((timeStep * ((float)3.141592653589793 / 2f) * 2.3f + num4) / ((float)3.141592653589793 * 2f)) * ((float)3.141592653589793 * 2f);
				float num28 = (float)3.141592653589793 * 2f;
				float num29 = num27;
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
				uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				float num32 = global::ReSekai.Decompiler.NativeImports.sinf(global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(num29 < num28)) ? num28 : num29)))))) & ~((timeStep * ((float)3.141592653589793 / 2f) * 2.3f + num4 - (float)global::System.Math.Floor((timeStep * ((float)3.141592653589793 / 2f) * 2.3f + num4) / ((float)3.141592653589793 * 2f)) * ((float)3.141592653589793 * 2f) < 0f) ? (-1) : 0)) + 1.7f);
				float num38;
				if (!(timeStep * ((float)3.141592653589793 / 2f) * 4.9f + num2 - (float)global::System.Math.Floor((timeStep * ((float)3.141592653589793 / 2f) * 4.9f + num2) / ((float)3.141592653589793 * 2f)) * ((float)3.141592653589793 * 2f) < 0f))
				{
					float num33 = timeStep * ((float)3.141592653589793 / 2f) * 4.9f + num2 - (float)global::System.Math.Floor((timeStep * ((float)3.141592653589793 / 2f) * 4.9f + num2) / ((float)3.141592653589793 * 2f)) * ((float)3.141592653589793 * 2f);
					float num34 = (float)3.141592653589793 * 2f;
					float num35 = num33;
					uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
					uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
					num38 = ((num35 == num34) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | num37)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : ((!(num35 < num34)) ? num34 : num35))))));
				}
				else
				{
					num38 = 0f;
				}
				num = periodRandomness * 0.75f * ((num26 + num32 * 0.5f + global::ReSekai.Decompiler.NativeImports.sinf(num38 + 4.2f) * 0.25f) / 1.75f) + 1f;
			}
			phaseSpeedMultiplier = num;
		}

		private float AddLooped(float currentValue, float deltaValue, float period)
		{
			return (currentValue + deltaValue - (float)global::System.Math.Floor((currentValue + deltaValue) / period) * period < 0f) ? 0f : ((!(currentValue + deltaValue - (float)global::System.Math.Floor((currentValue + deltaValue) / period) * period > period)) ? (currentValue + deltaValue - (float)global::System.Math.Floor((currentValue + deltaValue) / period) * period) : period);
		}

		private float GetPositionalFactor(float x, float z, float positionalMultiplier)
		{
			return global::ReSekai.Decompiler.NativeImports.sinf(x * positionalMultiplier) + global::ReSekai.Decompiler.NativeImports.cosf(z * positionalMultiplier);
		}

		private void OnDestroy()
		{
			if (springManager != null)
			{
				springManager.SetSumOfForcesOnBone(active: true);
			}
		}

		public CharacterWindVolumeProvider()
		{
			windParams.weight = 1f;
			windParams.rootBoneInfluence = 1f;
			windParams.strength = 100f;
			windParams.period = 2.8f;
			isActive = true;
			windParams.spinPeriod = 0.4f;
			windParams.periodRandomness = 0f;
			windParams.amplitude = 0.4f;
			windParams.peakDistance = 0.4f;
			windParams.additionalWindStrength = 40.6f;
			windParams.additionalWindAngle = 75f;
			phaseSpeedMultiplier = 1f;
		}
	}
}
