using System;
using Sekai.Core;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class AmbientLightBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[CustomLabel("環境光カラー")]
		public global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		[CustomLabel("光の強さ")]
		public float intensity = 1f;

		[CustomLabel("フェード時間")]
		public float fadeTime = 0.5f;

		private global::Sekai.Core.SekaiCharacterAmbientLight characterAmbientLight;

		private global::Sekai.SekaiAmbientLight stageAmbientLight;

		private global::UnityEngine.Color beginColor;

		private float beginIntensity;

		public void Setup(global::Sekai.Core.SekaiCharacterAmbientLight characterAmbientLight)
		{
			this.characterAmbientLight = characterAmbientLight;
		}

		public void Setup(global::Sekai.SekaiAmbientLight stageAmbientLight)
		{
			this.stageAmbientLight = stageAmbientLight;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			GetParameter(out beginColor, out beginIntensity);
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			double time = playable.GetTime();
			float num = fadeTime;
			if (num < (float)time)
			{
				SetParameter(this.color, intensity);
				base.ProcessFrame(playable, info, playerData);
				return;
			}
			global::UnityEngine.Color color = beginColor;
			global::UnityEngine.Color color2 = this.color;
			float num2 = beginIntensity;
			float num3 = intensity;
			global::UnityEngine.Color color3 = default;
			float r = color.r;
			float num4 = color2.r - color.r;
			float num10;
			if (!((float)time / num < 0f))
			{
				float num5 = (float)time / num;
				float num6 = 1f;
				float num7 = num5;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7))))));
			}
			else
			{
				num10 = 0f;
			}
			color3.r = r + num4 * num10;
			float g = color.g;
			float num11 = color2.g - color.g;
			float num17;
			if (!((float)time / num < 0f))
			{
				float num12 = (float)time / num;
				float num13 = 1f;
				float num14 = num12;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				num17 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 < num13)) ? num13 : num14))))));
			}
			else
			{
				num17 = 0f;
			}
			color3.g = g + num11 * num17;
			float b = color.b;
			float num18 = color2.b - color.b;
			float num24;
			if (!((float)time / num < 0f))
			{
				float num19 = (float)time / num;
				float num20 = 1f;
				float num21 = num19;
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
				num24 = ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 < num20)) ? num20 : num21))))));
			}
			else
			{
				num24 = 0f;
			}
			color3.b = b + num18 * num24;
			float a = color.a;
			float num25 = color2.a - color.a;
			float num31;
			if (!((float)time / num < 0f))
			{
				float num26 = (float)time / num;
				float num27 = 1f;
				float num28 = num26;
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
				uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				num31 = ((num28 == num27) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | num30)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : ((!(num28 < num27)) ? num27 : num28))))));
			}
			else
			{
				num31 = 0f;
			}
			color3.a = a + num25 * num31;
			global::UnityEngine.Color color4 = color3;
			float num37;
			if (!((float)time / num < 0f))
			{
				float num32 = (float)time / num;
				float num33 = 1f;
				float num34 = num32;
				uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
				uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
				num37 = ((num34 == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | num36)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : ((!(num34 < num33)) ? num33 : num34))))));
			}
			else
			{
				num37 = 0f;
			}
			SetParameter(color4, num2 + num37 * (num3 - num2));
			base.ProcessFrame(playable, info, playerData);
		}

		private void GetParameter(out global::UnityEngine.Color color, out float intensity)
		{
			float num;
			if (characterAmbientLight != null)
			{
				color = characterAmbientLight.Color;
				num = characterAmbientLight.Intensity;
			}
			else if (stageAmbientLight != null)
			{
				color = stageAmbientLight.AmbientColor;
				num = stageAmbientLight.Intensity;
			}
			else
			{
				color = new global::UnityEngine.Color
				{
					r = 0.5f,
					g = 0.5f,
					b = 0.5f,
					a = 1f
				};
				num = 0.5f;
			}
			intensity = num;
		}

		private void SetParameter(global::UnityEngine.Color color, float intensity)
		{
			if (characterAmbientLight != null)
			{
				characterAmbientLight.Color = color;
				characterAmbientLight.Intensity = intensity;
			}
			else if (stageAmbientLight != null)
			{
				stageAmbientLight.AmbientColor = color;
				stageAmbientLight.Intensity = intensity;
			}
		}
	}
}
