using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Sekai.Core.Model;
using UnityEngine;
using UnityEngine.Rendering;
using Sekai;

namespace ReSekai
{
	/// <summary>
	/// Renders a range of the live to a video. Two passes: the range is played once in real time to record the mix
	/// and the MC voice levels, then every frame is rendered with a fixed simulation step, however long it takes.
	/// </summary>
	public class ReSekaiOfflineRecorder : MonoBehaviour
	{
		public enum OutputMode { Video, JpgSequence, PngSequence, AudioOnly }

		public enum RecorderStage { Idle, RecordingAudio, RenderingVideo, Finishing }

		/// <summary>Supported output FPS whitelists (single source of truth for schema, validation, and future HFR expansion).</summary>
		public static readonly int[] StandardFps = { 30, 60 };
		public static readonly int[] ExtendedFps = { 12, 15, 30, 60 };
		public static int[] AllowedFps(bool extended) => extended ? ExtendedFps : StandardFps;

		/// <summary>Default tail padding (ms) appended when saving reusable audio caches so same-range 12/15/30/60 fps MP4s hit the cache on first try.</summary>
		public const long DefaultAudioCachePadTailMs = 100L;

		/// <summary>Snapshot of recorder format/size/fps/audio/panorama choices restored after an API preview run.</summary>
		public struct RecorderSettingsSnapshot
		{
			public OutputMode Mode;
			public int Width, Height, Fps;
			public bool IncludeAudio;
			public ReSekaiPanoramaKind Panorama;
			public float Ipd;

			public static RecorderSettingsSnapshot Capture(ReSekaiOfflineRecorder r) => new RecorderSettingsSnapshot
			{
				Mode = r.Mode, Width = r.Width, Height = r.Height, Fps = r.Fps,
				IncludeAudio = r.IncludeAudio, Panorama = r.Panorama, Ipd = r.Ipd
			};

			public void Restore(ReSekaiOfflineRecorder r)
			{
				r.Mode = Mode; r.Width = Width; r.Height = Height; r.Fps = Fps;
				r.IncludeAudio = IncludeAudio; r.Panorama = Panorama; r.Ipd = Ipd;
			}
		}

		/// <summary>Optional Camera API extensions for a single <see cref="StartRender"/> run (never persisted to PlayerPrefs).</summary>
		public sealed class CameraApiRenderOptions
		{
			public bool SaveAudioCache;
			public string ReuseAudioCacheId;
			public ReSekaiAudioCache.AudioCacheMeta PreloadedAudioMeta;
			public string PreloadedAudioWavPath;
			public ReSekaiLipSyncTrack PreloadedLipSync;
			public IReadOnlyList<ReSekaiReplayTimeline.CameraKeyframe> TempKeyframes;
			public long? FrameOriginAbsMs;
			public bool RestoreRecorderSettings;
			public RecorderSettingsSnapshot SavedSettings;
		}

		private const int MaxReadbacksInFlight = 3;
		private const double PrerollSec = 1.0;
		private const double AudioPrerollSec = 2.0;
		private const double AudioStrictToleranceSec = 0.04;
		private const double AudioToleranceSec = 0.12;
		private const double AudioStrictPeriodSec = 4.0;
		private const int RandomSeed = 20200930;

		/// <summary>The data of a finished request is gone one engine frame later, so it is copied the moment it arrives.</summary>
		private sealed class PendingReadback
		{
			private readonly ReSekaiFrameSink sink;
			public readonly int Index;
			public AsyncGPUReadbackRequest Request;

			public byte[] Data { get; private set; }
			public bool Done { get; private set; }

			public PendingReadback(ReSekaiFrameSink sink, int index)
			{
				this.sink = sink;
				Index = index;
			}

			public void Take(AsyncGPUReadbackRequest request)
			{
				if (Done) return;
				Done = true;
				if (request.hasError) return;
				var data = request.GetData<byte>();
				Data = sink.Rent(data.Length);
				data.CopyTo(Data);
			}

			public void Abandon()
			{
				Done = true;
			}
		}

		public int Width = 1920;
		public int Height = 1080;
		public int Fps = 60;
		public OutputMode Mode = OutputMode.Video;
		public bool IncludeAudio = true;
		/// <summary>Panorama layout of the next recording (Width × Height is then the whole panorama frame).</summary>
		public ReSekaiPanoramaKind Panorama = ReSekaiPanoramaKind.None;
		/// <summary>Distance between the eyes for 3D panoramas, in metres.</summary>
		public float Ipd = ReSekaiPanorama.DefaultIpd;
		/// <summary>
		/// Picture and encoder options of the running (or last) render: the rendering profile at start, with MSAA and
		/// supersampling cut down to what fits at the output size.
		/// </summary>
		public ReSekaiQualityProfile Quality { get; private set; }

		/// <summary>Renders per frame along each axis (see ReSekaiRenderQuality.JitterGrid); 1 = one render.</summary>
		public int JitterGrid { get; private set; } = 1;

		public float ChosenSuperSample { get; private set; } = 1f;

		/// <summary>Said in the status while the chosen supersampling is reached in several renders per frame.</summary>
		public string PassNote => panorama != null ? $"每帧渲染 {panorama.RendersPerFrame} 个方向拼成全景"
			: JitterGrid > 1 ? $"每帧分 {JitterGrid * JitterGrid} 次渲染合成 {ChosenSuperSample:0.##}× 超采样" : null;

		/// <summary>Size of the panorama's largest view at the current quality, for the dialog; zero for a normal recording.</summary>
		public Vector2Int PanoramaViewSize(ReSekaiQualityProfile wanted)
		{
			if (Panorama == ReSekaiPanoramaKind.None) return Vector2Int.zero;
			Vector2Int view = ReSekaiPanorama.BaseViewSize(Panorama, Width, Height);
			float scale = ReSekaiRenderQuality.Fit(wanted, view.x, view.y).superSample;
			return new Vector2Int(Mathf.RoundToInt(view.x * scale), Mathf.RoundToInt(view.y * scale));
		}

		private RenderTexture accumTarget;
		private Material accumMaterial;
		private ReSekaiPanorama panorama;

		private IReSekaiPlayer player;
		private Material captureMaterial;
		private RenderTexture captureTarget;
		private Texture2D fallbackReadback;
		private ReSekaiFrameSink sink;
		private ReSekaiRenderGuard renderGuard;
		private ReSekaiAudioCapture audioCapture;
		private ReSekaiLipSyncTrack lipSync;
		private readonly Queue<PendingReadback> readbacks = new Queue<PendingReadback>();
		private readonly Dictionary<MotionController, string> lipSyncKeys = new Dictionary<MotionController, string>();
		private string tempWavPath;
		private string tempRawWavPath;
		private string runOutputRoot;
		private CameraApiRenderOptions activeOptions;
		private bool cancelRequested;
		private bool useKeyframes = true;
		private bool playbackStateSaved;
		private long savedTimeMs;
		private bool savedPaused;
		/// <summary>Both passes play at 1×; the speed chosen before is given back at the end.</summary>
		private float savedSpeed = 1f;
		private bool savedPath;
		private bool savedUseOriginalCamera;
		private bool ownedLipSyncFilter;
		private bool cameraStateSaved;
		private ReSekaiFreeCamera.CameraSnapshot savedCameraState;
		private bool recorderPrefsSaved;
		private RecorderSettingsSnapshot savedSettings;
		private double simulationBaseSec;
		private int simulationStep;
		private double captureEndSec;
		private float stageStartTime;
		/// <summary>(time, frames captured) over the last minute, for the speed shown.</summary>
		private readonly Queue<KeyValuePair<float, int>> rateSamples = new Queue<KeyValuePair<float, int>>();

		/// <summary>How long a cancelled video may take to finish its file before ffmpeg is stopped.</summary>
		private const float CancelGraceSec = 10f;

		/// <summary>The shortest range <see cref="StartRender"/> takes (the drawer's 开始录制 stays off below it and says so).</summary>
		public const long MinRangeMs = 100L;

		/// <summary>Optional fixed-step hook used by <see cref="ReSekaiPoseExporter"/> when the recorder itself is idle.</summary>
		public Action ExternalSimulationStep { get; set; }

