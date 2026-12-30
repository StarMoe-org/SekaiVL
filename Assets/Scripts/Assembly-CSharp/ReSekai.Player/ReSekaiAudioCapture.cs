using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using CriWare;
using Newtonsoft.Json;
using UnityEngine;
using Sekai;

namespace ReSekai
{
	/// <summary>
	/// Writes the whole game mix to a WAV while the live plays in real time. The file is indexed by the playback
	/// clock: samples from loading hitches are dropped and gaps are filled, so it lines up with the rendered video.
	/// </summary>
	public sealed class ReSekaiAudioCapture : IDisposable
	{
		/// <summary>
		/// Sound of the content that does not go through the mixer: added to stereo samples just before they are written
		/// (the samples, the first frame of them to fill, that frame's place in the file, frames per second).
		/// </summary>
		public Action<List<short>, int, long, int> MixIn { get; set; }

		private const int HeaderBytes = 44;

		private readonly object sync = new object();
		private readonly Thread pumpThread;
		// Filled by the pump thread, taken over by the main thread once per frame.
		private List<short> incoming = new List<short>(48000);
		private List<short> pending = new List<short>(48000);
		private volatile bool stopping;
		private CriAtomExOutputAnalyzer analyzer;
		private FileStream stream;
		private long framesWritten;

		public int SampleRate { get; private set; } = 48000;
		public bool IsWriting => stream != null;
		public float Peak { get; private set; }
		/// <summary>Frames dropped or filled in to stay on the playback clock.</summary>
		public long CorrectedFrames { get; private set; }

		public ReSekaiAudioCapture()
		{
			analyzer = new CriAtomExOutputAnalyzer(new CriAtomExOutputAnalyzer.Config
			{
				enablePcmCapture = true,
				enablePcmCaptureCallback = true,
				numCapturedPcmSamples = 8192,
				numSpectrumAnalyzerBands = 8
			});
			analyzer.SetPcmCaptureCallback(OnPcm);
			if (!analyzer.AttachDspBus(ReSekaiAudio.MasterBusName))
			{
				analyzer.Dispose();
				analyzer = null;
				throw new InvalidOperationException("无法接入音频总线");
			}
			// The driver keeps only a few dozen milliseconds; emptying it once per rendered frame loses samples on every hitch.
			pumpThread = new Thread(PumpLoop) { IsBackground = true, Name = "ReSekaiAudioCapture" };
			pumpThread.Start();
		}

		private void PumpLoop()
		{
			while (!stopping)
			{
				analyzer.ExecutePcmCaptureCallback();
				Thread.Sleep(4);
			}
		}

		private void TakeIncoming()
		{
			lock (sync)
			{
				if (pending.Count == 0)
				{
					(incoming, pending) = (pending, incoming);
				}
				else
				{
					pending.AddRange(incoming);
					incoming.Clear();
				}
			}
		}

		/// <summary>Frames received since the last call; used to measure the mixer's sample rate.</summary>
		public int DrainFrames()
		{
			TakeIncoming();
			int frames = pending.Count / 2;
			pending.Clear();
			return frames;
		}

		/// <summary>True when the driver tells its output rate; otherwise it has to be measured.</summary>
		public bool TryReadDriverRate()
		{
#if UNITY_STANDALONE_WIN
			try
			{
				int rate = criAtomUnity_GetOutputSamplingRate();
				if (rate >= 8000 && rate <= 192000)
				{
					SampleRate = rate;
					return true;
				}
			}
			catch (EntryPointNotFoundException)
			{
			}
#endif
			return false;
		}

#if UNITY_STANDALONE_WIN
		[DllImport("cri_ware_unity", EntryPoint = "CRIWARE01A2ECB0")]
		private static extern int criAtomUnity_GetOutputSamplingRate();
#endif

		public void SetMeasuredRate(double framesPerSecond)
		{
			SampleRate = Math.Abs(framesPerSecond - 44100.0) < Math.Abs(framesPerSecond - 48000.0) ? 44100 : 48000;
		}

