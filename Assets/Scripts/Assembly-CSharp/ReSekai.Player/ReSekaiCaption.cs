using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ReSekai
{
	/// <summary>A player that has the words of what is spoken (SekaiVL's MCs), for the 画面 drawer. Others do not show the switch.</summary>
	public interface IReSekaiSpokenLines
	{
		/// <summary>The languages of this show, as short names; empty when nobody speaks in it.</summary>
		string[] CaptionLanguages { get; }
		int CaptionLanguage { get; set; }
		bool CaptionsShown { get; set; }
	}

	/// <summary>
	/// One line of subtitles as triangles: the words, outlined, and over them who says it on a dark plate. In pixels, the
	/// middle at x = 0 and the bottom at y = 0. The same shape is on the screen (<see cref="ReSekaiFrontView"/>) and drawn
	/// into recordings and stills.
	/// </summary>
	public sealed class ReSekaiCaption
	{
		private static readonly Color32 Ink = new Color32(255, 255, 255, 255), Edge = new Color32(34, 32, 58, 235), Plate = new Color32(72, 70, 104, 240);

		private static Font han, korean;
		private readonly TextGenerator generator = new TextGenerator();

		public string Who { get; private set; }
		public string Words { get; private set; }
		private int size;
		private float room;

		public readonly List<UIVertex> Plates = new List<UIVertex>();
		public readonly List<int> PlateTriangles = new List<int>();
		/// <summary>Quads, four each.</summary>
		public readonly List<UIVertex> Letters = new List<UIVertex>();
		public Font Font { get; private set; }

		/// <summary>One face for both, or the picture would need two textures: the Korean one has no Chinese and the other few syllables.</summary>
		private static Font FaceFor(string text)
		{
			foreach (char c in text)
			{
				if (c < 0xAC00 || c > 0xD7A3) continue;
				korean = korean != null ? korean : Resources.Load<Font>("resekai/ReSekaiKR-Bold");
				if (korean != null) return korean;
				break;
			}
			return han = han != null ? han : Resources.Load<Font>("resekai/ReSekaiCJK-Bold");
		}

		/// <returns>Something changed.</returns>
		public bool Set(string who, string words, int letterSize, float width)
		{
			if (who == Who && words == Words && letterSize == size && Mathf.Approximately(width, room)) return false;
			Who = who;
			Words = words;
			size = letterSize;
			room = width;
			Build();
			return true;
		}

		/// <summary>Again with the letters where the font's texture has them now.</summary>
		public void Build()
		{
			Plates.Clear();
			PlateTriangles.Clear();
			Letters.Clear();
			if (string.IsNullOrEmpty(Words) || size < 1) return;
			Font = FaceFor(Who + Words);
			if (Font == null) return;
			int small = Mathf.Max(1, Mathf.RoundToInt(size * 0.56f));
			// Both texts are asked for before either is laid out: a new letter can move all others in the texture.
			for (int attempt = 0; attempt < 3; attempt++)
			{
				moved = false;
				Font.textureRebuilt += OnMoved;
				try
				{
					Font.RequestCharactersInTexture(Words, size);
					if (!string.IsNullOrEmpty(Who)) Font.RequestCharactersInTexture(Who, small);
					Letters.Clear();
					Plates.Clear();
					PlateTriangles.Clear();
					Lay(small);
				}
				finally
				{
					Font.textureRebuilt -= OnMoved;
				}
				if (!moved) return;
			}
		}

		private bool moved;

		private void OnMoved(Font font)
		{
			if (font == Font) moved = true;
		}

		private void Lay(int small)
		{
			float edge = Mathf.Max(1f, size * 0.075f);
			generator.Invalidate();
			generator.Populate(Words, SettingsFor(size, room));
			// The descent below the last line is empty for most scripts: the block stands on its line box, as the plate does.
			float height = generator.lineCount * size * 1.448f;
			AddLetters(new Vector2(0f, edge), edge);
			if (string.IsNullOrEmpty(Who)) return;

			generator.Invalidate();
			generator.Populate(Who, SettingsFor(small, 4000f));
			float left = float.MaxValue, right = float.MinValue, low = float.MaxValue, high = float.MinValue;
			foreach (UIVertex v in generator.verts)
			{
				left = Mathf.Min(left, v.position.x);
				right = Mathf.Max(right, v.position.x);
				low = Mathf.Min(low, v.position.y);
				high = Mathf.Max(high, v.position.y);
			}
			if (right <= left) return;
			float tall = small * 1.8f, bottom = height + edge * 2f + size * 0.12f;
			// Plates of names with and without hanging letters are alike: by the em box, not by the drawn letters.
			AddPill(new Rect(left - small, bottom, right - left + small * 2f, tall));
			AddLetters(new Vector2(0f, bottom + (tall - small * 1.448f) / 2f - small * 0.056f), 0f);
		}

		private TextGenerationSettings SettingsFor(int letterSize, float width) => new TextGenerationSettings
		{
			font = Font, fontSize = letterSize, fontStyle = FontStyle.Normal, color = Color.white, lineSpacing = 1f, richText = false, scaleFactor = 1f,
			textAnchor = TextAnchor.LowerCenter, alignByGeometry = false, resizeTextForBestFit = false, updateBounds = false,
			verticalOverflow = VerticalWrapMode.Overflow, horizontalOverflow = HorizontalWrapMode.Wrap,
			generationExtents = new Vector2(width, 0f), pivot = new Vector2(0.5f, 0f), generateOutOfBounds = true
		};

		private void AddLetters(Vector2 at, float edge)
		{
			IList<UIVertex> from = generator.verts;
			if (edge > 0f)
			{
				const int around = 12;
				for (int k = 0; k < around; k++)
				{
					float angle = Mathf.PI * 2f * k / around;
					Copy(from, at + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * edge, Edge);
				}
			}
			Copy(from, new Vector2(Mathf.Round(at.x), Mathf.Round(at.y)), Ink);
		}

		private void Copy(IList<UIVertex> from, Vector2 by, Color32 color)
		{
			for (int i = 0; i + 3 < from.Count; i += 4)
			{
				if (from[i].position == from[i + 2].position) continue;   // a space
				for (int k = 0; k < 4; k++)
				{
					UIVertex v = from[i + k];
					v.position = new Vector3(v.position.x + by.x, v.position.y + by.y, 0f);
					v.color = color;
					Letters.Add(v);
				}
			}
		}

		/// <summary>Half circles at the ends; the last pixel fades out, for a smooth rim.</summary>
		private void AddPill(Rect r)
		{
			const int steps = 14;
			float radius = r.height / 2f;
			Color32 clear = Plate;
			clear.a = 0;
			UIVertex V(Vector2 p, Color32 c) => new UIVertex { position = p, color = c, uv0 = new Vector2(0.5f, 0.5f), normal = Vector3.back, tangent = new Vector4(1f, 0f, 0f, -1f) };
			Plates.Add(V(r.center, Plate));
			int count = 0;
			for (int side = 0; side < 2; side++)
			{
				var middle = new Vector2(side == 0 ? r.xMax - radius : r.xMin + radius, r.center.y);
				for (int k = 0; k <= steps; k++, count++)
				{
					float angle = Mathf.PI * ((float)k / steps - 0.5f + side);
					var way = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
					Plates.Add(V(middle + way * (radius - 0.5f), Plate));
					Plates.Add(V(middle + way * (radius + 0.5f), clear));
				}
			}
			for (int i = 0; i < count; i++)
			{
				int a = 1 + i * 2, b = 1 + (i + 1) % count * 2;
				PlateTriangles.AddRange(new[] { 0, a, b, a, a + 1, b + 1, a, b + 1, b });
			}
		}

		// ------------------------------------------------------------------ into a picture

		private static Material plateMaterial, letterMaterial;
		private static Mesh mesh;

		/// <summary>Draws it into the active target, which is of this size, with its bottom middle at a point (pixels from the lower left).</summary>
		public void Draw(int width, int height, Vector2 at, float alpha)
		{
			if (string.IsNullOrEmpty(Words) || alpha <= 0f) return;
			Build();
			if (Letters.Count == 0 || Font == null || Font.material == null) return;
			if (plateMaterial == null)
			{
				Shader plain = Shader.Find("Hidden/Internal-Colored");
				if (plain == null) return;
				plateMaterial = new Material(plain) { hideFlags = HideFlags.HideAndDontSave };
				plateMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
				plateMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
				plateMaterial.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);
				plateMaterial.SetInt("_ZWrite", 0);
				plateMaterial.SetInt("_ZTest", (int)UnityEngine.Rendering.CompareFunction.Always);
			}
			if (letterMaterial == null) letterMaterial = new Material(Font.material) { hideFlags = HideFlags.HideAndDontSave };
			letterMaterial.mainTexture = Font.material.mainTexture;
			letterMaterial.color = Color.white;
			if (mesh == null)
			{
				mesh = new Mesh { name = "ReSekaiCaption", hideFlags = HideFlags.HideAndDontSave };
				mesh.MarkDynamic();
			}
			GL.PushMatrix();
			try
			{
				GL.LoadPixelMatrix(0f, width, 0f, height);
				if (Plates.Count > 0)
				{
					Fill(Plates, PlateTriangles, at, alpha);
					if (plateMaterial.SetPass(0)) Graphics.DrawMeshNow(mesh, Matrix4x4.identity);
				}
				quads.Clear();
				for (int i = 0; i + 3 < Letters.Count; i += 4) quads.AddRange(new[] { i, i + 1, i + 2, i + 2, i + 3, i });
				Fill(Letters, quads, at, alpha);
				if (letterMaterial.SetPass(0)) Graphics.DrawMeshNow(mesh, Matrix4x4.identity);
			}
			finally
			{
				GL.PopMatrix();
			}
		}

		private static readonly List<int> quads = new List<int>();
		private static readonly List<Vector3> places = new List<Vector3>();
		private static readonly List<Vector2> uvs = new List<Vector2>();
		private static readonly List<Color32> colors = new List<Color32>();

		private static void Fill(List<UIVertex> from, List<int> triangles, Vector2 at, float alpha)
		{
			places.Clear();
			uvs.Clear();
			colors.Clear();
			foreach (UIVertex v in from)
			{
				places.Add(new Vector3(v.position.x + at.x, v.position.y + at.y, 0f));
				uvs.Add(v.uv0);
				Color32 c = v.color;
				c.a = (byte)Mathf.RoundToInt(c.a * Mathf.Clamp01(alpha));
				colors.Add(c);
			}
			mesh.Clear();
			mesh.indexFormat = from.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
			mesh.SetVertices(places);
			mesh.SetUVs(0, uvs);
			mesh.SetColors(colors);
			mesh.SetTriangles(triangles, 0);
		}
	}

	/// <summary>Half of a caption on the screen: the plate or the letters, which are of two textures.</summary>
	public sealed class ReSekaiCaptionGraphic : MaskableGraphic
	{
		public ReSekaiCaption Caption;
		public bool Letters;

		public override Texture mainTexture => Letters && Caption?.Font != null && Caption.Font.material != null ? Caption.Font.material.mainTexture : Texture2D.whiteTexture;

		protected override void OnPopulateMesh(VertexHelper to)
		{
			to.Clear();
			if (Caption == null) return;
			if (Letters)
			{
				for (int i = 0; i + 3 < Caption.Letters.Count; i += 4)
				{
					for (int k = 0; k < 4; k++) to.AddVert(Caption.Letters[i + k]);
					to.AddTriangle(i, i + 1, i + 2);
					to.AddTriangle(i + 2, i + 3, i);
				}
				return;
			}
			foreach (UIVertex v in Caption.Plates) to.AddVert(v);
			for (int i = 0; i + 2 < Caption.PlateTriangles.Count; i += 3) to.AddTriangle(Caption.PlateTriangles[i], Caption.PlateTriangles[i + 1], Caption.PlateTriangles[i + 2]);
		}
	}
}
