using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace UTJ
{
	public static class CSVUtilities
	{
		private const string DefaultSeparators = ",\t";

		public static string BuildCSVItem(string source)
		{
			return BuildCSVItem(source, ",\t");
		}

		public static string BuildCSVItem(string source, string separatorCharacters)
		{
			bool flag = ("\"\r\n" + separatorCharacters).ToCharArray().Any((char token) => source.Contains(token));
			string text = source;
			if (flag)
			{
				return "\"" + text.Replace("\"", "\"\"") + "\"";
			}
			return text;
		}

		public static global::System.Collections.Generic.IList<string> ReadNextCSVRow(global::System.IO.TextReader reader)
		{
			return ReadNextCSVRow(reader, ",\t");
		}

		public static global::System.Collections.Generic.IList<string> ReadNextCSVRow(global::System.IO.TextReader reader, string separatorCharacters)
		{
			int num = reader.Peek();
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (num != -1)
			{
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				while (true)
				{
					bool flag = false;
					int num2;
					while (true)
					{
						int num5;
						if (reader.Peek() != -1)
						{
							num2 = reader.Read();
							if (flag)
							{
								if ((num2 & 0xFFFF) == 34)
								{
									int num3 = reader.Peek();
									if (num3 == -1)
									{
										flag = false;
										continue;
									}
									if ((num3 & 0xFFFF) != 34)
									{
										flag = false;
										continue;
									}
									global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append('"');
									int num4 = reader.Read();
									flag = true;
								}
								else
								{
									global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append((char)(num2 & 0xFFFF));
									flag = true;
								}
								continue;
							}
							if ((num2 & 0xFFFF) != 10)
							{
								if ((num2 & 0xFFFF) != 13)
								{
									if (separatorCharacters.Contains((char)(num2 & 0xFFFF)))
									{
										num5 = 0;
										goto IL_0339;
									}
									if ((num2 & 0xFFFF) != 34)
									{
										break;
									}
									flag = true;
									continue;
								}
								if ((reader.Peek() & 0xFFFF) == 10)
								{
									int num6 = reader.Read();
								}
							}
						}
						if (list.Count != 0)
						{
							num5 = 1;
						}
						else
						{
							if (stringBuilder.Length == 0)
							{
								return list;
							}
							num5 = 1;
						}
						IL_0339:
						list.Add(stringBuilder.ToString());
						stringBuilder.Length = 0;
						if (num5 != 0)
						{
							goto end_IL_0041;
						}
						flag = flag;
					}
					global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append((char)(num2 & 0xFFFF));
					continue;
					end_IL_0041:
					break;
				}
			}
			return list;
		}
	}
}
