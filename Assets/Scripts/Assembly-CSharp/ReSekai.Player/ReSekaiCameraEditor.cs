using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using CamKey = ReSekai.ReSekaiReplayTimeline.CameraKeyframe;
using KeyEase = ReSekai.ReSekaiReplayTimeline.KeyEase;
using Look = global::ReSekai.ReSekaiGui.Look;
using Sekai;

namespace ReSekai
{
	/// <summary>
	/// Camera editing mode of the HUD: a floating panel with a toolbar, the selected keyframe's settings, a zoomable
	/// keyframe timeline with shots and chapters, and the whole show below it. Undo / redo, copy / paste of a camera
	/// pose, and named schemes.
	/// </summary>
	public partial class ReSekaiPlayerHud
	{
		private enum TimelineDrag { None, Scrub, Key, Pan }

		private const double MinViewSpanMs = 1000.0;
		private const string SchemeFieldName = "scheme_name";

		private static readonly string[] EaseLabels = { "平滑", "线性", "缓动", "切镜" };
		private static readonly string[] EaseTips =
		{
			"平滑（1）：自然加减速，连着前后关键帧走",
			"线性（2）：匀速直线过去",
			"缓动（3）：从静止慢慢起步，再慢慢停下",
			"切镜（4）：上一个镜头停住，到这一帧直接跳过来"
		};
		private static readonly string[] ZoomLabels = { "−", "+", "本章" };
		private static readonly string[] ZoomTips = { "缩小时间轴（滚轮）", "放大时间轴（滚轮）", "显示整个当前章节" };
		private static readonly string[] HistoryLabels = { "撤销", "重做", "清空" };
		private static readonly ReSekaiIcon[] HistoryIcons = { ReSekaiIcon.Undo, ReSekaiIcon.Redo, ReSekaiIcon.Trash };
		private static readonly double[] RulerSteps = { 100, 200, 500, 1000, 2000, 5000, 10000, 15000, 30000, 60000, 120000, 300000, 600000 };

		private static readonly Color SmoothColor = new Color32(0x39, 0xC5, 0xBB, 0xFF);
		private static readonly Color LinearColor = new Color32(0x8C, 0x9E, 0xFF, 0xFF);
		private static readonly Color EaseColor = new Color32(0xF5, 0xA3, 0x4B, 0xFF);
		private static readonly Color HoldInk = new Color32(0x8A, 0x93, 0xA2, 0xFF);

		private bool editMode;
		private CamKey selectedKey;
		private CamKey copiedPose;
		private double viewStartMs;
		private double viewSpanMs = 30000.0;
		private TimelineDrag timelineDrag;
		private float dragStartX;
		private bool keyMoved;
		private bool offPathShown;
		private string schemeNameInput;
		private List<string> schemeCache;

		private bool IsScrubbing => scrubbing || timelineDrag == TimelineDrag.Scrub;

		private ReSekaiReplayTimeline Timeline => player.ReplayTimeline;

		private void SetEditMode(bool on)
		{
			if (editMode == on) return;
			editMode = on;
			timelineDrag = TimelineDrag.None;
			speedMenuOpen = false;
			if (!on) return;
			ReSekaiClock clock = player.Clock;
			viewSpanMs = 30000.0;
			viewStartMs = clock.CurrentTimeMs - viewSpanMs / 3.0;
			ClampView();
			// The path is what is being edited: with it on, every seek shows the shot at that time.
			Timeline.PathPlaybackEnabled = true;
			Toast(Timeline.Keyframes.Count == 0 ? "暂停后摆好机位，按 K 记录关键帧" : "暂停时可以调整机位，按 K 记录；点菱形选中，拖动改时间", 4f);
		}

		private static string EaseLabel(KeyEase ease)
		{
			int i = (int)ease;
			return i >= 0 && i < EaseLabels.Length ? EaseLabels[i] : "线性";
		}

		/// <summary>Text colour for an interpolation name: a lighter shade of its line on the timeline.</summary>
		private static Color EaseInk(KeyEase ease)
		{
			switch (ease)
			{
				case KeyEase.Smooth: return new Color32(0x6F, 0xD8, 0xCE, 0xFF);
				case KeyEase.Ease: return new Color32(0xF7, 0xBD, 0x7C, 0xFF);
				case KeyEase.Cut: return ReSekaiGui.DangerText;
				default: return new Color32(0xAE, 0xBB, 0xFF, 0xFF);
			}
		}

		/// <summary>Shorter on low screens (phones in landscape), so some stage stays visible.</summary>
		private static float EditPanelHeight(Rect area) => area.height < 560f ? 222f : 254f;

		private static Rect EditPanelRect(Rect area)
		{
			float h = EditPanelHeight(area);
			return new Rect(area.x + 12f, area.yMax - 12f - h, area.width - 24f, h);
		}

		private long FrameOf(long ms) => (long)Math.Round((ms - player.Clock.StartMs) / ReSekaiReplayTimeline.FrameMs);

		private string FormatEditTime(long ms) => $"{ReSekaiClock.FormatTimeMs(ms - player.Clock.StartMs)}（{FrameOf(ms)}帧）";

		/// <summary>On the 60 fps grid from the start of the show.</summary>
		private long SnapMs(double ms)
		{
			ReSekaiClock clock = player.Clock;
			double frames = Math.Round((ms - clock.StartMs) / ReSekaiReplayTimeline.FrameMs);
			long t = clock.StartMs + (long)Math.Round(frames * ReSekaiReplayTimeline.FrameMs);
			return Math.Max(clock.StartMs, Math.Min(clock.EndMs, t));
		}

		// ------------------------------------------------------------------ view

		private void ClampView()
		{
			ReSekaiClock clock = player.Clock;
			double total = Math.Max(MinViewSpanMs, clock.EndMs - clock.StartMs);
			viewSpanMs = Math.Max(MinViewSpanMs, Math.Min(viewSpanMs, total));
			viewStartMs = Math.Max(clock.StartMs, Math.Min(viewStartMs, clock.StartMs + total - viewSpanMs));
		}

