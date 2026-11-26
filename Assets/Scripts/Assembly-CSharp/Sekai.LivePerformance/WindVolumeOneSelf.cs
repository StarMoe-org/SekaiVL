using System;
using ReSekai.Decompiler;
using UTJ;
using UnityEngine;

namespace Sekai.LivePerformance
{
	public class WindVolumeOneSelf : global::UnityEngine.MonoBehaviour
	{
		private const float PI2 = (float)3.141592653589793 * 2f;

		private static readonly float MinPeakDistance = 0.0001f;

		private static readonly float FullWeightThreshold = 0.0001f;

		private static readonly float PeriodThreshold = 0.001f;

		[global::UnityEngine.SerializeField]
		public bool isActive = true;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		public float weight = 1f;

		[global::UnityEngine.SerializeField]
		public float strength = 100f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float dynamicRatio = 0.5f;

		[global::UnityEngine.SerializeField]
		public float amplitude = 0.4f;

		[global::UnityEngine.SerializeField]
		public float period = 2.8f;

		[global::UnityEngine.SerializeField]
		public float spinPeriod = 0.4f;

		[global::UnityEngine.SerializeField]
		public float peakDistance = 0.4f;

		[global::UnityEngine.SerializeField]
		public float additionalWindAngle = 75f;

		[global::UnityEngine.SerializeField]
		public float additionalWindStrength = 40.6f;

		[global::UnityEngine.SerializeField]
		public int simulationFrameRate = 60;

		private float currentTime;

		private float spinTime;

		public global::UTJ.SpringManager SpringManager { get; set; }