		public RecorderStage CurrentStage { get; private set; } = RecorderStage.Idle;
		public bool IsBusy => CurrentStage != RecorderStage.Idle;
		public bool IsRenderingVideo => CurrentStage == RecorderStage.RenderingVideo || ExternalSimulationStep != null;
		public float Progress { get; private set; }
		public string StatusText { get; private set; } = string.Empty;
		public string LastResult { get; private set; } = string.Empty;
		public string LastOutputPath { get; private set; } = string.Empty;
		public bool LastSucceeded { get; private set; }
		/// <summary>
		/// Why the last run went wrong, in the user's words (the HUD says 录制失败 with it); null when it finished or the user
		/// stopped it, which needs no message of its own.
		/// </summary>
		public string LastFailure { get; private set; }
		/// <summary>
		/// How many runs have ended, whatever their result. The HUD says a run's end by this count: a run that fails as it
		/// starts (a folder that cannot be made) is over within the call that started it, and was never seen busy.
		/// </summary>
		public int RunsEnded { get; private set; }
		public string LastAudioCacheId { get; private set; } = string.Empty;
		public bool LastAudioReused { get; private set; }
		public bool LastHasRequestedRange { get; private set; }
		public long LastRequestedStartRelMs { get; private set; }
		public long LastRequestedEndRelMs { get; private set; }
		public bool LastHasEffectiveCacheRange { get; private set; }
		public long LastEffectiveCacheStartRelMs { get; private set; }
		public long LastEffectiveCacheEndRelMs { get; private set; }
		public long LastFirstFrameIndex { get; private set; }
		public int LastFrameCount { get; private set; }
		public long LastFirstLiveUs { get; private set; }
		public long LastLastLiveUs { get; private set; }

		public void Setup(IReSekaiPlayer owner)
		{
			player = owner;
			LoadChoices();
		}

		private const string PrefOutputDir = "OUTPUT_DIR";

		// The recording choices of the 录制 drawer, kept between lives and runs (as OUTPUT_DIR): the drawer saves them when
		// one changes. The remote control's record tool sets the fields for its own run without saving; a later change in
		// the drawer during the same live saves all of them, the remote's values included. IPD has no drawer control (the
		// remote sets it) but is kept with the rest.
		private const string PrefFormat = "RECORD_FORMAT";
		private const string PrefWidth = "RECORD_WIDTH";
		private const string PrefHeight = "RECORD_HEIGHT";
		private const string PrefFps = "RECORD_FPS";
		private const string PrefAudio = "RECORD_AUDIO";
		private const string PrefPanorama = "RECORD_PANORAMA";
		private const string PrefIpd = "RECORD_IPD";
		/// <summary>Heights a flat (16:9) recording can have: the drawer's sizes and the remote's image sequences.</summary>
		private static readonly int[] FlatHeights = { 360, 540, 720, 1080, 1440, 2160, 2880, 4320 };

		/// <summary>Writes the current choices (format, size, frame rate, sound, panorama, eye distance) for the next live.</summary>
		public void SaveChoices()
		{
			PlayerPrefs.SetInt(PrefFormat, (int)Mode);
			PlayerPrefs.SetInt(PrefWidth, Width);
			PlayerPrefs.SetInt(PrefHeight, Height);
			PlayerPrefs.SetInt(PrefFps, Fps);
			PlayerPrefs.SetInt(PrefAudio, IncludeAudio ? 1 : 0);
			PlayerPrefs.SetString(PrefPanorama, ReSekaiPanorama.Key(Panorama));
			PlayerPrefs.SetFloat(PrefIpd, Ipd);
			PlayerPrefs.Save();
		}

		/// <summary>
		/// The choices saved last time; anything missing or no longer valid keeps its default. The size must be one the
		/// panorama kind (or a flat 16:9 recording) has, else that kind's first size (1080p when flat).
		/// </summary>
		private void LoadChoices()
		{
			int format = PlayerPrefs.GetInt(PrefFormat, (int)Mode);
			if (Enum.IsDefined(typeof(OutputMode), format)) Mode = (OutputMode)format;
			int fps = PlayerPrefs.GetInt(PrefFps, Fps);
			if (fps == 30 || fps == 60) Fps = fps;
			IncludeAudio = PlayerPrefs.GetInt(PrefAudio, IncludeAudio ? 1 : 0) != 0;
			int kind = Array.IndexOf(ReSekaiPanorama.Keys, PlayerPrefs.GetString(PrefPanorama, ReSekaiPanorama.Key(Panorama)));
			if (kind >= 0) Panorama = ReSekaiPanorama.Kinds[kind];
			float ipd = PlayerPrefs.GetFloat(PrefIpd, Ipd);
			if (ipd >= 0f && ipd <= 0.3f) Ipd = ipd;
			var size = new Vector2Int(PlayerPrefs.GetInt(PrefWidth, Width), PlayerPrefs.GetInt(PrefHeight, Height));
			bool valid = Panorama != ReSekaiPanoramaKind.None
				? Array.IndexOf(ReSekaiPanorama.Sizes(Panorama), size) >= 0
				: Array.IndexOf(FlatHeights, size.y) >= 0 && size.x == size.y * 16 / 9;
			if (!valid) size = Panorama != ReSekaiPanoramaKind.None ? ReSekaiPanorama.Sizes(Panorama)[0] : new Vector2Int(1920, 1080);
			Width = size.x;
			Height = size.y;
		}

		/// <summary>Where new recordings go: the folder chosen in the settings (desktop only), else the default.</summary>
		public static string OutputRoot
		{
			get
			{
				if (CanChooseOutputRoot)
				{
					string chosen = PlayerPrefs.GetString(PrefOutputDir, string.Empty);
					if (!string.IsNullOrEmpty(chosen)) return chosen;
				}
				return DefaultOutputRoot;
			}
		}

		public static string DefaultOutputRoot
		{
			get { return ReSekai.ReSekaiPaths.Videos; }
		}

		/// <summary>Phones keep the default: the MP4 goes to the gallery and app storage is the only other writable place.</summary>
		public static bool CanChooseOutputRoot
		{
			get
			{
#if UNITY_STANDALONE || UNITY_EDITOR
				return true;
#else
				return false;
#endif
			}
		}

		/// <summary>Use a folder for new recordings; empty goes back to the default. Returns why it was refused, or null.</summary>
		public static string SetOutputRoot(string folder)
		{
			if (!CanChooseOutputRoot) return "此平台不支持更改保存位置";
			folder = (folder ?? string.Empty).Trim().Trim('"').Trim();
			try
			{
				if (folder.Length == 0)
				{
					PlayerPrefs.DeleteKey(PrefOutputDir);
				}
				else
				{
					if (!Path.IsPathRooted(folder)) return Application.platform == RuntimePlatform.OSXPlayer ? "请填写完整路径，例如 /Volumes/Media/Videos" : "请填写完整路径，例如 D:\\Videos";
					string full = Path.GetFullPath(folder);
					Directory.CreateDirectory(full);
					string probe = Path.Combine(full, ".vl_write_test");
					File.WriteAllText(probe, string.Empty);
					File.Delete(probe);
					PlayerPrefs.SetString(PrefOutputDir, full);
				}
				PlayerPrefs.Save();
			}
			catch (Exception ex)
			{
				// The sentence says the details are in the log.
				Debug.LogWarning($"[ReSekaiOfflineRecorder] output folder {folder}: {ex}");
				return "无法使用此文件夹：" + Explain(ex);
			}
			freeBytesValidUntil = 0f;
			return null;
		}

		/// <summary>An exception as the user reads it (ReSekaiErrors), or its own text when that gives nothing.</summary>
		private static string Explain(Exception ex)
		{
			string described = ReSekaiErrors.DescribeLocal(ex);
			return string.IsNullOrEmpty(described) ? ex?.Message ?? string.Empty : described;
		}

		public bool CanEncodeVideo => VideoUnavailableReason == null;

		public string VideoUnavailableReason => VideoUnavailableReasonAt(Width, Height);

		/// <summary>
		/// <see cref="VideoUnavailableReason"/> for a size other than the chosen one (the phones' encoder depends on it): the
		/// remote control checks its own run before it changes anything.
		/// </summary>
		public string VideoUnavailableReasonAt(int width, int height)
		{
#if UNITY_STANDALONE || UNITY_EDITOR
			if (ReSekaiFfmpegSink.FindExecutable() != null) return null;
			return Application.platform == RuntimePlatform.OSXPlayer
				? "未找到 ffmpeg（可用 Homebrew 安装：brew install ffmpeg）"
				: "未找到 ffmpeg（请放到程序所在目录或加入 PATH）";
#elif UNITY_ANDROID
			return ReSekaiAndroidVideoSink.CanEncode(width, height) ? null : "此设备的视频编码器不支持该分辨率";
#else
			return "此平台不支持直接输出视频";
#endif
		}

