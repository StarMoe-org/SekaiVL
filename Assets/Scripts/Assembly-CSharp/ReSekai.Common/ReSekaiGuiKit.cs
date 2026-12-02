using System.Collections.Generic;
using UnityEngine;

namespace ReSekai
{
	/// <summary>
	/// The player's drawn controls: rounded surfaces, icon buttons, segmented choices, switches, sliders and tooltips.
	/// Everything is drawn by hand so it can be rounded and tinted; GUI.color fades it all together.
	/// </summary>
	public static partial class ReSekaiGui
	{
		public enum Look
		{
			/// <summary>Floating on the stage picture: dark and see-through.</summary>
			Overlay,
			/// <summary>Inside a panel.</summary>
			Panel,
			/// <summary>No surface until hovered.</summary>
			Ghost,
			Accent,
			/// <summary>Overlay surface with an accent ring: something open, or the main action of a toolbar.</summary>
			Outline,
			Danger
		}

		public static readonly Color AccentColor = new Color32(0x39, 0xC5, 0xBB, 0xFF);
		private static readonly Color AccentHover = new Color32(0x55, 0xD5, 0xCB, 0xFF);
		private static readonly Color AccentPressed = new Color32(0x2C, 0xA6, 0x9D, 0xFF);
		public static readonly Color OnAccent = new Color32(0x07, 0x21, 0x1F, 0xFF);
		public static readonly Color TextColor = new Color32(0xE6, 0xEA, 0xF0, 0xFF);
		public static readonly Color TextDim = new Color32(0x9A, 0xA3, 0xB2, 0xFF);
		public static readonly Color TextFaint = new Color32(0x6E, 0x77, 0x86, 0xFF);
		public static readonly Color OutlineText = new Color32(0xCF, 0xF3, 0xEF, 0xFF);
		public static readonly Color PanelFill = new Color(0.063f, 0.071f, 0.094f, 0.93f);
		public static readonly Color OverlayFill = new Color(0.063f, 0.071f, 0.094f, 0.62f);
		public static readonly Color DangerText = new Color32(0xFF, 0x8A, 0x94, 0xFF);
		public static readonly Color CutColor = new Color32(0xFF, 0x5E, 0x6C, 0xFF);
		public static readonly Color WarnColor = new Color32(0xF5, 0xC4, 0x51, 0xFF);
		public static readonly Color KeyColor = new Color32(0xFF, 0xD2, 0x4A, 0xFF);
		public static readonly Color Hairline = new Color(1f, 1f, 1f, 0.08f);

		public const string ThinScrollbarName = "cpthinbar";

		private static readonly GUIContent tempContent = new GUIContent();
		private static readonly Dictionary<int, GUIStyle> textStyles = new Dictionary<int, GUIStyle>();
		private static readonly Dictionary<int, Texture2D> cornerTextures = new Dictionary<int, Texture2D>();
		private static readonly float[] segmentWidths = new float[16];
		private static bool? shaderRounding;
		private static Texture2D fadeDown;
		private static Texture2D fadeUp;
		private static Texture2D dashTexture;
		private static GUIStyle sliderNone;
		private static GUIStyle thumbNone;
		private static GUIStyle fieldStyle;
		private static GUIStyle cell;
		private static GUIStyle caption;
		private static string frameTip;
		private static string shownTip;
		private static float tipSince;

		public static GUIStyle ThinScrollbar { get; private set; }

		// ------------------------------------------------------------------ setup

