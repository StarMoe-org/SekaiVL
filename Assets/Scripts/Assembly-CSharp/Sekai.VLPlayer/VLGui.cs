using System.Collections.Generic;
using UnityEngine;

namespace Sekai.VLPlayer
{
	/// <summary>Shared IMGUI look: physical-size scaling, safe area, CJK font, touch-drag scrolling. The player's drawn controls are in VLGuiKit.cs.</summary>
	public static partial class VLGui
	{
		private const float DesktopReferenceHeight = 720f;
		private const float MinVirtualHeight = 360f;

		private static GUISkin skin;
		private static readonly Dictionary<int, Vector2> scrollVelocity = new Dictionary<int, Vector2>();

		public static float Scale { get; private set; } = 1f;
		/// <summary>Usable area in GUI units (safe area).</summary>
		public static Rect Area { get; private set; }
		/// <summary>The whole screen in GUI units.</summary>
		public static Rect Full { get; private set; }

		public static GUIStyle Label { get; private set; }
		/// <summary>One line, cut off at the edge.</summary>
		public static GUIStyle Line { get; private set; }
		/// <summary>Wrapped text of unknown length in a fixed box.</summary>
		public static GUIStyle Block { get; private set; }
		public static GUIStyle Small { get; private set; }
		public static GUIStyle SmallLine { get; private set; }
		public static GUIStyle Title { get; private set; }
		public static GUIStyle ButtonStyle { get; private set; }
		public static GUIStyle ButtonOn { get; private set; }
		public static GUIStyle Primary { get; private set; }
		public static GUIStyle ListItem { get; private set; }
		public static GUIStyle ListItemOn { get; private set; }
		public static GUIStyle Panel { get; private set; }
		public static GUIStyle Center { get; private set; }
		public static Texture2D White => Texture2D.whiteTexture;

		private static Matrix4x4 savedMatrix;
		private static GUISkin savedSkin;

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
			float scale = Screen.height / DesktopReferenceHeight;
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

		private static Texture2D Solid(Color color)
		{
			var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
			tex.SetPixel(0, 0, color);
			tex.Apply();
			return tex;
		}

		private static void EnsureSkin()
		{
			if (skin != null && Label != null) return;
			skin = Object.Instantiate(GUI.skin);
			skin.hideFlags = HideFlags.HideAndDontSave;
			skin.font = Font.CreateDynamicFontFromOSFont(new[]
			{
				"Microsoft YaHei UI", "Microsoft YaHei", "Noto Sans CJK SC", "Noto Sans SC", "Source Han Sans SC", "PingFang SC",
				"Droid Sans Fallback", "sans-serif", "Arial"
			}, 15);

			Texture2D panel = Solid(new Color(0.07f, 0.08f, 0.11f, 0.92f));
			Texture2D normal = Solid(new Color(0.20f, 0.23f, 0.29f, 1f));
			Texture2D hover = Solid(new Color(0.27f, 0.31f, 0.39f, 1f));
			Texture2D active = Solid(new Color(0.15f, 0.17f, 0.22f, 1f));
			Texture2D accent = Solid(new Color(0.13f, 0.55f, 0.55f, 1f));
			Texture2D accentHover = Solid(new Color(0.17f, 0.65f, 0.65f, 1f));
			Texture2D field = Solid(new Color(0.12f, 0.13f, 0.17f, 1f));
			Texture2D clear = Solid(new Color(0f, 0f, 0f, 0f));

			Label = new GUIStyle(skin.label) { fontSize = 15, wordWrap = true, richText = false, alignment = TextAnchor.MiddleLeft };
			// Android lays rows out by the Latin font's height and cuts off the taller CJK glyphs of the fallback font.
			Label.padding = new RectOffset(2, 2, 3, 5);
			Label.clipping = TextClipping.Overflow;
			Label.normal.textColor = new Color(0.92f, 0.94f, 0.97f);
			Line = new GUIStyle(Label) { wordWrap = false, clipping = TextClipping.Clip };
			Block = new GUIStyle(Label) { clipping = TextClipping.Clip };
			Small = new GUIStyle(Label) { fontSize = 13 };
			Small.normal.textColor = new Color(0.68f, 0.72f, 0.79f);
			SmallLine = new GUIStyle(Small) { wordWrap = false, clipping = TextClipping.Clip };
			Title = new GUIStyle(Label) { fontSize = 17, fontStyle = FontStyle.Bold };
			Center = new GUIStyle(Label) { alignment = TextAnchor.MiddleCenter };

			ButtonStyle = MakeButton(normal, hover, active);
			ButtonOn = MakeButton(accent, accentHover, accent);
			Primary = MakeButton(accent, accentHover, accent);
			Primary.fontStyle = FontStyle.Bold;
			ListItem = MakeButton(clear, hover, active);
			ListItem.alignment = TextAnchor.MiddleLeft;
			ListItem.padding = new RectOffset(10, 10, 4, 4);
			ListItemOn = new GUIStyle(ListItem);
			ListItemOn.normal.background = accent;
			ListItemOn.hover.background = accentHover;

			Panel = new GUIStyle { padding = new RectOffset(10, 10, 10, 10) };
			Panel.normal.background = panel;

			skin.label = Label;
			skin.button = ButtonStyle;
			skin.textField.fontSize = 15;
			skin.textField.padding = new RectOffset(8, 8, 7, 7);
			skin.textField.normal.background = skin.textField.hover.background = skin.textField.focused.background = field;
			skin.textField.normal.textColor = skin.textField.focused.textColor = skin.textField.hover.textColor = Color.white;
			skin.toggle.fontSize = 15;
			skin.toggle.alignment = TextAnchor.MiddleLeft;
			skin.horizontalSlider.fixedHeight = 20f;
			skin.horizontalSliderThumb.fixedWidth = 18f;
			skin.horizontalSliderThumb.fixedHeight = 20f;
			skin.verticalScrollbar.fixedWidth = 14f;
			EnsureKit();
		}

