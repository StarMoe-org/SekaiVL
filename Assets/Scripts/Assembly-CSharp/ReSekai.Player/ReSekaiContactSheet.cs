using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Debug = UnityEngine.Debug;
using ApiException = ReSekai.ReSekaiRemote.ReSekaiApiException;

namespace ReSekai
{
	/// <summary>
	/// Optional host-player hook invoked once per contact-sheet column after the main camera pose/FOV/aspect is updated
	/// and before <see cref="Camera.Render"/>, allowing host-specific view sync without modifying <see cref="IReSekaiPlayer"/>.
	/// </summary>
	public interface IReSekaiCameraViewHook
	{
		void PrepareCameraForFrame(Camera cam);
	}

	/// <summary>
	/// Camera API thin engine primitive: renders a clean multi-camera contact sheet (rows = <c>times_ms</c>,
	/// columns = <c>cameras</c>) from the same frozen simulation frame per row, plus <c>sheet_meta.json</c>.
	/// </summary>
	public static class ReSekaiContactSheet
	{
		public const int MinTimes = 1, MaxTimes = 8, MinCameras = 1, MaxCameras = 8;
		public const int MinTileWidth = 160, MaxTileWidth = 960, MinTileHeight = 90, MaxTileHeight = 960;
		public const int DefaultTileWidth = 480, MaxSheetDimension = 4096, DefaultSettleFrames = 3;
		public const string RenderModeSeekStill = "seek_still";

		public enum CameraSpecKind { Pose, Keyframes }

		public sealed class CameraSpec
		{
			public string Id, Label;
			public CameraSpecKind Kind;
			public Vector3 Position;
			public Quaternion Rotation;
			public float RollDeg, FovYDeg = 50f;
			public int FollowSlot; // 1-based; 0 = none
			public ReSekaiLens Lens;
			public IReadOnlyList<ReSekaiReplayTimeline.CameraKeyframe> Keyframes;
		}

		public sealed class Request
		{
			public long[] TimesAbsMs;
			public List<CameraSpec> Cameras;
			public int TileWidth = DefaultTileWidth, TileHeight = 270;
			public string Format = "jpg";
			public int JpegQuality = 90, SettleFrames = DefaultSettleFrames;
			public ReSekaiQualityProfile QualityOverride;
			public string OutputDirectory;
		}

		private static readonly HashSet<IReSekaiPlayer> activePlayers = new HashSet<IReSekaiPlayer>();

		public static bool IsBusyFor(IReSekaiPlayer p) => p != null && activePlayers.Contains(p);

		// ------------------------------------------------------------------ layout & spec parsing

		public static List<long> ParseAndValidateTimesAbsMs(JArray timesArr, long clockStartMs, long clockEndMs)
		{
			if (timesArr == null || timesArr.Count < MinTimes || timesArr.Count > MaxTimes)
				throw new ApiException(400, "INVALID_ARGUMENT", $"times_ms 必须是长度 {MinTimes}–{MaxTimes} 的整数毫秒数组");
			var absTimes = new List<long>(timesArr.Count);
			for (int i = 0; i < timesArr.Count; i++)
			{
				if (timesArr[i].Type != JTokenType.Integer)
					throw new ApiException(400, "INVALID_ARGUMENT", $"times_ms[{i}] 必须是整数毫秒");
				long rel = (long)timesArr[i];
				long abs = clockStartMs + rel;
				if (abs < clockStartMs || abs > clockEndMs)
					throw new ApiException(400, "INVALID_ARGUMENT", $"times_ms[{i}] ({rel} ms) 超出可跳转演出范围 [0, {clockEndMs - clockStartMs}] ms");
				if (!absTimes.Contains(abs)) absTimes.Add(abs);
			}
			absTimes.Sort();
			return absTimes;
		}

