using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Sekai;

namespace ReSekai
{
	/// <summary>
	/// Shows the rendered picture letterboxed on screen (shrunk with a box filter when supersampled) and keeps the stage
	/// fade. The fade is also read by the recorder, so videos contain it. SekaiVL's live fades through it
	/// (VirtualLiveController's front view); SekaiMV's fades are part of the MV's post effects, so it stays clear there.
	/// </summary>
	public class ReSekaiFrontView : MonoBehaviour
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

		private bool mirrored;

		/// <summary>Shown left-right swapped (practice mirror). Only the screen: the recorder and screenshots read the render itself.</summary>
		public bool Mirrored
		{
			get => mirrored;
			set
			{
				if (mirrored == value) return;
				mirrored = value;
				if (renderDisplay != null) renderDisplay.uvRect = value ? new Rect(1f, 0f, -1f, 1f) : new Rect(0f, 0f, 1f, 1f);
			}
		}

		public void InitializeDisplay(RenderTexture renderTexture)
		{
			var canvasGo = new GameObject("ReSekaiFrontCanvas");
			canvasGo.transform.SetParent(transform, false);
			canvas = canvasGo.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = -100;
			canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;

			var background = CreateFullRect<Image>("ReSekaiBackground", canvasGo.transform);
			background.color = Color.black;
			background.raycastTarget = false;

			renderDisplay = CreateFullRect<RawImage>("ReSekaiRenderDisplay", canvasGo.transform);
			renderDisplay.raycastTarget = false;
			aspectFitter = renderDisplay.gameObject.AddComponent<AspectRatioFitter>();
			aspectFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;

			captionPlate = CreateCaption("ReSekaiCaptionPlate", false);
			captionLetters = CreateCaption("ReSekaiCaption", true);
			fadeOverlay = CreateFullRect<Image>("ReSekaiFadeOverlay", renderDisplay.transform);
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

		// ------------------------------------------------------------------ subtitles

		private readonly ReSekaiCaption shownCaption = new ReSekaiCaption(), drawnCaption = new ReSekaiCaption();
		private ReSekaiCaptionGraphic captionPlate, captionLetters;
		private string captionWho, captionWords;

		/// <summary>What the player's controls cover, in screen pixels from the right and from below: subtitles stay clear of it.</summary>
		public Vector2 Covered { get; set; }

		/// <summary>What is said now and by whom; null for nothing. In the picture under the stage fade, like all of the show.</summary>
		public void SetCaption(string who, string words)
		{
			captionWho = who;
			captionWords = string.IsNullOrEmpty(words) ? null : words;
		}

		private ReSekaiCaptionGraphic CreateCaption(string name, bool letters)
		{
			var go = new GameObject(name);
			go.transform.SetParent(renderDisplay.transform, false);
			var rect = go.AddComponent<RectTransform>();
			rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0f);
			rect.sizeDelta = Vector2.zero;
			var made = go.AddComponent<ReSekaiCaptionGraphic>();
			made.Caption = shownCaption;
			made.Letters = letters;
			made.raycastTarget = false;
			made.enabled = false;
			return made;
		}

		private const float CaptionSize = 0.042f, CaptionBottom = 0.055f, CaptionWidth = 0.86f;

		private void OnFontMoved(Font font)
		{
			if (font == shownCaption.Font) captionStale = true;
		}

		private bool captionStale;

		private void LateUpdate()
		{
			if (captionLetters == null) return;
			// Not in VR, whose picture is both eyes; HDR output draws its own (DrawCaption).
			bool shown = captionWords != null && overrideTexture == null && renderDisplay.enabled;
			if (captionLetters.enabled != shown) captionLetters.enabled = captionPlate.enabled = shown;
			if (!shown) return;
			Rect picture = renderDisplay.rectTransform.rect;
			PlaceCaption(shownCaption, picture.width, picture.height, new Vector2((Screen.width - picture.width) / 2f, (Screen.height - picture.height) / 2f), true, out Vector2 at, out bool changed);
			if (changed || captionStale)
			{
				if (!changed) shownCaption.Build();
				captionStale = false;
				captionPlate.SetVerticesDirty();
				captionLetters.SetAllDirty();
			}
			captionPlate.rectTransform.anchoredPosition = captionLetters.rectTransform.anchoredPosition = new Vector2(at.x - picture.width / 2f, at.y);
		}

		/// <summary>Where a caption stands in a picture of this size; on the screen beside and above what the controls cover, and never too small to read.</summary>
		private void PlaceCaption(ReSekaiCaption caption, float width, float height, Vector2 margin, bool onScreen, out Vector2 at, out bool changed)
		{
			float size = height * CaptionSize, bottom = height * CaptionBottom, right = width;
			if (onScreen)
			{
				size = Mathf.Max(size, 13f * ReSekaiGui.Scale);
				bottom = Mathf.Max(bottom, Covered.y + 10f * ReSekaiGui.Scale - margin.y);
				right = Mathf.Min(right, Screen.width - Covered.x - margin.x);
				if (right < 240f * ReSekaiGui.Scale) right = width;
			}
			changed = caption.Set(captionWho, captionWords, Mathf.RoundToInt(size), Mathf.Round(right * CaptionWidth));
			at = new Vector2(Mathf.Round(right / 2f), Mathf.Round(bottom));
		}

