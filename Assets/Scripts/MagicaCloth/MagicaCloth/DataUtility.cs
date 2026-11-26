using System.Collections.Generic;

namespace MagicaCloth
{
	public static class DataUtility
	{
		public static uint PackPair(int v0, int v1)
		{
			return (uint)((v0 <= v1) ? ((v1 & 0xFFFF) | ((v0 & 0xFFFF) << 16)) : ((v0 & 0xFFFF) | ((v1 & 0xFFFF) << 16)));
		}

		public static void UnpackPair(uint pack, out int v0, out int v1)
		{
			v0 = (int)(pack >> 16);
			v1 = (int)(pack & 0xFFFF);
		}

		public static uint Pack16(int hi, int low)
		{
			return (uint)((low & 0xFFFF) | ((hi & 0xFFFF) << 16));
		}

		public static int Unpack16Hi(uint pack)
		{
			return (int)(pack >> 16);
		}

		public static int Unpack16Low(uint pack)
		{
			return (int)(pack & 0xFFFF);
		}

		public static uint Pack4_28(int hi, int low)
		{
			return (uint)((low & 0xFFFFFFF) | ((hi & 0xF) << 28));
		}

		public static int Unpack4_28Hi(uint pack)
		{
			return (int)(pack >> 28);
		}

		public static int Unpack4_28Low(uint pack)
		{
			return (int)(pack & 0xFFFFFFF);
		}

		public static uint Pack8_24(int hi, int low)
		{
			return (uint)((low & 0xFFFFFF) | ((hi & 0xFF) << 24));
		}

		public static int Unpack8_24Hi(uint pack)
		{
			return (int)((pack >> 24) & 0xF);
		}

		public static int Unpack8_24Low(uint pack)
		{
			return (int)(pack & 0xFFFFFF);
		}

		public static ulong Pack32(int hi, int low)
		{
			return (uint)low | ((ulong)(uint)hi << 32);
		}

		public static int Unpack32Hi(ulong pack)
		{
			return (int)(pack >> 32);
		}

		public static int Unpack32Low(ulong pack)
		{
			return (int)(pack & 0xFFFFFFFFL);
		}

		public static ulong PackTriple(int v0, int v1, int v2)
		{
			global::System.Collections.Generic.List<ulong> list = new global::System.Collections.Generic.List<ulong>();
			list.Add((ulong)v0);
			int count = list.Count;
			list.Add((ulong)v1);
			int count2 = list.Count;
			list.Add((ulong)v2);
			list.Sort();
			ulong num = list[0];
			return ((list[1] & 0xFFFFFFFFFFFFL) << 16) | ((num & 0xFFFFFFFFL) << 32) | list[2];
		}

		public static void UnpackTriple(ulong pack, out int v0, out int v1, out int v2)
		{
			v0 = (int)((pack >> 32) & 0xFFFFL);
			v1 = (int)((pack >> 16) & 0xFFFFL);
			v2 = (int)(pack & 0xFFFFL);
		}

		public static ulong PackQuater(int v0, int v1, int v2, int v3)
		{
			global::System.Collections.Generic.List<ulong> list = new global::System.Collections.Generic.List<ulong>();
			list.Add((ulong)v0);
			int count = list.Count;
			list.Add((ulong)v1);
			int count2 = list.Count;
			list.Add((ulong)v2);
			int count3 = list.Count;
			list.Add((ulong)v3);
			list.Sort();
			ulong num = list[0];
			return ((list[1] & 0xFFFFFFFFL) << 32) | ((num & 0xFFFFL) << 48) | ((list[2] & 0xFFFFFFFFFFFFL) << 16) | list[3];
		}

		public static void UnpackQuater(ulong pack, out int v0, out int v1, out int v2, out int v3)
		{
			v0 = (int)(pack >> 48);
			v1 = (int)((pack >> 32) & 0xFFFFL);
			v2 = (int)((pack >> 16) & 0xFFFFL);
			v3 = (int)(pack & 0xFFFFL);
		}
	}
}
