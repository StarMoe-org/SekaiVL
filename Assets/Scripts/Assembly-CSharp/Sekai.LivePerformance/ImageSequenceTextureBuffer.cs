using System;
using UnityEngine;

namespace Sekai.LivePerformance
{
	public class ImageSequenceTextureBuffer : global::UnityEngine.MonoBehaviour
	{
		private int Fps;

		private global::UnityEngine.Texture2D[] Textures;

		public void Setup(int fps, global::UnityEngine.Texture2D[] textures)
		{
			Textures = textures;
			Fps = fps;
		}

		public global::UnityEngine.Texture2D GetTexture(float time)
		{
			global::UnityEngine.Texture2D[] textures = Textures;
			int num = textures.Length;
			if (num != 0)
			{
				int fps = Fps;
				int num2;
				if ((float)fps * time == float.PositiveInfinity)
				{
					num2 = int.MinValue;
				}
				else
				{
					float num3 = (float)fps * time;
					num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				int num4 = num2;
				int num5;
				if ((float)fps * time == float.PositiveInfinity)
				{
					num5 = int.MinValue;
				}
				else
				{
					float num6 = (float)fps * time;
					num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
				}
				int num7 = num5;
				int num8 = num;
				int num9 = num7;
				if ((uint)(num4 - num8 switch
				{
					0 => 0, 
					-1 => -num9, 
					_ => num9 / num8, 
				} * num) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int num10;
				if ((float)fps * time == float.PositiveInfinity)
				{
					num10 = int.MinValue;
				}
				else
				{
					float num11 = (float)fps * time;
					num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
				}
				int num12 = num10;
				int num13;
				if ((float)fps * time == float.PositiveInfinity)
				{
					num13 = int.MinValue;
				}
				else
				{
					float num14 = (float)fps * time;
					num13 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
				}
				int num15 = num13;
				int num16 = num;
				int num17 = num15;
				return textures[num12 - num16 switch
				{
					0 => 0, 
					-1 => -num17, 
					_ => num17 / num16, 
				} * num];
			}
			return null;
		}
	}
}
