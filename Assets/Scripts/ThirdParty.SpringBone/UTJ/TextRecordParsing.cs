using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace UTJ
{
	public class TextRecordParsing
	{
		public class Record
		{
			private global::System.Collections.Generic.List<string> items = new global::System.Collections.Generic.List<string>();

			public int Count => items.Count;

			public global::System.Collections.Generic.IEnumerable<string> Items => items;

			public Record(global::System.Collections.Generic.IEnumerable<string> initialItems)
			{
				items = initialItems.ToList();
			}

			public string GetString(int index)
			{
				return TextRecordParsing.GetString(items, index);
			}

			public bool GetBool(int index)
			{
				return TextRecordParsing.GetBool(items, index);
			}

			public bool TryGetInt(int index, ref int output)
			{
				return GetInt(items, index, ref output);
			}

			public bool TryGetFloat(int index, ref float output)
			{
				return GetFloat(items, index, ref output);
			}

			public bool TryGetVector3(int startIndex, ref global::UnityEngine.Vector3 output)
			{
				return GetVector3(items, startIndex, ref output);
			}

			public global::System.Collections.Generic.Queue<string> ToQueue()
			{
				return new global::System.Collections.Generic.Queue<string>(items);
			}
		}

		public const string DefaultSeparators = "\t,";

		public static global::System.Collections.Generic.IEnumerable<string> DefaultCommentPrefixes => new string[3] { "//", "#", ";" };

		public static string GetString(global::System.Collections.Generic.List<string> items, int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				if (items.Count <= index)
				{
					return "";
				}
				return items[index];
			}
			return "";
		}

		public static bool GetBool(global::System.Collections.Generic.List<string> items, int index)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			list.Add("0");
			list.Add("false");
			string text = GetString(items, index).Trim().ToLowerInvariant();
			if (text.Length >= 1)
			{
				return !list.Contains(text);
			}
			return false;
		}

		public static bool GetInt(global::System.Collections.Generic.List<string> items, int index, ref int output)
		{
			bool flag = int.TryParse(GetString(items, index), out var result);
			if (flag)
			{
				output = result;
			}
			return flag;
		}

		public static bool GetFloat(global::System.Collections.Generic.List<string> items, int index, ref float output)
		{
			bool flag = float.TryParse(GetString(items, index), out var result);
			if (flag)
			{
				output = result;
			}
			return flag;
		}

		public static bool GetVector3(global::System.Collections.Generic.List<string> items, int startIndex, ref global::UnityEngine.Vector3 output)
		{
			if ((uint)startIndex >> 31 << 31 == 0)
			{
				if (startIndex + 2 >= items.Count)
				{
					return false;
				}
				if (!float.TryParse(items[startIndex], out var result))
				{
					return false;
				}
				if (!float.TryParse(items[startIndex + 1], out var result2))
				{
					return false;
				}
				if (!float.TryParse(items[startIndex + 2], out var result3))
				{
					return false;
				}
				output = new global::UnityEngine.Vector3
				{
					x = result,
					y = result2,
					z = result3
				};
				return true;
			}
			return false;
		}

		public static global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> ParseRecordsFromReader(global::System.IO.TextReader reader, string entrySeparators = "\t,", global::System.Collections.Generic.IEnumerable<string> commentPrefixes = null)
		{
			global::System.Collections.Generic.IEnumerable<string> commentPrefixes2 = ((commentPrefixes == null) ? DefaultCommentPrefixes : commentPrefixes);
			global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> list = new global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record>();
			if (reader.Peek() != -1)
			{
				do
				{
					global::System.Collections.Generic.IEnumerable<string> enumerable = from item in CSVUtilities.ReadNextCSVRow(reader, entrySeparators)
						select item.Trim();
					if (enumerable.Any() && !LineIsCommentedOut(enumerable.First(), commentPrefixes2))
					{
						list.Add(new Record(enumerable));
					}
				}
				while (reader.Peek() != -1);
				return list;
			}
			return list;
		}

		public static global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> ParseRecordsFromFile(string sourcePath, global::System.Text.Encoding encoding, string entrySeparators = "\t,", global::System.Collections.Generic.IEnumerable<string> commentPrefixes = null)
		{
			try
			{
				using global::System.IO.StreamReader reader = new global::System.IO.StreamReader(sourcePath, encoding);
				return ParseRecordsFromReader(reader, entrySeparators, commentPrefixes);
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError("TextRecordParsing 読み込みエラー: " + sourcePath + "\n" + ex.ToString());
				return new global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record>();
			}
		}

		public static global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> ParseRecordsFromText(string sourceText, string entrySeparators = "\t,", global::System.Collections.Generic.IEnumerable<string> commentPrefixes = null)
		{
			try
			{
				using global::System.IO.StringReader reader = new global::System.IO.StringReader(sourceText);
				return ParseRecordsFromReader(reader, entrySeparators, commentPrefixes);
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError("TextRecordParsing 読み込みエラー\n" + ex.ToString());
				return new global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record>();
			}
		}

		public static global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> GetSectionRecords(global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> sourceRecords, string sectionName)
		{
			int count;
			if (string.IsNullOrEmpty(sectionName))
			{
				count = 0;
			}
			else
			{
				sectionName = "[" + sectionName.ToLowerInvariant() + "]";
				int num = sourceRecords.FindIndex((Record item) => GetString((global::System.Collections.Generic.List<string>)item.Items, 0).Trim().ToLowerInvariant() == sectionName);
				if (num == -1)
				{
					return new global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record>(0);
				}
				count = num + 1;
			}
			return sourceRecords.Skip(count).TakeWhile((Record item) => !GetString((global::System.Collections.Generic.List<string>)item.Items, 0).Trim().StartsWith("[")).ToList();
		}

		private static bool LineIsCommentedOut(string trimmedLine, global::System.Collections.Generic.IEnumerable<string> commentPrefixes)
		{
			return commentPrefixes.Any((string prefix) => prefix.Length >= 1 && trimmedLine.StartsWith(prefix));
		}
	}
}
