using System;
using UnityEngine;

namespace UTJ
{
	public class HighLeg : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class TransformPair
		{
			public global::UnityEngine.Transform start;

			public global::UnityEngine.Transform end;

			public global::UnityEngine.Vector3 GetDirection()
			{
				global::UnityEngine.Vector3 position = end.position;
				global::UnityEngine.Vector3 position2 = start.position;
				float z;
				float y;
				float x;
				if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 1E-05f)
				{
					float num = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					float num2 = (position.y - position2.y) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					z = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					y = num2;
					x = num;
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
		}

		public global::UnityEngine.Transform hipPivot;

		public TransformPair[] legs;

		private void LateUpdate()
		{
			global::UnityEngine.Vector3 forward = hipPivot.forward;
			global::UnityEngine.Vector3 up = hipPivot.up;
			TransformPair[] array = legs;
			int num = array.Length;
			float num4;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				num4 = -1f;
				while (true)
				{
					global::UnityEngine.Vector3 direction = array[(nint)num2].GetDirection();
					if (forward.z * direction.z + (forward.x * direction.x + forward.y * direction.y) >= 0f)
					{
						num4 = ((!(up.z * direction.z + (up.x * direction.x + up.y * direction.y) > num4)) ? num4 : (up.z * direction.z + (up.x * direction.x + up.y * direction.y)));
					}
					if (num == num3 + 1)
					{
						break;
					}
					array = legs;
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			else
			{
				num4 = -1f;
			}
			global::UnityEngine.Vector3 position = base.transform.position;
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.Vector3 worldPosition = default;
			float num5 = up.x * num4;
			float x = forward.x;
			float num11;
			if (!(1f - num4 * num4 < 0f))
			{
				float num6 = 1f - num4 * num4;
				float num7 = 1f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				num11 = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 < num7)) ? num7 : num8))))));
			}
			else
			{
				num11 = 0f;
			}
			worldPosition.x = num5 + x * (float)global::System.Math.Sqrt(num11) + position.x;
			float num12 = up.y * num4;
			float y = forward.y;
			float num18;
			if (!(1f - num4 * num4 < 0f))
			{
				float num13 = 1f - num4 * num4;
				float num14 = 1f;
				float num15 = num13;
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
			}
			else
			{
				num18 = 0f;
			}
			worldPosition.y = num12 + y * (float)global::System.Math.Sqrt(num18) + position.y;
			float num19 = up.z * num4;
			float z = forward.z;
			float num25;
			if (!(1f - num4 * num4 < 0f))
			{
				float num20 = 1f - num4 * num4;
				float num21 = 1f;
				float num22 = num20;
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
				uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22))))));
			}
			else
			{
				num25 = 0f;
			}
			worldPosition.z = num19 + z * (float)global::System.Math.Sqrt(num25) + position.z;
			transform.LookAt(worldPosition, (!(num4 > -0.5f)) ? forward : up);
		}
	}
}
