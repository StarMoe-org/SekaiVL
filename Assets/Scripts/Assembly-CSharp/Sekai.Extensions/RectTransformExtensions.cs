using System;
using UnityEngine;

namespace Sekai.Extensions
{
	public static class RectTransformExtensions
	{
		public static void Stretch(this global::UnityEngine.RectTransform rectTransform)
		{
			rectTransform.anchorMin = default;
			rectTransform.anchorMax = new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			};
			rectTransform.offsetMin = default;
			rectTransform.offsetMax = default;
		}

		public static void InitializeAnchor(this global::UnityEngine.RectTransform rectTransform, global::UnityEngine.Vector2 data, bool withPos = false)
		{
			rectTransform.anchorMin = data;
			rectTransform.anchorMax = data;
			rectTransform.pivot = data;
			if (withPos)
			{
				rectTransform.anchoredPosition = global::UnityEngine.Vector2.zero;
			}
		}

		public static void SetAnchor(this global::UnityEngine.RectTransform source, AnchorPresets preset)
		{
			if ((uint)preset > 16u)
			{
				return;
			}
			float x;
			float y;
			float x2;
			float y2;
			switch (preset)
			{
			case AnchorPresets.BottomStretch:
				return;
			case AnchorPresets.StretchAll:
				x = 0f;
				y = 0f;
				x2 = 1f;
				y2 = 1f;
				break;
			case AnchorPresets.HorStretchBottom:
				x = 0f;
				x2 = 1f;
				y = 0f;
				y2 = 0f;
				break;
			case AnchorPresets.HorStretchMiddle:
				x = 0f;
				x2 = 1f;
				y = 0.5f;
				y2 = 0.5f;
				break;
			case AnchorPresets.HorStretchTop:
				x = 0f;
				y = 1f;
				x2 = 1f;
				y2 = 1f;
				break;
			case AnchorPresets.VertStretchCenter:
				x = 0.5f;
				y = 0f;
				x2 = 0.5f;
				y2 = 1f;
				break;
			case AnchorPresets.VertStretchRight:
				x = 1f;
				y = 0f;
				x2 = 1f;
				y2 = 1f;
				break;
			case AnchorPresets.VertStretchLeft:
				x = 0f;
				y = 0f;
				x2 = 0f;
				y2 = 1f;
				break;
			case AnchorPresets.BottomRight:
				x = 1f;
				x2 = 1f;
				y = 0f;
				y2 = 0f;
				break;
			case AnchorPresets.BottomCenter:
				x = 0.5f;
				x2 = 0.5f;
				y = 0f;
				y2 = 0f;
				break;
			case AnchorPresets.BottomLeft:
				if (source is null)
				{
					goto IL_03a7;
				}
				x = 0f;
				y = 0f;
				x2 = 0f;
				y2 = 0f;
				break;
			case AnchorPresets.MiddleRight:
				x = 1f;
				x2 = 1f;
				y = 0.5f;
				y2 = 0.5f;
				break;
			case AnchorPresets.MiddleCenter:
				if (source is null)
				{
					goto IL_03a7;
				}
				x = 0.5f;
				y = 0.5f;
				x2 = 0.5f;
				y2 = 0.5f;
				break;
			case AnchorPresets.MiddleLeft:
				x = 0f;
				x2 = 0f;
				y = 0.5f;
				y2 = 0.5f;
				break;
			case AnchorPresets.TopRight:
				if (source is null)
				{
					goto IL_03a7;
				}
				x = 1f;
				y = 1f;
				x2 = 1f;
				y2 = 1f;
				break;
			case AnchorPresets.TopCenter:
				x = 0.5f;
				y = 1f;
				x2 = 0.5f;
				y2 = 1f;
				break;
			default:
				{
					x = 0f;
					y = 1f;
					x2 = 0f;
					y2 = 1f;
					break;
				}
				IL_03a7:
				throw new global::System.NullReferenceException();
			}
			source.anchorMin = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
			source.anchorMax = new global::UnityEngine.Vector2
			{
				x = x2,
				y = y2
			};
		}

		public static void SetPivot(this global::UnityEngine.RectTransform source, PivotPresets preset)
		{
			if ((uint)preset > 8u)
			{
				return;
			}
			float x;
			float y;
			switch (preset)
			{
			case PivotPresets.BottomRight:
				y = 0f;
				x = 1f;
				break;
			case PivotPresets.BottomCenter:
				y = 0f;
				x = 0.5f;
				source.pivot = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
				return;
			case PivotPresets.BottomLeft:
				if (source is null)
				{
					goto IL_0213;
				}
				x = 0f;
				y = 0f;
				source.pivot = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
				return;
			case PivotPresets.MiddleRight:
				y = 0.5f;
				x = 1f;
				break;
			case PivotPresets.MiddleCenter:
				if (source is null)
				{
					goto IL_0213;
				}
				x = 0.5f;
				y = 0.5f;
				source.pivot = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
				return;
			case PivotPresets.MiddleLeft:
				y = 0.5f;
				x = 0f;
				source.pivot = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
				return;
			case PivotPresets.TopRight:
				if (source is null)
				{
					goto IL_0213;
				}
				x = 1f;
				y = 1f;
				source.pivot = new global::UnityEngine.Vector2
				{
					x = x,
					y = y
				};
				return;
			case PivotPresets.TopCenter:
				y = 1f;
				x = 0.5f;
				break;
			default:
				{
					y = 1f;
					x = 0f;
					break;
				}
				IL_0213:
				throw new global::System.NullReferenceException();
			}
			source.pivot = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
		}
	}
}
