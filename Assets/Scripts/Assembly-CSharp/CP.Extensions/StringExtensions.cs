using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using JetBrains.Annotations;

namespace CP.Extensions
{
	public static class StringExtensions
	{
		[global::JetBrains.Annotations.ContractAnnotationAttribute("value:null => true; value:notnull => false")]
		public static bool IsNullOrEmpty(this string value)
		{
			return string.IsNullOrEmpty(value);
		}

		public static T TryGetEnum<T>(this string value) where T : struct
		{
			T result;
			return (!global::System.Enum.TryParse<T>(value, out result)) ? default(T) : result;
		}

		public static TSource TryGetEnum<TSource>(this string value, TSource defaultEnum) where TSource : struct
		{
			return value.TryGetEnum(ignoreCase: false, defaultEnum);
		}

		public static TSource TryGetEnum<TSource>(this string value, bool ignoreCase, TSource defaultEnum) where TSource : struct
		{
			TSource result = default;
			if (!global::System.Enum.TryParse<TSource>(value, ignoreCase, out result))
			{
				result = defaultEnum;
			}
			return result;
		}

		public static string ChangeNonBreakingSpace(this string value)
		{
			return value?.Replace(" ", "\u00a0");
		}

		public static bool HasPlaceholder(this string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return false;
			}
			return global::System.Text.RegularExpressions.Regex.IsMatch(value, "{\\d+}");
		}

		public static global::System.Collections.Generic.IEnumerable<string> SplitBy(this string Source, global::System.Func<char, char, bool> BorderSelector)
		{
			int num = 0;
			string text2 = default;
			global::System.Func<char, char, bool> func = default;
			while (true)
			{
				int num2 = num;
				int i;
				while (true)
				{
					string text = text2;
					i = num2;
					int length = text.Length;
					if (num2 < length + -1)
					{
						if (func(text[num2], text2[i + 1]))
						{
							break;
						}
						num2 = i + 1;
						continue;
					}
					yield return text.Substring(num, length - num);
					yield break;
				}
				yield return text2.Substring(num, i - num + 1);
				num = i + 1;
			}
		}

		public static string RemoveNewlineCharacter(this string self)
		{
			return self.Replace("\r", "").Replace("\n", "");
		}

		public static string RemoveSpace(this string self)
		{
			return self?.Replace(" ", "").Replace("\u3000", "");
		}
	}
}