		public void BeginFile(string path)
		{
			DrainFrames();
			framesWritten = 0L;
			Peak = 0f;
			CorrectedFrames = 0L;
			stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read, 1 << 16);
			stream.Write(new byte[HeaderBytes], 0, HeaderBytes);
		}

		/// <param name="positionSec">Playback position since the start of the file.</param>
		/// <param name="toleranceSec">How far the file may run ahead of or behind the clock before it is corrected.</param>
		public void Pump(double positionSec, double toleranceSec)
		{
			if (stream == null) return;
			TakeIncoming();
			long target = (long)Math.Round(positionSec * SampleRate);
			long tolerance = (long)(toleranceSec * SampleRate);
			long available = pending.Count / 2;

			long ahead = framesWritten + available - target;
			int skip = 0;
			if (ahead > tolerance)
			{
				skip = (int)Math.Min(available, ahead);
				CorrectedFrames += skip;
			}
			MixIn?.Invoke(pending, skip, framesWritten, SampleRate);
			WritePending(skip);
			pending.Clear();

			long behind = target - framesWritten;
			if (behind > tolerance)
			{
				WriteSilence(behind);
				CorrectedFrames += behind;
			}
		}

		public void EndFile(double totalSec)
		{
			if (stream == null) return;
			long total = (long)Math.Round(totalSec * SampleRate);
			if (total > framesWritten) WriteSilence(total - framesWritten);
			stream.Flush();
			WriteHeader(total);
			stream.SetLength(HeaderBytes + total * 4L);
			stream.Dispose();
			stream = null;
		}

		private void OnPcm(float[] left, float[] right, int channels, int count)
		{
			lock (sync)
			{
				for (int i = 0; i < count; i++)
				{
					float l = left[i];
					float r = channels > 1 ? right[i] : l;
					incoming.Add(ToShort(l));
					incoming.Add(ToShort(r));
				}
			}
		}

		private short ToShort(float value)
		{
			float abs = value < 0f ? -value : value;
			if (abs > Peak) Peak = abs;
			float clamped = value > 1f ? 1f : (value < -1f ? -1f : value);
			return (short)(clamped * 32767f);
		}

		private void WritePending(int skipFrames)
		{
			int start = skipFrames * 2;
			int count = pending.Count - start;
			if (count <= 0) return;
			var bytes = new byte[count * 2];
			for (int i = 0; i < count; i++)
			{
				short s = pending[start + i];
				bytes[i * 2] = (byte)s;
				bytes[i * 2 + 1] = (byte)(s >> 8);
			}
			stream.Write(bytes, 0, bytes.Length);
			framesWritten += count / 2;
		}

		private void WriteSilence(long frames)
		{
			var zeros = new byte[4096];
			long bytes = frames * 4L;
			while (bytes > 0L)
			{
				int n = (int)Math.Min(bytes, zeros.Length);
				stream.Write(zeros, 0, n);
				bytes -= n;
			}
			framesWritten += frames;
		}

		private void WriteHeader(long frames)
		{
			int dataBytes = (int)Math.Min(int.MaxValue - HeaderBytes, frames * 4L);
			stream.Position = 0L;
			ReSekaiAudioCache.WriteWavHeader(stream, SampleRate, 2, 16, dataBytes);
		}

