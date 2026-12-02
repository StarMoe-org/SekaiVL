using System;
using System.Threading.Tasks;
using UnityEngine;

namespace ReSekai
{
	/// <summary>The shared download cache in a settings page: size, location, clean.</summary>
	public static class ReSekaiCacheGui
	{
		private static Task<long> size;
		private static string rootInput;
		private static string message;

		/// <summary>Size, location and a clean button; <paramref name="askClean"/> shows the app's confirmation, which then calls <see cref="CleanNow"/>.</summary>
		public static void Draw(Action askClean)
		{
			if (size == null)
			{
				size = Task.Run(() => ReSekaiCache.Size());
			}
			if (rootInput == null)
			{
				rootInput = ReSekaiCache.ConfiguredRoot;
			}

			GUILayout.Label("资源、主数据和转换后的文件，本机所有 ReSekai 程序共用一份。", ReSekaiGui.Small);
			string used = size.IsCompleted ? (size.IsFaulted ? "大小未知" : $"{size.Result / (1024.0 * 1024.0 * 1024.0):F2} GB") : "正在统计…";
			GUILayout.Label($"缓存 {used}  {ReSekaiCache.Root}", ReSekaiGui.Label);
			GUILayout.Label("位置（留空为默认；所有程序下次启动时生效，原来的文件不会搬过去）", ReSekaiGui.Small);
			rootInput = GUILayout.TextField(rootInput ?? string.Empty, GUILayout.Height(36f));
			GUILayout.BeginHorizontal();
			if (ReSekaiGui.Btn("保存位置"))
			{
				Apply(rootInput);
			}
			if (ReSekaiGui.Btn("恢复默认"))
			{
				rootInput = string.Empty;
				Apply(string.Empty);
			}
			if (ReSekaiGui.Btn("清理缓存"))
			{
				askClean?.Invoke();
			}
			GUILayout.EndHorizontal();
			if (!string.IsNullOrEmpty(message))
			{
				GUILayout.Label(message, ReSekaiGui.Small);
			}
		}

		public const string ConfirmText = "清理本机所有 ReSekai 程序共用的下载缓存？用到时会重新下载。";

		/// <param name="onCleaned">The app forgets its downloads and reloads what it needs.</param>
		public static void CleanNow(Action onCleaned)
		{
			try
			{
				(long freed, int kept) = ReSekaiCache.Clean();
				message = $"已清理 {freed / (1024.0 * 1024.0):F0} MB" + (kept > 0 ? $"，{kept} 个文件正被其他程序使用，已保留" : string.Empty);
			}
			catch (Exception ex)
			{
				message = "清理失败：" + ex.Message;
			}
			size = null;
			onCleaned?.Invoke();
		}

		private static void Apply(string folder)
		{
			try
			{
				ReSekaiCache.SetRoot(folder);
				message = "已保存，重启后生效";
			}
			catch (Exception ex)
			{
				message = "保存失败：" + ex.Message;
			}
		}
	}
}
