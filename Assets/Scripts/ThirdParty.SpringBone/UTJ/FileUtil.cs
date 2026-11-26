using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace UTJ
{
	public class FileUtil
	{
		public static string ReadAllText(string inFilePath, global::System.Text.Encoding inDefaultEncoding)
		{
			global::System.Text.Encoding encoding = TryToDetectEncoding(inFilePath, inDefaultEncoding);
			try
			{
				return global::System.IO.File.ReadAllText(inFilePath, encoding);
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError("ReadAllText failed\n" + inFilePath + "\n\n" + ex.ToString());
				return "";
			}
		}

		public static string ReadAllText(string inFilePath)
		{
			return ReadAllText(inFilePath, TryToDetectEncoding(inFilePath, global::System.Text.Encoding.Default));
		}

		public static string[] ReadAllLines(string inFilePath, global::System.Text.Encoding inDefaultEncoding)
		{
			string[] array = new string[0];
			global::System.Text.Encoding encoding = TryToDetectEncoding(inFilePath, inDefaultEncoding);
			try
			{
				return global::System.IO.File.ReadAllLines(inFilePath, encoding);
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError("ReadAllLines failed\n" + inFilePath + "\n\n" + ex.ToString());
				return new string[0];
			}
		}

		public static string[] ReadAllLines(string inFilePath)
		{
			return ReadAllLines(inFilePath, TryToDetectEncoding(inFilePath, global::System.Text.Encoding.Default));
		}

		public static bool WriteAllText(string filePath, string text, global::System.Text.Encoding encoding = null)
		{
			global::System.Text.Encoding encoding2 = ((encoding == null) ? new global::System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: false) : encoding);
			try
			{
				global::System.IO.File.WriteAllText(filePath, text, encoding2);
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError("保存失敗: " + filePath + "\n" + ex.ToString());
				return false;
			}
			return true;
		}

		public static global::System.Text.Encoding TryToDetectEncoding(string inFilePath, global::System.Text.Encoding inDefaultEncoding)
		{
			byte[] key = new byte[3] { 239, 187, 191 };
			byte[] array = new byte[2];
			int num = array.Length;
			array[0] = byte.MaxValue;
			array[1] = 254;
			byte[] array2 = new byte[2];
			int num2 = array2.Length;
			array2[0] = 254;
			array2[1] = byte.MaxValue;
			byte[] key2 = new byte[4] { 60, 63, 120, 109 };
			byte[] key3 = new byte[2] { 60, 0 };
			byte[] key4 = new byte[2] { 0, 60 };
			global::System.Collections.Generic.Dictionary<byte[], global::System.Text.Encoding> dictionary = new global::System.Collections.Generic.Dictionary<byte[], global::System.Text.Encoding>();
			dictionary[key] = global::System.Text.Encoding.UTF8;
			dictionary[array] = global::System.Text.Encoding.Unicode;
			dictionary[array2] = global::System.Text.Encoding.BigEndianUnicode;
			dictionary[key2] = global::System.Text.Encoding.UTF8;
			dictionary[key3] = global::System.Text.Encoding.Unicode;
			dictionary[key4] = global::System.Text.Encoding.BigEndianUnicode;
			byte[] inBuffer = ReadFirstBytesOfFile(inFilePath, 4);
			foreach (global::System.Collections.Generic.KeyValuePair<byte[], global::System.Text.Encoding> item in dictionary)
			{
				if (!CheckIfBufferStartsWithHeader(inBuffer, item.Key))
				{
					continue;
				}
				return item.Value;
			}
			return inDefaultEncoding;
		}

		public static global::System.Text.Encoding TryToDetectEncoding(string inFilePath)
		{
			return TryToDetectEncoding(inFilePath, global::System.Text.Encoding.Default);
		}

		public static void ExploreToDirectory(string directory)
		{
		}

		private static byte[] ReadFirstBytesOfFile(string inFilePath, int inNumBytesToRead)
		{
			byte[] array = new byte[inNumBytesToRead];
			int num = array.Length;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num2 = 0L;
				int num3 = -32;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)(num3 + 32L)] = 0;
					if (num2 + 1L >= num)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			global::System.IO.FileStream fileStream = default;
			try
			{
				fileStream = null;
				fileStream = null;
				fileStream = new global::System.IO.FileStream(inFilePath, global::System.IO.FileMode.Open, global::System.IO.FileAccess.Read);
				int num4 = fileStream.Read(array, 0, inNumBytesToRead);
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is object))
				{
					throw ex;
				}
				if (fileStream == null)
				{
					return array;
				}
			}
			fileStream.Dispose();
			return array;
		}

		private static bool CheckIfBufferStartsWithHeader(byte[] inBuffer, byte[] inHeader)
		{
			int num = inBuffer.Length;
			int num2 = inHeader.Length;
			if (num < num2)
			{
				return false;
			}
			if (num2 >= 1)
			{
				int num3 = 0;
				long num4 = 0L;
				byte b;
				byte b2;
				while (true)
				{
					if (num == num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					b = inBuffer[(nint)num4];
					b2 = inHeader[(nint)num4];
					if (num2 + -1 == num3)
					{
						return b == b2;
					}
					if (b != b2)
					{
						break;
					}
					num4 = (uint)(num3 + 1);
					num3++;
				}
				return b == b2;
			}
			return true;
		}
	}
}