		private void ZoomView(double factor, double pivotMs)
		{
			double fraction = (pivotMs - viewStartMs) / viewSpanMs;
			viewSpanMs *= factor;
			ClampView();
			viewStartMs = pivotMs - fraction * viewSpanMs;
			ClampView();
		}

		private void FitChapter()
		{
			var chapter = Timeline.GetChapterAt(player.Clock.CurrentTimeMs);
			if (chapter == null) return;
			double length = Math.Max(MinViewSpanMs, chapter.endMs - chapter.startMs);
			viewSpanMs = length * 1.04;
			viewStartMs = chapter.startMs - length * 0.02;
			ClampView();
		}

		/// <summary>Keeps the playhead in view: pages along while playing, recentres after a jump.</summary>
		private void FollowPlayhead()
		{
			if (timelineDrag != TimelineDrag.None) return;
			long now = player.Clock.CurrentTimeMs;
			double end = viewStartMs + viewSpanMs;
			if (!player.Clock.IsPaused)
			{
				if (now < viewStartMs || now > viewStartMs + viewSpanMs * 0.95) viewStartMs = now - viewSpanMs * 0.05;
			}
			else if (now < viewStartMs || now > end)
			{
				viewStartMs = now - viewSpanMs * 0.3;
			}
			ClampView();
		}

		// ------------------------------------------------------------------ actions

		private void Select(CamKey key)
		{
			if (key != null) selectedKey = key;
		}

		private void GoToKeyframe(int index)
		{
			if (index >= 0 && index < Timeline.Keyframes.Count) GoToKeyframe(Timeline.Keyframes[index]);
		}

		private void GoToKeyframe(CamKey key)
		{
			if (key == null) return;
			selectedKey = key;
			player.Seek(key.timeMs);
			player.UseOriginalCamera = false;
			player.FreeCamera.SetPoseImmediate(key.Position, key.Rotation, key.fov, key.roll, key.lockOnCharIndex);
		}

		private void JumpKeyframe(int direction)
		{
			long now = player.Clock.CurrentTimeMs;
			var keys = Timeline.Keyframes;
			CamKey target = direction > 0
				? keys.FirstOrDefault(k => k.timeMs > now + ReSekaiReplayTimeline.SameKeyframeMs)
				: keys.LastOrDefault(k => k.timeMs < now - ReSekaiReplayTimeline.SameKeyframeMs);
			if (target != null) GoToKeyframe(target);
			else Toast(direction > 0 ? "后面没有关键帧了" : "前面没有关键帧了", 1.5f);
		}

		private void CaptureAndSelect()
		{
			CamKey key = player.CaptureKeyframe();
			if (key != null) selectedKey = key;
		}

		private void NudgeKey(int direction)
		{
			if (selectedKey == null) return;
			long t = SnapMs(selectedKey.timeMs + direction * ReSekaiReplayTimeline.FrameMs);
			if (t == selectedKey.timeMs) return;
			if (!Timeline.MoveKeyframe(selectedKey, t))
			{
				Toast("那一帧已经有关键帧", 1.5f);
				return;
			}
			player.SaveKeyframes();
		}

		private void SetKeyEase(KeyEase ease)
		{
			if (selectedKey == null) return;
			Timeline.SetEase(selectedKey, ease);
			player.SaveKeyframes();
			if (ease == KeyEase.Cut && Timeline.Keyframes.IndexOf(selectedKey) == 0) Toast("这是第一个关键帧，前面没有镜头可切", 3f);
		}

		private void OverwriteKey()
		{
			if (selectedKey == null) return;
			Select(player.CaptureKeyframeAt(selectedKey.timeMs));
		}

		private void DeleteSelectedKey()
		{
			if (selectedKey == null) return;
			Timeline.RemoveKeyframe(selectedKey);
			selectedKey = null;
			player.SaveKeyframes();
			Toast("已删除关键帧（Ctrl+Z 撤销）", 2f);
		}

		private CamKey CurrentCameraPose()
		{
			ReSekaiFreeCamera cam = player.FreeCamera;
			return new CamKey
			{
				Position = cam.Position,
				Rotation = cam.CurrentRotation,
				fov = cam.FieldOfView,
				roll = cam.Roll,
				lockOnCharIndex = cam.LockOnCharacterIndex
			};
		}

		private void CopyPose()
		{
			copiedPose = selectedKey != null ? selectedKey.Clone() : CurrentCameraPose();
			Toast(selectedKey != null ? $"已复制关键帧 #{Timeline.Keyframes.IndexOf(selectedKey) + 1} 的机位" : "已复制当前机位", 1.5f);
		}

		/// <summary>Puts the copied pose on the camera and records it at the current time.</summary>
		private void PastePose()
		{
			if (copiedPose == null)
			{
				Toast("还没有复制机位", 1.5f);
				return;
			}
			player.UseOriginalCamera = false;
			player.FreeCamera.SetPoseImmediate(copiedPose.Position, copiedPose.Rotation, copiedPose.fov, copiedPose.roll, copiedPose.lockOnCharIndex);
			CaptureAndSelect();
		}

		private void UndoEdit() => History(true);

		private void RedoEdit() => History(false);