		/// <summary>Null when the profile's video encoder can run here.</summary>
		public static string EncoderUnavailableReason(ReSekaiQualityProfile q)
		{
#if UNITY_STANDALONE || UNITY_EDITOR
			if (q.hdr >= 3)
			{
				if (ReSekaiRenderQuality.HdrLabels.Length < 4) return "杜比视界视频只能在 macOS 上输出";
				return ReSekaiFfmpegSink.FindHdrEncoder() != null ? null : "此程序未包含杜比视界编码组件（resekai-hdrenc）";
			}
			string argsProblem = ReSekaiEncoderArgs.Problem(q.encoderArgs);
			if (argsProblem != null) return argsProblem;
			if (q.hdr > 0) return ReSekaiRenderQuality.CanUseH265 ? null : "当前 ffmpeg 不含 libx265，无法输出 HDR 视频";
			if (q.codec == 1 && !ReSekaiRenderQuality.CanUseH265) return "当前 ffmpeg 不含 libx265，无法输出 H.265";
			if (q.codec == 2)
			{
				bool? gpu = ReSekaiRenderQuality.CanUseGpuEncoder;
				bool apple = ReSekaiRenderQuality.AppleEncoder;
				if (gpu == null) return apple ? "正在检测硬件编码器…" : "正在检测显卡编码器…";
				if (gpu == false) return apple ? "无法使用硬件编码：需要支持 hevc_videotoolbox 的 ffmpeg" : "无法使用显卡编码：需要 NVIDIA 显卡和支持 hevc_nvenc 的 ffmpeg";
				if (apple && q.chroma444) return "Mac 的硬件编码不支持 4:4:4，请关闭「高级编码选项」中的「4:4:4 色度采样」，或改用 H.265";
			}
#endif
			return null;
		}

		/// <summary>
		/// Null when a panorama MP4 can be written with the profile's dynamic range. Dolby Vision is refused there: its file
		/// comes from Apple's encoder (resekai-hdrenc), which was never tried at panorama sizes (up to 7680×3840 and
		/// 5760×5760), the spherical metadata has never been written into such a file, and no known 360° player shows Dolby
		/// Vision. HDR10 and HLG go through ffmpeg like the SDR panoramas.
		/// </summary>
		public static string PanoramaUnavailableReason(ReSekaiPanoramaKind kind, ReSekaiQualityProfile q)
		{
#if UNITY_STANDALONE || UNITY_EDITOR
			if (kind != ReSekaiPanoramaKind.None && q.hdr >= 3) return "全景视频不支持杜比视界，请改选 HDR10 或 HLG";
#endif
			return null;
		}

		public int CountFrames(long startMs, long endMs) => CountFrames(startMs, endMs, Fps);

		public static int CountFrames(long startMs, long endMs, int fps)
		{
			return Math.Max(1, (int)Math.Ceiling((endMs - startMs) / 1000.0 * fps));
		}

		/// <summary>
		/// Computes exact output frame indices and phase-aligned timestamps for <paramref name="startAbsMs"/>..<paramref name="endAbsMs"/>
		/// relative to optional <paramref name="frameOriginAbsMs"/>. Matches legacy behavior identically when <paramref name="frameOriginAbsMs"/> is null.
		/// </summary>
		private static long FloorDiv(long a, long b)
		{
			long q = a / b;
			long r = a % b;
			if (r != 0L && a < 0L) q--;
			return q;
		}

		private static long CeilDiv(long a, long b)
		{
			long q = a / b;
			long r = a % b;
			if (r != 0L && a > 0L) q++;
			return q;
		}

		public static void ComputeFrameGrid(
			long startAbsMs,
			long endAbsMs,
			long? frameOriginAbsMs,
			int fps,
			out long firstFrameIndex,
			out double firstFrameAbsSec,
			out int totalFrames,
			out double lastFrameAbsSec)
		{
			long safeFps = Math.Max(1, fps);
			double stepSec = 1.0 / safeFps;
			checked
			{
				if (frameOriginAbsMs.HasValue)
				{
					long originMs = frameOriginAbsMs.Value;
					double originSec = originMs / 1000.0;
					firstFrameIndex = CeilDiv((startAbsMs - originMs) * safeFps, 1000L);
					firstFrameAbsSec = originSec + firstFrameIndex * stepSec;
					long endIdx = CeilDiv((endAbsMs - originMs) * safeFps, 1000L);
					totalFrames = (int)Math.Max(1L, endIdx - firstFrameIndex);
					lastFrameAbsSec = originSec + (firstFrameIndex + totalFrames - 1) * stepSec;
				}
				else
				{
					firstFrameIndex = 0L;
					firstFrameAbsSec = startAbsMs / 1000.0;
					totalFrames = (int)Math.Max(1L, CeilDiv(Math.Max(0L, endAbsMs - startAbsMs) * safeFps, 1000L));
					lastFrameAbsSec = firstFrameAbsSec + (totalFrames - 1) * stepSec;
				}
			}
		}

		/// <summary>Rough size of the result, for the confirmation dialog.</summary>
		public long EstimateBytes(long startMs, long endMs) => EstimateBytes(startMs, endMs, Mode, Width, Height, Fps);

		/// <summary>The same for choices not made yet (the remote control checks its own run before it changes anything).</summary>
		public static long EstimateBytes(long startMs, long endMs, OutputMode mode, int width, int height, int fps)
		{
			double pixels = (double)width * height * CountFrames(startMs, endMs, fps);
			ReSekaiQualityProfile q = ReSekaiRenderQuality.Record;
			double bytesPerPixel = mode == OutputMode.Video ? (q.crf <= 14 ? 0.03 : 0.015) : (mode == OutputMode.JpgSequence ? 0.25 : (q.png16 ? 3.2 : 1.6));
			return (long)(pixels * bytesPerPixel);
		}

		private static long freeBytes = -1L;
		private static float freeBytesValidUntil;

		/// <summary>Free space where new recordings go (<see cref="OutputRoot"/>), looked up at most every 2 s; -1 when unknown.</summary>
		public static long FreeBytes()
		{
			if (Time.realtimeSinceStartup < freeBytesValidUntil) return freeBytes;
			freeBytesValidUntil = Time.realtimeSinceStartup + 2f;
			freeBytes = MeasureFreeBytes(null);
			return freeBytes;
		}

		/// <summary>Free space on the disk of <paramref name="directory"/> (which need not exist yet), now; -1 when unknown.</summary>
		public static long FreeBytes(string directory)
		{
			return MeasureFreeBytes(string.IsNullOrEmpty(directory) ? null : directory);
		}

		/// <summary>Null: where new recordings go by default.</summary>
		private static long MeasureFreeBytes(string directory)
		{
			try
			{
#if UNITY_ANDROID && !UNITY_EDITOR
				// App storage, as before, unless a folder of this run's own is there to ask.
				string at = directory != null && Directory.Exists(directory) ? directory : Application.persistentDataPath;
				using (var stat = new AndroidJavaObject("android.os.StatFs", at))
				{
					return stat.Call<long>("getAvailableBytes");
				}
#else
				return DriveOf(Path.GetFullPath(directory ?? OutputRoot)).AvailableFreeSpace;
#endif
			}
			catch (Exception)
			{
				return -1L;
			}
		}

#if !UNITY_ANDROID || UNITY_EDITOR
		/// <summary>
		/// The disk a full path is on. Windows: its drive. Elsewhere every path's root is "/", the system volume, while a
		/// folder on another disk (/Volumes/…) lies under that disk's mount point: the longest mount point the path starts with.
		/// </summary>
		private static DriveInfo DriveOf(string full)
		{
#if !UNITY_STANDALONE_WIN && !UNITY_EDITOR_WIN
			try
			{
				DriveInfo best = null;
				int bestLength = -1;
				foreach (DriveInfo drive in DriveInfo.GetDrives())
				{
					string root = drive.Name;
					if (string.IsNullOrEmpty(root) || root.Length <= bestLength) continue;
					string bare = root.Length > 1 ? root.TrimEnd('/') : root;
					bool under = bare == "/" || string.Equals(full, bare, StringComparison.OrdinalIgnoreCase)
						|| full.StartsWith(bare + "/", StringComparison.OrdinalIgnoreCase);
					if (!under) continue;
					best = drive;
					bestLength = root.Length;
				}
				if (best != null) return best;
			}
			catch (Exception)
			{
				// The mount list cannot be read: the root, as before.
			}
#endif
			return new DriveInfo(Path.GetPathRoot(full));
		}
#endif

