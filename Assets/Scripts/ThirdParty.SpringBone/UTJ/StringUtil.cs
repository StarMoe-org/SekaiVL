using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace UTJ
{
	public class StringUtil
	{
		public static bool GlobMatch(string stringToCheck, string pattern)
		{
			return new global::System.Text.RegularExpressions.Regex("^" + global::System.Text.RegularExpressions.Regex.Escape(pattern).Replace("\\*", ".*").Replace("\\?", ".") + "$", global::System.Text.RegularExpressions.RegexOptions.IgnoreCase | global::System.Text.RegularExpressions.RegexOptions.Singleline).IsMatch(stringToCheck);
		}

		public static string GlobFind(global::System.Collections.Generic.IEnumerable<string> stringsToCheck, string pattern)
		{
			global::System.Collections.Generic.IEnumerator<string> enumerator = stringsToCheck.GetEnumerator();
			string text;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					text = enumerator.Current;
					if (GlobMatch(text, pattern))
					{
						goto IL_007e;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00b4;
			}
			ex2 = null;
			IL_00b4:
			if (enumerator != null)
			{
				text = null;
				goto IL_00d6;
			}
			text = null;
			goto IL_00e5;
			IL_007e:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_00d6;
			}
			ex2 = null;
			IL_00e5:
			if (ex2 == null)
			{
				return text;
			}
			throw ex2;
			IL_00d6:
			enumerator.Dispose();
			goto IL_00e5;
		}

		public static global::System.Collections.Generic.List<string> GlobFindAll(global::System.Collections.Generic.IEnumerable<string> stringsToCheck, string pattern)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (string item in stringsToCheck)
			{
				if (GlobMatch(item, pattern))
				{
					list.Add(item);
				}
			}
			return list;
		}
	}
}