		public void Dispose()
		{
			try
			{
				if (stream != null)
				{
					stream.Dispose();
					stream = null;
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			finally
			{
				if (analyzer != null)
				{
					stopping = true;
					// Unbounded Join guarantees PumpLoop has exited ExecutePcmCaptureCallback before native Detach/Dispose.
					pumpThread?.Join();
					try { analyzer.DetachDspBus(); } catch (Exception ex) { Debug.LogException(ex); }
					try { analyzer.Dispose(); } catch (Exception ex) { Debug.LogException(ex); }
					analyzer = null;
				}
			}
		}
	}

	/// <summary>A player whose content also sounds outside the mixer (SekaiCL: the performers' talk).</summary>
	public interface IReSekaiVoiceSource
	{
		/// <summary>From now on until <see cref="EndVoices"/>: what sounds from <paramref name="startSec"/> on goes into the file.</summary>
		void BeginVoices(ReSekaiAudioCapture capture, double startSec);
		void EndVoices();
	}

	/// <summary>Voice levels per performer, recorded with the audio so silent video rendering can still move the mouths.</summary>
	public sealed class ReSekaiLipSyncTrack
	{
		private const double HoldSec = 0.1;

		private readonly Dictionary<string, List<(double time, float rms)>> curves = new Dictionary<string, List<(double, float)>>();

		public bool HasData => curves.Count > 0;

		public void Record(string key, double timeSec, float rms)
		{
			if (!curves.TryGetValue(key, out var curve))
			{
				curve = new List<(double, float)>();
				curves[key] = curve;
			}
			if (curve.Count > 0 && curve[curve.Count - 1].time >= timeSec) return;
			curve.Add((timeSec, rms));
		}

		public float? Sample(string key, double timeSec)
		{
			if (!curves.TryGetValue(key, out var curve) || curve.Count == 0) return null;
			int lo = 0, hi = curve.Count - 1;
			while (lo < hi)
			{
				int mid = (lo + hi + 1) / 2;
				if (curve[mid].time <= timeSec) lo = mid;
				else hi = mid - 1;
			}
			double age = timeSec - curve[lo].time;
			return age >= -ReSekaiClock.SimulationStepSec && age <= HoldSec ? curve[lo].rms : (float?)null;
		}

		public bool HasSampleAt(string key, double timeSec) => Sample(key, timeSec).HasValue;

		public string ToJson()
		{
			var serializable = new Dictionary<string, List<double[]>>(curves.Count);
			foreach (var kv in curves)
			{
				var list = new List<double[]>(kv.Value.Count);
				for (int i = 0; i < kv.Value.Count; i++)
				{
					list.Add(new[] { kv.Value[i].time, (double)kv.Value[i].rms });
				}
				serializable[kv.Key] = list;
			}
			return JsonConvert.SerializeObject(serializable, Formatting.None);
		}

		public static ReSekaiLipSyncTrack FromJson(string json)
		{
			var track = new ReSekaiLipSyncTrack();
			if (string.IsNullOrWhiteSpace(json)) return track;
			var data = JsonConvert.DeserializeObject<Dictionary<string, List<double[]>>>(json);
			if (data == null) return track;
			foreach (var kv in data)
			{
				if (kv.Value == null) continue;
				for (int i = 0; i < kv.Value.Count; i++)
				{
					double[] pair = kv.Value[i];
					if (pair != null && pair.Length >= 2)
					{
						track.Record(kv.Key, pair[0], (float)pair[1]);
					}
				}
			}
			return track;
		}
	}

	/// <summary>
	/// Bounded local cache of Pass 1 program WAV audio + <see cref="ReSekaiLipSyncTrack"/> curves under
	/// <see cref="ReSekaiPaths.CameraCache"/>/audio, enabling repeat renders and pose exports to skip real-time audio capture.
	/// </summary>
	public static class ReSekaiAudioCache
	{
		public const int MaxEntries = 16;
		/// <summary>About six hours of sound: a show of one hour is some 690 MB, so the count alone would let the cache grow to 11 GB.</summary>
		public const long MaxTotalBytes = 4L << 30;
		public const int CurrentCacheVersion = 1;

		[Serializable]
		public sealed class AudioCacheMeta
		{
			public int cache_version;
			public string audio_cache_id;
			public string source_id;
			public int content_id;
			public long start_ms;
			public long end_ms;
			public long requested_start_ms;
			public long requested_end_ms;
			public int sample_rate_hz;
			public int channels;
			public long valid_samples_per_channel;
			public long corrected_frames;
			public string spatial_audio_mode;
			public bool has_lip_sync;
			public string created_utc;
		}

		public static string CacheDirectory
		{
			get
			{
				string dir = ReSekaiPaths.CameraCacheSubdir("audio");
				Directory.CreateDirectory(dir);
				return dir;
			}
		}

		public static string CurrentSpatialAudioMode() =>
			ReSekaiSpatialAudio.Supported ? ReSekaiSpatialAudio.Keys[(int)ReSekaiSpatialAudio.Current] : "off";

		public static bool IsValidCacheId(string id) =>
			!string.IsNullOrWhiteSpace(id) && id.Length <= 64
			&& !id.Contains("/") && !id.Contains("\\") && !id.Contains("..");

		public static AudioCacheMeta SaveCache(
			string sourceId, int contentId, long startRelMs, long endRelMs,
			string srcWavPath, int sampleRate, long correctedFrames,
			string spatialAudioMode, ReSekaiLipSyncTrack lipSync, out string cachedWavPath,
			long? requestedStartRelMs = null, long? requestedEndRelMs = null)
		{
			if (!File.Exists(srcWavPath)) throw new FileNotFoundException("缓存源音频文件不存在", srcWavPath);
			string dir = CacheDirectory;
			string id = $"aud-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N").Substring(0, 6)}";
			cachedWavPath = Path.Combine(dir, id + ".wav");
			string lipPath = Path.Combine(dir, id + ".lipsync.json");
			string metaPath = Path.Combine(dir, id + ".meta.json");
			try
			{
				File.Copy(srcWavPath, cachedWavPath, true);
				bool hasLipSync = lipSync != null && lipSync.HasData;
				if (hasLipSync) File.WriteAllText(lipPath, lipSync.ToJson(), new UTF8Encoding(false));

				long frames = ReadWavFrameCount(cachedWavPath, out int wavRate, out int wavCh);
				if (frames <= 0L || wavRate <= 0 || wavCh <= 0) throw new InvalidDataException("缓存 WAV 文件头或采样帧无效");

				var meta = new AudioCacheMeta
				{
					cache_version = CurrentCacheVersion,
					audio_cache_id = id,
					source_id = sourceId ?? string.Empty,
					content_id = contentId,
					start_ms = startRelMs,
					end_ms = endRelMs,
					requested_start_ms = requestedStartRelMs ?? startRelMs,
					requested_end_ms = requestedEndRelMs ?? endRelMs,
					sample_rate_hz = wavRate,
					channels = wavCh,
					valid_samples_per_channel = frames,
					corrected_frames = correctedFrames,
					spatial_audio_mode = spatialAudioMode ?? "off",
					has_lip_sync = hasLipSync,
					created_utc = DateTime.UtcNow.ToString("O")
				};
				File.WriteAllText(metaPath, JsonConvert.SerializeObject(meta, Formatting.Indented), new UTF8Encoding(false));
				EvictOldEntries(dir);
				return meta;
			}
			catch
			{
				TryDelete(metaPath); TryDelete(lipPath); TryDelete(cachedWavPath);
				throw;
			}
		}

