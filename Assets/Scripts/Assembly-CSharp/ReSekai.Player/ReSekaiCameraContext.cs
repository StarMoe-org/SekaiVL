using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using Sekai.Core.Model;
using UnityEngine;

namespace ReSekai
{
	/// <summary>Current track/song metadata exposed optionally by a host player (null fields when unavailable).</summary>
	public struct ReSekaiTrackInfo
	{
		public int? SetlistIndex;
		public int? MusicId;
		public string SourceName;
		public long? AudioStartMs;
	}

	/// <summary>Stage coordinate basis in Unity world metres (left-handed, Y up).</summary>
	public struct ReSekaiStageBasis
	{
		public Vector3 Center;
		public float FrontYawDeg;
		public Vector3 Up;
		public Vector3 TowardAudience;
		public Vector3 AudienceRight;
	}

	/// <summary>
	/// Optional host-player extension for Camera API v1 context (playback mode, stable source identity, stage orientation,
	/// and current track anchors). Follows the optional interface pattern of <see cref="IReSekaiCast"/> and
	/// <see cref="IReSekaiProgramme"/> so shared player apps (SekaiVL, SekaiMV, SekaiCL) need not implement it.
	/// </summary>
	public interface IReSekaiCameraContext
	{
		string PlaybackMode { get; }
		string SourceId { get; }
		bool IsSeekable { get; }
		Vector3 StageCenter { get; }
		float StageFrontYawDeg { get; }
		ReSekaiTrackInfo GetTrackInfo(long timeMs);
	}

	/// <summary>Optional host-player extension reporting the show-wide maximum cast slot count across all chapters.</summary>
	public interface IReSekaiMaxCastProvider
	{
		int MaxCharacterCount { get; }
	}

	/// <summary>Stateless Camera API v1 helpers for stage coordinate basis, host capability defaults, and capture context serialization.</summary>
	public static class ReSekaiCameraContext
	{
		public const string ContractVersion = "1.0";

		/// <summary>
		/// Computes stage basis unit vectors from <paramref name="frontYawDeg"/>.
		/// Standard VL (<c>0°</c>): <c>toward_audience=[0,0,-1]</c>, <c>audience_right=[1,0,0]</c>.
		/// Reversed stage (<c>180°</c>): <c>toward_audience=[0,0,1]</c>, <c>audience_right=[-1,0,0]</c>.
		/// </summary>
		public static ReSekaiStageBasis ComputeStageBasis(Vector3 center, float frontYawDeg)
		{
			Quaternion q = Quaternion.Euler(0f, frontYawDeg, 0f);
			return new ReSekaiStageBasis
			{
				Center = center,
				FrontYawDeg = frontYawDeg,
				Up = Vector3.up,
				TowardAudience = CleanAxis(q * new Vector3(0f, 0f, -1f)),
				AudienceRight = CleanAxis(q * new Vector3(1f, 0f, 0f))
			};
		}

		private static Vector3 CleanAxis(Vector3 v)
		{
			const float eps = 1e-6f;
			return new Vector3(
				Mathf.Abs(v.x) < eps ? 0f : v.x,
				Mathf.Abs(v.y) < eps ? 0f : v.y,
				Mathf.Abs(v.z) < eps ? 0f : v.z);
		}

		public static JArray ExactVec3(Vector3 v) => new JArray(new JValue(v.x), new JValue(v.y), new JValue(v.z));

		public static JArray ExactQuat(Quaternion q) => new JArray(new JValue(q.x), new JValue(q.y), new JValue(q.z), new JValue(q.w));

		public static JObject SerializeStageBasis(ReSekaiStageBasis basis)
		{
			return new JObject
			{
				["coordinate_system"] = "unity_left_handed_m",
				["front_yaw_deg"] = new JValue(basis.FrontYawDeg),
				["center_m"] = ExactVec3(basis.Center),
				["up"] = ExactVec3(basis.Up),
				["toward_audience"] = ExactVec3(basis.TowardAudience),
				["audience_right"] = ExactVec3(basis.AudienceRight)
			};
		}

		public static string PlaybackModeOf(IReSekaiPlayer player)
		{
			if (player is IReSekaiCameraContext ctx && !string.IsNullOrEmpty(ctx.PlaybackMode)) return ctx.PlaybackMode;
			string code = ReSekaiApp.Current.Code;
			if (code == "VL") return "virtual_live";
			if (code == "MV") return "music_video";
			if (code == "CL") return "connect_live";
			return code.ToLowerInvariant();
		}

		public static string SourceIdOf(IReSekaiPlayer player)
		{
			if (player is IReSekaiCameraContext ctx && !string.IsNullOrEmpty(ctx.SourceId)) return ctx.SourceId;
			return $"{ReSekaiApp.Current.Code.ToLowerInvariant()}-{player.ContentId}";
		}