		/// <param name="useKeyframes">Fly along the camera keyframes (when there are two or more); otherwise keep the current camera.</param>
		/// <param name="quality">Options for this render; null takes the rendering profile.</param>
		/// <param name="outputDirectory">Folder for this render only; null takes <see cref="OutputRoot"/>.</param>
		/// <param name="forceGrid">For tests: this many renders per axis even when one render fits.</param>
		public void StartRender(long startMs, long endMs, bool useKeyframes = true, ReSekaiQualityProfile quality = null, string outputDirectory = null, int forceGrid = 0, CameraApiRenderOptions options = null)
		{
			if (IsBusy || ExternalSimulationStep != null || ReSekaiCameraContext.IsCameraTaskBusy(player)) return;
			runOutputRoot = string.IsNullOrEmpty(outputDirectory) ? OutputRoot : outputDirectory;
			ReSekaiQualityProfile wanted = quality ?? ReSekaiRenderQuality.Record;
			if (Panorama != ReSekaiPanoramaKind.None)
			{
				// Every view is one render at the supersampling that fits; views are many already, so no jitter.
				Vector2Int view = ReSekaiPanorama.BaseViewSize(Panorama, Width, Height);
				Quality = ReSekaiRenderQuality.Fit(wanted, view.x, view.y);
				ChosenSuperSample = Quality.superSample;
				JitterGrid = 1;
			}
			else
			{
				Quality = ReSekaiRenderQuality.Fit(wanted, Width, Height);
				ChosenSuperSample = Mathf.Clamp(wanted.superSample, 1f, 4f);
				JitterGrid = ReSekaiRenderQuality.JitterGrid(wanted, Width, Height, out float renderScale);
				if (forceGrid > 1)
				{
					JitterGrid = Mathf.Min(forceGrid, 4);
					renderScale = Mathf.Max(1f, ChosenSuperSample / JitterGrid);
				}
				if (JitterGrid > 1) Quality.superSample = renderScale;
			}
			if (endMs - startMs < MinRangeMs)
			{
				LastSucceeded = false;
				LastResult = "录制范围不足 0.1 秒";
				return;
			}
			if (Mode == OutputMode.Video && !CanEncodeVideo)
			{
				LastSucceeded = false;
				LastResult = VideoUnavailableReason;
				return;
			}
			string encoderProblem = Mode == OutputMode.Video ? EncoderUnavailableReason(Quality) ?? PanoramaUnavailableReason(Panorama, Quality) : null;
			if (encoderProblem != null)
			{
				LastSucceeded = false;
				LastResult = encoderProblem;
				return;
			}
			cancelRequested = false;
			activeOptions = options;
			this.useKeyframes = useKeyframes || (options?.TempKeyframes != null);
			LastSucceeded = false;
			LastResult = string.Empty;
			LastOutputPath = string.Empty;
			LastFailure = null;
			LastAudioCacheId = string.Empty;
			LastAudioReused = false;
			LastHasRequestedRange = false;
			LastRequestedStartRelMs = 0L;
			LastRequestedEndRelMs = 0L;
			LastHasEffectiveCacheRange = false;
			LastEffectiveCacheStartRelMs = 0L;
			LastEffectiveCacheEndRelMs = 0L;
			LastFirstFrameIndex = 0L;
			LastFrameCount = 0;
			LastFirstLiveUs = 0L;
			LastLastLiveUs = 0L;
			StartCoroutine(Drive(Run(startMs, endMs)));
		}

		public void Cancel()
		{
			if (!IsBusy) return;
			cancelRequested = true;
			StatusText = "正在停止…";
		}

		/// <summary>Stop right now and give everything back (leaving the live, playback error).</summary>
		public void Abort(string reason)
		{
			if (!IsBusy) return;
			StopAllCoroutines();
			Finish(false, "已中断：" + reason, reason);
		}

		public void OnAppSuspended()
		{
			// Audio keeps real time, so a suspended app would leave a hole in it.
			if (CurrentStage == RecorderStage.RecordingAudio) Abort("应用切到后台");
		}

		private void OnDestroy()
		{
			Abort("已退出");
		}

		/// <summary>Runs the job and guarantees the cleanup, whatever goes wrong inside.</summary>
		private IEnumerator Drive(IEnumerator job)
		{
			try
			{
				while (true)
				{
					object current;
					try
					{
						if (!job.MoveNext()) break;
						current = job.Current;
					}
					catch (Exception ex)
					{
						// The English stays in the log; the result and the HUD's message say it in Chinese.
						Debug.LogException(ex);
						string why = Explain(ex);
						Finish(false, "失败：" + why, why);
						yield break;
					}
					yield return current;
				}
			}
			finally
			{
				(job as IDisposable)?.Dispose();
			}
		}

		/// <summary>
		/// Computes the effective audio capture / cache validation window <c>[audioStartAbsMs, audioEndAbsMs]</c>
		/// using exact integer rational arithmetic on frame indices and milliseconds so there is zero IEEE-754 drift,
		/// covering both the requested time span (plus optional <paramref name="padTailMs"/> when saving a reusable cache)
		/// and the actual frame-grid span, clamped to <c>[clockStartAbsMs, clockEndAbsMs]</c>.
		/// </summary>
		public static void ComputeEffectiveAudioWindowMs(
			long startAbsMs, long endAbsMs, long clockStartAbsMs, long clockEndAbsMs,
			bool isAudioOnly, long? frameOriginAbsMs, long firstFrameIndex, int totalFrames, int fps,
			out long audioStartAbsMs, out long audioEndAbsMs,
			long padTailMs = 0L)
		{
			checked
			{
				long clampedStart = Math.Max(clockStartAbsMs, startAbsMs);
				long clampedEnd = Math.Min(clockEndAbsMs, endAbsMs);
				long paddedEnd = Math.Min(clockEndAbsMs, clampedEnd + Math.Max(0L, padTailMs));
				if (isAudioOnly)
				{
					audioStartAbsMs = clampedStart;
					audioEndAbsMs = paddedEnd;
					return;
				}
				long safeFps = Math.Max(1, fps);
				long originMs = frameOriginAbsMs ?? clampedStart;
				long gridStartMs = originMs + FloorDiv(firstFrameIndex * 1000L, safeFps);
				long gridEndMs = originMs + CeilDiv((firstFrameIndex + totalFrames) * 1000L, safeFps);
				audioStartAbsMs = Math.Max(clockStartAbsMs, Math.Min(clampedStart, gridStartMs));
				audioEndAbsMs = Math.Min(clockEndAbsMs, Math.Max(paddedEnd, gridEndMs));
			}
		}

		/// <summary>
		/// The name of this run's output: the plain one, or with a number when the folder already has it (two cached sound
		/// slices can be done within the same second). The panorama tag stays last, players look for it there.
		/// </summary>
		private static string FreeOutputName(string folder, string stem, string tag)
		{
			for (int i = 1; ; i++)
			{
				string name = (i == 1 ? stem : $"{stem}_{i}") + tag;
				string path = Path.Combine(folder, name);
				if (!Directory.Exists(path) && !File.Exists(path + ".mp4") && !File.Exists(path + ".wav")) return name;
			}
		}

		/// <summary>Builds the output WAV path (for AudioOnly) and separate temporary WAV paths (for muxing / raw capture).</summary>
		public static void BuildAudioPaths(OutputMode mode, string directory, string baseName, string runTag,
			out string wavPath, out string rawWavPath)
		{
			string tag = string.IsNullOrEmpty(runTag) ? Guid.NewGuid().ToString("N").Substring(0, 8) : runTag;
			rawWavPath = Path.Combine(directory, $".tmp_rec_{tag}.raw.wav");
			if (mode == OutputMode.AudioOnly)
			{
				wavPath = Path.Combine(directory, baseName + ".wav");
			}
			else if (mode == OutputMode.Video)
			{
				wavPath = Path.Combine(directory, $".tmp_rec_{tag}.wav");
			}
			else
			{
				wavPath = Path.Combine(directory, "audio.wav");
			}
		}

		private static void DeliverAlignedWav(string rawWavPath, string wavPath, double offsetSec, double durationSec, int sampleRate)
		{
			long offsetSamples = Math.Max(0L, (long)Math.Round(offsetSec * sampleRate));
			long expectedFrames = Math.Max(1L, (long)Math.Round(durationSec * sampleRate));
			long rawFrames = ReSekaiAudioCache.ReadWavFrameCount(rawWavPath, out _, out _);
			if (offsetSamples != 0L || rawFrames != expectedFrames)
			{
				ReSekaiAudioCache.SliceWavPcm(rawWavPath, wavPath, offsetSec, durationSec, out _, out _);
				TryDelete(rawWavPath);
			}
			else
			{
				if (File.Exists(wavPath)) File.Delete(wavPath);
				File.Move(rawWavPath, wavPath);
			}
		}

