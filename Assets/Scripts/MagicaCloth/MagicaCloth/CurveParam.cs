using System;

namespace MagicaCloth
{
	public struct CurveParam
	{
		public float sval;

		public float eval;

		public float cval;

		public int useCurve;

		public CurveParam(float value)
		{
			this = default;
			this.sval = value;
			this.eval = value;
		}

		public CurveParam(float svalue, float evalue)
		{
			this = default;
			this.sval = svalue;
			this.eval = evalue;
		}

		public CurveParam(BezierParam bezier)
		{
			this = default;
			Setup(bezier);
		}

		public void Setup(BezierParam bezier)
		{
			useCurve = (bezier.UseCurve ? 1 : 0);
			sval = bezier.StartValue;
			float endValue = bezier.EndValue;
			float num = sval;
			eval = endValue;
			float curveValue = bezier.CurveValue;
			cval = endValue + (num - endValue) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(curveValue * 0.5f + 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(curveValue * 0.5f + 0.5f > 1f)) ? (curveValue * 0.5f + 0.5f) : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(curveValue * 0.5f + 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(curveValue * 0.5f + 0.5f > 1f)) ? (curveValue * 0.5f + 0.5f) : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(curveValue * 0.5f + 0.5f) & 0x7FFFFFFF) <= 2139095040u && !(curveValue * 0.5f + 0.5f > 1f)) ? (curveValue * 0.5f + 0.5f) : 1f) : 0f);
		}

		public float Evaluate(float t)
		{
			float num5;
			float num6;
			if (useCurve == 1)
			{
				float num = eval;
				float num2 = cval;
				float num3 = sval;
				float num4 = (1f - (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) : 0f)) * (1f - (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) : 0f)) * num3 + (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) : 0f) * (1f - (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) : 0f) + (1f - (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) : 0f))) * num2;
				num5 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) : 0f) * (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) : 0f) * num;
				num6 = num4;
			}
			else
			{
				num6 = sval;
				float num7 = eval;
				num5 = (((uint)(global::System.BitConverter.SingleToInt32Bits(((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) & 0x7FFFFFFF) <= 2139095040u && !((((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) < 0f)) ? (((uint)(global::System.BitConverter.SingleToInt32Bits(t) & 0x7FFFFFFF) <= 2139095040u && !(t > 1f)) ? t : 1f) : 0f) * (num7 - num6);
			}
			return num6 + num5;
		}
	}
}
