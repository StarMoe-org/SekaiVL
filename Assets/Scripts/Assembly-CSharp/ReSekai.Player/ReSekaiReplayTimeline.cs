using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;
using Sekai;

namespace ReSekai
{
	/// <summary>
	/// Camera keyframes and the chapter index of a Virtual Live.
	/// Every keyframe says how the camera arrives at it from the previous one (smooth, linear, eased or a hard cut),
	/// so a cut splits the path into independent shots. Edits are undoable; named copies ("schemes") sit next to the
	/// autosaved working file.
	/// </summary>
	public class ReSekaiReplayTimeline
	{
		/// <summary>How the camera travels from the previous keyframe to this one.</summary>
		public enum KeyEase
		{
			/// <summary>Spline through the neighbouring keyframes; speed stays continuous.</summary>
			Smooth,
			/// <summary>Constant speed.</summary>
			Linear,
			/// <summary>Starts and stops at rest.</summary>
			Ease,
			/// <summary>Hard cut: the previous shot holds its last pose, then the picture jumps here.</summary>
			Cut
		}

		/// <summary>Two keyframes closer than this are the same one (half a simulation step).</summary>
		public const long SameKeyframeMs = 8L;
		public const double FrameMs = 1000.0 / ReSekaiClock.SimulationFps;
		private const int MaxUndo = 100;

		[Serializable]
		public class CameraKeyframe
		{
			public long timeMs;
			public float px, py, pz;
			public float rx, ry, rz, rw;
			public float fov = 50f;
			public float roll = 0f;
			public int lockOnCharIndex = -1;
			/// <summary>Depth of field (ReSekaiLens); files without these have none.</summary>
			public float blur;
			public int focus;
			public float focusDistance = ReSekaiLens.DefaultDistance;
			/// <summary>Stored as a number (0 smooth, 1 linear, 2 ease, 3 cut); files without it are all smooth.</summary>
			public KeyEase ease = KeyEase.Smooth;

			[JsonIgnore]
			public Vector3 Position
			{
				get => new Vector3(px, py, pz);
				set { px = value.x; py = value.y; pz = value.z; }
			}

			[JsonIgnore]
			public Quaternion Rotation
			{
				get => new Quaternion(rx, ry, rz, rw);
				set { rx = value.x; ry = value.y; rz = value.z; rw = value.w; }
			}

			[JsonIgnore]
			public ReSekaiLens Lens
			{
				get => new ReSekaiLens { Blur = blur, Focus = focus, Distance = focusDistance };
				set { blur = value.Blur; focus = value.Focus; focusDistance = value.Distance; }
			}

			public CameraKeyframe Clone() => (CameraKeyframe)MemberwiseClone();

			public void CopyPoseFrom(CameraKeyframe other)
			{
				px = other.px; py = other.py; pz = other.pz;
				rx = other.rx; ry = other.ry; rz = other.rz; rw = other.rw;
				fov = other.fov;
				roll = other.roll;
				lockOnCharIndex = other.lockOnCharIndex;
				Lens = other.Lens;
			}
		}

		[Serializable]
		public class ReplayPresetFile
		{
			/// <summary>The virtual live or song (ContentId; the field names stay as SekaiVL's file format has them).</summary>
			public int virtualLiveId;
			public string virtualLiveName;
			public List<CameraKeyframe> keyframes = new List<CameraKeyframe>();
		}

		public class ChapterInfo
		{
			public int stateIndex;
			public string label;
			public long startMs;
			public long endMs;
			public bool isWaitOrFinal;
		}

		/// <summary>Disk load state of the working replay file (prevents silent overwrite of a corrupted or unsupported file).</summary>
		public enum TimelineLoadState
		{
			Missing,
			Loaded,
			LoadFailed
		}

		private readonly string instanceId = Guid.NewGuid().ToString("N").Substring(0, 12);
		private readonly List<List<CameraKeyframe>> undoStack = new List<List<CameraKeyframe>>();
		private readonly List<List<CameraKeyframe>> redoStack = new List<List<CameraKeyframe>>();
		private bool dragging;

