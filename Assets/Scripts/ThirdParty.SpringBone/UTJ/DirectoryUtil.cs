using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace UTJ
{
	public class DirectoryUtil
	{
		public static string[] GetDirectories(string path, string searchPattern = "*")
		{
			string[] directories;
			try
			{
				directories = global::System.IO.Directory.GetDirectories(path, searchPattern);
			}
			catch (global::System.Exception ex)
			{
				string text;
				string text2;
				if (ex is global::System.IO.DirectoryNotFoundException)
				{
					text = ex.ToString();
					text2 = "\nディレクトリーが見つかりません\n\n";
				}
				else if (ex is global::System.IO.PathTooLongException)
				{
					text = ex.ToString();
					text2 = "\nパスが長すぎます\n\n";
				}
				else if (ex is global::System.IO.IOException)
				{
					text = ex.ToString();
					text2 = "\nディレクトリーにアクセスできませんでした\n\n";
				}
				else
				{
					if (!(ex is global::System.UnauthorizedAccessException))
					{
						throw ex;
					}
					text = ex.ToString();
					text2 = "\nディレクトリーにアクセスする権限がありません\n\n";
				}
				global::UnityEngine.Debug.LogError(path + text2 + text);
				return new string[0];
			}
			if (directories == null)
			{
				return new string[0];
			}
			return directories;
		}

		public static global::System.Collections.Generic.IEnumerable<string> GetFilesRecursively(string path, string searchPattern = "*.*")
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			GetFilesRecursively(path, searchPattern, list);
			return list;
		}

		public static void GetFilesRecursively(string path, string searchPattern, global::System.Collections.Generic.List<string> files)
		{
			files.AddRange(GetFiles(path, searchPattern));
			string[] directories = GetDirectories(path);
			if (directories.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				GetFilesRecursively(directories[(nint)num], searchPattern, files);
				if (num + 1L >= directories.Length)
				{
					break;
				}
				num++;
			}
		}

		public static string[] GetFiles(string path, string searchPattern = "*.*")
		{
			string[] files;
			try
			{
				files = global::System.IO.Directory.GetFiles(path, searchPattern);
			}
			catch (global::System.Exception ex)
			{
				string text;
				string text2;
				if (ex is global::System.IO.DirectoryNotFoundException)
				{
					text = ex.ToString();
					text2 = "\nディレクトリーが見つかりません\n\n";
				}
				else if (ex is global::System.IO.PathTooLongException)
				{
					text = ex.ToString();
					text2 = "\nパスが長すぎます\n\n";
				}
				else if (ex is global::System.IO.IOException)
				{
					text = ex.ToString();
					text2 = "\nディレクトリーにアクセスできませんでした\n\n";
				}
				else
				{
					if (!(ex is global::System.UnauthorizedAccessException))
					{
						throw ex;
					}
					text = ex.ToString();
					text2 = "\nディレクトリーにアクセスする権限がありません\n\n";
				}
				global::UnityEngine.Debug.LogError(path + text2 + text);
				return new string[0];
			}
			if (files == null)
			{
				return new string[0];
			}
			return files;
		}

		public static bool TryToCreateDirectory(string directoryName)
		{
			string text = PathUtil.NormalizePath(directoryName);
			if (!global::System.IO.Directory.Exists(text))
			{
				try
				{
					global::System.IO.DirectoryInfo directoryInfo = global::System.IO.Directory.CreateDirectory(text);
				}
				catch (global::System.Exception ex)
				{
					string text2;
					if (ex is global::System.IO.IOException)
					{
						text2 = "Path is invalid";
					}
					else if (ex is global::System.UnauthorizedAccessException)
					{
						text2 = "Access denied";
					}
					else if (ex is global::System.ArgumentException)
					{
						text2 = ((text.Length != 0) ? "Path contains invalid characters" : "Path is empty");
					}
					else
					{
						if (!(ex is global::System.NotSupportedException))
						{
							throw ex;
						}
						text2 = "Path is not supported";
					}
					global::UnityEngine.Debug.LogError("Unable to create directory: " + text + "\n" + text2);
					return false;
				}
			}
			return true;
		}
	}
}
