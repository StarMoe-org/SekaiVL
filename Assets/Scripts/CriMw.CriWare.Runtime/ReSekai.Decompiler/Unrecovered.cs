#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;

namespace ReSekai.Decompiler
{
	public static class Unrecovered
	{
		public static global::System.Exception Fail(ulong address)
		{
			return new global::System.InvalidOperationException("Unrecovered IL2CPP code at 0x" + address.ToString("x16"));
		}

		public static global::System.Exception TimeOut(ulong address)
		{
			return new global::System.TimeoutException("IL2CPP recovery timed out at 0x" + address.ToString("x16"));
		}

		public static T Value<T>(ulong address)
		{
			throw Fail(address);
		}

		public static void At(ulong address)
		{
			throw Fail(address);
		}

		public static ref T Ref<T>(ulong address)
		{
			throw Fail(address);
		}
	}
}

#endif
