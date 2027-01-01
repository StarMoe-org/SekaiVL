using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ReSekai;
using G = ReSekai.ReSekaiGui;

namespace Sekai.VLPlayer
{
	/// <summary>The list of lives: search (names, numbers, songs), kinds, order and the filter (servers, units, characters).</summary>
	public partial class VLBootDashboard
	{
		// Survive the trip into a live and back, and are kept between runs.
		private const string PrefOldestFirst = "LIST_OLDEST_FIRST", PrefType = "LIST_TYPE", PrefSearch = "LIST_SEARCH";
		private const string PrefServer = "LIST_SERVER", PrefScope = "LIST_SCOPE", PrefUnit = "LIST_UNIT", PrefCharacters = "LIST_CHARACTERS";
		private static bool listPrefsLoaded;
		private static string searchFilter = string.Empty;
		/// <summary>By start time; earliest first unless switched (the list's order before there was a switch).</summary>
		private static bool oldestFirst = true;
		/// <summary>Not a kind of the master: the lives marked 收藏.</summary>
		private const string TypeFavorites = "favorites";
		/// <summary>The kind shown (null: all).</summary>
		private static string typeFilter;

		/// <summary>区服 of the filter (its key), empty for all. Without effect while that one is not open, or only one is.</summary>
		private static string serverFilter = string.Empty;

		private static readonly string[] ScopeLabels = { "全部", "共有", "特供" };
		private const int ScopeShared = 1;
		private static int scopeFilter;

		/// <summary>Index into <see cref="VLCatalog.UnitNames"/> + 1; 0 for all.</summary>
		private static int unitFilter;

		/// <summary>All of these perform.</summary>
		private static readonly HashSet<int> characterFilter = new HashSet<int>();

		private static void EnsureListPrefsLoaded()
		{
			if (listPrefsLoaded) return;
			listPrefsLoaded = true;
			searchFilter = PlayerPrefs.GetString(PrefSearch, string.Empty);
			oldestFirst = PlayerPrefs.GetInt(PrefOldestFirst, 1) == 1;
			typeFilter = NullIfEmpty(PlayerPrefs.GetString(PrefType, string.Empty));
			serverFilter = PlayerPrefs.GetString(PrefServer, string.Empty);
			scopeFilter = Mathf.Clamp(PlayerPrefs.GetInt(PrefScope, 0), 0, ScopeLabels.Length - 1);
			unitFilter = Mathf.Clamp(PlayerPrefs.GetInt(PrefUnit, 0), 0, VLCatalog.UnitNames.Length);
			characterFilter.Clear();
			foreach (string token in PlayerPrefs.GetString(PrefCharacters, string.Empty).Split(','))
			{
				if (int.TryParse(token, out int id) && id >= 1 && id <= 26) characterFilter.Add(id);
			}
		}

		private static Vector2 listScroll;

		/// <summary>Bring the selected live's row into view at the next drawing (on opening, after the list changed).</summary>
		private bool locateSelected = true;

		private readonly List<VLLive> lives = new List<VLLive>();
		private readonly List<KeyValuePair<string, int>> typeCounts = new List<KeyValuePair<string, int>>();

		/// <summary>The song that answers the search, for a live whose name does not.</summary>
		private readonly Dictionary<int, string> foundSongs = new Dictionary<int, string>();

		private int foundCount, favoriteCount;

		/// <summary>The names of the songs the list was made with.</summary>
		private int listedNames = -1;

		private bool filterOpen;
		private Vector2 filterScroll;
		private float filterHeight = 420f, filterTall;   // the second: in one column

		private static ReSekaiServer FilterServer => VLServers.Open.Length < 2 ? null : VLServers.Open.FirstOrDefault(s => s.Key == serverFilter);

		private static int FilterScope => VLServers.Open.Length < 2 ? 0 : scopeFilter;

