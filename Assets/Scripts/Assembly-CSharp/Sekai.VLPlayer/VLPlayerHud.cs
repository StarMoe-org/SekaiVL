using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Look = Sekai.VLPlayer.VLGui.Look;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// On-screen controls of the player. Never part of the rendered picture. Camera editing is in VLCameraEditor.cs,
	/// the drawn controls in VLGuiKit.cs.
	/// Watching: buttons float on the stage over top and bottom shades, and fade out while playing untouched.
	/// </summary>
	public partial class VLPlayerHud : MonoBehaviour
	{
		private enum Drawer { None, Camera, Chapters, Output }

		private static readonly float[] Speeds = { 0.25f, 0.5f, 1f, 2f };
		private static readonly string[] ModeLabels = { "MP4", "JPG 序列", "PNG 序列" };
		private static readonly VLOfflineRecorder.OutputMode[] Modes =
		{
			VLOfflineRecorder.OutputMode.Video, VLOfflineRecorder.OutputMode.JpgSequence, VLOfflineRecorder.OutputMode.PngSequence
		};
		private static readonly string[] SizeLabels = { "720p", "1080p", "1440p", "4K", "8K" };
		private static readonly Vector2Int[] RecordSizes =
			{ new Vector2Int(1280, 720), new Vector2Int(1920, 1080), new Vector2Int(2560, 1440), new Vector2Int(3840, 2160), new Vector2Int(7680, 4320) };
		private static readonly string[] FpsLabels = { "30 帧", "60 帧" };
		private static readonly string[] QualityTargetLabels = { "观看画质", "录制画质" };
		private static readonly string[] SuperSampleLabels = { "关", "1.5×", "2×", "3×", "4×" };
		private static readonly string[] MsaaLabels = { "关", "2×", "4×", "8×" };
		private static readonly int[] MsaaValues = { 1, 2, 4, 8 };
		private static readonly string[] AnisoLabels = { "关", "2×", "4×", "8×", "16×" };
		private static readonly int[] AnisoValues = { 0, 2, 4, 8, 16 };
		private static readonly string[] CodecLabels = { "H.264", "H.265", "H.265 显卡" };
		private static readonly string[] EncoderPresetLabels = { "快", "中", "慢", "最慢" };
		private static readonly string[] RangeEndLabels = { "起点 = 现在", "终点 = 现在" };
		private static readonly string[] RangePresetLabels = { "本章节", "全场" };

		// Layout, in GUI units.
		private const float TopRowY = 14f;
		private const float TopRowHeight = 36f;
		private const float DrawerTop = 62f;
		private const float WatchBottomHeight = 96f;
		/// <summary>Below this width labels give way to icons.</summary>
		private const float CompactWidth = 780f;

		private VLPlayerController player;
		private bool hudVisible = true;
		private Drawer drawer = Drawer.None;
		private Vector2 drawerScroll;
		private string toast = string.Empty;
		private float toastUntil;
		private readonly GUIContent toastContent = new GUIContent();
		private static GUIStyle toastStyle;
		private static GUIStyle confirmStyle;
		private bool scrubbing;
		private long scrubTargetMs;
		private string confirmText;
		private Action confirmAction;
		private long rangeStartMs = -1L;
		private long rangeEndMs = -1L;
		/// <summary>Height taken at the bottom by the transport controls or the camera editor.</summary>
		private float bottomReserved = WatchBottomHeight;
		private static readonly int ScrubberHint = "VLScrubber".GetHashCode();
		private static readonly int TimelineHint = "VLCameraTimeline".GetHashCode();
		private int scrubberControlId;
		private int timelineControlId;
		private bool speedMenuOpen;
		private Rect speedButtonRect;
		private int qualityTarget;
		private float qualitySaveAt = -1f;
		private string[] displayLabels;
		private int[] displayHeights;
		private string[] followLabels;
		private readonly bool[] buttonEnabled = new bool[4];

		// Rectangles the HUD owns, in GUI units. Built while drawing, read by the camera on the next touch.
		private readonly List<Rect> hitRects = new List<Rect>();
		private readonly List<Rect> nextHitRects = new List<Rect>();
		private bool claimEnabled = true;
		private Rect holdUpRect;
		private Rect holdDownRect;

		// While playing untouched the controls fade out; any input brings them back.
		private const float IdleFadeSec = 3f;
		private const float IdleFadeTouchSec = 4f;
		private float hudAlpha = 1f;
		private float lastActivity;
		private Vector3 activityMouse;

		// Hidden HUD: the restore button fades out, and comes back while the pointer is near it or after a tap there.
		private const float RevealAfterHideSec = 2f;
		private const float RevealAfterTapSec = 3f;
		private const float RevealLingerSec = 0.6f;
		private const float CursorIdleSec = 2f;
		private float revealUntil;
		private float restoreAlpha;
		private Vector3 lastMousePosition;
		private float mouseMovedAt;
		private bool cursorHidden;

		// Text fields (recording folder, scheme name). Shortcut keys stay off while one has the keyboard.
		private const string OutputFieldName = "vl_output_dir";
		private string outputDirInput;
		private string focusedField = string.Empty;
		private bool typingInField;

		public void Setup(VLPlayerController owner)
		{
			player = owner;
		}

		private void OnDisable()
		{
			if (qualitySaveAt > 0f)
			{
				qualitySaveAt = -1f;
				VLRenderQuality.Save();
			}
			ShowCursor(true);
			Input.imeCompositionMode = IMECompositionMode.Auto;
		}

		private void SetHudVisible(bool visible)
		{
			if (hudVisible == visible) return;
			hudVisible = visible;
			speedMenuOpen = false;
			float now = Time.unscaledTime;
			if (visible)
			{
				lastActivity = now;
				hudAlpha = 1f;
				ShowCursor(true);
				return;
			}
			revealUntil = now + RevealAfterHideSec;
			restoreAlpha = 1f;
			mouseMovedAt = now;
			lastMousePosition = Input.mousePosition;
			Toast(Application.isMobilePlatform ? "轻点右上角恢复界面" : "鼠标移到右上角或按 H 恢复界面");
		}

		/// <summary>Hiding is applied every frame: Unity shows the cursor again when the window regains focus.</summary>
		private void ShowCursor(bool show)
		{
			if (show && !cursorHidden) return;
			cursorHidden = !show;
			Cursor.visible = show;
		}

		/// <summary>A path needs no input method; with one in Chinese mode a typed "\" never reaches the field. Scheme names may be Chinese.</summary>
		private void UpdateImeForField()
		{
			IMECompositionMode wanted = typingInField && focusedField == OutputFieldName ? IMECompositionMode.Off : IMECompositionMode.Auto;
			if (Input.imeCompositionMode != wanted) Input.imeCompositionMode = wanted;
		}

		private static Rect RestoreButtonRect => new Rect(VLGui.Area.xMax - 16f - 112f, VLGui.Area.y + TopRowY, 112f, TopRowHeight);

		private static Rect RevealZone => new Rect(VLGui.Area.xMax - 260f, VLGui.Area.y, 260f, 160f);

		private void UpdateHiddenHud()
		{
			float now = Time.unscaledTime;
			Rect zone = RevealZone;
			if (Application.isMobilePlatform)
			{
				// No hover on a touch screen: a tap in the corner brings the button back for a moment.
				for (int i = 0; i < Input.touchCount; i++)
				{
					Touch touch = Input.GetTouch(i);
					if (touch.phase == TouchPhase.Began && zone.Contains(VLGui.ScreenToGui(touch.position)))
					{
						revealUntil = now + RevealAfterTapSec;
					}
				}
			}
			else
			{
				Vector3 mouse = Input.mousePosition;
				bool dragging = Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2);
				if (dragging || (mouse - lastMousePosition).sqrMagnitude > 0.25f) mouseMovedAt = now;
				lastMousePosition = mouse;
				// Dragging looks around with the free camera, so only a resting pointer near the corner counts.
				if (!dragging && zone.Contains(VLGui.ScreenToGui(mouse)))
				{
					revealUntil = Mathf.Max(revealUntil, now + RevealLingerSec);
				}
				ShowCursor(now < revealUntil || now - mouseMovedAt < CursorIdleSec);
			}
			float target = now < revealUntil ? 1f : 0f;
			float speed = target > restoreAlpha ? 8f : 2f;
			restoreAlpha = Mathf.MoveTowards(restoreAlpha, target, speed * Time.unscaledDeltaTime);
		}

		/// <summary>
		/// Fades the controls out after a few seconds of playing with no input, like a video player. Paused, editing,
		/// a drawer open or the pointer resting on a control keep them.
		/// </summary>
		private void UpdateAutoFade()
		{
			float now = Time.unscaledTime;
			Vector3 mouse = Input.mousePosition;
			bool active = Input.touchCount > 0 || Input.anyKeyDown || Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2)
				|| Input.mouseScrollDelta.sqrMagnitude > 0f || (mouse - activityMouse).sqrMagnitude > 4f;
			activityMouse = mouse;
			if (active) lastActivity = now;
			bool mobile = Application.isMobilePlatform;
			bool keep = player.Clock.IsPaused || editMode || drawer != Drawer.None || confirmText != null || speedMenuOpen || typingInField
				|| IsScrubbing || now - lastActivity < (mobile ? IdleFadeTouchSec : IdleFadeSec) || (!mobile && IsOverUi(mouse));
			hudAlpha = Mathf.MoveTowards(hudAlpha, keep ? 1f : 0f, (keep ? 6f : 2f) * Time.unscaledDeltaTime);
		}

		private void DrawRestoreButton()
		{
			if (restoreAlpha <= 0.01f) return;
			bool usable = restoreAlpha > 0.5f;
			Color previous = GUI.color;
			GUI.color = new Color(previous.r, previous.g, previous.b, previous.a * restoreAlpha);
			Rect rect = usable ? Claim(RestoreButtonRect) : RestoreButtonRect;
			if (VLGui.Button(rect, "显示界面", VLIcon.Eye, Look.Overlay) && usable) SetHudVisible(true);
			GUI.color = previous;
		}

		public void Toast(string message, float seconds = 3f)
		{
			toast = message;
			toastUntil = Time.realtimeSinceStartup + seconds;
		}

		public bool IsOverUi(Vector2 screenPoint)
		{
			if (confirmText != null || IsScrubbing || timelineDrag != TimelineDrag.None) return true;
			Vector2 p = VLGui.ScreenToGui(screenPoint);
			for (int i = 0; i < hitRects.Count; i++)
			{
				if (hitRects[i].Contains(p)) return true;
			}
			return false;
		}

		public void HandleKeyboard()
		{
			if (typingInField)
			{
				if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
				{
					GUIUtility.keyboardControl = 0;
				}
				return;
			}
			if (Input.GetKeyDown(KeyCode.Escape)) Back();
			if (confirmText != null || player.IsRecorderBusy) return;
			if (Input.GetKeyDown(KeyCode.H)) SetHudVisible(!hudVisible);
			if (Input.GetKeyDown(KeyCode.Space)) player.TogglePause();
			if (Input.GetKeyDown(KeyCode.K)) CaptureAndSelect();
			bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
			bool ctrl = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl) || Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.RightCommand);
			if (Input.GetKeyDown(KeyCode.LeftArrow)) { if (shift) player.Seek(player.Clock.CurrentTimeMs - 5000L); else player.StepFrame(-1); }
			if (Input.GetKeyDown(KeyCode.RightArrow)) { if (shift) player.Seek(player.Clock.CurrentTimeMs + 5000L); else player.StepFrame(1); }
			HandleEditKeys(ctrl, shift);
		}

		private void Update()
		{
			if (qualitySaveAt > 0f && Time.unscaledTime >= qualitySaveAt && !Input.GetMouseButton(0))
			{
				qualitySaveAt = -1f;
				VLRenderQuality.Save();
			}
			if (player.Phase != VLPlayerController.PlayerPhase.Ready)
			{
				ShowCursor(true);
				// The controls show for a while once the show starts.
				lastActivity = Time.unscaledTime;
				if (Input.GetKeyDown(KeyCode.Escape)) player.ReturnToDashboard();
				return;
			}
			UpdateAutoFade();
			if (player.IsRecorderBusy)
			{
				ShowCursor(true);
			}
			else if (hudVisible)
			{
				// Faded out while playing: the pointer goes too, until it moves.
				ShowCursor(hudAlpha > 0.01f || Application.isMobilePlatform);
			}
			else
			{
				UpdateHiddenHud();
			}
			// A text field keeps the keyboard until something else is clicked; a click on the stage counts too.
			bool fieldShown = hudVisible && !player.IsRecorderBusy && drawer == (focusedField == OutputFieldName ? Drawer.Output : Drawer.Camera);
			if (typingInField && (!fieldShown || ((Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) && !IsOverUi(Input.mousePosition))))
			{
				GUIUtility.keyboardControl = 0;
				typingInField = false;
			}
			UpdateImeForField();
			player.FreeCamera.InputLocked = player.IsVideoRendering || confirmText != null || typingInField;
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
			if (!hudVisible) { SetHudVisible(true); return; }
			if (speedMenuOpen) { speedMenuOpen = false; return; }
			if (drawer != Drawer.None) { drawer = Drawer.None; return; }
			if (editMode) { SetEditMode(false); return; }
			Ask("退出演出，返回列表？", player.ReturnToDashboard);
		}

		private void Ask(string text, Action action)
		{
			confirmText = text;
			confirmAction = action;
		}

		/// <summary>Marks a rectangle as the HUD's, so the camera leaves touches there alone. Not while faded out.</summary>
		private Rect Claim(Rect rect)
		{
			if (claimEnabled && Event.current.type == EventType.Repaint) nextHitRects.Add(rect);
			return rect;
		}

		private void OnGUI()
		{
			VLGui.Begin();
			focusedField = GUI.GetNameOfFocusedControl();
			typingInField = focusedField == OutputFieldName || focusedField == SchemeFieldName;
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
			Rect box = new Rect(VLGui.Area.center.x - 190f, VLGui.Area.center.y - 60f, 380f, 124f);
			VLGui.Text(new Rect(box.x, box.y, box.width, 28f), player.VirtualLiveName, 17, VLGui.TextColor, true, TextAnchor.MiddleCenter, true);
			VLGui.Text(new Rect(box.x, box.y + 30f, box.width, 22f), player.LoadingText + "…", 14, VLGui.TextDim, false, TextAnchor.MiddleCenter, true);
			DrawBar(new Rect(box.x, box.y + 64f, box.width, 6f), player.LoadingProgress);
			if (VLGui.Button(new Rect(box.center.x - 50f, box.y + 88f, 100f, 34f), "取消")) player.ReturnToDashboard();
		}

		private void DrawFailure()
		{
			VLGui.Fill(VLGui.Full, Color.black);
			float w = Mathf.Min(620f, VLGui.Area.width - 40f);
			Rect box = new Rect(VLGui.Area.center.x - w / 2f, VLGui.Area.center.y - 125f, w, 250f);
			VLGui.Round(box, 16f, new Color(0.085f, 0.095f, 0.125f, 1f));
			VLGui.Text(new Rect(box.x + 20f, box.y + 14f, w - 40f, 30f), "演出加载失败", 17, VLGui.TextColor, true);
			GUI.Label(new Rect(box.x + 20f, box.y + 50f, w - 40f, 128f), player.FailureText, VLGui.Block);
			if (VLGui.Button(new Rect(box.center.x - 80f, box.yMax - 58f, 160f, 40f), "返回列表", VLIcon.Back, Look.Accent, fontSize: 14)) player.ReturnToDashboard();
		}

		private static void DrawBar(Rect rect, float value)
		{
			VLGui.Round(rect, rect.height / 2f, new Color(1f, 1f, 1f, 0.14f));
			float w = rect.width * Mathf.Clamp01(value);
			if (w > 0.5f) VLGui.Round(new Rect(rect.x, rect.y, Mathf.Max(w, rect.height), rect.height), rect.height / 2f, VLGui.AccentColor);
		}

		private void DrawPlayer()
		{
			// Taken first, so a drag keeps its id in every pass even when the panels above gain or lose buttons
			// (selecting a keyframe adds the inspector's).
			scrubberControlId = GUIUtility.GetControlID(ScrubberHint, FocusType.Passive);
			timelineControlId = GUIUtility.GetControlID(TimelineHint, FocusType.Passive);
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
				DrawRestoreButton();
			}
			else
			{
				DrawHud(area);
			}
			GUI.enabled = true;
			DrawToast(area);
			if (modal) DrawConfirm(area);
			VLGui.DrawTooltip();
		}

		private void DrawHud(Rect area)
		{
			bool interactive = hudAlpha > 0.6f;
			if (!interactive) holdUpRect = holdDownRect = Rect.zero;
			if (hudAlpha <= 0.005f) return;
			// Fading: shown, but clicks go to the stage (the first one just brings the controls back).
			Event e = Event.current;
			if (!interactive && (e.isMouse || e.type == EventType.ScrollWheel)) return;

			Color saved = GUI.color;
			GUI.color = new Color(saved.r, saved.g, saved.b, saved.a * hudAlpha);
			claimEnabled = interactive;
			bottomReserved = editMode ? EditPanelHeight(area) + 12f : WatchBottomHeight;
			if (speedMenuOpen && !editMode) SpeedMenuInput();

			Rect full = VLGui.Full;
			VLGui.Scrim(new Rect(full.x, full.y, full.width, area.y - full.y + 130f), true, 0.62f);
			if (!editMode) VLGui.Scrim(new Rect(full.x, area.yMax - 200f, full.width, full.yMax - area.yMax + 200f), false, 0.78f);

			DrawTopBar(area);
			DrawMovePad(area, interactive);
			if (drawer != Drawer.None) DrawDrawer(area);
			if (editMode) DrawCameraEditor(EditPanelRect(area));
			else DrawWatchControls(area);
			if (speedMenuOpen && !editMode) DrawSpeedMenu();

			GUI.color = saved;
			claimEnabled = true;
		}

		private void DrawRecorderBanner(Rect area)
		{
			holdUpRect = holdDownRect = Rect.zero;
			float w = Mathf.Min(560f, area.width - 24f);
			Rect box = Claim(new Rect(area.center.x - w / 2f, area.y + 12f, w, 94f));
			VLGui.Round(box, 14f, VLGui.PanelFill);
			VLGui.Text(new Rect(box.x + 16f, box.y + 10f, w - 32f, 26f), player.Recorder.StatusText, 14, VLGui.TextColor, false, TextAnchor.MiddleLeft, true);
			DrawBar(new Rect(box.x + 16f, box.y + 44f, w - 32f, 6f), player.Recorder.Progress);
			VLGui.Text(new Rect(box.x + 16f, box.y + 58f, w - 140f, 28f), "录制期间请不要切到后台", 12, VLGui.TextDim);
			if (VLGui.Button(new Rect(box.xMax - 16f - 92f, box.y + 56f, 92f, 30f), "停止", VLIcon.Close, Look.Danger)) Ask("停止录制？已渲染的部分会保留。", player.Recorder.Cancel);
		}

		// ------------------------------------------------------------------ top bar

		private void DrawTopBar(Rect area)
		{
			bool compact = area.width < CompactWidth;
			var row = new VLGui.Row(area.x + 16f, area.xMax - 16f, area.y + TopRowY, TopRowHeight, 8f);
			if (VLGui.Button(Claim(row.Left(VLGui.ButtonWidth("返回", VLIcon.Back))), "返回", VLIcon.Back, Look.Overlay, tip: "返回列表（Esc）"))
			{
				Ask("退出演出，返回列表？", player.ReturnToDashboard);
			}
			if (VLGui.Button(Claim(row.FromRight(TopRowHeight)), null, VLIcon.EyeOff, Look.Overlay, tip: "隐藏界面（H）")) SetHudVisible(false);
			DrawerButton(ref row, "画面与录制", VLIcon.Record, Drawer.Output, compact);
			DrawerButton(ref row, "章节", VLIcon.List, Drawer.Chapters, compact);
			DrawerButton(ref row, "镜头", VLIcon.Camera, Drawer.Camera, compact);
			string editText = compact ? null : "镜头编辑";
			if (VLGui.Button(Claim(row.FromRight(VLGui.ButtonWidth(editText, VLIcon.Pencil))), editText, VLIcon.Pencil, Look.Overlay, editMode, compact ? "镜头编辑" : null))
			{
				SetEditMode(!editMode);
			}

			var chapter = Timeline.GetChapterAt(player.Clock.CurrentTimeMs);
			Rect title = new Rect(row.X + 4f, row.Y - 3f, Mathf.Max(0f, row.Right - row.X - 4f), 22f);
			VLGui.ShadowText(title, player.VirtualLiveName, 17, VLGui.TextColor, true, TextAnchor.MiddleLeft, true);
			VLGui.ShadowText(new Rect(title.x, title.yMax, title.width, 18f), ChapterSubtitle(chapter), 13, new Color(0.93f, 0.95f, 0.97f, 0.8f), false, TextAnchor.MiddleLeft, true);
		}

		/// <summary>"2 / 5 · label" among the playable chapters.</summary>
		private string ChapterSubtitle(VLReplayTimeline.ChapterInfo chapter)
		{
			if (chapter == null) return string.Empty;
			if (chapter.isWaitOrFinal) return chapter.label;
			int index = 0, count = 0;
			foreach (var c in Timeline.Chapters)
			{
				if (c.isWaitOrFinal) continue;
				count++;
				if (c == chapter) index = count;
			}
			return index > 0 ? $"{index} / {count} · {chapter.label}" : chapter.label;
		}

		private void DrawerButton(ref VLGui.Row row, string label, VLIcon icon, Drawer target, bool iconOnly)
		{
			string text = iconOnly ? null : label;
			bool open = drawer == target;
			Rect r = Claim(row.FromRight(VLGui.ButtonWidth(text, icon)));
			if (VLGui.Button(r, text, icon, open ? Look.Outline : Look.Overlay, false, iconOnly ? label : null)) OpenDrawer(open ? Drawer.None : target);
		}

		private void OpenDrawer(Drawer target)
		{
			drawer = target;
			drawerScroll = Vector2.zero;
			schemeCache = null;
			speedMenuOpen = false;
		}

		private void DrawMovePad(Rect area, bool interactive)
		{
			// Desktop has Q/E; on touch the stick appears under the thumb and only up/down need buttons.
			const float size = 46f;
			float y = Mathf.Max(area.y + DrawerTop, area.yMax - bottomReserved - 2f * size - 28f);
			Rect up = new Rect(area.x + 16f, y, size, size);
			Rect down = new Rect(area.x + 16f, y + size + 8f, size, size);
			holdUpRect = interactive ? Claim(up) : Rect.zero;
			holdDownRect = interactive ? Claim(down) : Rect.zero;
			float hold = player.FreeCamera.HoldVertical;
			PadButton(up, VLIcon.ChevronUp, hold > 0f);
			PadButton(down, VLIcon.ChevronDown, hold < 0f);
			VLFreeCamera cam = player.FreeCamera;
			if (cam.StickActive)
			{
				float r = VLFreeCamera.StickRadiusPixels / VLGui.Scale;
				Vector2 origin = VLGui.ScreenToGui(cam.StickOrigin);
				Vector2 knob = origin + Vector2.ClampMagnitude(VLGui.ScreenToGui(cam.StickPosition) - origin, r);
				VLGui.Round(new Rect(origin.x - r, origin.y - r, r * 2f, r * 2f), r, new Color(1f, 1f, 1f, 0.12f));
				VLGui.Round(new Rect(knob.x - 18f, knob.y - 18f, 36f, 36f), 18f, new Color(1f, 1f, 1f, 0.45f));
			}
		}

		private static void PadButton(Rect r, VLIcon icon, bool held)
		{
			VLGui.Round(r, 12f, held ? VLGui.AccentColor : new Color(0.063f, 0.071f, 0.094f, 0.55f));
			VLIcons.Draw(r, icon, held ? VLGui.OnAccent : VLGui.TextColor, 22f);
		}

		// ------------------------------------------------------------------ watching: transport

		private static string SpeedText(float speed) => $"{speed:0.##}×";

		private void DrawWatchControls(Rect area)
		{
			VLClock clock = player.Clock;
			VLReplayTimeline tl = Timeline;
			bool compact = area.width < CompactWidth;
			float rowY = area.yMax - 16f - 36f;
			Rect scrub = new Rect(area.x + 24f, rowY - 34f, area.width - 48f, 26f);
			Claim(new Rect(area.x, scrub.y - 6f, area.width, area.yMax - scrub.y + 6f));
			DrawScrubber(scrub, false);

			var row = new VLGui.Row(area.x + 20f, area.xMax - 20f, rowY, 36f, 6f);
			if (VLGui.Button(row.Left(36f), null, VLIcon.ChapterPrev, Look.Overlay, tip: "上一章")) player.JumpChapter(-1);
			if (VLGui.Button(row.Left(36f), null, VLIcon.StepBack, Look.Overlay, tip: "上一帧（←）")) player.StepFrame(-1);
			bool paused = clock.IsPaused;
			string playText = compact ? null : paused ? "播放" : "暂停";
			if (VLGui.Button(row.Left(compact ? 52f : 92f), playText, paused ? VLIcon.Play : VLIcon.Pause, Look.Accent, tip: "播放 / 暂停（空格）", fontSize: 14))
			{
				player.TogglePause();
			}
			if (VLGui.Button(row.Left(36f), null, VLIcon.StepForward, Look.Overlay, tip: "下一帧（→）")) player.StepFrame(1);
			if (VLGui.Button(row.Left(36f), null, VLIcon.ChapterNext, Look.Overlay, tip: "下一章")) player.JumpChapter(1);
			row.Space(6f);
			long shown = (IsScrubbing ? scrubTargetMs : clock.CurrentTimeMs) - clock.StartMs;
			string now = VLClock.FormatTimeMs(shown);
			string total = " / " + VLClock.FormatClock(clock.EndMs - clock.StartMs);
			float nowW = VLGui.Measure(now, 15), totalW = VLGui.Measure(total, 15);
			Rect time = row.Left(nowW + totalW + 2f);
			VLGui.ShadowText(time, now, 15, VLGui.TextColor);
			VLGui.ShadowText(new Rect(time.x + nowW, time.y, totalW + 2f, time.height), total, 15, new Color(0.93f, 0.95f, 0.97f, 0.62f));

			string pathText = compact ? "路径" : "镜头路径";
			if (VLGui.SwitchButton(row.FromRight(VLGui.SwitchButtonWidth(pathText)), pathText, tl.PathPlaybackEnabled, Look.Overlay, 14, "按关键帧自动运镜"))
			{
				tl.PathPlaybackEnabled = !tl.PathPlaybackEnabled;
			}
			string keyText = compact ? null : "关键帧";
			string count = tl.Keyframes.Count.ToString();
			if (VLGui.Button(row.FromRight(VLGui.ButtonWidth(keyText, VLIcon.KeyAdd, 14, 36f, count)), keyText, VLIcon.KeyAdd, Look.Overlay, false, "在当前时间记录机位（K）", count))
			{
				CaptureAndSelect();
			}
			string speedText = SpeedText(clock.PlaybackSpeed);
			speedButtonRect = row.FromRight(VLGui.ButtonWidth(speedText, VLIcon.None, 14, 36f, null, VLIcon.ChevronDown));
			if (VLGui.Button(speedButtonRect, speedText, VLIcon.None, Look.Overlay, speedMenuOpen, speedMenuOpen ? null : "播放速度", trail: VLIcon.ChevronDown))
			{
				speedMenuOpen = !speedMenuOpen;
			}

			var chapter = tl.GetChapterAt(clock.CurrentTimeMs);
			if (!compact && chapter != null && row.Free > 90f)
			{
				float w = Mathf.Min(row.Free - 8f, Mathf.Min(220f, VLGui.Measure(chapter.label, 13) + 24f));
				if (VLGui.Button(row.Left(w, 28f), chapter.label, VLIcon.None, Look.Overlay, drawer == Drawer.Chapters, "章节列表", fontSize: 13))
				{
					OpenDrawer(drawer == Drawer.Chapters ? Drawer.None : Drawer.Chapters);
				}
			}
		}

		private Rect SpeedMenuRect
		{
			get
			{
				float h = Speeds.Length * 32f + 8f;
				return new Rect(speedButtonRect.center.x - 48f, speedButtonRect.y - 8f - h, 96f, h);
			}
		}

		/// <summary>Taken before anything is drawn: the menu lies on top, so what is under it must not see its clicks.</summary>
		private void SpeedMenuInput()
		{
			Event e = Event.current;
			if (e.type != EventType.MouseDown || !GUI.enabled) return;
			Rect menu = SpeedMenuRect;
			if (menu.Contains(e.mousePosition))
			{
				int i = Mathf.Clamp((int)((e.mousePosition.y - menu.y - 4f) / 32f), 0, Speeds.Length - 1);
				SetSpeed(Speeds[Speeds.Length - 1 - i]);
				speedMenuOpen = false;
				e.Use();
			}
			else if (!speedButtonRect.Contains(e.mousePosition))
			{
				speedMenuOpen = false;
			}
		}

		private void DrawSpeedMenu()
		{
			Rect menu = Claim(SpeedMenuRect);
			VLGui.Round(menu, 12f, new Color(0.075f, 0.085f, 0.11f, 0.97f));
			for (int k = 0; k < Speeds.Length; k++)
			{
				float speed = Speeds[Speeds.Length - 1 - k];
				Rect item = new Rect(menu.x + 4f, menu.y + 4f + k * 32f, menu.width - 8f, 32f);
				bool on = Mathf.Approximately(player.Clock.PlaybackSpeed, speed);
				if (on) VLGui.Round(item, 8f, new Color(VLGui.AccentColor.r, VLGui.AccentColor.g, VLGui.AccentColor.b, 0.18f));
				else if (VLGui.Hover(item)) VLGui.Round(item, 8f, new Color(1f, 1f, 1f, 0.08f));
				VLGui.Text(item, SpeedText(speed), 14, on ? VLGui.AccentColor : VLGui.TextColor, on, TextAnchor.MiddleCenter);
			}
		}

		private void SetSpeed(float speed)
		{
			player.SetSpeed(speed);
			if (!player.IsNormalSpeed) Toast("变速时静音，恢复 1× 后有声音");
		}

		/// <summary>
		/// The whole show as one bar split at chapters. Watching: keyframe marks above it and a knob; editing: the stretch
		/// the camera timeline shows is outlined.
		/// </summary>
		private void DrawScrubber(Rect rect, bool edit)
		{
			VLClock clock = player.Clock;
			double span = Math.Max(1L, clock.EndMs - clock.StartMs);
			float ToX(long ms) => rect.x + (float)((ms - clock.StartMs) / span) * rect.width;
			const float barH = 5f;
			float barY = edit ? rect.center.y - barH / 2f : rect.y + 15f;
			long shown = IsScrubbing ? scrubTargetMs : clock.CurrentTimeMs;
			float head = ToX(shown);
			Event e = Event.current;

			if (e.type == EventType.Repaint)
			{
				Color rest = new Color(1f, 1f, 1f, edit ? 0.2f : 0.28f);
				var chapters = Timeline.Chapters;
				bool any = false;
				for (int i = 0; i < chapters.Count; i++)
				{
					var ch = chapters[i];
					float x0 = ToX(Math.Max(clock.StartMs, ch.startMs)) + 1.5f, x1 = ToX(Math.Min(clock.EndMs, ch.endMs)) - 1.5f;
					if (x1 - x0 < 1f) continue;
					any = true;
					Bar(x0, x1, barY, barH, head, ch.isWaitOrFinal ? new Color(1f, 1f, 1f, rest.a * 0.5f) : rest);
				}
				if (!any) Bar(rect.x, rect.xMax, barY, barH, head, rest);
				if (edit)
				{
					// The part of the show the camera timeline is looking at.
					float v0 = Mathf.Max(rect.x, ToX((long)viewStartMs)), v1 = Mathf.Min(rect.xMax, ToX((long)(viewStartMs + viewSpanMs)));
					VLGui.RoundOutline(new Rect(v0 - 2f, rect.y + 1f, Mathf.Max(6f, v1 - v0 + 4f), rect.height - 2f), 5f, 1.5f, new Color(1f, 1f, 1f, 0.7f));
				}
			}

			if (!edit)
			{
				var keyframes = Timeline.Keyframes;
				for (int i = 0; i < keyframes.Count; i++)
				{
					var k = keyframes[i];
					float x = ToX(k.timeMs);
					Color mark = k == selectedKey ? Color.white : i > 0 && k.ease == VLReplayTimeline.KeyEase.Cut ? VLGui.CutColor : VLGui.KeyColor;
					VLIcons.Draw(new Rect(x - 5f, rect.y, 10f, 10f), VLIcon.Diamond, mark, 9f);
					if (GUI.enabled && e.type == EventType.MouseDown && e.button == 0 && new Rect(x - 7f, rect.y - 3f, 14f, 15f).Contains(e.mousePosition))
					{
						GoToKeyframe(k);
						e.Use();
						return;
					}
				}
			}

			if (e.type == EventType.Repaint)
			{
				float knob = edit ? 12f : 14f;
				float cy = barY + barH / 2f;
				if (!edit) VLGui.Round(new Rect(head - 10f, cy - 10f, 20f, 20f), 10f, new Color(0f, 0f, 0f, 0.25f));
				VLGui.Round(new Rect(head - knob / 2f, cy - knob / 2f, knob, knob), knob / 2f, Color.white);
			}

			int id = scrubberControlId;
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
				var chapter = Timeline.GetChapterAt(scrubTargetMs);
				string text = $"{VLClock.FormatClock(scrubTargetMs - clock.StartMs)}  {chapter?.label}";
				float w = VLGui.Measure(text, 13) + 24f;
				Rect tip = new Rect(Mathf.Clamp(ToX(scrubTargetMs) - w / 2f, rect.x, rect.xMax - w), rect.y - 38f, w, 30f);
				VLGui.Round(tip, 8f, new Color(0.05f, 0.055f, 0.075f, 0.95f));
				VLGui.Text(tip, text, 13, VLGui.TextColor, false, TextAnchor.MiddleCenter);
			}
		}

		private static void Bar(float x0, float x1, float y, float h, float head, Color rest)
		{
			VLGui.Round(new Rect(x0, y, x1 - x0, h), h / 2f, rest);
			if (head > x0) VLGui.Round(new Rect(x0, y, Mathf.Min(x1, head) - x0, h), h / 2f, VLGui.AccentColor);
		}

		private void Scrub(float mouseX, Rect rect, double span)
		{
			float t = Mathf.Clamp01((mouseX - rect.x) / rect.width);
			scrubTargetMs = player.Clock.StartMs + (long)(t * span);
			player.ScrubPreview(scrubTargetMs);
		}

		// ------------------------------------------------------------------ drawer

		private string DrawerTitle => drawer == Drawer.Camera ? "镜头" : drawer == Drawer.Chapters ? "章节" : "画面与录制";

		private void DrawDrawer(Rect area)
		{
			float w = Mathf.Min(344f, area.width * 0.5f);
			float top = area.y + DrawerTop;
			float bottom = area.yMax - bottomReserved - 10f;
			Rect box = Claim(new Rect(area.xMax - 12f - w, top, w, Mathf.Max(150f, bottom - top)));
			VLGui.Round(box, 14f, VLGui.PanelFill);
			Rect head = new Rect(box.x + 16f, box.y + 10f, box.width - 26f, 30f);
			VLGui.Text(head, DrawerTitle, 16, VLGui.TextColor, true);
			if (VLGui.Button(new Rect(head.xMax - 30f, head.y, 30f, 30f), null, VLIcon.Close, Look.Ghost, tip: "关闭（Esc）"))
			{
				drawer = Drawer.None;
				return;
			}
			Rect inner = new Rect(box.x + 14f, head.yMax + 6f, box.width - 22f, box.yMax - head.yMax - 16f);
			drawerScroll = VLGui.DragScroll(1, inner, drawerScroll);
			GUILayout.BeginArea(inner);
			drawerScroll = GUILayout.BeginScrollView(drawerScroll, false, false, GUI.skin.horizontalScrollbar, VLGui.ThinScrollbar, GUIStyle.none);
			if (drawer == Drawer.Camera) DrawCameraTab();
			else if (drawer == Drawer.Chapters) DrawChaptersTab();
			else DrawOutputTab();
			GUILayout.Space(6f);
			GUILayout.EndScrollView();
			GUILayout.EndArea();
		}

		private string[] FollowLabels(int count)
		{
			if (followLabels != null && followLabels.Length == count + 1) return followLabels;
			followLabels = new string[count + 1];
			followLabels[0] = "自由";
			for (int i = 0; i < count; i++) followLabels[i + 1] = (i + 1).ToString();
			return followLabels;
		}

		private void DrawCameraTab()
		{
			VLFreeCamera cam = player.FreeCamera;
			Rect chips = VLGui.LRect(30f);
			int n = VLFreeCamera.Presets.Length;
			float cw = (chips.width - 6f * (n - 1)) / n;
			for (int i = 0; i < n; i++)
			{
				Rect chip = new Rect(chips.x + i * (cw + 6f), chips.y, cw, chips.height);
				if (VLGui.Button(chip, VLFreeCamera.Presets[i].Label, VLIcon.None, Look.Panel, fontSize: 13)) cam.ApplyPreset(VLFreeCamera.Presets[i]);
			}
			GUILayout.Space(4f);
			cam.FieldOfView = VLGui.LSlider("视角", $"{cam.FieldOfView:F0}°", cam.FieldOfView, 10f, 110f);

			Rect rollHead = VLGui.LRect(18f);
			VLGui.Text(rollHead, "倾斜", 12, VLGui.TextDim);
			if (VLGui.Button(new Rect(rollHead.xMax - 44f, rollHead.y - 4f, 44f, 26f), "归零", VLIcon.None, Look.Ghost, fontSize: 12)) cam.Roll = 0f;
			VLGui.Text(new Rect(rollHead.x, rollHead.y, rollHead.width - 50f, rollHead.height), $"{cam.Roll:F0}°", 13, VLGui.TextColor, false, TextAnchor.MiddleRight);
			cam.Roll = VLGui.Slider(VLGui.LRect(20f), cam.Roll, -45f, 45f);
			cam.MoveSpeed = VLGui.LSlider("移动速度", $"{cam.MoveSpeed:F1}", cam.MoveSpeed, 1f, 20f);

			GUILayout.Space(2f);
			Rect follow = VLGui.LRect(34f);
			VLGui.Text(follow, "跟随角色", 12, VLGui.TextDim);
			string[] labels = FollowLabels(Math.Min(6, player.VlResource.CharacterCount));
			float sw = Mathf.Min(follow.width - 70f, VLGui.SegmentedWidth(labels));
			int pick = VLGui.Segmented(new Rect(follow.xMax - sw, follow.y, sw, follow.height), labels, cam.LockOnCharacterIndex + 1);
			if (pick >= 0) cam.LockOnCharacterIndex = pick - 1;

			GUILayout.Space(4f);
			VLGui.LSeparator();
			DrawKeyframeList();
			DrawSchemeSection();
		}

		private void DrawChaptersTab()
		{
			int current = player.PerformanceManager.CurrentState?.Index ?? -1;
			int k = 0;
			foreach (var chapter in player.ReplayTimeline.Chapters)
			{
				if (chapter.isWaitOrFinal) continue;
				Rect r = VLGui.LRect(40f);
				if (VLGui.ListRow(r, chapter.stateIndex == current, 0x7C00 + k++)) player.Seek(chapter.startMs);
				VLGui.Text(new Rect(r.x + 10f, r.y, 56f, r.height), VLClock.FormatClock(chapter.startMs - player.Clock.StartMs), 13, VLGui.TextDim);
				VLGui.Text(new Rect(r.x + 64f, r.y, r.width - 72f, r.height), chapter.label, 14, VLGui.TextColor, false, TextAnchor.MiddleLeft, true);
			}
		}

		private void EnsureDisplayChoices()
		{
			if (displayLabels != null) return;
			var labels = new List<string> { "跟随窗口" };
			var heights = new List<int> { 0 };
			if (Application.isMobilePlatform) { labels.Add("540p"); heights.Add(540); }
			labels.Add("720p"); heights.Add(720);
			labels.Add("1080p"); heights.Add(1080);
			if (!Application.isMobilePlatform) { labels.Add("1440p"); heights.Add(1440); }
			displayLabels = labels.ToArray();
			displayHeights = heights.ToArray();
		}

		private void DrawOutputTab()
		{
			VLGui.LHeading("声音");
			VLAudio.Volume = VLGui.LSlider("音量", $"{VLAudio.Volume * 100f:F0}%", VLAudio.Volume, 0f, 1f);

			GUILayout.Space(6f);
			Vector2Int size = player.CurrentOutputSize;
			Vector2Int render = player.RenderSize;
			VLGui.LHeading("观看分辨率", render == size ? $"{size.x}×{size.y}" : $"{size.x}×{size.y} · 渲染 {render.x}×{render.y}");
			EnsureDisplayChoices();
			int pick = VLGui.LSegmented(displayLabels, Array.IndexOf(displayHeights, player.DisplayHeight));
			if (pick >= 0) player.DisplayHeight = displayHeights[pick];
			if (player.Avatar != null)
			{
				bool audience = VLGui.LSwitchRow("显示观众席", player.Avatar.AudienceVisible);
				if (audience != player.Avatar.AudienceVisible) player.Avatar.AudienceVisible = audience;
			}
			player.VlFrontView.FadeEnabled = VLGui.LSwitchRow("转场淡入淡出", player.VlFrontView.FadeEnabled);

			GUILayout.Space(4f);
			VLGui.LSeparator();
			DrawQualitySection();
			GUILayout.Space(4f);
			VLGui.LSeparator();
			DrawRecordSection();
		}

		private void DrawQualitySection()
		{
			VLGui.LHeading("画质");
			int pick = VLGui.LSegmented(QualityTargetLabels, qualityTarget);
			if (pick >= 0) qualityTarget = pick;
			bool forRecording = qualityTarget == 1;
			VLQualityProfile q = forRecording ? VLRenderQuality.Record : VLRenderQuality.Preview;
			string before = JsonUtility.ToJson(q);

			VLGui.LCaption(forRecording ? "录制时用，不在乎速度，可以开到最高" : "看的时候用，开太高会卡");
			pick = VLGui.LSegmented(VLRenderQuality.PresetLabels, -1);
			if (pick >= 0) JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(VLRenderQuality.Preset(pick, forRecording)), q);
			VLGui.LCaption(q.Summary(), VLGui.TextColor);

			VLGui.LCaption("超采样：按几倍分辨率渲染再缩小，去锯齿最干净");
			pick = VLGui.LSegmented(SuperSampleLabels, Array.FindIndex(VLRenderQuality.SuperSampleSteps, v => Mathf.Abs(v - q.superSample) < 0.01f));
			if (pick >= 0) q.superSample = VLRenderQuality.SuperSampleSteps[pick];
			Vector2Int target = forRecording ? new Vector2Int(player.Recorder.Width, player.Recorder.Height) : player.CurrentOutputSize;
			float fits = VLRenderQuality.EffectiveScale(q, target.x, target.y);
			if (fits + 0.01f < q.superSample) VLGui.LCaption($"{target.x}×{target.y} 下显卡内存只够 {fits:0.##}×，会自动降到这个倍数", VLGui.WarnColor);
			q.smaa = VLGui.LSwitchRow("SMAA 边缘抗锯齿", q.smaa, "游戏自带，几乎不费性能");
			VLGui.LCaption("MSAA 多重采样（只管模型轮廓）");
			pick = VLGui.LSegmented(MsaaLabels, Array.IndexOf(MsaaValues, q.msaa));
			if (pick >= 0) q.msaa = MsaaValues[pick];
			int msaaFits = VLRenderQuality.EffectiveMsaa(q, target.x, target.y);
			if (msaaFits < q.msaa) VLGui.LCaption($"{target.x}×{target.y} 下显卡内存不够 MSAA {q.msaa}×，会降到 " + (msaaFits > 1 ? $"{msaaFits}×" : "关"), VLGui.WarnColor);
			VLGui.LCaption("各向异性过滤：斜看的地板、墙面更清楚");
			pick = VLGui.LSegmented(AnisoLabels, Array.IndexOf(AnisoValues, q.aniso));
			if (pick >= 0) q.aniso = AnisoValues[pick];
			q.lodBias = Mathf.Round(VLGui.LSlider("模型细节（原版 0.3）", q.lodBias.ToString("0.0"), q.lodBias, 0.3f, 8f) * 10f) / 10f;
			q.bloom = Mathf.Round(VLGui.LSlider("泛光强度", q.bloom.ToString("0.00") + "×", q.bloom, 0f, 3f) * 20f) / 20f;
			q.dither = VLGui.LSwitchRow("去色带抖动", q.dither, "渐变处加一点点噪点，避免一圈圈色带");
			VLGui.LCaption("舞台大屏清晰度");
			pick = VLGui.LSegmented(VLRenderQuality.MonitorLabels, q.monitor);
			if (pick >= 0) q.monitor = pick;

			if (forRecording)
			{
				VLGui.LCaption("视频编码（MP4）");
				pick = VLGui.LSegmented(CodecLabels, q.codec);
				if (pick >= 0) q.codec = pick;
				string encoderProblem = VLOfflineRecorder.EncoderUnavailableReason(q);
				if (encoderProblem != null) VLGui.LCaption(encoderProblem, VLGui.WarnColor);
				else if (q.codec == 2) VLGui.LCaption("用显卡的编码芯片：8K 每帧零点几秒（x265 要十几秒），CRF 一样时文件大一些");
				else if (q.codec == 1 && target.y >= 2160 && q.encoderPreset >= 2) VLGui.LCaption("x265 慢档编 4K/8K 很慢，每帧可能要几秒到二十秒", VLGui.WarnColor);
				VLGui.LCaption("编码速度（越慢同样大小越清晰）");
				pick = VLGui.LSegmented(EncoderPresetLabels, q.encoderPreset);
				if (pick >= 0) q.encoderPreset = pick;
				q.crf = Mathf.RoundToInt(VLGui.LSlider("压缩 CRF（越小越清晰、文件越大）", q.crf.ToString(), q.crf, 0f, 30f));
				q.tenBit = VLGui.LSwitchRow("10 位色深", q.tenBit, "渐变更细腻，老剪辑软件可能打不开");
				q.chroma444 = VLGui.LSwitchRow("4:4:4 全色度", q.chroma444, "彩色细节更锐，兼容性最差");
				q.png16 = VLGui.LSwitchRow("PNG 序列存 16 位", q.png16, "文件大一倍，给后期调色用");
			}

			if (JsonUtility.ToJson(q) != before)
			{
				qualitySaveAt = Time.unscaledTime + 1f;
				if (!forRecording && !player.IsRecorderBusy) player.ApplyQuality(VLRenderQuality.Preview);
			}
		}

		private void DrawRecordSection()
		{
			VLOfflineRecorder rec = player.Recorder;
			EnsureRange();
			VLGui.LHeading("录制视频");
			int pick = VLGui.LSegmented(ModeLabels, Array.IndexOf(Modes, rec.Mode));
			if (pick >= 0) rec.Mode = Modes[pick];
			int sizeIndex = -1;
			for (int i = 0; i < RecordSizes.Length; i++)
			{
				if (rec.Width == RecordSizes[i].x && rec.Height == RecordSizes[i].y) sizeIndex = i;
			}
			pick = VLGui.LSegmented(SizeLabels, sizeIndex);
			if (pick >= 0)
			{
				rec.Width = RecordSizes[pick].x;
				rec.Height = RecordSizes[pick].y;
			}
			pick = VLGui.LSegmented(FpsLabels, rec.Fps == 30 ? 0 : rec.Fps == 60 ? 1 : -1);
			if (pick >= 0) rec.Fps = pick == 0 ? 30 : 60;
			rec.IncludeAudio = VLGui.LSwitchRow("录声音和 MC 口型", rec.IncludeAudio, "要先实时播放一遍");
			DrawOutputFolder();

			long origin = player.Clock.StartMs;
			GUILayout.Space(4f);
			Rect range = VLGui.LRect(22f);
			VLGui.Text(range, $"范围  {VLClock.FormatTimeMs(rangeStartMs - origin)} → {VLClock.FormatTimeMs(rangeEndMs - origin)}", 13, VLGui.TextColor, false, TextAnchor.MiddleLeft, true);
			VLGui.Text(range, VLClock.FormatClock(rangeEndMs - rangeStartMs), 12, VLGui.TextDim, false, TextAnchor.MiddleRight);
			pick = VLGui.LButtonRow(RangeEndLabels);
			if (pick == 0)
			{
				rangeStartMs = player.Clock.CurrentTimeMs;
				if (rangeEndMs <= rangeStartMs) rangeEndMs = Math.Min(player.Clock.EndMs, rangeStartMs + 10000L);
			}
			else if (pick == 1)
			{
				rangeEndMs = player.Clock.CurrentTimeMs;
				if (rangeEndMs <= rangeStartMs) rangeStartMs = Math.Max(origin, rangeEndMs - 10000L);
			}
			pick = VLGui.LButtonRow(RangePresetLabels);
			if (pick == 0) SetRangeToChapter();
			else if (pick == 1) { rangeStartMs = origin; rangeEndMs = player.Clock.EndMs; }

			long bytes = rec.EstimateBytes(rangeStartMs, rangeEndMs);
			long free = VLOfflineRecorder.FreeBytes();
			VLGui.LCaption($"{rec.CountFrames(rangeStartMs, rangeEndMs)} 帧，约 {Gb(bytes)}" + (free >= 0L ? $"，剩余空间 {Gb(free)}" : string.Empty));
			bool noSpace = free >= 0L && bytes > free - (1L << 30);
			string blocked = rec.Mode == VLOfflineRecorder.OutputMode.Video
				? rec.VideoUnavailableReason ?? VLOfflineRecorder.EncoderUnavailableReason(VLRenderQuality.Record) : null;
			if (blocked != null) VLGui.LCaption(blocked, VLGui.WarnColor);
			if (noSpace) VLGui.LCaption("空间不足（会预留 1 GB）", VLGui.WarnColor);

			bool enabled = GUI.enabled;
			GUI.enabled = enabled && blocked == null && !noSpace && rangeEndMs > rangeStartMs;
			GUILayout.Space(2f);
			if (VLGui.Button(VLGui.LRect(42f), "开始录制", VLIcon.Record, Look.Accent, fontSize: 15))
			{
				string audioNote = rec.IncludeAudio ? $"先实时播放 {VLClock.FormatClock(rangeEndMs - rangeStartMs)} 录声音，再逐帧渲染。" : "不含声音，MC 嘴不会动。";
				VLQualityProfile rq = VLRenderQuality.Fit(VLRenderQuality.Record, rec.Width, rec.Height);
				float scale = rq.superSample;
				string renderNote = scale > 1.01f ? $"按 {Mathf.RoundToInt(rec.Width * scale)}×{Mathf.RoundToInt(rec.Height * scale)} 渲染。" : string.Empty;
				Ask($"{rec.Width}×{rec.Height} {rec.Fps} 帧，{rec.CountFrames(rangeStartMs, rangeEndMs)} 帧，约 {Gb(bytes)}。{renderNote}\n{audioNote}", () => rec.StartRender(rangeStartMs, rangeEndMs));
			}
			GUI.enabled = enabled;

			if (!string.IsNullOrEmpty(rec.LastResult))
			{
				VLGui.LCaption(rec.LastResult, VLGui.TextColor);
				if (!string.IsNullOrEmpty(rec.LastOutputPath))
				{
					VLGui.LCaption(rec.LastOutputPath);
#if UNITY_STANDALONE || UNITY_EDITOR
					if (VLGui.LButton("打开所在文件夹", VLIcon.Folder))
					{
						string folder = Directory.Exists(rec.LastOutputPath) ? rec.LastOutputPath : Path.GetDirectoryName(rec.LastOutputPath);
						if (Directory.Exists(folder)) Application.OpenURL("file:///" + folder.Replace('\\', '/'));
					}
#endif
				}
			}
		}