		public static bool TryLoadCache(string audioCacheId, out AudioCacheMeta meta, out string wavPath, out ReSekaiLipSyncTrack lipSync)
		{
			meta = null; wavPath = null; lipSync = null;
			if (!IsValidCacheId(audioCacheId)) return false;
			string dir = Path.Combine(ReSekaiPaths.CameraCache, "audio");
			string metaPath = Path.Combine(dir, audioCacheId + ".meta.json");
			string candidateWav = Path.Combine(dir, audioCacheId + ".wav");
			if (!File.Exists(metaPath) || !File.Exists(candidateWav)) return false;
			try
			{
				meta = JsonConvert.DeserializeObject<AudioCacheMeta>(File.ReadAllText(metaPath));
				long actualFrames = ReadWavFrameCount(candidateWav, out int wavRate, out int wavCh);
				if (meta == null || meta.cache_version != CurrentCacheVersion
					|| !string.Equals(meta.audio_cache_id, audioCacheId, StringComparison.Ordinal)
					|| actualFrames <= 0L || wavRate != meta.sample_rate_hz || wavCh != meta.channels
					|| actualFrames < meta.valid_samples_per_channel)
				{
					meta = null; return false;
				}
				string lipPath = Path.Combine(dir, audioCacheId + ".lipsync.json");
				if (meta.has_lip_sync && !File.Exists(lipPath)) { meta = null; return false; }
				if (File.Exists(lipPath)) lipSync = ReSekaiLipSyncTrack.FromJson(File.ReadAllText(lipPath));
				wavPath = candidateWav;
				return true;
			}
			catch (Exception)
			{
				meta = null; wavPath = null; lipSync = null;
				return false;
			}
		}

