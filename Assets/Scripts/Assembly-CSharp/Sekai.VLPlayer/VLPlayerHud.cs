using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Sekai.VLPlayer
{
	/// <summary>On-screen controls of the player. Never part of the rendered picture.</summary>
	public class VLPlayerHud : MonoBehaviour
	{
		private enum Drawer { None, Camera, Chapters, Output }

		private static readonly float[] Speeds = { 0.25f, 0.5f, 1f, 2f };

		private VLPlayerController player;
		private bool hudVisible = true;
		private Drawer drawer = Drawer.None;
		private Vector2 drawerScroll;
		private string toast = string.Empty;
		private float toastUntil;
		private bool scrubbing;
		private long scrubTargetMs;
		private string confirmText;
		private Action confirmAction;
		private long rangeStartMs = -1L;
		private long rangeEndMs = -1L;

		// Rectangles the HUD owns, in GUI units. Built while drawing, read by the camera on the next touch.
		private readonly List<Rect> hitRects = new List<Rect>();
		private readonly List<Rect> nextHitRects = new List<Rect>();
		private Rect holdUpRect;
		private Rect holdDownRect;

		public void Setup(VLPlayerController owner)
		{
			player = owner;
		}

		public void Toast(string message, float seconds = 3f)
		{
			toast = message;
			toastUntil = Time.realtimeSinceStartup + seconds;
		}

		public bool IsOverUi(Vector2 screenPoint)
		{
			if (confirmText != null || scrubbing) return true;
			Vector2 p = VLGui.ScreenToGui(screenPoint);
			for (int i = 0; i < hitRects.Count; i++)
			{
				if (hitRects[i].Contains(p)) return true;
			}
			return false;
		}

		public void HandleKeyboard()
		{
			if (Input.GetKeyDown(KeyCode.Escape)) Back();
			if (confirmText != null || player.IsRecorderBusy) return;
			if (Input.GetKeyDown(KeyCode.H)) hudVisible = !hudVisible;
			if (Input.GetKeyDown(KeyCode.Space)) player.TogglePause();
			if (Input.GetKeyDown(KeyCode.K)) player.CaptureKeyframe();
			bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
			if (Input.GetKeyDown(KeyCode.LeftArrow)) { if (shift) player.Seek(player.Clock.CurrentTimeMs - 5000L); else player.StepFrame(-1); }
			if (Input.GetKeyDown(KeyCode.RightArrow)) { if (shift) player.Seek(player.Clock.CurrentTimeMs + 5000L); else player.StepFrame(1); }
		}

		private void Update()
		{
			if (player.Phase != VLPlayerController.PlayerPhase.Ready)
			{
				if (Input.GetKeyDown(KeyCode.Escape)) player.ReturnToDashboard();
				return;
			}
			player.FreeCamera.InputLocked = player.IsVideoRendering || confirmText != null;
			// Raw touches, so holding a button works while another finger looks around.
			float vertical = 0f;
			if (hudVisible)
			{
				if (Input.touchCount > 0)
				{
					for (int i = 0; i < Input.touchCount; i++)
					{
						Vector2 p = VLGui.ScreenToGui(Input.GetTouch(i).position);
						if (holdUpRect.Contains(p)) vertical += 1f;
						if (holdDownRect.Contains(p)) vertical -= 1f;
					}
				}
				else if (Input.GetMouseButton(0))
				{
					Vector2 p = VLGui.ScreenToGui(Input.mousePosition);
					if (holdUpRect.Contains(p)) vertical += 1f;
					if (holdDownRect.Contains(p)) vertical -= 1f;
				}
			}
			player.FreeCamera.HoldVertical = vertical;
		}

		/// <summary>Android back / Escape: closes the innermost thing first, leaving asks.</summary>
		private void Back()
		{
			if (confirmText != null) { confirmText = null; return; }
			if (player.IsRecorderBusy) { Ask("停止录制？", player.Recorder.Cancel); return; }
			if (!hudVisible) { hudVisible = true; return; }
			if (drawer != Drawer.None) { drawer = Drawer.None; return; }
			Ask("退出演出，返回列表？", player.ReturnToDashboard);
		}

		private void Ask(string text, Action action)
		{
			confirmText = text;
			confirmAction = action;
		}

		private Rect Claim(Rect rect)
		{
			if (Event.current.type == EventType.Repaint) nextHitRects.Add(rect);
			return rect;
		}

		private void OnGUI()
		{
			VLGui.Begin();
			switch (player.Phase)
			{
				case VLPlayerController.PlayerPhase.Loading: DrawLoading(); break;
				case VLPlayerController.PlayerPhase.Failed: DrawFailure(); break;
				case VLPlayerController.PlayerPhase.Ready: DrawPlayer(); break;
			}
			VLGui.End();
			if (Event.current.type == EventType.Repaint)
			{
				hitRects.Clear();
				hitRects.AddRange(nextHitRects);
				nextHitRects.Clear();
			}
		}

		private void DrawLoading()
		{
			VLGui.Fill(VLGui.Full, Color.black);
			Rect box = new Rect(VLGui.Area.center.x - 180f, VLGui.Area.center.y - 50f, 360f, 100f);
			GUI.Label(new Rect(box.x, box.y, box.width, 30f), player.VirtualLiveName, VLGui.Center);
			GUI.Label(new Rect(box.x, box.y + 30f, box.width, 26f), player.LoadingText + "…", VLGui.Center);
			DrawBar(new Rect(box.x, box.y + 64f, box.width, 8f), player.LoadingProgress);
			if (GUI.Button(new Rect(box.center.x - 60f, box.y + 86f, 120f, 36f), "取消", VLGui.Button)) player.ReturnToDashboard();
		}

		private void DrawFailure()
		{
			VLGui.Fill(VLGui.Full, Color.black);
			float w = Mathf.Min(620f, VLGui.Area.width - 40f);
			Rect box = new Rect(VLGui.Area.center.x - w / 2f, VLGui.Area.center.y - 120f, w, 240f);
			GUI.Box(box, GUIContent.none, VLGui.Panel);
			GUI.Label(new Rect(box.x + 16f, box.y + 12f, w - 32f, 30f), "演出加载失败", VLGui.Title);
			GUI.Label(new Rect(box.x + 16f, box.y + 46f, w - 32f, 130f), player.FailureText, VLGui.Block);
			if (GUI.Button(new Rect(box.center.x - 80f, box.yMax - 52f, 160f, 40f), "返回列表", VLGui.Primary)) player.ReturnToDashboard();
		}

		private static void DrawBar(Rect rect, float value)
		{
			VLGui.Fill(rect, new Color(1f, 1f, 1f, 0.15f));
			VLGui.Fill(new Rect(rect.x, rect.y, rect.width * Mathf.Clamp01(value), rect.height), new Color(0.2f, 0.75f, 0.75f, 1f));
		}

		private void DrawPlayer()
		{
			bool modal = confirmText != null;
			GUI.enabled = !modal;
			Rect area = VLGui.Area;
			if (player.IsRecorderBusy)
			{
				DrawRecorderBanner(area);
			}
			else if (!hudVisible)
			{
				holdUpRect = holdDownRect = Rect.zero;
				if (GUI.Button(Claim(new Rect(area.xMax - 84f, area.y + 8f, 76f, 36f)), "显示 UI", VLGui.Button)) hudVisible = true;
			}
			else
			{
				DrawTopBar(area);
				DrawMovePad(area);
				if (drawer != Drawer.None) DrawDrawer(area);
				DrawTransport(area);
			}
			DrawToast(area);
			GUI.enabled = true;
			if (modal) DrawConfirm(area);
		}

		private void DrawRecorderBanner(Rect area)
		{
			holdUpRect = holdDownRect = Rect.zero;
			float w = Mathf.Min(560f, area.width - 24f);
			Rect box = Claim(new Rect(area.center.x - w / 2f, area.y + 10f, w, 96f));
			GUI.Box(box, GUIContent.none, VLGui.Panel);
			GUI.Label(new Rect(box.x + 12f, box.y + 8f, w - 24f, 26f), player.Recorder.StatusText, VLGui.Label);
			DrawBar(new Rect(box.x + 12f, box.y + 40f, w - 24f, 8f), player.Recorder.Progress);
			if (GUI.Button(new Rect(box.xMax - 112f, box.y + 54f, 100f, 34f), "停止", VLGui.Button)) Ask("停止录制？已渲染的部分会保留。", player.Recorder.Cancel);
			GUI.Label(new Rect(box.x + 12f, box.y + 56f, w - 136f, 30f), "录制期间请不要切到后台", VLGui.Small);
		}

		private void DrawTopBar(Rect area)
		{
			Rect bar = Claim(new Rect(area.x, area.y, area.width, 52f));
			GUI.Box(bar, GUIContent.none, VLGui.Panel);
			GUILayout.BeginArea(new Rect(bar.x + 8f, bar.y + 6f, bar.width - 16f, 40f));
			GUILayout.BeginHorizontal();
			if (VLGui.Btn("← 返回", 76f)) Ask("退出演出，返回列表？", player.ReturnToDashboard);
			var chapter = player.ReplayTimeline.GetChapterAt(player.Clock.CurrentTimeMs);
			GUILayout.Label($"{player.VirtualLiveName}　{chapter?.label}", VLGui.Line, GUILayout.MinWidth(10f), GUILayout.ExpandWidth(true), GUILayout.Height(36f));
			DrawerButton("镜头", Drawer.Camera);
			DrawerButton("章节", Drawer.Chapters);
			DrawerButton("画面与录制", Drawer.Output, 104f);
			if (VLGui.Btn("隐藏", 60f)) hudVisible = false;
			GUILayout.EndHorizontal();
			GUILayout.EndArea();
		}

		private void DrawerButton(string text, Drawer target, float width = 60f)
		{
			if (!VLGui.Toggle(text, drawer == target, width)) return;
			drawer = drawer == target ? Drawer.None : target;
			drawerScroll = Vector2.zero;
		}

		private void DrawMovePad(Rect area)
		{
			// Desktop has Q/E; on touch the stick appears under the thumb and only up/down need buttons.
			float y = area.yMax - 250f;
			holdUpRect = Claim(new Rect(area.x + 12f, y, 52f, 46f));
			holdDownRect = Claim(new Rect(area.x + 12f, y + 52f, 52f, 46f));
			GUI.Box(holdUpRect, "上升", VLGui.Button);
			GUI.Box(holdDownRect, "下降", VLGui.Button);
			VLFreeCamera cam = player.FreeCamera;
			if (cam.StickActive)
			{
				float r = VLFreeCamera.StickRadiusPixels / VLGui.Scale;
				Vector2 origin = VLGui.ScreenToGui(cam.StickOrigin);
				Vector2 knob = origin + Vector2.ClampMagnitude(VLGui.ScreenToGui(cam.StickPosition) - origin, r);
				VLGui.Fill(new Rect(origin.x - r, origin.y - r, r * 2f, r * 2f), new Color(1f, 1f, 1f, 0.12f));
				VLGui.Fill(new Rect(knob.x - 18f, knob.y - 18f, 36f, 36f), new Color(1f, 1f, 1f, 0.45f));
			}
		}

		private void DrawTransport(Rect area)
		{
			VLClock clock = player.Clock;
			bool narrow = area.width < 840f;
			float height = narrow ? 138f : 100f;
			Rect bar = Claim(new Rect(area.x, area.yMax - height, area.width, height));
			GUI.Box(bar, GUIContent.none, VLGui.Panel);

			DrawScrubber(new Rect(bar.x + 14f, bar.y + 8f, bar.width - 28f, 34f));

			GUILayout.BeginArea(new Rect(bar.x + 10f, bar.y + 50f, bar.width - 20f, height - 54f));
			GUILayout.BeginHorizontal();
			if (VLGui.Btn("上一章", 64f, 40f)) player.JumpChapter(-1);
			if (VLGui.Btn("−1帧", 52f, 40f)) player.StepFrame(-1);
			if (GUILayout.Button(clock.IsPaused ? "▶ 播放" : "❚❚ 暂停", VLGui.Primary, GUILayout.Width(92f), GUILayout.Height(40f))) player.TogglePause();
			if (VLGui.Btn("+1帧", 52f, 40f)) player.StepFrame(1);
			if (VLGui.Btn("下一章", 64f, 40f)) player.JumpChapter(1);
			long shown = (scrubbing ? scrubTargetMs : clock.CurrentTimeMs) - clock.StartMs;
			GUILayout.Label($"{VLClock.FormatTimeMs(shown)} / {VLClock.FormatClock(clock.EndMs - clock.StartMs)}", VLGui.Label, GUILayout.Width(150f), GUILayout.Height(40f));
			if (narrow)
			{
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
			}
			foreach (float speed in Speeds)
			{
				if (VLGui.Toggle($"{speed:0.##}x", Mathf.Approximately(clock.PlaybackSpeed, speed), 60f, 40f))
				{
					player.SetSpeed(speed);
					if (!player.IsNormalSpeed) Toast("变速时静音，恢复 1x 后有声音");
				}
			}
			GUILayout.FlexibleSpace();
			if (VLGui.Btn($"+ 关键帧 ({player.ReplayTimeline.Keyframes.Count})", 118f, 40f)) player.CaptureKeyframe();
			if (VLGui.Toggle(player.ReplayTimeline.PathPlaybackEnabled ? "镜头路径 开" : "镜头路径 关", player.ReplayTimeline.PathPlaybackEnabled, 104f, 40f))
			{
				player.ReplayTimeline.PathPlaybackEnabled = !player.ReplayTimeline.PathPlaybackEnabled;
			}
			GUILayout.EndHorizontal();
			GUILayout.EndArea();
		}

		private void DrawScrubber(Rect rect)
		{
			VLClock clock = player.Clock;
			double span = Math.Max(1L, clock.EndMs - clock.StartMs);
			float ToX(long ms) => rect.x + (float)((ms - clock.StartMs) / span) * rect.width;
			Rect track = new Rect(rect.x, rect.y + 14f, rect.width, 8f);

			VLGui.Fill(track, new Color(1f, 1f, 1f, 0.16f));
			var chapters = player.ReplayTimeline.Chapters;
			for (int i = 0; i < chapters.Count; i++)
			{
				if (chapters[i].isWaitOrFinal) continue;
				float x0 = ToX(chapters[i].startMs), x1 = ToX(Math.Min(clock.EndMs, chapters[i].endMs));
				VLGui.Fill(new Rect(x0, track.y, Mathf.Max(1f, x1 - x0 - 1f), track.height), new Color(1f, 1f, 1f, i % 2 == 0 ? 0.16f : 0.26f));
			}
			long shown = scrubbing ? scrubTargetMs : clock.CurrentTimeMs;
			VLGui.Fill(new Rect(track.x, track.y, ToX(shown) - track.x, track.height), new Color(0.2f, 0.75f, 0.75f, 1f));

			Event e = Event.current;
			var keyframes = player.ReplayTimeline.Keyframes;
			for (int i = 0; i < keyframes.Count; i++)
			{
				float x = ToX(keyframes[i].timeMs);
				VLGui.Fill(new Rect(x - 3f, rect.y, 6f, 10f), new Color(1f, 0.8f, 0.2f, 1f));
				if (GUI.enabled && e.type == EventType.MouseDown && new Rect(x - 8f, rect.y - 4f, 16f, 16f).Contains(e.mousePosition))
				{
					GoToKeyframe(i);
					e.Use();
					return;
				}
			}
			VLGui.Fill(new Rect(ToX(shown) - 5f, rect.y + 8f, 10f, 20f), Color.white);

			int id = GUIUtility.GetControlID(FocusType.Passive);
			switch (e.GetTypeForControl(id))
			{
				case EventType.MouseDown:
					if (GUI.enabled && e.button == 0 && rect.Contains(e.mousePosition))
					{
						GUIUtility.hotControl = id;
						scrubbing = true;
						Scrub(e.mousePosition.x, rect, span);
						e.Use();
					}
					break;
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == id)
					{
						Scrub(e.mousePosition.x, rect, span);
						e.Use();
					}
					break;
				case EventType.MouseUp:
					if (GUIUtility.hotControl == id)
					{
						GUIUtility.hotControl = 0;
						scrubbing = false;
						player.Seek(scrubTargetMs);
						e.Use();
					}
					break;
			}
			if (scrubbing && GUIUtility.hotControl != id && e.type == EventType.Repaint)
			{
				scrubbing = false;
			}
			if (scrubbing)
			{
				var chapter = player.ReplayTimeline.GetChapterAt(scrubTargetMs);
				Rect tip = new Rect(Mathf.Clamp(ToX(scrubTargetMs) - 90f, rect.x, rect.xMax - 180f), rect.y - 42f, 180f, 30f);
				GUI.Box(tip, GUIContent.none, VLGui.Panel);
				GUI.Label(tip, $"{VLClock.FormatClock(scrubTargetMs - clock.StartMs)} {chapter?.label}", VLGui.Center);
			}
		}

		private void Scrub(float mouseX, Rect rect, double span)
		{
			float t = Mathf.Clamp01((mouseX - rect.x) / rect.width);
			scrubTargetMs = player.Clock.StartMs + (long)(t * span);
			player.ScrubPreview(scrubTargetMs);
		}

		private void GoToKeyframe(int index)
		{
			var k = player.ReplayTimeline.Keyframes[index];
			player.Seek(k.timeMs);
			player.FreeCamera.SetPoseImmediate(k.Position, k.Rotation, k.fov, k.roll, k.lockOnCharIndex);
		}

		private void DrawDrawer(Rect area)
		{
			float w = Mathf.Min(380f, area.width * 0.5f);
			float bottom = area.width < 840f ? 146f : 108f;
			Rect box = Claim(new Rect(area.xMax - w, area.y + 58f, w, area.height - 58f - bottom));
			GUI.Box(box, GUIContent.none, VLGui.Panel);
			Rect inner = new Rect(box.x + 10f, box.y + 8f, box.width - 20f, box.height - 16f);
			drawerScroll = VLGui.DragScroll(1, inner, drawerScroll);
			GUILayout.BeginArea(inner);
			drawerScroll = GUILayout.BeginScrollView(drawerScroll);
			if (drawer == Drawer.Camera) DrawCameraTab();
			else if (drawer == Drawer.Chapters) DrawChaptersTab();
			else DrawOutputTab();
			GUILayout.EndScrollView();
			GUILayout.EndArea();
		}

		private static float Slider(string label, float value, float min, float max)
		{
			GUILayout.Label(label, VLGui.Small);
			return GUILayout.HorizontalSlider(value, min, max);
		}

		private void DrawCameraTab()
		{
			VLFreeCamera cam = player.FreeCamera;
			GUILayout.Label("机位", VLGui.Title);
			for (int i = 0; i < VLFreeCamera.Presets.Length; i++)
			{
				// Three on the first row, the side views on the second.
				if (i == 0 || i == 3) GUILayout.BeginHorizontal();
				if (VLGui.Btn(VLFreeCamera.Presets[i].Label)) cam.ApplyPreset(VLFreeCamera.Presets[i]);
				if (i == 2 || i == VLFreeCamera.Presets.Length - 1) GUILayout.EndHorizontal();
			}

			cam.FieldOfView = Slider($"视角 {cam.FieldOfView:F0}°", cam.FieldOfView, 10f, 110f);
			GUILayout.BeginHorizontal();
			GUILayout.BeginVertical();
			cam.Roll = Slider($"倾斜 {cam.Roll:F0}°", cam.Roll, -45f, 45f);
			GUILayout.EndVertical();
			if (VLGui.Btn("归零", 60f)) cam.Roll = 0f;
			GUILayout.EndHorizontal();
			cam.MoveSpeed = Slider($"移动速度 {cam.MoveSpeed:F1}", cam.MoveSpeed, 1f, 20f);

			GUILayout.Space(6f);
			GUILayout.Label("跟随角色", VLGui.Title);
			GUILayout.BeginHorizontal();
			if (VLGui.Toggle("自由", cam.LockOnCharacterIndex < 0)) cam.LockOnCharacterIndex = -1;
			int count = Math.Min(6, player.VlResource.CharacterCount);
			for (int i = 0; i < count; i++)
			{
				if (VLGui.Toggle((i + 1).ToString(), cam.LockOnCharacterIndex == i)) cam.LockOnCharacterIndex = i;
			}
			GUILayout.EndHorizontal();

			GUILayout.Space(6f);
			var keyframes = player.ReplayTimeline.Keyframes;
			GUILayout.Label($"镜头关键帧 {keyframes.Count}（自动保存）", VLGui.Title);
			for (int i = 0; i < keyframes.Count; i++)
			{
				GUILayout.BeginHorizontal();
				if (GUILayout.Button($"{i + 1}.  {VLClock.FormatTimeMs(keyframes[i].timeMs - player.Clock.StartMs)}  视角 {keyframes[i].fov:F0}°", VLGui.ListItem, GUILayout.Height(36f))) GoToKeyframe(i);
				if (VLGui.Btn("删", 40f))
				{
					player.ReplayTimeline.RemoveKeyframeAt(i);
					player.SaveKeyframes();
					GUILayout.EndHorizontal();
					break;
				}
				GUILayout.EndHorizontal();
			}
			if (keyframes.Count > 0 && VLGui.Btn("清空全部关键帧"))
			{
				Ask($"删除全部 {keyframes.Count} 个关键帧？", () =>
				{
					player.ReplayTimeline.ClearKeyframes();
					player.SaveKeyframes();
				});
			}
		}

		private void DrawChaptersTab()
		{
			GUILayout.Label("章节", VLGui.Title);
			int current = player.PerformanceManager.CurrentState?.Index ?? -1;
			foreach (var chapter in player.ReplayTimeline.Chapters)
			{
				if (chapter.isWaitOrFinal) continue;
				string text = $"{VLClock.FormatClock(chapter.startMs - player.Clock.StartMs)}  {chapter.label}";
				if (GUILayout.Button(text, chapter.stateIndex == current ? VLGui.ListItemOn : VLGui.ListItem, GUILayout.Height(40f))) player.Seek(chapter.startMs);
			}
		}

		private void DrawOutputTab()
		{
			GUILayout.Label("声音", VLGui.Title);
			VLAudio.Volume = Slider($"音量 {VLAudio.Volume * 100f:F0}%", VLAudio.Volume, 0f, 1f);

			Vector2Int size = player.CurrentOutputSize;
			GUILayout.Label($"观看分辨率  {size.x}×{size.y}", VLGui.Title);
			GUILayout.BeginHorizontal();
			DisplayHeightButton("跟随窗口", 0);
			if (Application.isMobilePlatform) DisplayHeightButton("540p", 540);
			DisplayHeightButton("720p", 720);
			DisplayHeightButton("1080p", 1080);
			if (!Application.isMobilePlatform) DisplayHeightButton("1440p", 1440);
			GUILayout.EndHorizontal();
			GUILayout.Label("舞台大屏清晰度", VLGui.Small);
			GUILayout.BeginHorizontal();
			if (VLGui.Btn("低")) player.StageManager.SetMonitorResolution(512, 256);
			if (VLGui.Btn("中")) player.StageManager.SetMonitorResolution(1024, 512);
			if (VLGui.Btn("高")) player.StageManager.SetMonitorResolution(2048, 1024);
			GUILayout.EndHorizontal();
			if (player.Avatar != null)
			{
				bool audience = VLGui.Check("显示观众席", player.Avatar.AudienceVisible);
				if (audience != player.Avatar.AudienceVisible) player.Avatar.AudienceVisible = audience;
			}
			player.VlFrontView.FadeEnabled = VLGui.Check("转场淡入淡出", player.VlFrontView.FadeEnabled);

			GUILayout.Space(10f);
			DrawRecordSection();
		}

		private void DisplayHeightButton(string text, int height)
		{
			if (VLGui.Toggle(text, player.DisplayHeight == height)) player.DisplayHeight = height;
		}

		private void DrawRecordSection()
		{
			VLOfflineRecorder rec = player.Recorder;
			EnsureRange();
			GUILayout.Label("录制视频", VLGui.Title);
			GUILayout.BeginHorizontal();
			ModeButton("MP4", VLOfflineRecorder.OutputMode.Video);
			ModeButton("JPG 序列", VLOfflineRecorder.OutputMode.JpgSequence);
			ModeButton("PNG 序列", VLOfflineRecorder.OutputMode.PngSequence);
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			SizeButton("720p", 1280, 720);
			SizeButton("1080p", 1920, 1080);
			SizeButton("1440p", 2560, 1440);
			SizeButton("4K", 3840, 2160);
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			if (VLGui.Toggle("30 帧", rec.Fps == 30)) rec.Fps = 30;
			if (VLGui.Toggle("60 帧", rec.Fps == 60)) rec.Fps = 60;
			GUILayout.EndHorizontal();
			rec.IncludeAudio = VLGui.Check("录声音和 MC 口型（先实时播放一遍）", rec.IncludeAudio);

			long origin = player.Clock.StartMs;
			GUILayout.Label($"范围  {VLClock.FormatTimeMs(rangeStartMs - origin)} → {VLClock.FormatTimeMs(rangeEndMs - origin)}（{VLClock.FormatClock(rangeEndMs - rangeStartMs)}）", VLGui.Label);
			GUILayout.BeginHorizontal();
			if (VLGui.Btn("起点=现在")) { rangeStartMs = player.Clock.CurrentTimeMs; if (rangeEndMs <= rangeStartMs) rangeEndMs = Math.Min(player.Clock.EndMs, rangeStartMs + 10000L); }
			if (VLGui.Btn("终点=现在")) { rangeEndMs = player.Clock.CurrentTimeMs; if (rangeEndMs <= rangeStartMs) rangeStartMs = Math.Max(origin, rangeEndMs - 10000L); }
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			if (VLGui.Btn("本章节")) SetRangeToChapter();
			if (VLGui.Btn("全场")) { rangeStartMs = origin; rangeEndMs = player.Clock.EndMs; }
			GUILayout.EndHorizontal();

			long bytes = rec.EstimateBytes(rangeStartMs, rangeEndMs);
			long free = VLOfflineRecorder.FreeBytes();
			GUILayout.Label($"{rec.CountFrames(rangeStartMs, rangeEndMs)} 帧，约 {Gb(bytes)}" + (free >= 0L ? $"，剩余空间 {Gb(free)}" : string.Empty), VLGui.Small);
			bool noSpace = free >= 0L && bytes > free - (1L << 30);
			string blocked = rec.Mode == VLOfflineRecorder.OutputMode.Video ? rec.VideoUnavailableReason : null;
			if (blocked != null) GUILayout.Label(blocked, VLGui.Small);
			if (noSpace) GUILayout.Label("空间不足（会预留 1 GB）", VLGui.Small);

			bool enabled = GUI.enabled;
			GUI.enabled = enabled && blocked == null && !noSpace && rangeEndMs > rangeStartMs;
			if (GUILayout.Button("● 开始录制", VLGui.Primary, GUILayout.Height(44f)))
			{
				string audioNote = rec.IncludeAudio ? $"先实时播放 {VLClock.FormatClock(rangeEndMs - rangeStartMs)} 录声音，再逐帧渲染。" : "不含声音，MC 嘴不会动。";
				Ask($"{rec.Width}×{rec.Height} {rec.Fps} 帧，{rec.CountFrames(rangeStartMs, rangeEndMs)} 帧，约 {Gb(bytes)}。\n{audioNote}", () => rec.StartRender(rangeStartMs, rangeEndMs));
			}
			GUI.enabled = enabled;

			if (!string.IsNullOrEmpty(rec.LastResult))
			{
				GUILayout.Label(rec.LastResult, VLGui.Label);
				if (!string.IsNullOrEmpty(rec.LastOutputPath))
				{
					GUILayout.Label(rec.LastOutputPath, VLGui.Small);
#if UNITY_STANDALONE || UNITY_EDITOR
					if (VLGui.Btn("打开所在文件夹"))
					{
						string folder = Directory.Exists(rec.LastOutputPath) ? rec.LastOutputPath : Path.GetDirectoryName(rec.LastOutputPath);
						if (Directory.Exists(folder)) Application.OpenURL("file:///" + folder.Replace('\\', '/'));
					}
#endif
				}
			}
		}

		private void EnsureRange()
		{
			if (rangeStartMs >= 0L) return;
			SetRangeToChapter();
		}

		private void SetRangeToChapter()
		{
			var chapter = player.ReplayTimeline.GetChapterAt(player.Clock.CurrentTimeMs);
			rangeStartMs = Math.Max(player.Clock.StartMs, chapter?.startMs ?? player.Clock.StartMs);
			rangeEndMs = Math.Min(player.Clock.EndMs, chapter?.endMs ?? player.Clock.EndMs);
		}

		private static string Gb(long bytes)
		{
			return bytes >= 1L << 30 ? $"{bytes / (double)(1L << 30):F1} GB" : $"{bytes / (double)(1L << 20):F0} MB";
		}

		private void ModeButton(string text, VLOfflineRecorder.OutputMode mode)
		{
			if (VLGui.Toggle(text, player.Recorder.Mode == mode)) player.Recorder.Mode = mode;
		}

		private void SizeButton(string text, int width, int height)
		{
			VLOfflineRecorder rec = player.Recorder;
			if (VLGui.Toggle(text, rec.Width == width && rec.Height == height))
			{
				rec.Width = width;
				rec.Height = height;
			}
		}

		private void DrawToast(Rect area)
		{
			if (Time.realtimeSinceStartup >= toastUntil || string.IsNullOrEmpty(toast)) return;
			float w = Mathf.Min(520f, area.width - 40f);
			Rect rect = new Rect(area.center.x - w / 2f, area.y + (player.IsRecorderBusy ? 114f : 62f), w, 40f);
			GUI.Box(rect, GUIContent.none, VLGui.Panel);
			GUI.Label(rect, toast, VLGui.Center);
		}

		private void DrawConfirm(Rect area)
		{
			VLGui.Fill(VLGui.Full, new Color(0f, 0f, 0f, 0.55f));
			float w = Mathf.Min(440f, area.width - 40f);
			Rect box = new Rect(area.center.x - w / 2f, area.center.y - 85f, w, 170f);
			GUI.Box(box, GUIContent.none, VLGui.Panel);
			GUI.Label(new Rect(box.x + 16f, box.y + 12f, w - 32f, 90f), confirmText, VLGui.Center);
			float bw = (w - 48f) / 2f;
			if (GUI.Button(new Rect(box.x + 16f, box.yMax - 56f, bw, 42f), "取消", VLGui.Button)) confirmText = null;
			if (GUI.Button(new Rect(box.x + 32f + bw, box.yMax - 56f, bw, 42f), "确定", VLGui.Primary))
			{
				Action action = confirmAction;
				confirmText = null;
				confirmAction = null;
				action?.Invoke();
			}
		}
	}
}