		public List<CameraKeyframe> Keyframes { get; } = new List<CameraKeyframe>();
		/// <summary>Optional temporary read-only keyframe override (e.g. preview recording). Never persisted or pushed to undo.</summary>
		public IReadOnlyList<CameraKeyframe> EvaluationOverride { get; set; }
		public bool HasEvaluationOverride => EvaluationOverride != null;
		public int EvaluationKeyCount => (EvaluationOverride ?? Keyframes).Count;
		public bool HasEvaluationPath => EvaluationKeyCount >= 1;
		public List<ChapterInfo> Chapters { get; } = new List<ChapterInfo>();
		public bool PathPlaybackEnabled { get; set; }
		/// <summary>Goes up on every change of the keyframes.</summary>
		public int Revision { get; private set; }
		/// <summary>Opaque per-instance version token preventing ABA writes across live re-entries without server-side session state.</summary>
		public string VersionToken => $"{instanceId}:{Revision}";
		/// <summary>Tracks whether the working file on disk was missing, loaded cleanly, or failed to parse.</summary>
		public TimelineLoadState LoadState { get; private set; } = TimelineLoadState.Missing;
		public bool CanUndo => undoStack.Count > 0;
		public bool CanRedo => redoStack.Count > 0;
		/// <summary>True while an interactive UI drag is in progress (remote mutating edits must wait).</summary>
		public bool IsDragging => dragging;

		/// <summary>The content's chapters, made by the app (SekaiVL: one per setlist state, SekaiMV: the whole song).</summary>
		public void SetChapters(IEnumerable<ChapterInfo> chapters)
		{
			Chapters.Clear();
			Chapters.AddRange(chapters);
		}

		public long GetFirstMainContentStartMs()
		{
			var firstMain = Chapters.FirstOrDefault(c => !c.isWaitOrFinal);
			return firstMain != null ? firstMain.startMs : 0L;
		}

		public long GetLastMainContentEndMs()
		{
			var lastMain = Chapters.LastOrDefault(c => !c.isWaitOrFinal);
			return lastMain != null ? lastMain.endMs : (Chapters.Count > 0 ? Chapters[Chapters.Count - 1].endMs : 0L);
		}

		public ChapterInfo GetChapterAt(long timeMs)
		{
			ChapterInfo match = null;
			for (int i = 0; i < Chapters.Count; i++)
			{
				if (timeMs >= Chapters[i].startMs) match = Chapters[i];
			}
			return match;
		}

		// ------------------------------------------------------------------ editing

		/// <summary>Snapshot for undo. Every public edit calls it; a drag calls it once at the start.</summary>
		private void RecordUndo()
		{
			undoStack.Add(CloneKeys(Keyframes));
			if (undoStack.Count > MaxUndo) undoStack.RemoveAt(0);
			redoStack.Clear();
		}

		private void Changed()
		{
			SortKeyframes();
			Revision++;
		}

		public static List<CameraKeyframe> CloneKeyframeList(IEnumerable<CameraKeyframe> source) => source.Select(k => k.Clone()).ToList();

		private static List<CameraKeyframe> CloneKeys(List<CameraKeyframe> source) => CloneKeyframeList(source);

		public bool Undo() => Swap(undoStack, redoStack);

		public bool Redo() => Swap(redoStack, undoStack);

		private bool Swap(List<List<CameraKeyframe>> from, List<List<CameraKeyframe>> to)
		{
			if (from.Count == 0 || dragging) return false;
			to.Add(CloneKeys(Keyframes));
			List<CameraKeyframe> restored = from[from.Count - 1];
			from.RemoveAt(from.Count - 1);
			Keyframes.Clear();
			Keyframes.AddRange(restored);
			Changed();
			return true;
		}

		public CameraKeyframe FindAt(long timeMs)
		{
			for (int i = 0; i < Keyframes.Count; i++)
			{
				if (Math.Abs(Keyframes[i].timeMs - timeMs) <= SameKeyframeMs) return Keyframes[i];
			}
			return null;
		}

