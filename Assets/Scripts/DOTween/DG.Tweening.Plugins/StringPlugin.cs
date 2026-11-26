using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Core;
using DG.Tweening.Plugins.Options;

namespace DG.Tweening.Plugins
{
	public class StringPlugin : global::DG.Tweening.Plugins.Core.ABSTweenPlugin<string, string, global::DG.Tweening.Plugins.Options.StringOptions>
	{
		private static readonly global::System.Text.StringBuilder _Buffer = new global::System.Text.StringBuilder();

		private static readonly global::System.Collections.Generic.List<char> _OpenedTags = new global::System.Collections.Generic.List<char>();

		public override void SetFrom(global::DG.Tweening.Core.TweenerCore<string, string, global::DG.Tweening.Plugins.Options.StringOptions> t, bool isRelative)
		{
			global::DG.Tweening.Core.DOGetter<string> getter = t.getter;
			string endValue = t.endValue;
			t.endValue = getter();
			t.startValue = endValue;
			t.setter(t.startValue);
		}

		public override void Reset(global::DG.Tweening.Core.TweenerCore<string, string, global::DG.Tweening.Plugins.Options.StringOptions> t)
		{
			t.changeValue = null;
			t.endValue = null;
			t.startValue = null;
		}

		public override string ConvertToStartValue(global::DG.Tweening.Core.TweenerCore<string, string, global::DG.Tweening.Plugins.Options.StringOptions> t, string value)
		{
			return value;
		}

		public override void SetRelativeEndValue(global::DG.Tweening.Core.TweenerCore<string, string, global::DG.Tweening.Plugins.Options.StringOptions> t)
		{
		}

		public override void SetChangeValue(global::DG.Tweening.Core.TweenerCore<string, string, global::DG.Tweening.Plugins.Options.StringOptions> t)
		{
			t.changeValue = t.endValue;
			int length = global::System.Text.RegularExpressions.Regex.Replace(t.startValue, "<[^>]*>", "").Length;
			string changeValue = t.changeValue;
			t.plugOptions.startValueStrippedLength = length;
			int length2 = global::System.Text.RegularExpressions.Regex.Replace(changeValue, "<[^>]*>", "").Length;
			t.plugOptions.changeValueStrippedLength = length2;
		}

		public override float GetSpeedBasedDuration(global::DG.Tweening.Plugins.Options.StringOptions options, float unitsXSecond, string changeValue)
		{
			int num = (options.richTextEnabled ? options.changeValueStrippedLength : changeValue.Length);
			return (!((float)num / unitsXSecond < 0f)) ? ((float)num / unitsXSecond) : (-((float)num / unitsXSecond));
		}