		private void History(bool undo)
		{
			long selectedTime = selectedKey?.timeMs ?? long.MinValue;
			int selectedIndex = selectedKey != null ? Timeline.Keyframes.IndexOf(selectedKey) : -1;
			int countBefore = Timeline.Keyframes.Count;
			if (!(undo ? Timeline.Undo() : Timeline.Redo()))
			{
				Toast(undo ? "没有可以撤销的操作" : "没有可以重做的操作", 1.5f);
				return;
			}
			// Same frame if it is still there (a pose edit), else the same place in the list when nothing was added or
			// removed (a move); after undoing an add nothing stays selected.
			selectedKey = selectedTime != long.MinValue ? Timeline.FindAt(selectedTime) : null;
			if (selectedKey == null && selectedIndex >= 0 && Timeline.Keyframes.Count == countBefore) selectedKey = Timeline.Keyframes[selectedIndex];
			player.SaveKeyframes();
			Toast($"{(undo ? "已撤销" : "已重做")}（{Timeline.Keyframes.Count} 个关键帧）", 1.5f);
		}

		/// <summary>Editing shortcuts; the caller has already ruled out typing, dialogs and recording.</summary>
		private void HandleEditKeys(bool ctrl, bool shift)
		{
			if (ctrl && Input.GetKeyDown(KeyCode.Z)) History(!shift);
			if (ctrl && Input.GetKeyDown(KeyCode.Y)) RedoEdit();
			if (!editMode) return;
			if (Input.GetKeyDown(KeyCode.Delete) || Input.GetKeyDown(KeyCode.Backspace)) DeleteSelectedKey();
			if (ctrl && Input.GetKeyDown(KeyCode.C)) CopyPose();
			if (ctrl && Input.GetKeyDown(KeyCode.V)) PastePose();
			if (Input.GetKeyDown(KeyCode.LeftBracket)) JumpKeyframe(-1);
			if (Input.GetKeyDown(KeyCode.RightBracket)) JumpKeyframe(1);
			if (!ctrl && selectedKey != null)
			{
				if (Input.GetKeyDown(KeyCode.Alpha1)) SetKeyEase(KeyEase.Smooth);
				if (Input.GetKeyDown(KeyCode.Alpha2)) SetKeyEase(KeyEase.Linear);
				if (Input.GetKeyDown(KeyCode.Alpha3)) SetKeyEase(KeyEase.Ease);
				if (Input.GetKeyDown(KeyCode.Alpha4)) SetKeyEase(KeyEase.Cut);
			}
		}

		// ------------------------------------------------------------------ panel

		private void DrawCameraEditor(Rect panel)
		{
			Claim(panel);
			ReSekaiGui.Round(panel, 14f, ReSekaiGui.PanelFill);
			if (Event.current.type == EventType.Layout) offPathShown = player.IsCameraOffPath;
			if (selectedKey != null && !Timeline.Keyframes.Contains(selectedKey)) selectedKey = null;

			bool compact = panel.height < 240f;
			float pad = compact ? 8f : 10f, rowH = compact ? 32f : 34f, gap = compact ? 6f : 8f;
			Rect inner = new Rect(panel.x + 14f, panel.y + pad, panel.width - 28f, panel.height - 2f * pad);
			DrawEditTools(new Rect(inner.x, inner.y, inner.width, rowH), panel.width);
			DrawKeyInspector(new Rect(inner.x, inner.y + rowH + gap, inner.width, rowH), panel.width);
			float timelineTop = inner.y + 2f * rowH + gap + 10f;
			const float overviewH = 30f;
			DrawTimeline(new Rect(inner.x, timelineTop, inner.width, inner.yMax - overviewH - 8f - timelineTop));
			DrawOverview(new Rect(inner.x, inner.yMax - overviewH, inner.width, overviewH));
		}

		private void DrawEditTools(Rect line, float panelWidth)
		{
			ReSekaiClock clock = player.Clock;
			ReSekaiReplayTimeline tl = Timeline;
			bool narrow = panelWidth < 1000f, tiny = panelWidth < 800f;
			float h = line.height;
			var row = new ReSekaiGui.Row(line.x, line.xMax, line.y, h, 4f);
			bool paused = clock.IsPaused;
			string playText = tiny ? null : paused ? "播放" : "暂停";
			float playW = tiny ? h + 8f : ReSekaiGui.ButtonWidth("暂停", ReSekaiIcon.Play, 13, h);
			if (ReSekaiGui.Button(row.Left(playW), playText, paused ? ReSekaiIcon.Play : ReSekaiIcon.Pause, Look.Accent, tip: "播放 / 暂停（空格）")) player.TogglePause();
			if (ReSekaiGui.Button(row.Left(h), null, ReSekaiIcon.StepBack, Look.Panel, tip: "上一帧（←）")) player.StepFrame(-1);
			if (ReSekaiGui.Button(row.Left(h), null, ReSekaiIcon.StepForward, Look.Panel, tip: "下一帧（→）")) player.StepFrame(1);
			row.Separator();
			if (ReSekaiGui.Button(row.Left(h), null, ReSekaiIcon.KeyPrev, Look.Panel, tip: "上一个关键帧（[）")) JumpKeyframe(-1);
			if (ReSekaiGui.Button(row.Left(h), null, ReSekaiIcon.KeyNext, Look.Panel, tip: "下一个关键帧（]）")) JumpKeyframe(1);
			string keyHint = tiny ? null : "K";
			if (ReSekaiGui.Button(row.Left(ReSekaiGui.ButtonWidth("关键帧", ReSekaiIcon.KeyAdd, 13, h, null, ReSekaiIcon.None, keyHint)), "关键帧", ReSekaiIcon.KeyAdd, Look.Outline,
				tip: "在当前时间记录机位（K）", fontSize: 13, hint: keyHint))
			{
				CaptureAndSelect();
			}
			row.Separator();
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && tl.CanUndo;
			if (ToolButton(ref row, "撤销", ReSekaiIcon.Undo, narrow, "撤销（Ctrl+Z）")) UndoEdit();
			GUI.enabled = enabled && tl.CanRedo;
			if (ToolButton(ref row, "重做", ReSekaiIcon.Redo, narrow, "重做（Ctrl+Y）")) RedoEdit();
			GUI.enabled = enabled;
			if (ToolButton(ref row, "复制", ReSekaiIcon.Copy, narrow, "复制机位（Ctrl+C）")) CopyPose();
			GUI.enabled = enabled && copiedPose != null;
			if (ToolButton(ref row, "粘贴", ReSekaiIcon.Paste, narrow, "把复制的机位记到当前时间（Ctrl+V）")) PastePose();
			GUI.enabled = enabled;

			double pivot = IsScrubbing ? scrubTargetMs : clock.CurrentTimeMs;
			int zoom = ReSekaiGui.Segmented(row.FromRight(ReSekaiGui.SegmentedWidth(ZoomLabels)), ZoomLabels, -1, 13, -1, ZoomTips);
			if (zoom == 0) ZoomView(1.6, pivot);
			else if (zoom == 1) ZoomView(1.0 / 1.6, pivot);
			else if (zoom == 2) FitChapter();
			row.SeparatorFromRight();
			string pathText = tiny ? "路径" : "镜头路径";
			if (ReSekaiGui.SwitchButton(row.FromRight(ReSekaiGui.SwitchButtonWidth(pathText, 13)), pathText, tl.PathPlaybackEnabled, Look.Ghost, 13, "按关键帧自动运镜"))
			{
				tl.PathPlaybackEnabled = !tl.PathPlaybackEnabled;
			}
		}