		/// <summary>Adds a keyframe, or updates the pose of the one already on this frame (keeping how it is reached).</summary>
		public CameraKeyframe AddOrUpdateKeyframe(long timeMs, Vector3 pos, Quaternion rot, float fov, float roll, int lockOnIdx, ReSekaiLens lens)
		{
			RecordUndo();
			CameraKeyframe kf = FindAt(timeMs);
			if (kf == null)
			{
				kf = new CameraKeyframe { timeMs = timeMs };
				Keyframes.Add(kf);
			}
			kf.Position = pos;
			kf.Rotation = rot;
			kf.fov = fov;
			kf.roll = roll;
			kf.lockOnCharIndex = lockOnIdx;
			kf.Lens = lens;
			Changed();
			return kf;
		}

		public void RemoveKeyframeAt(int index)
		{
			if (index < 0 || index >= Keyframes.Count) return;
			RecordUndo();
			Keyframes.RemoveAt(index);
			Changed();
		}

		public void RemoveKeyframe(CameraKeyframe kf) => RemoveKeyframeAt(Keyframes.IndexOf(kf));

		/// <summary>Replaces every keyframe in one undoable step. The list must be sorted, one keyframe per frame.</summary>
		public void ReplaceKeyframes(IEnumerable<CameraKeyframe> keys)
		{
			RecordUndo();
			Keyframes.Clear();
			Keyframes.AddRange(keys);
			LoadState = TimelineLoadState.Loaded;
			Changed();
		}

		public void ClearKeyframes()
		{
			if (Keyframes.Count == 0)
			{
				if (LoadState != TimelineLoadState.Loaded)
				{
					LoadState = TimelineLoadState.Loaded;
					Changed();
				}
				return;
			}
			RecordUndo();
			Keyframes.Clear();
			LoadState = TimelineLoadState.Loaded;
			Changed();
		}

		public void SetEase(CameraKeyframe kf, KeyEase ease)
		{
			if (kf == null || kf.ease == ease || !Keyframes.Contains(kf)) return;
			RecordUndo();
			kf.ease = ease;
			Changed();
		}

		public void SetLockOn(CameraKeyframe kf, int lockOnIdx)
		{
			if (kf == null || kf.lockOnCharIndex == lockOnIdx || !Keyframes.Contains(kf)) return;
			RecordUndo();
			kf.lockOnCharIndex = lockOnIdx;
			Changed();
		}

		/// <summary>True when <paramref name="kf"/> can sit at <paramref name="timeMs"/> without colliding with another keyframe.</summary>
		public bool CanMoveKeyframe(CameraKeyframe kf, long timeMs)
		{
			if (kf == null || !Keyframes.Contains(kf)) return false;
			if (kf.timeMs == timeMs) return true;
			return !Keyframes.Any(k => k != kf && Math.Abs(k.timeMs - timeMs) <= SameKeyframeMs);
		}

		/// <summary>False when another keyframe already sits on that frame.</summary>
		public bool MoveKeyframe(CameraKeyframe kf, long timeMs)
		{
			if (kf == null || !Keyframes.Contains(kf) || kf.timeMs == timeMs) return false;
			if (Keyframes.Any(k => k != kf && Math.Abs(k.timeMs - timeMs) <= SameKeyframeMs)) return false;
			if (!dragging) RecordUndo();
			kf.timeMs = timeMs;
			Changed();
			return true;
		}

		/// <summary>Validates collision upfront and updates pose, ease, and/or time in a single undo step.</summary>
		public void UpdateKeyframeAtomic(CameraKeyframe kf, CameraKeyframe newPose, KeyEase? newEase, long? newTimeMs)
		{
			if (kf == null || !Keyframes.Contains(kf)) throw new ArgumentException("关键帧不存在");
			if (newTimeMs.HasValue && newTimeMs.Value != kf.timeMs && !CanMoveKeyframe(kf, newTimeMs.Value))
			{
				throw new ArgumentException("那一帧已经有关键帧");
			}
			bool changed = newPose != null
				|| (newEase.HasValue && kf.ease != newEase.Value)
				|| (newTimeMs.HasValue && kf.timeMs != newTimeMs.Value);
			if (!changed) return;
			RecordUndo();
			if (newPose != null) kf.CopyPoseFrom(newPose);
			if (newEase.HasValue) kf.ease = newEase.Value;
			if (newTimeMs.HasValue) kf.timeMs = newTimeMs.Value;
			Changed();
		}

