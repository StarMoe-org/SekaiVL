using System;
using Sekai.Core;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class FogBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[CustomLabel("フォグカラー")]
		public global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[CustomLabel("開始距離")]
		public float start;

		[CustomLabel("完了距離")]
		public float end = 100f;

		[CustomLabel("フェード時間")]
		public float fadeTime = 0.5f;

		private global::Sekai.Core.SekaiGlobalSettings globalSettings;

		private global::UnityEngine.Color beginColor;

		private float beginStart;

		private float beginEnd;

		public void Setup(global::Sekai.Core.SekaiGlobalSettings globalSettings)
		{
			this.globalSettings = globalSettings;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			GetParameter(out beginColor, out beginStart, out beginEnd);
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			double time = playable.GetTime();
			float num = fadeTime;
			if (num < (float)time)
			{
				SetParameter(this.color, start, end);
				base.ProcessFrame(playable, info, playerData);
				return;
			}
			global::UnityEngine.Color color = beginColor;
			global::UnityEngine.Color color2 = this.color;
			float num2 = beginStart;
			float num3 = beginEnd;
			float num4 = start;
			float num5 = end;
			global::UnityEngine.Color color3 = default;
			float r = color.r;
			float num6 = color2.r - color.r;
			float num12;
			if (!((float)time / num < 0f))
			{
				float num7 = (float)time / num;
				float num8 = 1f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 < num8)) ? num8 : num9))))));
			}
			else
			{
				num12 = 0f;
			}
			color3.r = r + num6 * num12;
			float g = color.g;
			float num13 = color2.g - color.g;
			float num19;
			if (!((float)time / num < 0f))
			{
				float num14 = (float)time / num;
				float num15 = 1f;
				float num16 = num14;
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
			}
			else
			{
				num19 = 0f;
			}
			color3.g = g + num13 * num19;
			float b = color.b;
			float num20 = color2.b - color.b;
			float num26;
			if (!((float)time / num < 0f))
			{
				float num21 = (float)time / num;
				float num22 = 1f;
				float num23 = num21;
				uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
				uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
				num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 < num22)) ? num22 : num23))))));
			}
			else
			{
				num26 = 0f;
			}
			color3.b = b + num20 * num26;
			float a = color.a;
			float num27 = color2.a - color.a;
			float num33;
			if (!((float)time / num < 0f))
			{
				float num28 = (float)time / num;
				float num29 = 1f;
				float num30 = num28;
				uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
				uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
				num33 = ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 < num29)) ? num29 : num30))))));
			}
			else
			{
				num33 = 0f;
			}
			color3.a = a + num27 * num33;
			global::UnityEngine.Color color4 = color3;
			float num39;
			if (!((float)time / num < 0f))
			{
				float num34 = (float)time / num;
				float num35 = 1f;
				float num36 = num34;
				uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
				num39 = ((num36 == num35) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | num38)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : ((!(num36 < num35)) ? num35 : num36))))));
			}
			else
			{
				num39 = 0f;
			}
			float num40 = num2 + num39 * (num4 - num2);
			float num46;
			if (!((float)time / num < 0f))
			{
				float num41 = (float)time / num;
				float num42 = 1f;
				float num43 = num41;
				uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
				uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
				num46 = ((num43 == num42) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : ((!(num43 < num42)) ? num42 : num43))))));
			}
			else
			{
				num46 = 0f;
			}
			SetParameter(color4, num40, num3 + num46 * (num5 - num3));
			base.ProcessFrame(playable, info, playerData);
		}

		private void GetParameter(out global::UnityEngine.Color color, out float start, out float end)
		{
			float num;
			if (globalSettings == null)
			{
				color = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				};
				start = 0f;
				num = 300f;
			}
			else
			{
				color = globalSettings.FogColor;
				global::Sekai.Core.SekaiGlobalSettings sekaiGlobalSettings = globalSettings;
				start = sekaiGlobalSettings.FogStart;
				num = sekaiGlobalSettings.FogEnd;
			}
			end = num;
		}

		private void SetParameter(global::UnityEngine.Color color, float start, float end)
		{
			if (!(globalSettings == null))
			{
				globalSettings.FogColor = color;
				global::Sekai.Core.SekaiGlobalSettings sekaiGlobalSettings = globalSettings;
				sekaiGlobalSettings.FogStart = start;
				sekaiGlobalSettings.FogEnd = end;
			}
		}
	}
}
