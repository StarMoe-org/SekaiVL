using System;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine;

namespace MagicaCloth
{
	[global::System.SerializableAttribute]
	public class UpdateTimeManager
	{
		public enum UpdateCount
		{
			_60 = 60,
			_90_Default = 90,
			_120 = 120,
			_150 = 150,
			_180 = 180
		}

		public enum UpdateMode
		{
			UnscaledTime = 0,
			OncePerFrame = 1,
			DelayUnscaledTime = 10
		}

		public enum UpdateLocation
		{
			AfterLateUpdate,
			BeforeLateUpdate
		}

		[global::UnityEngine.SerializeField]
		private UpdateCount updatePerSeccond = UpdateCount._90_Default;

		[global::UnityEngine.SerializeField]
		private UpdateMode updateMode;

		[global::UnityEngine.SerializeField]
		private UpdateLocation updateLocation;

		private float timeScale = 1f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float futurePredictionRate = 1f;

		[global::UnityEngine.SerializeField]
		private bool updateBoneScale;

		private int fixedUpdateCount;

		public int FixedUpdateCount => fixedUpdateCount;

		public int UpdatePerSecond => (int)updatePerSeccond;

		public float UpdateIntervalTime => 1f / (float)updatePerSeccond;

		public float UpdatePower => 90f / (float)updatePerSeccond;

		public float TimeScale
		{
			get
			{
				return timeScale;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				timeScale = num4;
			}
		}

		public float DeltaTime => global::UnityEngine.Time.deltaTime;

		public float PhysicsDeltaTime => global::UnityEngine.Time.fixedDeltaTime * (float)fixedUpdateCount;

		public float AverageDeltaTime => global::UnityEngine.Time.smoothDeltaTime;

		public bool IsUnscaledUpdate
		{
			get
			{
				UpdateMode updateMode = this.updateMode;
				return (updateMode == UpdateMode.UnscaledTime) | (updateMode == UpdateMode.DelayUnscaledTime);
			}
		}

		public bool IsDelay => updateMode == UpdateMode.DelayUnscaledTime;

		public float FuturePredictionRate
		{
			get
			{
				return futurePredictionRate;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				futurePredictionRate = num4;
			}
		}

		public bool UpdateBoneScale
		{
			get
			{
				return updateBoneScale;
			}
			set
			{
				updateBoneScale = value;
			}
		}

		public int WorkerMaximumCount => global::Unity.Jobs.LowLevel.Unsafe.JobsUtility.JobWorkerMaximumCount;

		public void ResetFixedUpdateCount()
		{
			fixedUpdateCount = 0;
		}

		public void AddFixedUpdateCount()
		{
			fixedUpdateCount++;
		}

		public UpdateMode GetUpdateMode()
		{
			return updateMode;
		}

		public void SetUpdateMode(UpdateMode mode)
		{
			updateMode = mode;
		}

		public UpdateLocation GetUpdateLocation()
		{
			return updateLocation;
		}

		public void SetUpdateLocation(UpdateLocation location)
		{
			updateLocation = location;
		}

		public void SetUpdatePerSecond(UpdateCount ucount)
		{
			updatePerSeccond = ucount;
		}
	}
}
