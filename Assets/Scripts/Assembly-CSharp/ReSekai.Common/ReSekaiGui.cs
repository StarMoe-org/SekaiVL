using System.Collections.Generic;
using UnityEngine;

namespace ReSekai
{
	/// <summary>Which typeface a text uses.</summary>
	public enum ReSekaiFont
	{
		/// <summary>The system's CJK font: all running text.</summary>
		Ui,
		/// <summary>Space Grotesk Bold: the wordmark and big numbers.</summary>
		Display,
		/// <summary>JetBrains Mono: numbers that line up, time codes, paths.</summary>
		Mono
	}

	/// <summary>
	/// Shared IMGUI look: physical-size scaling, safe area, fonts, colours, touch-drag scrolling. The drawn controls are
	/// in ReSekaiGuiKit.cs, the start screen the apps share in ReSekaiLauncher.cs.
	/// </summary>
	public static partial class ReSekaiGui
	{
		/// <summary>The interface is drawn on a canvas 810 units tall (1440 × 810 at 16:9); sizes in the GUI code are in those units.</summary>
		private const float ReferenceHeight = 810f;
		private const float MinVirtualHeight = 360f;

		// Surfaces, from the back to the front.
		public static readonly Color Ground = Hex(0x0B0D12);
		public static readonly Color PanelColor = Hex(0x11141B);
		public static readonly Color Raised = Hex(0x181C25);
		public static readonly Color ButtonColor = Hex(0x212633);
		public static readonly Color SelectedColor = Hex(0x262C3A);
		public static readonly Color SwitchOff = Hex(0x2B3140);
		public static readonly Color Hairline = new Color(1f, 1f, 1f, 0.07f);
		public static readonly Color HairlineStrong = new Color(1f, 1f, 1f, 0.12f);
		/// <summary>A panel floating on the stage picture.</summary>
		public static readonly Color PanelFill = new Color(0.067f, 0.078f, 0.106f, 0.94f);
		/// <summary>A control floating on the stage picture: dark and see-through.</summary>
		public static readonly Color OverlayFill = new Color(0.043f, 0.051f, 0.071f, 0.72f);

		public static readonly Color TextColor = Hex(0xE9EDF4);
		public static readonly Color TextDim = Hex(0xA7B0BF);
		public static readonly Color TextFaint = Hex(0x8A93A3);
		public static readonly Color OnAccent = Hex(0x071A1F);
		public static readonly Color KeyColor = Hex(0xFFD24A);
		public static readonly Color WarnColor = Hex(0xF5C451);
		/// <summary>Danger, and a cut in the camera path.</summary>
		public static readonly Color CutColor = Hex(0xFF5E6C);
		public static readonly Color DangerText = Hex(0xFF9AA3);

		/// <summary>The running app's colour (ReSekaiApp.Info.Accent).</summary>
		public static Color AccentColor { get; private set; } = Hex(0x39C5BB);
		private static Color AccentHover = Hex(0x55D5CB);
		private static Color AccentPressed = Hex(0x2CA69D);
		/// <summary>Text on a dark surface that belongs to the accent: a light tint of it.</summary>
		public static Color OutlineText { get; private set; } = Hex(0xCFF3EF);

		private static GUISkin skin;
		private static readonly Font[] fonts = new Font[3];
		private static readonly Dictionary<int, Vector2> scrollVelocity = new Dictionary<int, Vector2>();

		public static float Scale { get; private set; } = 1f;
		/// <summary>Usable area in GUI units (safe area).</summary>
		public static Rect Area { get; private set; }
		/// <summary>The whole screen in GUI units.</summary>
		public static Rect Full { get; private set; }
		public static Texture2D White => Texture2D.whiteTexture;

		private static Matrix4x4 savedMatrix;
		private static GUISkin savedSkin;

		public static Color Hex(uint rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 0xFF);

		/// <summary>The colour at another opacity.</summary>
		public static Color Alpha(Color c, float a) => new Color(c.r, c.g, c.b, a);

		/// <summary>The accent at an opacity: tinted surfaces and rings.</summary>
		public static Color Accent(float a) => new Color(AccentColor.r, AccentColor.g, AccentColor.b, a);

		public static void Begin()
		{
			EnsureSkin();
			savedMatrix = GUI.matrix;
			savedSkin = GUI.skin;
			GUI.skin = skin;
			Scale = ComputeScale();
			GUI.matrix = Matrix4x4.Scale(new Vector3(Scale, Scale, 1f));
			Full = new Rect(0f, 0f, Screen.width / Scale, Screen.height / Scale);
			Rect safe = Screen.safeArea;
			Area = new Rect(safe.x / Scale, (Screen.height - safe.yMax) / Scale, safe.width / Scale, safe.height / Scale);
		}

		public static void End()
		{
			GUI.matrix = savedMatrix;
			GUI.skin = savedSkin;
		}