		/// <summary>A drag is one undo step however many moves it makes.</summary>
		public void BeginDrag()
		{
			if (dragging) return;
			RecordUndo();
			dragging = true;
		}

		public void EndDrag()
		{
			dragging = false;
		}

		private void SortKeyframes() => Keyframes.Sort((a, b) => a.timeMs.CompareTo(b.timeMs));

		// ------------------------------------------------------------------ evaluation

		/// <summary>The components that are interpolated, as one vector.</summary>
		private struct Pose
		{
			public Vector3 P;
			public Vector4 Q;
			public float Fov;
			public float Roll;
			public float Blur;

			public static Pose operator +(Pose a, Pose b) => new Pose { P = a.P + b.P, Q = a.Q + b.Q, Fov = a.Fov + b.Fov, Roll = a.Roll + b.Roll, Blur = a.Blur + b.Blur };
			public static Pose operator -(Pose a, Pose b) => new Pose { P = a.P - b.P, Q = a.Q - b.Q, Fov = a.Fov - b.Fov, Roll = a.Roll - b.Roll, Blur = a.Blur - b.Blur };
			public static Pose operator *(Pose a, float s) => new Pose { P = a.P * s, Q = a.Q * s, Fov = a.Fov * s, Roll = a.Roll * s, Blur = a.Blur * s };
		}

		/// <summary>Quaternion put on the same hemisphere as the reference, so blending takes the short way.</summary>
		private static Pose PoseOf(CameraKeyframe k, Vector4 reference)
		{
			Quaternion r = k.Rotation;
			var q = new Vector4(r.x, r.y, r.z, r.w);
			if (Vector4.Dot(q, reference) < 0f) q = -q;
			return new Pose { P = k.Position, Q = q, Fov = k.fov, Roll = k.roll, Blur = k.blur };
		}

		private static Pose PoseOf(CameraKeyframe k)
		{
			Quaternion r = k.Rotation;
			return PoseOf(k, new Vector4(r.x, r.y, r.z, r.w));
		}

		public bool Evaluate(double timeMs, out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx, out ReSekaiLensPull lens)
			=> Evaluate(EvaluationOverride ?? Keyframes, timeMs, out pos, out rot, out fov, out roll, out lockOnIdx, out lens);

		/// <summary>Pure read-only evaluation on any sorted keyframe list (shared by live playback, A3 neighbor diff, and Phase 4 evaluation).</summary>
		public static bool Evaluate(IReadOnlyList<CameraKeyframe> keyframes, double timeMs, out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx, out ReSekaiLensPull lens)
		{
			int n = keyframes?.Count ?? 0;
			if (n == 0)
			{
				pos = Vector3.zero;
				rot = Quaternion.identity;
				fov = 50f;
				roll = 0f;
				lockOnIdx = -1;
				lens = default;
				return false;
			}
			// Keyframe times are whole milliseconds and the clock is not: pick the segment on the millisecond grid,
			// so a keyframe (a cut above all) placed on this frame shows on this frame.
			double grid = Math.Round(timeMs);
			if (n == 1 || grid <= keyframes[0].timeMs) return Hold(keyframes[0], out pos, out rot, out fov, out roll, out lockOnIdx, out lens);
			if (grid >= keyframes[n - 1].timeMs) return Hold(keyframes[n - 1], out pos, out rot, out fov, out roll, out lockOnIdx, out lens);

			int lo = 1, hi = n - 1;
			while (lo < hi)
			{
				int mid = lo + ((hi - lo) >> 1);
				if (keyframes[mid].timeMs <= grid) lo = mid + 1;
				else hi = mid;
			}
			int b = lo, a = b - 1;
			CameraKeyframe ka = keyframes[a], kb = keyframes[b];
			if (kb.ease == KeyEase.Cut) return Hold(ka, out pos, out rot, out fov, out roll, out lockOnIdx, out lens);

			double span = Math.Max(1.0, kb.timeMs - ka.timeMs);
			float u = Mathf.Clamp01((float)((timeMs - ka.timeMs) / span));
			Pose pa = PoseOf(ka);
			Pose pb = PoseOf(kb, pa.Q);
			Pose result;
			if (kb.ease == KeyEase.Smooth)
			{
				// Cubic Hermite; tangents in "per segment" units.
				Pose ma = StartVelocity(keyframes, a, pa, pb, span) * (float)span;
				Pose mb = EndVelocity(keyframes, b, pa, pb, span) * (float)span;
				float u2 = u * u, u3 = u2 * u;
				float h00 = 2f * u3 - 3f * u2 + 1f, h10 = u3 - 2f * u2 + u, h01 = -2f * u3 + 3f * u2, h11 = u3 - u2;
				result = pa * h00 + ma * h10 + pb * h01 + mb * h11;
				float len = result.Q.magnitude;
				rot = len > 1e-5f ? new Quaternion(result.Q.x / len, result.Q.y / len, result.Q.z / len, result.Q.w / len) : ka.Rotation;
			}
			else
			{
				float w = kb.ease == KeyEase.Ease ? u * u * (3f - 2f * u) : u;
				result = pa + (pb - pa) * w;
				rot = Quaternion.Slerp(ka.Rotation, kb.Rotation, w);
			}
			pos = result.P;
			fov = Mathf.Clamp(result.Fov, 10f, 110f);
			roll = result.Roll;
			lockOnIdx = ka.lockOnCharIndex;
			ReSekaiLens from = ka.Lens;
			from.Blur = Mathf.Clamp01(result.Blur);
			lens = new ReSekaiLensPull { From = from, To = kb.Lens, Weight = kb.ease == KeyEase.Linear ? u : u * u * (3f - 2f * u) };
			return true;
		}