		public static bool IsSeekableOf(IReSekaiPlayer player)
		{
			return player is IReSekaiCameraContext ctx ? ctx.IsSeekable : true;
		}

		/// <summary>Show-wide maximum character slot count across chapters (falls back to current <see cref="IReSekaiPlayer.CharacterCount"/>).</summary>
		public static int MaxCharacterCountOf(IReSekaiPlayer player)
		{
			if (player == null) return 0;
			return player is IReSekaiMaxCastProvider mcp ? Math.Max(mcp.MaxCharacterCount, player.CharacterCount) : player.CharacterCount;
		}

		/// <summary>Shared chapter-clamped preroll start (seconds) for offline recording and pose export.</summary>
		public static double ComputePrerollStart(IReSekaiPlayer player, long startAbsMs, double lengthSec)
		{
			double from = Math.Max(player.Clock.StartMs / 1000.0, startAbsMs / 1000.0 - lengthSec);
			var ch = player.ReplayTimeline.GetChapterAt(startAbsMs);
			return ch != null ? Math.Max(from, ch.startMs / 1000.0) : from;
		}

		/// <summary>Shared per-performer lip-sync cache key lookup.</summary>
		public static string ResolveLipSyncKey(IReSekaiPlayer player, Dictionary<MotionController, string> cache, MotionController motion)
		{
			if (cache.TryGetValue(motion, out string key)) return key;
			int idx = player != null ? player.CharacterIndexOf(motion) : -1;
			key = idx >= 0 ? idx.ToString() : string.Empty;
			cache[motion] = key;
			return key;
		}

		/// <summary>Unified host busy check covering offline recording, pose export, and contact-sheet capture.</summary>
		public static bool IsCameraTaskBusy(IReSekaiPlayer p)
		{
			return p != null && (p.IsRecorderBusy || ReSekaiPoseExporter.IsBusyFor(p) || ReSekaiContactSheet.IsBusyFor(p));
		}

		private static float NormalizeSignedAngle(float angleDeg)
		{
			float a = angleDeg % 360f;
			if (a > 180f) a -= 360f;
			if (a <= -180f) a += 360f;
			return a;
		}

		public static ReSekaiStageBasis StageBasisOf(IReSekaiPlayer player)
		{
			if (player is IReSekaiCameraContext ctx) return ComputeStageBasis(ctx.StageCenter, ctx.StageFrontYawDeg);
			return ComputeStageBasis(Vector3.zero, ReSekaiPlayerApp.FrontYaw);
		}

		public static ReSekaiTrackInfo TrackInfoOf(IReSekaiPlayer player, long timeMs)
		{
			if (player is IReSekaiCameraContext ctx) return ctx.GetTrackInfo(timeMs);
			return new ReSekaiTrackInfo
			{
				SetlistIndex = player.CurrentChapterIndex >= 0 ? player.CurrentChapterIndex : (int?)null
			};
		}

