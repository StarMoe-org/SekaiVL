using System;
using System.Text;

namespace MagicaCloth
{
	public class StaticStringBuilder
	{
		private static global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder(1024);

		public static global::System.Text.StringBuilder Instance => stringBuilder;

		public static void Clear()
		{
			stringBuilder.Length = 0;
		}

		public static global::System.Text.StringBuilder Append(params object[] args)
		{
			long num = 0L;
			global::System.Text.StringBuilder stringBuilder;
			while (true)
			{
				int num2 = args.Length;
				stringBuilder = StaticStringBuilder.stringBuilder;
				if (num >= num2)
				{
					break;
				}
				if ((uint)num >= (uint)args.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (stringBuilder == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(args[(nint)num]);
				num++;
			}
			return stringBuilder;
		}

		public static global::System.Text.StringBuilder AppendLine(params object[] args)
		{
			long num = 0L;
			global::System.Text.StringBuilder stringBuilder;
			while (true)
			{
				int num2 = args.Length;
				stringBuilder = StaticStringBuilder.stringBuilder;
				if (num >= num2)
				{
					break;
				}
				if ((uint)num >= (uint)args.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (stringBuilder == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(args[(nint)num]);
				num++;
			}
			global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append("\n");
			return StaticStringBuilder.stringBuilder;
		}

		public static global::System.Text.StringBuilder AppendLine()
		{
			global::System.Text.StringBuilder stringBuilder = StaticStringBuilder.stringBuilder.Append("\n");
			return StaticStringBuilder.stringBuilder;
		}

		public static string AppendToString(params object[] args)
		{
			StaticStringBuilder.stringBuilder.Length = 0;
			long num = 0L;
			global::System.Text.StringBuilder stringBuilder;
			while (true)
			{
				int num2 = args.Length;
				stringBuilder = StaticStringBuilder.stringBuilder;
				if (num >= num2)
				{
					break;
				}
				if ((uint)num >= (uint)args.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (stringBuilder == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(args[(nint)num]);
				num++;
			}
			return stringBuilder.ToString();
		}

		public new static string ToString()
		{
			return stringBuilder.ToString();
		}
	}
}
