using System;
using Sekai.Live.Model;
using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteInEditMode]
	public class CameraAdjustment : global::UnityEngine.MonoBehaviour
	{
		public enum Target
		{
			None = -1,
			Character0,
			Character1,
			Character2,
			Character3,
			Character4
		}

		private const float ADJUSTMENT_HEIGHT = 0.883f;

		[global::UnityEngine.SerializeField]
		private float defaultHeight = 1.6f;

		[global::UnityEngine.SerializeField]
		private float secondDefaultHeight;

		[global::UnityEngine.SerializeField]
		private Target target = Target.None;

		[global::UnityEngine.SerializeField]
		private Target secondTarget = Target.None;

		[global::UnityEngine.SerializeField]
		private float targetLerp;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private float[] heightArray;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private float[] heightOffsetArray;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private float[] defaultHeightOffsetArray;

		public void SetCharacterHeight(float[] heightArray, float[] heightOffsets, float[] defaultHeightOffsets)
		{
			this.heightArray = heightArray;
			heightOffsetArray = heightOffsets;
			defaultHeightOffsetArray = defaultHeightOffsets;
			target = Target.None;
			secondTarget = Target.None;
			targetLerp = 0f;
		}

		private void LateUpdate()
		{
			global::UnityEngine.Vector3 localPosition = base.transform.localPosition;
			float heightOffset = GetHeightOffset(target);
			float heightOffset2 = GetHeightOffset(secondTarget);
			float num = targetLerp;
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.Vector3 localPosition2 = new global::UnityEngine.Vector3
			{
				x = localPosition.x
			};
			float num2 = heightOffset2 - heightOffset;
			float num7;
			if (!(num < 0f))
			{
				float num3 = 1f;
				float num4 = num;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
			}
			else
			{
				num7 = 0f;
			}
			float num8 = 0f;
			float num9 = num7;
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			localPosition2.y = heightOffset + num2 * ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9))))));
			localPosition2.z = localPosition.z;
			transform.localPosition = localPosition2;
		}

		private float GetHeightOffset(Target t)
		{
			if (t == Target.None)
			{
				return 0f;
			}
			int characterIndex = GetCharacterIndex(t);
			if ((uint)characterIndex >> 31 << 31 != 0)
			{
				return 0f;
			}
			float[] array = heightArray;
			int num = array.Length;
			if (characterIndex >= num)
			{
				return 0f;
			}
			float num2;
			if (secondTarget == t)
			{
				num2 = secondDefaultHeight;
				if (num2 == 0f)
				{
					num2 = defaultHeight;
				}
			}
			else
			{
				num2 = defaultHeight;
			}
			float[] array2 = defaultHeightOffsetArray;
			if ((uint)characterIndex >= (uint)array2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)characterIndex >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float[] array3 = heightOffsetArray;
			if ((uint)characterIndex >= (uint)array3.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float num3 = array2[characterIndex];
			float num4 = array3[characterIndex];
			return array[characterIndex] * (num4 + 0.883f) - num2 * (num3 + 0.883f);
		}

		private static int GetCharacterIndex(Target t)
		{
			if (!global::Sekai.Live.Model.MusicVideoModel.IsExistInstance)
			{
				return (int)t;
			}
			global::Sekai.Live.Model.MusicVideoModel instance = global::Sekai.Live.Model.MusicVideoModel.Instance;
			if (instance.MainCharacterModel == null)
			{
				return (int)t;
			}
			if (!instance.MainCharacterModel.characterOverrideMap.TryGetValue((int)t, out var value))
			{
				return (int)t;
			}
			return (value < 0) ? ((int)t) : value;
		}
	}
}