		private static bool Filtered => FilterServer != null || FilterScope != 0 || unitFilter != 0 || characterFilter.Count > 0;

		private static string NullIfEmpty(string text) => string.IsNullOrEmpty(text) ? null : text;

		private static bool Passes(VLLive vl)
		{
			ReSekaiServer server = FilterServer;
			if (server != null && !vl.Owners.Contains(server)) return false;
			if (FilterScope != 0 && vl.Owners.Length == VLServers.Open.Length != (FilterScope == ScopeShared)) return false;
			if (unitFilter != 0 && !VLCatalog.IsOf(vl, unitFilter - 1)) return false;
			return characterFilter.Count == 0 || characterFilter.IsSubsetOf(vl.Cast);
		}

		private void RebuildList()
		{
			listedNames = ReSekaiSongNames.Version;
			foundSongs.Clear();
			var found = new List<VLLive>();
			foreach (VLLive vl in VLCatalog.All)
			{
				if (!Passes(vl) || !VLCatalog.Matches(vl, searchFilter, out string song)) continue;
				found.Add(vl);
				if (song != null) foundSongs[vl.Key] = song;
			}
			found.Sort((a, b) => a.StartAt != b.StartAt ? a.StartAt.CompareTo(b.StartAt) : a.Key.CompareTo(b.Key));
			if (!oldestFirst) found.Reverse();
			foundCount = found.Count;
			favoriteCount = found.Count(vl => VLFavorites.Has(vl.Key));
			typeCounts.Clear();
			foreach (IGrouping<string, VLLive> group in found.GroupBy(vl => vl.Type)) typeCounts.Add(new KeyValuePair<string, int>(group.Key, group.Count()));
			typeCounts.Sort((a, b) => TypeRank(a.Key).CompareTo(TypeRank(b.Key)));
			if (typeFilter != null && typeFilter != TypeFavorites && typeCounts.All(t => t.Key != typeFilter)) typeFilter = null;

			lives.Clear();
			lives.AddRange(typeFilter == null ? found : typeFilter == TypeFavorites ? found.Where(vl => VLFavorites.Has(vl.Key)) : found.Where(vl => vl.Type == typeFilter));
			int wanted = selected != null ? selected.Key : PlayerPrefs.GetInt(PrefSelected, 0);
			// The lives are other objects after a sync.
			selected = lives.FirstOrDefault(vl => vl.Key == wanted) ?? (selected != null ? VLCatalog.Of(wanted) : null) ?? lives.FirstOrDefault();
			locateSelected = true;
		}

		/// <summary>The kind, the filter and the search, as the user left them (not the kind RebuildList drops while a search hides it).</summary>
		private static void SaveListPicks(bool type, bool search)
		{
			if (type) PlayerPrefs.SetString(PrefType, typeFilter ?? string.Empty);
			if (search) PlayerPrefs.SetString(PrefSearch, searchFilter ?? string.Empty);
		}

		private void FilterChanged()
		{
			PlayerPrefs.SetString(PrefServer, serverFilter);
			PlayerPrefs.SetInt(PrefScope, scopeFilter);
			PlayerPrefs.SetInt(PrefUnit, unitFilter);
			PlayerPrefs.SetString(PrefCharacters, string.Join(",", characterFilter.OrderBy(c => c)));
			PlayerPrefs.Save();
			RebuildList();
		}

		private static void ResetFilter()
		{
			serverFilter = string.Empty;
			scopeFilter = unitFilter = 0;
			characterFilter.Clear();
		}

		/// <summary>收录于…: which of the open servers have the live.</summary>
		private static string OwnersText(VLLive vl)
		{
			if (VLServers.BadgeOf(vl.Owners) != null) return "仅收录于" + string.Join("、", vl.Owners.Select(o => o.Name));
			return VLServers.Open.Length > 1 ? "已开启的区服均已收录" : "收录于" + VLServers.Main.Name;
		}

		// ------------------------------------------------------------------ drawing

