using System;
using System.Collections;
using CP;
using Sekai.Core;
using Sekai.Core.Live;
using Sekai.Core.VirtualLive;
using Sekai.Rendering.Utility.System;
using UnityEngine;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// Standalone Virtual Live player spawned inside Core.unity: loading, playback, seeking and the camera path.
	/// The on-screen controls live in <see cref="VLPlayerHud"/>, video output in <see cref="VLOfflineRecorder"/>.
	/// </summary>
	public class VLPlayerController : VirtualLiveController
	{
		public enum PlayerPhase { Loading, Ready, Failed, Exiting }

		private const double AudioRestartThresholdSec = 0.25;
		private const double AudioIgnoreThresholdSec = 0.012;
		private const float AudioRestartCooldownSec = 3f;
		private const long LiveScrubIntervalMs = 120L;

		private VLResourceManager vlResource;
		private StageManager stage;
		private VLFrontView vlFrontView;
		private VLFreeCamera freeCamera;
		private VLOfflineRecorder recorder;
		private VLPlayerHud hud;

		private bool songAudioStale;
		private float nextAudioRestartTime;
		private float lastScrubTime;
		private bool stepPending;
		private bool released;
		private Vector2Int requestedResolution;
		private long pathAppliedMs = long.MinValue;
		private int pathAppliedRevision = -1;

		public PlayerPhase Phase { get; private set; } = PlayerPhase.Loading;
		public string LoadingText { get; private set; } = string.Empty;
		public float LoadingProgress { get; private set; }
		public string FailureText { get; private set; } = string.Empty;

		public VLClock Clock { get; private set; }
		public VLReplayTimeline ReplayTimeline { get; private set; }
		public LivePerformanceManager PerformanceManager { get; private set; }
		public VLFreeCamera FreeCamera => freeCamera;
		public VLOfflineRecorder Recorder => recorder;
		public VLFrontView VlFrontView => vlFrontView;
		public StageManager StageManager => stage;
		public int VirtualLiveId => BootData?.MasterVirtualLive?.id ?? 0;
		public string VirtualLiveName => BootData?.MasterVirtualLive?.name ?? string.Empty;

		public override IVLResourceManager VlResource => vlResource;
		public override IStageManager Stage => stage;
		public override long CurrentLiveElapsedTime => Clock != null ? Clock.CurrentTimeMs : 0L;
		public override bool IsExternalClockDriven => true;
		/// <summary>No song audio: rendering video, or playing at a speed the sound driver cannot follow.</summary>
		public override bool IsAudioMutedForRender => IsVideoRendering || !IsNormalSpeed;
		public override Transform CameraRootTransform => freeCamera != null ? freeCamera.AnchorTransform : base.CameraRootTransform;

		public bool IsVideoRendering => recorder != null && recorder.IsRenderingVideo;
		public bool IsRecorderBusy => recorder != null && recorder.IsBusy;
		public bool IsNormalSpeed => Clock == null || Mathf.Approximately(Clock.PlaybackSpeed, 1f);

		protected override void Setup()
		{
			Clock = new VLClock();
			ReplayTimeline = new VLReplayTimeline();
			hud = gameObject.AddComponent<VLPlayerHud>();
			hud.Setup(this);
			if (BootData == null)
			{
				Fail("没有选择演出，请返回列表重新进入。", null);
				return;
			}
			StartCoroutine(LoadRoutine());
		}

		protected override void OnLoad()
		{
		}

		private IEnumerator LoadRoutine()
		{
			var steps = new (string label, Action run)[]
			{
				("准备场景", LoadScene),
				("加载角色与特效", () => { vlResource.Load(); vlResource.InstanceMusicVideoModel(); }),
				("加载舞台", () => stage.Load()),
				("加载观众", () => { Avatar.Load(); stage.Reset(); RegisterMusicVideoModels(); }),
				("加载演出数据", () => PerformanceManager.Load()),
				("进入演出", FinishLoad)
			};
			for (int i = 0; i < steps.Length; i++)
			{
				LoadingText = steps[i].label;
				LoadingProgress = (float)i / steps.Length;
				// Two frames so the text is on screen before the main thread is busy.
				yield return null;
				yield return null;
				if (Phase != PlayerPhase.Loading) yield break;
				try
				{
					steps[i].run();
				}
				catch (Exception ex)
				{
					Fail($"{steps[i].label}失败", ex);
					yield break;
				}
			}
			LoadingProgress = 1f;
			Phase = PlayerPhase.Ready;
		}

		private void LoadScene()
		{
			global::Sekai.WaterEyePresetLoader.LoadPresetTable();

			vlResource = new VLResourceManager();
			vlResource.Setup(this, transform);

			stage = new StageManager();
			stage.Setup(this, transform);

			Avatar = new AvatarManager();
			Avatar.Setup(this, transform);

			LockOnModule = new LockOnModule();
			LockOnModule.AppendCameraOutCheckJointSettingList = null;

			var camPrefab = Resources.Load<GameObject>("Core/VirtualLive/Prefab/VirtualLiveCamera");
			VirtualLiveCameraManager = CP.GameObjectUtility.Instantiate(camPrefab, transform).GetComponent<VirtualLiveCameraManager>();
			VirtualLiveCameraManager.Setup(this, global::Sekai.VLQuality.High);
			VirtualLiveCameraManager.FreeCameraOverride = true;

			vlFrontView = gameObject.AddComponent<VLFrontView>();
			vlFrontView.InitializeDisplay(VirtualLiveCameraManager.VLRenderTexture);
			vlFrontView.Setup(this);
			FrontView = vlFrontView;

			freeCamera = gameObject.AddComponent<VLFreeCamera>();
			freeCamera.Setup(this, VirtualLiveCameraManager.Camera);
			freeCamera.IsOverUi = hud.IsOverUi;

			recorder = gameObject.AddComponent<VLOfflineRecorder>();
			recorder.Setup(this);

			PerformanceManager = new LivePerformanceManager();
			PerformanceManager.Setup(this);

			SekaiCharacterReflectionOffSettings.Clear();
		}

		private void RegisterMusicVideoModels()
		{
			vlResource.RegisterMusicVideoCameraModel(VirtualLiveCameraManager.Camera, stage.SubCamera);
			vlResource.RegisterMusicVideoCharacterModel(vlResource);
			vlResource.RegisterMusicVideoLightModel(stage);
		}

		private void FinishLoad()
		{
			PerformanceManager.OnFinishLive = OnPlaybackFinished;
			PerformanceManager.OnErrorLive = () => ReportProblem("切换章节时出错，可用滑条或章节列表跳到别处。", null);
			LockOnModule.GlobalSpotLight = stage.GlobalSpotLight;

			ReplayTimeline.BuildChapters(PerformanceManager);
			long startMs = ReplayTimeline.GetFirstMainContentStartMs();
			Clock.SetRange(startMs, ReplayTimeline.GetLastMainContentEndMs());
			Clock.Reset(startMs);
			Clock.AcquireEngineTime();
			VLAudio.Apply();

			if (VirtualLiveId > 0)
			{
				try
				{
					if (ReplayTimeline.LoadFromDisk(VirtualLiveId))
					{
						hud.Toast($"已读取 {ReplayTimeline.Keyframes.Count} 个镜头关键帧");
					}
				}
				catch (Exception ex)
				{
					ReportProblem("关键帧文件损坏，已忽略。", ex);
				}
			}
			ApplyQuality(VLRenderQuality.Preview);
			PerformanceManager.ForceSeekToGlobalTimeMs(startMs);
			FrameMessageSpeaker();
		}

		/// <summary>A voice message has one performer standing close to the viewer, outside the default stage view.</summary>
		private void FrameMessageSpeaker()
		{
			if (!(PerformanceManager.CurrentState is VirtualMessageState) || vlResource.CharacterCount == 0) return;
			CharacterModel speaker = vlResource.GetCharacterAtIndex(0);
			if (speaker == null || speaker.HeadJoint == null) return;
			Vector3 head = speaker.HeadJoint.transform.position;
			freeCamera.ApplyPreset(head + speaker.transform.forward * 2.6f + Vector3.up * 0.1f, head + Vector3.down * 0.25f, 40f);
		}

		private void Fail(string message, Exception ex)
		{
			if (ex != null) Debug.LogException(ex);
			FailureText = ex != null ? $"{message}\n{ex.GetType().Name}: {ex.Message}" : message;
			Phase = PlayerPhase.Failed;
		}

		private void ReportProblem(string message, Exception ex)
		{
			if (ex != null) Debug.LogException(ex);
			hud.Toast(message, 6f);
		}

		private void Update()
		{
			if (Phase != PlayerPhase.Ready) return;
			hud.HandleKeyboard();
			ApplyDisplayResolution();

			if (Clock.IsFixedStep)
			{
				recorder.PrepareSimulationStep();
			}
			else
			{
				Clock.Advance();
				FollowAudio();
			}

			LockOnModule?.Update();
			if (!Clock.IsPaused || Clock.IsFixedStep || stepPending)
			{
				stepPending = false;
				try
				{
					PerformanceManager.OnUpdate();
				}
				catch (Exception ex)
				{
					recorder.Abort("演出数据出错：" + ex.Message);
					SetPaused(true);
					ReportProblem("演出数据出错，已暂停。", ex);
				}
			}
			if (!Clock.IsPaused && !Clock.IsFixedStep && Clock.IsAtEnd)
			{
				OnPlaybackFinished();
			}
			ApplyReplayCamera();
			Clock.ApplyEngineTime();
		}

		/// <summary>The original reads the song position from the sound driver; pull the clock gently towards it.</summary>
		private void FollowAudio()
		{
			if (Clock.IsPaused || IsAudioMutedForRender || Time.deltaTime <= 0f) return;
			if (!PerformanceManager.TryGetAudioDriftSec(out double drift)) return;
			double size = Math.Abs(drift);
			if (size < AudioIgnoreThresholdSec) return;
			if (size > AudioRestartThresholdSec)
			{
				// Too far apart to bend the clock (long hitch): put the song where the picture is.
				if (Time.unscaledTime >= nextAudioRestartTime)
				{
					nextAudioRestartTime = Time.unscaledTime + AudioRestartCooldownSec;
					PerformanceManager.RestartSongAudio();
				}
				return;
			}
			double limit = Time.deltaTime * 0.25;
			Clock.Nudge(Math.Max(-limit, Math.Min(limit, drift * 0.1)));
		}

		/// <summary>
		/// Playing or recording, the path drives the camera every frame. Paused, it places the camera only when the time
		/// or the keyframes change and leaves it free in between, so a shot can be adjusted and recorded with K (as in MMD).
		/// </summary>
		private void ApplyReplayCamera()
		{
			bool usePath = ReplayTimeline.PathPlaybackEnabled && ReplayTimeline.Keyframes.Count >= 1;
			bool adjustable = Clock.IsPaused && !IsRecorderBusy;
			freeCamera.DrivenByReplayPath = usePath && !adjustable;
			if (!usePath)
			{
				pathAppliedMs = long.MinValue;
				return;
			}
			long now = Clock.CurrentTimeMs;
			if (adjustable && now == pathAppliedMs && ReplayTimeline.Revision == pathAppliedRevision) return;
			pathAppliedMs = now;
			pathAppliedRevision = ReplayTimeline.Revision;
			if (ReplayTimeline.Evaluate(Clock.CurrentTimeSec * 1000.0, out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx))
			{
				freeCamera.SetPoseImmediate(pos, rot, fov, roll, lockOnIdx);
				if (lockOnIdx >= 0)
				{
					freeCamera.UpdateLockOnAim();
					freeCamera.ApplyToCamera();
				}
			}
		}

		/// <summary>The paused camera was moved away from the path and the change is not a keyframe yet.</summary>
		public bool IsCameraOffPath
		{
			get
			{
				if (!ReplayTimeline.PathPlaybackEnabled || !Clock.IsPaused || ReplayTimeline.Keyframes.Count == 0) return false;
				if (!ReplayTimeline.Evaluate(Clock.CurrentTimeSec * 1000.0, out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx)) return false;
				if (lockOnIdx != freeCamera.LockOnCharacterIndex) return true;
				if ((pos - freeCamera.Position).sqrMagnitude > 1e-4f || Mathf.Abs(fov - freeCamera.FieldOfView) > 0.05f || Mathf.Abs(roll - freeCamera.Roll) > 0.05f) return true;
				return lockOnIdx < 0 && Quaternion.Angle(Quaternion.Euler(rot.eulerAngles.x, rot.eulerAngles.y, roll), freeCamera.CurrentRotation) > 0.1f;
			}
		}

		// ------------------------------------------------------------------ transport

		public void TogglePause()
		{
			if (Phase != PlayerPhase.Ready || IsRecorderBusy) return;
			if (Clock.IsPaused && Clock.IsAtEnd)
			{
				Seek(Clock.StartMs);
			}
			SetPaused(!Clock.IsPaused);
		}

		public void SetPaused(bool paused)
		{
			if (Clock.IsPaused == paused) return;
			Clock.IsPaused = paused;
			VLAudio.SetPaused(paused);
			if (!paused && songAudioStale)
			{
				songAudioStale = false;
				PerformanceManager.RestartSongAudio();
			}
			Clock.ApplyEngineTime();
		}

		public void SetSpeed(float speed)
		{
			if (Mathf.Approximately(Clock.PlaybackSpeed, speed)) return;
			Clock.PlaybackSpeed = speed;
			RefreshAudioMute();
			// Also silences the song when leaving normal speed.
			if (!Clock.IsPaused) PerformanceManager.RestartSongAudio();
			else songAudioStale = true;
			Clock.ApplyEngineTime();
		}

		public void RefreshAudioMute()
		{
			VLAudio.SetMuted(IsAudioMutedForRender);
		}

		public void Seek(long targetMs)
		{
			if (Phase != PlayerPhase.Ready || IsRecorderBusy) return;
			SeekInternal(targetMs, restartAudio: !Clock.IsPaused);
		}

		/// <summary>Preview while the slider is held. Only moves inside the running song; everything else waits for release.</summary>
		public void ScrubPreview(long targetMs)
		{
			if (Phase != PlayerPhase.Ready || IsRecorderBusy) return;
			if (Time.unscaledTime - lastScrubTime < LiveScrubIntervalMs / 1000f) return;
			if (!PerformanceManager.IsSameLiveState(targetMs)) return;
			lastScrubTime = Time.unscaledTime;
			SeekInternal(targetMs, restartAudio: false);
		}

		internal bool SeekInternal(long targetMs, bool restartAudio)
		{
			Clock.SetTimeMs(targetMs);
			try
			{
				PerformanceManager.ForceSeekToGlobalTimeMs(Clock.CurrentTimeMs, restartAudio && !IsAudioMutedForRender);
			}
			catch (Exception ex)
			{
				SetPaused(true);
				ReportProblem("跳转失败：" + ex.Message, ex);
				return false;
			}
			songAudioStale = !restartAudio;
			nextAudioRestartTime = Time.unscaledTime + 1f;
			if (Clock.IsPaused) Clock.RequestSettle();
			ApplyReplayCamera();
			return true;
		}

		public void StepFrame(int direction)
		{
			if (Phase != PlayerPhase.Ready || IsRecorderBusy) return;
			SetPaused(true);
			if (direction > 0)
			{
				// One real simulation step: cloth, tweens and performer motion move along.
				songAudioStale = true;
				stepPending = true;
				Clock.RequestStep();
				Clock.ApplyEngineTime();
			}
			else
			{
				SeekInternal((long)Math.Round((Clock.CurrentTimeSec - VLClock.SimulationStepSec) * 1000.0), restartAudio: false);
			}
		}

		public void JumpChapter(int delta)
		{
			var chapters = ReplayTimeline.Chapters;
			if (chapters.Count == 0) return;
			long now = Clock.CurrentTimeMs;
			int current = 0;
			for (int i = 0; i < chapters.Count; i++)
			{
				if (now >= chapters[i].startMs) current = i;
			}
			// Like a music player: "previous" first returns to the start of the current chapter.
			int target = delta < 0 && now - chapters[current].startMs > 3000L ? current : current + delta;
			target = Mathf.Clamp(target, 0, chapters.Count - 1);
			if (chapters[target].isWaitOrFinal) return;
			Seek(chapters[target].startMs);
		}

		private void OnPlaybackFinished()
		{
			if (IsRecorderBusy) return;
			SetPaused(true);
			hud.Toast("演出结束，按播放从头开始。");
		}

		// ------------------------------------------------------------------ camera keyframes

		public VLReplayTimeline.CameraKeyframe CaptureKeyframe() => CaptureKeyframeAt(Clock.CurrentTimeMs);

		/// <summary>The current camera as the keyframe at this time (a new one, or the pose of the one already there).</summary>
		public VLReplayTimeline.CameraKeyframe CaptureKeyframeAt(long timeMs)
		{
			if (Phase != PlayerPhase.Ready || IsRecorderBusy) return null;
			bool existed = ReplayTimeline.FindAt(timeMs) != null;
			var kf = ReplayTimeline.AddOrUpdateKeyframe(timeMs, freeCamera.Position, freeCamera.CurrentRotation,
				freeCamera.FieldOfView, freeCamera.Roll, freeCamera.LockOnCharacterIndex);
			SaveKeyframes();
			hud.Toast($"{(existed ? "已更新" : "已添加")}关键帧 {VLClock.FormatTimeMs(timeMs - Clock.StartMs)}（共 {ReplayTimeline.Keyframes.Count} 个）");
			return kf;
		}

		public void SaveKeyframes()
		{
			if (VirtualLiveId <= 0) return;
			try
			{
				ReplayTimeline.SaveToDisk(VirtualLiveId, VirtualLiveName);
			}
			catch (Exception ex)
			{
				ReportProblem("关键帧保存失败：" + ex.Message, ex);
			}
		}

		// ------------------------------------------------------------------ output size

		/// <summary>0 = follow the window.</summary>
		public int DisplayHeight
		{
			get => PlayerPrefs.GetInt("VL_DISPLAY_HEIGHT", Application.isMobilePlatform ? 720 : 0);
			set
			{
				PlayerPrefs.SetInt("VL_DISPLAY_HEIGHT", value);
				ApplyDisplayResolution();
			}
		}

		/// <summary>The picture size (before supersampling).</summary>
		public Vector2Int CurrentOutputSize
		{
			get
			{
				var rt = VirtualLiveCameraManager != null ? VirtualLiveCameraManager.VLRenderTexture : null;
				if (rt == null) return Vector2Int.zero;
				return requestedResolution.x > 0 ? requestedResolution : new Vector2Int(rt.width, rt.height);
			}
		}

		/// <summary>The size the stage is actually rendered at.</summary>
		public Vector2Int RenderSize
		{
			get
			{
				var rt = VirtualLiveCameraManager != null ? VirtualLiveCameraManager.VLRenderTexture : null;
				return rt != null ? new Vector2Int(rt.width, rt.height) : Vector2Int.zero;
			}
		}

		private VLQualityProfile activeQuality;

		/// <summary>The picture options in use (a copy of the watching or the rendering profile).</summary>
		public VLQualityProfile ActiveQuality => activeQuality;

		/// <summary>Switch picture options. While a video renders, the recorder sets the output size itself.</summary>
		public void ApplyQuality(VLQualityProfile quality)
		{
			activeQuality = quality.Clone();
			VLRenderQuality.ApplyGlobal(activeQuality, VirtualLiveCameraManager, stage);
			requestedResolution = Vector2Int.zero;
			ApplyDisplayResolution();
		}

		private void ApplyDisplayResolution()
		{
			if (IsVideoRendering) return;
			int limit = Application.isMobilePlatform ? 1080 : 2160;
			int height = DisplayHeight > 0 ? DisplayHeight : Mathf.Min(Screen.height, limit);
			// Keep the window's shape so nothing is cropped or stretched.
			int width = Mathf.RoundToInt(height * (float)Screen.width / Mathf.Max(1, Screen.height));
			SetOutputSize(width & ~1, height & ~1);
		}

		public void SetOutputSize(int width, int height)
		{
			var wanted = new Vector2Int(width, height);
			if (wanted == requestedResolution || width < 16 || height < 16) return;
			requestedResolution = wanted;
			float scale = activeQuality != null ? VLRenderQuality.EffectiveScale(activeQuality, width, height) : 1f;
			VirtualLiveCameraManager.SetCustomResolution(Mathf.RoundToInt(width * scale) & ~1, Mathf.RoundToInt(height * scale) & ~1);
			vlFrontView.SetRenderTexture(VirtualLiveCameraManager.VLRenderTexture, wanted, activeQuality);
		}

		// ------------------------------------------------------------------ leaving

		protected override void OnSystemPause(bool pause)
		{
			if (!pause || Phase != PlayerPhase.Ready) return;
			recorder.OnAppSuspended();
			if (!IsRecorderBusy) SetPaused(true);
		}

		public void ReturnToDashboard()
		{
			if (Phase == PlayerPhase.Exiting) return;
			PreExit();
			CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.RequestScene(global::Sekai.SceneManager.Scene.VLBoot);
		}

		protected override void PreExit()
		{
			Phase = PlayerPhase.Exiting;
			Release();
		}

		private void Release()
		{
			if (released) return;
			released = true;
			StopAllCoroutines();
			// Each part is independent: one failing must not leave the app muted, frozen or in fixed-step time.
			Guard(() => recorder?.Abort("已退出"));
			Guard(() => Clock.ReleaseEngineTime());
			Guard(VLAudio.Reset);
			Guard(() => PerformanceManager?.Unload());
			Guard(() => stage?.Unload());
			Guard(() => Avatar?.OnExit());
			Guard(() => { if (VirtualLiveCameraManager != null) VirtualLiveCameraManager.Unload(); });
			Guard(() => vlResource?.Unload());
			Guard(VLRenderQuality.RestoreGlobal);
			Guard(() => CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance?.StopBGM(0f));
			Guard(() => CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance?.StopVoiceAll(requreCallback: false));
		}

		private static void Guard(Action action)
		{
			try
			{
				action();
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		private void OnDestroy()
		{
			Guard(() => Clock?.ReleaseEngineTime());
			Guard(VLAudio.Reset);
		}

		public override void OnUpdateSettings() { }
	}
}
