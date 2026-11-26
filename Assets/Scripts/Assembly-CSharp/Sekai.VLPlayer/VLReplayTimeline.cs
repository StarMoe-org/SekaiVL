using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Sekai.Core.VirtualLive;
using UnityEngine;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// Minecraft Replay Mod style keyframe timeline & chapter index for Virtual Live.
	/// Supports Catmull-Rom spline camera interpolation and JSON persistence.
	/// </summary>
	public class VLReplayTimeline
	{
		[Serializable]
		public class CameraKeyframe
		{
			public long timeMs;
			public float px, py, pz;
			public float rx, ry, rz, rw;
			public float fov = 50f;
			public float roll = 0f;
			public int lockOnCharIndex = -1;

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
		}

		[Serializable]
		public class ReplayPresetFile
		{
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

		public List<CameraKeyframe> Keyframes { get; } = new List<CameraKeyframe>();
		public List<ChapterInfo> Chapters { get; } = new List<ChapterInfo>();
		public bool PathPlaybackEnabled { get; set; }

		public void BuildChapters(LivePerformanceManager perfManager)
		{
			Chapters.Clear();
			if (perfManager?.States == null) return;
			var states = perfManager.States;
			var mdm = CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;

			int mcNum = 0;
			int songNum = 0;
			for (int i = 0; i < states.Length; i++)
			{
				var st = states[i];
				long startMs = perfManager.GetStateStartTimeMs(i);
				long endMs = startMs + st.Duration;
				string label;
				bool isAux = false;

				if (st is WaitState)
				{
					label = "开场倒计时";
					isAux = true;
				}
				else if (st is FinalState)
				{
					label = "散场";
					isAux = true;
				}
				else if (st is LiveState ls)
				{
					songNum++;
					string title = $"歌曲 {songNum}";
					if (ls.LiveData?.Vocal != null)
					{
						var mAll = mdm?.GetMasterMusicAll(ls.LiveData.Vocal.musicId);
						if (mAll?.music != null && !string.IsNullOrEmpty(mAll.music.title))
							title = mAll.music.title;
					}
					label = title;
				}
				else if (st is VirtualMessageState)
				{
					label = "语音留言";
				}
				else if (st is MCTimelineStateBase)
				{
					mcNum++;
					label = $"MC {mcNum}";
				}
				else if (st is MCState)
				{
					mcNum++;
					label = $"MC {mcNum}";
				}
				else
				{
					label = $"第 {i + 1} 段";
				}

				Chapters.Add(new ChapterInfo
				{
					stateIndex = i,
					label = label,
					startMs = startMs,
					endMs = endMs,
					isWaitOrFinal = isAux
				});
			}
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

		public void AddOrUpdateKeyframe(long timeMs, Vector3 pos, Quaternion rot, float fov, float roll, int lockOnIdx = -1)
		{
			// Update existing keyframe if within 30ms
			for (int i = 0; i < Keyframes.Count; i++)
			{
				if (Math.Abs(Keyframes[i].timeMs - timeMs) <= 30L)
				{
					Keyframes[i].timeMs = timeMs;
					Keyframes[i].Position = pos;
					Keyframes[i].Rotation = rot;
					Keyframes[i].fov = fov;
					Keyframes[i].roll = roll;
					Keyframes[i].lockOnCharIndex = lockOnIdx;
					SortKeyframes();
					return;
				}
			}
			var kf = new CameraKeyframe
			{
				timeMs = timeMs,
				fov = fov,
				roll = roll,
				lockOnCharIndex = lockOnIdx
			};
			kf.Position = pos;
			kf.Rotation = rot;
			Keyframes.Add(kf);
			SortKeyframes();
		}

		public void RemoveKeyframeAt(int index)
		{
			if (index >= 0 && index < Keyframes.Count)
			{
				Keyframes.RemoveAt(index);
			}
		}

		public void ClearKeyframes() => Keyframes.Clear();

		private void SortKeyframes() => Keyframes.Sort((a, b) => a.timeMs.CompareTo(b.timeMs));

		public bool Evaluate(double timeMs, out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx)
		{
			if (Keyframes.Count == 0)
			{
				pos = Vector3.zero;
				rot = Quaternion.identity;
				fov = 50f;
				roll = 0f;
				lockOnIdx = -1;
				return false;
			}
			int last = Keyframes.Count - 1;
			if (last == 0 || timeMs <= Keyframes[0].timeMs)
			{
				return Hold(Keyframes[0], out pos, out rot, out fov, out roll, out lockOnIdx);
			}
			if (timeMs >= Keyframes[last].timeMs)
			{
				return Hold(Keyframes[last], out pos, out rot, out fov, out roll, out lockOnIdx);
			}

			int i1 = 0;
			while (i1 < last - 1 && timeMs >= Keyframes[i1 + 1].timeMs) i1++;
			var k1 = Keyframes[i1];
			var k2 = Keyframes[i1 + 1];
			var k0 = i1 > 0 ? Keyframes[i1 - 1] : k1;
			var k3 = i1 + 2 <= last ? Keyframes[i1 + 2] : k2;

			double t0 = k0.timeMs, t1 = k1.timeMs, t2 = k2.timeMs, t3 = k3.timeMs;
			double span = Math.Max(1.0, t2 - t1);
			float u = (float)((timeMs - t1) / span);
			// Cubic Hermite with time-aware tangents: speed stays continuous across unevenly spaced keyframes.
			float u2 = u * u, u3 = u2 * u;
			float h00 = 2f * u3 - 3f * u2 + 1f, h10 = u3 - 2f * u2 + u, h01 = -2f * u3 + 3f * u2, h11 = u3 - u2;
			float m1 = t2 > t0 ? (float)(span / (t2 - t0)) : 0f;
			float m2 = t3 > t1 ? (float)(span / (t3 - t1)) : 0f;

			pos = h00 * k1.Position + h10 * (m1 * (k2.Position - k0.Position)) + h01 * k2.Position + h11 * (m2 * (k3.Position - k1.Position));
			fov = Mathf.Clamp(h00 * k1.fov + h10 * (m1 * (k2.fov - k0.fov)) + h01 * k2.fov + h11 * (m2 * (k3.fov - k1.fov)), 10f, 110f);
			roll = h00 * k1.roll + h10 * (m1 * (k2.roll - k0.roll)) + h01 * k2.roll + h11 * (m2 * (k3.roll - k1.roll));

			Vector4 q1 = ToVector(k1.Rotation);
			Vector4 q0 = Align(ToVector(k0.Rotation), q1);
			Vector4 q2 = Align(ToVector(k2.Rotation), q1);
			Vector4 q3 = Align(ToVector(k3.Rotation), q2);
			Vector4 q = h00 * q1 + h10 * (m1 * (q2 - q0)) + h01 * q2 + h11 * (m2 * (q3 - q1));
			float len = q.magnitude;
			rot = len > 1e-5f ? new Quaternion(q.x / len, q.y / len, q.z / len, q.w / len) : k1.Rotation;
			lockOnIdx = k1.lockOnCharIndex;
			return true;
		}

		private static bool Hold(CameraKeyframe k, out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx)
		{
			pos = k.Position;
			rot = k.Rotation;
			fov = k.fov;
			roll = k.roll;
			lockOnIdx = k.lockOnCharIndex;
			return true;
		}

		private static Vector4 ToVector(Quaternion q) => new Vector4(q.x, q.y, q.z, q.w);

		private static Vector4 Align(Vector4 q, Vector4 reference) => Vector4.Dot(q, reference) < 0f ? -q : q;

		public static string GetReplayFilePath(int virtualLiveId)
		{
			string dir = Path.Combine(Application.persistentDataPath, "vl_replays");
			Directory.CreateDirectory(dir);
			return Path.Combine(dir, $"vl_{virtualLiveId}.json");
		}

		/// <summary>Written through a temp file so a crash never leaves a broken preset behind.</summary>
		public string SaveToDisk(int virtualLiveId, string virtualLiveName)
		{
			string path = GetReplayFilePath(virtualLiveId);
			var preset = new ReplayPresetFile
			{
				virtualLiveId = virtualLiveId,
				virtualLiveName = virtualLiveName ?? string.Empty,
				keyframes = Keyframes
			};
			string temp = path + ".tmp";
			File.WriteAllText(temp, JsonConvert.SerializeObject(preset, Formatting.Indented));
			if (File.Exists(path)) File.Delete(path);
			File.Move(temp, path);
			return path;
		}

		public bool LoadFromDisk(int virtualLiveId)
		{
			string path = GetReplayFilePath(virtualLiveId);
			if (!File.Exists(path)) return false;
			var preset = JsonConvert.DeserializeObject<ReplayPresetFile>(File.ReadAllText(path));
			if (preset?.keyframes == null) return false;
			Keyframes.Clear();
			Keyframes.AddRange(preset.keyframes);
			SortKeyframes();
			return true;
		}
	}
}