		private void DrawList(Rect rect)
		{
			G.Panel(rect);
			bool compact = launcher.Compact;
			float pad = compact ? 12f : 20f;
			var col = new G.Column(rect.x + pad, rect.y + pad, rect.width - pad * 2f);

			if (!compact)
			{
				Rect head = col.Take(28f, 12f);
				G.Text(head, "演出", 18, G.TextColor, true);
				const string unit = " 场可播放";
				float unitWidth = G.Measure(unit, 12);
				G.Text(new Rect(head.xMax - unitWidth, head.y + 2f, unitWidth, head.height), unit, 12, G.TextDim);
				G.Text(new Rect(head.x, head.y + 2f, head.width - unitWidth, head.height), lives.Count.ToString(), 12, G.TextDim, false, TextAnchor.MiddleRight, false, ReSekaiFont.Mono);
			}

			var tools = new G.Row(col.Take(compact ? 38f : 44f, 12f), 8f);
			float height = tools.H;
			// Narrow: the order keeps its sign only, the search needs the room.
			bool brief = col.W < 400f;
			string order = oldestFirst ? "最早在前" : "最新在前";
			if (G.Button(tools.FromRight(brief ? height : G.Measure(order, 13) + 46f), brief ? null : order, oldestFirst ? ReSekaiIcon.ChevronUp : ReSekaiIcon.ChevronDown,
				G.Look.Line, tip: brief ? order + "，点击切换" : "按开始时间切换顺序", fontSize: 13))
			{
				oldestFirst = !oldestFirst;
				PlayerPrefs.SetInt(PrefOldestFirst, oldestFirst ? 1 : 0);
				PlayerPrefs.Save();
				RebuildList();
			}
			bool was = GUI.enabled;
			GUI.enabled = was && IsLoaded;
			if (G.Button(tools.FromRight(G.ButtonWidth("筛选", ReSekaiIcon.None, 13, height, null, ReSekaiIcon.None, null, false, 14f)), "筛选", ReSekaiIcon.None, Filtered ? G.Look.Tinted : G.Look.Line, tip: "区服、收录范围、团体和角色", fontSize: 13)) filterOpen = true;
			GUI.enabled = was;
			string filter = G.TextField(tools.Rest(), "vl-search", searchFilter, 60, brief ? "搜索演出或歌名" : "搜索演出名称、歌名或编号", ReSekaiIcon.Search);
			if (filter != searchFilter)
			{
				searchFilter = filter;
				// Written to disk with the next selection or on leaving the page, not at every key.
				SaveListPicks(false, true);
				RebuildList();
			}
			// On a phone the chips are the top of the list and scroll away with it, or they would leave it a few rows.
			if (!compact) col.Y += TypeChips(col.X, col.Y, col.W, false, true);

			Rect view = new Rect(col.X, col.Y, rect.xMax - col.X - 6f, rect.yMax - col.Y - (compact ? 8f : 14f));
			if (lives.Count == 0)
			{
				// On a phone the chips are part of the list: without them there would be no way out of an empty 收藏.
				if (compact && IsLoaded) view.yMin += TypeChips(col.X, col.Y, col.W, true, true);
				DrawEmptyList(view);
				return;
			}
			// Measured and drawn at one width (the narrowest the rows get, beside a scroll bar) so they wrap the same.
			float chipWidth = Mathf.Min(view.width - 12f, col.W);
			float top = compact ? TypeChips(0f, 0f, chipWidth, true, false) : 0f;
			if (locateSelected) LocateSelected(top, view.height);
			float width = Mathf.Min(G.BeginScroll(10, view, ref listScroll, top + lives.Count * RowHeight), col.W);
			if (compact) TypeChips(0f, 0f, chipWidth, true, true);
			// Only what is visible: the list has several hundred rows.
			int first = Mathf.Max(0, Mathf.FloorToInt((listScroll.y - top) / RowHeight));
			int last = Mathf.Min(lives.Count - 1, Mathf.CeilToInt((listScroll.y - top + view.height) / RowHeight));
			for (int i = first; i <= last; i++) DrawRow(new Rect(0f, top + i * RowHeight, width, RowHeight - 4f), lives[i]);
			G.EndScroll();
		}