		public static bool ValidateForReuse(
			AudioCacheMeta meta, string currentSourceId, string currentSpatialMode,
			long reqStartRelMs, long reqEndRelMs, out string reason)
		{
			if (meta == null) { reason = "音频缓存元数据缺失"; return false; }
			if (!string.Equals(meta.source_id, currentSourceId ?? string.Empty, StringComparison.Ordinal))
			{
				reason = $"演出来源不匹配（缓存 {meta.source_id}，当前 {currentSourceId}）";
				return false;
			}
			if (!string.Equals(meta.spatial_audio_mode ?? "off", currentSpatialMode ?? "off", StringComparison.Ordinal))
			{
				reason = $"空间音频模式已变化（缓存 {meta.spatial_audio_mode}，当前 {currentSpatialMode}）";
				return false;
			}
			if (reqStartRelMs < meta.start_ms || reqEndRelMs > meta.end_ms)
			{
				reason = $"请求区间 [{reqStartRelMs}, {reqEndRelMs}) 超出音频缓存覆盖范围 [{meta.start_ms}, {meta.end_ms})";
				return false;
			}
			reason = null;
			return true;
		}

		/// <summary>Sample-accurate PCM sub-range slicer for 16-bit PCM WAV files (pads silence past EOF).</summary>
		public static long SliceWavPcm(string srcWavPath, string dstWavPath, double offsetSec, double durationSec, out int sampleRate, out int channels)
		{
			if (!TryParseWavHeader(srcWavPath, out sampleRate, out channels, out int bitsPerSample, out long dataOffset, out long dataBytes))
				throw new InvalidDataException("不支持的 WAV 格式：" + srcWavPath);
			if (bitsPerSample != 16 || channels < 1 || channels > 8)
				throw new InvalidDataException($"仅支持 16-bit PCM WAV（当前 {bitsPerSample}-bit, {channels}ch）");

			int frameBytes = channels * 2;
			long totalSrcFrames = dataBytes / frameBytes;
			long startFrame = Math.Max(0L, (long)Math.Round(offsetSec * sampleRate));
			long wantFrames = Math.Max(1L, (long)Math.Round(durationSec * sampleRate));
			long copyFrames = startFrame < totalSrcFrames ? Math.Min(wantFrames, totalSrcFrames - startFrame) : 0L;
			long padFrames = wantFrames - copyFrames;
			long outDataBytes = wantFrames * frameBytes;
			if (outDataBytes > int.MaxValue - 44L) throw new InvalidOperationException("切片音频超出 WAV 2GB 限制");

			string dstDir = Path.GetDirectoryName(dstWavPath);
			if (!string.IsNullOrEmpty(dstDir)) Directory.CreateDirectory(dstDir);

			using (var src = new FileStream(srcWavPath, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16))
			using (var dst = new FileStream(dstWavPath, FileMode.Create, FileAccess.Write, FileShare.None, 1 << 16))
			{
				WriteWavHeader(dst, sampleRate, channels, bitsPerSample, (int)outDataBytes);
				byte[] buf = new byte[65536];
				if (copyFrames > 0L)
				{
					src.Position = dataOffset + startFrame * frameBytes;
					long remaining = copyFrames * frameBytes;
					while (remaining > 0L)
					{
						int n = src.Read(buf, 0, (int)Math.Min(remaining, buf.Length));
						if (n <= 0) break;
						dst.Write(buf, 0, n);
						remaining -= n;
					}
					if (remaining > 0L) padFrames += remaining / frameBytes;
				}
				if (padFrames > 0L)
				{
					Array.Clear(buf, 0, buf.Length);
					long padBytes = padFrames * frameBytes;
					while (padBytes > 0L)
					{
						int n = (int)Math.Min(padBytes, buf.Length);
						dst.Write(buf, 0, n);
						padBytes -= n;
					}
				}
				dst.Flush(true);
			}
			return wantFrames;
		}

