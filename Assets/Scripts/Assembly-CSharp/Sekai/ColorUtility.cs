using System;
using UnityEngine;

namespace Sekai
{
	public static class ColorUtility
	{
		public static readonly Color COLOR_DISABLE_ALPHA_50 = new Color(0f, 0f, 0f, 0.5f);

		public enum RGBA { R, G, B, A }

		public static Color Create(string colorCode)
		{
			if (!string.IsNullOrEmpty(colorCode) && UnityEngine.ColorUtility.TryParseHtmlString(colorCode, out var color))
			{
				return color;
			}
			return Color.white;
		}

		public static Color Create(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);
		public static Color Create(int r, int g, int b, int a = 255) => new Color(r / 255f, g / 255f, b / 255f, a / 255f);

		public static Color GetUnitColor(UnitType unit)
		{
			return unit switch
			{
				UnitType.light_sound => Create("#4455DD"),
				UnitType.idol => Create("#88DD44"),
				UnitType.street => Create("#EE1166"),
				UnitType.theme_park => Create("#FF9900"),
				UnitType.school_refusal => Create("#884499"),
				UnitType.piapro => Create("#33CCBB"),
				_ => Color.white
			};
		}
	}
}