		private void DrawRow(Rect row, VLLive vl)
		{
			bool on = selected != null && selected.Key == vl.Key;
			bool picked = G.ListRow(row, on, vl.Key);
			if (on) G.NavPrefer();   // a gamepad's ring first shows on the selected live
			if (picked) Select(vl);
			if (Event.current.type != EventType.Repaint) return;
			G.Text(new Rect(row.x + 6f, row.y, 46f, row.height), NumberOf(vl), 13, on ? G.AccentInk : G.TextFaint, false, TextAnchor.MiddleRight, false, ReSekaiFont.Mono);
			float textWidth = row.width - 80f;
			if (VLFavorites.Has(vl.Key))
			{
				ReSekaiIcons.Draw(new Rect(row.xMax - 28f, row.center.y - 9f, 18f, 18f), ReSekaiIcon.StarFilled, G.KeyColor, 16f);
				textWidth -= 24f;
			}
			// The download's mark left of the star.
			if (launcher.Downloads != null && ReSekaiDownloadsPage.Mark(new Rect(row.x + 68f + textWidth - 16f, row.center.y - 9f, 18f, 18f), ReSekaiDownloads.Find(VLDownloads.Live, vl.Key.ToString()))) textWidth -= 24f;
			G.Line(new Rect(row.x + 68f, row.y + 7f, textWidth, 22f), vl.Name, 14, G.TextColor, on);
			Rect line = new Rect(row.x + 68f, row.y + 29f, textWidth, 18f);
			string codes = VLServers.BadgeOf(vl.Owners);
			if (codes != null)
			{
				// So small, one space between the codes is hardly seen.
				codes = codes.Replace(" ", "  ");
				float width = G.TagWidth(codes, 11);
				G.Tag(new Rect(line.x, line.y, width, 18f), codes, G.TextColor, G.Alpha(G.TextDim, 0.14f), 11);
				line.xMin += width + 6f;
			}
			string date = DateTimeOffset.FromUnixTimeMilliseconds(vl.StartAt).LocalDateTime.ToString("yyyy-MM-dd");
			G.Text(line, date, 12, G.TextFaint, false, TextAnchor.MiddleLeft, false, ReSekaiFont.Mono);
			line.xMin += G.Measure(date, 12, false, ReSekaiFont.Mono) + 10f;
			if (foundSongs.TryGetValue(vl.Key, out string song)) G.Line(line, "♪ " + song, 12, G.AccentInk);
			else G.Line(line, vl.Parts.Length + " 段", 12, G.TextFaint);
		}

		/// <summary>The number in the game, also for one that has a place of its own in the list.</summary>
		private static string NumberOf(VLLive vl) => vl.IdIn(vl.Owners[0]).ToString();