		private static bool ToolButton(ref ReSekaiGui.Row row, string text, ReSekaiIcon icon, bool iconOnly, string tip)
		{
			string shown = iconOnly ? null : text;
			return ReSekaiGui.Button(row.Left(ReSekaiGui.ButtonWidth(shown, icon, 13, row.H)), shown, icon, Look.Panel, false, tip, fontSize: 13);
		}

		private void DrawKeyInspector(Rect line, float panelWidth)
		{
			ReSekaiReplayTimeline tl = Timeline;
			bool narrow = panelWidth < 1000f, tiny = panelWidth < 800f;
			var row = new ReSekaiGui.Row(line.x, line.xMax, line.y, line.height, 6f);
			if (offPathShown)
			{
				string warn = narrow ? "按 K 记录机位" : "机位已改动 · 按 K 记录";
				Rect chip = row.FromRight(ReSekaiGui.Measure(warn, 13) + 36f, 28f);
				ReSekaiGui.Round(chip, 9f, new Color(ReSekaiGui.WarnColor.r, ReSekaiGui.WarnColor.g, ReSekaiGui.WarnColor.b, 0.14f));
				ReSekaiGui.Round(new Rect(chip.x + 12f, chip.center.y - 3.5f, 7f, 7f), 3.5f, ReSekaiGui.WarnColor);
				ReSekaiGui.Text(new Rect(chip.x + 25f, chip.y, chip.width - 27f, chip.height), warn, 13, ReSekaiGui.WarnColor);
			}
			if (selectedKey == null)
			{
				string hint = tl.Keyframes.Count == 0
					? "暂停后摆好机位，按 K 或「关键帧」记录第一个镜头"
					: "点时间轴上的菱形选中关键帧，拖动改时间；滚轮缩放，右键拖动平移";
				ReSekaiGui.Text(new Rect(row.X + 2f, row.Y, Mathf.Max(0f, row.Free), row.H), hint, 13, ReSekaiGui.TextDim, false, TextAnchor.MiddleLeft, true);
				return;
			}

			int index = tl.Keyframes.IndexOf(selectedKey);
			string number = $"#{index + 1}";
			string time = ReSekaiClock.FormatTimeMs(selectedKey.timeMs - player.Clock.StartMs);
			string frame = tiny ? null : $"第 {FrameOf(selectedKey.timeMs)} 帧";
			float nW = ReSekaiGui.Measure(number, 14, true), tW = ReSekaiGui.Measure(time, 14), fW = frame != null ? ReSekaiGui.Measure(frame, 12) : 0f;
			Rect chipRect = row.Left(12f + 10f + 8f + nW + 8f + tW + (frame != null ? 8f + fW : 0f) + 12f);
			ReSekaiGui.Round(chipRect, 9f, new Color(1f, 1f, 1f, 0.06f));
			float x = chipRect.x + 12f;
			ReSekaiIcons.Draw(new Rect(x, chipRect.y, 10f, chipRect.height), ReSekaiIcon.Diamond, Color.white, 11f);
			x += 18f;
			ReSekaiGui.Text(new Rect(x, chipRect.y, nW + 2f, chipRect.height), number, 14, ReSekaiGui.TextColor, true);
			x += nW + 8f;
			ReSekaiGui.Text(new Rect(x, chipRect.y, tW + 2f, chipRect.height), time, 14, ReSekaiGui.TextColor);
			x += tW + 8f;
			if (frame != null) ReSekaiGui.Text(new Rect(x, chipRect.y, fW + 2f, chipRect.height), frame, 12, ReSekaiGui.TextDim);

			if (ReSekaiGui.Button(row.Left(ReSekaiGui.ButtonWidth("提前", ReSekaiIcon.None, 13, row.H)), "提前", ReSekaiIcon.None, Look.Panel, tip: "提前一帧")) NudgeKey(-1);
			if (ReSekaiGui.Button(row.Left(ReSekaiGui.ButtonWidth("延后", ReSekaiIcon.None, 13, row.H)), "延后", ReSekaiIcon.None, Look.Panel, tip: "延后一帧")) NudgeKey(1);
			if (!narrow)
			{
				row.Space(4f);
				ReSekaiGui.Text(row.Left(ReSekaiGui.Measure("进入方式", 12) + 2f), "进入方式", 12, ReSekaiGui.TextDim);
			}
			int ease = ReSekaiGui.Segmented(row.Left(ReSekaiGui.SegmentedWidth(EaseLabels)), EaseLabels, (int)selectedKey.ease, 13, (int)KeyEase.Cut, EaseTips);
			if (ease >= 0) SetKeyEase((KeyEase)ease);
			string overwrite = narrow ? "覆盖" : "用当前机位覆盖";
			if (ReSekaiGui.Button(row.Left(ReSekaiGui.ButtonWidth(overwrite, ReSekaiIcon.Camera, 13, row.H)), overwrite, ReSekaiIcon.Camera, Look.Panel, tip: "用现在的机位替换这个关键帧"))
			{
				OverwriteKey();
			}
			string delete = tiny ? null : "删除";
			if (ReSekaiGui.Button(row.Left(ReSekaiGui.ButtonWidth(delete, ReSekaiIcon.Trash, 13, row.H)), delete, ReSekaiIcon.Trash, Look.Danger, tip: "删除关键帧（Delete）")) DeleteSelectedKey();
		}

