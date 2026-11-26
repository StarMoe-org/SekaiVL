using System;
using Cinemachine;
using UnityEngine;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.RequireComponent(typeof(global::Cinemachine.CinemachineDollyCart))]
	[global::UnityEngine.ExecuteAlways]
	public class TrolleyRotateWheels : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform trolleyFrontWheel;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform trolleyBackWheel;

		[global::UnityEngine.SerializeField]
		private float _minRotate;

		[global::UnityEngine.SerializeField]
		private float _maxRotate = 360f;

		private global::Cinemachine.CinemachineDollyCart _dollyCart;

		private void Start()
		{
			_dollyCart = GetComponent<global::Cinemachine.CinemachineDollyCart>();
		}

		private void LateUpdate()
		{
			if (trolleyFrontWheel == null || trolleyBackWheel == null || _dollyCart == null)
			{
				return;
			}
			global::Cinemachine.CinemachineDollyCart dollyCart = _dollyCart;
			if (dollyCart.m_PositionUnits == global::Cinemachine.CinemachinePathBase.PositionUnits.Normalized)
			{
				float position = dollyCart.m_Position;
				float minRotate = _minRotate;
				float maxRotate = _maxRotate;
				global::UnityEngine.Transform transform = trolleyFrontWheel;
				global::UnityEngine.Vector3 euler = default;
				float num = maxRotate - minRotate;
				float num6;
				if (!(position < 0f))
				{
					float num2 = 1f;
					float num3 = position;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					num6 = 0f;
				}
				euler.x = (minRotate + num * num6) * ((float)3.141592653589793 / 180f);
				transform.localRotation = global::UnityEngine.Quaternion.Euler(euler * 57.29578f);
				global::UnityEngine.Transform transform2 = trolleyBackWheel;
				global::UnityEngine.Vector3 euler2 = default;
				float num7 = maxRotate - minRotate;
				float num12;
				if (!(position < 0f))
				{
					float num8 = 1f;
					float num9 = position;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
				}
				else
				{
					num12 = 0f;
				}
				euler2.x = (minRotate + num7 * num12) * ((float)3.141592653589793 / 180f);
				transform2.localRotation = global::UnityEngine.Quaternion.Euler(euler2 * 57.29578f);
			}
		}
	}
}