		/// <summary>No live to list: why, and what to change. The search and the picks are kept between runs.</summary>
		private void DrawEmptyList(Rect view)
		{
			if (!IsLoaded)
			{
				G.Paragraph(view, launcher.Busy ? "正在同步…" : "暂无演出数据", 13, G.TextFaint, false, TextAnchor.MiddleCenter);
				return;
			}
			var parts = new List<string>();
			if (searchFilter.Trim().Length > 0) parts.Add("搜索「" + searchFilter.Trim() + "」");
			if (typeFilter != null) parts.Add("分类「" + (typeFilter == TypeFavorites ? "收藏" : TypeName(typeFilter)) + "」");
			if (FilterServer != null) parts.Add("区服「" + FilterServer.Name + "」");
			if (FilterScope != 0) parts.Add("收录范围「" + ScopeLabels[FilterScope] + "」");
			if (unitFilter != 0) parts.Add("团体「" + VLCatalog.UnitNames[unitFilter - 1] + "」");
			if (characterFilter.Count > 0) parts.Add("角色「" + string.Join("、", VLCatalog.Characters.Where(characterFilter.Contains).Select(VLCatalog.CharacterName)) + "」");
			if (parts.Count == 0 || parts.Count == 1 && typeFilter == TypeFavorites)
			{
				G.Paragraph(view, parts.Count == 0 ? "当前数据中没有演出" : "暂无收藏：选择一场演出后点击「收藏」", 13, G.TextFaint, false, TextAnchor.MiddleCenter);
				return;
			}
			string text = "当前条件：" + string.Join("、", parts);
			const string clear = "清除搜索和筛选";
			float bw = Mathf.Min(view.width, G.ButtonWidth(clear, ReSekaiIcon.Close, 14, G.LargeControlHeight, null, ReSekaiIcon.None, null, false, 18f));
			float noteHeight = G.ParagraphHeight(text, 12, Mathf.Max(40f, view.width - 24f));
			float y = view.y + Mathf.Max(0f, (view.height - 48f - noteHeight - G.LargeControlHeight) / 2f);
			G.Line(new Rect(view.x, y, view.width, 26f), "没有符合条件的演出", 14, G.TextDim, true, TextAnchor.MiddleCenter);
			G.Paragraph(new Rect(view.x + 12f, y + 32f, view.width - 24f, noteHeight), text, 12, G.TextFaint, false, TextAnchor.UpperCenter);
			if (!G.Button(new Rect(view.center.x - bw / 2f, y + 48f + noteHeight, bw, G.LargeControlHeight), clear, ReSekaiIcon.Close, G.Look.Panel, false, null, null, 14)) return;
			searchFilter = string.Empty;
			typeFilter = null;
			ResetFilter();
			SaveListPicks(true, true);
			GUIUtility.keyboardControl = 0;
			FilterChanged();
		}

		/// <summary>
		/// On opening and after the order, the kind or the search changed: the selected live's row is brought to the middle
		/// of the list when it is not fully in view (a row already in view stays where it is); a live no longer listed
		/// shows the top of the list. <paramref name="top"/> is the height of the chips above the rows (on a phone).
		/// </summary>
		private void LocateSelected(float top, float viewHeight)
		{
			locateSelected = false;
			int at = selected != null ? lives.FindIndex(vl => vl.Key == selected.Key) : -1;
			if (at < 0)
			{
				listScroll = Vector2.zero;
				return;
			}
			float rowTop = top + at * RowHeight;
			if (rowTop >= listScroll.y && rowTop + RowHeight <= listScroll.y + viewHeight) return;
			float content = top + lives.Count * RowHeight;
			listScroll.y = Mathf.Clamp(rowTop + RowHeight / 2f - viewHeight / 2f, 0f, Mathf.Max(0f, content - viewHeight));
		}

		/// <summary>
		/// 全部, 收藏 and one chip per kind found, with counts; they wrap onto more lines when the panel is narrow. Returns the
		/// height they take with the gap under them; <paramref name="draw"/> false only measures.
		/// </summary>
		private float TypeChips(float left, float top, float w, bool compact, bool draw)
		{
			// One kind or none needs no chips, unless 收藏 has something to pick or is picked (it must be possible to leave it).
			if (typeCounts.Count < 2 && favoriteCount == 0 && typeFilter != TypeFavorites) return 0f;
			float height = compact ? 30f : 34f;
			float x = left, y = top, right = left + w;
			string picked = typeFilter;
			bool changed = false;
			for (int i = -2; i < typeCounts.Count; i++)
			{
				string key = i == -2 ? null : i == -1 ? TypeFavorites : typeCounts[i].Key;
				string name = i == -2 ? "全部" : i == -1 ? "收藏" : TypeName(key);
				string count = (i == -2 ? foundCount : i == -1 ? favoriteCount : typeCounts[i].Value).ToString();
				float cw = G.ChipWidth(name, count);
				if (x + cw > right + 0.5f && x > left)
				{
					x = left;
					y += height + 8f;
				}
				if (draw && G.Chip(new Rect(x, y, cw, height), name, count, typeFilter == key) && typeFilter != key)
				{
					picked = key;
					changed = true;
				}
				x += cw + 6f;
			}
			float used = y + height + (compact ? 8f : 14f) - top;
			if (!changed) return used;
			typeFilter = picked;
			SaveListPicks(true, false);
			PlayerPrefs.Save();
			RebuildList();
			return used;
		}