		/// <summary>The whole show under the timeline, with the time at its right end.</summary>
		private void DrawOverview(Rect line)
		{
			ReSekaiClock clock = player.Clock;
			long shown = (IsScrubbing ? scrubTargetMs : clock.CurrentTimeMs) - clock.StartMs;
			string now = ReSekaiClock.FormatTimeMs(shown);
			string total = " / " + ReSekaiClock.FormatClock(clock.EndMs - clock.StartMs);
			float nowW = ReSekaiGui.Measure(now, 14), totalW = ReSekaiGui.Measure(total, 14);
			float timeW = nowW + totalW + 4f;
			DrawScrubber(new Rect(line.x + 2f, line.y + 4f, line.width - timeW - 18f, line.height - 8f), true);
			float tx = line.xMax - timeW;
			ReSekaiGui.Text(new Rect(tx, line.y, nowW + 2f, line.height), now, 14, ReSekaiGui.TextColor);
			ReSekaiGui.Text(new Rect(tx + nowW, line.y, totalW + 2f, line.height), total, 14, new Color32(0x8B, 0x94, 0xA3, 0xFF));
		}

		// ------------------------------------------------------------------ timeline

		private void DrawTimeline(Rect r)
		{
			ReSekaiClock clock = player.Clock;
			Event e = Event.current;
			if (e.type == EventType.Repaint) FollowPlayhead();
			ClampView();

			Rect ruler = new Rect(r.x, r.y, r.width, 18f);
			Rect chapters = new Rect(r.x, ruler.yMax + 2f, r.width, 16f);
			Rect track = new Rect(r.x, chapters.yMax + 4f, r.width, Mathf.Max(24f, r.yMax - chapters.yMax - 4f));
			double start = viewStartMs, span = viewSpanMs, end = start + span;
			float X(double ms) => r.x + (float)((ms - start) / span * r.width);
			double Ms(float x) => start + (x - r.x) / r.width * span;
			bool Visible(double a, double b) => b >= start && a <= end;

			if (e.type == EventType.Repaint)
			{
				DrawRuler(ruler, X);
				DrawChapterStrip(chapters, X, Visible);
				DrawShots(track, X, Visible);
				long head = IsScrubbing ? scrubTargetMs : clock.CurrentTimeMs;
				if (Visible(head, head))
				{
					float hx = X(head);
					ReSekaiGui.Fill(new Rect(hx - 1f, ruler.y + 8f, 2f, track.yMax - ruler.y - 8f), Color.white);
					string tag = ReSekaiClock.FormatTimeMs(head - clock.StartMs);
					float tw = ReSekaiGui.Measure(tag, 11, true) + 12f;
					Rect tagRect = new Rect(Mathf.Clamp(hx - tw / 2f, r.x, r.xMax - tw), ruler.y, tw, 17f);
					ReSekaiGui.Round(tagRect, 4f, Color.white);
					ReSekaiGui.Text(tagRect, tag, 11, new Color(0.06f, 0.07f, 0.1f, 1f), true, TextAnchor.MiddleCenter);
				}
				if (timelineDrag == TimelineDrag.Key && keyMoved && selectedKey != null)
				{
					string text = FormatEditTime(selectedKey.timeMs);
					float w = ReSekaiGui.Measure(text, 13) + 24f;
					Rect tip = new Rect(Mathf.Clamp(X(selectedKey.timeMs) - w / 2f, r.x, r.xMax - w), track.y - 34f, w, 28f);
					ReSekaiGui.Round(tip, 8f, new Color(0.03f, 0.035f, 0.05f, 0.96f));
					ReSekaiGui.Text(tip, text, 13, ReSekaiGui.TextColor, false, TextAnchor.MiddleCenter);
				}
			}
			HandleTimelineInput(r, track, X, Ms);
		}

		private void DrawRuler(Rect ruler, Func<double, float> X)
		{
			ReSekaiClock clock = player.Clock;
			double step = RulerSteps[RulerSteps.Length - 1];
			double wanted = viewSpanMs / Math.Max(1f, ruler.width / 90f);
			for (int i = 0; i < RulerSteps.Length; i++)
			{
				if (RulerSteps[i] >= wanted)
				{
					step = RulerSteps[i];
					break;
				}
			}
			double minor = step / 5.0;
			double first = Math.Ceiling((viewStartMs - clock.StartMs) / minor) * minor + clock.StartMs;
			double end = viewStartMs + viewSpanMs;
			int guard = 0;
			for (double t = first; t <= end && guard < 400; t += minor, guard++)
			{
				long rel = (long)Math.Round(t - clock.StartMs);
				bool major = Math.Abs(rel / step - Math.Round(rel / step)) < 1e-6;
				float x = X(t);
				ReSekaiGui.Fill(new Rect(x, ruler.yMax - (major ? 8f : 4f), 1f, major ? 8f : 4f), new Color(1f, 1f, 1f, major ? 0.5f : 0.22f));
				if (major)
				{
					long totalCs = rel / 10L;
					string text = step < 1000.0
						? $"{totalCs / 6000L}:{totalCs / 100L % 60L:00}.{totalCs / 10L % 10L}"
						: $"{rel / 60000L}:{rel / 1000L % 60L:00}";
					ReSekaiGui.Text(new Rect(x + 4f, ruler.y - 1f, 70f, 14f), text, 11, ReSekaiGui.TextDim);
				}
			}
			// Frame ticks once a frame is wide enough to aim at.
			double pxPerFrame = ruler.width / viewSpanMs * ReSekaiReplayTimeline.FrameMs;
			if (pxPerFrame >= 6.0)
			{
				double f0 = Math.Ceiling((viewStartMs - clock.StartMs) / ReSekaiReplayTimeline.FrameMs);
				for (double f = f0; clock.StartMs + f * ReSekaiReplayTimeline.FrameMs <= end; f++)
				{
					ReSekaiGui.Fill(new Rect(X(clock.StartMs + f * ReSekaiReplayTimeline.FrameMs), ruler.yMax - 2f, 1f, 2f), new Color(1f, 1f, 1f, 0.35f));
				}
			}
		}

