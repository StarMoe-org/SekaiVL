using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// The lives marked 收藏 on this device (user/favorites.json, live ids). A kill in the middle of a write (Android stops
	/// an app swiped away at any moment) never leaves a half file: the text goes to a .tmp file first and then replaces the
	/// old one, which stays as .bak; reading falls back to the .bak when the file is missing or broken.
	/// </summary>
	internal static class VLFavorites
	{
		private static HashSet<int> ids;

		private static string FilePath => Path.Combine(ReSekai.ReSekaiPaths.User, "favorites.json");

		private static HashSet<int> Ids => ids ?? (ids = Read(FilePath) ?? Read(FilePath + ".bak") ?? new HashSet<int>());

		internal static bool Has(int liveId) => Ids.Contains(liveId);

		internal static void Toggle(int liveId)
		{
			if (!Ids.Remove(liveId)) Ids.Add(liveId);
			try
			{
				string path = FilePath, tmp = path + ".tmp";
				Directory.CreateDirectory(Path.GetDirectoryName(path));
				File.WriteAllText(tmp, JsonConvert.SerializeObject(Ids));
				if (File.Exists(path)) File.Replace(tmp, path, path + ".bak");
				else File.Move(tmp, path);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		private static HashSet<int> Read(string path)
		{
			if (!File.Exists(path)) return null;
			try
			{
				return JsonConvert.DeserializeObject<HashSet<int>>(File.ReadAllText(path));
			}
			catch (Exception ex)
			{
				Debug.LogWarning("[SekaiVL] " + Path.GetFileName(path) + " unreadable: " + ex.Message);
				return null;
			}
		}
	}
}