		// ------------------------------------------------------------------ 筛选

		private static readonly string[] ServerLabels = new[] { "全部" }.Concat(ReSekaiServers.All.Select(s => s.Name)).ToArray();
		private static readonly string[] UnitLabels = new[] { "全部" }.Concat(VLCatalog.UnitNames).ToArray();
		private string[] characterLabels;
		private int characterLabelsOf = -1;

		/// <summary>筛选, over the darkened page, as SekaiMV's 筛选和排序; what is picked shows at once.</summary>
		private void DrawFilterDialog()
		{
			const float pad = 24f;
			bool compact = launcher.Compact;
			float head = compact ? 50f : 60f, foot = compact ? 60f : 72f;
			Rect full = G.Area;
			// Low (a phone, a small window): two columns, so that all of it is in sight.
			bool two = full.width >= 720f && (compact || filterTall > full.height - 16f - head - foot);
			float w = Mathf.Min(two ? 860f : 600f, full.width - 32f);
			float h = Mathf.Min(head + filterHeight + foot, full.height - 16f);
			Rect panel = new Rect(full.center.x - w / 2f, full.center.y - h / 2f, w, h);
			Event e = Event.current;
			if (e.type == EventType.MouseDown && !panel.Contains(e.mousePosition))
			{
				filterOpen = false;
				e.Use();
				return;
			}
			G.FloatingPanel(panel, 20f);
			G.Text(new Rect(panel.x + pad, panel.y, panel.width - 100f, head), "筛选", 17, G.TextColor, true);
			if (G.Button(new Rect(panel.xMax - 56f, panel.y + (head - 40f) / 2f, 40f, 40f), null, ReSekaiIcon.Close, G.Look.Ghost, false, "关闭")) filterOpen = false;

			Rect view = new Rect(panel.x + pad, panel.y + head, panel.width - pad - 12f, panel.height - head - foot);
			float width = Mathf.Min(G.BeginScroll(32, view, ref filterScroll, filterHeight), panel.width - pad * 2f);
			bool changed = false, was = GUI.enabled;
			float half = two ? (width - 24f) / 2f : width;
			var col = new G.Column(0f, 2f, half);
			ReSekaiServer[] open = VLServers.Open;
			bool one = open.Length < 2;
			int picked = Chips(ref col, compact, "区服", compact ? null : "只能选择已开启的区服", ServerLabels, i => i == 0 ? FilterServer == null : FilterServer == ReSekaiServers.All[i - 1], i => i > 0 && (one || !open.Contains(ReSekaiServers.All[i - 1])));
			if (picked >= 0)
			{
				serverFilter = picked == 0 ? string.Empty : ReSekaiServers.All[picked - 1].Key;
				changed = true;
			}
			picked = Chips(ref col, compact, "收录范围", "特供：仅部分区服收录", ScopeLabels, i => i == FilterScope, i => i > 0 && one);
			if (picked >= 0)
			{
				scopeFilter = picked;
				changed = true;
			}
			picked = Chips(ref col, compact, "团体", compact ? null : "按登场成员", UnitLabels, i => i == unitFilter);
			if (picked >= 0)
			{
				unitFilter = picked;
				changed = true;
			}
			float left = 0f;
			if (two)
			{
				left = col.Y;
				col = new G.Column(half + 24f, 2f, half);
			}
			if (characterLabelsOf != VLServers.Version)
			{
				characterLabelsOf = VLServers.Version;
				characterLabels = VLCatalog.Characters.Select(VLCatalog.CharacterName).ToArray();
			}
			picked = Chips(ref col, compact, "角色", "可多选，需同时登场", characterLabels, i => characterFilter.Contains(VLCatalog.Characters[i]));
			if (picked >= 0)
			{
				int id = VLCatalog.Characters[picked];
				if (!characterFilter.Remove(id)) characterFilter.Add(id);
				changed = true;
			}
			G.EndScroll();
			if (Event.current.type == EventType.Repaint)
			{
				filterHeight = Mathf.Max(left, col.Y);
				if (!two) filterTall = filterHeight;
			}

			Rect bar = new Rect(panel.x + pad, panel.yMax - foot, panel.width - pad * 2f, foot);
			G.Fill(new Rect(panel.x + 1f, bar.y, panel.width - 2f, 1f), G.Hairline);
			var row = new G.Row(bar, 10f);
			float doneWidth = Mathf.Max(96f, G.ButtonWidth("完成", ReSekaiIcon.None, 14, G.LargeControlHeight, null, ReSekaiIcon.None, null, true, 24f));
			float resetWidth = Mathf.Max(80f, G.ButtonWidth("重置", ReSekaiIcon.None, 14, G.LargeControlHeight, null, ReSekaiIcon.None, null, false, 20f));
			if (G.Button(row.FromRight(doneWidth, G.LargeControlHeight), "完成", ReSekaiIcon.None, G.Look.Accent, false, null, null, 14)) filterOpen = false;
			GUI.enabled = was && Filtered;
			if (G.Button(row.FromRight(resetWidth, G.LargeControlHeight), "重置", ReSekaiIcon.None, G.Look.Line, false, null, null, 14))
			{
				ResetFilter();
				changed = true;
			}
			GUI.enabled = was;
			G.Text(row.Rest(), "共 " + lives.Count + " 场", 13, G.TextDim);
			if (changed) FilterChanged();
		}

