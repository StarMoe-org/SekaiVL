#if UNITY_ANDROID && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace ReSekai.Decompiler
{
	public static class NativeImports
	{
		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float atan2f(float y, float x);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double acos(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float powf(float value, float power);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float acosf(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float fmodf(float value, float divisor);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern void sincosf(float value, ref float sine, ref float cosine);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern float sinf(float value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double sin(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double cos(double value);

		[global::System.Runtime.InteropServices.DllImportAttribute("libm.so", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl, ExactSpelling = true)]
		public static extern double atan2(double y, double x);
	}
}
#else
namespace ReSekai.Decompiler
{
    public static class NativeImports
    {
        public static float atan2f(float y, float x) => global::System.MathF.Atan2(y, x);
        public static double acos(double value) => global::System.Math.Acos(value);
        public static float powf(float value, float power) => global::System.MathF.Pow(value, power);
        public static float acosf(float value) => global::System.MathF.Acos(value);
        public static float fmodf(float value, float divisor) => value % divisor;
        public static void sincosf(float value, ref float sine, ref float cosine) { sine = global::System.MathF.Sin(value); cosine = global::System.MathF.Cos(value); }
        public static float sinf(float value) => global::System.MathF.Sin(value);
        public static double sin(double value) => global::System.Math.Sin(value);
        public static double cos(double value) => global::System.Math.Cos(value);
        public static double atan2(double y, double x) => global::System.Math.Atan2(y, x);
    }
}
#endif