		/// <summary>
		/// Speed leaving keyframe a towards b, per millisecond. A smooth neighbour segment shares a Catmull-Rom tangent,
		/// a linear one hands over its speed, an eased one arrives at rest; after a cut (or at the start) the shot
		/// starts at the speed of the straight line to b.
		/// </summary>
		private static Pose StartVelocity(IReadOnlyList<CameraKeyframe> keyframes, int a, Pose pa, Pose pb, double span)
		{
			CameraKeyframe ka = keyframes[a];
			if (a > 0)
			{
				CameraKeyframe kp = keyframes[a - 1];
				Pose pp = PoseOf(kp, pa.Q);
				switch (ka.ease)
				{
					case KeyEase.Smooth: return (pb - pp) * (float)(1.0 / Math.Max(1.0, keyframes[a + 1].timeMs - kp.timeMs));
					case KeyEase.Linear: return (pa - pp) * (float)(1.0 / Math.Max(1.0, ka.timeMs - kp.timeMs));
					case KeyEase.Ease: return default;
				}
			}
			return (pb - pa) * (float)(1.0 / span);
		}

		/// <summary>Speed arriving at keyframe b from a, per millisecond (mirror of <see cref="StartVelocity"/>).</summary>
		private static Pose EndVelocity(IReadOnlyList<CameraKeyframe> keyframes, int b, Pose pa, Pose pb, double span)
		{
			if (b < keyframes.Count - 1)
			{
				CameraKeyframe kn = keyframes[b + 1];
				Pose pn = PoseOf(kn, pb.Q);
				switch (kn.ease)
				{
					case KeyEase.Smooth: return (pn - pa) * (float)(1.0 / Math.Max(1.0, kn.timeMs - keyframes[b - 1].timeMs));
					case KeyEase.Linear: return (pn - pb) * (float)(1.0 / Math.Max(1.0, kn.timeMs - keyframes[b].timeMs));
					case KeyEase.Ease: return default;
				}
			}
			return (pb - pa) * (float)(1.0 / span);
		}

		private static bool Hold(CameraKeyframe k, out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx, out ReSekaiLensPull lens)
		{
			pos = k.Position;
			rot = k.Rotation;
			fov = k.fov;
			roll = k.roll;
			lockOnIdx = k.lockOnCharIndex;
			lens = new ReSekaiLensPull(k.Lens);
			return true;
		}

		// ------------------------------------------------------------------ files