		private IEnumerator Run(long startMs, long endMs)
		{
			startMs = Math.Max(player.Clock.StartMs, startMs);
			endMs = Math.Min(player.Clock.EndMs, endMs);
			if (activeOptions != null && activeOptions.RestoreRecorderSettings)
			{
				savedSettings = activeOptions.SavedSettings;
				recorderPrefsSaved = true;
			}
			CurrentStage = RecorderStage.RecordingAudio;

			ComputeFrameGrid(startMs, endMs, activeOptions?.FrameOriginAbsMs, Fps,
				out long firstFrameIndex, out double firstFrameAbsSec, out int total, out double lastFrameAbsSec);
			LastFirstFrameIndex = firstFrameIndex;
			LastFrameCount = Mode == OutputMode.AudioOnly ? 0 : total;
			LastFirstLiveUs = (long)Math.Round((firstFrameAbsSec - player.Clock.StartMs / 1000.0) * 1_000_000.0);
			LastLastLiveUs = (long)Math.Round((lastFrameAbsSec - player.Clock.StartMs / 1000.0) * 1_000_000.0);

			long requestedStartRelMs = startMs - player.Clock.StartMs;
			long requestedEndRelMs = endMs - player.Clock.StartMs;
			LastHasRequestedRange = true;
			LastRequestedStartRelMs = requestedStartRelMs;
			LastRequestedEndRelMs = requestedEndRelMs;

			string reuseId = activeOptions?.ReuseAudioCacheId;
			bool savingNewCache = string.IsNullOrEmpty(reuseId)
				&& (activeOptions?.SaveAudioCache == true || Mode == OutputMode.AudioOnly);
			long padTailMs = savingNewCache ? DefaultAudioCachePadTailMs : 0L;

			ComputeEffectiveAudioWindowMs(startMs, endMs, player.Clock.StartMs, player.Clock.EndMs,
				Mode == OutputMode.AudioOnly, activeOptions?.FrameOriginAbsMs, firstFrameIndex, total, Fps,
				out long audioStartAbsMs, out long audioEndAbsMs, padTailMs);

			string runTag = Guid.NewGuid().ToString("N").Substring(0, 8);
			string name = FreeOutputName(runOutputRoot,
				$"{ReSekaiApp.Current.Code}{player.ContentId}_{ReSekaiClock.FormatClock(startMs - player.Clock.StartMs).Replace(':', '-')}_{Width}x{Height}_{Fps}fps_{DateTime.Now:yyyyMMdd_HHmmss}",
				ReSekaiPanorama.FileTag(Panorama));
			string directory = (Mode == OutputMode.Video || Mode == OutputMode.AudioOnly) ? runOutputRoot : Path.Combine(runOutputRoot, name);
			Directory.CreateDirectory(directory);
			BuildAudioPaths(Mode, directory, name, runTag, out string wavPath, out string rawWavPath);
			// Also for an image sequence: stopped during the sound pass, its sound and its empty folder go (see Finish).
			tempWavPath = Mode == OutputMode.AudioOnly ? null : wavPath;

			bool hasAudio = false;
			if (!string.IsNullOrEmpty(reuseId))
			{
				ReSekaiAudioCache.AudioCacheMeta meta = activeOptions?.PreloadedAudioMeta;
				string cachedWav = activeOptions?.PreloadedAudioWavPath;
				ReSekaiLipSyncTrack cachedLip = activeOptions?.PreloadedLipSync;
				if (meta == null || string.IsNullOrEmpty(cachedWav))
				{
					if (!ReSekaiAudioCache.TryLoadCache(reuseId, out meta, out cachedWav, out cachedLip))
						throw new FileNotFoundException($"音频缓存不存在：{reuseId}");
					if (!ReSekaiAudioCache.ValidateForReuse(meta, ReSekaiCameraContext.SourceIdOf(player), ReSekaiAudioCache.CurrentSpatialAudioMode(),
						audioStartAbsMs - player.Clock.StartMs, audioEndAbsMs - player.Clock.StartMs, out string mismatch))
						throw new InvalidOperationException(mismatch);
				}
				double cacheStartAbsSec = (player.Clock.StartMs + meta.start_ms) / 1000.0;
				double sliceOffsetSec = Mode == OutputMode.AudioOnly
					? Math.Max(0.0, startMs / 1000.0 - cacheStartAbsSec)
					: Math.Max(0.0, firstFrameAbsSec - cacheStartAbsSec);
				double sliceDurationSec = Mode == OutputMode.AudioOnly
					? Math.Max(0.1, (endMs - startMs) / 1000.0)
					: (double)total / Fps;
				ReSekaiAudioCache.SliceWavPcm(cachedWav, wavPath, sliceOffsetSec, sliceDurationSec, out _, out _);
				lipSync = cachedLip;
				hasAudio = true;
				LastAudioReused = true;
				LastAudioCacheId = meta.audio_cache_id;
				LastHasEffectiveCacheRange = true;
				LastEffectiveCacheStartRelMs = meta.start_ms;
				LastEffectiveCacheEndRelMs = meta.end_ms;
				if (Mode == OutputMode.AudioOnly)
				{
					// Pure cached WAV slice: never take over live playback state or seek/re-apply quality on finish.
					tempWavPath = null;
					LastOutputPath = wavPath;
					Finish(true, $"音频切片完成（复用 {meta.audio_cache_id}）");
					yield break;
				}
				SavePlaybackState();
			}
			else if (IncludeAudio || Mode == OutputMode.AudioOnly)
			{
				SavePlaybackState();
				int capturedRate = 48000;
				long capturedCorrected = 0L;
				tempRawWavPath = rawWavPath;
				IEnumerator audioPass = RecordAudio(audioStartAbsMs, audioEndAbsMs, rawWavPath, (r, corr) => { capturedRate = r; capturedCorrected = corr; });
				try
				{
					while (audioPass.MoveNext()) yield return audioPass.Current;
				}
				finally
				{
					(audioPass as IDisposable)?.Dispose();
				}
				hasAudio = !cancelRequested;
				if (!hasAudio)
				{
					Finish(false, "已取消");
					yield break;
				}
				if (activeOptions?.SaveAudioCache == true || Mode == OutputMode.AudioOnly)
				{
					var savedMeta = ReSekaiAudioCache.SaveCache(
						ReSekaiCameraContext.SourceIdOf(player), player.ContentId,
						audioStartAbsMs - player.Clock.StartMs, audioEndAbsMs - player.Clock.StartMs,
						rawWavPath, capturedRate, capturedCorrected, ReSekaiAudioCache.CurrentSpatialAudioMode(),
						lipSync, out _, requestedStartRelMs, requestedEndRelMs);
					LastAudioCacheId = savedMeta.audio_cache_id;
					LastHasEffectiveCacheRange = true;
					LastEffectiveCacheStartRelMs = savedMeta.start_ms;
					LastEffectiveCacheEndRelMs = savedMeta.end_ms;
					if (Mode == OutputMode.AudioOnly)
					{
						DeliverAlignedWav(rawWavPath, wavPath, Math.Max(0.0, (startMs - audioStartAbsMs) / 1000.0), Math.Max(0.1, (endMs - startMs) / 1000.0), capturedRate);
						tempRawWavPath = null;
						tempWavPath = null;
						LastOutputPath = wavPath;
						Finish(true, $"音频缓存完成：{savedMeta.audio_cache_id}");
						yield break;
					}
				}
				DeliverAlignedWav(rawWavPath, wavPath, Math.Max(0.0, firstFrameAbsSec - audioStartAbsMs / 1000.0), (double)total / Fps, capturedRate);
				tempRawWavPath = null;
			}

			if (Mode == OutputMode.AudioOnly)
			{
				Finish(false, "未启用音频录制");
				yield break;
			}
			if (!playbackStateSaved) SavePlaybackState();

			if (Panorama != ReSekaiPanoramaKind.None)
			{
				panorama = new ReSekaiPanorama(Panorama, Width, Height, Quality.superSample, Quality.msaa, Ipd);
			}
			if (Mode == OutputMode.Video)
			{
#if UNITY_STANDALONE || UNITY_EDITOR
				sink = new ReSekaiFfmpegSink(ReSekaiFfmpegSink.FindExecutable(), Path.Combine(directory, name + ".mp4"), Width, Height, Fps, ReSekaiVideoOptions.From(Quality), hasAudio ? wavPath : null);
#elif UNITY_ANDROID
				sink = new ReSekaiAndroidVideoSink(name, Width, Height, Fps, hasAudio ? wavPath : null);
#endif
			}
			else
			{
				sink = new ReSekaiImageSequenceSink(directory, Width, Height, Mode == OutputMode.PngSequence, Quality.png16);
				WriteManifest(directory, startMs, endMs, hasAudio, firstFrameIndex, firstFrameAbsSec, total);
			}
			LastOutputPath = sink.OutputPath;

			if (activeOptions?.TempKeyframes != null)
			{
				player.ReplayTimeline.EvaluationOverride = activeOptions.TempKeyframes;
			}

			int captured = 0;
			IEnumerator videoPass = RenderVideo(startMs, firstFrameAbsSec, total, n => captured = n);
			try
			{
				while (videoPass.MoveNext()) yield return videoPass.Current;
			}
			finally
			{
				(videoPass as IDisposable)?.Dispose();
			}

			EndVideoMode();
			CurrentStage = RecorderStage.Finishing;
			StatusText = "正在写入文件…";
			sink.CompleteAdding();
			// A slow encoder still holds dozens of frames (x265 at 8K: minutes). After a cancel, give it a few
			// seconds to close the file with what it has, then stop it.
			float giveUpAt = float.MaxValue;
			while (!sink.IsFinished)
			{
				if (cancelRequested && giveUpAt == float.MaxValue)
				{
					giveUpAt = Time.realtimeSinceStartup + CancelGraceSec;
					StatusText = "正在停止，等待编码器完成收尾…";
				}
				if (Time.realtimeSinceStartup > giveUpAt)
				{
#if UNITY_STANDALONE || UNITY_EDITOR
					(sink as ReSekaiFfmpegSink)?.Kill();
#endif
					Finish(false, $"已停止：编码器 {CancelGraceSec:0} 秒内未能完成收尾，未保留视频");
					yield break;
				}
				yield return null;
			}
			if (sink.Error != null) throw new IOException(sink.Error);
			LastOutputPath = sink.OutputPath;
			string note = string.Empty;
#if UNITY_STANDALONE || UNITY_EDITOR
			if (Mode == OutputMode.Video && Panorama != ReSekaiPanoramaKind.None && captured > 0)
			{
				StatusText = "正在写入全景信息…";
				string path = sink.OutputPath;
				ReSekaiPanoramaKind kind = Panorama;
				var mark = System.Threading.Tasks.Task.Run(() => ReSekaiSphericalMetadata.Inject(path, kind));
				while (!mark.IsCompleted) yield return null;
				if (mark.IsFaulted)
				{
					Exception error = mark.Exception?.GetBaseException();
					Debug.LogWarning($"[ReSekaiOfflineRecorder] spherical metadata: {error}");
					note = $"（未能写入全景信息：{Explain(error)}；文件名中的 {ReSekaiPanorama.FileTag(kind).TrimStart('_')} 标记仍可供 VR 播放器识别）";
				}
			}
#endif
			bool complete = captured >= total;
			Finish(complete, (complete
				? $"完成：{total} 帧"
				: $"已停止，保留了前 {captured}/{total} 帧") + note);
		}