		public static void ComputeTileSize(int requestedTileWidth, float aspect, int rows, int cols, out int tileWidth, out int tileHeight)
		{
			if (rows < MinTimes || rows > MaxTimes) throw new ApiException(400, "INVALID_ARGUMENT", $"times_ms 数量必须在 {MinTimes} 到 {MaxTimes} 之间");
			if (cols < MinCameras || cols > MaxCameras) throw new ApiException(400, "INVALID_ARGUMENT", $"cameras 数量必须在 {MinCameras} 到 {MaxCameras} 之间");
			if (requestedTileWidth < MinTileWidth || requestedTileWidth > MaxTileWidth)
				throw new ApiException(400, "INVALID_ARGUMENT", $"tile_width 必须在 {MinTileWidth} 到 {MaxTileWidth} 之间");
			if (float.IsNaN(aspect) || float.IsInfinity(aspect) || aspect < 0.25f || aspect > 4.0f)
				throw new ApiException(400, "INVALID_ARGUMENT", "aspect 必须在 0.25 到 4.0 之间");
			int w = requestedTileWidth & ~1;
			int h = Mathf.RoundToInt(w / aspect) & ~1;
			if (h < MinTileHeight || h > MaxTileHeight)
				throw new ApiException(400, "INVALID_ARGUMENT", $"tile_width ({w}) 与 aspect ({aspect:0.###}) 导致单格高度 {h} 超出 [{MinTileHeight}, {MaxTileHeight}]");
			if (w * cols > MaxSheetDimension || h * rows > MaxSheetDimension)
				throw new ApiException(400, "INVALID_ARGUMENT", $"拼图总尺寸 {w * cols}×{h * rows} 超过上限 {MaxSheetDimension}×{MaxSheetDimension}");
			tileWidth = w;
			tileHeight = h;
		}

		public static List<CameraSpec> ParseCameraSpecs(JArray camsArr, long clockStartMs, long clockEndMs, long minAbsMs, int characterCount)
		{
			if (camsArr == null || camsArr.Count < MinCameras || camsArr.Count > MaxCameras)
				throw new ApiException(400, "INVALID_ARGUMENT", $"cameras 必须是长度 {MinCameras}–{MaxCameras} 的数组");
			var list = new List<CameraSpec>(camsArr.Count);
			for (int i = 0; i < camsArr.Count; i++)
			{
				if (!(camsArr[i] is JObject co)) throw new ApiException(400, "INVALID_ARGUMENT", $"cameras[{i}] 必须是 JSON 对象");
				string id = string.IsNullOrWhiteSpace((string)co["id"]) ? $"C{i + 1}" : (string)co["id"];
				string label = string.IsNullOrWhiteSpace((string)co["label"]) ? id : (string)co["label"];
				bool hasKeys = co["keyframes"] != null && co["keyframes"].Type != JTokenType.Null;
				var spec = new CameraSpec { Id = id, Label = label };
				if (hasKeys)
				{
					if ((co["rotation_xyzw"] != null && co["rotation_xyzw"].Type != JTokenType.Null)
						|| (co["look_at_m"] != null && co["look_at_m"].Type != JTokenType.Null))
					{
						throw new ApiException(400, "INVALID_ARGUMENT", $"cameras[{i}] 必须在 rotation_xyzw、look_at_m、keyframes 中严格指定一种");
					}
					if (!(co["keyframes"] is JArray keyArr) || keyArr.Count == 0)
						throw new ApiException(400, "INVALID_ARGUMENT", $"cameras[{i}].keyframes 必须是非空的无损关键帧数组");
					spec.Kind = CameraSpecKind.Keyframes;
					spec.Keyframes = ReSekaiCameraPatch.ParseLosslessKeyframes(keyArr, clockStartMs, clockEndMs, minAbsMs, characterCount);
				}
				else
				{
					ReSekaiCameraPatch.ParsePoseSpec(co, $"cameras[{i}]", characterCount, allowForward: false,
						out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx, out _, out ReSekaiLens lens);
					spec.Kind = CameraSpecKind.Pose;
					spec.Position = pos;
					spec.Rotation = rot;
					spec.FovYDeg = fov;
					spec.RollDeg = roll;
					spec.FollowSlot = lockOnIdx + 1;
					spec.Lens = lens;
				}
				list.Add(spec);
			}
			return list;
		}

