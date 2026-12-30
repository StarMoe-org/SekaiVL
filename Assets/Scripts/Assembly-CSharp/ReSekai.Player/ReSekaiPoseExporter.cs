using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Sekai.Core;
using Sekai.Core.Model;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace ReSekai
{
	/// <summary>Final animated pose &amp; expression snapshot of one performer slot at one instant.</summary>
	public sealed class ReSekaiPoseActorSample
	{
		public int Slot; // 1-based
		public int CharacterId;
		public string Name;
		public bool Active;
		public bool Shown;
		public Dictionary<string, Vector3?> Joints = new Dictionary<string, Vector3?>(20, StringComparer.Ordinal);
		public Vector3? FaceForward;
		public Vector3? ChestForward;
		public Vector3? BodyUp;
		public float? EyeOpenL;
		public float? EyeOpenR;
		public float? MouthActivity;
		public Dictionary<string, Vector3> PropAnchors;
	}

	/// <summary>Optional host-player provider for exact pose/mocap metadata (e.g. host-specific mocap streams).</summary>
	public interface IReSekaiPoseProvider
	{
		string GetFrameSampleStatus(long absTimeMs);
		bool TrySupplementActor(int zeroBasedIndex, long absTimeMs, ReSekaiPoseActorSample sample);
	}

	/// <summary>Structured stage or music event emitted alongside pose export.</summary>
	public sealed class ReSekaiStageEvent
	{
		public string Type;
		public long StartRelMs;
		public long? EndRelMs;
		public int[] TargetSlots;
		public string Source;
		public string Confidence = "observed";
		public JObject Details;

		public JObject ToJson()
		{
			var o = new JObject
			{
				["type"] = Type ?? "unknown",
				["start_ms"] = StartRelMs,
				["end_ms"] = EndRelMs.HasValue ? (JToken)EndRelMs.Value : JValue.CreateNull(),
				["target_slots"] = TargetSlots != null ? (JToken)new JArray(TargetSlots) : JValue.CreateNull(),
				["source"] = Source ?? "engine",
				["confidence"] = Confidence ?? "observed"
			};
			if (Details != null)
			{
				foreach (JProperty p in Details.Properties()) o[p.Name] = p.Value.DeepClone();
			}
			return o;
		}
	}

	/// <summary>Optional host-player stage/music event provider (no new required members on <see cref="IReSekaiPlayer"/>).</summary>
	public interface IReSekaiStageEventProvider
	{
		void CollectStaticEvents(long startAbsMs, long endAbsMs, long clockStartMs, List<ReSekaiStageEvent> output, out bool beatsAvailable);
		void SampleFrameEvents(long absTimeMs, long clockStartMs, List<ReSekaiStageEvent> output);
		void FinalizeEvents(long startAbsMs, long endAbsMs, long clockStartMs, List<ReSekaiStageEvent> output, out bool beatsAvailable);
	}

	/// <summary>Default 19-joint &amp; facial blendshape sampler for standard <see cref="CharacterModel"/> rigs (SekaiVL / SekaiMV).</summary>
	public sealed class ReSekaiCharacterRigSampler
	{
		public static readonly string[] Performance19JointNames =
		{
			"head", "chest", "hip", "eye_l", "eye_r",
			"shoulder_l", "shoulder_r", "elbow_l", "elbow_r", "wrist_l", "wrist_r",
			"index_tip_l", "index_tip_r", "knee_l", "knee_r", "ankle_l", "ankle_r", "toe_l", "toe_r"
		};

		private static readonly (string key, string[] candidates)[] BoneCandidates =
		{
			("head", new[] { "Head" }),
			("chest", new[] { "Chest", "Spine2", "Spine", "UpperChest" }),
			("hip", new[] { "Hip", "Hips" }),
			("shoulder_l", new[] { "Left_Arm", "Left_Shoulder", "LeftUpperArm" }),
			("shoulder_r", new[] { "Right_Arm", "Right_Shoulder", "RightUpperArm" }),
			("elbow_l", new[] { "Left_Elbow", "LeftLowerArm" }),
			("elbow_r", new[] { "Right_Elbow", "RightLowerArm" }),
			("wrist_l", new[] { "Left_Wrist", "LeftHand" }),
			("wrist_r", new[] { "Right_Wrist", "RightHand" }),
			("index_tip_l", new[] { "Left_Index_03", "Left_Index_02", "Left_Index_01" }),
			("index_tip_r", new[] { "Right_Index_03", "Right_Index_02", "Right_Index_01" }),
			("knee_l", new[] { "Left_Knee", "LeftLowerLeg" }),
			("knee_r", new[] { "Right_Knee", "RightLowerLeg" }),
			("ankle_l", new[] { "Left_Ankle", "LeftFoot" }),
			("ankle_r", new[] { "Right_Ankle", "RightFoot" }),
			("toe_l", new[] { "Left_Toe", "LeftToes" }),
			("toe_r", new[] { "Right_Toe", "RightToes" })
		};

		private static readonly string[] MouthShapeNames =
		{
			"BS_mouth.mouth_a", "BS_mouth.mouth_i", "BS_mouth.mouth_u", "BS_mouth.mouth_e", "BS_mouth.mouth_o",
			"BS_mouth.mouth_a2", "BS_mouth.mouth_i2", "BS_mouth.mouth_u2", "BS_mouth.mouth_e2", "BS_mouth.mouth_o2",
			"BS_mouth.mouth_shout", "BS_mouth.mouth_spread", "BS_mouth.mouth_odoroki"
		};

		private static readonly string[] LeftEyeCloseNames = { "BS_eye.eye_close_L", "BS_eye.eye_wink_L", "BS_eye.eye_close" };
		private static readonly string[] RightEyeCloseNames = { "BS_eye.eye_close_R", "BS_eye.eye_wink_R", "BS_eye.eye_close" };

		private sealed class CachedRig
		{
			public readonly Dictionary<string, Transform> Bones = new Dictionary<string, Transform>(20, StringComparer.Ordinal);
			public SkinnedMeshRenderer FaceSmr;
			public int[] MouthIndices = Array.Empty<int>();
			public int[] LeftEyeCloseIndices = Array.Empty<int>();
			public int[] RightEyeCloseIndices = Array.Empty<int>();
		}

		private readonly Dictionary<int, CachedRig> rigCache = new Dictionary<int, CachedRig>();

		public void Clear() => rigCache.Clear();

		private CachedRig GetRig(CharacterModel ch)
		{
			int id = ch.GetInstanceID();
			if (rigCache.TryGetValue(id, out CachedRig cached)) return cached;

			cached = new CachedRig();
			var byName = new Dictionary<string, Transform>(128, StringComparer.OrdinalIgnoreCase);
			if (ch.BodyRenderer?.bones != null)
			{
				foreach (Transform b in ch.BodyRenderer.bones)
					if (b != null && !byName.ContainsKey(b.name)) byName[b.name] = b;
			}
			foreach (Transform tr in ch.GetComponentsInChildren<Transform>(true))
				if (tr != null && !byName.ContainsKey(tr.name)) byName[tr.name] = tr;

			foreach (var (key, candidates) in BoneCandidates)
			{
				Transform found = null;
				for (int i = 0; i < candidates.Length; i++)
					if (byName.TryGetValue(candidates[i], out found) && found != null) break;
				if (found == null && key == "head" && ch.HeadJoint != null) found = ch.HeadJoint.transform;
				if (found == null && key == "hip" && ch.Hip != null) found = ch.Hip.transform;
				cached.Bones[key] = found;
			}

			SkinnedMeshRenderer face = ch.FaceRenderer;
			if (face != null && face.sharedMesh != null)
			{
				cached.FaceSmr = face;
				Mesh mesh = face.sharedMesh;
				cached.MouthIndices = ResolveShapeIndices(mesh, MouthShapeNames);
				cached.LeftEyeCloseIndices = ResolveShapeIndices(mesh, LeftEyeCloseNames);
				cached.RightEyeCloseIndices = ResolveShapeIndices(mesh, RightEyeCloseNames);
			}
			rigCache[id] = cached;
			return cached;
		}

		private static int[] ResolveShapeIndices(Mesh mesh, string[] names)
		{
			var list = new List<int>(names.Length);
			for (int i = 0; i < names.Length; i++)
			{
				int idx = mesh.GetBlendShapeIndex(names[i]);
				if (idx >= 0 && !list.Contains(idx)) list.Add(idx);
			}
			return list.ToArray();
		}

		/// <summary>
		/// Computes bone-axis-independent anatomical vectors and horizontal virtual eye anchors in Unity left-handed world space.
		/// </summary>
		public static void ComputeAnatomicalFrame(
			Vector3? headPos, Vector3? chestPos, Vector3? hipPos, Vector3? shoulderLPos, Vector3? shoulderRPos,
			Vector3? headForwardHint, Vector3 fallbackUp, Vector3 fallbackForward, float headScale,
			out Vector3 bodyUp, out Vector3 chestForward, out Vector3? faceForward, out Vector3? eyeL, out Vector3? eyeR)
		{
			if (chestPos.HasValue && hipPos.HasValue && (chestPos.Value - hipPos.Value).sqrMagnitude > 1e-6f)
				bodyUp = (chestPos.Value - hipPos.Value).normalized;
			else if (headPos.HasValue && hipPos.HasValue && (headPos.Value - hipPos.Value).sqrMagnitude > 1e-6f)
				bodyUp = (headPos.Value - hipPos.Value).normalized;
			else
				bodyUp = fallbackUp.sqrMagnitude > 1e-6f ? fallbackUp.normalized : Vector3.up;

			faceForward = headForwardHint.HasValue && headForwardHint.Value.sqrMagnitude > 1e-6f
				? (Vector3?)headForwardHint.Value.normalized : null;

			Vector3? resolvedChest = null;
			if (shoulderLPos.HasValue && shoulderRPos.HasValue)
			{
				Vector3 sv = shoulderRPos.Value - shoulderLPos.Value;
				sv -= bodyUp * Vector3.Dot(sv, bodyUp);
				if (sv.sqrMagnitude > 1e-6f)
				{
					Vector3 fwd = Vector3.Cross(sv.normalized, bodyUp);
					if (fwd.sqrMagnitude > 1e-6f) resolvedChest = fwd.normalized;
				}
			}
			if (resolvedChest.HasValue)
			{
				chestForward = resolvedChest.Value;
			}
			else
			{
				Vector3 hint = faceForward ?? (fallbackForward.sqrMagnitude > 1e-6f ? fallbackForward.normalized : Vector3.forward);
				Vector3 proj = hint - bodyUp * Vector3.Dot(hint, bodyUp);
				chestForward = proj.sqrMagnitude > 1e-6f ? proj.normalized : hint.normalized;
			}

			if (headPos.HasValue)
			{
				Vector3 hf = faceForward ?? chestForward;
				Vector3 hu = bodyUp - hf * Vector3.Dot(bodyUp, hf);
				if (hu.sqrMagnitude < 1e-6f) hu = Vector3.up - hf * Vector3.Dot(Vector3.up, hf);
				if (hu.sqrMagnitude < 1e-6f) hu = Vector3.forward - hf * Vector3.Dot(Vector3.forward, hf);
				Vector3 headUp = hu.normalized;
				Vector3 headRight = Vector3.Cross(headUp, hf).normalized;
				float s = Mathf.Clamp(headScale > 0.01f ? headScale : 1f, 0.5f, 2f);
				eyeL = headPos.Value + (hf * 0.075f + headUp * 0.030f - headRight * 0.032f) * s;
				eyeR = headPos.Value + (hf * 0.075f + headUp * 0.030f + headRight * 0.032f) * s;
			}
			else { eyeL = eyeR = null; }
		}

		public ReSekaiPoseActorSample Sample(IReSekaiPlayer player, int zeroBasedIndex, long absTimeMs, Func<int, string> characterNameLookup)
		{
			bool validIdx = zeroBasedIndex >= 0 && zeroBasedIndex < player.CharacterCount;
			CharacterModel model = validIdx ? player.ModelToFollow(zeroBasedIndex) : null;
			CharacterModel shownModel = validIdx ? player.GetShownCharacterAtIndex(zeroBasedIndex) : null;
			int charId = validIdx ? player.CharacterDataIdOf(zeroBasedIndex) : 0;

			var sample = new ReSekaiPoseActorSample
			{
				Slot = zeroBasedIndex + 1,
				CharacterId = charId,
				Name = charId > 0 ? characterNameLookup?.Invoke(charId) : null,
				Active = model != null && model.gameObject.activeInHierarchy,
				Shown = shownModel != null && ReSekaiStageMap.IsShown(shownModel)
			};

			if (sample.Active)
			{
				CachedRig rig = GetRig(model);
				foreach (var (key, _) in BoneCandidates)
				{
					Transform bone = rig.Bones.TryGetValue(key, out Transform b) ? b : null;
					sample.Joints[key] = bone != null ? (Vector3?)bone.position : null;
				}

				Transform headTr = model.HeadTransform != null ? model.HeadTransform : (rig.Bones.TryGetValue("head", out Transform hb) ? hb : null);
				Vector3? headPos = model.HeadJoint != null ? (Vector3?)model.HeadJoint.transform.position
					: headTr != null ? (Vector3?)headTr.position
					: (sample.Joints.TryGetValue("head", out Vector3? jh) ? jh : null);
				Vector3? headFwd = headTr != null && headTr.forward.sqrMagnitude > 1e-6f ? (Vector3?)headTr.forward.normalized : null;
				float headScale = 1f;
				if (headTr != null)
				{
					Vector3 ls = headTr.lossyScale;
					headScale = (Mathf.Abs(ls.x) + Mathf.Abs(ls.y) + Mathf.Abs(ls.z)) / 3f;
				}

				ComputeAnatomicalFrame(
					headPos,
					sample.Joints.TryGetValue("chest", out Vector3? jc) ? jc : null,
					sample.Joints.TryGetValue("hip", out Vector3? jhip) ? jhip : null,
					sample.Joints.TryGetValue("shoulder_l", out Vector3? jsl) ? jsl : null,
					sample.Joints.TryGetValue("shoulder_r", out Vector3? jsr) ? jsr : null,
					headFwd, model.transform.up, model.transform.forward, headScale,
					out Vector3 bodyUp, out Vector3 chestForward, out Vector3? faceForward, out Vector3? eyeL, out Vector3? eyeR);

				sample.BodyUp = bodyUp;
				sample.ChestForward = chestForward;
				sample.FaceForward = faceForward;
				sample.Joints["eye_l"] = eyeL;
				sample.Joints["eye_r"] = eyeR;

				if (rig.FaceSmr != null)
				{
					if (rig.LeftEyeCloseIndices.Length > 0) sample.EyeOpenL = Mathf.Clamp01(1f - MaxWeightNormalized(rig.FaceSmr, rig.LeftEyeCloseIndices));
					if (rig.RightEyeCloseIndices.Length > 0) sample.EyeOpenR = Mathf.Clamp01(1f - MaxWeightNormalized(rig.FaceSmr, rig.RightEyeCloseIndices));
					if (rig.MouthIndices.Length > 0) sample.MouthActivity = MaxWeightNormalized(rig.FaceSmr, rig.MouthIndices);
				}
			}
			else
			{
				foreach (string jName in Performance19JointNames) sample.Joints[jName] = null;
			}

			if (validIdx && player is IReSekaiPoseProvider provider) provider.TrySupplementActor(zeroBasedIndex, absTimeMs, sample);
			return sample;
		}

		private static float MaxWeightNormalized(SkinnedMeshRenderer smr, int[] indices)
		{
			float maxW = 0f;
			for (int i = 0; i < indices.Length; i++)
			{
				float w = smr.GetBlendShapeWeight(indices[i]);
				if (w > maxW) maxW = w;
			}
			return Mathf.Clamp01(maxW / 100f);
		}

		private static JArray RoundVec(Vector3 v) => new JArray(Math.Round(v.x, 4), Math.Round(v.y, 4), Math.Round(v.z, 4));
		private static JToken VecOrNull(Vector3? v) => v.HasValue ? (JToken)RoundVec(v.Value) : JValue.CreateNull();

		public static JObject SerializeActor(ReSekaiPoseActorSample s)
		{
			var jointsObj = new JObject();
			for (int i = 0; i < Performance19JointNames.Length; i++)
			{
				string key = Performance19JointNames[i];
				jointsObj[key] = s.Joints.TryGetValue(key, out Vector3? val) && val.HasValue ? (JToken)RoundVec(val.Value) : JValue.CreateNull();
			}
			var o = new JObject
			{
				["n"] = s.Slot,
				["character_id"] = s.CharacterId,
				["name"] = s.Name != null ? (JToken)s.Name : JValue.CreateNull(),
				["active"] = s.Active,
				["shown"] = s.Shown,
				["joints_m"] = jointsObj,
				["face_forward"] = VecOrNull(s.FaceForward),
				["chest_forward"] = VecOrNull(s.ChestForward),
				["body_up"] = VecOrNull(s.BodyUp),
				["eye_l_open"] = s.EyeOpenL.HasValue ? (JToken)Math.Round(s.EyeOpenL.Value, 4) : JValue.CreateNull(),
				["eye_r_open"] = s.EyeOpenR.HasValue ? (JToken)Math.Round(s.EyeOpenR.Value, 4) : JValue.CreateNull(),
				["mouth_activity"] = s.MouthActivity.HasValue ? (JToken)Math.Round(s.MouthActivity.Value, 4) : JValue.CreateNull()
			};
			if (s.PropAnchors != null && s.PropAnchors.Count > 0)
			{
				var props = new JObject();
				foreach (var kv in s.PropAnchors) props[kv.Key] = RoundVec(kv.Value);
				o["prop_anchors_m"] = props;
			}
			return o;
		}
	}

	/// <summary>
	/// Render-free fixed-step sequential pose &amp; stage-event JSONL exporter. Disables <see cref="Camera.enabled"/>
	/// during stepping and restores all engine state unconditionally on finish, cancel, or failure.
	/// </summary>
	public sealed class ReSekaiPoseExporter : MonoBehaviour
	{
		public static readonly int[] SupportedRatesHz = { 4, 12, 15, 30, 60 };
		private const double PrerollSec = 1.0;

		public sealed class ExportRequest
		{
			public long StartAbsMs;
			public long EndAbsMs;
			public int RateHz = 15;
			public int[] SlotsZeroBased; // null = all
			public bool IncludeStageEvents = true;
			public string AudioCacheId;
			public string OutputDirectory;
		}

		private static readonly Dictionary<IReSekaiPlayer, ReSekaiPoseExporter> activeExporters = new Dictionary<IReSekaiPlayer, ReSekaiPoseExporter>();

		public static bool IsBusyFor(IReSekaiPlayer p) => p != null && activeExporters.ContainsKey(p);

		/// <summary>The export running on this player, or null.</summary>
		public static ReSekaiPoseExporter ActiveFor(IReSekaiPlayer p) =>
			p != null && activeExporters.TryGetValue(p, out ReSekaiPoseExporter exporter) && exporter != null ? exporter : null;

		public static void AbortFor(IReSekaiPlayer p, string reason)
		{
			ActiveFor(p)?.Abort(reason);
		}

		private IReSekaiPlayer player;
		private Func<int, string> characterNameLookup;
		private readonly ReSekaiCharacterRigSampler rigSampler = new ReSekaiCharacterRigSampler();
		private readonly Dictionary<MotionController, string> lipSyncKeys = new Dictionary<MotionController, string>();
		private readonly List<(Camera cam, bool wasEnabled)> disabledCameras = new List<(Camera, bool)>();
		private ReSekaiLipSyncTrack lipSync;
		private Coroutine activeRoutine;
		private IEnumerator activeBody;
		private bool cancelRequested;
		private bool stateSaved;
		private long savedTimeMs;
		private bool savedPaused;
		private float savedSpeed = 1f;
		private bool cameraStateSaved;
		private ReSekaiFreeCamera.CameraSnapshot savedCameraState;
		private bool ownedLipSyncFilter;
		private bool ownedExternalStep;
		private double simBaseSec;
		private int simStep;
		private Stopwatch wallWatch;
		private long lastWallMs;

		public bool IsBusy => State == "running";
		public string State { get; private set; } = "idle";
		public string ExportId { get; private set; } = string.Empty;
		public string SourceId { get; private set; } = string.Empty;
		public string OutputPath { get; private set; } = string.Empty;
		public string EventsPath { get; private set; } = string.Empty;
		public string ManifestPath { get; private set; } = string.Empty;
		public int FramesWritten { get; private set; }
		public int TotalTargetFrames { get; private set; }
		public int StageEventsCount { get; private set; }
		public bool? BeatsAvailable { get; private set; }
		public long StartRelMs { get; private set; }
		public long EndRelMs { get; private set; }
		public int RateHz { get; private set; }
		public long BytesWritten { get; private set; }
		public long WallMs => wallWatch != null ? wallWatch.ElapsedMilliseconds : lastWallMs;
		public string LastError { get; private set; } = string.Empty;
		public float Progress => TotalTargetFrames > 0 ? Mathf.Clamp01((float)FramesWritten / TotalTargetFrames) : 0f;

		public static bool IsValidRateHz(int rateHz) => Array.IndexOf(SupportedRatesHz, rateHz) >= 0;

		public static int CountGridSamples(long startAbsMs, long endAbsMs, int rateHz)
		{
			long spanMs = endAbsMs - startAbsMs;
			return (spanMs <= 0L || rateHz <= 0) ? 0 : (int)((spanMs * rateHz - 1L) / 1000L + 1L);
		}

		public static void ComputeSampleTime(long startRelMs, int sampleIndex, int rateHz, out long requestedRelMs, out double exactRelMs)
		{
			long num = (long)sampleIndex * 1000L;
			requestedRelMs = startRelMs + (num / rateHz);
			exactRelMs = Math.Round(startRelMs + (double)num / rateHz, 3);
		}

		public static bool OverlapsHalfOpen(long aStart, long aEnd, long bStart, long bEnd) => aEnd > bStart && aStart < bEnd;

		public static long ConvertTimelineClipTimeMs(long stateStartAbsMs, double clipSec, float musicVideoStartTimeSec) =>
			stateStartAbsMs + (long)Math.Round((clipSec - musicVideoStartTimeSec) * 1000.0);

		public void StartExport(IReSekaiPlayer targetPlayer, ExportRequest req, Func<int, string> nameLookup)
		{
			if (IsBusy) throw new ReSekaiRemote.ReSekaiApiException(409, "EXPORTER_BUSY", "已有姿态导出任务正在运行（可先 export_poses action=cancel）");
			if (targetPlayer == null || targetPlayer.Phase != ReSekaiPlayerPhase.Ready)
				throw new ReSekaiRemote.ReSekaiApiException(409, "NOT_READY", "演出尚未就绪");
			if (targetPlayer.IsRecorderBusy)
				throw new ReSekaiRemote.ReSekaiApiException(409, "RECORDER_BUSY", "正在录制，不能同时导出姿态");
			if (ReSekaiContactSheet.IsBusyFor(targetPlayer))
				throw new ReSekaiRemote.ReSekaiApiException(409, "CONTACT_SHEET_BUSY", "正在生成多机位拼图，不能同时导出姿态");

			player = targetPlayer;
			characterNameLookup = nameLookup;
			cancelRequested = false;
			rigSampler.Clear();
			lipSyncKeys.Clear();
			lipSync = null;

			if (!string.IsNullOrEmpty(req.AudioCacheId))
			{
				if (!ReSekaiAudioCache.TryLoadCache(req.AudioCacheId, out ReSekaiAudioCache.AudioCacheMeta meta, out _, out ReSekaiLipSyncTrack loadedLip))
					throw new ReSekaiRemote.ReSekaiApiException(404, "AUDIO_CACHE_NOT_FOUND", $"音频/口型缓存不存在：{req.AudioCacheId}");
				if (!ReSekaiAudioCache.ValidateForReuse(meta, ReSekaiCameraContext.SourceIdOf(player), ReSekaiAudioCache.CurrentSpatialAudioMode(),
					req.StartAbsMs - player.Clock.StartMs, req.EndAbsMs - player.Clock.StartMs, out string reason))
				{
					throw new ReSekaiRemote.ReSekaiApiException(409, "AUDIO_CACHE_MISMATCH", reason);
				}
				lipSync = loadedLip;
			}

			ExportId = $"pose-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N").Substring(0, 6)}";
			SourceId = ReSekaiCameraContext.SourceIdOf(player);
			StartRelMs = req.StartAbsMs - player.Clock.StartMs;
			EndRelMs = req.EndAbsMs - player.Clock.StartMs;
			RateHz = req.RateHz;

			bool useCacheDir = string.IsNullOrWhiteSpace(req.OutputDirectory);
			string root = useCacheDir
				? ReSekaiPaths.CameraCacheSubdir("poses", ExportId)
				: Path.Combine(req.OutputDirectory, ExportId);
			Directory.CreateDirectory(root);
			if (useCacheDir) ReSekaiCache.KeepNewest(ReSekaiPaths.CameraCacheSubdir("poses"), 16, current: root, folders: true);

			OutputPath = Path.Combine(root, "poses.jsonl");
			EventsPath = req.IncludeStageEvents ? Path.Combine(root, "events.jsonl") : string.Empty;
			ManifestPath = Path.Combine(root, "manifest.json");
			FramesWritten = StageEventsCount = 0;
			BeatsAvailable = null;
			BytesWritten = lastWallMs = 0L;
			LastError = string.Empty;
			TotalTargetFrames = CountGridSamples(req.StartAbsMs, req.EndAbsMs, req.RateHz);

			State = "running";
			activeExporters[player] = this;
			wallWatch = Stopwatch.StartNew();
			activeBody = RunExport(req);
			activeRoutine = StartCoroutine(Drive(activeBody));
		}

		public void Cancel() { if (IsBusy) cancelRequested = true; }

		public void Abort(string reason)
		{
			if (!IsBusy) return;
			if (activeRoutine != null) { StopCoroutine(activeRoutine); activeRoutine = null; }
			DisposeActiveBody();
			Finish("failed", "已中断：" + reason);
		}

		private void DisposeActiveBody()
		{
			IEnumerator body = activeBody;
			activeBody = null;
			if (body == null) return;
			try { (body as IDisposable)?.Dispose(); } catch (Exception ex) { Debug.LogException(ex); }
		}

		private void OnDestroy() { if (IsBusy) Abort("组件销毁"); }

		public JObject DescribeStatus() => new JObject
		{
			["state"] = State,
			["busy"] = IsBusy,
			["export_id"] = string.IsNullOrEmpty(ExportId) ? JValue.CreateNull() : (JToken)ExportId,
			["source_id"] = string.IsNullOrEmpty(SourceId) ? JValue.CreateNull() : (JToken)SourceId,
			["path"] = string.IsNullOrEmpty(OutputPath) ? JValue.CreateNull() : (JToken)OutputPath,
			["stage_events_path"] = string.IsNullOrEmpty(EventsPath) ? JValue.CreateNull() : (JToken)EventsPath,
			["manifest_path"] = string.IsNullOrEmpty(ManifestPath) ? JValue.CreateNull() : (JToken)ManifestPath,
			["format"] = "jsonl",
			["bytes"] = BytesWritten,
			["frames_written"] = FramesWritten,
			["total_frames"] = TotalTargetFrames,
			["progress"] = Math.Round(Progress, 4),
			["time_range_ms"] = new JArray(StartRelMs, EndRelMs),
			["rate_hz"] = RateHz,
			["stage_events_count"] = StageEventsCount,
			["beats_available"] = BeatsAvailable.HasValue ? (JToken)BeatsAvailable.Value : JValue.CreateNull(),
			["wall_ms"] = WallMs,
			["error"] = string.IsNullOrEmpty(LastError) ? JValue.CreateNull() : (JToken)LastError
		};

		private IEnumerator Drive(IEnumerator body)
		{
			try
			{
				while (true)
				{
					object current;
					try { if (!body.MoveNext()) break; current = body.Current; }
					catch (Exception ex) { Debug.LogException(ex); Finish("failed", ex.Message); yield break; }
					yield return current;
				}
			}
			finally
			{
				if (ReferenceEquals(activeBody, body)) activeBody = null;
				(body as IDisposable)?.Dispose();
			}
		}

		private void WriteEvents(StreamWriter writer, List<ReSekaiStageEvent> events)
		{
			if (writer == null || events == null) return;
			for (int i = 0; i < events.Count; i++)
			{
				writer.WriteLine(events[i].ToJson().ToString(Formatting.None));
				StageEventsCount++;
			}
		}

		private void ReleaseExternalStep()
		{
			if (!ownedExternalStep) return;
			if (player?.Recorder != null && player.Recorder.ExternalSimulationStep == AdvanceSimulationStep)
				player.Recorder.ExternalSimulationStep = null;
			if (player?.Clock != null && player.Clock.IsFixedStep)
				player.Clock.EndFixedStep();
			ownedExternalStep = false;
		}

		private IEnumerator RunExport(ExportRequest req)
		{
			savedTimeMs = player.Clock.CurrentTimeMs;
			savedPaused = player.Clock.IsPaused;
			savedSpeed = player.Clock.PlaybackSpeed;
			stateSaved = true;
			cameraStateSaved = player.FreeCamera != null;
			if (cameraStateSaved) savedCameraState = player.FreeCamera.CaptureState();
			ownedLipSyncFilter = ownedExternalStep = false;

			long clockStartMs = player.Clock.StartMs;
			bool hasLipSync = lipSync != null && lipSync.HasData;
			string lipSyncSource = hasLipSync ? "lip_sync_cache" : "timeline_only";

			var staticEvents = new List<ReSekaiStageEvent>();
			bool beatsAvail = false;
			if (req.IncludeStageEvents)
			{
				if (player is IReSekaiStageEventProvider ep)
					ep.CollectStaticEvents(req.StartAbsMs, req.EndAbsMs, clockStartMs, staticEvents, out beatsAvail);
				else
					CollectDefaultChapterEvents(player, req.StartAbsMs, req.EndAbsMs, clockStartMs, staticEvents);
				BeatsAvailable = beatsAvail;
			}

			DisableRenderCameras();
			if (hasLipSync)
			{
				MotionController.LipSyncRmsFilter = ReplayLipSync;
				ownedLipSyncFilter = true;
			}

			var frameEvents = new List<ReSekaiStageEvent>();
			int[] explicitSlots = (req.SlotsZeroBased != null && req.SlotsZeroBased.Length > 0) ? req.SlotsZeroBased : null;
			var utf8NoBom = new UTF8Encoding(false);

			using (var poseWriter = new StreamWriter(OutputPath, false, utf8NoBom, 65536))
			using (var eventWriter = req.IncludeStageEvents ? new StreamWriter(EventsPath, false, utf8NoBom, 16384) : null)
			{
				poseWriter.WriteLine(BuildHeaderJson(ExportId, SourceId, StartRelMs, EndRelMs, RateHz, lipSyncSource,
					req.IncludeStageEvents ? (bool?)beatsAvail : null, ReSekaiCameraContext.StageBasisOf(player)).ToString(Formatting.None));
				WriteEvents(eventWriter, staticEvents);

				int stride = Math.Max(1, ReSekaiClock.SimulationFps / req.RateHz);
				double startSec = req.StartAbsMs / 1000.0;
				double prerollStartSec = ReSekaiCameraContext.ComputePrerollStart(player, req.StartAbsMs, PrerollSec);
				int prerollSteps = Math.Max(0, (int)Math.Round((startSec - prerollStartSec) * ReSekaiClock.SimulationFps));
				simBaseSec = startSec - prerollSteps * ReSekaiClock.SimulationStepSec;
				simStep = 0;

				player.SetPaused(false);
				player.SetSpeed(1f);
				player.Recorder.ExternalSimulationStep = AdvanceSimulationStep;
				ownedExternalStep = true;
				player.RefreshAudioMute();
				if (!player.SeekInternal((long)Math.Round(simBaseSec * 1000.0), false))
					throw new InvalidOperationException("姿态导出无法跳到起点");
				player.Clock.BeginFixedStep();

				var endOfFrame = new WaitForEndOfFrame();
				simStep = 0;
				yield return endOfFrame;
				simStep = 0;

				long startRelMs = req.StartAbsMs - clockStartMs;
				while (FramesWritten < TotalTargetFrames && !cancelRequested)
				{
					yield return endOfFrame;
					if (player == null || player.Phase != ReSekaiPlayerPhase.Ready) throw new InvalidOperationException("演出已退出");
					int rendered = simStep - 1 - prerollSteps;
					if (rendered < 0 || rendered % stride != 0) continue;
					int sampleIdx = rendered / stride;
					if (sampleIdx >= TotalTargetFrames) break;
					ComputeSampleTime(startRelMs, sampleIdx, req.RateHz, out long requestedRelMs, out double exactRelMs);
					WriteSampleLine(poseWriter, eventWriter, frameEvents, FramesWritten, requestedRelMs, exactRelMs, clockStartMs, explicitSlots);
					FramesWritten++;
				}

				if (eventWriter != null && player is IReSekaiStageEventProvider finalEp)
				{
					frameEvents.Clear();
					finalEp.FinalizeEvents(req.StartAbsMs, req.EndAbsMs, clockStartMs, frameEvents, out beatsAvail);
					BeatsAvailable = beatsAvail;
					WriteEvents(eventWriter, frameEvents);
				}

				poseWriter.WriteLine(new JObject
				{
					["kind"] = "footer",
					["frames_written"] = FramesWritten,
					["stage_events_count"] = StageEventsCount,
					["beats_available"] = req.IncludeStageEvents ? (JToken)beatsAvail : JValue.CreateNull()
				}.ToString(Formatting.None));
				poseWriter.Flush();
				eventWriter?.Flush();
			}

			BytesWritten = File.Exists(OutputPath) ? new FileInfo(OutputPath).Length : 0L;
			Finish(cancelRequested ? "cancelled" : "complete", string.Empty);
		}

		private void AdvanceSimulationStep()
		{
			player.Clock.SetTimeSec(simBaseSec + simStep * ReSekaiClock.SimulationStepSec);
			simStep++;
		}

		private void WriteSampleLine(StreamWriter poseWriter, StreamWriter eventWriter, List<ReSekaiStageEvent> frameEvents,
			int frameIndex, long requestedRelMs, double exactRelMs, long clockStartMs, int[] explicitSlots)
		{
			long actualAbsMs = player.Clock.CurrentTimeMs;
			string status = player is IReSekaiPoseProvider pp ? (pp.GetFrameSampleStatus(actualAbsMs) ?? "ok") : "ok";
			var actorsArr = new JArray();
			if (explicitSlots != null)
			{
				for (int i = 0; i < explicitSlots.Length; i++)
					actorsArr.Add(ReSekaiCharacterRigSampler.SerializeActor(rigSampler.Sample(player, explicitSlots[i], actualAbsMs, characterNameLookup)));
			}
			else
			{
				int count = player.CharacterCount;
				for (int i = 0; i < count; i++)
					actorsArr.Add(ReSekaiCharacterRigSampler.SerializeActor(rigSampler.Sample(player, i, actualAbsMs, characterNameLookup)));
			}

			poseWriter.WriteLine(new JObject
			{
				["kind"] = "frame",
				["frame_index"] = frameIndex,
				["requested_ms"] = requestedRelMs,
				["exact_ms"] = exactRelMs,
				["actual_ms"] = actualAbsMs - clockStartMs,
				["sample_status"] = status,
				["actors"] = status == "missing_pose" ? (JToken)JValue.CreateNull() : actorsArr
			}.ToString(Formatting.None));

			if (eventWriter != null && player is IReSekaiStageEventProvider ep)
			{
				frameEvents.Clear();
				ep.SampleFrameEvents(actualAbsMs, clockStartMs, frameEvents);
				WriteEvents(eventWriter, frameEvents);
			}
		}

		private void DisableRenderCameras()
		{
			disabledCameras.Clear();
			Camera main = player?.MainCamera;
			if (main != null && main.enabled) { disabledCameras.Add((main, true)); main.enabled = false; }
			foreach (Camera cam in Camera.allCameras)
			{
				if (cam != null && cam != main && cam.enabled && cam.targetTexture != null)
				{
					disabledCameras.Add((cam, true));
					cam.enabled = false;
				}
			}
		}

		private void RestoreRenderCameras()
		{
			for (int i = 0; i < disabledCameras.Count; i++)
				if (disabledCameras[i].cam != null) disabledCameras[i].cam.enabled = disabledCameras[i].wasEnabled;
			disabledCameras.Clear();
		}

		private void Finish(string finalState, string error)
		{
			if (wallWatch != null) { wallWatch.Stop(); lastWallMs = wallWatch.ElapsedMilliseconds; wallWatch = null; }
			activeRoutine = null;
			DisposeActiveBody();
			string effectiveState = finalState;
			string effectiveError = error ?? string.Empty;
			try
			{
				if (ownedLipSyncFilter && MotionController.LipSyncRmsFilter == ReplayLipSync) MotionController.LipSyncRmsFilter = null;
				ownedLipSyncFilter = false;
				RestoreRenderCameras();
				ReleaseExternalStep();
				if (player != null && stateSaved && player.Phase == ReSekaiPlayerPhase.Ready)
				{
					stateSaved = false;
					player.SetSpeed(savedSpeed);
					player.RefreshAudioMute();
					player.SetPaused(savedPaused);
					if (!player.SeekInternal(savedTimeMs, !savedPaused))
					{
						Debug.LogWarning($"[ReSekaiPoseExporter] failed to restore playhead to {savedTimeMs} ms");
						if (effectiveState == "complete") effectiveError = $"导出完成但恢复原播放头失败（目标 {savedTimeMs} ms）";
					}
					if (cameraStateSaved && player.FreeCamera != null) player.FreeCamera.RestoreState(savedCameraState);
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				effectiveState = "failed";
				effectiveError = string.IsNullOrEmpty(effectiveError) ? ex.Message : effectiveError;
			}
			finally
			{
				if (player != null && activeExporters.TryGetValue(player, out ReSekaiPoseExporter cur) && ReferenceEquals(cur, this))
					activeExporters.Remove(player);
				stateSaved = cameraStateSaved = ownedLipSyncFilter = ownedExternalStep = false;
				lipSync = null;
				lipSyncKeys.Clear();
				State = effectiveState;
				LastError = effectiveError;
			}
			if (!string.IsNullOrEmpty(ManifestPath))
			{
				try
				{
					if (File.Exists(OutputPath)) BytesWritten = new FileInfo(OutputPath).Length;
					File.WriteAllText(ManifestPath, DescribeStatus().ToString(Formatting.Indented), new UTF8Encoding(false));
				}
				catch (Exception) { }
			}
		}

		private float? ReplayLipSync(MotionController motion, float? rms) =>
			lipSync != null && player != null ? lipSync.Sample(ReSekaiCameraContext.ResolveLipSyncKey(player, lipSyncKeys, motion), player.Clock.CurrentTimeSec) : null;

		public static JObject BuildHeaderJson(string exportId, string sourceId, long startRelMs, long endRelMs, int rateHz, string lipSyncSource, bool? beatsAvailable, ReSekaiStageBasis? stageBasis = null)
		{
			var header = new JObject
			{
				["kind"] = "header",
				["contract_version"] = ReSekaiCameraContext.ContractVersion,
				["export_id"] = exportId,
				["source_id"] = sourceId,
				["start_ms"] = startRelMs,
				["end_ms"] = endRelMs,
				["rate_hz"] = rateHz,
				["coordinate_space"] = "unity_world_m",
				["joints_schema"] = new JArray(ReSekaiCharacterRigSampler.Performance19JointNames.Cast<object>().ToArray()),
				["lip_sync_source"] = lipSyncSource,
				["beats_available"] = beatsAvailable.HasValue ? (JToken)beatsAvailable.Value : JValue.CreateNull()
			};
			if (stageBasis.HasValue) header["stage"] = ReSekaiCameraContext.SerializeStageBasis(stageBasis.Value);
			return header;
		}

		public static void CollectDefaultChapterEvents(IReSekaiPlayer p, long startAbsMs, long endAbsMs, long clockStartMs, List<ReSekaiStageEvent> output)
		{
			var chapters = p?.ReplayTimeline?.Chapters;
			if (chapters == null) return;
			for (int i = 0; i < chapters.Count; i++)
			{
				var ch = chapters[i];
				if (!OverlapsHalfOpen(ch.startMs, ch.endMs, startAbsMs, endAbsMs)) continue;
				output.Add(new ReSekaiStageEvent
				{
					Type = "chapter",
					StartRelMs = ch.startMs - clockStartMs,
					EndRelMs = ch.endMs - clockStartMs,
					Source = "timeline_chapters",
					Details = new JObject { ["index"] = i, ["label"] = ch.label, ["is_aux"] = ch.isWaitOrFinal }
				});
			}
		}
	}
}