		// ------------------------------------------------------------------ pass 1: sound

		private IEnumerator RecordAudio(long startMs, long endMs, string wavPath, Action<int, long> onStats = null)
		{
			StatusText = "准备录音…";
			Progress = 0f;
			player.SetSpeed(1f);
			player.SetPaused(false);
			audioCapture = new ReSekaiAudioCapture();

			// Wait out any hitch, then see how many samples per second the mixer really delivers.
			float settleEnd = Time.realtimeSinceStartup + 0.5f;
			while (Time.realtimeSinceStartup < settleEnd) yield return null;
			audioCapture.DrainFrames();
			float measureStart = Time.realtimeSinceStartup;
			long measuredFrames = 0L;
			while (Time.realtimeSinceStartup - measureStart < 1f)
			{
				yield return null;
				measuredFrames += audioCapture.DrainFrames();
			}
			float measured = Time.realtimeSinceStartup - measureStart;
			if (measuredFrames < 8000L) throw new InvalidOperationException("未获取到声音数据");
			if (!audioCapture.TryReadDriverRate()) audioCapture.SetMeasuredRate(measuredFrames / measured);
			Debug.Log($"[ReSekaiOfflineRecorder] mixer rate {audioCapture.SampleRate}, measured {measuredFrames / measured:F0}");

			lipSync = new ReSekaiLipSyncTrack();
			lipSyncKeys.Clear();
			MotionController.LipSyncRmsFilter = RecordLipSync;
			ownedLipSyncFilter = true;

			// A run-up lets the song and the clock find each other before the first recorded sample.
			double startSec = startMs / 1000.0;
			double endSec = endMs / 1000.0;
			(player as IReSekaiVoiceSource)?.BeginVoices(audioCapture, startSec);
			long runUpMs = (long)Math.Round(PrerollStart(startMs, AudioPrerollSec) * 1000.0);
			if (!player.SeekInternal(runUpMs, true)) throw new InvalidOperationException("无法跳到起点");
			yield return null;
			while (!cancelRequested && player.Clock.CurrentTimeSec < startSec) yield return null;
			if (!cancelRequested)
			{
				audioCapture.BeginFile(wavPath);
				double strictUntil = startSec + AudioStrictPeriodSec;
				int lastState = player.CurrentChapterIndex;
				stageStartTime = Time.realtimeSinceStartup;
				while (!cancelRequested && player.Clock.CurrentTimeSec < endSec - 0.0005)
				{
					yield return null;
					double now = player.Clock.CurrentTimeSec;
					if (player.CurrentChapterIndex != lastState)
					{
						lastState = player.CurrentChapterIndex;
						strictUntil = now + AudioStrictPeriodSec;
					}
					audioCapture.Pump(now - startSec, now < strictUntil ? AudioStrictToleranceSec : AudioToleranceSec);
					Progress = Mathf.Clamp01((float)((now - startSec) / (endSec - startSec)));
					StatusText = $"第 1 步 录音（实时播放） {ReSekaiClock.FormatClock((long)((now - startSec) * 1000.0))} / {ReSekaiClock.FormatClock(endMs - startMs)}";
				}
				if (!cancelRequested)
				{
					audioCapture.EndFile(endSec - startSec);
					onStats?.Invoke(audioCapture.SampleRate, audioCapture.CorrectedFrames);
					Debug.Log($"[ReSekaiOfflineRecorder] audio done, peak {audioCapture.Peak:F2}, {audioCapture.CorrectedFrames} samples corrected");
				}
			}
			(player as IReSekaiVoiceSource)?.EndVoices();
			audioCapture.Dispose();
			audioCapture = null;
			if (ownedLipSyncFilter && MotionController.LipSyncRmsFilter == RecordLipSync)
			{
				MotionController.LipSyncRmsFilter = null;
			}
			ownedLipSyncFilter = false;
		}

		private float? RecordLipSync(MotionController motion, float? rms)
		{
			if (rms.HasValue) lipSync.Record(ReSekaiCameraContext.ResolveLipSyncKey(player, lipSyncKeys, motion), player.Clock.CurrentTimeSec, rms.Value);
			return rms;
		}

		private float? ReplayLipSync(MotionController motion, float? rms) =>
			lipSync != null ? lipSync.Sample(ReSekaiCameraContext.ResolveLipSyncKey(player, lipSyncKeys, motion), player.Clock.CurrentTimeSec) : null;

		// ------------------------------------------------------------------ pass 2: picture

		/// <summary>Called by the player at the start of every engine frame while rendering.</summary>
		public void PrepareSimulationStep()
		{
			if (ExternalSimulationStep != null)
			{
				ExternalSimulationStep();
				return;
			}
			player.Clock.SetTimeSec(simulationBaseSec + simulationStep * ReSekaiClock.SimulationStepSec);
			simulationStep++;
		}

