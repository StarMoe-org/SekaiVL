using System;
using UnityEngine;

namespace MagicaCloth
{
	[global::System.SerializableAttribute]
	public class BezierParam : IDataHash
	{
		[global::UnityEngine.SerializeField]
		private float startValue;

		[global::UnityEngine.SerializeField]
		internal float endValue;

		[global::UnityEngine.SerializeField]
		internal bool useEndValue;

		[global::UnityEngine.SerializeField]
		private float curveValue;

		[global::UnityEngine.SerializeField]
		private bool useCurveValue;

		public float StartValue => startValue;

		public float EndValue
		{
			get
			{
				bool flag = useEndValue;
				float num = startValue;
				float num2 = endValue;
				return flag ? num2 : num;
			}
		}

		public float CurveValue
		{
			get
			{
				if (!useCurveValue)
				{
					return 0f;
				}
				if (!useEndValue)
				{
					return 0f;
				}
				return curveValue;
			}
		}

		public bool UseCurve
		{
			get
			{
				if (useEndValue)
				{
					return useCurveValue;
				}
				return false;
			}
		}

		public BezierParam()
		{
		}

		public BezierParam(float val)
		{
			startValue = val;
			endValue = val;
			useEndValue = false;
			curveValue = 0f;
			useCurveValue = false;
		}

		public BezierParam(float sval, float eval)
		{
			startValue = sval;
			endValue = eval;
			curveValue = 0f;
			useEndValue = true;
			useCurveValue = false;
		}

		public BezierParam(float sval, float eval, bool useEval, float cval, bool useCval)
		{
			startValue = sval;
			endValue = eval;
			useEndValue = useEval;
			curveValue = cval;
			useCurveValue = useCval;
		}

		public void SetParam(float sval, float eval, bool useEval = true, float cval = 0f, bool useCval = false)
		{
			startValue = sval;
			endValue = eval;
			curveValue = cval;
			useEndValue = useEval;
			useCurveValue = useCval;
		}

		public float Evaluate(float x)
		{
			bool flag = useEndValue;
			float num = startValue;
			float num2 = startValue;
			float num3 = endValue;
			float num9;
			if (flag)
			{
				if (useCurveValue)
				{
					float num4 = curveValue;
					if (num4 == 0f)
					{
						float num8;
						if (!(x < 0f))
						{
							float num5 = 1f;
							uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(x);
							uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
							num8 = ((x == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(x < num5)) ? num5 : x))))));
						}
						else
						{
							num8 = 0f;
						}
						num9 = num8 * ((flag ? num3 : num2) - num);
					}
					else
					{
						float num13;
						if (!(x < 0f))
						{
							float num10 = 1f;
							uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(x);
							uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
							num13 = ((x == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(x < num10)) ? num10 : x))))));
						}
						else
						{
							num13 = 0f;
						}
						float num17;
						if (!(x < 0f))
						{
							float num14 = 1f;
							uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(x);
							uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
							num17 = ((x == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(x < num14)) ? num14 : x))))));
						}
						else
						{
							num17 = 0f;
						}
						float num18 = num13 * num17 * (flag ? num3 : num2);
						float num22;
						if (!(x < 0f))
						{
							float num19 = 1f;
							uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(x);
							uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
							num22 = ((x == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(x < num19)) ? num19 : x))))));
						}
						else
						{
							num22 = 0f;
						}
						float num23 = 1f - num22;
						float num27;
						if (!(x < 0f))
						{
							float num24 = 1f;
							uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(x);
							uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
							num27 = ((x == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(x < num24)) ? num24 : x))))));
						}
						else
						{
							num27 = 0f;
						}
						float num28 = num23 * (1f - num27) * num;
						float num32;
						if (!(x < 0f))
						{
							float num29 = 1f;
							uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(x);
							uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
							num32 = ((x == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(x < num29)) ? num29 : x))))));
						}
						else
						{
							num32 = 0f;
						}
						float num36;
						if (!(x < 0f))
						{
							float num33 = 1f;
							uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(x);
							uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
							num36 = ((x == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : ((!(x < num33)) ? num33 : x))))));
						}
						else
						{
							num36 = 0f;
						}
						float num37 = 1f - num36;
						float num41;
						if (!(x < 0f))
						{
							float num38 = 1f;
							uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(x);
							uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
							num41 = ((x == num38) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | num40)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : ((!(x < num38)) ? num38 : x))))));
						}
						else
						{
							num41 = 0f;
						}
						num9 = num28 + num32 * (num37 + (1f - num41)) * ((flag ? num3 : num2) + (num - (flag ? num3 : num2)) * (num4 * 0.5f + 0.5f));
						num = num18;
					}
				}
				else
				{
					float num45;
					if (!(x < 0f))
					{
						float num42 = 1f;
						uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(x);
						uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
						num45 = ((x == num42) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : ((!(x < num42)) ? num42 : x))))));
					}
					else
					{
						num45 = 0f;
					}
					num9 = num45 * ((flag ? num3 : num2) - num);
				}
			}
			else
			{
				float num49;
				if (!(x < 0f))
				{
					float num46 = 1f;
					uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(x);
					uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
					num49 = ((x == num46) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | num48)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : ((!(x < num46)) ? num46 : x))))));
				}
				else
				{
					num49 = 0f;
				}
				num9 = num49 * ((flag ? num3 : num2) - num);
			}
			return num + num9;
		}

		public BezierParam AutoSetup(float startVal, float endVal, float curveVal = 0f)
		{
			bool flag;
			float num;
			bool flag2;
			if (startVal == endVal)
			{
				flag = false;
				num = 0f;
				flag2 = false;
			}
			else if (curveVal == 0f)
			{
				flag = true;
				num = 0f;
				flag2 = false;
			}
			else
			{
				float num5;
				if (!(curveVal < -1f))
				{
					float num2 = 1f;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(curveVal);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num5 = ((curveVal == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(curveVal < num2)) ? num2 : curveVal))))));
				}
				else
				{
					num5 = -1f;
				}
				flag2 = true;
				num = num5;
				flag = true;
			}
			startValue = startVal;
			endValue = endVal;
			useEndValue = flag;
			curveValue = num;
			useCurveValue = flag2;
			return this;
		}

		public int GetDataHash()
		{
			int dataHash = startValue.GetDataHash();
			return endValue.GetDataHash() + dataHash + useEndValue.GetDataHash() + curveValue.GetDataHash() + useCurveValue.GetDataHash();
		}

		public BezierParam Clone()
		{
			BezierParam bezierParam = new BezierParam();
			float num = startValue;
			float num2 = endValue;
			bezierParam.startValue = num;
			bezierParam.endValue = num2;
			bezierParam.useEndValue = useEndValue;
			bezierParam.curveValue = curveValue;
			bezierParam.useCurveValue = useCurveValue;
			return bezierParam;
		}
	}
}