		public static string ReplayDirectory
		{
			get
			{
				string dir = ReSekaiPaths.Replays;
				Directory.CreateDirectory(dir);
				return dir;
			}
		}

		/// <summary>vl_ / mv_: the app's code.</summary>
		private static string FilePrefix => ReSekaiApp.Current.Code.ToLowerInvariant();

		public static string GetReplayFilePath(int virtualLiveId) => Path.Combine(ReplayDirectory, $"{FilePrefix}_{virtualLiveId}.json");

		public static string GetSchemeDirectory(int virtualLiveId) => Path.Combine(ReplayDirectory, $"{FilePrefix}_{virtualLiveId}_schemes");

		/// <summary>The working set, saved after every edit. Refuses to overwrite a corrupted or unsupported working file.</summary>
		public string SaveToDisk(int virtualLiveId, string virtualLiveName)
		{
			if (LoadState == TimelineLoadState.LoadFailed)
			{
				throw new InvalidOperationException("磁盘上的工作关键帧文件已损坏或版本不受支持，拒绝自动覆写；请先修复文件或显式加载方案/清空后再保存");
			}
			string path = GetReplayFilePath(virtualLiveId);
			WriteFile(path, virtualLiveId, virtualLiveName, Keyframes);
			if (LoadState == TimelineLoadState.Missing) LoadState = TimelineLoadState.Loaded;
			return path;
		}

		/// <summary>Atomically writes the supplied keyframes to the working file, throwing on any I/O failure.</summary>
		public static string SaveToDiskStrict(int virtualLiveId, string virtualLiveName, IReadOnlyList<CameraKeyframe> keys)
		{
			string path = GetReplayFilePath(virtualLiveId);
			WriteFile(path, virtualLiveId, virtualLiveName, keys);
			return path;
		}

		public bool LoadFromDisk(int virtualLiveId)
		{
			try
			{
				List<CameraKeyframe> loaded = ReadFile(GetReplayFilePath(virtualLiveId));
				if (loaded == null)
				{
					bool hadState = Keyframes.Count > 0 || undoStack.Count > 0 || redoStack.Count > 0 || LoadState != TimelineLoadState.Missing;
					Keyframes.Clear();
					undoStack.Clear();
					redoStack.Clear();
					LoadState = TimelineLoadState.Missing;
					if (hadState) Changed();
					return false;
				}
				Keyframes.Clear();
				Keyframes.AddRange(loaded);
				undoStack.Clear();
				redoStack.Clear();
				LoadState = TimelineLoadState.Loaded;
				Changed();
				return true;
			}
			catch
			{
				LoadState = TimelineLoadState.LoadFailed;
				throw;
			}
		}

		private static bool IsFinite(float v) => !float.IsNaN(v) && !float.IsInfinity(v);

		private static CameraKeyframe ValidateKey(CameraKeyframe src, int index, bool normalizeOnWrite)
		{
			if (src == null) throw new InvalidDataException($"关键帧 {index} 为空");
			CameraKeyframe k = normalizeOnWrite ? src.Clone() : src;
			if (!IsFinite(k.px) || !IsFinite(k.py) || !IsFinite(k.pz)
				|| !IsFinite(k.rx) || !IsFinite(k.ry) || !IsFinite(k.rz) || !IsFinite(k.rw)
				|| !IsFinite(k.fov) || !IsFinite(k.roll) || !IsFinite(k.blur) || !IsFinite(k.focusDistance))
			{
				throw new InvalidDataException($"关键帧 {index} 包含非有限数值");
			}
			float qNorm = Mathf.Sqrt(k.rx * k.rx + k.ry * k.ry + k.rz * k.rz + k.rw * k.rw);
			if (float.IsNaN(qNorm) || (normalizeOnWrite ? qNorm < 1e-5f : (qNorm < 0.99f || qNorm > 1.01f)))
			{
				throw new InvalidDataException($"关键帧 {index} 四元数模长无效 ({qNorm})");
			}
			if (normalizeOnWrite && Mathf.Abs(qNorm - 1f) > 1e-5f)
			{
				float inv = 1f / qNorm;
				k.rx *= inv; k.ry *= inv; k.rz *= inv; k.rw *= inv;
			}
			if (normalizeOnWrite) k.fov = Mathf.Clamp(k.fov, 10f, 110f);
			else if (k.fov < 10f || k.fov > 110f) throw new InvalidDataException($"关键帧 {index} fov 超出范围 ({k.fov})");
			k.blur = Mathf.Clamp01(k.blur);
			k.focusDistance = Mathf.Clamp(k.focusDistance, ReSekaiLens.MinDistance, ReSekaiLens.MaxDistance);
			if (k.focus < ReSekaiLens.Manual) throw new InvalidDataException($"关键帧 {index} focus 无效");
			if (k.lockOnCharIndex < -1) throw new InvalidDataException($"关键帧 {index} lockOnCharIndex 无效");
			if (!Enum.IsDefined(typeof(KeyEase), k.ease)) throw new NotSupportedException($"关键帧 {index} 包含不支持的 ease ({k.ease})");
			return k;
		}

