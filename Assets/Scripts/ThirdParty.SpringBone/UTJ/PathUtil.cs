using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace UTJ
{
	public class PathUtil
	{
		public static string NormalizePath(string path)
		{
			string text = path.Trim();
			if (global::System.IO.Path.IsPathRooted(text))
			{
				text = global::System.IO.Path.GetFullPath(text);
			}
			return text.Replace('\\', '/');
		}

		public static string CombinePath(string parent, string child)
		{
			return NormalizePath(global::System.IO.Path.Combine(parent, child));
		}

		public static string CombinePaths(global::System.Collections.Generic.IEnumerable<string> paths)
		{
			global::System.Collections.Generic.IEnumerator<string> enumerator = paths.GetEnumerator();
			string text = "";
			string path;
			try
			{
				while (true)
				{
					path = "";
					path = text;
					if (!enumerator.MoveNext())
					{
						break;
					}
					path = text;
					string current = enumerator.Current;
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
					path = text;
					text = global::System.IO.Path.Combine(text, current);
				}
				path = text;
			}
			finally
			{
				enumerator?.Dispose();
			}
			return NormalizePath(path);
		}

		public static string SystemPathToAssetPath(string inSystemPath)
		{
			return new global::System.Uri(global::UnityEngine.Application.dataPath).MakeRelativeUri(new global::System.Uri(inSystemPath)).ToString().Replace('\\', '/');
		}

		public static string AssetPathToSystemPath(string assetPath)
		{
			return CombinePath(global::System.IO.Path.GetDirectoryName(global::UnityEngine.Application.dataPath), (!assetPath.ToLowerInvariant().StartsWith("Assets".ToLowerInvariant())) ? CombinePath("Assets", assetPath) : assetPath);
		}

		public static string PathToResourcePath(string sourcePath)
		{
			string text = sourcePath.Replace('\\', '/').Trim();
			string text2 = text.ToLowerInvariant();
			int startIndex;
			if (text2.StartsWith("resources/"))
			{
				startIndex = "resources/".Length;
			}
			else
			{
				int num = text2.IndexOf("/resources/");
				if (num == -1)
				{
					return "";
				}
				startIndex = "/resources/".Length + num;
			}
			return text.Substring(startIndex);
		}

		public static global::System.Collections.Generic.IEnumerable<string> GetUniquePaths(global::System.Collections.Generic.IEnumerable<string> inputPaths)
		{
			global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
			foreach (string inputPath in inputPaths)
			{
				dictionary[inputPath.ToLowerInvariant().Replace('\\', '/')] = inputPath;
			}
			return dictionary.Values;
		}
	}
}
