using System;
using System.Collections;
using CP;
using NaughtyAttributes;
using Sekai.Live.Model;
using Sekai.Rendering.Utility.System;
using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteInEditMode]
	public class LiveMonitor : global::UnityEngine.MonoBehaviour
	{
		public enum ImageType
		{
			MainCamera,
			SubCamera,
			AnimationSheet
		}

		private static class ShaderKeyword
		{
			public static readonly string ManyCharacterKeyword = "_MANY_CHARACTER";
		}

		private static class ShaderPropertyId
		{
			public static readonly int BgTex_ST = global::UnityEngine.Shader.PropertyToID("_BgTex_ST");
		}

		private const string GROUP_NAME_ANIMATION = "■ AnimationSheet設定";

		private const string GROUP_NAME_FADE = "■ フェード設定";

		private const string GROUP_NAME_BG_TEXTURE = "■ 背景テクスチャ(BgTex)";

		private const string GROUP_NAME_CHARACTER_SETTINGS = "■ キャラ用設定 (複数キャラレンダリング時に使用)";

		[global::NaughtyAttributes.ReadOnlyAttribute]
		public float time;

		private global::UnityEngine.Texture _defaultAnimationTexture;

		private ImageType _oldImageType;

		private global::UnityEngine.Texture currentTexture;

		[global::UnityEngine.SerializeField]
		private ImageType imageType;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("■ AnimationSheet設定")]
		[global::NaughtyAttributes.EnableIfAttribute("imageType", ImageType.AnimationSheet)]
		[global::UnityEngine.RangeAttribute(1f, 10f)]
		private int tileX;

		[global::NaughtyAttributes.BoxGroupAttribute("■ AnimationSheet設定")]
		[global::UnityEngine.RangeAttribute(1f, 10f)]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.EnableIfAttribute("imageType", ImageType.AnimationSheet)]
		private int tileY;

		[global::NaughtyAttributes.BoxGroupAttribute("■ 背景テクスチャ(BgTex)")]
		[global::NaughtyAttributes.LabelAttribute("タイリングオフセット 上書き")]
		[global::UnityEngine.SerializeField]
		private bool isOverrideBgTextureTilingOffset;

		[global::NaughtyAttributes.LabelAttribute("Tiling X")]
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("■ 背景テクスチャ(BgTex)")]
		[global::NaughtyAttributes.EnableIfAttribute("isOverrideBgTextureTilingOffset")]
		private float bgTexTilingX = 1f;

		[global::NaughtyAttributes.EnableIfAttribute("isOverrideBgTextureTilingOffset")]
		[global::NaughtyAttributes.LabelAttribute("Tiling Y")]
		[global::NaughtyAttributes.BoxGroupAttribute("■ 背景テクスチャ(BgTex)")]
		[global::UnityEngine.SerializeField]
		private float bgTexTilingY = 1f;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("■ 背景テクスチャ(BgTex)")]
		[global::NaughtyAttributes.LabelAttribute("Offset X")]
		[global::NaughtyAttributes.EnableIfAttribute("isOverrideBgTextureTilingOffset")]
		private float bgTexOffsetX;

		[global::NaughtyAttributes.LabelAttribute("Offset Y")]
		[global::NaughtyAttributes.EnableIfAttribute("isOverrideBgTextureTilingOffset")]
		[global::NaughtyAttributes.BoxGroupAttribute("■ 背景テクスチャ(BgTex)")]
		[global::UnityEngine.SerializeField]
		private float bgTexOffsetY;

		[global::NaughtyAttributes.BoxGroupAttribute("■ AnimationSheet設定")]
		[global::NaughtyAttributes.EnableIfAttribute("imageType", ImageType.AnimationSheet)]
		[global::UnityEngine.RangeAttribute(1f, 60f)]
		[global::UnityEngine.SerializeField]
		private int fps;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float brightness = 1f;

		[global::NaughtyAttributes.BoxGroupAttribute("■ フェード設定")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float fade;

		[global::NaughtyAttributes.BoxGroupAttribute("■ フェード設定")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color fadeColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private bool overrideIntensity;

		[global::UnityEngine.SerializeField]
		private float intensity = 0.1f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color baseColor;

		private int currentTileX;

		private int currentTileY;

		private int currentFps;

		private float _defaultIntensity;

		private global::UnityEngine.Renderer _renderer;

		private global::UnityEngine.Material _material;

		private global::System.Collections.IEnumerator monitorStatusRoutine;

		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.BoxGroupAttribute("■ キャラ用設定 (複数キャラレンダリング時に使用)")]
		private int characterIndex;

		public ImageType Type => imageType;

		private global::UnityEngine.Texture mainCameraRenderTexture => Sekai.Rendering.Utility.System.SingletonMonoBehaviour<LiveMonitorManager>.Instance.mainCameraRenderTexture;

		private global::UnityEngine.Texture subCameraRenderTexture => Sekai.Rendering.Utility.System.SingletonMonoBehaviour<LiveMonitorManager>.Instance.subCameraRenderTexture;

		private void Start()
		{
			SetupRenderer(ref _renderer);
			SetupMaterial(_renderer, ref _material);
			_oldImageType = imageType;
		}

		private void Setup()
		{
			SetupRenderer(ref _renderer);
			SetupMaterial(_renderer, ref _material);
			_oldImageType = imageType;
		}

		private void SetupMaterial(global::UnityEngine.Renderer renderer, ref global::UnityEngine.Material material)
		{
			if (renderer == null)
			{
				global::CP.LogUtility.LogError("renderer is null");
				return;
			}
			if (global::UnityEngine.Application.isPlaying)
			{
				material = renderer.material;
			}
			else
			{
				material = new global::UnityEngine.Material(renderer.sharedMaterial);
				renderer.sharedMaterial = material;
			}
			if (!(material == null))
			{
				if (material.HasProperty(global::Sekai.ShaderPropertyID.MAIN_TEX_ID))
				{
					_defaultAnimationTexture = material.GetTexture(global::Sekai.ShaderPropertyID.MAIN_TEX_ID);
				}
				if (!material.HasProperty(global::Sekai.ShaderPropertyID.INTENSITY_ID))
				{
					UpdateMaterial(_material, forceRefresh: true);
					return;
				}
				_defaultIntensity = material.GetFloat(global::Sekai.ShaderPropertyID.INTENSITY_ID);
			}
			UpdateMaterial(_material, forceRefresh: true);
		}

		private void OnEnable()
		{
			LiveMonitorCache.Add(this);
			Sekai.Rendering.Utility.System.SingletonMonoBehaviour<LiveMonitorManager>.Instance.OnChangedMonitorStatus?.Invoke();
		}

		private void OnDisable()
		{
			LiveMonitorCache.Remove(this);
			Sekai.Rendering.Utility.System.SingletonMonoBehaviour<LiveMonitorManager>.Instance.OnChangedMonitorStatus?.Invoke();
		}

		private void OnDestroy()
		{
			bool isPlaying = global::UnityEngine.Application.isPlaying;
			global::UnityEngine.Material material = _material;
			if (isPlaying)
			{
				UnityEngine.Object.Destroy(material);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(material);
			}
			_material = null;
		}

		public void OnLateUpdate()
		{
			Execute();
		}

		internal void Execute()
		{
			if (_renderer == null)
			{
				return;
			}
			ImageType oldImageType = _oldImageType;
			ImageType imageType = this.imageType;
			bool forceRefresh;
			if (oldImageType == imageType)
			{
				forceRefresh = false;
			}
			else
			{
				global::UnityEngine.Material material = _material;
				_oldImageType = imageType;
				if (material.GetHashCode() != _renderer.sharedMaterial.GetHashCode())
				{
					_material = _renderer.sharedMaterial;
				}
				forceRefresh = true;
			}
			UpdateMaterial(_material, forceRefresh);
		}

		private void SetupRenderer(ref global::UnityEngine.Renderer renderer)
		{
			renderer = GetComponent<global::UnityEngine.Renderer>();
			if (renderer == null)
			{
				global::CP.LogUtility.LogError("Rendererの取得に失敗しました");
			}
		}

		private void UpdateMaterial(global::UnityEngine.Material material, bool forceRefresh)
		{
			if (!(material == null))
			{
				UpdateTexture(material, forceRefresh);
				UpdateTilingOffset(material, currentTexture);
				if (isOverrideBgTextureTilingOffset)
				{
					UpdateBgTilingOffset(material);
				}
				UpdateManyCharacterShaderKeyword();
				material.SetColor(global::Sekai.ShaderPropertyID.BASE_COLOR_ID, baseColor);
				material.SetFloat(global::Sekai.ShaderPropertyID.BRIGHTNESS_ID, brightness);
				material.SetFloat(global::Sekai.ShaderPropertyID.LOCAL_TIME_ID, time);
				bool flag = overrideIntensity;
				float defaultIntensity = _defaultIntensity;
				float num = intensity;
				material.SetFloat(global::Sekai.ShaderPropertyID.INTENSITY_ID, flag ? num : defaultIntensity);
				material.SetFloat(global::Sekai.ShaderPropertyID.FADE_ID, fade);
				material.SetColor(global::Sekai.ShaderPropertyID.FADE_COLOR_ID, fadeColor);
				material.SetInt(global::Sekai.ShaderPropertyID.CHARACTER_ID, characterIndex);
			}
		}

		private void UpdateTexture(global::UnityEngine.Material material, bool forceRefresh)
		{
			if (material == null)
			{
				return;
			}
			ImageType imageType = this.imageType;
			if (imageType != ImageType.AnimationSheet)
			{
				global::UnityEngine.Texture texture;
				switch (imageType)
				{
				default:
					return;
				case ImageType.MainCamera:
					if (!forceRefresh)
					{
						if (currentTexture == null)
						{
							texture = mainCameraRenderTexture;
							break;
						}
						if (!(currentTexture != mainCameraRenderTexture))
						{
							return;
						}
						texture = mainCameraRenderTexture;
					}
					else
					{
						texture = mainCameraRenderTexture;
					}
					break;
				case ImageType.SubCamera:
					if (!forceRefresh)
					{
						if (currentTexture == null)
						{
							texture = subCameraRenderTexture;
							break;
						}
						if (!(currentTexture != subCameraRenderTexture))
						{
							return;
						}
						texture = subCameraRenderTexture;
					}
					else
					{
						texture = subCameraRenderTexture;
					}
					break;
				}
				currentTexture = texture;
				SetTexture(material, currentTexture);
				return;
			}
			if (!forceRefresh && !(currentTexture == null) && !(currentTexture != _defaultAnimationTexture))
			{
				if (currentTileX == tileX)
				{
					if (currentTileY != tileY)
					{
						SetTextureSheetValue(material);
					}
					else if (currentFps != fps)
					{
						SetTextureSheetValue(material);
					}
				}
				else
				{
					SetTextureSheetValue(material);
				}
			}
			else
			{
				if (_defaultAnimationTexture != null)
				{
					currentTexture = _defaultAnimationTexture;
				}
				SetTextureSheet(material, currentTexture);
				SetTextureSheetValue(material);
			}
			int num = tileX;
			int num2 = tileY;
			int num3 = fps;
			currentTileX = num;
			currentTileY = num2;
			currentFps = num3;
		}

		private void UpdateBgTilingOffset(global::UnityEngine.Material material)
		{
			if (!(material == null))
			{
				float x = bgTexTilingX;
				float y = bgTexTilingY;
				float z = bgTexOffsetX;
				float w = bgTexOffsetY;
				material.SetVector(ShaderPropertyId.BgTex_ST, new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z,
					w = w
				});
			}
		}

		private void UpdateTilingOffset(global::UnityEngine.Material material, global::UnityEngine.Texture texture)
		{
			if (!(material == null) && !(texture == null))
			{
				global::Sekai.Live.Model.MusicVideoModel instance = global::Sekai.Live.Model.MusicVideoModel.Instance;
				global::Sekai.Live.Model.MusicVideoCharacterModel characterModel;
				global::Sekai.Live.Model.MusicVideoCameraModel cameraModel;
				if (instance != null)
				{
					characterModel = instance.MainCharacterModel;
					cameraModel = instance.MainCameraModel;
				}
				else
				{
					cameraModel = null;
					characterModel = null;
				}
				material.SetVector(value: GetTextureTilingOffset(cameraModel, characterModel, texture), nameID: global::Sekai.ShaderPropertyID.MAIN_TEX_ST_ID);
			}
		}

		private global::UnityEngine.Vector4 GetTextureTilingOffset(global::Sekai.Live.Model.MusicVideoCameraModel cameraModel, global::Sekai.Live.Model.MusicVideoCharacterModel characterModel, global::UnityEngine.Texture texture)
		{
			float x;
			float y;
			float z;
			float w;
			switch (imageType)
			{
			case ImageType.SubCamera:
			{
				if (cameraModel != null)
				{
					global::Sekai.Live.Model.MusicVideoCameraModel.MusicVideoSubCameraModel subCameraModel = cameraModel.SubCameraModel;
					if (subCameraModel != null)
					{
						bool isRenderManyCharacter = subCameraModel.IsRenderManyCharacter;
						if (characterModel != null && isRenderManyCharacter && characterModel.CharacterCount >= 2)
						{
							int characterCount = global::Sekai.Live.Model.MusicVideoModel.Instance.MainCharacterModel.CharacterCount;
							int num = characterIndex;
							x = 1f / (float)characterCount;
							y = 1f;
							z = (float)num / (float)characterCount;
							w = 0f;
							break;
						}
					}
				}
				if (texture == null)
				{
					x = 1f;
					y = 1f;
					z = 0f;
					w = 0f;
					break;
				}
				int width = texture.width;
				int height = texture.height;
				float num2 = 1.7777778f / ((float)width / (float)height);
				float num3 = 1f;
				float num4 = num2;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				x = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 < num3)) ? num3 : num4))))));
				float num7 = (float)width / (float)height / 1.7777778f;
				float num8 = 1f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				y = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 < num8)) ? num8 : num9))))));
				float num12 = 1.7777778f / ((float)width / (float)height);
				float num13 = 1f;
				float num14 = num12;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				z = (1f - ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num16)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : ((!(num14 < num13)) ? num13 : num14))))))) * 0.5f;
				float num17 = (float)width / (float)height / 1.7777778f;
				float num18 = 1f;
				float num19 = num17;
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				w = (1f - ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num21)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num20)) : ((!(num19 < num18)) ? num18 : num19))))))) * 0.5f;
				break;
			}
			default:
				throw new global::System.ArgumentOutOfRangeException();
			case ImageType.MainCamera:
			case ImageType.AnimationSheet:
				x = 1f;
				y = 1f;
				z = 0f;
				w = 0f;
				break;
			}
			return new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = z,
				w = w
			};
		}

		private void SetTexture(global::UnityEngine.Material material, global::UnityEngine.Texture texture)
		{
			if (!(material == null))
			{
				material.SetTexture(global::Sekai.ShaderPropertyID.MAIN_TEX_ID, texture);
				material.SetVector(global::Sekai.ShaderPropertyID.SHEET_VALUE_ID, new global::UnityEngine.Vector4
				{
					x = 1f,
					y = 1f,
					z = 1f,
					w = 1f
				});
			}
		}

		private void SetTextureSheet(global::UnityEngine.Material material, global::UnityEngine.Texture animationTexture)
		{
			material.SetTexture(global::Sekai.ShaderPropertyID.MAIN_TEX_ID, animationTexture);
		}

		private void SetTextureSheetValue(global::UnityEngine.Material material)
		{
			int num = tileX;
			float x = ((num >= 2) ? (1f / (float)num) : 1f);
			int num2 = tileY;
			float y = ((num2 >= 2) ? (1f / (float)num2) : 1f);
			int num3 = fps;
			material.SetVector(global::Sekai.ShaderPropertyID.SHEET_VALUE_ID, new global::UnityEngine.Vector4
			{
				x = x,
				y = y,
				z = ((num2 * num <= 0) ? 1f : ((float)(num2 * num))),
				w = ((num3 <= 0) ? 1f : ((float)num3))
			});
		}

		private void UpdateManyCharacterShaderKeyword()
		{
			if (global::Sekai.Live.Model.MusicVideoModel.IsExistInstance)
			{
				global::Sekai.Live.Model.MusicVideoModel instance = global::Sekai.Live.Model.MusicVideoModel.Instance;
				if (instance.MainCameraModel != null && instance.MainCameraModel.SubCameraModel != null && !(instance.MainCameraModel.SubCameraModel.subCamera == null))
				{
					UpdateShaderKeyword(_material, ShaderKeyword.ManyCharacterKeyword, global::Sekai.Live.Model.MusicVideoModel.Instance.MainCameraModel.SubCameraModel.subCamera.IsRenderManyCharacter);
				}
			}
		}

		private void UpdateShaderKeyword(global::UnityEngine.Material material, string keyword, bool enable)
		{
			if (enable)
			{
				material.EnableKeyword(keyword);
			}
			else
			{
				material.DisableKeyword(keyword);
			}
		}

		public LiveMonitor()
		{
			baseColor.r = 0f;
			baseColor.g = 0f;
			baseColor.b = 0f;
			baseColor.a = 1f;
		}
	}
}