		/// <summary>Called by EnsureSkin once the skin and its font exist.</summary>
		private static void EnsureKit()
		{
			fadeDown = Ramp(true);
			fadeUp = Ramp(false);
			dashTexture = new Texture2D(8, 1, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.HideAndDontSave,
				wrapMode = TextureWrapMode.Repeat,
				filterMode = FilterMode.Point
			};
			for (int i = 0; i < 8; i++) dashTexture.SetPixel(i, 0, new Color(1f, 1f, 1f, i < 4 ? 1f : 0f));
			dashTexture.Apply();

			sliderNone = new GUIStyle { fixedHeight = 0f };
			thumbNone = new GUIStyle { fixedWidth = 16f, fixedHeight = 22f };
			cell = new GUIStyle { margin = new RectOffset(0, 0, 3, 3) };
			caption = new GUIStyle(skin.label)
			{
				fontSize = 12, wordWrap = true, richText = false, alignment = TextAnchor.UpperLeft,
				padding = new RectOffset(2, 2, 2, 4), margin = new RectOffset(0, 0, 2, 4), clipping = TextClipping.Overflow
			};
			caption.normal.textColor = TextDim;

			fieldStyle = new GUIStyle(skin.textField)
			{
				fontSize = 14, padding = new RectOffset(10, 10, 8, 8), border = new RectOffset(0, 0, 0, 0)
			};
			foreach (GUIStyleState state in new[] { fieldStyle.normal, fieldStyle.hover, fieldStyle.focused, fieldStyle.active, fieldStyle.onNormal, fieldStyle.onHover, fieldStyle.onFocused, fieldStyle.onActive })
			{
				state.background = null;
				state.textColor = TextColor;
			}
			skin.settings.cursorColor = AccentColor;
			skin.settings.selectionColor = new Color(AccentColor.r, AccentColor.g, AccentColor.b, 0.35f);

			// A thin rounded scrollbar; GUI finds its thumb and buttons by name in the skin.
			Texture2D pill = PillTexture(6, new Color(1f, 1f, 1f, 0.26f));
			ThinScrollbar = new GUIStyle { name = ThinScrollbarName, fixedWidth = 6f, margin = new RectOffset(6, 0, 0, 0) };
			var thumb = new GUIStyle { name = ThinScrollbarName + "thumb", fixedWidth = 6f, border = new RectOffset(3, 3, 3, 3) };
			thumb.normal.background = pill;
			var up = new GUIStyle { name = ThinScrollbarName + "upbutton", fixedHeight = 0f, fixedWidth = 6f };
			var down = new GUIStyle { name = ThinScrollbarName + "downbutton", fixedHeight = 0f, fixedWidth = 6f };
			var custom = new List<GUIStyle>(skin.customStyles ?? new GUIStyle[0]) { ThinScrollbar, thumb, up, down };
			skin.customStyles = custom.ToArray();
		}

		private static Texture2D Ramp(bool darkAtTop)
		{
			const int n = 64;
			var tex = new Texture2D(1, n, TextureFormat.RGBA32, false)
			{
				hideFlags = HideFlags.HideAndDontSave,
				wrapMode = TextureWrapMode.Clamp,
				filterMode = FilterMode.Bilinear
			};
			for (int i = 0; i < n; i++)
			{
				// Row 0 is the bottom.
				float t = i / (float)(n - 1);
				tex.SetPixel(0, i, new Color(1f, 1f, 1f, darkAtTop ? t : 1f - t));
			}
			tex.Apply();
			return tex;
		}

		private static Texture2D PillTexture(int size, Color color)
		{
			var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
			float r = size / 2f;
			for (int y = 0; y < size; y++)
			{
				for (int x = 0; x < size; x++)
				{
					float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
					tex.SetPixel(x, y, new Color(color.r, color.g, color.b, color.a * Mathf.Clamp01(r - d + 0.5f)));
				}
			}
			tex.Apply();
			return tex;
		}

		/// <summary>Unity draws rounded rectangles with a built-in shader; if a build lacks it, corners come from textures.</summary>
		private static bool ShaderRounding
		{
			get
			{
				if (shaderRounding == null)
				{
					shaderRounding = Shader.Find("Hidden/Internal-GUIRoundedRect") != null;
					Debug.Log("[ReSekaiGui] rounded corners: " + (shaderRounding.Value ? "GUI shader" : "texture fallback"));
				}
				return shaderRounding.Value;
			}
		}

		// ------------------------------------------------------------------ painting

		/// <summary>The colour as it will show: times GUI.color (the HUD fade) and halved while disabled.</summary>
		public static Color Tint(Color c)
		{
			Color g = GUI.color;
			return new Color(c.r * g.r, c.g * g.g, c.b * g.b, c.a * g.a * (GUI.enabled ? 1f : 0.5f));
		}