		private void DrawChapterStrip(Rect strip, Func<double, float> X, Func<double, double, bool> visible)
		{
			var chapters = Timeline.Chapters;
			for (int i = 0; i < chapters.Count; i++)
			{
				var ch = chapters[i];
				if (!visible(ch.startMs, ch.endMs)) continue;
				float x0 = Mathf.Max(strip.x, X(ch.startMs)), x1 = Mathf.Min(strip.xMax, X(ch.endMs));
				if (x1 - x0 < 1f) continue;
				Rect block = new Rect(x0, strip.y, x1 - x0 - 2f, strip.height);
				ReSekaiGui.Round(block, 4f, ch.isWaitOrFinal ? new Color(1f, 1f, 1f, 0.05f) : new Color(0.43f, 0.51f, 0.71f, i % 2 == 0 ? 0.28f : 0.38f));
				if (block.width > 30f) ReSekaiGui.Text(new Rect(block.x + 8f, block.y, block.width - 12f, block.height), ch.label, 11, new Color32(0xC9, 0xD3, 0xEA, 0xFF), false, TextAnchor.MiddleLeft, true);
			}
		}

		/// <summary>
		/// Shots (split by cuts) alternate in shade and are numbered; between keyframes a line coloured by how the camera
		/// moves, or dashes where the shot holds still before a cut.
		/// </summary>
		private void DrawShots(Rect track, Func<double, float> X, Func<double, double, bool> visible)
		{
			ReSekaiClock clock = player.Clock;
			var keys = Timeline.Keyframes;
			ReSekaiGui.Round(track, 8f, new Color(1f, 1f, 1f, 0.03f));
			float midY = track.y + track.height * 0.62f;

			if (keys.Count > 0)
			{
				int shot = 0;
				double shotStart = clock.StartMs;
				for (int i = 1; i <= keys.Count; i++)
				{
					bool boundary = i == keys.Count || keys[i].ease == KeyEase.Cut;
					if (!boundary) continue;
					double shotEnd = i == keys.Count ? clock.EndMs : keys[i].timeMs;
					if (visible(shotStart, shotEnd))
					{
						float x0 = Mathf.Max(track.x, X(shotStart)), x1 = Mathf.Min(track.xMax, X(shotEnd));
						if (x1 - x0 > 1f)
						{
							if (shot % 2 == 1) ReSekaiGui.Round(new Rect(x0, track.y, x1 - x0, track.height), 6f, new Color(1f, 1f, 1f, 0.05f));
							if (x1 - x0 > 54f) ReSekaiGui.Text(new Rect(x0 + 6f, track.y + 2f, x1 - x0 - 10f, 15f), $"镜头 {shot + 1}", 11, ReSekaiGui.TextFaint, false, TextAnchor.MiddleLeft, true);
						}
					}
					shot++;
					shotStart = shotEnd;
				}
			}

			for (int i = 0; i + 1 < keys.Count; i++)
			{
				CamKey a = keys[i], b = keys[i + 1];
				if (!visible(a.timeMs, b.timeMs)) continue;
				float x0 = Mathf.Max(track.x, X(a.timeMs)), x1 = Mathf.Min(track.xMax, X(b.timeMs));
				if (x1 <= x0) continue;
				string label;
				Color ink;
				if (b.ease == KeyEase.Cut)
				{
					// The previous shot holds still until the cut.
					ReSekaiGui.Dashed(new Rect(x0, midY - 0.5f, x1 - x0, 1f), new Color(1f, 1f, 1f, 0.45f));
					label = "停住";
					ink = HoldInk;
				}
				else
				{
					Color color = b.ease == KeyEase.Smooth ? SmoothColor : b.ease == KeyEase.Ease ? EaseColor : LinearColor;
					ReSekaiGui.Round(new Rect(x0, midY - 1.5f, x1 - x0, 3f), 1.5f, color);
					label = EaseLabel(b.ease);
					ink = EaseInk(b.ease);
				}
				if (x1 - x0 > 64f) ReSekaiGui.Text(new Rect((x0 + x1) / 2f - 40f, midY - 21f, 80f, 15f), label, 11, ink, false, TextAnchor.MiddleCenter);
			}

			for (int i = 0; i < keys.Count; i++)
			{
				CamKey k = keys[i];
				if (!visible(k.timeMs, k.timeMs)) continue;
				float x = X(k.timeMs);
				bool cut = i > 0 && k.ease == KeyEase.Cut;
				if (cut) ReSekaiGui.Fill(new Rect(x - 1f, track.y, 2f, track.height), ReSekaiGui.CutColor);
				Rect at = new Rect(x - 10f, midY - 10f, 20f, 20f);
				if (k == selectedKey) ReSekaiIcons.Draw(at, ReSekaiIcon.Diamond, Color.white, 19f);
				ReSekaiIcons.Draw(at, ReSekaiIcon.Diamond, cut ? ReSekaiGui.CutColor : ReSekaiGui.KeyColor, 13f);
			}
		}