		/// <summary>Builds the stateless <c>capture_context</c> payload for <c>status</c> (safe in list/loading/ready/recording states).</summary>
		public static JObject BuildCaptureContext(IReSekaiPlayer p, Func<int, string> characterNameLookup)
		{
			if (p == null || p.Phase != ReSekaiPlayerPhase.Ready)
			{
				return new JObject
				{
					["contract_version"] = ContractVersion,
					["ready"] = false,
					["source_id"] = JValue.CreateNull(),
					["mode"] = JValue.CreateNull(),
					["version_token"] = JValue.CreateNull(),
					["timeline_revision"] = JValue.CreateNull(),
					["replays_isolated"] = ReSekaiPaths.IsReplaysIsolated
				};
			}

			ReSekaiClock clock = p.Clock;
			ReSekaiReplayTimeline tl = p.ReplayTimeline;
			ReSekaiFreeCamera cam = p.FreeCamera;
			Camera main = p.MainCamera;
			ReSekaiPractice practice = ReSekaiPractice.Of(p);
			ReSekaiStageBasis basis = StageBasisOf(p);
			ReSekaiTrackInfo track = TrackInfoOf(p, clock.CurrentTimeMs);

			ReSekaiReplayTimeline.ChapterInfo playing = tl.GetChapterAt(clock.CurrentTimeMs);
			int chapterIdx = playing != null ? tl.Chapters.IndexOf(playing) : -1;
			JToken chapterJson = playing != null
				? (JToken)new JObject
				{
					["index"] = chapterIdx,
					["label"] = playing.label,
					["start_ms"] = playing.startMs - clock.StartMs,
					["end_ms"] = playing.endMs - clock.StartMs
				}
				: JValue.CreateNull();

			Vector2Int outSize = p.CurrentOutputSize;
			Vector2Int renderSize = p.RenderSize;
			float activeRoll = p.UseOriginalCamera
				? (main != null ? NormalizeSignedAngle(main.transform.rotation.eulerAngles.z) : 0f)
				: cam.Roll;

			JToken cameraFull = JValue.CreateNull();
			if (main != null)
			{
				Transform tr = main.transform;
				Quaternion q = tr.rotation;
				cameraFull = new JObject
				{
					["position_m"] = ExactVec3(tr.position),
					["rotation_xyzw"] = ExactQuat(q),
					["forward"] = ExactVec3(tr.forward),
					["up"] = ExactVec3(tr.up),
					["right"] = ExactVec3(tr.right),
					["roll_deg"] = new JValue(activeRoll),
					["fov_y_deg"] = new JValue(main.fieldOfView),
					["near_m"] = new JValue(main.nearClipPlane),
					["far_m"] = new JValue(main.farClipPlane),
					["aspect"] = new JValue(main.aspect),
					["dof"] = cam.Lens.Blur * 100.0,
					["focus"] = cam.Lens.Focus,
					["focus_distance_m"] = new JValue(cam.FocusDistance),
					["follow"] = cam.LockOnCharacterIndex + 1,
					["track"] = cam.TrackCharacterIndex + 1,
					["use_keyframes"] = tl.PathPlaybackEnabled
				};
			}

			var castArr = new JArray();
			for (int i = 0; i < p.CharacterCount; i++)
			{
				Sekai.Core.CharacterModel ch = p.ModelToFollow(i);
				Sekai.Core.CharacterModel shownModel = p.GetShownCharacterAtIndex(i);
				int charId = p.CharacterDataIdOf(i);
				castArr.Add(new JObject
				{
					["n"] = i + 1,
					["character_id"] = charId,
					["name"] = charId > 0 && characterNameLookup != null ? (JToken)characterNameLookup(charId) : JValue.CreateNull(),
					["instance_id"] = ch != null ? (JToken)$"{i + 1}-{ch.GetInstanceID()}" : JValue.CreateNull(),
					["costume_id"] = JValue.CreateNull(),
					["active"] = ch != null && ch.gameObject.activeInHierarchy,
					["shown"] = ReSekaiStageMap.IsShown(shownModel)
				});
			}

			return new JObject
			{
				["contract_version"] = ContractVersion,
				["ready"] = true,
				["live_id"] = p.ContentId,
				["source_id"] = SourceIdOf(p),
				["mode"] = PlaybackModeOf(p),
				["version_token"] = tl.VersionToken,
				["timeline_revision"] = tl.Revision,
				["timeline_load_state"] = tl.LoadState.ToString().ToLowerInvariant(),
				["replays_isolated"] = ReSekaiPaths.IsReplaysIsolated,
				["clock"] = new JObject
				{
					["time_ms"] = clock.CurrentTimeMs - clock.StartMs,
					["duration_ms"] = clock.EndMs - clock.StartMs,
					["start_ms"] = clock.StartMs,
					["end_ms"] = clock.EndMs,
					["simulation_fps"] = ReSekaiClock.SimulationFps,
					["frame_ms"] = ReSekaiReplayTimeline.FrameMs,
					["paused"] = clock.IsPaused,
					["speed"] = clock.PlaybackSpeed
				},
				["chapter"] = chapterJson,
				["track"] = new JObject
				{
					["setlist_index"] = track.SetlistIndex.HasValue ? (JToken)track.SetlistIndex.Value : JValue.CreateNull(),
					["music_id"] = track.MusicId.HasValue ? (JToken)track.MusicId.Value : JValue.CreateNull(),
					["source_name"] = track.SourceName != null ? (JToken)track.SourceName : JValue.CreateNull(),
					["audio_start_ms"] = track.AudioStartMs.HasValue ? (JToken)track.AudioStartMs.Value : JValue.CreateNull()
				},
				["stage"] = SerializeStageBasis(basis),
				["camera_full"] = cameraFull,
				["view"] = new JObject
				{
					["window_px"] = new JArray(Screen.width, Screen.height),
					["output_px"] = new JArray(outSize.x, outSize.y),
					["render_px"] = new JArray(renderSize.x, renderSize.y),
					["aspect"] = outSize.y > 0 ? Math.Round((double)outSize.x / outSize.y, 7) : 0.0,
					["mirrored"] = practice != null && practice.Mirror,
					["vertical_fov_deg"] = new JValue(main != null ? main.fieldOfView : cam.FieldOfView),
					["roll_deg"] = new JValue(activeRoll)
				},
				["cast"] = castArr
			};
		}
	}
}
