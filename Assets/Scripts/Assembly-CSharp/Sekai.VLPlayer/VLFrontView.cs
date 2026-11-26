using DG.Tweening;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// Shows the live's RenderTexture letterboxed on screen and keeps the stage fade.
	/// The fade is also read by the recorder, so videos contain it.
	/// </summary>
	public class VLFrontView : BaseFrontView
	{
		private Canvas canvas;
		private RawImage renderDisplay;
		private AspectRatioFitter aspectFitter;
		private Image fadeOverlay;
		private Tweener fadeTween;
		private Color fadeColor = new Color(0f, 0f, 0f, 0f);
		private bool fadeEnabled = true;

		public bool FadeEnabled
		{
			get => fadeEnabled;
			set
			{
				fadeEnabled = value;
				ApplyFade();
			}
		}

		/// <summary>The fade that is visible right now (transparent when disabled).</summary>
		public Color VisibleFade => fadeEnabled ? fadeColor : new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0f);

		public void InitializeDisplay(RenderTexture renderTexture)
		{
			var canvasGo = new GameObject("VLFrontCanvas");
			canvasGo.transform.SetParent(transform, false);
			canvas = canvasGo.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = -100;
			canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;

			var background = CreateFullRect<Image>("VLBackground", canvasGo.transform);
			background.color = Color.black;
			background.raycastTarget = false;

			renderDisplay = CreateFullRect<RawImage>("VLRenderDisplay", canvasGo.transform);
			renderDisplay.raycastTarget = false;
			aspectFitter = renderDisplay.gameObject.AddComponent<AspectRatioFitter>();
			aspectFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;

			fadeOverlay = CreateFullRect<Image>("VLFadeOverlay", renderDisplay.transform);
			fadeOverlay.raycastTarget = false;
			ApplyFade();
			SetRenderTexture(renderTexture);
		}

		private static T CreateFullRect<T>(string name, Transform parent) where T : Component
		{
			var go = new GameObject(name);
			go.transform.SetParent(parent, false);
			var rect = go.AddComponent<RectTransform>();
			rect.anchorMin = Vector2.zero;
			rect.anchorMax = Vector2.one;
			rect.offsetMin = Vector2.zero;
			rect.offsetMax = Vector2.zero;
			return go.AddComponent<T>();
		}

		public void SetRenderTexture(RenderTexture rt)
		{
			if (renderDisplay == null) return;
			renderDisplay.texture = rt;
			renderDisplay.enabled = rt != null;
			if (rt != null && rt.height > 0)
			{
				aspectFitter.aspectRatio = (float)rt.width / rt.height;
			}
		}

		public override void Fade(Color color, float duration, float offset = 0f)
		{
			fadeTween?.Kill();
			fadeTween = null;
			float remaining = Mathf.Max(0f, duration - offset);
			if (remaining <= 0.001f)
			{
				fadeColor = color;
				ApplyFade();
				return;
			}
			Color start = fadeColor;
			// Runs on engine time, so it pauses, slows down and renders with the rest of the live.
			fadeTween = DOVirtual.Float(0f, 1f, remaining, t =>
			{
				fadeColor = Color.Lerp(start, color, t);
				ApplyFade();
			});
		}

		private void ApplyFade()
		{
			if (fadeOverlay == null) return;
			Color visible = VisibleFade;
			fadeOverlay.color = visible;
			fadeOverlay.enabled = visible.a > 0f;
		}

		private void OnDestroy()
		{
			fadeTween?.Kill();
		}
	}
}