		public override void EvaluateAndApply(global::DG.Tweening.Plugins.Options.StringOptions options, global::DG.Tweening.Tween t, bool isRelative, global::DG.Tweening.Core.DOGetter<string> getter, global::DG.Tweening.Core.DOSetter<string> setter, float elapsed, string startValue, string changeValue, float duration, bool usingInversePosition, global::DG.Tweening.Core.Enums.UpdateNotice updateNotice)
		{
			global::System.Text.StringBuilder buffer = _Buffer;
			global::System.Text.StringBuilder stringBuilder = buffer.Remove(0, buffer.Length);
			string text;
			if (!isRelative)
			{
				text = startValue;
			}
			else if (t.loopType != global::DG.Tweening.LoopType.Incremental)
			{
				text = startValue;
			}
			else
			{
				bool isComplete = t.isComplete;
				int completedLoops = t.completedLoops;
				if (completedLoops - (isComplete ? 1 : 0) < 1)
				{
					text = startValue;
				}
				else
				{
					global::System.Text.StringBuilder stringBuilder2 = _Buffer.Append(startValue);
					int num = completedLoops - (isComplete ? 1 : 0);
					global::System.Text.StringBuilder buffer2;
					while (true)
					{
						buffer2 = _Buffer;
						if (num == 0)
						{
							break;
						}
						global::System.Text.StringBuilder stringBuilder3 = buffer2.Append(changeValue);
						num += -1;
					}
					text = buffer2.ToString();
					global::System.Text.StringBuilder buffer3 = _Buffer;
					global::System.Text.StringBuilder stringBuilder4 = buffer3.Remove(0, buffer3.Length);
				}
			}
			int num2;
			int num3;
			float num4;
			if (!options.richTextEnabled)
			{
				global::DG.Tweening.Ease easeType = t.easeType;
				global::DG.Tweening.EaseFunction customEase = t.customEase;
				float easeOvershootOrAmplitude = t.easeOvershootOrAmplitude;
				float easePeriod = t.easePeriod;
				num2 = text.Length;
				num3 = changeValue.Length;
				num4 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(easeType, customEase, elapsed, duration, easeOvershootOrAmplitude, easePeriod);
			}
			else
			{
				num4 = global::DG.Tweening.Core.Easing.EaseManager.Evaluate(t.easeType, t.customEase, elapsed, duration, t.easeOvershootOrAmplitude, t.easePeriod);
				int changeValueStrippedLength = options.changeValueStrippedLength;
				num2 = options.startValueStrippedLength;
				num3 = changeValueStrippedLength;
			}
			double num7;
			if (!(num4 * (float)num3 >= 0f))
			{
				if ((((double)(num4 * (float)num3) != global::System.Math.Truncate(num4 * (float)num3)) ? ((double)(num4 * (float)num3) - global::System.Math.Truncate(num4 * (float)num3)) : (((double)(num4 * (float)num3) == 0.0) ? ((double)(num4 * (float)num3)) : ((!((double)(num4 * (float)num3) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num5 = -1.0;
					double num6 = global::System.Math.Truncate(num4 * (float)num3);
					num7 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4 * (float)num3) + num5) : global::System.Math.Truncate(num4 * (float)num3));
				}
				else
				{
					num7 = global::System.Math.Ceiling((double)(num4 * (float)num3) + -0.5);
				}
			}
			else if ((((double)(num4 * (float)num3) != global::System.Math.Truncate(num4 * (float)num3)) ? ((double)(num4 * (float)num3) - global::System.Math.Truncate(num4 * (float)num3)) : (((double)(num4 * (float)num3) == 0.0) ? ((double)(num4 * (float)num3)) : ((!((double)(num4 * (float)num3) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num5 = 1.0;
				double num8 = global::System.Math.Truncate(num4 * (float)num3);
				num7 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num4 * (float)num3) + num5) : global::System.Math.Truncate(num4 * (float)num3));
			}
			else
			{
				num7 = global::System.Math.Floor((double)(num4 * (float)num3) + 0.5);
			}
			global::System.Text.StringBuilder stringBuilder6;
			char[] chars;
			string pNewValue;
			if (isRelative)
			{
				global::System.Text.StringBuilder stringBuilder5 = _Buffer.Append(text);
				int num9;
				if (num7 == double.PositiveInfinity)
				{
					num9 = int.MinValue;
				}
				else
				{
					double num10 = num7;
					num9 = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
				}
				int length;
				if (num9 > num3)
				{
					length = num3;
				}
				else
				{
					int num11;
					if (num7 == double.PositiveInfinity)
					{
						num11 = int.MinValue;
					}
					else
					{
						double num12 = num7;
						num11 = ((num12 == num12) ? ((!(num12 < 2147483648.0)) ? int.MaxValue : ((num12 > -2147483648.0) ? ((int)num12) : int.MinValue)) : 0);
					}
					int num13 = num11;
					int num14;
					if (num7 == double.PositiveInfinity)
					{
						num14 = 1;
					}
					else
					{
						double num15 = num7;
						num14 = (((uint)((num15 == num15) ? ((!(num15 < 2147483648.0)) ? int.MaxValue : ((num15 > -2147483648.0) ? ((int)num15) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
					}
					length = num13 & ~((byte)num14 << 31 >> 31);
				}
				stringBuilder6 = Append(changeValue, 0, length, options.richTextEnabled);
				if (options.scrambleMode != global::DG.Tweening.ScrambleMode.None)
				{
					chars = ScrambledCharsToUse(options);
					goto IL_0b65;
				}
				pNewValue = stringBuilder6.ToString();
			}
			else
			{
				if (options.scrambleMode != global::DG.Tweening.ScrambleMode.None)
				{
					int num16;
					if (num7 == double.PositiveInfinity)
					{
						num16 = int.MinValue;
					}
					else
					{
						double num17 = num7;
						num16 = ((num17 == num17) ? ((!(num17 < 2147483648.0)) ? int.MaxValue : ((num17 > -2147483648.0) ? ((int)num17) : int.MinValue)) : 0);
					}
					int length2;
					if (num16 > num3)
					{
						length2 = num3;
					}
					else
					{
						int num18;
						if (num7 == double.PositiveInfinity)
						{
							num18 = int.MinValue;
						}
						else
						{
							double num19 = num7;
							num18 = ((num19 == num19) ? ((!(num19 < 2147483648.0)) ? int.MaxValue : ((num19 > -2147483648.0) ? ((int)num19) : int.MinValue)) : 0);
						}
						int num20 = num18;
						int num21;
						if (num7 == double.PositiveInfinity)
						{
							num21 = 1;
						}
						else
						{
							double num22 = num7;
							num21 = (((uint)((num22 == num22) ? ((!(num22 < 2147483648.0)) ? int.MaxValue : ((num22 > -2147483648.0) ? ((int)num22) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
						}
						length2 = num20 & ~((byte)num21 << 31 >> 31);
					}
					stringBuilder6 = Append(changeValue, 0, length2, options.richTextEnabled);
					chars = ScrambledCharsToUse(options);
					goto IL_0b65;
				}
				int num31;
				if (num2 - num3 < 1)
				{
					int num23;
					if (num7 == double.PositiveInfinity)
					{
						num23 = int.MinValue;
					}
					else
					{
						double num24 = num7;
						num23 = ((num24 == num24) ? ((!(num24 < 2147483648.0)) ? int.MaxValue : ((num24 > -2147483648.0) ? ((int)num24) : int.MinValue)) : 0);
					}
					int num25;
					if (num23 > num3)
					{
						num25 = num3;
					}
					else
					{
						int num26;
						if (num7 == double.PositiveInfinity)
						{
							num26 = int.MinValue;
						}
						else
						{
							double num27 = num7;
							num26 = ((num27 == num27) ? ((!(num27 < 2147483648.0)) ? int.MaxValue : ((num27 > -2147483648.0) ? ((int)num27) : int.MinValue)) : 0);
						}
						int num28 = num26;
						int num29;
						if (num7 == double.PositiveInfinity)
						{
							num29 = 1;
						}
						else
						{
							double num30 = num7;
							num29 = (((uint)((num30 == num30) ? ((!(num30 < 2147483648.0)) ? int.MaxValue : ((num30 > -2147483648.0) ? ((int)num30) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
						}
						num25 = num28 & ~((byte)num29 << 31 >> 31);
					}
					num31 = num25;
				}
				else
				{
					int num32;
					if (num7 == double.PositiveInfinity)
					{
						num32 = int.MinValue;
					}
					else
					{
						double num33 = num7;
						num32 = ((num33 == num33) ? ((!(num33 < 2147483648.0)) ? int.MaxValue : ((num33 > -2147483648.0) ? ((int)num33) : int.MinValue)) : 0);
					}
					int num34;
					if (num32 > num3)
					{
						num34 = num3;
					}
					else
					{
						int num35;
						if (num7 == double.PositiveInfinity)
						{
							num35 = int.MinValue;
						}
						else
						{
							double num36 = num7;
							num35 = ((num36 == num36) ? ((!(num36 < 2147483648.0)) ? int.MaxValue : ((num36 > -2147483648.0) ? ((int)num36) : int.MinValue)) : 0);
						}
						int num37 = num35;
						int num38;
						if (num7 == double.PositiveInfinity)
						{
							num38 = 1;
						}
						else
						{
							double num39 = num7;
							num38 = (((uint)((num39 == num39) ? ((!(num39 < 2147483648.0)) ? int.MaxValue : ((num39 > -2147483648.0) ? ((int)num39) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
						}
						num34 = num37 & ~((byte)num38 << 31 >> 31);
					}
					int num40;
					if ((float)num34 / (float)num3 * (float)num2 == float.PositiveInfinity)
					{
						num40 = int.MinValue;
					}
					else
					{
						int num41;
						if (num7 == double.PositiveInfinity)
						{
							num41 = int.MinValue;
						}
						else
						{
							double num42 = num7;
							num41 = ((num42 == num42) ? ((!(num42 < 2147483648.0)) ? int.MaxValue : ((num42 > -2147483648.0) ? ((int)num42) : int.MinValue)) : 0);
						}
						int num43;
						if (num41 > num3)
						{
							num43 = num3;
						}
						else
						{
							int num44;
							if (num7 == double.PositiveInfinity)
							{
								num44 = int.MinValue;
							}
							else
							{
								double num45 = num7;
								num44 = ((num45 == num45) ? ((!(num45 < 2147483648.0)) ? int.MaxValue : ((num45 > -2147483648.0) ? ((int)num45) : int.MinValue)) : 0);
							}
							int num46 = num44;
							int num47;
							if (num7 == double.PositiveInfinity)
							{
								num47 = 1;
							}
							else
							{
								double num48 = num7;
								num47 = (((uint)((num48 == num48) ? ((!(num48 < 2147483648.0)) ? int.MaxValue : ((num48 > -2147483648.0) ? ((int)num48) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
							}
							num43 = num46 & ~((byte)num47 << 31 >> 31);
						}
						float num49 = (float)num43 / (float)num3 * (float)num2;
						num40 = ((num49 == num49) ? ((!(num49 < 2.1474836E+09f)) ? int.MaxValue : ((num49 > -2.1474836E+09f) ? ((int)num49) : int.MinValue)) : 0);
					}
					num31 = num40;
				}
				int num50;
				if (num7 == double.PositiveInfinity)
				{
					num50 = int.MinValue;
				}
				else
				{
					double num51 = num7;
					num50 = ((num51 == num51) ? ((!(num51 < 2147483648.0)) ? int.MaxValue : ((num51 > -2147483648.0) ? ((int)num51) : int.MinValue)) : 0);
				}
				int length3;
				if (num50 > num3)
				{
					length3 = num3;
				}
				else
				{
					int num52;
					if (num7 == double.PositiveInfinity)
					{
						num52 = int.MinValue;
					}
					else
					{
						double num53 = num7;
						num52 = ((num53 == num53) ? ((!(num53 < 2147483648.0)) ? int.MaxValue : ((num53 > -2147483648.0) ? ((int)num53) : int.MinValue)) : 0);
					}
					int num54 = num52;
					int num55;
					if (num7 == double.PositiveInfinity)
					{
						num55 = 1;
					}
					else
					{
						double num56 = num7;
						num55 = (((uint)((num56 == num56) ? ((!(num56 < 2147483648.0)) ? int.MaxValue : ((num56 > -2147483648.0) ? ((int)num56) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
					}
					length3 = num54 & ~((byte)num55 << 31 >> 31);
				}
				global::System.Text.StringBuilder stringBuilder7 = Append(changeValue, 0, length3, options.richTextEnabled);
				int num57 = num3;
				int num58;
				if (num7 == double.PositiveInfinity)
				{
					num58 = int.MinValue;
				}
				else
				{
					double num59 = num7;
					num58 = ((num59 == num59) ? ((!(num59 < 2147483648.0)) ? int.MaxValue : ((num59 > -2147483648.0) ? ((int)num59) : int.MinValue)) : 0);
				}
				int num60;
				if (num58 > num3)
				{
					num60 = num3;
				}
				else
				{
					int num61;
					if (num7 == double.PositiveInfinity)
					{
						num61 = int.MinValue;
					}
					else
					{
						double num62 = num7;
						num61 = ((num62 == num62) ? ((!(num62 < 2147483648.0)) ? int.MaxValue : ((num62 > -2147483648.0) ? ((int)num62) : int.MinValue)) : 0);
					}
					int num63 = num61;
					int num64;
					if (num7 == double.PositiveInfinity)
					{
						num64 = 1;
					}
					else
					{
						double num65 = num7;
						num64 = (((uint)((num65 == num65) ? ((!(num65 < 2147483648.0)) ? int.MaxValue : ((num65 > -2147483648.0) ? ((int)num65) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
					}
					num60 = num63 & ~((byte)num64 << 31 >> 31);
				}
				if (num57 > num60)
				{
					int num66;
					if (num7 == double.PositiveInfinity)
					{
						num66 = int.MinValue;
					}
					else
					{
						double num67 = num7;
						num66 = ((num67 == num67) ? ((!(num67 < 2147483648.0)) ? int.MaxValue : ((num67 > -2147483648.0) ? ((int)num67) : int.MinValue)) : 0);
					}
					int num68;
					if (num66 > num3)
					{
						num68 = num3;
					}
					else
					{
						int num69;
						if (num7 == double.PositiveInfinity)
						{
							num69 = int.MinValue;
						}
						else
						{
							double num70 = num7;
							num69 = ((num70 == num70) ? ((!(num70 < 2147483648.0)) ? int.MaxValue : ((num70 > -2147483648.0) ? ((int)num70) : int.MinValue)) : 0);
						}
						int num71 = num69;
						int num72;
						if (num7 == double.PositiveInfinity)
						{
							num72 = 1;
						}
						else
						{
							double num73 = num7;
							num72 = (((uint)((num73 == num73) ? ((!(num73 < 2147483648.0)) ? int.MaxValue : ((num73 > -2147483648.0) ? ((int)num73) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
						}
						num68 = num71 & ~((byte)num72 << 31 >> 31);
					}
					if (num68 < num2)
					{
						if (this == null)
						{
							throw new global::System.NullReferenceException();
						}
						string value = text;
						int num74;
						if (num7 == double.PositiveInfinity)
						{
							num74 = int.MinValue;
						}
						else
						{
							double num75 = num7;
							num74 = ((num75 == num75) ? ((!(num75 < 2147483648.0)) ? int.MaxValue : ((num75 > -2147483648.0) ? ((int)num75) : int.MinValue)) : 0);
						}
						int startIndex;
						if (num74 > num3)
						{
							startIndex = num3;
						}
						else
						{
							int num76;
							if (num7 == double.PositiveInfinity)
							{
								num76 = int.MinValue;
							}
							else
							{
								double num77 = num7;
								num76 = ((num77 == num77) ? ((!(num77 < 2147483648.0)) ? int.MaxValue : ((num77 > -2147483648.0) ? ((int)num77) : int.MinValue)) : 0);
							}
							int num78 = num76;
							int num79;
							if (num7 == double.PositiveInfinity)
							{
								num79 = 1;
							}
							else
							{
								double num80 = num7;
								num79 = (((uint)((num80 == num80) ? ((!(num80 < 2147483648.0)) ? int.MaxValue : ((num80 > -2147483648.0) ? ((int)num80) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
							}
							startIndex = num78 & ~((byte)num79 << 31 >> 31);
						}
						int num81 = num2 - num31;
						int num82 = (byte)((options.richTextEnabled ? 1 : 0) & 1) << 31 >> 31;
						int num83;
						if (num7 == double.PositiveInfinity)
						{
							num83 = int.MinValue;
						}
						else
						{
							double num84 = num7;
							num83 = ((num84 == num84) ? ((!(num84 < 2147483648.0)) ? int.MaxValue : ((num84 > -2147483648.0) ? ((int)num84) : int.MinValue)) : 0);
						}
						int num85;
						if (num83 > num3)
						{
							num85 = num3;
						}
						else
						{
							int num86;
							if (num7 == double.PositiveInfinity)
							{
								num86 = int.MinValue;
							}
							else
							{
								double num87 = num7;
								num86 = ((num87 == num87) ? ((!(num87 < 2147483648.0)) ? int.MaxValue : ((num87 > -2147483648.0) ? ((int)num87) : int.MinValue)) : 0);
							}
							int num88 = num86;
							int num89;
							if (num7 == double.PositiveInfinity)
							{
								num89 = 1;
							}
							else
							{
								double num90 = num7;
								num89 = (((uint)((num90 == num90) ? ((!(num90 < 2147483648.0)) ? int.MaxValue : ((num90 > -2147483648.0) ? ((int)num90) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
							}
							num85 = num88 & ~((byte)num89 << 31 >> 31);
						}
						global::System.Text.StringBuilder stringBuilder8 = Append(value, startIndex, num81 + (num82 & num85), options.richTextEnabled);
					}
				}
				pNewValue = _Buffer.ToString();
			}
			goto IL_1eb1;
			IL_0b65:
			global::System.Text.StringBuilder buffer4 = stringBuilder6;
			int num91 = num3;
			int num92;
			if (num7 == double.PositiveInfinity)
			{
				num92 = int.MinValue;
			}
			else
			{
				double num93 = num7;
				num92 = ((num93 == num93) ? ((!(num93 < 2147483648.0)) ? int.MaxValue : ((num93 > -2147483648.0) ? ((int)num93) : int.MinValue)) : 0);
			}
			int num94;
			if (num92 > num3)
			{
				num94 = num3;
			}
			else
			{
				int num95;
				if (num7 == double.PositiveInfinity)
				{
					num95 = int.MinValue;
				}
				else
				{
					double num96 = num7;
					num95 = ((num96 == num96) ? ((!(num96 < 2147483648.0)) ? int.MaxValue : ((num96 > -2147483648.0) ? ((int)num96) : int.MinValue)) : 0);
				}
				int num97 = num95;
				int num98;
				if (num7 == double.PositiveInfinity)
				{
					num98 = 1;
				}
				else
				{
					double num99 = num7;
					num98 = (((uint)((num99 == num99) ? ((!(num99 < 2147483648.0)) ? int.MaxValue : ((num99 > -2147483648.0) ? ((int)num99) : int.MinValue)) : 0) >> 31 != 0) ? 1 : 0);
				}
				num94 = num97 & ~((byte)num98 << 31 >> 31);
			}
			global::System.Text.StringBuilder stringBuilder9 = buffer4.AppendScrambledChars(num91 - num94, chars);
			pNewValue = stringBuilder6.ToString();
			IL_1eb1:
			setter(pNewValue);
		}

		private global::System.Text.StringBuilder Append(string value, int startIndex, int length, bool richTextEnabled)
		{
			if (richTextEnabled)
			{
				_OpenedTags.Clear();
				int length2 = value.Length;
				int num9;
				if (length >= 1)
				{
					int num = 0;
					bool flag = false;
					int num2 = startIndex;
					int num3 = length;
					while (true)
					{
						char c = value[num];
						if (c == '<')
						{
							char c2 = value[num + 1];
							global::System.Collections.Generic.List<char> openedTags = _OpenedTags;
							if ((num >= length2 + -1) | (c2 != '/'))
							{
								openedTags.Add((char)(((c2 != '#') ? c2 : 'c') & 0xFFFF));
							}
							else
							{
								openedTags.RemoveAt(openedTags.Count + -1);
							}
							global::System.Text.RegularExpressions.Match match = global::System.Text.RegularExpressions.Regex.Match(value.Substring(num), "<.*?(>)");
							if (!match.Success)
							{
								flag = num >= length2 + -1 || c2 != '/';
							}
							else
							{
								if (!flag && num < length2 + -1 && c2 == '/')
								{
									char c3 = value[num + 1];
									char[] array;
									if (c3 != 'c')
									{
										array = new char[1] { c3 };
									}
									else
									{
										array = new char[2];
										int num4 = array.Length;
										array[0] = '#';
										if (num4 == 1)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										array[1] = 'c';
									}
									if (num + -1 >= 0)
									{
										int num5 = num;
										while (true)
										{
											if (value[num5 + -1] == '<' && value[num5] != '/' && global::System.Array.IndexOf(array, value[num5 + 1]) != -1)
											{
												global::System.Text.StringBuilder stringBuilder = _Buffer.Insert(0, value.Substring(num5 + -1, value.IndexOf('>', num5 + -1) - num5 + 2));
												break;
											}
											if (num5 + -2 < 0)
											{
												break;
											}
											num5 += -1;
										}
									}
								}
								global::System.Text.StringBuilder stringBuilder2 = _Buffer.Append(match.Value);
								int index = match.Groups[1].Index;
								int num6 = index + num;
								int num7 = index + 1 + num3;
								bool num8 = num >= length2 + -1 || c2 != '/';
								num2 = index + 1 + num2;
								flag = num8;
								num3 = num7;
								num = num6;
							}
						}
						else if (num >= num2)
						{
							global::System.Text.StringBuilder stringBuilder3 = _Buffer.Append(c);
						}
						if (num + 1 >= num3)
						{
							break;
						}
						num++;
					}
					num9 = num + 1;
				}
				else
				{
					num9 = 0;
				}
				if (_OpenedTags.Count >= 1 && num9 < length2 + -1)
				{
					while (true)
					{
						global::System.Collections.Generic.List<char> openedTags2 = _OpenedTags;
						if (openedTags2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (num9 >= length2 + -1 || openedTags2.Count <= 0)
						{
							break;
						}
						global::System.Text.RegularExpressions.Match match2 = global::System.Text.RegularExpressions.Regex.Match(value.Substring(num9), "(</).*?>");
						if (!match2.Success)
						{
							break;
						}
						char c4 = match2.Value[2];
						global::System.Collections.Generic.List<char> openedTags3 = _OpenedTags;
						if (c4 == openedTags3[openedTags3.Count + -1])
						{
							global::System.Text.StringBuilder stringBuilder4 = _Buffer.Append(match2.Value);
							global::System.Collections.Generic.List<char> openedTags4 = _OpenedTags;
							openedTags4.RemoveAt(openedTags4.Count + -1);
						}
						num9 = match2.Value.Length + num9;
					}
				}
			}
			else
			{
				global::System.Text.StringBuilder stringBuilder5 = _Buffer.Append(value, startIndex, length);
			}
			return _Buffer;
		}

		private char[] ScrambledCharsToUse(global::DG.Tweening.Plugins.Options.StringOptions options)
		{
			if ((uint)(options.scrambleMode + -2) <= 3u)
			{
				return (options.scrambleMode + -2) switch
				{
					global::DG.Tweening.ScrambleMode.Lowercase => options.scrambledChars, 
					global::DG.Tweening.ScrambleMode.Uppercase => StringPluginExtensions.ScrambledCharsNumerals, 
					global::DG.Tweening.ScrambleMode.All => StringPluginExtensions.ScrambledCharsLowercase, 
					_ => StringPluginExtensions.ScrambledCharsUppercase, 
				};
			}
			return StringPluginExtensions.ScrambledCharsAll;
		}
	}
}