		private IEnumerator RenderVideo(long startMs, double firstFrameAbsSec, int totalFrames, Action<int> onCaptured)
		{
			StatusText = "准备渲染…";
			Progress = 0f;
			CurrentStage = RecorderStage.RenderingVideo;
			player.SetPaused(false);
			player.SetSpeed(1f);
			player.RefreshAudioMute();
			// Only where the sink takes 16-bit frames (the desktop recorder): the phones' encoder stays SDR.
			ReSekaiRenderQuality.RenderingHdrVideo = Mode == OutputMode.Video && Quality.hdr > 0 && sink != null && sink.Format == ReSekaiFrameFormat.Rgba16;
			player.ApplyQuality(Quality);
			// A panorama renders its own views; the player's picture is only what the window shows meanwhile.
			if (panorama != null) player.SetOutputSize(1280, 720);
			else player.SetOutputSize(Width, Height);
			if (!useKeyframes) player.ReplayTimeline.PathPlaybackEnabled = false;
			else if (player.ReplayTimeline.EvaluationKeyCount >= 2 || (player.ReplayTimeline.HasEvaluationOverride && player.ReplayTimeline.HasEvaluationPath))
			{
				player.UseOriginalCamera = false;
				player.ReplayTimeline.PathPlaybackEnabled = true;
			}
			lipSyncKeys.Clear();
			MotionController.LipSyncRmsFilter = ReplayLipSync;
			ownedLipSyncFilter = true;
			UnityEngine.Random.InitState(RandomSeed);
			PrepareCaptureTarget();
			renderGuard = new ReSekaiRenderGuard(player.MainCamera);

			// Let cloth and fades settle into the first frame, without crossing into the previous chapter.
			int prerollSteps = (int)Math.Round((firstFrameAbsSec - PrerollStart(startMs, PrerollSec)) * ReSekaiClock.SimulationFps);
			if (prerollSteps < 0) prerollSteps = 0;
			simulationBaseSec = firstFrameAbsSec - prerollSteps * ReSekaiClock.SimulationStepSec;
			simulationStep = 0;
			if (!player.SeekInternal((long)Math.Round(simulationBaseSec * 1000.0), false)) throw new InvalidOperationException("无法跳到起点");
			player.Clock.BeginFixedStep();

			int stride = Math.Max(1, ReSekaiClock.SimulationFps / Fps);
			int captured = 0;
			var endOfFrame = new WaitForEndOfFrame();
			stageStartTime = Time.realtimeSinceStartup;
			rateSamples.Clear();
			// The current frame still has the old time step; the first simulated frame is the next one.
			simulationStep = 0;
			yield return endOfFrame;
			simulationStep = 0;
			while (captured < totalFrames && !cancelRequested)
			{
				yield return endOfFrame;
				int rendered = simulationStep - 1 - prerollSteps;
				if (rendered < 0)
				{
					StatusText = "预热…";
					continue;
				}
				if (rendered % stride != 0) continue;
				CaptureFrame(captured);
				captured++;
				onCaptured(captured);
				DrainReadbacks(MaxReadbacksInFlight);
				if (sink.Error != null) throw new IOException(sink.Error);

				float rate = RecentRate(captured);
				Progress = (float)captured / totalFrames;
				StatusText = $"第 2 步 渲染 {captured}/{totalFrames}  {rate:F1} 帧/秒  剩余 {ReSekaiClock.FormatClock((long)((totalFrames - captured) / Mathf.Max(0.01f, rate) * 1000f))}"
					+ (PassNote != null ? $"  （{PassNote}）" : string.Empty);
			}
			DrainReadbacks(0);
		}

		/// <summary>
		/// Frames per second over the last minute. The encoder swallows the first dozens of frames into its buffers
		/// without encoding them, so the average since the start promises far too much.
		/// </summary>
		private float RecentRate(int captured)
		{
			float now = Time.realtimeSinceStartup;
			rateSamples.Enqueue(new KeyValuePair<float, int>(now, captured));
			while (rateSamples.Count > 2 && now - rateSamples.Peek().Key > 60f) rateSamples.Dequeue();
			KeyValuePair<float, int> oldest = rateSamples.Peek();
			float span = now - oldest.Key;
			if (span < 5f) return captured / Mathf.Max(0.01f, now - stageStartTime);
			return (captured - oldest.Value) / span;
		}

		private double PrerollStart(long startMs, double lengthSec) => ReSekaiCameraContext.ComputePrerollStart(player, startMs, lengthSec);