		private CamKey HitKey(Vector2 mouse, Rect track, Func<double, float> X)
		{
			if (mouse.y < track.y - 6f || mouse.y > track.yMax + 6f) return null;
			CamKey best = null;
			float bestDistance = 9f;
			foreach (CamKey k in Timeline.Keyframes)
			{
				float d = Mathf.Abs(X(k.timeMs) - mouse.x);
				if (d < bestDistance || (k == selectedKey && d <= bestDistance + 0.5f))
				{
					best = k;
					bestDistance = d;
				}
			}
			return best;
		}

		private void HandleTimelineInput(Rect area, Rect track, Func<double, float> X, Func<float, double> Ms)
		{
			Event e = Event.current;
			int id = timelineControlId;
			switch (e.GetTypeForControl(id))
			{
				case EventType.ScrollWheel:
					if (!GUI.enabled || !area.Contains(e.mousePosition)) break;
					if (e.shift || Mathf.Abs(e.delta.x) > Mathf.Abs(e.delta.y))
					{
						float amount = Mathf.Abs(e.delta.x) > Mathf.Abs(e.delta.y) ? e.delta.x : e.delta.y;
						viewStartMs += amount * viewSpanMs * 0.04;
						ClampView();
					}
					else
					{
						ZoomView(Math.Pow(1.15, e.delta.y), Ms(e.mousePosition.x));
					}
					e.Use();
					break;
				case EventType.MouseDown:
					if (!GUI.enabled || !area.Contains(e.mousePosition)) break;
					GUIUtility.hotControl = id;
					dragStartX = e.mousePosition.x;
					if (e.button != 0)
					{
						timelineDrag = TimelineDrag.Pan;
					}
					else
					{
						CamKey hit = HitKey(e.mousePosition, track, X);
						if (hit != null)
						{
							selectedKey = hit;
							keyMoved = false;
							timelineDrag = TimelineDrag.Key;
						}
						else
						{
							if (track.Contains(e.mousePosition)) selectedKey = null;
							timelineDrag = TimelineDrag.Scrub;
							ScrubTimeline(Ms(e.mousePosition.x));
						}
					}
					e.Use();
					break;
				case EventType.MouseDrag:
					if (GUIUtility.hotControl != id) break;
					if (timelineDrag == TimelineDrag.Pan)
					{
						viewStartMs -= e.delta.x / area.width * viewSpanMs;
						ClampView();
					}
					else if (timelineDrag == TimelineDrag.Key && selectedKey != null)
					{
						if (!keyMoved && Mathf.Abs(e.mousePosition.x - dragStartX) > 4f)
						{
							keyMoved = true;
							Timeline.BeginDrag();
						}
						if (keyMoved) Timeline.MoveKeyframe(selectedKey, SnapMs(Ms(e.mousePosition.x)));
					}
					else if (timelineDrag == TimelineDrag.Scrub)
					{
						ScrubTimeline(Ms(e.mousePosition.x));
					}
					e.Use();
					break;
				case EventType.MouseUp:
					if (GUIUtility.hotControl != id) break;
					GUIUtility.hotControl = 0;
					FinishTimelineDrag(true);
					e.Use();
					break;
				case EventType.Repaint:
					// Lost the mouse to something else (a dialog, the window losing focus).
					if (timelineDrag != TimelineDrag.None && GUIUtility.hotControl != id) FinishTimelineDrag(false);
					break;
			}
		}

		private void ScrubTimeline(double ms)
		{
			scrubTargetMs = SnapMs(ms);
			player.ScrubPreview(scrubTargetMs);
		}

		private void FinishTimelineDrag(bool released)
		{
			TimelineDrag drag = timelineDrag;
			timelineDrag = TimelineDrag.None;
			if (drag == TimelineDrag.Key && selectedKey != null)
			{
				if (keyMoved)
				{
					Timeline.EndDrag();
					player.SaveKeyframes();
					Toast($"关键帧移到 {FormatEditTime(selectedKey.timeMs)}", 1.5f);
				}
				else if (released)
				{
					GoToKeyframe(selectedKey);
				}
				keyMoved = false;
			}
			else if (drag == TimelineDrag.Scrub && released)
			{
				player.Seek(scrubTargetMs);
			}
		}

		// ------------------------------------------------------------------ keyframe list and schemes (camera drawer)

		private void DrawKeyframeList()
		{
			ReSekaiReplayTimeline tl = Timeline;
			var keyframes = tl.Keyframes;
			ReSekaiGui.LHeading($"关键帧 {keyframes.Count}", "自动保存");
			if (!editMode) ReSekaiGui.LCaption("顶部「镜头编辑」打开时间轴，可以选中、拖动关键帧，设切镜和插值。");
			int remove = -1;
			for (int i = 0; i < keyframes.Count; i++)
			{
				CamKey k = keyframes[i];
				Rect r = ReSekaiGui.LRect(32f);
				bool cut = i > 0 && k.ease == KeyEase.Cut;
				bool selected = k == selectedKey;
				if (ReSekaiGui.ListRow(r, selected, 0x4B00 + i, r.width - 34f)) GoToKeyframe(k);
				float x = r.x + 10f;
				ReSekaiIcons.Draw(new Rect(x, r.y, 10f, r.height), ReSekaiIcon.Diamond, selected ? Color.white : cut ? ReSekaiGui.CutColor : ReSekaiGui.KeyColor, 10f);
				ReSekaiGui.Text(new Rect(x + 16f, r.y, 70f, r.height), ReSekaiClock.FormatTimeMs(k.timeMs - player.Clock.StartMs), 13, ReSekaiGui.TextColor);
				ReSekaiGui.Text(new Rect(x + 86f, r.y, 80f, r.height), $"视角 {k.fov:F0}°", 12, ReSekaiGui.TextDim);
				if (i > 0) ReSekaiGui.Text(new Rect(r.xMax - 96f, r.y, 58f, r.height), EaseLabel(k.ease), 12, EaseInk(k.ease), false, TextAnchor.MiddleRight);
				if (ReSekaiGui.Button(new Rect(r.xMax - 31f, r.y + 2f, 28f, 28f), null, ReSekaiIcon.Trash, Look.Ghost, tip: "删除这个关键帧")) remove = i;
			}
			if (remove >= 0)
			{
				CamKey k = keyframes[remove];
				tl.RemoveKeyframeAt(remove);
				if (k == selectedKey) selectedKey = null;
				player.SaveKeyframes();
			}
			buttonEnabled[0] = tl.CanUndo;
			buttonEnabled[1] = tl.CanRedo;
			buttonEnabled[2] = keyframes.Count > 0;
			int pick = ReSekaiGui.LButtonRow(HistoryLabels, HistoryIcons, 34f, buttonEnabled);
			if (pick == 0) UndoEdit();
			else if (pick == 1) RedoEdit();
			else if (pick == 2)
			{
				Ask($"删除全部 {keyframes.Count} 个关键帧？（可以撤销）", () =>
				{
					tl.ClearKeyframes();
					selectedKey = null;
					player.SaveKeyframes();
				});
			}
		}