		private void LateUpdate()
		{
			if (SpringManager == null)
			{
				return;
			}
			global::UTJ.SpringManager springManager = SpringManager;
			if (isActive)
			{
				global::UTJ.SpringBone[] springBones = springManager.springBones;
				if (springBones == null)
				{
					return;
				}
				springManager.SetSumOfForcesOnBone(active: false);
				int num = simulationFrameRate;
				float deltaTime = ((num <= 0) ? global::UnityEngine.Time.deltaTime : (1f / (float)num));
				int num2 = springBones.Length;
				if (num2 < 1)
				{
					return;
				}
				int num3 = 0;
				long num4 = 0L;
				int num5 = -32;
				while (true)
				{
					if ((uint)num3 >= (uint)num2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UTJ.SpringManager springManager2 = SpringManager;
					if (springManager2 is null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UTJ.SpringBone springBone = springBones[(nint)num4];
					float x = springManager2.gravity.x;
					float y = springManager2.gravity.y;
					float z = springManager2.gravity.z;
					global::UnityEngine.Vector3 forceOnBone = GetForceOnBone(springBone);
					springBone.UpdateSpring(deltaTime, new global::UnityEngine.Vector3
					{
						x = x + forceOnBone.x,
						y = y + forceOnBone.y,
						z = z + forceOnBone.z
					});
					bool[] boneIsAnimatedStates = SpringManager.BoneIsAnimatedStates;
					if ((uint)num3 >= (uint)boneIsAnimatedStates.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					springBone.SatisfyConstraintsAndComputeRotation(deltaTime, (!boneIsAnimatedStates[(nint)(num5 + 32L)]) ? 1f : dynamicRatio);
					num2 = springBones.Length;
					if (num3 + 1 >= num2)
					{
						break;
					}
					num3++;
					num4++;
					num5++;
				}
			}
			else
			{
				springManager.SetSumOfForcesOnBone(active: true);
			}
		}

		private global::UnityEngine.Vector3 GetForceOnBone(global::UTJ.SpringBone springBone)
		{
			float num = weight;
			float num2 = strength;
			float x;
			float y;
			float z;
			if (!(num * num2 <= FullWeightThreshold))
			{
				if (period <= PeriodThreshold)
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
				}
				else
				{
					float deltaTime = global::UnityEngine.Time.deltaTime;
					float num3 = currentTime;
					float num4 = period;
					float num5;
					for (num5 = deltaTime + num3; num5 >= num4; num5 -= num4)
					{
					}
					currentTime = num5;
					global::UnityEngine.Vector3 up = transform.up;
					float num6 = spinPeriod;
					float num8;
					float num9;
					float num10;
					float num11;
					if (!(global::System.Math.Abs(num6) > 0.001f))
					{
						float num7 = num5 * ((float)3.141592653589793 * 2f) / num4;
						float z2 = up.z;
						float x2 = up.x;
						num8 = up.y;
						num9 = x2;
						num10 = z2;
						num11 = num7;
					}
					else
					{
						float num12;
						for (num12 = deltaTime + spinTime; num12 >= num6; num12 -= num6)
						{
						}
						spinTime = num12;
						float num13 = global::ReSekai.Decompiler.NativeImports.cosf(num12 * ((float)3.141592653589793 * 2f) / num6);
						global::UnityEngine.Vector3 right = transform.right;
						float num14 = global::ReSekai.Decompiler.NativeImports.sinf(num12 * ((float)3.141592653589793 * 2f) / num6);
						global::UnityEngine.Vector3 up2 = transform.up;
						float num15 = ((!(global::System.Math.Abs(num6) > 0.001f)) ? 0f : (num5 * ((float)3.141592653589793 * 2f) / num4));
						float num16 = num13 * right.z + num14 * up2.z;
						float num17 = num13 * right.x + num14 * up2.x;
						num8 = num13 * right.y + num14 * up2.y;
						num9 = num17;
						num10 = num16;
						num11 = num15;
					}
					float num18 = amplitude;
					float num19 = peakDistance;
					float minPeakDistance = MinPeakDistance;
					peakDistance = ((!(num19 > minPeakDistance)) ? minPeakDistance : num19);
					global::UnityEngine.Vector3 vector = transform.InverseTransformPoint(springBone.transform.position);
					float num20 = global::ReSekai.Decompiler.NativeImports.sinf(num11 + (global::ReSekai.Decompiler.NativeImports.sinf((float)3.141592653589793 * 2f / ((!(num19 > minPeakDistance)) ? minPeakDistance : num19) * vector.x) + global::ReSekai.Decompiler.NativeImports.cosf((float)3.141592653589793 * 2f / ((!(num19 > minPeakDistance)) ? minPeakDistance : num19) * vector.z)));
					global::UnityEngine.Vector3 forward = transform.forward;
					float num23;
					float num24;
					float num25;
					if ((float)global::System.Math.Sqrt((num10 * num18 * num20 + forward.z) * (num10 * num18 * num20 + forward.z) + ((num9 * num18 * num20 + forward.x) * (num9 * num18 * num20 + forward.x) + (num8 * num18 * num20 + forward.y) * (num8 * num18 * num20 + forward.y))) > 1E-05f)
					{
						float num21 = (num9 * num18 * num20 + forward.x) / (float)global::System.Math.Sqrt((num10 * num18 * num20 + forward.z) * (num10 * num18 * num20 + forward.z) + ((num9 * num18 * num20 + forward.x) * (num9 * num18 * num20 + forward.x) + (num8 * num18 * num20 + forward.y) * (num8 * num18 * num20 + forward.y)));
						float num22 = (num8 * num18 * num20 + forward.y) / (float)global::System.Math.Sqrt((num10 * num18 * num20 + forward.z) * (num10 * num18 * num20 + forward.z) + ((num9 * num18 * num20 + forward.x) * (num9 * num18 * num20 + forward.x) + (num8 * num18 * num20 + forward.y) * (num8 * num18 * num20 + forward.y)));
						num23 = (num10 * num18 * num20 + forward.z) / (float)global::System.Math.Sqrt((num10 * num18 * num20 + forward.z) * (num10 * num18 * num20 + forward.z) + ((num9 * num18 * num20 + forward.x) * (num9 * num18 * num20 + forward.x) + (num8 * num18 * num20 + forward.y) * (num8 * num18 * num20 + forward.y)));
						num24 = num22;
						num25 = num21;
					}
					else
					{
						num25 = global::UnityEngine.Vector3.zero.x;
						num24 = global::UnityEngine.Vector3.zero.y;
						num23 = global::UnityEngine.Vector3.zero.z;
					}
					float num26 = additionalWindAngle;
					global::UnityEngine.Vector3 vector2 = global::UnityEngine.Quaternion.Euler(0f, num26, 0f) * global::UnityEngine.Vector3.forward;
					float num27 = additionalWindStrength;
					float num30;
					float num31;
					float num32;
					if ((float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)) > 1E-05f)
					{
						float num28 = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
						float num29 = vector2.y / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
						num30 = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y));
						num31 = num29;
						num32 = num28;
					}
					else
					{
						num32 = global::UnityEngine.Vector3.zero.x;
						num31 = global::UnityEngine.Vector3.zero.y;
						num30 = global::UnityEngine.Vector3.zero.z;
					}
					float windInfluence = springBone.windInfluence;
					x = (num * num2 * num25 + num27 * num32) * windInfluence;
					y = (num * num2 * num24 + num27 * num31) * windInfluence;
					z = windInfluence * (num * num2 * num23 + num27 * num30);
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

		private float AddPeriodically(float currentValue, float deltaValue, float period)
		{
			float num;
			for (num = currentValue + deltaValue; num >= period; num -= period)
			{
			}
			return num;
		}

		private float GetPositionalFactor(float x, float y, float positionalMultiplier)
		{
			return global::ReSekai.Decompiler.NativeImports.sinf(x * positionalMultiplier) + global::ReSekai.Decompiler.NativeImports.cosf(y * positionalMultiplier);
		}

		private void OnDestroy()
		{
			if (SpringManager != null)
			{
				SpringManager.SetSumOfForcesOnBone(active: true);
			}
		}
	}
}
