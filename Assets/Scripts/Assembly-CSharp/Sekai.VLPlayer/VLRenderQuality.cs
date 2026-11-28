using System;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// One set of picture options. The player keeps two: one for watching (has to keep up in real time) and one for
	/// rendering videos (may be as slow as it likes). The defaults of a new profile are the game's own settings.
	/// </summary>
	[Serializable]
	public class VLQualityProfile
	{
		/// <summary>Render at this multiple of the output size and shrink with a box filter (1 = off).</summary>
		public float superSample = 1f;
		/// <summary>The game's own SMAA pass.</summary>
		public bool smaa;
		/// <summary>1 = off, 2, 4, 8.</summary>
		public int msaa = 1;
		/// <summary>0 = off (the game), else 2 - 16.</summary>
		public int aniso;
		/// <summary>Distance at which models switch to simpler versions; the game uses 0.3.</summary>
		public float lodBias = GameLodBias;
		/// <summary>Multiplier on the game's bloom.</summary>
		public float bloom = 1f;
		/// <summary>Adds ±1 step of noise when the picture is reduced to 8 bits, so gradients do not band.</summary>
		public bool dither;
		/// <summary>Stage screens: 0 low 512×256, 1 medium 1024×512 (the game), 2 high, 3 highest.</summary>
		public int monitor = 1;

		// Only used when rendering.
		/// <summary>0 H.264, 1 H.265, 2 H.265 on the NVIDIA encoder chip.</summary>
		public int codec;
		public int crf = 18;
		public bool tenBit;
		public bool chroma444;
		/// <summary>Index into <see cref="VLRenderQuality.EncoderPresets"/>.</summary>
		public int encoderPreset;
		public bool png16;

		public const float GameLodBias = 0.3f;

		public VLQualityProfile Clone() => (VLQualityProfile)MemberwiseClone();

		/// <summary>Picture options only (no encoder settings).</summary>
		public void CopyPictureFrom(VLQualityProfile other)
		{
			superSample = other.superSample;
			smaa = other.smaa;
			msaa = other.msaa;
			aniso = other.aniso;
			lodBias = other.lodBias;
			bloom = other.bloom;
			dither = other.dither;
			monitor = other.monitor;
		}

		public string Summary()
		{
			var parts = new System.Collections.Generic.List<string>();
			if (superSample > 1.01f) parts.Add($"超采样 {superSample:0.#}×");
			if (smaa) parts.Add("SMAA");
			if (msaa > 1) parts.Add($"MSAA {msaa}×");
			if (aniso > 0) parts.Add($"各向异性 {aniso}×");
			if (Mathf.Abs(lodBias - GameLodBias) > 0.01f) parts.Add($"模型细节 {lodBias:0.#}");
			if (Mathf.Abs(bloom - 1f) > 0.01f) parts.Add($"泛光 {bloom:0.##}×");
			if (dither) parts.Add("抖动");
			parts.Add("大屏 " + VLRenderQuality.MonitorLabels[Mathf.Clamp(monitor, 0, 3)]);
			return string.Join("，", parts);
		}
	}

	public static class VLRenderQuality
	{
		public static readonly string[] PresetLabels = { "原版", "高", "最佳", "极限" };
		public static readonly string[] MonitorLabels = { "低", "中", "高", "极高" };
		public static readonly Vector2Int[] MonitorSizes =
			{ new Vector2Int(512, 256), new Vector2Int(1024, 512), new Vector2Int(2048, 1024), new Vector2Int(4096, 2048) };
		public static readonly string[] EncoderPresets = { "fast", "medium", "slow", "veryslow" };
		/// <summary>The NVIDIA encoder's presets for the same four steps.</summary>
		public static readonly string[] GpuEncoderPresets = { "p4", "p5", "p6", "p7" };
		public static readonly float[] SuperSampleSteps = { 1f, 1.5f, 2f, 3f, 4f };

		private const string PrefPreview = "VL_QUALITY_PREVIEW";
		private const string PrefRecord = "VL_QUALITY_RECORD";

		private static VLQualityProfile preview;
		private static VLQualityProfile record;

		/// <summary>Options for watching. Change fields, then call <see cref="Save"/> and the player's ApplyQuality.</summary>
		public static VLQualityProfile Preview => preview ?? (preview = Load(PrefPreview, false));

		/// <summary>Options for rendering videos.</summary>
		public static VLQualityProfile Record => record ?? (record = Load(PrefRecord, true));

		public static void Save()
		{
			PlayerPrefs.SetString(PrefPreview, JsonUtility.ToJson(Preview));
			PlayerPrefs.SetString(PrefRecord, JsonUtility.ToJson(Record));
			PlayerPrefs.Save();
		}

		private static VLQualityProfile Load(string key, bool forRecording)
		{
			string json = PlayerPrefs.GetString(key, string.Empty);
			if (json.Length > 0)
			{
				try
				{
					var loaded = JsonUtility.FromJson<VLQualityProfile>(json);
					if (loaded != null) return loaded;
				}
				catch (ArgumentException) { }
			}
			return Preset(forRecording ? 2 : 1, forRecording);
		}

		/// <summary>
		/// 0 original, 1 high, 2 best, 3 extreme. Watching never gets more than 2× supersampling. Extreme encodes on the
		/// graphics card when it can: at these bitrates it looks the same as x265, and x265 takes about 20 s per 8K frame.
		/// </summary>
		public static VLQualityProfile Preset(int index, bool forRecording)
		{
			var q = new VLQualityProfile();
			if (index >= 1)
			{
				q.smaa = true;
				q.aniso = 16;
				q.lodBias = 2f;
				q.dither = true;
				q.monitor = 2;
			}
			if (index >= 2)
			{
				q.superSample = forRecording ? 2f : 1f;
				q.lodBias = 4f;
				q.monitor = forRecording ? 3 : 2;
				q.crf = 14;
				q.encoderPreset = 2;
			}
			if (index >= 3)
			{
				// MSAA on top of 4x supersampling adds nothing visible and quadruples the memory.
				q.superSample = forRecording ? 4f : 2f;
				q.lodBias = 8f;
				q.monitor = 3;
				bool gpu = CanUseGpuEncoder == true;
				q.codec = gpu ? 2 : 1;
				q.tenBit = true;
				q.crf = 12;
				q.encoderPreset = gpu ? 3 : 2;
			}
			return q;
		}

		/// <summary>
		/// The largest supersampling that fits the GPU: within its texture limit, and with the render targets (the
		/// target, the pipeline's colour copy, the game's three scene buffers, SMAA's) in about 60% of its memory.
		/// Past that the driver pages to system memory and a frame takes minutes.
		/// </summary>
		public static float EffectiveScale(VLQualityProfile q, int width, int height)
		{
			float limit = Mathf.Max(4096, SystemInfo.maxTextureSize);
			float scale = Mathf.Clamp(q.superSample, 1f, 4f);
			scale = Mathf.Min(scale, limit / Mathf.Max(1, width), limit / Mathf.Max(1, height));
			double maxPixels = RenderBudgetBytes / BytesPerPixel(EffectiveMsaa(q, width, height));
			scale = Mathf.Min(scale, (float)Math.Sqrt(maxPixels / Math.Max(1.0, (double)width * height)));
			return Mathf.Max(1f, Mathf.Floor(scale * 4f) / 4f);
		}

		/// <summary>
		/// The MSAA level that still fits at the output size itself. 8× at 8K needs about 7 GB of render targets: on an
		/// 8 GB card the rest spills into system memory.
		/// </summary>
		public static int EffectiveMsaa(VLQualityProfile q, int width, int height)
		{
			int msaa = q.msaa >= 8 ? 8 : q.msaa >= 4 ? 4 : q.msaa >= 2 ? 2 : 1;
			double pixels = Math.Max(1.0, (double)width * height);
			while (msaa > 1 && pixels * BytesPerPixel(msaa) > RenderBudgetBytes) msaa /= 2;
			return msaa;
		}

		/// <summary>The profile as it will really run at this size: MSAA and supersampling cut down to what fits.</summary>
		public static VLQualityProfile Fit(VLQualityProfile q, int width, int height)
		{
			VLQualityProfile fitted = q.Clone();
			fitted.msaa = EffectiveMsaa(q, width, height);
			fitted.superSample = EffectiveScale(fitted, width, height);
			return fitted;
		}

		private static double BytesPerPixel(int msaa) => msaa * 24.0 + 12.0;

		private static double RenderBudgetBytes =>
			(SystemInfo.graphicsMemorySize > 0 ? SystemInfo.graphicsMemorySize : 4096) * 1048576.0 * 0.6;

		public static bool NeedsResolve(VLQualityProfile q) => q.superSample > 1.01f;

		/// <summary>The ffmpeg found has libx265.</summary>
		public static bool CanUseH265
		{
			get
			{
#if UNITY_STANDALONE || UNITY_EDITOR
				return VLFfmpegSink.FindExecutable() != null && VLFfmpegSink.HasEncoder("libx265");
#else
				return false;
#endif
			}
		}

		private static volatile int gpuEncoderState; // 0 not asked, 1 checking, 2 yes, 3 no

		/// <summary>
		/// Whether ffmpeg can encode 10-bit H.265 on this machine's NVIDIA card; null while that is being checked.
		/// ffmpeg lists hevc_nvenc whatever the hardware, so the first call starts a one-frame test encode in the
		/// background.
		/// </summary>
		public static bool? CanUseGpuEncoder
		{
			get
			{
#if UNITY_STANDALONE || UNITY_EDITOR
				if (gpuEncoderState == 0)
				{
					gpuEncoderState = 1;
					string exe = VLFfmpegSink.FindExecutable();
					if (exe == null || !VLFfmpegSink.HasEncoder("hevc_nvenc"))
					{
						gpuEncoderState = 3;
					}
					else
					{
						var thread = new System.Threading.Thread(() =>
							gpuEncoderState = VLFfmpegSink.TestEncode(exe, VLFfmpegSink.GpuEncoderTestArgs) ? 2 : 3)
						{ IsBackground = true, Name = "VLGpuEncoderTest" };
						thread.Start();
					}
				}
				return gpuEncoderState == 2 ? true : gpuEncoderState == 3 ? false : (bool?)null;
#else
				return false;
#endif
			}
		}

		// ------------------------------------------------------------------ global state

		private static bool savedGlobals;
		private static AnisotropicFiltering savedAniso;
		private static float savedLodBias;
		private static int savedMsaa;

		/// <summary>Settings that live outside the player (quality settings, pipeline asset, the game's buffers).</summary>
		public static void ApplyGlobal(VLQualityProfile q, VirtualLiveCameraManager cameras, StageManager stage)
		{
			var asset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
			if (!savedGlobals)
			{
				savedGlobals = true;
				savedAniso = QualitySettings.anisotropicFiltering;
				savedLodBias = QualitySettings.lodBias;
				savedMsaa = asset != null ? asset.msaaSampleCount : 1;
			}
			if (q.aniso > 0)
			{
				int level = Mathf.Clamp(q.aniso, 1, 16);
				Texture.SetGlobalAnisotropicFilteringLimits(level, level);
				QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
			}
			else
			{
				QualitySettings.anisotropicFiltering = savedAniso;
			}
			QualitySettings.lodBias = Mathf.Clamp(q.lodBias, 0.1f, 16f);
			int msaa = q.msaa >= 8 ? 8 : q.msaa >= 4 ? 4 : q.msaa >= 2 ? 2 : 1;
			if (asset != null) asset.msaaSampleCount = msaa > 1 ? msaa : savedMsaa;
			if (cameras != null)
			{
				if (cameras.Camera != null) cameras.Camera.allowMSAA = msaa > 1;
				cameras.SetRenderFormat(msaa);
				cameras.PostEffect?.SetQuality(q.smaa, q.bloom);
			}
			int monitor = Mathf.Clamp(q.monitor, 0, MonitorSizes.Length - 1);
			// Resizing the screens rebuilds their render textures, so only when it changes (sliders apply every frame).
			if (stage != null && (stage != monitorStage || monitor != appliedMonitor))
			{
				monitorStage = stage;
				appliedMonitor = monitor;
				stage.SetMonitorResolution(MonitorSizes[monitor].x, MonitorSizes[monitor].y);
			}
		}

		private static StageManager monitorStage;
		private static int appliedMonitor = -1;

		/// <summary>Back to the game's settings, for the rest of the app.</summary>
		public static void RestoreGlobal()
		{
			monitorStage = null;
			appliedMonitor = -1;
			if (!savedGlobals) return;
			savedGlobals = false;
			QualitySettings.anisotropicFiltering = savedAniso;
			QualitySettings.lodBias = savedLodBias;
			if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset asset) asset.msaaSampleCount = savedMsaa;
		}

		// ------------------------------------------------------------------ final pass

		private static Material resolveMaterial;

		/// <summary>The capture shader (Resources/vlplayer/vlcapture); null when this GPU cannot run it.</summary>
		public static Material ResolveMaterial
		{
			get
			{
				if (resolveMaterial == null)
				{
					var shader = Resources.Load<Shader>("vlplayer/vlcapture");
					if (shader == null || !shader.isSupported) return null;
					resolveMaterial = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
				}
				return resolveMaterial;
			}
		}

		/// <summary>Sets up the final pass that turns the render into an output frame of the given size.</summary>
		/// <param name="dither">Noise amplitude in output steps (1/255 for 8 bits), 0 for none.</param>
		public static void Configure(Material material, Texture source, int outWidth, int outHeight, Color fade, float dither, bool topRowFirst)
		{
			float scale = Mathf.Max(source.width / (float)Mathf.Max(1, outWidth), source.height / (float)Mathf.Max(1, outHeight));
			int samples = Mathf.Clamp(Mathf.CeilToInt(scale - 0.01f), 1, 8);
			material.SetColor("_VLFade", fade);
			material.SetVector("_VLSourceSize", new Vector4(source.width, source.height, 1f / source.width, 1f / source.height));
			material.SetVector("_VLOutputSize", new Vector4(outWidth, outHeight, 1f / outWidth, 1f / outHeight));
			material.SetVector("_VLParams", new Vector4(samples, dither, topRowFirst ? 1f : 0f, 0f));
		}
	}
}