		private static float PillWidth(string label) => Mathf.Max(56f, G.ChipWidth(label, null) + 4f);

		/// <summary>A heading and its choices as pills, as many to a line as fit; the one clicked, or -1. <paramref name="off"/>: greyed, in its place.</summary>
		private static int Chips(ref G.Column col, bool compact, string title, string note, string[] labels, Func<int, bool> on, Func<int, bool> off = null)
		{
			bool was = GUI.enabled;
			float height = G.ControlHeight, gap = compact ? 6f : 8f;
			Rect heading = col.Take(compact ? 24f : 26f, gap);
			float titleWidth = G.Measure(title, 14, true);
			G.Text(heading, title, 14, G.TextColor, true);
			if (note != null) G.Line(new Rect(heading.x + titleWidth + 12f, heading.y, heading.width - titleWidth - 12f, heading.height), note, 12, G.TextDim);
			int result = -1;
			float x = 0f;
			Rect line = col.Take(height, gap);
			for (int i = 0; i < labels.Length; i++)
			{
				float w = PillWidth(labels[i]);
				if (x > 0f && x + w > col.W)
				{
					x = 0f;
					line = col.Take(height, gap);
				}
				GUI.enabled = was && off?.Invoke(i) != true;
				if (G.Button(new Rect(line.x + x, line.y, w, height), labels[i], ReSekaiIcon.None, G.Look.Line, on(i), null, null, 13, ReSekaiIcon.None, null, null, height / 2f, title.GetHashCode() + i)) result = i;
				GUI.enabled = was;
				x += w + gap;
			}
			col.Space(compact ? 6f : 12f);
			return result;
		}
	}
}