		private static void ResolveSpecPose(CameraSpec spec, long absTimeMs,
			out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnZeroBased, out ReSekaiLensPull lens)
		{
			if (spec.Kind == CameraSpecKind.Keyframes)
			{
				if (!ReSekaiReplayTimeline.Evaluate(spec.Keyframes, absTimeMs, out pos, out rot, out fov, out roll, out lockOnZeroBased, out lens))
					throw new InvalidOperationException($"机位 {spec.Id} 关键帧路径为空，无法在 {absTimeMs} ms 求值");
				return;
			}
			pos = spec.Position; rot = spec.Rotation; fov = spec.FovYDeg; roll = spec.RollDeg;
			lockOnZeroBased = spec.FollowSlot > 0 ? spec.FollowSlot - 1 : -1;
			lens = new ReSekaiLensPull(spec.Lens);
		}

		// ------------------------------------------------------------------ rendering coroutine

		public static IEnumerator RenderRoutine(IReSekaiPlayer player, Request req, Action<JObject> onResult)
		{
			if (player == null || player.Phase != ReSekaiPlayerPhase.Ready)
				throw new ApiException(409, "NOT_READY", "演出尚未就绪");
			Camera mainCam = player.MainCamera;
			RenderTexture watched = player.RenderTexture;
			if (mainCam == null || watched == null) throw new InvalidOperationException("主相机或画面纹理丢失");
			Shader captureShader = Resources.Load<Shader>("resekai/capture");
			if (captureShader == null || !captureShader.isSupported) throw new InvalidOperationException("截屏着色器不可用");

			var watch = Stopwatch.StartNew();
			activePlayers.Add(player);

			long savedTimeMs = player.Clock.CurrentTimeMs;
			bool savedPaused = player.Clock.IsPaused;
			float savedSpeed = player.Clock.PlaybackSpeed;
			bool savedPathEnabled = player.ReplayTimeline.PathPlaybackEnabled;
			bool savedOriginalCam = player.UseOriginalCamera;
			ReSekaiFreeCamera.CameraSnapshot savedCamState = player.FreeCamera != null ? player.FreeCamera.CaptureState() : default;
			RenderTexture prevActiveRt = RenderTexture.active;
			ReSekaiPractice practice = ReSekaiPractice.Of(player);

			int rows = req.TimesAbsMs.Length, cols = req.Cameras.Count;
			int tileW = req.TileWidth, tileH = req.TileHeight;
			int totalW = tileW * cols, totalH = tileH * rows;
			float tileAspect = (float)tileW / tileH;

			RenderTexture tileRt = null, tileSdrRt = null;
			Texture2D sheetTex = null;
			Material captureMat = null;

			try
			{
				ReSekaiQualityProfile quality = ReSekaiRenderQuality.Fit(req.QualityOverride ?? ReSekaiRenderQuality.Preview.Clone(), tileW, tileH);
				quality.hdrDisplay = false;

				RenderTextureDescriptor desc = watched.descriptor;
				desc.width = Math.Max(16, Mathf.RoundToInt(tileW * quality.superSample) & ~1);
				desc.height = Math.Max(16, Mathf.RoundToInt(tileH * quality.superSample) & ~1);
				desc.msaaSamples = Math.Max(1, quality.msaa);

				tileRt = new RenderTexture(desc) { name = "ReSekaiContactSheetTile" };
				if (!tileRt.Create()) throw new InvalidOperationException($"无法创建拼图渲染纹理 {desc.width}×{desc.height}");
				tileSdrRt = new RenderTexture(tileW, tileH, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear)
					{ name = "ReSekaiContactSheetTileSdr", filterMode = FilterMode.Point };
				if (!tileSdrRt.Create()) throw new InvalidOperationException($"无法创建拼图输出纹理 {tileW}×{tileH}");

				sheetTex = new Texture2D(totalW, totalH, TextureFormat.RGB24, false);
				captureMat = new Material(captureShader);

				player.SetPaused(true);
				player.UseOriginalCamera = false;
				player.ReplayTimeline.PathPlaybackEnabled = false;
				yield return null;

				long clockStartMs = player.Clock.StartMs;
				var cellsArr = new JArray();
				var relTimesArr = new JArray();
				var endOfFrame = new WaitForEndOfFrame();

				for (int r = 0; r < rows; r++)
				{
					if (player.Phase != ReSekaiPlayerPhase.Ready) throw new InvalidOperationException("演出已退出");
					long targetAbsMs = req.TimesAbsMs[r];
					long targetRelMs = targetAbsMs - clockStartMs;
					relTimesArr.Add(targetRelMs);

					if (!player.SeekInternal(targetAbsMs, false)) throw new InvalidOperationException($"无法跳转到时刻 {targetRelMs} ms");
					for (int s = 0; s < req.SettleFrames; s++) yield return null;
					yield return endOfFrame;

					long actualRelMs = player.Clock.CurrentTimeMs - clockStartMs;
					int dstY = (rows - 1 - r) * tileH;

					try
					{
						player.BeginStill(quality, tileRt);
						ReSekaiRenderGuard.RenderStageScreens(mainCam);

						for (int c = 0; c < cols; c++)
						{
							CameraSpec spec = req.Cameras[c];
							ResolveSpecPose(spec, targetAbsMs, out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx, out ReSekaiLensPull lens);
							if (player.FreeCamera != null)
							{
								player.FreeCamera.SetPoseImmediate(pos, rot, fov, roll, lockOnIdx);
								player.FreeCamera.SetLens(lens);
								if (lockOnIdx >= 0) { player.FreeCamera.UpdateLockOnAim(); player.FreeCamera.ApplyToCamera(); }
								practice?.ApplyLens(true);
							}
							else
							{
								Vector3 eu = rot.eulerAngles;
								mainCam.transform.SetPositionAndRotation(pos, Quaternion.Euler(eu.x, eu.y, roll));
								mainCam.fieldOfView = fov;
							}

							mainCam.aspect = tileAspect;
							mainCam.ResetProjectionMatrix();
							if (player is IReSekaiCameraViewHook viewHook) viewHook.PrepareCameraForFrame(mainCam);
							mainCam.Render();

							ReSekaiRenderQuality.Configure(captureMat, tileRt, tileW, tileH, player.FrontView.VisibleFade, quality.dither ? 1f / 255f : 0f, false);
							Graphics.Blit(tileRt, tileSdrRt, captureMat, 0);
							RenderTexture.active = tileSdrRt;
							sheetTex.ReadPixels(new Rect(0, 0, tileW, tileH), c * tileW, dstY, false);

							Transform tr = mainCam.transform;
							cellsArr.Add(new JObject
							{
								["row"] = r,
								["col"] = c,
								["time_ms"] = targetRelMs,
								["actual_ms"] = actualRelMs,
								["camera_id"] = spec.Id,
								["label"] = spec.Label,
								["rect_px"] = new JArray(c * tileW, r * tileH, tileW, tileH),
								["position_m"] = ReSekaiCameraContext.ExactVec3(tr.position),
								["rotation_xyzw"] = ReSekaiCameraContext.ExactQuat(tr.rotation),
								["roll_deg"] = new JValue(roll),
								["fov_y_deg"] = new JValue(mainCam.fieldOfView),
								["aspect"] = Math.Round((double)tileAspect, 7),
								["dof"] = lens.From.Blur * 100.0,
								["focus"] = lens.From.Focus,
								["focus_distance_m"] = new JValue(player.FreeCamera != null ? player.FreeCamera.FocusDistance : lens.From.Distance),
								["follow"] = lockOnIdx >= 0 ? lockOnIdx + 1 : 0
							});
						}
					}
					finally
					{
						RenderTexture.active = prevActiveRt;
						if (mainCam != null) { mainCam.ResetAspect(); mainCam.ResetProjectionMatrix(); }
						player.EndStill();
					}
				}

				sheetTex.Apply(false, false);
				string sheetId = $"sheet-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N").Substring(0, 6)}";
				bool useCacheDir = string.IsNullOrWhiteSpace(req.OutputDirectory);
				string outRoot = useCacheDir
					? ReSekaiPaths.CameraCacheSubdir("contact_sheets", sheetId)
					: Path.Combine(req.OutputDirectory, sheetId);
				Directory.CreateDirectory(outRoot);
				if (useCacheDir) ReSekaiCache.KeepNewest(ReSekaiPaths.CameraCacheSubdir("contact_sheets"), 16, current: outRoot, folders: true);

