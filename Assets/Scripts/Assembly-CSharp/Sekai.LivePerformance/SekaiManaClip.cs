using System;
using System.Collections.Generic;
using CriWare;
using CriWare.CriMana;
using ReSekai.Decompiler;
using Sekai.Streaming;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class SekaiManaClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		private struct MovieInfoStruct
		{
			public uint width;

			public uint height;

			public uint dispWidth;

			public uint dispHeight;

			public uint framerateN;

			public uint framerateD;

			public uint totalFrames;

			public global::CriWare.CriMana.CodecType _codecType;

			public global::CriWare.CriMana.CodecType _alphaCodecType;
		}

		[global::System.SerializableAttribute]
		public class TargetMeshData
		{
			public enum MeshType
			{
				Base,
				Decoration
			}

			public MeshType meshType;

			public int decorationIndex;

			public string[] meshPaths;
		}

		public enum ShaderBlendMode
		{
			None,
			Add,
			TransparentAdd,
			BlendedAdd,
			AlphaBlend,
			Multiply
		}

		public readonly global::System.Guid guid = global::System.Guid.NewGuid();

		public global::Sekai.Streaming.MovieType m_movieAssetType;

		public string m_movieAssetName;

		public string m_movieAssetNameSecond;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_movieStartTime")]
		public float m_editorMovieStartTime = 0.3f;

		public float m_runtimeMovieStartTime;

		public bool m_loopWithinClip;

		public string[] m_targetMeshNames;

		public TargetMeshData[] m_targetMeshData;

		public bool m_isTransparent;

		public float m_shaderParam;

		public ShaderBlendMode m_shaderBlendMode;

		public global::UnityEngine.Rendering.CullMode m_shaderCullMode = global::UnityEngine.Rendering.CullMode.Back;

		public bool m_enableMovieClipping;

		public bool m_enableMovieGlobalLighting = true;

		public bool m_enableMovieFog = true;

		[global::UnityEngine.SerializeField]
		private double m_movieFrameRate;

		[global::UnityEngine.SerializeField]
		private double m_clipDuration;

		[global::UnityEngine.SerializeField]
		private uint m_totalFrames;

		public SekaiManaBehaviour m_manaBehaviour = new SekaiManaBehaviour();

		private MovieInfoStruct? m_movieInfoStruct;

		private global::System.Collections.Generic.List<global::Sekai.LivePerformance.ManaMeshInfo> m_targetMeshInfos;

		public static float DebugMovieStartTimeOffset { get; set; } = 0f;

		private static readonly int AlphaShaderId = global::UnityEngine.Shader.PropertyToID("_Alpha");

		private static readonly int BrightnessShaderId = global::UnityEngine.Shader.PropertyToID("_Brightness");

		private static readonly int BlendSrcId = global::UnityEngine.Shader.PropertyToID("_BlendSrc");

		private static readonly int BlendDstId = global::UnityEngine.Shader.PropertyToID("_BlendDst");

		private static readonly int CullId = global::UnityEngine.Shader.PropertyToID("_Cull");

		private static readonly int GridTextureId = global::UnityEngine.Shader.PropertyToID("_GridTex");

		private static readonly string MovieClippingKeyword = "CRI_MOVIE_CLIPPING";

		private static readonly string MovieGlobalLightingKeyword = "CRI_MOVIE_GLOBAL_LIGHTING";

		private static readonly string MovieFogKeyword = "CRI_MOVIE_FOG";

		private IManaResolver Resolver { get; set; }

		public double FrameRate => m_movieFrameRate;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Looping;

		public bool IsMovieInfoReady => ((MovieInfoStruct?)m_movieInfoStruct).HasValue;

		public override double duration
		{
			get
			{
				double clipDuration = m_clipDuration;
				return (clipDuration <= 0.0) ? 10.0 : clipDuration;
			}
		}

		private MovieInfoStruct? StructToMovieInfo(global::CriWare.CriMana.MovieInfo movieInfo)
		{
			MovieInfoStruct? result;
			if (movieInfo != null)
			{
				uint width = movieInfo.width;
				uint height = movieInfo.height;
				uint dispWidth = movieInfo.dispWidth;
				uint dispHeight = movieInfo.dispHeight;
				uint framerateN = movieInfo.framerateN;
				uint framerateD = movieInfo.framerateD;
				uint totalFrames = movieInfo.totalFrames;
				global::CriWare.CriMana.CodecType codecType = movieInfo.codecType;
				global::CriWare.CriMana.CodecType alphaCodecType = movieInfo.alphaCodecType;
				result = null;
				result = new MovieInfoStruct
				{
					width = width,
					height = height,
					dispWidth = dispWidth,
					dispHeight = dispHeight,
					framerateN = framerateN,
					framerateD = framerateD,
					totalFrames = totalFrames,
					_codecType = codecType,
					_alphaCodecType = alphaCodecType
				};
			}
			else
			{
				result = null;
			}
			return result;
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.SekaiManaBehaviour>.Create(graph, m_manaBehaviour);
		}

		public void ReplaceMovieInfo(global::CriWare.CriMana.MovieInfo movieInfo)
		{
			MovieInfoStruct? movieInfoStruct = StructToMovieInfo(movieInfo);
			if (movieInfo != null && !movieInfoStruct.Equals(m_movieInfoStruct))
			{
				m_movieInfoStruct = movieInfoStruct;
				MovieInfoStruct value = m_movieInfoStruct.Value;
				MovieInfoStruct value2 = m_movieInfoStruct.Value;
				m_movieFrameRate = (double)value.framerateN / (double)value2.framerateD;
				MovieInfoStruct value3 = m_movieInfoStruct.Value;
				MovieInfoStruct value4 = m_movieInfoStruct.Value;
				m_clipDuration = (double)value3.totalFrames * 1000.0 / (double)value4.framerateN;
				m_totalFrames = movieInfoStruct.Value.totalFrames;
			}
		}

		private int RoundNegativeSeekFrame(double seekFrame)
		{
			int result;
			if (global::System.Math.Floor(seekFrame) == double.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				double num = global::System.Math.Floor(seekFrame);
				result = ((num == num) ? ((!(num < 2147483648.0)) ? int.MaxValue : ((num > -2147483648.0) ? ((int)num) : int.MinValue)) : 0);
			}
			return result;
		}

		public int GetSeekFrame(double seekTimeSec, bool loop)
		{
			float runtimeMovieStartTime = m_runtimeMovieStartTime;
			double movieFrameRate = m_movieFrameRate;
			if (movieFrameRate * seekTimeSec + movieFrameRate * (double)(runtimeMovieStartTime + 0f) < 0.0)
			{
				return RoundNegativeSeekFrame(movieFrameRate * seekTimeSec + movieFrameRate * (double)(runtimeMovieStartTime + 0f));
			}
			uint totalFrames = m_totalFrames;
			double num = ((!loop) ? global::System.Math.Min(movieFrameRate * seekTimeSec + movieFrameRate * (double)(runtimeMovieStartTime + 0f), totalFrames + uint.MaxValue) : ((movieFrameRate * seekTimeSec + movieFrameRate * (double)(runtimeMovieStartTime + 0f) >= (double)totalFrames) ? (movieFrameRate * (double)(runtimeMovieStartTime + 0f) + global::ReSekai.Decompiler.NativeImports.fmod(movieFrameRate * seekTimeSec + movieFrameRate * (double)(runtimeMovieStartTime + 0f), totalFrames)) : (movieFrameRate * seekTimeSec + movieFrameRate * (double)(runtimeMovieStartTime + 0f))));
			int result;
			if (num == double.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				double num2 = num;
				result = ((num2 == num2) ? ((!(num2 < 2147483648.0)) ? int.MaxValue : ((num2 > -2147483648.0) ? ((int)num2) : int.MinValue)) : 0);
			}
			return result;
		}

		public void SetResolver(IManaResolver resolver)
		{
			Resolver = resolver;
			m_targetMeshInfos = Resolver.CreateMeshInfos(m_targetMeshData);
		}

		public void SetupManaMaterial(global::CriWare.CriManaMovieMaterial movieMaterial, bool setTargetMeshMaterial, global::UnityEngine.Texture gridTexture = null, global::UnityEngine.Vector2? gridTiling = null)
		{
			global::UnityEngine.Material material = movieMaterial.material;
			string text = (m_isTransparent ? "Sekai/SekaiRP/Movie/Grid-AndroidSofdecPrimeYuv-CrossFade-Transparent" : "Sekai/SekaiRP/Movie/Grid-AndroidSofdecPrimeYuv-CrossFade");
			if (material.shader.name != text)
			{
				movieMaterial.material.shader = global::UnityEngine.Shader.Find(text);
			}
			global::UnityEngine.Material material2 = movieMaterial.material;
			bool isTransparent = m_isTransparent;
			material2.SetFloat(isTransparent ? AlphaShaderId : BrightnessShaderId, m_shaderParam);
			if (m_isTransparent)
			{
				SetShaderBlendMode(m_shaderBlendMode, movieMaterial.material);
			}
			global::CriWare.CriManaMovieMaterial criManaMovieMaterial = movieMaterial;
			bool enableMovieClipping = m_enableMovieClipping;
			global::UnityEngine.Material material3 = criManaMovieMaterial.material;
			string movieClippingKeyword = MovieClippingKeyword;
			if (enableMovieClipping)
			{
				material3.EnableKeyword(movieClippingKeyword);
			}
			else
			{
				material3.DisableKeyword(movieClippingKeyword);
			}
			global::CriWare.CriManaMovieMaterial criManaMovieMaterial2 = movieMaterial;
			bool enableMovieGlobalLighting = m_enableMovieGlobalLighting;
			global::UnityEngine.Material material4 = criManaMovieMaterial2.material;
			string movieGlobalLightingKeyword = MovieGlobalLightingKeyword;
			if (enableMovieGlobalLighting)
			{
				material4.EnableKeyword(movieGlobalLightingKeyword);
			}
			else
			{
				material4.DisableKeyword(movieGlobalLightingKeyword);
			}
			global::CriWare.CriManaMovieMaterial criManaMovieMaterial3 = movieMaterial;
			bool enableMovieFog = m_enableMovieFog;
			global::UnityEngine.Material material5 = criManaMovieMaterial3.material;
			string movieFogKeyword = MovieFogKeyword;
			if (enableMovieFog)
			{
				material5.EnableKeyword(movieFogKeyword);
			}
			else
			{
				material5.DisableKeyword(movieFogKeyword);
			}
			movieMaterial.material.SetInt(CullId, (int)m_shaderCullMode);
			movieMaterial.material.SetTexture(GridTextureId, gridTexture);
			float y;
			float num;
			if (gridTiling.HasValue)
			{
				float x = gridTiling.GetValueOrDefault().x;
				y = gridTiling.GetValueOrDefault().y;
				num = x;
			}
			else
			{
				num = global::UnityEngine.Vector2.one.x;
				y = global::UnityEngine.Vector2.one.y;
			}
			movieMaterial.material.SetTextureScale(GridTextureId, new global::UnityEngine.Vector2
			{
				x = ((num <= 0f) ? 1f : num),
				y = ((y <= 0f) ? 1f : y)
			});
			movieMaterial.player.SetShaderDispatchCallback((global::CriWare.CriMana.MovieInfo info, bool mode) => movieMaterial.material.shader);
			if (setTargetMeshMaterial)
			{
				Resolver?.SetupMovieMaterial(m_targetMeshInfos, movieMaterial);
			}
		}

		public string GetFilePath()
		{
			if (!string.IsNullOrEmpty(m_movieAssetName))
			{
				IManaResolver manaResolver = Resolver;
				if (manaResolver != null)
				{
					return manaResolver.GetFilePath(m_movieAssetName, m_movieAssetType);
				}
				global::UnityEngine.Debug.LogWarning("[SekaiManaClip] Resolver is null in GetFilePath");
			}
			return string.Empty;
		}

		public string GetFilePathSecond()
		{
			if (!string.IsNullOrEmpty(m_movieAssetNameSecond))
			{
				IManaResolver manaResolver = Resolver;
				if (manaResolver != null)
				{
					return manaResolver.GetFilePath(m_movieAssetNameSecond, m_movieAssetType);
				}
				global::UnityEngine.Debug.LogWarning("[SekaiManaClip] Resolver is null in GetFilePathSecond");
			}
			return string.Empty;
		}

		public void ReleaseMovieMaterial()
		{
			IManaResolver manaResolver = Resolver;
			if (manaResolver != null)
			{
				manaResolver.ReleaseMovieMaterial(m_targetMeshInfos);
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("[SekaiManaClip] Resolver is null in ReleaseMovieMaterial");
			}
		}

		public void AddMeshInfo(string targetMeshName)
		{
			IManaResolver manaResolver = Resolver;
			if (manaResolver != null)
			{
				global::UnityEngine.Transform stageParent = manaResolver.GetStageParent();
				ManaMeshInfo manaMeshInfo = Resolver.CreateMeshInfo(targetMeshName, stageParent);
				if (manaMeshInfo != null)
				{
					m_targetMeshInfos.Add(manaMeshInfo);
				}
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("[SekaiManaClip] Resolver is null in AddMeshInfo");
			}
		}

		private void OnDestroy()
		{
			foreach (ManaMeshInfo targetMeshInfo in m_targetMeshInfos)
			{
				targetMeshInfo.Dispose();
			}
			m_targetMeshInfos = null;
		}

		private void SetShaderBlendMode(ShaderBlendMode blendMode, global::UnityEngine.Material material)
		{
			int value;
			int value2;
			if ((uint)blendMode <= 5u)
			{
				int num = blendMode switch
				{
					ShaderBlendMode.None => 1, 
					ShaderBlendMode.Add => 1, 
					ShaderBlendMode.TransparentAdd => 5, 
					ShaderBlendMode.BlendedAdd => 1, 
					ShaderBlendMode.AlphaBlend => 5, 
					_ => 2, 
				};
				value = blendMode switch
				{
					ShaderBlendMode.None => 0, 
					ShaderBlendMode.Add => 1, 
					ShaderBlendMode.TransparentAdd => 1, 
					ShaderBlendMode.BlendedAdd => 10, 
					ShaderBlendMode.AlphaBlend => 10, 
					_ => 0, 
				};
				value2 = num;
			}
			else
			{
				value2 = 0;
				value = 0;
			}
			material.SetInt(BlendSrcId, value2);
			material.SetInt(BlendDstId, value);
		}
	}
}