		/// <summary>
		/// The picture with the subtitles in it, for a recording or a still: a copy to be released with
		/// RenderTexture.ReleaseTemporary, or null while there are none.
		/// </summary>
		public RenderTexture WithCaption(RenderTexture picture)
		{
			if (captionWords == null || picture == null) return null;
			RenderTextureDescriptor format = picture.descriptor;
			format.msaaSamples = 1;
			format.bindMS = false;
			format.depthBufferBits = 0;
			format.useMipMap = false;
			format.autoGenerateMips = false;
			RenderTexture copy = RenderTexture.GetTemporary(format);
			copy.filterMode = picture.filterMode;
			copy.wrapMode = TextureWrapMode.Clamp;
			RenderTexture active = RenderTexture.active;
			try
			{
				Graphics.Blit(picture, copy);
				RenderTexture.active = copy;
				DrawCaption(copy.width, copy.height, new Rect(0f, 0f, copy.width, copy.height), 1f, false);
			}
			finally
			{
				RenderTexture.active = active;
			}
			return copy;
		}

		/// <summary>Into the active target of this size, over the picture that stands in it (pixels from the lower left).</summary>
		internal void DrawCaption(int width, int height, Rect picture, float alpha, bool onScreen)
		{
			if (captionWords == null) return;
			PlaceCaption(drawnCaption, picture.width, picture.height, picture.position, onScreen, out Vector2 at, out _);
			drawnCaption.Draw(width, height, picture.position + at, alpha);
		}

		private RenderTexture source;
		private RenderTexture display;
		private ReSekaiQualityProfile displayQuality;
		private Coroutine resolveLoop;

		/// <summary>What is on screen: the render itself, or its shrunk / tone-mapped copy.</summary>
		public Texture DisplayTexture => display != null ? (Texture)display : source;

		public void SetRenderTexture(RenderTexture rt)
		{
			SetRenderTexture(rt, Vector2Int.zero, null);
		}

		/// <param name="output">Size to show it at; zero or a quality without supersampling shows the render as it is.</param>
		public void SetRenderTexture(RenderTexture rt, Vector2Int output, ReSekaiQualityProfile quality)
		{
			source = rt;
			displayQuality = quality;
			bool resolve = rt != null && quality != null && output.x > 0 && ReSekaiRenderQuality.NeedsResolve(quality) && ReSekaiRenderQuality.ResolveMaterial != null;
			if (resolve)
			{
				if (display == null || display.width != output.x || display.height != output.y)
				{
					ReleaseDisplay();
					display = new RenderTexture(output.x, output.y, 0, RenderTextureFormat.ARGB32) { name = "ReSekaiDisplay" };
					display.Create();
				}
				StartResolve();
			}
			else
			{
				StopResolve();
				ReleaseDisplay();
			}
			ShowPicture();
		}

		private Texture overrideTexture;

		/// <summary>Shown instead of the render while set (VR: both eyes side by side).</summary>
		public Texture OverrideTexture
		{
			get => overrideTexture;
			set
			{
				overrideTexture = value;
				ShowPicture();
			}
		}

		private void ShowPicture()
		{
			if (renderDisplay == null) return;
			Texture shown = overrideTexture != null ? overrideTexture : DisplayTexture;
			renderDisplay.texture = shown;
			renderDisplay.enabled = shown != null;
			if (shown != null && shown.height > 0)
			{
				aspectFitter.aspectRatio = (float)shown.width / shown.height;
			}
		}

		// After the frame like the recorder and screenshots: a blit from inside the pipeline's end-of-render
		// callback draws nothing on OpenGL, which left the screen black. The picture is one frame late.
		private void StartResolve()
		{
			if (resolveLoop == null && isActiveAndEnabled) resolveLoop = StartCoroutine(ResolveLoop());
		}

		private void StopResolve()
		{
			if (resolveLoop != null) StopCoroutine(resolveLoop);
			resolveLoop = null;
		}

		private IEnumerator ResolveLoop()
		{
			var endOfFrame = new WaitForEndOfFrame();
			while (true)
			{
				yield return endOfFrame;
				ResolveDisplay();
			}
		}

		private void OnEnable()
		{
			if (display != null) StartResolve();
			Font.textureRebuilt += OnFontMoved;
		}

		private void OnDisable()
		{
			Font.textureRebuilt -= OnFontMoved;
			// Unity has already stopped the coroutine.
			resolveLoop = null;
		}

		private void ResolveDisplay()
		{
			if (source == null || display == null) return;
			Material material = ReSekaiRenderQuality.ResolveMaterial;
			if (material == null) return;
			// The fade is drawn on top by the overlay, so it is left out here.
			ReSekaiRenderQuality.Configure(material, source, display.width, display.height, Color.clear,
				displayQuality != null && displayQuality.dither ? 1f / 255f : 0f, false);
			// Blit leaves the copy as the active target; put the screen back so later end-of-frame readers
			// (screenshots with the interface) still see the screen.
			RenderTexture previous = RenderTexture.active;
			Graphics.Blit(source, display, material, 0);
			RenderTexture.active = previous;
		}

		private void ReleaseDisplay()
		{
			if (display == null) return;
			display.Release();
			Destroy(display);
			display = null;
		}

		public void Fade(Color color, float duration, float offset = 0f)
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
			StopResolve();
			ReleaseDisplay();
		}
	}
}