		public static long ReadWavFrameCount(string wavPath, out int sampleRate, out int channels)
		{
			if (!TryParseWavHeader(wavPath, out sampleRate, out channels, out int bits, out _, out long dataBytes) || bits <= 0 || channels <= 0)
				return 0L;
			int frameBytes = channels * (bits / 8);
			return frameBytes > 0 ? dataBytes / frameBytes : 0L;
		}

		private static bool TryParseWavHeader(string path, out int sampleRate, out int channels, out int bitsPerSample, out long dataOffset, out long dataBytes)
		{
			sampleRate = channels = bitsPerSample = 0;
			dataOffset = dataBytes = 0;
			using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
			using (var br = new BinaryReader(fs))
			{
				if (fs.Length < 44) return false;
				string riff = Encoding.ASCII.GetString(br.ReadBytes(4));
				br.ReadInt32();
				if (riff != "RIFF" || Encoding.ASCII.GetString(br.ReadBytes(4)) != "WAVE") return false;
				bool foundFmt = false, foundData = false;
				while (fs.Position + 8 <= fs.Length)
				{
					string chunkId = Encoding.ASCII.GetString(br.ReadBytes(4));
					uint chunkSize = br.ReadUInt32();
					long chunkStart = fs.Position;
					if (chunkId == "fmt " && chunkSize >= 16)
					{
						ushort audioFormat = br.ReadUInt16();
						channels = br.ReadUInt16();
						sampleRate = br.ReadInt32();
						br.ReadInt32(); br.ReadUInt16();
						bitsPerSample = br.ReadUInt16();
						foundFmt = audioFormat == 1;
					}
					else if (chunkId == "data")
					{
						dataOffset = chunkStart;
						dataBytes = Math.Min((long)chunkSize, fs.Length - chunkStart);
						foundData = true;
						break;
					}
					long nextPos = chunkStart + chunkSize + (chunkSize & 1u);
					if (nextPos > fs.Length) break;
					fs.Position = nextPos;
				}
				return foundFmt && foundData;
			}
		}

		public static void WriteWavHeader(Stream stream, int sampleRate, int channels, int bitsPerSample, int dataBytes)
		{
			int blockAlign = channels * (bitsPerSample / 8);
			using (var ms = new MemoryStream(44))
			using (var w = new BinaryWriter(ms))
			{
				w.Write(new[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
				w.Write(dataBytes + 36);
				w.Write(new[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E', (byte)'f', (byte)'m', (byte)'t', (byte)' ' });
				w.Write(16); w.Write((short)1); w.Write((short)channels);
				w.Write(sampleRate); w.Write(sampleRate * blockAlign);
				w.Write((short)blockAlign); w.Write((short)bitsPerSample);
				w.Write(new[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
				w.Write(dataBytes);
				w.Flush();
				stream.Write(ms.GetBuffer(), 0, 44);
			}
		}

		private static void EvictOldEntries(string dir)
		{
			try
			{
				FileInfo[] metas = new DirectoryInfo(dir).GetFiles("aud-*.meta.json").OrderByDescending(f => f.LastWriteTimeUtc).ToArray();
				long total = 0L;
				for (int i = 0; i < metas.Length; i++)
				{
					string baseName = metas[i].Name.Substring(0, metas[i].Name.Length - ".meta.json".Length);
					var wav = new FileInfo(Path.Combine(dir, baseName + ".wav"));
					if (wav.Exists) total += wav.Length;
					// The newest one is the one just made: it stays whatever its size.
					if (i == 0 || (i < MaxEntries && total <= MaxTotalBytes)) continue;
					TryDelete(Path.Combine(dir, baseName + ".meta.json"));
					TryDelete(Path.Combine(dir, baseName + ".wav"));
					TryDelete(Path.Combine(dir, baseName + ".lipsync.json"));
				}
			}
			catch (Exception) { }
		}

		private static void TryDelete(string path)
		{
			try { if (File.Exists(path)) File.Delete(path); } catch (Exception) { }
		}
	}
}
