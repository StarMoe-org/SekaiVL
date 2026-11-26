using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Sekai.Core.Model;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// Renders a range of the live to a video. Two passes: the range is played once in real time to record the mix
	/// and the MC voice levels, then every frame is rendered with a fixed simulation step, however long it takes.
	/// </summary>
	public class VLOfflineRecorder : MonoBehaviour
	{
		public enum OutputMode { Video, JpgSequence, PngSequence }

		public enum RecorderStage { Idle, RecordingAudio, RenderingVideo, Finishing }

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
			private readonly VLFrameSink sink;
			public readonly int Index;
			public AsyncGPUReadbackRequest Request;

			public byte[] Data { get; private set; }
			public bool Done { get; private set; }

			public PendingReadback(VLFrameSink sink, int index)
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

		private VLPlayerController player;
		private Material captureMaterial;
		private RenderTexture captureTarget;
		private Texture2D fallbackReadback;
		private VLFrameSink sink;
		private VLRenderGuard renderGuard;
		private VLAudioCapture audioCapture;
		private VLLipSyncTrack lipSync;
		private readonly Queue<PendingReadback> readbacks = new Queue<PendingReadback>();
		private readonly Dictionary<MotionController, string> lipSyncKeys = new Dictionary<MotionController, string>();
		private string tempWavPath;
		private bool cancelRequested;
		private bool useKeyframes = true;
		private bool playbackStateSaved;
		private long savedTimeMs;
		private bool savedPath;
		private double simulationBaseSec;
		private int simulationStep;
		private double captureEndSec;
		private float stageStartTime;

		public RecorderStage CurrentStage { get; private set; } = RecorderStage.Idle;
		public bool IsBusy => CurrentStage != RecorderStage.Idle;
		public bool IsRenderingVideo => CurrentStage == RecorderStage.RenderingVideo;
		public float Progress { get; private set; }
		public string StatusText { get; private set; } = string.Empty;
		public string LastResult { get; private set; } = string.Empty;
		public string LastOutputPath { get; private set; } = string.Empty;
		public bool LastSucceeded { get; private set; }

		public void Setup(VLPlayerController owner)
		{
			player = owner;
		}

		public static string OutputRoot
		{
			get
			{
#if UNITY_STANDALONE || UNITY_EDITOR
				string videos = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
				if (!string.IsNullOrEmpty(videos)) return Path.Combine(videos, "ReSekai VL");
#endif
				return Path.Combine(Application.persistentDataPath, "vl_renders");
			}
		}

		public bool CanEncodeVideo => VideoUnavailableReason == null;

		public string VideoUnavailableReason
		{
			get
			{
#if UNITY_STANDALONE || UNITY_EDITOR
				return VLFfmpegSink.FindExecutable() != null ? null : "没有找到 ffmpeg（放到程序同目录或加入 PATH）";
#elif UNITY_ANDROID
				return VLAndroidVideoSink.CanEncode(Width, Height) ? null : "这台设备的视频编码器不支持这个分辨率";
#else
				return "此平台不支持直接输出视频";
#endif
			}
		}

		public int CountFrames(long startMs, long endMs)
		{
			return Math.Max(1, (int)Math.Ceiling((endMs - startMs) / 1000.0 * Fps));
		}

		/// <summary>Rough size of the result, for the confirmation dialog.</summary>
		public long EstimateBytes(long startMs, long endMs)
		{
			double pixels = (double)Width * Height * CountFrames(startMs, endMs);
			double bytesPerPixel = Mode == OutputMode.Video ? 0.015 : (Mode == OutputMode.JpgSequence ? 0.25 : 1.6);
			return (long)(pixels * bytesPerPixel);
		}

		private static long freeBytes = -1L;
		private static float freeBytesValidUntil;

		/// <summary>-1 when unknown.</summary>
		public static long FreeBytes()
		{
			if (Time.realtimeSinceStartup < freeBytesValidUntil) return freeBytes;
			freeBytesValidUntil = Time.realtimeSinceStartup + 2f;
			try
			{
#if UNITY_ANDROID && !UNITY_EDITOR
				using (var stat = new AndroidJavaObject("android.os.StatFs", Application.persistentDataPath))
				{
					freeBytes = stat.Call<long>("getAvailableBytes");
				}
#else
				freeBytes = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(OutputRoot))).AvailableFreeSpace;
#endif
			}
			catch (Exception)
			{
				freeBytes = -1L;
			}
			return freeBytes;
		}

		/// <param name="useKeyframes">Fly along the camera keyframes (when there are two or more); otherwise keep the current camera.</param>
		public void StartRender(long startMs, long endMs, bool useKeyframes = true)
		{
			if (IsBusy) return;
			if (endMs - startMs < 100L)
			{
				LastSucceeded = false;
				LastResult = "范围太短";
				return;
			}
			if (Mode == OutputMode.Video && !CanEncodeVideo)
			{
				LastSucceeded = false;
				LastResult = VideoUnavailableReason;
				return;
			}
			cancelRequested = false;
			this.useKeyframes = useKeyframes;
			LastResult = string.Empty;
			LastOutputPath = string.Empty;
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
			Finish(false, "已中断：" + reason);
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
					Debug.LogException(ex);
					Finish(false, "失败：" + ex.Message);
					yield break;
				}
				yield return current;
			}
		}

		private IEnumerator Run(long startMs, long endMs)
		{
			startMs = Math.Max(player.Clock.StartMs, startMs);
			endMs = Math.Min(player.Clock.EndMs, endMs);
			SavePlaybackState();
			CurrentStage = RecorderStage.RecordingAudio;

			string name = $"VL{player.VirtualLiveId}_{VLClock.FormatClock(startMs - player.Clock.StartMs).Replace(':', '-')}_{Width}x{Height}_{Fps}fps_{DateTime.Now:yyyyMMdd_HHmmss}";
			string directory = Mode == OutputMode.Video ? OutputRoot : Path.Combine(OutputRoot, name);
			Directory.CreateDirectory(directory);
			string wavPath = Path.Combine(directory, Mode == OutputMode.Video ? name + ".wav" : "audio.wav");
			tempWavPath = wavPath;

			bool hasAudio = false;
			if (IncludeAudio)
			{
				IEnumerator audioPass = RecordAudio(startMs, endMs, wavPath);
				while (audioPass.MoveNext()) yield return audioPass.Current;
				hasAudio = !cancelRequested;
				if (!hasAudio)
				{
					Finish(false, "已取消");
					yield break;
				}
			}

			if (Mode == OutputMode.Video)
			{
#if UNITY_STANDALONE || UNITY_EDITOR
				sink = new VLFfmpegSink(VLFfmpegSink.FindExecutable(), Path.Combine(directory, name + ".mp4"), Width, Height, Fps, 18, hasAudio ? wavPath : null);
#elif UNITY_ANDROID
				sink = new VLAndroidVideoSink(name, Width, Height, Fps, hasAudio ? wavPath : null);
#endif
			}
			else
			{
				sink = new VLImageSequenceSink(directory, Width, Height, Mode == OutputMode.PngSequence);
				WriteManifest(directory, startMs, endMs, hasAudio);
			}
			LastOutputPath = sink.OutputPath;

			int total = CountFrames(startMs, endMs);
			int captured = 0;
			IEnumerator videoPass = RenderVideo(startMs, total, n => captured = n);
			while (videoPass.MoveNext()) yield return videoPass.Current;

			EndVideoMode();
			CurrentStage = RecorderStage.Finishing;
			StatusText = "正在写入文件…";
			sink.CompleteAdding();
			while (!sink.IsFinished)
			{
				yield return null;
			}
			if (sink.Error != null) throw new IOException(sink.Error);
			LastOutputPath = sink.OutputPath;
			bool complete = captured >= total;
			Finish(complete, complete
				? $"完成：{total} 帧"
				: $"已停止，保留了前 {captured}/{total} 帧");
		}

		// ------------------------------------------------------------------ pass 1: sound

		private IEnumerator RecordAudio(long startMs, long endMs, string wavPath)
		{
			StatusText = "准备录音…";
			Progress = 0f;
			player.SetSpeed(1f);
			player.SetPaused(false);
			audioCapture = new VLAudioCapture();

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
			if (measuredFrames < 8000L) throw new InvalidOperationException("没有取到声音数据");
			if (!audioCapture.TryReadDriverRate()) audioCapture.SetMeasuredRate(measuredFrames / measured);
			Debug.Log($"[VLOfflineRecorder] mixer rate {audioCapture.SampleRate}, measured {measuredFrames / measured:F0}");

			lipSync = new VLLipSyncTrack();
			lipSyncKeys.Clear();
			MotionController.LipSyncRmsFilter = RecordLipSync;

			// A run-up lets the song and the clock find each other before the first recorded sample.
			double startSec = startMs / 1000.0;
			double endSec = endMs / 1000.0;
			long runUpMs = (long)Math.Round(PrerollStart(startMs, AudioPrerollSec) * 1000.0);
			if (!player.SeekInternal(runUpMs, true)) throw new InvalidOperationException("无法跳到起点");
			yield return null;
			while (!cancelRequested && player.Clock.CurrentTimeSec < startSec) yield return null;
			audioCapture.BeginFile(wavPath);
			double strictUntil = startSec + AudioStrictPeriodSec;
			IState lastState = player.PerformanceManager.CurrentState;
			stageStartTime = Time.realtimeSinceStartup;
			while (!cancelRequested && player.Clock.CurrentTimeSec < endSec - 0.0005)
			{
				yield return null;
				double now = player.Clock.CurrentTimeSec;
				if (player.PerformanceManager.CurrentState != lastState)
				{
					lastState = player.PerformanceManager.CurrentState;
					strictUntil = now + AudioStrictPeriodSec;
				}
				audioCapture.Pump(now - startSec, now < strictUntil ? AudioStrictToleranceSec : AudioToleranceSec);
				Progress = Mathf.Clamp01((float)((now - startSec) / (endSec - startSec)));
				StatusText = $"第 1 步 录音（实时播放） {VLClock.FormatClock((long)((now - startSec) * 1000.0))} / {VLClock.FormatClock(endMs - startMs)}";
			}
			audioCapture.EndFile(endSec - startSec);
			Debug.Log($"[VLOfflineRecorder] audio done, peak {audioCapture.Peak:F2}, {audioCapture.CorrectedFrames} samples corrected");
			audioCapture.Dispose();
			audioCapture = null;
			MotionController.LipSyncRmsFilter = null;
		}

		private string LipSyncKey(MotionController motion)
		{
			if (lipSyncKeys.TryGetValue(motion, out string key)) return key;
			key = string.Empty;
			var performer = motion.GetComponentInParent<PerformerModel>();
			IVLResourceManager resource = player.VlResource;
			if (performer != null && performer.Character != null)
			{
				for (int i = 0; i < resource.CharacterCount; i++)
				{
					if (resource.GetCharacterAtIndex(i) == performer.Character)
					{
						key = i.ToString();
						break;
					}
				}
			}
			lipSyncKeys[motion] = key;
			return key;
		}

		private float? RecordLipSync(MotionController motion, float? rms)
		{
			if (rms.HasValue) lipSync.Record(LipSyncKey(motion), player.Clock.CurrentTimeSec, rms.Value);
			return rms;
		}

		private float? ReplayLipSync(MotionController motion, float? rms)
		{
			return lipSync != null ? lipSync.Sample(LipSyncKey(motion), player.Clock.CurrentTimeSec) : null;
		}

		// ------------------------------------------------------------------ pass 2: picture

		/// <summary>Called by the player at the start of every engine frame while rendering.</summary>
		public void PrepareSimulationStep()
		{
			player.Clock.SetTimeSec(simulationBaseSec + simulationStep * VLClock.SimulationStepSec);
			simulationStep++;
		}

		private IEnumerator RenderVideo(long startMs, int totalFrames, Action<int> onCaptured)
		{
			StatusText = "准备渲染…";
			Progress = 0f;
			CurrentStage = RecorderStage.RenderingVideo;
			player.SetPaused(false);
			player.SetSpeed(1f);
			player.RefreshAudioMute();
			player.SetOutputSize(Width, Height);
			if (!useKeyframes) player.ReplayTimeline.PathPlaybackEnabled = false;
			else if (player.ReplayTimeline.Keyframes.Count >= 2) player.ReplayTimeline.PathPlaybackEnabled = true;
			lipSyncKeys.Clear();
			MotionController.LipSyncRmsFilter = ReplayLipSync;
			UnityEngine.Random.InitState(RandomSeed);
			PrepareCaptureTarget();
			renderGuard = new VLRenderGuard(player.VirtualLiveCameraManager.Camera);

			// Let cloth and fades settle into the first frame, without crossing into the previous chapter.
			double startSec = startMs / 1000.0;
			int prerollSteps = (int)Math.Round((startSec - PrerollStart(startMs, PrerollSec)) * VLClock.SimulationFps);
			simulationBaseSec = startSec - prerollSteps * VLClock.SimulationStepSec;
			simulationStep = 0;
			if (!player.SeekInternal((long)Math.Round(simulationBaseSec * 1000.0), false)) throw new InvalidOperationException("无法跳到起点");
			player.Clock.BeginFixedStep();

			int stride = Math.Max(1, VLClock.SimulationFps / Fps);
			int captured = 0;
			var endOfFrame = new WaitForEndOfFrame();
			stageStartTime = Time.realtimeSinceStartup;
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

				float elapsed = Mathf.Max(0.01f, Time.realtimeSinceStartup - stageStartTime);
				float rate = captured / elapsed;
				Progress = (float)captured / totalFrames;
				StatusText = $"第 2 步 渲染 {captured}/{totalFrames}  {rate:F1} 帧/秒  剩余 {VLClock.FormatClock((long)((totalFrames - captured) / Mathf.Max(0.01f, rate) * 1000f))}";
			}
			DrainReadbacks(0);
		}

		/// <summary>Where to start so that everything has settled at startMs, without crossing into the previous chapter.</summary>
		private double PrerollStart(long startMs, double lengthSec)
		{
			double from = Math.Max(player.Clock.StartMs / 1000.0, startMs / 1000.0 - lengthSec);
			var chapter = player.ReplayTimeline.GetChapterAt(startMs);
			return chapter != null ? Math.Max(from, chapter.startMs / 1000.0) : from;
		}

		private void PrepareCaptureTarget()
		{
			var shader = Resources.Load<Shader>("vlplayer/vlcapture");
			if (shader == null || !shader.isSupported) throw new InvalidOperationException("录制着色器不可用");
			captureMaterial = new Material(shader);
			captureTarget = sink.WantsNv12
				? new RenderTexture(Width / 4, Height * 3 / 2, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear)
				: new RenderTexture(Width, Height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
			captureTarget.filterMode = FilterMode.Point;
			captureTarget.Create();
		}

		private void CaptureFrame(int index)
		{
			RenderTexture source = player.VirtualLiveCameraManager.VLRenderTexture;
			if (source == null) throw new InvalidOperationException("画面纹理丢失");
			renderGuard.EnsureRendered();
			captureMaterial.SetColor("_VLFade", player.VlFrontView.VisibleFade);
			captureMaterial.SetVector("_VLSourceSize", new Vector4(source.width, source.height, 1f / source.width, 1f / source.height));
			Graphics.Blit(source, captureTarget, captureMaterial, sink.WantsNv12 ? 1 : 0);

			if (SystemInfo.supportsAsyncGPUReadback)
			{
				var pending = new PendingReadback(sink, index);
				pending.Request = AsyncGPUReadback.Request(captureTarget, 0, TextureFormat.RGBA32, pending.Take);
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
			playbackStateSaved = true;
		}

		private void EndVideoMode()
		{
			MotionController.LipSyncRmsFilter = null;
			if (player.Clock.IsFixedStep) player.Clock.EndFixedStep();
		}

		private void Finish(bool succeeded, string message)
		{
			LastSucceeded = succeeded;
			LastResult = message;
			StatusText = string.Empty;
			EndVideoMode();

			if (readbacks.Count > 0)
			{
				foreach (PendingReadback pending in readbacks) pending.Abandon();
				readbacks.Clear();
				// They still read from the capture texture that is about to be released.
				AsyncGPUReadback.WaitAllRequests();
			}
			renderGuard?.Dispose();
			renderGuard = null;
			if (audioCapture != null)
			{
				audioCapture.Dispose();
				audioCapture = null;
			}
			if (sink != null)
			{
				bool broken = !sink.IsFinished || sink.Error != null;
				sink.Dispose();
				if (broken && Mode == OutputMode.Video) TryDelete(sink.OutputPath);
				sink = null;
			}
			if (Mode == OutputMode.Video || CurrentStage == RecorderStage.RecordingAudio)
			{
				TryDelete(tempWavPath);
			}
			if (Mode != OutputMode.Video && tempWavPath != null)
			{
				TryDeleteEmptyDirectory(Path.GetDirectoryName(tempWavPath));
			}
			tempWavPath = null;
			if (captureTarget != null)
			{
				captureTarget.Release();
				Destroy(captureTarget);
				captureTarget = null;
			}
			if (captureMaterial != null) Destroy(captureMaterial);
			if (fallbackReadback != null) Destroy(fallbackReadback);
			captureMaterial = null;
			fallbackReadback = null;
			lipSync = null;
			lipSyncKeys.Clear();

			CurrentStage = RecorderStage.Idle;
			if (playbackStateSaved)
			{
				playbackStateSaved = false;
				if (player.Phase == VLPlayerController.PlayerPhase.Ready)
				{
					player.ReplayTimeline.PathPlaybackEnabled = savedPath;
					player.RefreshAudioMute();
					player.SetPaused(true);
					player.SeekInternal(savedTimeMs, false);
				}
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
				Debug.LogWarning($"[VLOfflineRecorder] {ex.Message}");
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
				Debug.LogWarning($"[VLOfflineRecorder] left behind: {path}");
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

		private void WriteManifest(string directory, long startMs, long endMs, bool hasAudio)
		{
			bool png = Mode == OutputMode.PngSequence;
			string frames = $"frame_%06d.{(png ? "png" : "jpg")}";
			string audio = hasAudio ? " -i audio.wav -c:a aac -b:a 256k" : string.Empty;
			var meta = new
			{
				virtualLiveId = player.VirtualLiveId,
				virtualLiveName = player.VirtualLiveName,
				width = Width,
				height = Height,
				fps = Fps,
				startMs,
				endMs,
				totalFrames = CountFrames(startMs, endMs),
				ffmpeg = $"ffmpeg -framerate {Fps} -i {frames}{audio} -c:v libx264 -crf 16 -pix_fmt yuv420p -shortest output.mp4"
			};
			File.WriteAllText(Path.Combine(directory, "render_meta.json"), JsonConvert.SerializeObject(meta, Formatting.Indented));
		}
	}
}