		private void PrepareCaptureTarget()
		{
			var shader = Resources.Load<Shader>("resekai/capture");
			if (shader == null || !shader.isSupported) throw new InvalidOperationException("录制着色器不可用");
			if (sink.Format == ReSekaiFrameFormat.Rgba16 && !SystemInfo.supportsAsyncGPUReadback) throw new InvalidOperationException("这台设备不能读回 16 位画面");
			captureMaterial = new Material(shader);
			captureTarget = sink.Format == ReSekaiFrameFormat.Nv12
				? new RenderTexture(Width / 4, Height * 3 / 2, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear)
				: new RenderTexture(Width, Height, 0, sink.Format == ReSekaiFrameFormat.Rgba16 ? RenderTextureFormat.ARGB64 : RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
			captureTarget.filterMode = FilterMode.Point;
			captureTarget.Create();
		}

		/// <summary>
		/// The frame again, grid × grid times, the camera moved by a fraction of a render pixel each time, each render
		/// shrunk to the output size and added up: the samples of one render at the chosen supersampling, without its
		/// memory. The game's post effects use no earlier frames (its motion blur is a directional blur by strength), and
		/// rendering again does not move the simulation.
		/// </summary>
		internal static RenderTexture RenderJittered(Camera camera, RenderTexture source, int width, int height, int grid,
			ref RenderTexture accumTarget, ref Material accumMaterial)
		{
			if (camera == null) return source;
			if (accumMaterial == null)
			{
				var shader = Resources.Load<Shader>("resekai/accumulate");
				if (shader == null || !shader.isSupported) throw new InvalidOperationException("分次渲染的着色器不可用");
				accumMaterial = new Material(shader);
			}
			if (accumTarget == null)
			{
				accumTarget = new RenderTexture(width, height, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear) { name = "ReSekaiAccumulate" };
				if (!accumTarget.Create()) throw new InvalidOperationException("无法创建分次渲染纹理");
			}
			RenderTexture active = RenderTexture.active;
			try
			{
				RenderTexture.active = accumTarget;
				GL.Clear(false, true, Color.clear);
				RenderTexture.active = active;
				ReSekaiRenderQuality.Configure(accumMaterial, source, width, height, Color.clear, 0f, false);
				accumMaterial.SetFloat("_VLWeight", 1f / (grid * grid));
				for (int i = 0; i < grid * grid; i++)
				{
					camera.ResetProjectionMatrix();
					Matrix4x4 projection = camera.projectionMatrix;
					projection.m02 += ((i % grid + 0.5f) / grid - 0.5f) * 2f / source.width;
					projection.m12 += ((i / grid + 0.5f) / grid - 0.5f) * 2f / source.height;
					camera.projectionMatrix = projection;
					camera.Render();
					Graphics.Blit(source, accumTarget, accumMaterial);
				}
				return accumTarget;
			}
			finally
			{
				RenderTexture.active = active;
				camera.ResetProjectionMatrix();
			}
		}

		private void CaptureFrame(int index)
		{
			RenderTexture source = player.RenderTexture;
			if (source == null) throw new InvalidOperationException("画面纹理丢失");
			renderGuard.EnsureRendered();
			if (panorama != null) source = panorama.Render(player.MainCamera);
			else if (JitterGrid > 1) source = RenderJittered(player.MainCamera, source, Width, Height, JitterGrid, ref accumTarget, ref accumMaterial);
			ReSekaiFrameFormat format = sink.Format;
			float dither = Quality.dither && format != ReSekaiFrameFormat.Rgba16 ? 1f / 255f : 0f;
			RenderTexture captioned = panorama != null ? null : player.FrontView.WithCaption(source);
			if (captioned != null) source = captioned;
			ReSekaiRenderQuality.Configure(captureMaterial, source, Width, Height, player.FrontView.VisibleFade, dither, sink.TopRowFirst);
			// HDR is for videos: an image sequence stays the SDR picture.
			int hdr = Mode == OutputMode.Video && format == ReSekaiFrameFormat.Rgba16 ? Mathf.Clamp(Quality.hdr, 0, 3) : 0;
			if (hdr > 0) captureMaterial.SetVector("_VLHdr", new Vector4(ReSekaiRenderQuality.HdrReferenceWhite, ReSekaiRenderQuality.HdrPeakOf(Quality), hdr == 1 ? 1f : 2f, 0f));
			Graphics.Blit(source, captureTarget, captureMaterial, format == ReSekaiFrameFormat.Nv12 ? 1 : format == ReSekaiFrameFormat.Rgba16 ? (hdr > 0 ? 3 : 2) : 0);
			if (captioned != null) RenderTexture.ReleaseTemporary(captioned);

			if (SystemInfo.supportsAsyncGPUReadback)
			{
				var pending = new PendingReadback(sink, index);
				pending.Request = format == ReSekaiFrameFormat.Rgba16
					? AsyncGPUReadback.Request(captureTarget, 0, pending.Take)
					: AsyncGPUReadback.Request(captureTarget, 0, TextureFormat.RGBA32, pending.Take);
				readbacks.Enqueue(pending);
			}
			else
			{
				SubmitSynchronously(index);
			}
		}

		/// <summary>Frames leave in order; waits only when more than the allowed number are still on the GPU.</summary>
		private void DrainReadbacks(int allowedInFlight)
		{
			while (readbacks.Count > 0)
			{
				PendingReadback next = readbacks.Peek();
				if (!next.Done)
				{
					if (readbacks.Count <= allowedInFlight) return;
					next.Request.WaitForCompletion();
					next.Take(next.Request);
				}
				readbacks.Dequeue();
				if (next.Data == null) throw new IOException($"读取第 {next.Index} 帧失败");
				sink.Submit(next.Data, next.Index);
			}
		}

		private void SubmitSynchronously(int index)
		{
			if (fallbackReadback == null)
			{
				fallbackReadback = new Texture2D(captureTarget.width, captureTarget.height, TextureFormat.RGBA32, false, true);
			}
			RenderTexture previous = RenderTexture.active;
			RenderTexture.active = captureTarget;
			fallbackReadback.ReadPixels(new Rect(0, 0, captureTarget.width, captureTarget.height), 0, 0, false);
			RenderTexture.active = previous;
			var data = fallbackReadback.GetRawTextureData<byte>();
			byte[] buffer = sink.Rent(data.Length);
			data.CopyTo(buffer);
			sink.Submit(buffer, index);
		}

		// ------------------------------------------------------------------ state

		private void SavePlaybackState()
		{
			savedTimeMs = player.Clock.CurrentTimeMs;
			savedPath = player.ReplayTimeline.PathPlaybackEnabled;
			savedUseOriginalCamera = player.UseOriginalCamera;
			savedPaused = player.Clock.IsPaused;
			savedSpeed = player.Clock.PlaybackSpeed;
			playbackStateSaved = true;
			if ((activeOptions?.TempKeyframes != null || activeOptions?.RestoreRecorderSettings == true) && player.FreeCamera != null)
			{
				savedCameraState = player.FreeCamera.CaptureState();
				cameraStateSaved = true;
			}
		}

		private void EndVideoMode()
		{
			if (ownedLipSyncFilter && (MotionController.LipSyncRmsFilter == RecordLipSync || MotionController.LipSyncRmsFilter == ReplayLipSync))
			{
				MotionController.LipSyncRmsFilter = null;
			}
			ownedLipSyncFilter = false;
			if (player?.Clock != null && player.Clock.IsFixedStep) player.Clock.EndFixedStep();
		}

		/// <param name="failure">Why it went wrong, for <see cref="LastFailure"/>; null when it finished or the user stopped it.</param>
		private void Finish(bool succeeded, string message, string failure = null)
		{
			bool restoreExactPlayback = activeOptions?.RestoreRecorderSettings == true;
			LastSucceeded = succeeded;
			LastResult = message;
			LastFailure = succeeded ? null : failure;
			RunsEnded++;
			StatusText = string.Empty;
			try
			{
				try { EndVideoMode(); } catch (Exception ex) { Debug.LogException(ex); }
				if (readbacks.Count > 0)
				{
					foreach (PendingReadback pending in readbacks) pending.Abandon();
					readbacks.Clear();
					try { AsyncGPUReadback.WaitAllRequests(); } catch (Exception ex) { Debug.LogException(ex); }
				}
				renderGuard?.Dispose(); renderGuard = null;
				if (audioCapture != null)
				{
					try { audioCapture.Dispose(); } catch (Exception ex) { Debug.LogException(ex); }
					audioCapture = null;
					(player as IReSekaiVoiceSource)?.EndVoices();
				}
				if (sink != null)
				{
					bool broken = !sink.IsFinished || sink.Error != null;
					string outPath = sink.OutputPath;
					try { sink.Dispose(); } catch (Exception ex) { Debug.LogException(ex); }
					if (broken && Mode == OutputMode.Video) TryDelete(outPath);
					sink = null;
				}
				TryDelete(tempRawWavPath);
				tempRawWavPath = null;
				if (Mode == OutputMode.Video || Mode == OutputMode.AudioOnly || CurrentStage == RecorderStage.RecordingAudio) TryDelete(tempWavPath);
				if (Mode != OutputMode.Video && Mode != OutputMode.AudioOnly && tempWavPath != null) TryDeleteEmptyDirectory(Path.GetDirectoryName(tempWavPath));
				tempWavPath = null;
				activeOptions = null;
				if (player?.ReplayTimeline != null) player.ReplayTimeline.EvaluationOverride = null;
				if (captureTarget != null) { captureTarget.Release(); Destroy(captureTarget); captureTarget = null; }
				if (accumTarget != null) { accumTarget.Release(); Destroy(accumTarget); accumTarget = null; }
				if (accumMaterial != null) { Destroy(accumMaterial); accumMaterial = null; }
				panorama?.Dispose(); panorama = null;
				if (captureMaterial != null) { Destroy(captureMaterial); captureMaterial = null; }
				if (fallbackReadback != null) { Destroy(fallbackReadback); fallbackReadback = null; }
				lipSync = null;
				lipSyncKeys.Clear();

				if (recorderPrefsSaved)
				{
					recorderPrefsSaved = false;
					savedSettings.Restore(this);
				}
				if (CurrentStage == RecorderStage.RenderingVideo) CurrentStage = RecorderStage.Finishing;
				if (playbackStateSaved)
				{
					playbackStateSaved = false;
					if (player != null && player.Phase == ReSekaiPlayerPhase.Ready)
					{
						player.UseOriginalCamera = savedUseOriginalCamera;
						player.ReplayTimeline.PathPlaybackEnabled = savedPath;
						player.RefreshAudioMute();
						bool targetPaused = restoreExactPlayback ? savedPaused : true;
						player.SetPaused(targetPaused);
						player.SetSpeed(savedSpeed);
						player.SeekInternal(savedTimeMs, !targetPaused);
						if (cameraStateSaved && player.FreeCamera != null) player.FreeCamera.RestoreState(savedCameraState);
						ReSekaiRenderQuality.RenderingHdrVideo = false;
						player.ApplyQuality(ReSekaiRenderQuality.Preview);
					}
				}
				cameraStateSaved = false;
				ReSekaiRenderQuality.RenderingHdrVideo = false;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			finally
			{
				CurrentStage = RecorderStage.Idle;
			}
		}

		private static void TryDeleteEmptyDirectory(string path)
		{
			try
			{
				if (Directory.Exists(path) && Directory.GetFileSystemEntries(path).Length == 0) Directory.Delete(path);
			}
			catch (IOException ex)
			{
				Debug.LogWarning($"[ReSekaiOfflineRecorder] {ex.Message}");
			}
		}

		/// <summary>The encoder or a virus scanner may hold a file for a moment after it is done with it.</summary>
		private static void TryDelete(string path)
		{
			if (string.IsNullOrEmpty(path) || TryDeleteNow(path)) return;
			UniTask.RunOnThreadPool(() =>
			{
				for (int i = 0; i < 20; i++)
				{
					System.Threading.Thread.Sleep(500);
					if (TryDeleteNow(path)) return;
				}
				Debug.LogWarning($"[ReSekaiOfflineRecorder] left behind: {path}");
			}).Forget();
		}

		private static bool TryDeleteNow(string path)
		{
			try
			{
				if (File.Exists(path)) File.Delete(path);
				return true;
			}
			catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
			{
				return false;
			}
		}

		private void WriteManifest(string directory, long startMs, long endMs, bool hasAudio, long firstFrameIndex, double firstFrameAbsSec, int totalFrames)
		{
			bool png = Mode == OutputMode.PngSequence;
			string frames = $"frame_%06d.{(png ? "png" : "jpg")}";
			string audio = hasAudio ? " -i audio.wav -c:a aac -b:a 256k" : string.Empty;
			long? originRelMs = activeOptions?.FrameOriginAbsMs.HasValue == true
				? (long?)(activeOptions.FrameOriginAbsMs.Value - player.Clock.StartMs)
				: null;
			var meta = new
			{
				virtualLiveId = player.ContentId,
				virtualLiveName = player.ContentTitle,
				width = Width,
				height = Height,
				fps = Fps,
				startMs,
				endMs,
				totalFrames,
				firstFrameIndex,
				frameRange = new[] { firstFrameIndex, firstFrameIndex + totalFrames },
				firstFrameMs = Math.Round(firstFrameAbsSec * 1000.0 - player.Clock.StartMs, 3),
				frameOriginMs = originRelMs,
				bitsPerChannel = png && Quality.png16 ? 16 : 8,
				quality = Quality.Summary(),
				renderSize = panorama != null ? new[] { panorama.LargestView.x, panorama.LargestView.y }
					: new[] { Mathf.RoundToInt(Width * ReSekaiRenderQuality.EffectiveScale(Quality, Width, Height)) & ~1, Mathf.RoundToInt(Height * ReSekaiRenderQuality.EffectiveScale(Quality, Width, Height)) & ~1 },
				rendersPerFrame = panorama != null ? panorama.RendersPerFrame : JitterGrid * JitterGrid,
				panorama = ReSekaiPanorama.Key(Panorama),
				ipdMetres = ReSekaiPanorama.IsStereo(Panorama) ? Ipd : 0f,
				superSample = ChosenSuperSample,
				ffmpeg = $"ffmpeg -framerate {Fps} -i {frames}{audio} -c:v libx264 -crf 16 -pix_fmt yuv420p -shortest output.mp4"
			};
			File.WriteAllText(Path.Combine(directory, "render_meta.json"), JsonConvert.SerializeObject(meta, Formatting.Indented));
		}
	}
}