		private void DrawSchemeSection()
		{
			int liveId = player.ContentId;
			if (liveId <= 0) return;
			GUILayout.Space(4f);
			ReSekaiGui.LSeparator();
			ReSekaiGui.LHeading("镜头方案");
			ReSekaiGui.LCaption("关键帧随时自动保存；另存为方案可以留下多个版本，载入后可以撤销。");
			if (schemeNameInput == null) schemeNameInput = $"方案 {DateTime.Now:MMdd-HHmm}";
			schemeNameInput = ReSekaiGui.LTextField(SchemeFieldName, schemeNameInput, 40);
			string clean = ReSekaiReplayTimeline.CleanSchemeName(schemeNameInput);
			Rect buttons = ReSekaiGui.LRect(34f);
			bool enabled = GUI.enabled;
			GUI.enabled = enabled && clean.Length > 0 && Timeline.Keyframes.Count > 0;
#if UNITY_STANDALONE || UNITY_EDITOR
			Rect save = new Rect(buttons.x, buttons.y, buttons.width - 118f, buttons.height);
#else
			Rect save = buttons;
#endif
			if (ReSekaiGui.Button(save, "另存为方案", ReSekaiIcon.Plus)) SaveScheme(clean);
			GUI.enabled = enabled;
#if UNITY_STANDALONE || UNITY_EDITOR
			if (ReSekaiGui.Button(new Rect(buttons.xMax - 112f, buttons.y, 112f, buttons.height), "打开文件夹", ReSekaiIcon.Folder))
			{
				OpenFolder(ReSekaiReplayTimeline.GetSchemeDirectory(liveId));
			}
#endif

			if (schemeCache == null) RefreshSchemes();
			if (schemeCache.Count == 0) ReSekaiGui.LCaption("还没有保存的方案");
			for (int i = 0; i < schemeCache.Count; i++)
			{
				string scheme = schemeCache[i];
				Rect r = ReSekaiGui.LRect(34f);
				if (ReSekaiGui.ListRow(r, false, 0x5C00 + i, r.width - 34f))
				{
					Ask($"载入方案「{scheme}」？\n当前关键帧会被替换（可以撤销）。", () => LoadScheme(scheme));
				}
				ReSekaiGui.Text(new Rect(r.x + 10f, r.y, r.width - 50f, r.height), scheme, 14, ReSekaiGui.TextColor, false, TextAnchor.MiddleLeft, true);
				if (ReSekaiGui.Button(new Rect(r.xMax - 31f, r.y + 3f, 28f, 28f), null, ReSekaiIcon.Trash, Look.Ghost, tip: "删除方案"))
				{
					Ask($"删除方案「{scheme}」？", () => DeleteScheme(scheme));
				}
			}
		}

		private void RefreshSchemes()
		{
			try
			{
				schemeCache = ReSekaiReplayTimeline.ListSchemes(player.ContentId);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				schemeCache = new List<string>();
			}
		}

		private void SaveScheme(string name)
		{
			if (schemeCache != null && schemeCache.Any(s => string.Equals(s, name, StringComparison.OrdinalIgnoreCase)))
			{
				Ask($"方案「{name}」已存在，覆盖它？", () => WriteScheme(name));
				return;
			}
			WriteScheme(name);
		}

		private void WriteScheme(string name)
		{
			try
			{
				Timeline.SaveScheme(player.ContentId, player.ContentTitle, name);
				GUIUtility.keyboardControl = 0;
				schemeNameInput = null;
				Toast($"已保存方案「{name}」", 2f);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				Toast("保存失败：" + ex.Message, 5f);
			}
			schemeCache = null;
		}

		private void LoadScheme(string name)
		{
			try
			{
				Timeline.LoadScheme(player.ContentId, name);
				selectedKey = null;
				Timeline.PathPlaybackEnabled = true;
				player.SaveKeyframes();
				Toast($"已载入方案「{name}」（{Timeline.Keyframes.Count} 个关键帧，可以撤销）", 3f);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				Toast("载入失败：" + ex.Message, 5f);
				schemeCache = null;
			}
		}

		private void DeleteScheme(string name)
		{
			try
			{
				ReSekaiReplayTimeline.DeleteScheme(player.ContentId, name);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				Toast("删除失败：" + ex.Message, 5f);
			}
			schemeCache = null;
		}

		private void OpenFolder(string folder)
		{
			try
			{
				Directory.CreateDirectory(folder);
				Application.OpenURL("file:///" + folder.Replace('\\', '/'));
			}
			catch (Exception ex)
			{
				Toast("打不开：" + ex.Message, 5f);
			}
		}
	}
}