		public static void Round(Rect r, float radius, Color color)
		{
			if (Event.current.type != EventType.Repaint || r.width <= 0f || r.height <= 0f) return;
			Color c = Tint(color);
			if (c.a <= 0.002f) return;
			radius = Mathf.Clamp(radius, 0f, Mathf.Min(r.width, r.height) * 0.5f);
			if (radius < 0.5f)
			{
				GUI.DrawTexture(r, White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
			}
			else if (ShaderRounding)
			{
				GUI.DrawTexture(r, White, ScaleMode.StretchToFill, true, 0f, c, 0f, radius);
			}
			else
			{
				RoundFromTextures(r, radius, c);
			}
		}

		public static void RoundOutline(Rect r, float radius, float width, Color color)
		{
			if (Event.current.type != EventType.Repaint || r.width <= 0f || r.height <= 0f) return;
			Color c = Tint(color);
			if (c.a <= 0.002f) return;
			radius = Mathf.Clamp(radius, 0f, Mathf.Min(r.width, r.height) * 0.5f);
			if (ShaderRounding)
			{
				GUI.DrawTexture(r, White, ScaleMode.StretchToFill, true, 0f, c, width, radius);
				return;
			}
			GUI.DrawTexture(new Rect(r.x + radius, r.y, r.width - 2f * radius, width), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
			GUI.DrawTexture(new Rect(r.x + radius, r.yMax - width, r.width - 2f * radius, width), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
			GUI.DrawTexture(new Rect(r.x, r.y + radius, width, r.height - 2f * radius), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
			GUI.DrawTexture(new Rect(r.xMax - width, r.y + radius, width, r.height - 2f * radius), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
		}

		private static void RoundFromTextures(Rect r, float radius, Color c)
		{
			int px = Mathf.Clamp(Mathf.RoundToInt(radius * Scale), 1, 128);
			if (!cornerTextures.TryGetValue(px, out Texture2D disc) || disc == null)
			{
				disc = PillTexture(px * 2, Color.white);
				disc.filterMode = FilterMode.Bilinear;
				cornerTextures[px] = disc;
			}
			Color saved = GUI.color;
			GUI.color = c;
			GUI.DrawTextureWithTexCoords(new Rect(r.x, r.y, radius, radius), disc, new Rect(0f, 0.5f, 0.5f, 0.5f));
			GUI.DrawTextureWithTexCoords(new Rect(r.xMax - radius, r.y, radius, radius), disc, new Rect(0.5f, 0.5f, 0.5f, 0.5f));
			GUI.DrawTextureWithTexCoords(new Rect(r.x, r.yMax - radius, radius, radius), disc, new Rect(0f, 0f, 0.5f, 0.5f));
			GUI.DrawTextureWithTexCoords(new Rect(r.xMax - radius, r.yMax - radius, radius, radius), disc, new Rect(0.5f, 0f, 0.5f, 0.5f));
			GUI.color = saved;
			GUI.DrawTexture(new Rect(r.x + radius, r.y, r.width - 2f * radius, radius), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
			GUI.DrawTexture(new Rect(r.x, r.y + radius, r.width, r.height - 2f * radius), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
			GUI.DrawTexture(new Rect(r.x + radius, r.yMax - radius, r.width - 2f * radius, radius), White, ScaleMode.StretchToFill, true, 0f, c, 0f, 0f);
		}

		/// <summary>Black fading to clear: darkest at the top, or at the bottom.</summary>
		public static void Scrim(Rect r, bool darkAtTop, float alpha)
		{
			if (Event.current.type != EventType.Repaint) return;
			GUI.DrawTexture(r, darkAtTop ? fadeDown : fadeUp, ScaleMode.StretchToFill, true, 0f, Tint(new Color(0f, 0f, 0f, alpha)), 0f, 0f);
		}

		/// <summary>A horizontal dashed line, 4 on and 4 off.</summary>
		public static void Dashed(Rect r, Color color)
		{
			if (Event.current.type != EventType.Repaint || r.width <= 0f) return;
			Color saved = GUI.color;
			GUI.color = Tint(color);
			GUI.DrawTextureWithTexCoords(r, dashTexture, new Rect(0f, 0f, r.width / 8f, 1f));
			GUI.color = saved;
		}

		// ------------------------------------------------------------------ text

		public static GUIStyle TextStyle(int size, bool bold = false, TextAnchor anchor = TextAnchor.MiddleLeft, bool clip = false)
		{
			int key = size * 64 + (bold ? 32 : 0) + (int)anchor * 2 + (clip ? 1 : 0);
			if (textStyles.TryGetValue(key, out GUIStyle style)) return style;
			style = new GUIStyle(skin.label)
			{
				fontSize = size,
				fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
				alignment = anchor,
				wordWrap = false,
				richText = false,
				// CJK glyphs of the fallback font sit low; a little more room below keeps them centred and uncut.
				padding = new RectOffset(0, 0, 1, 3),
				margin = new RectOffset(0, 0, 0, 0),
				clipping = clip ? TextClipping.Clip : TextClipping.Overflow
			};
			textStyles[key] = style;
			return style;
		}

		public static void Text(Rect r, string text, int size, Color color, bool bold = false, TextAnchor anchor = TextAnchor.MiddleLeft, bool clip = false)
		{
			if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(text)) return;
			GUIStyle style = TextStyle(size, bold, anchor, clip);
			style.normal.textColor = color;
			GUI.Label(r, text, style);
		}

		/// <summary>Text over the stage picture, with a soft shadow so bright scenes do not swallow it.</summary>
		public static void ShadowText(Rect r, string text, int size, Color color, bool bold = false, TextAnchor anchor = TextAnchor.MiddleLeft, bool clip = false)
		{
			Text(new Rect(r.x, r.y + 1f, r.width, r.height), text, size, new Color(0f, 0f, 0f, 0.55f), bold, anchor, clip);
			Text(r, text, size, color, bold, anchor, clip);
		}

		public static float Measure(string text, int size, bool bold = false)
		{
			if (string.IsNullOrEmpty(text)) return 0f;
			tempContent.text = text;
			return TextStyle(size, bold).CalcSize(tempContent).x;
		}

		// ------------------------------------------------------------------ input

		private static int Hint(string text, int salt) => ((text != null ? text.GetHashCode() : 0) * 31) ^ salt;

		/// <summary>A press that counts when released over the same rectangle, like GUI.Button; true on that release.</summary>
		private static bool Press(int id, Rect r)
		{
			Event e = Event.current;
			switch (e.GetTypeForControl(id))
			{
				case EventType.MouseDown:
					if (GUI.enabled && e.button == 0 && r.Contains(e.mousePosition))
					{
						GUIUtility.hotControl = id;
						e.Use();
					}
					break;
				case EventType.MouseDrag:
					if (GUIUtility.hotControl == id) e.Use();
					break;
				case EventType.MouseUp:
					if (GUIUtility.hotControl == id)
					{
						GUIUtility.hotControl = 0;
						e.Use();
						return r.Contains(e.mousePosition);
					}
					break;
			}
			return false;
		}

		/// <summary>Hover only exists for a mouse.</summary>
		public static bool Hover(Rect r)
		{
			return !Application.isMobilePlatform && GUI.enabled && GUIUtility.hotControl == 0 && r.Contains(Event.current.mousePosition);
		}

		// ------------------------------------------------------------------ buttons

		private static float IconSizeFor(int fontSize) => fontSize >= 14 ? 18f : 17f;

		public static float ButtonWidth(string text, ReSekaiIcon icon = ReSekaiIcon.None, int fontSize = 14, float height = 36f, string badge = null, ReSekaiIcon trail = ReSekaiIcon.None, string hint = null)
		{
			bool hasText = !string.IsNullOrEmpty(text);
			if (!hasText && badge == null && trail == ReSekaiIcon.None) return height;
			float w = 0f;
			if (icon != ReSekaiIcon.None) w += IconSizeFor(fontSize) + (hasText ? 6f : 0f);
			if (hasText) w += Measure(text, fontSize);
			if (hint != null) w += 5f + Measure(hint, 11);
			if (badge != null) w += 6f + BadgeWidth(badge);
			if (trail != ReSekaiIcon.None) w += 3f + 15f;
			return Mathf.Ceil(w + (icon != ReSekaiIcon.None ? 9f : 12f) + (trail != ReSekaiIcon.None ? 8f : 12f));
		}

		private static float BadgeWidth(string badge) => Mathf.Max(18f, Measure(badge, 12) + 12f);

		private static float RadiusFor(Rect r) => Mathf.Min(10f, r.height * 0.29f);

		private static Color FaceColor(Look look, bool on, bool hover, bool down)
		{
			if (on || look == Look.Accent) return down ? AccentPressed : hover ? AccentHover : AccentColor;
			switch (look)
			{
				case Look.Overlay:
				case Look.Outline:
					return down ? new Color(0.03f, 0.035f, 0.05f, 0.8f) : hover ? new Color(0.14f, 0.16f, 0.2f, 0.8f) : OverlayFill;
				case Look.Ghost:
					return down ? new Color(1f, 1f, 1f, 0.05f) : hover ? new Color(1f, 1f, 1f, 0.09f) : Color.clear;
				default:
					return down ? new Color(1f, 1f, 1f, 0.04f) : hover ? new Color(1f, 1f, 1f, 0.12f) : new Color(1f, 1f, 1f, 0.07f);
			}
		}

		private static Color InkColor(Look look, bool on)
		{
			if (on || look == Look.Accent) return OnAccent;
			if (look == Look.Danger) return DangerText;
			if (look == Look.Outline) return OutlineText;
			return TextColor;
		}

		/// <summary>
		/// Icon and/or text on a rounded surface. <paramref name="fontSize"/> 0 means 14 on the stage, 13 in panels.
		/// <paramref name="hint"/> is a small dim note after the text (a shortcut key); <paramref name="badge"/> a count pill.
		/// </summary>
		public static bool Button(Rect r, string text, ReSekaiIcon icon = ReSekaiIcon.None, Look look = Look.Panel, bool on = false, string tip = null,
			string badge = null, int fontSize = 0, ReSekaiIcon trail = ReSekaiIcon.None, string hint = null)
		{
			int id = GUIUtility.GetControlID(Hint(text, (int)icon * 7919 + 0x5A17), FocusType.Passive);
			bool clicked = Press(id, r);
			if (Event.current.type != EventType.Repaint) return clicked;

			if (fontSize <= 0) fontSize = look == Look.Overlay || look == Look.Outline ? 14 : 13;
			bool down = GUIUtility.hotControl == id;
			bool hover = down || Hover(r);
			float radius = RadiusFor(r);
			Round(r, radius, FaceColor(look, on, hover, down));
			if (look == Look.Outline && !on) RoundOutline(r, radius, 1.5f, AccentColor);
			if (tip != null && hover) SetTip(tip);
			DrawContent(r, text, icon, InkColor(look, on), on || look == Look.Accent, fontSize, badge, trail, hint, on);
			return clicked;
		}

		private static void DrawContent(Rect r, string text, ReSekaiIcon icon, Color ink, bool bold, int fontSize, string badge, ReSekaiIcon trail, string hint, bool onAccent)
		{
			bool hasText = !string.IsNullOrEmpty(text);
			float iconSize = IconSizeFor(fontSize);
			float textW = hasText ? Measure(text, fontSize, bold) : 0f;
			float w = (icon != ReSekaiIcon.None ? iconSize + (hasText ? 6f : 0f) : 0f) + textW;
			float hintW = hint != null ? Measure(hint, 11) : 0f;
			if (hint != null) w += 5f + hintW;
			if (badge != null) w += 6f + BadgeWidth(badge);
			if (trail != ReSekaiIcon.None) w += 3f + 15f;
			float x = Mathf.Max(r.x + 6f, r.center.x - w / 2f);
			if (icon != ReSekaiIcon.None)
			{
				ReSekaiIcons.Draw(new Rect(x, r.y, iconSize, r.height), icon, ink, iconSize);
				x += iconSize + (hasText ? 6f : 0f);
			}
			if (hasText)
			{
				Text(new Rect(x, r.y, Mathf.Min(textW + 2f, r.xMax - x), r.height), text, fontSize, ink, bold, TextAnchor.MiddleLeft, true);
				x += textW;
			}
			if (hint != null)
			{
				Text(new Rect(x + 5f, r.y, hintW + 2f, r.height), hint, 11, onAccent ? ink : new Color(ink.r, ink.g, ink.b, 0.55f));
				x += 5f + hintW;
			}
			if (badge != null)
			{
				float bw = BadgeWidth(badge);
				Rect b = new Rect(x + 6f, r.center.y - 9f, bw, 18f);
				Round(b, 9f, onAccent ? new Color(0f, 0f, 0f, 0.15f) : new Color(1f, 1f, 1f, 0.14f));
				Text(b, badge, 12, ink, false, TextAnchor.MiddleCenter);
				x += 6f + bw;
			}
			if (trail != ReSekaiIcon.None) ReSekaiIcons.Draw(new Rect(x + 3f, r.y, 15f, r.height), trail, ink, 15f);
		}

		public static void DrawSwitch(Rect s, bool on)
		{
			Round(s, s.height / 2f, on ? AccentColor : new Color(1f, 1f, 1f, 0.22f));
			float knob = s.height - 4f;
			Round(new Rect(on ? s.xMax - 2f - knob : s.x + 2f, s.y + 2f, knob, knob), knob / 2f, Color.white);
		}

		public static float SwitchButtonWidth(string text, int fontSize = 14) => Mathf.Ceil(12f + Measure(text, fontSize) + 10f + 34f + 10f);

		/// <summary>A label with a switch at its right end; the whole surface toggles it.</summary>
		public static bool SwitchButton(Rect r, string text, bool on, Look look = Look.Overlay, int fontSize = 14, string tip = null)
		{
			int id = GUIUtility.GetControlID(Hint(text, 0x2B1D), FocusType.Passive);
			bool clicked = Press(id, r);
			if (Event.current.type != EventType.Repaint) return clicked;
			bool down = GUIUtility.hotControl == id;
			bool hover = down || Hover(r);
			Round(r, RadiusFor(r), FaceColor(look, false, hover, down));
			if (tip != null && hover) SetTip(tip);
			Text(new Rect(r.x + 12f, r.y, r.width - 58f, r.height), text, fontSize, TextColor, false, TextAnchor.MiddleLeft, true);
			DrawSwitch(new Rect(r.xMax - 10f - 34f, r.center.y - 10f, 34f, 20f), on);
			return clicked;
		}

		// ------------------------------------------------------------------ segmented choice

		public static float SegmentedWidth(string[] labels, int fontSize = 13)
		{
			float w = 4f;
			for (int i = 0; i < labels.Length; i++) w += Mathf.Ceil(Measure(labels[i], fontSize, true)) + 22f;
			return w;
		}

		/// <summary>
		/// One of several, side by side. Returns the index clicked this event, or -1. <paramref name="dangerIndex"/> is shown
		/// in red (a cut).
		/// </summary>
		public static int Segmented(Rect r, string[] labels, int selected, int fontSize = 13, int dangerIndex = -1, string[] tips = null)
		{
			int n = Mathf.Min(labels.Length, segmentWidths.Length);
			if (n == 0) return -1;
			bool repaint = Event.current.type == EventType.Repaint;
			float radius = RadiusFor(r);
			if (repaint) Round(r, radius, new Color(1f, 1f, 1f, 0.07f));
			float total = 0f;
			for (int i = 0; i < n; i++)
			{
				segmentWidths[i] = Mathf.Ceil(Measure(labels[i], fontSize, true)) + 22f;
				total += segmentWidths[i];
			}
			float spare = r.width - 4f - total;
			int result = -1;
			float x = r.x + 2f;
			for (int i = 0; i < n; i++)
			{
				float w = spare >= 0f ? segmentWidths[i] + spare / n : segmentWidths[i] * (r.width - 4f) / total;
				Rect s = new Rect(x, r.y + 2f, w, r.height - 4f);
				x += w;
				int id = GUIUtility.GetControlID(Hint(labels[i], 0x3C9 + i), FocusType.Passive);
				if (Press(id, s)) result = i;
				if (!repaint) continue;
				bool on = i == selected;
				bool down = GUIUtility.hotControl == id;
				bool hover = down || Hover(s);
				if (on) Round(s, radius - 2f, i == dangerIndex ? CutColor : AccentColor);
				else if (hover) Round(s, radius - 2f, new Color(1f, 1f, 1f, down ? 0.03f : 0.08f));
				if (hover && tips != null && i < tips.Length && tips[i] != null) SetTip(tips[i]);
				Color ink = on ? OnAccent : i == dangerIndex ? DangerText : new Color(0.79f, 0.82f, 0.86f);
				Text(s, labels[i], fontSize, ink, on, TextAnchor.MiddleCenter, true);
			}
			return result;
		}

		// ------------------------------------------------------------------ slider, field, rows

		/// <summary>GUI's own slider for the dragging, drawn as a thin track with a round knob.</summary>
		public static float Slider(Rect r, float value, float min, float max)
		{
			value = GUI.HorizontalSlider(r, value, min, max, sliderNone, thumbNone);
			if (Event.current.type == EventType.Repaint)
			{
				float t = Mathf.InverseLerp(min, max, value);
				float cx = r.x + 8f + t * (r.width - 16f);
				Rect track = new Rect(r.x + 2f, r.center.y - 2f, r.width - 4f, 4f);
				Round(track, 2f, new Color(1f, 1f, 1f, 0.14f));
				Round(new Rect(track.x, track.y, cx - track.x, 4f), 2f, AccentColor);
				Round(new Rect(cx - 7f, r.center.y - 7f, 14f, 14f), 7f, Color.white);
			}
			return value;
		}

		public static string TextField(Rect r, string controlName, string value, int maxLength)
		{
			if (Event.current.type == EventType.Repaint)
			{
				Round(r, 9f, new Color(1f, 1f, 1f, 0.06f));
				if (GUI.GetNameOfFocusedControl() == controlName) RoundOutline(r, 9f, 1.5f, AccentColor);
			}
			GUI.SetNextControlName(controlName);
			return GUI.TextField(r, value ?? string.Empty, maxLength, fieldStyle);
		}

		/// <summary>A selectable row; draw its content after. Only the left <paramref name="hitWidth"/> reacts, so a button at the right end stays reachable.</summary>
		public static bool ListRow(Rect r, bool selected, int hint, float hitWidth = -1f)
		{
			Rect hit = hitWidth > 0f ? new Rect(r.x, r.y, Mathf.Min(hitWidth, r.width), r.height) : r;
			int id = GUIUtility.GetControlID(hint, FocusType.Passive);
			bool clicked = Press(id, hit);
			if (Event.current.type == EventType.Repaint)
			{
				bool down = GUIUtility.hotControl == id;
				if (selected)
				{
					Round(r, 8f, new Color(AccentColor.r, AccentColor.g, AccentColor.b, 0.16f));
					RoundOutline(r, 8f, 1f, new Color(AccentColor.r, AccentColor.g, AccentColor.b, 0.5f));
				}
				else if (down || Hover(hit))
				{
					Round(r, 8f, new Color(1f, 1f, 1f, down ? 0.04f : 0.07f));
				}
			}
			return clicked;
		}

		// ------------------------------------------------------------------ GUILayout wrappers (scrolling drawers)

		/// <summary>A full-width layout slot with 3 units above and below.</summary>
		public static Rect LRect(float height)
		{
			return GUILayoutUtility.GetRect(10f, height, cell, GUILayout.ExpandWidth(true), GUILayout.Height(height));
		}

		public static void LHeading(string text, string note = null)
		{
			Rect r = LRect(26f);
			Text(r, text, 15, TextColor, true);
			if (note != null) Text(r, note, 12, TextDim, false, TextAnchor.MiddleRight);
		}

		public static void LCaption(string text, Color? color = null)
		{
			caption.normal.textColor = color ?? TextDim;
			GUILayout.Label(text, caption);
		}

		public static void LSeparator()
		{
			Rect r = LRect(7f);
			if (Event.current.type == EventType.Repaint) GUI.DrawTexture(new Rect(r.x, r.center.y, r.width, 1f), White, ScaleMode.StretchToFill, true, 0f, Tint(Hairline), 0f, 0f);
		}

		public static bool LButton(string text, ReSekaiIcon icon = ReSekaiIcon.None, Look look = Look.Panel, bool on = false, float height = 34f, string tip = null)
		{
			return Button(LRect(height), text, icon, look, on, tip);
		}

		/// <summary>Buttons sharing one row equally.</summary>
		public static int LButtonRow(string[] labels, ReSekaiIcon[] icons = null, float height = 34f, bool[] enabled = null, Look look = Look.Panel)
		{
			Rect row = LRect(height);
			int n = labels.Length;
			float w = (row.width - 6f * (n - 1)) / n;
			int clicked = -1;
			bool was = GUI.enabled;
			for (int i = 0; i < n; i++)
			{
				GUI.enabled = was && (enabled == null || enabled[i]);
				if (Button(new Rect(row.x + i * (w + 6f), row.y, w, height), labels[i], icons != null ? icons[i] : ReSekaiIcon.None, look)) clicked = i;
			}
			GUI.enabled = was;
			return clicked;
		}

		public static int LSegmented(string[] labels, int selected, float height = 34f, int dangerIndex = -1)
		{
			return Segmented(LRect(height), labels, selected, 13, dangerIndex);
		}

		public static float LSlider(string label, string valueText, float value, float min, float max)
		{
			Rect head = LRect(18f);
			Text(head, label, 12, TextDim);
			Text(head, valueText, 13, TextColor, false, TextAnchor.MiddleRight);
			return Slider(LRect(20f), value, min, max);
		}

		public static bool LSwitchRow(string label, bool on, string note = null)
		{
			Rect r = LRect(note != null ? 46f : 36f);
			int id = GUIUtility.GetControlID(Hint(label, 0x51), FocusType.Passive);
			if (Press(id, r)) on = !on;
			if (Event.current.type == EventType.Repaint)
			{
				bool down = GUIUtility.hotControl == id;
				if (down || Hover(r)) Round(r, 8f, new Color(1f, 1f, 1f, down ? 0.04f : 0.06f));
				float textW = r.width - 58f;
				if (note == null)
				{
					Text(new Rect(r.x + 8f, r.y, textW, r.height), label, 14, TextColor, false, TextAnchor.MiddleLeft, true);
				}
				else
				{
					Text(new Rect(r.x + 8f, r.y + 3f, textW, 22f), label, 14, TextColor, false, TextAnchor.MiddleLeft, true);
					Text(new Rect(r.x + 8f, r.y + 23f, textW, 18f), note, 12, TextDim, false, TextAnchor.MiddleLeft, true);
				}
				DrawSwitch(new Rect(r.xMax - 42f, r.center.y - 10f, 34f, 20f), on);
			}
			return on;
		}

		public static string LTextField(string controlName, string value, int maxLength = 260)
		{
			return TextField(LRect(36f), controlName, value, maxLength);
		}

		// ------------------------------------------------------------------ tooltip

		private static void SetTip(string tip)
		{
			if (!Application.isMobilePlatform) frameTip = tip;
		}

		/// <summary>Call last in OnGUI: the hovered control's tip, after a short rest, next to the pointer.</summary>
		public static void DrawTooltip()
		{
			if (Event.current.type != EventType.Repaint) return;
			if (frameTip != shownTip)
			{
				shownTip = frameTip;
				tipSince = Time.unscaledTime;
			}
			frameTip = null;
			if (shownTip == null || Time.unscaledTime - tipSince < 0.45f) return;
			Vector2 m = ScreenToGui(Input.mousePosition);
			float w = Measure(shownTip, 12) + 18f;
			Rect r = new Rect(Mathf.Clamp(m.x + 12f, Full.x + 4f, Full.xMax - w - 4f), m.y + 22f, w, 26f);
			if (r.yMax > Full.yMax - 4f) r.y = m.y - 34f;
			Round(r, 7f, new Color(0.03f, 0.035f, 0.05f, 0.96f));
			Text(r, shownTip, 12, TextColor, false, TextAnchor.MiddleCenter);
		}

		// ------------------------------------------------------------------ row layout

		/// <summary>Lays a toolbar out by hand: items taken from the left or the right end of one line.</summary>
		public struct Row
		{
			public float X;
			public float Right;
			public readonly float Y;
			public readonly float H;
			public readonly float Gap;

			public Row(float x, float right, float y, float h, float gap)
			{
				X = x;
				Right = right;
				Y = y;
				H = h;
				Gap = gap;
			}

			public float Free => Right - X;

			public Rect Left(float width, float height = -1f)
			{
				float h = height > 0f ? height : H;
				Rect r = new Rect(X, Y + (H - h) / 2f, width, h);
				X += width + Gap;
				return r;
			}

			public Rect FromRight(float width, float height = -1f)
			{
				float h = height > 0f ? height : H;
				Right -= width;
				Rect r = new Rect(Right, Y + (H - h) / 2f, width, h);
				Right -= Gap;
				return r;
			}

			public void Space(float width) => X += width;

			public void Separator()
			{
				Fill(new Rect(X + 2f, Y + H * 0.22f, 1f, H * 0.56f), new Color(1f, 1f, 1f, 0.1f));
				X += 5f + Gap;
			}

			public void SeparatorFromRight()
			{
				Right -= 5f;
				Fill(new Rect(Right + 2f, Y + H * 0.22f, 1f, H * 0.56f), new Color(1f, 1f, 1f, 0.1f));
				Right -= Gap;
			}
		}
	}
}