		private static float ComputeScale()
		{
			float scale = Screen.height / ReferenceHeight;
			if (Application.isMobilePlatform && Screen.dpi > 1f)
			{
				// 36 units tall buttons come out at about 7 mm.
				scale = Mathf.Max(scale, Screen.dpi / 130f);
			}
			return Mathf.Clamp(scale, 0.75f, Mathf.Max(1f, Screen.height / MinVirtualHeight));
		}

		public static Vector2 ScreenToGui(Vector2 screenPoint)
		{
			return new Vector2(screenPoint.x / Scale, (Screen.height - screenPoint.y) / Scale);
		}

		/// <summary>A flat rectangle; fades with GUI.color like everything else.</summary>
		public static void Fill(Rect rect, Color color)
		{
			if (Event.current.type != EventType.Repaint) return;
			GUI.DrawTexture(rect, White, ScaleMode.StretchToFill, true, 0f, Tint(color), 0f, 0f);
		}

		private static void EnsureSkin()
		{
			if (skin != null && fonts[0] != null) return;
			skin = Object.Instantiate(GUI.skin);
			skin.hideFlags = HideFlags.HideAndDontSave;
			fonts[(int)ReSekaiFont.Ui] = Font.CreateDynamicFontFromOSFont(new[]
			{
				"Microsoft YaHei UI", "Microsoft YaHei", "Noto Sans CJK SC", "Noto Sans SC", "Source Han Sans SC", "PingFang SC",
				"Droid Sans Fallback", "sans-serif", "Arial"
			}, 15);
			fonts[(int)ReSekaiFont.Display] = LoadFont("resekai/SpaceGrotesk-Bold");
			fonts[(int)ReSekaiFont.Mono] = LoadFont("resekai/JetBrainsMono-Medium");
			skin.font = fonts[0];

			AccentColor = ReSekaiApp.Current.Accent;
			AccentHover = Color.Lerp(AccentColor, Color.white, 0.18f);
			AccentPressed = Color.Lerp(AccentColor, Color.black, 0.16f);
			OutlineText = Color.Lerp(AccentColor, Color.white, 0.76f);

			var label = new GUIStyle(skin.label) { fontSize = 14, wordWrap = false, richText = false, alignment = TextAnchor.MiddleLeft };
			label.normal.textColor = TextColor;
			skin.label = label;
			EnsureKit();
		}

		private static Font LoadFont(string resource)
		{
			Font font = Resources.Load<Font>(resource);
			if (font != null) return font;
			Debug.LogWarning("[ReSekaiGui] font missing: " + resource);
			return fonts[0];
		}

		/// <summary>Scroll view for touch: dragging anywhere inside scrolls (with inertia), tapping still reaches the buttons.</summary>
		public static Vector2 DragScroll(int id, Rect viewport, Vector2 scroll)
		{
			Event e = Event.current;
			if (Input.touchCount == 1)
			{
				Touch t = Input.GetTouch(0);
				Vector2 start = ScreenToGui(t.position);
				if (e.type == EventType.Repaint && viewport.Contains(start) && t.phase == TouchPhase.Moved)
				{
					float delta = t.deltaPosition.y / Scale;
					scroll.y += delta;
					float dt = Mathf.Max(0.001f, t.deltaTime);
					scrollVelocity[id] = new Vector2(0f, delta / dt);
					// A moving finger is scrolling, not pressing.
					if (Mathf.Abs(delta) > 1.5f) GUIUtility.hotControl = 0;
				}
			}
			else if (e.type == EventType.Repaint && scrollVelocity.TryGetValue(id, out Vector2 v) && Mathf.Abs(v.y) > 5f)
			{
				scroll.y += v.y * Time.unscaledDeltaTime;
				scrollVelocity[id] = v * Mathf.Exp(-5f * Time.unscaledDeltaTime);
			}
			scroll.y = Mathf.Max(0f, scroll.y);
			return scroll;
		}

		/// <summary>
		/// A vertical scroll area drawn by rectangles: returns the width left for the content (a thin bar takes 12 units
		/// when the content is taller than the view). Coordinates inside start at 0, 0. Close with <see cref="EndScroll"/>.
		/// Not nested, and <paramref name="view"/> is in screen GUI units (not inside a group).
		/// </summary>
		public static float BeginScroll(int id, Rect view, ref Vector2 scroll, float contentHeight)
		{
			bool bar = contentHeight > view.height + 0.5f;
			float width = view.width - (bar ? 12f : 0f);
			scroll = DragScroll(id, view, scroll);
			scroll.y = Mathf.Clamp(scroll.y, 0f, Mathf.Max(0f, contentHeight - view.height));
			scroll = GUI.BeginScrollView(view, scroll, new Rect(0f, 0f, width, contentHeight), false, false, GUIStyle.none, ThinScrollbar);
			scrollDepth++;
			scrollVisible = new Rect(scroll.x, scroll.y, view.width, view.height);
			return width;
		}

		public static void EndScroll()
		{
			scrollDepth--;
			GUI.EndScrollView();
		}
	}
}