#if UNITY_STANDALONE || UNITY_EDITOR
		private static readonly string[] FolderLabels = { "使用此文件夹", "恢复默认", "打开" };
#else
		private static readonly string[] FolderLabels = { "使用此文件夹", "恢复默认" };
#endif

		private void DrawOutputFolder()
		{
			if (!VLOfflineRecorder.CanChooseOutputRoot)
			{
				VLGui.LCaption("MP4 存到相册 Movies/ReSekai VL，图片序列存到应用目录");
				return;
			}
			string current = VLOfflineRecorder.OutputRoot;
			if (outputDirInput == null) outputDirInput = current;
			VLGui.LCaption("保存到（新录制生效）");
			outputDirInput = VLGui.LTextField(OutputFieldName, outputDirInput);
			string typed = outputDirInput.Trim();
			buttonEnabled[0] = typed.Length > 0 && typed != current;
			buttonEnabled[1] = current != VLOfflineRecorder.DefaultOutputRoot;
			buttonEnabled[2] = true;
			int pick = VLGui.LButtonRow(FolderLabels, null, 34f, buttonEnabled);
			if (pick == 0) ApplyOutputFolder(outputDirInput);
			else if (pick == 1) ApplyOutputFolder(string.Empty);
			else if (pick == 2) OpenFolder(current);
		}

		private void ApplyOutputFolder(string folder)
		{
			string refused = VLOfflineRecorder.SetOutputRoot(folder);
			if (refused != null)
			{
				Toast(refused, 6f);
				return;
			}
			outputDirInput = VLOfflineRecorder.OutputRoot;
			GUIUtility.keyboardControl = 0;
			Toast("新录制会保存到 " + outputDirInput, 4f);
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

		// ------------------------------------------------------------------ toast and dialog

		private void DrawToast(Rect area)
		{
			if (Time.realtimeSinceStartup >= toastUntil || string.IsNullOrEmpty(toast)) return;
			if (toastStyle == null)
			{
				toastStyle = new GUIStyle(VLGui.TextStyle(14)) { wordWrap = true, alignment = TextAnchor.MiddleCenter, padding = new RectOffset(18, 18, 9, 11) };
			}
			toastContent.text = toast;
			float maxW = Mathf.Min(560f, area.width - 40f);
			float w = Mathf.Clamp(toastStyle.CalcSize(toastContent).x, 160f, maxW);
			float h = Mathf.Max(38f, toastStyle.CalcHeight(toastContent, w));
			Rect r = new Rect(area.center.x - w / 2f, area.y + (player.IsRecorderBusy ? 116f : DrawerTop), w, h);
			VLGui.Round(r, Mathf.Min(19f, h / 2f), new Color(0.05f, 0.055f, 0.075f, 0.92f));
			toastStyle.normal.textColor = VLGui.TextColor;
			GUI.Label(r, toastContent, toastStyle);
		}

		private void DrawConfirm(Rect area)
		{
			VLGui.Fill(VLGui.Full, new Color(0f, 0f, 0f, 0.55f));
			if (confirmStyle == null)
			{
				confirmStyle = new GUIStyle(VLGui.TextStyle(15)) { wordWrap = true, alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Clip };
			}
			float w = Mathf.Min(420f, area.width - 40f);
			Rect box = new Rect(area.center.x - w / 2f, area.center.y - 90f, w, 180f);
			VLGui.Round(box, 16f, new Color(0.085f, 0.095f, 0.125f, 0.98f));
			confirmStyle.normal.textColor = VLGui.TextColor;
			GUI.Label(new Rect(box.x + 20f, box.y + 16f, w - 40f, 100f), confirmText, confirmStyle);
			float bw = (w - 52f) / 2f;
			if (VLGui.Button(new Rect(box.x + 20f, box.yMax - 58f, bw, 40f), "取消", VLIcon.None, Look.Panel, fontSize: 14)) confirmText = null;
			if (VLGui.Button(new Rect(box.x + 32f + bw, box.yMax - 58f, bw, 40f), "确定", VLIcon.None, Look.Accent, fontSize: 14))
			{
				Action action = confirmAction;
				confirmText = null;
				confirmAction = null;
				action?.Invoke();
			}
		}
	}
}