		private static GUIStyle MakeButton(Texture2D normal, Texture2D hover, Texture2D active)
		{
			var style = new GUIStyle(skin.button)
			{
				fontSize = 15,
				alignment = TextAnchor.MiddleCenter,
				border = new RectOffset(0, 0, 0, 0),
				margin = new RectOffset(3, 3, 3, 3),
				padding = new RectOffset(8, 8, 4, 4),
				wordWrap = false,
				clipping = TextClipping.Clip
			};
			style.normal.background = normal;
			style.hover.background = hover;
			style.active.background = active;
			style.focused.background = normal;
			style.normal.textColor = style.hover.textColor = style.active.textColor = style.focused.textColor = new Color(0.95f, 0.96f, 0.98f);
			return style;
		}

		public static bool Toggle(string text, bool on, float width = 0f, float height = 36f)
		{
			return width > 0f
				? GUILayout.Button(text, on ? ButtonOn : ButtonStyle, GUILayout.Width(width), GUILayout.Height(height))
				: GUILayout.Button(text, on ? ButtonOn : ButtonStyle, GUILayout.Height(height));
		}

		public static bool Btn(string text, float width = 0f, float height = 36f)
		{
			return Toggle(text, false, width, height);
		}

		/// <summary>A checkbox that is large enough for a finger; the whole row reacts.</summary>
		public static bool Check(string text, bool on)
		{
			return Check(GUILayoutUtility.GetRect(10f, 36f, GUILayout.ExpandWidth(true)), text, on);
		}

		public static bool Check(Rect rect, string text, bool on)
		{
			if (GUI.Button(rect, GUIContent.none, ListItem)) on = !on;
			Rect box = new Rect(rect.x + 4f, rect.center.y - 10f, 20f, 20f);
			float alpha = GUI.enabled ? 1f : 0.5f;
			Fill(box, new Color(0.35f, 0.39f, 0.47f, alpha));
			Fill(new Rect(box.x + 2f, box.y + 2f, 16f, 16f), on ? new Color(0.17f, 0.70f, 0.70f, alpha) : new Color(0.10f, 0.11f, 0.14f, alpha));
			GUI.Label(new Rect(rect.x + 32f, rect.y, rect.width - 32f, rect.height), text, Line);
			return on;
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
	}
}