		private static string SerializePreset(int virtualLiveId, string virtualLiveName, IReadOnlyList<CameraKeyframe> keys)
		{
			var sanitized = new List<CameraKeyframe>(keys?.Count ?? 0);
			if (keys != null)
			{
				for (int i = 0; i < keys.Count; i++) sanitized.Add(ValidateKey(keys[i], i, normalizeOnWrite: true));
			}
			return JsonConvert.SerializeObject(new ReplayPresetFile
			{
				virtualLiveId = virtualLiveId,
				virtualLiveName = virtualLiveName ?? string.Empty,
				keyframes = sanitized
			}, Formatting.Indented);
		}

		private static void WriteFile(string path, int virtualLiveId, string virtualLiveName, IReadOnlyList<CameraKeyframe> keys)
		{
			string dir = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
			string temp = path + "." + Guid.NewGuid().ToString("N").Substring(0, 8) + ".tmp";
			byte[] bytes = new UTF8Encoding(false).GetBytes(SerializePreset(virtualLiveId, virtualLiveName, keys));
			try
			{
				using (var fs = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
				{
					fs.Write(bytes, 0, bytes.Length);
					fs.Flush(true);
				}
				if (File.Exists(path))
				{
					try { File.Replace(temp, path, null, ignoreMetadataErrors: true); }
					catch (PlatformNotSupportedException) { File.Delete(path); File.Move(temp, path); }
				}
				else
				{
					File.Move(temp, path);
				}
			}
			catch
			{
				TryDeleteQuiet(temp);
				throw;
			}
		}

		private static List<CameraKeyframe> ReadFile(string path)
		{
			if (!File.Exists(path)) return null;
			var root = Newtonsoft.Json.Linq.JObject.Parse(File.ReadAllText(path));
			var schemaTok = root["schema_version"];
			if (schemaTok != null && schemaTok.Type != Newtonsoft.Json.Linq.JTokenType.Null
				&& (schemaTok.Type != Newtonsoft.Json.Linq.JTokenType.Integer || (int)schemaTok != 1))
			{
				throw new NotSupportedException($"关键帧文件 schema_version ({schemaTok}) 不受当前版本支持");
			}
			if (!(root["keyframes"] is Newtonsoft.Json.Linq.JArray))
			{
				throw new InvalidDataException("关键帧文件缺少有效的 keyframes 数组");
			}
			ReplayPresetFile preset = root.ToObject<ReplayPresetFile>();
			var list = preset?.keyframes ?? new List<CameraKeyframe>();
			for (int i = 0; i < list.Count; i++) ValidateKey(list[i], i, normalizeOnWrite: false);
			list.Sort((x, y) => x.timeMs.CompareTo(y.timeMs));
			return list;
		}

		/// <summary>A name that is also a valid file name on Windows and Android; empty when nothing is left.</summary>
		public static string CleanSchemeName(string name)
		{
			if (string.IsNullOrWhiteSpace(name)) return string.Empty;
			char[] invalid = Path.GetInvalidFileNameChars().Concat(new[] { '/', '\\', ':', '*', '?', '"', '<', '>', '|' }).ToArray();
			string cleaned = new string(name.Trim().Select(ch => invalid.Contains(ch) || char.IsControl(ch) ? '_' : ch).ToArray()).Trim('.', ' ');
			if (cleaned.Length > 40) cleaned = cleaned.Substring(0, 40).TrimEnd('.', ' ');
			return cleaned;
		}

		/// <summary>Case-insensitive check for an existing scheme name (protects macOS/Windows filesystems from silent overwrite).</summary>
		public static bool SchemeExistsCaseInsensitive(int virtualLiveId, string cleanName)
		{
			if (string.IsNullOrEmpty(cleanName)) return false;
			string dir = GetSchemeDirectory(virtualLiveId);
			if (!Directory.Exists(dir)) return false;
			if (File.Exists(Path.Combine(dir, cleanName + ".json"))) return true;
			foreach (string file in Directory.GetFiles(dir, "*.json"))
			{
				if (string.Equals(Path.GetFileNameWithoutExtension(file), cleanName, StringComparison.OrdinalIgnoreCase)) return true;
			}
			return false;
		}

		/// <summary>Saved schemes of this live, newest first.</summary>
		public static List<string> ListSchemes(int virtualLiveId)
		{
			string dir = GetSchemeDirectory(virtualLiveId);
			if (!Directory.Exists(dir)) return new List<string>();
			return new DirectoryInfo(dir).GetFiles("*.json")
				.OrderByDescending(f => f.LastWriteTimeUtc)
				.Select(f => Path.GetFileNameWithoutExtension(f.Name))
				.ToList();
		}

		public string SaveScheme(int virtualLiveId, string virtualLiveName, string name)
		{
			string clean = CleanSchemeName(name);
			if (clean.Length == 0) throw new ArgumentException("方案名不能为空");
			string dir = GetSchemeDirectory(virtualLiveId);
			Directory.CreateDirectory(dir);
			string path = Path.Combine(dir, clean + ".json");
			WriteFile(path, virtualLiveId, virtualLiveName, Keyframes);
			return path;
		}

		/// <summary>Saves a named backup scheme without overwriting an existing file (case-insensitive check + FileMode.CreateNew).</summary>
		public static bool TrySaveSchemeExclusive(int virtualLiveId, string virtualLiveName, string name, IReadOnlyList<CameraKeyframe> keys, out string cleanName, out string savedPath)
		{
			cleanName = CleanSchemeName(name);
			savedPath = null;
			if (cleanName.Length == 0) throw new ArgumentException("备份方案名不能为空");
			if (SchemeExistsCaseInsensitive(virtualLiveId, cleanName)) return false;
			string dir = GetSchemeDirectory(virtualLiveId);
			Directory.CreateDirectory(dir);
			string path = Path.Combine(dir, cleanName + ".json");
			byte[] bytes = new UTF8Encoding(false).GetBytes(SerializePreset(virtualLiveId, virtualLiveName, keys));
			bool created = false;
			try
			{
				using (var fs = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
				{
					created = true;
					fs.Write(bytes, 0, bytes.Length);
					fs.Flush(true);
				}
				savedPath = path;
				return true;
			}
			catch (IOException) when (!created && File.Exists(path)) { return false; }
			catch { if (created) TryDeleteQuiet(path); throw; }
		}

		private static void TryDeleteQuiet(string filePath)
		{
			try { if (File.Exists(filePath)) File.Delete(filePath); } catch (Exception) { }
		}

		/// <summary>Replaces the working keyframes (undoable).</summary>
		public void LoadScheme(int virtualLiveId, string name)
		{
			List<CameraKeyframe> loaded = ReadFile(Path.Combine(GetSchemeDirectory(virtualLiveId), CleanSchemeName(name) + ".json"));
			if (loaded == null) throw new FileNotFoundException("方案文件不见了或已损坏");
			RecordUndo();
			Keyframes.Clear();
			Keyframes.AddRange(loaded);
			LoadState = TimelineLoadState.Loaded;
			Changed();
		}

		public static void DeleteScheme(int virtualLiveId, string name)
		{
			string path = Path.Combine(GetSchemeDirectory(virtualLiveId), CleanSchemeName(name) + ".json");
			if (File.Exists(path)) File.Delete(path);
		}
	}
}
