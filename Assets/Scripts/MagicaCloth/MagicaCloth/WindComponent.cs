using System;
using ReSekai.Decompiler;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public abstract class WindComponent : BaseComponent
	{
		[global::UnityEngine.RangeAttribute(0f, 100f)]
		[global::UnityEngine.SerializeField]
		protected internal float main;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		protected internal float turbulence;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		protected internal float frequency;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Vector3 areaSize;

		[global::UnityEngine.SerializeField]
		protected internal float areaRadius;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(-180f, 180f)]
		protected float directionAngleX;

		[global::UnityEngine.RangeAttribute(-180f, 180f)]
		[global::UnityEngine.SerializeField]
		protected float directionAngleY;

		[global::UnityEngine.SerializeField]
		protected PhysicsManagerWindData.DirectionType directionType;

		[global::UnityEngine.SerializeField]
		protected BezierParam attenuation;

		protected int windId;

		protected RuntimeStatus status;

		public float Main
		{
			get
			{
				return main;
			}
			set
			{
				RuntimeStatus runtimeStatus = status;
				float num4;
				if (!(value < 0f))
				{
					float num = 100f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				main = num4;
				runtimeStatus.SetDirty();
			}
		}

		public float Turbulence
		{
			get
			{
				return turbulence;
			}
			set
			{
				RuntimeStatus runtimeStatus = status;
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
				turbulence = num4;
				runtimeStatus.SetDirty();
			}
		}

		public float Frequency
		{
			get
			{
				return frequency;
			}
			set
			{
				RuntimeStatus runtimeStatus = status;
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
				frequency = num4;
				runtimeStatus.SetDirty();
			}
		}

		public global::UnityEngine.Vector3 MainDirection
		{
			get
			{
				return transform.TransformDirection(GetLocalDirection());
			}
			set
			{
				global::UnityEngine.Vector3 vector = transform.InverseTransformDirection(value);
				directionAngleX = global::ReSekai.Decompiler.NativeImports.atan2f(vector.z, vector.x) * 57.29578f;
				float num = global::ReSekai.Decompiler.NativeImports.atan2f(vector.z, vector.y);
				RuntimeStatus runtimeStatus = status;
				directionAngleY = num * 57.29578f;
				runtimeStatus.SetDirty();
			}
		}

		public float DirectionAngleX
		{
			get
			{
				return directionAngleX;
			}
			set
			{
				RuntimeStatus runtimeStatus = status;
				directionAngleX = value;
				runtimeStatus.SetDirty();
			}
		}

		public float DirectionAngleY
		{
			get
			{
				return directionAngleY;
			}
			set
			{
				RuntimeStatus runtimeStatus = status;
				directionAngleY = value;
				runtimeStatus.SetDirty();
			}
		}

		public global::UnityEngine.Vector3 AreaSize
		{
			get
			{
				return areaSize;
			}
			set
			{
				global::Unity.Mathematics.float3 float5 = value;
				global::Unity.Mathematics.float3 float6 = default;
				float x = float5.x;
				float num = 0.1f;
				float num2 = x;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				float6.x = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 & num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : ((!(num2 > num)) ? num : num2))))));
				float y = float5.y;
				float num5 = 0.1f;
				float num6 = y;
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				float6.y = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : ((!(num6 > num5)) ? num5 : num6))))));
				float z = float5.z;
				float num9 = 0.1f;
				float num10 = z;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				float6.z = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10))))));
				global::UnityEngine.Vector3 vector = float6;
				RuntimeStatus runtimeStatus = status;
				areaSize = vector;
				runtimeStatus.SetDirty();
			}
		}

		public float AreaRadius
		{
			get
			{
				return areaRadius;
			}
			set
			{
				RuntimeStatus runtimeStatus = status;
				float num = 0.1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				areaRadius = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num2)) : ((!(value > num)) ? num : value))))));
				runtimeStatus.SetDirty();
			}
		}

		public PhysicsManagerWindData.DirectionType DirectionType
		{
			get
			{
				return directionType;
			}
			set
			{
				RuntimeStatus runtimeStatus = status;
				directionType = value;
				runtimeStatus.SetDirty();
			}
		}

		internal RuntimeStatus Status => status;

		public void SetAttenuation(float sval, float eval, bool useEval = true, float cval = 0f, bool useCval = false)
		{
			attenuation.SetParam(sval, eval, useEval, cval, useCval);
			status.SetDirty();
		}

		protected virtual void Reset()
		{
			ResetParams();
		}

		protected virtual void OnValidate()
		{
			global::Unity.Mathematics.float3 float5 = areaSize;
			global::Unity.Mathematics.float3 float6 = default;
			float x = float5.x;
			float num = 0.1f;
			float num2 = x;
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
			float6.x = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 & num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : ((!(num2 > num)) ? num : num2))))));
			float y = float5.y;
			float num5 = 0.1f;
			float num6 = y;
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			float6.y = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : ((!(num6 > num5)) ? num5 : num6))))));
			float z = float5.z;
			float num9 = 0.1f;
			float num10 = z;
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
			uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			float6.z = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10))))));
			global::UnityEngine.Vector3 vector = float6;
			float num13 = areaRadius;
			areaSize = vector;
			float num14 = 0.1f;
			float num15 = num13;
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			areaRadius = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 & num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num17)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num16)) : ((!(num15 > num14)) ? num14 : num15))))));
			if (global::UnityEngine.Application.isPlaying)
			{
				status.SetDirty();
			}
		}

		private void OnDidApplyAnimationProperties()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				status.SetDirty();
			}
		}

		protected virtual void Start()
		{
			Init();
		}

		internal virtual void OnEnable()
		{
			bool flag = status.SetEnable(sw: true);
			status.UpdateStatus();
		}

		internal virtual void OnDisable()
		{
			bool flag = status.SetEnable(sw: false);
			status.UpdateStatus();
		}

		protected virtual void OnDestroy()
		{
			OnDispose();
			status.SetDispose();
		}

		protected virtual void Update()
		{
			if (status.IsInitSuccess)
			{
				bool flag = VerifyData();
				bool flag2 = status.SetRuntimeError(!flag);
				bool flag3 = status.UpdateStatus();
				if (status.IsActive)
				{
					OnUpdate();
				}
			}
		}

		private void Init()
		{
			status.UpdateStatusAction = OnUpdateStatus;
			status.OwnerFunc = () => this;
			RuntimeStatus runtimeStatus = status;
			if (runtimeStatus.IsInitComplete || runtimeStatus.IsInitStart)
			{
				return;
			}
			runtimeStatus.SetInitStart();
			if (VerifyData())
			{
				OnInit();
				if (!status.IsInitError)
				{
					status.SetInitComplete();
					status.UpdateStatus();
				}
			}
			else
			{
				status.SetInitError();
			}
		}

		protected void OnUpdateStatus()
		{
			if (status.IsActive)
			{
				OnActive();
			}
			else
			{
				OnInactive();
			}
		}

		internal virtual bool VerifyData()
		{
			return true;
		}

		protected virtual void OnInit()
		{
			CreateWind();
			if (status.IsActive)
			{
				EnableWind();
			}
		}

		protected virtual void OnDispose()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				RemoveWind();
			}
		}

		protected virtual void OnUpdate()
		{
			RuntimeStatus runtimeStatus = status;
			if (runtimeStatus.IsDirty)
			{
				runtimeStatus.ClearDirty();
				ChangeParameter();
			}
		}

		protected virtual void OnActive()
		{
			EnableWind();
		}

		protected virtual void OnInactive()
		{
			DisableWind();
		}

		protected void EnableWind()
		{
			if ((uint)windId >> 31 << 31 == 0)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Wind.SetEnable(windId, sw: true, transform);
			}
		}

		protected void DisableWind()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance() && (uint)windId >> 31 << 31 == 0)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Wind.SetEnable(windId, sw: false, transform);
			}
		}

		private void RemoveWind()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				if ((uint)windId >> 31 << 31 != 0)
				{
					windId = -1;
					return;
				}
				CreateSingleton<MagicaPhysicsManager>.Instance.Wind.RemoveWind(windId);
			}
			windId = -1;
		}

		private void CreateWind()
		{
			int num = CreateSingleton<MagicaPhysicsManager>.Instance.Wind.CreateWind(GetWindType(), GetShapeType(), GetAreaSize(), IsAddition(), main, turbulence, frequency, GetLocalDirection(), GetDirectionType(), GetAreaVolume(), GetAreaLength(), attenuation);
			RuntimeStatus runtimeStatus = status;
			windId = num;
			runtimeStatus.ClearDirty();
		}

		internal global::UnityEngine.Vector3 GetLocalDirection()
		{
			float num = directionAngleX;
			float num2 = directionAngleY;
			return global::UnityEngine.Quaternion.Euler(num, num2, 0f) * global::UnityEngine.Vector3.forward;
		}

		private void ChangeParameter()
		{
			if ((uint)windId >> 31 << 31 == 0)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Wind.SetParameter(windId, GetAreaSize(), IsAddition(), main, turbulence, frequency, GetLocalDirection(), GetAreaVolume(), GetAreaLength(), attenuation);
			}
		}

		public abstract PhysicsManagerWindData.WindType GetWindType();

		public abstract PhysicsManagerWindData.ShapeType GetShapeType();

		public abstract PhysicsManagerWindData.DirectionType GetDirectionType();

		public abstract bool IsAddition();

		public abstract global::UnityEngine.Vector3 GetAreaSize();

		public abstract float GetAreaVolume();

		public abstract float GetAreaLength();

		protected abstract void ResetParams();

		protected WindComponent()
		{
			areaSize.y = 5f;
			areaSize.z = 5f;
			main = 5f;
			turbulence = 1f;
			frequency = 1f;
			areaSize.x = 5f;
			areaRadius = 5f;
			attenuation = new BezierParam(1f, 1f, useEval: false, 0f, useCval: false);
			windId = -1;
			status = new RuntimeStatus();
		}
	}
}