				bool isPng = string.Equals(req.Format, "png", StringComparison.OrdinalIgnoreCase);
				string ext = isPng ? "png" : "jpg";
				string imagePath = Path.Combine(outRoot, $"contact_sheet.{ext}");
				string metaPath = Path.Combine(outRoot, "sheet_meta.json");
				File.WriteAllBytes(imagePath, isPng ? sheetTex.EncodeToPNG() : sheetTex.EncodeToJPG(Mathf.Clamp(req.JpegQuality, 50, 100)));

				watch.Stop();
				var meta = new JObject
				{
					["contract_version"] = ReSekaiCameraContext.ContractVersion,
					["render_mode"] = RenderModeSeekStill,
					["sheet_id"] = sheetId,
					["source_id"] = ReSekaiCameraContext.SourceIdOf(player),
					["image_path"] = imagePath,
					["meta_path"] = metaPath,
					["format"] = ext,
					["image_size_px"] = new JArray(totalW, totalH),
					["tile_size_px"] = new JArray(tileW, tileH),
					["rows"] = rows,
					["cols"] = cols,
					["times_ms"] = relTimesArr,
					["wall_ms"] = watch.ElapsedMilliseconds,
					["cells"] = cellsArr
				};
				File.WriteAllText(metaPath, meta.ToString(Formatting.Indented), new UTF8Encoding(false));
				onResult?.Invoke(meta);
			}
			finally
			{
				try
				{
					RenderTexture.active = prevActiveRt;
					if (mainCam != null) { mainCam.ResetAspect(); mainCam.ResetProjectionMatrix(); }
					if (player != null && player.Phase == ReSekaiPlayerPhase.Ready)
					{
						player.UseOriginalCamera = savedOriginalCam;
						player.ReplayTimeline.PathPlaybackEnabled = savedPathEnabled;
						player.SetSpeed(savedSpeed);
						player.RefreshAudioMute();
						player.SetPaused(savedPaused);
						if (!player.SeekInternal(savedTimeMs, !savedPaused))
							Debug.LogWarning($"[ReSekaiContactSheet] failed to restore playhead to {savedTimeMs} ms");
						if (player.FreeCamera != null) player.FreeCamera.RestoreState(savedCamState);
					}
				}
				catch (Exception restoreEx) { Debug.LogException(restoreEx); }
				finally
				{
					activePlayers.Remove(player);
					if (tileRt != null) { tileRt.Release(); UnityEngine.Object.Destroy(tileRt); }
					if (tileSdrRt != null) { tileSdrRt.Release(); UnityEngine.Object.Destroy(tileSdrRt); }
					if (sheetTex != null) UnityEngine.Object.Destroy(sheetTex);
					if (captureMat != null) UnityEngine.Object.Destroy(captureMat);
				}
			}
		}
	}
}
