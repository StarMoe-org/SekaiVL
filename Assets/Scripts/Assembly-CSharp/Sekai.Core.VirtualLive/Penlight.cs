using System;
using System.Linq;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class Penlight : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.Renderer[] renderers;

		private global::UnityEngine.Renderer[] lightRenderers;

		private global::UnityEngine.MaterialPropertyBlock block;

		private int colorId;

		public void Setup(global::UnityEngine.GameObject penlightModelPrefab)
		{
			global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(penlightModelPrefab, transform);
			colorId = global::UnityEngine.Shader.PropertyToID("_LightColor");
			renderers = gameObject.GetComponentsInChildren<global::UnityEngine.Renderer>();
			lightRenderers = renderers.Where((global::UnityEngine.Renderer x) => x.sharedMaterial.HasProperty(colorId)).ToArray();
			block = new global::UnityEngine.MaterialPropertyBlock();
			ChangeColor(PenlightColorData.OffMode);
			ChangeAlpha(1f);
		}

		public void ChangeRandomColor()
		{
			ChangeColor(PenlightColorData.GetRandom());
		}

		public void SetDitherTexture(global::UnityEngine.Texture2D ditherTex)
		{
			global::UnityEngine.Renderer[] array = renderers;
			for (long num = 0L; num < array.Length; num++)
			{
				global::UnityEngine.Renderer renderer = array[(nint)num];
				if (renderer is not null)
				{
					renderer.sharedMaterial.SetTexture("_DitherTex", ditherTex);
					array = renderers;
				}
			}
		}

		public void ChangeColor(PenlightColorData colorData)
		{
			gameObject.SetActive(!colorData.IsOff);
			global::UnityEngine.Renderer[] array = lightRenderers;
			long num = 4L;
			PenlightColorData penlightColorData = colorData;
			global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = null;
			while (num + -4L < array.Length)
			{
				array[(nint)(num + -4L)]?.GetPropertyBlock(block);
				global::UnityEngine.MaterialPropertyBlock materialPropertyBlock2 = block;
				if (materialPropertyBlock2 != null)
				{
					int nameID = colorId;
					float a;
					float b;
					float g;
					float r;
					if (!penlightColorData.ExistMasterPenlightColor)
					{
						a = penlightColorData.SubGameCharacterPenlightColor.PenlightColor.a;
						b = penlightColorData.SubGameCharacterPenlightColor.PenlightColor.b;
						g = penlightColorData.SubGameCharacterPenlightColor.PenlightColor.g;
						r = penlightColorData.SubGameCharacterPenlightColor.PenlightColor.r;
					}
					else
					{
						a = penlightColorData.MasterPenlightColor.Color.a;
						b = penlightColorData.MasterPenlightColor.Color.b;
						g = penlightColorData.MasterPenlightColor.Color.g;
						r = penlightColorData.MasterPenlightColor.Color.r;
					}
					((materialPropertyBlock2 != null) ? materialPropertyBlock2 : materialPropertyBlock).SetColor(nameID, new global::UnityEngine.Color
					{
						r = r,
						g = g,
						b = b,
						a = a
					});
				}
				array = lightRenderers;
				global::UnityEngine.Renderer renderer = array[(nint)(num + -4L)];
				if (renderer is not null)
				{
					renderer.SetPropertyBlock(block);
					array = lightRenderers;
				}
				if (array != null)
				{
					long num2 = num + 1L;
					materialPropertyBlock = ((materialPropertyBlock2 != null) ? materialPropertyBlock2 : materialPropertyBlock);
					num = num2;
					continue;
				}
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Renderer[] array2 = renderers;
			if (array2.Length < 1)
			{
				return;
			}
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				array2[(nint)num3].enabled = !penlightColorData.IsOff;
				if (num4 + 1 >= array2.Length)
				{
					break;
				}
				num3 = (uint)(num4 + 1);
				num4++;
			}
		}

		public void ChangeAlpha(float alpha)
		{
			global::UnityEngine.Renderer[] array = renderers;
			long num = 4L;
			while (num + -4L < array.Length)
			{
				array[(nint)(num + -4L)]?.GetPropertyBlock(block);
				block?.SetFloat("_Alpha", alpha);
				array = renderers;
				global::UnityEngine.Renderer renderer = array[(nint)(num + -4L)];
				if (renderer is not null)
				{
					renderer.SetPropertyBlock(block);
					array = renderers;
				}
				num++;
			}
		}
	}
}
