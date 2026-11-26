using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// Receives frames from the main thread through a bounded queue and encodes them on worker threads.
	/// A full queue blocks the renderer, so memory stays bounded; any failure is reported through <see cref="Error"/>.
	/// </summary>
	public abstract class VLFrameSink : IDisposable
	{
		protected struct Frame
		{
			public byte[] Data;
			public int Index;
		}

		private readonly ConcurrentBag<byte[]> pool = new ConcurrentBag<byte[]>();
		private readonly List<Thread> workers = new List<Thread>();
		private int running;
		private bool disposed;
		protected readonly BlockingCollection<Frame> Queue;

		/// <summary>True when frames must be NV12, false for RGBA.</summary>
		public abstract bool WantsNv12 { get; }
		public abstract string OutputPath { get; }
		public volatile string Error;

		/// <summary>All frames handed over and everything written.</summary>
		public bool IsFinished => Queue.IsAddingCompleted && Volatile.Read(ref running) == 0;

		protected VLFrameSink(int capacity)
		{
			Queue = new BlockingCollection<Frame>(capacity);
		}

		protected void StartWorkers(int count, string name, Action loop)
		{
			running = count;
			for (int i = 0; i < count; i++)
			{
				var thread = new Thread(() =>
				{
					try
					{
						loop();
					}
					catch (Exception ex)
					{
						Error = Error ?? ex.Message;
					}
					finally
					{
						if (Interlocked.Decrement(ref running) == 0)
						{
							try
							{
								OnLastWorkerDone();
							}
							catch (Exception ex)
							{
								Error = Error ?? ex.Message;
							}
						}
					}
				})
				{ IsBackground = true, Name = name };
				workers.Add(thread);
				thread.Start();
			}
		}

		protected virtual void OnLastWorkerDone() { }

		public byte[] Rent(int size)
		{
			while (pool.TryTake(out byte[] buffer))
			{
				if (buffer.Length == size) return buffer;
			}
			return new byte[size];
		}

		protected void Return(byte[] buffer) => pool.Add(buffer);

		/// <summary>Blocks while the encoder is behind. Throws when the encoder failed.</summary>
		public void Submit(byte[] data, int index)
		{
			var frame = new Frame { Data = data, Index = index };
			while (true)
			{
				if (Error != null) throw new IOException(Error);
				if (Queue.TryAdd(frame, 100)) return;
			}
		}

		public void CompleteAdding()
		{
			if (!Queue.IsAddingCompleted) Queue.CompleteAdding();
		}

		public virtual void Dispose()
		{
			if (disposed) return;
			disposed = true;
			CompleteAdding();
			foreach (var worker in workers)
			{
				worker.Join(2000);
			}
		}
	}

	public sealed class VLImageSequenceSink : VLFrameSink
	{
		private readonly string directory;
		private readonly bool png;
		private readonly int width;
		private readonly int height;

		public override bool WantsNv12 => false;
		public override string OutputPath => directory;

		public VLImageSequenceSink(string directory, int width, int height, bool png) : base(6)
		{
			this.directory = directory;
			this.width = width;
			this.height = height;
			this.png = png;
			Directory.CreateDirectory(directory);
			StartWorkers(Mathf.Clamp(SystemInfo.processorCount - 2, 1, 6), "VLImageEncoder", Loop);
		}

		public static string FileName(int index, bool png) => $"frame_{index:D6}.{(png ? "png" : "jpg")}";

		private void Loop()
		{
			foreach (Frame frame in Queue.GetConsumingEnumerable())
			{
				if (Error != null) continue;
				byte[] encoded = png
					? ImageConversion.EncodeArrayToPNG(frame.Data, GraphicsFormat.R8G8B8A8_UNorm, (uint)width, (uint)height)
					: ImageConversion.EncodeArrayToJPG(frame.Data, GraphicsFormat.R8G8B8A8_UNorm, (uint)width, (uint)height, 0, 95);
				Return(frame.Data);
				File.WriteAllBytes(Path.Combine(directory, FileName(frame.Index, png)), encoded);
			}
		}
	}

#if UNITY_STANDALONE || UNITY_EDITOR
	/// <summary>Streams raw NV12 frames into ffmpeg and muxes the captured audio in the same run.</summary>
	public sealed class VLFfmpegSink : VLFrameSink
	{
		private readonly Process process;
		private readonly string path;
		private readonly StringBuilder log = new StringBuilder();
		private volatile bool aborted;

		public override bool WantsNv12 => true;
		public override string OutputPath => path;

		public VLFfmpegSink(string ffmpeg, string path, int width, int height, int fps, int crf, string wavPath) : base(8)
		{
			this.path = path;
			string audioIn = wavPath != null ? $"-i \"{wavPath}\" " : string.Empty;
			string audioOut = wavPath != null ? "-map 0:v -map 1:a -af apad -shortest -c:a aac -b:a 256k " : string.Empty;
			process = new Process
			{
				StartInfo = new ProcessStartInfo
				{
					FileName = ffmpeg,
					Arguments = $"-y -hide_banner -loglevel warning -f rawvideo -pix_fmt nv12 -s {width}x{height} -r {fps} " +
						"-color_range tv -colorspace bt709 -color_primaries bt709 -color_trc bt709 -i - " + audioIn + audioOut +
						$"-c:v libx264 -preset fast -crf {crf} -pix_fmt yuv420p " +
						"-color_range tv -colorspace bt709 -color_primaries bt709 -color_trc bt709 -movflags +faststart " + $"\"{path}\"",
					UseShellExecute = false,
					CreateNoWindow = true,
					RedirectStandardInput = true,
					RedirectStandardError = true
				}
			};
			process.ErrorDataReceived += (_, e) =>
			{
				if (e.Data == null) return;
				lock (log)
				{
					if (log.Length < 4000) log.AppendLine(e.Data);
				}
			};
			process.Start();
			process.BeginErrorReadLine();
			StartWorkers(1, "VLFfmpegWriter", Loop);
		}

		private void Loop()
		{
			Stream input = process.StandardInput.BaseStream;
			try
			{
				foreach (Frame frame in Queue.GetConsumingEnumerable())
				{
					if (!aborted) input.Write(frame.Data, 0, frame.Data.Length);
					Return(frame.Data);
				}
				input.Flush();
				input.Close();
			}
			catch (IOException)
			{
				Error = "ffmpeg 中途退出：" + LogTail();
				return;
			}
			process.WaitForExit();
			if (process.ExitCode != 0) Error = $"ffmpeg 退出码 {process.ExitCode}：" + LogTail();
		}

		private string LogTail()
		{
			lock (log)
			{
				string text = log.ToString().Trim();
				return text.Length > 300 ? text.Substring(text.Length - 300) : text;
			}
		}

		public override void Dispose()
		{
			// Ending the input lets ffmpeg quit by itself. Killing it is only the last resort: package managers install
			// launchers, and killing a launcher leaves the real process behind with the files open.
			aborted = true;
			CompleteAdding();
			try
			{
				if (!IsFinished && !process.WaitForExit(8000)) process.Kill();
			}
			catch (InvalidOperationException) { }
			base.Dispose();
			process.Dispose();
		}

		private static string cachedPath;

		/// <summary>Next to the player first, then PATH. Null when there is none.</summary>
		public static string FindExecutable()
		{
			if (cachedPath != null) return cachedPath.Length > 0 ? cachedPath : null;
			string exe = Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor ? "ffmpeg.exe" : "ffmpeg";
			var candidates = new List<string> { Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? ".", exe) };
			string env = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
			foreach (string dir in env.Split(Path.PathSeparator))
			{
				if (dir.Trim().Length == 0) continue;
				try { candidates.Add(Path.Combine(dir.Trim().Trim('"'), exe)); }
				catch (ArgumentException) { }
			}
			cachedPath = string.Empty;
			foreach (string candidate in candidates)
			{
				if (File.Exists(candidate))
				{
					cachedPath = candidate;
					break;
				}
			}
			return cachedPath.Length > 0 ? cachedPath : null;
		}
	}
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
	/// <summary>Hardware encoder of the phone; the finished video appears in the gallery (Movies/ReSekai VL).</summary>
	public sealed class VLAndroidVideoSink : VLFrameSink
	{
		private readonly string name;
		private readonly int width;
		private readonly int height;
		private readonly int fps;
		private readonly string wavPath;
		private readonly AndroidJavaObject encoder;
		// Looked up on the main thread: other threads cannot see the app's own Java classes.
		private readonly IntPtr startMethod;
		private readonly IntPtr writeMethod;
		private readonly IntPtr finishMethod;
		private readonly IntPtr releaseMethod;
		private volatile string outputPath;
		private volatile bool aborted;

		private static readonly Dictionary<(int, int), bool> supportedSizes = new Dictionary<(int, int), bool>();

		public override bool WantsNv12 => true;
		public override string OutputPath => outputPath ?? "Movies/ReSekai VL/" + name + ".mp4";

		public static bool CanEncode(int width, int height)
		{
			if (!supportedSizes.TryGetValue((width, height), out bool supported))
			{
				using (var type = new AndroidJavaClass("com.resekai.vl.VLVideoEncoder"))
				{
					supported = type.CallStatic<bool>("canEncode", width, height);
				}
				supportedSizes[(width, height)] = supported;
			}
			return supported;
		}

		public VLAndroidVideoSink(string name, int width, int height, int fps, string wavPath) : base(6)
		{
			this.name = name;
			this.width = width;
			this.height = height;
			this.fps = fps;
			this.wavPath = wavPath;
			using (var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			using (var activity = unity.GetStatic<AndroidJavaObject>("currentActivity"))
			{
				encoder = new AndroidJavaObject("com.resekai.vl.VLVideoEncoder", activity);
			}
			IntPtr type = encoder.GetRawClass();
			startMethod = AndroidJNI.GetMethodID(type, "start", "(Ljava/lang/String;IIIILjava/lang/String;)Ljava/lang/String;");
			writeMethod = AndroidJNI.GetMethodID(type, "writeFrame", "(Ljava/nio/ByteBuffer;I)V");
			finishMethod = AndroidJNI.GetMethodID(type, "finish", "()V");
			releaseMethod = AndroidJNI.GetMethodID(type, "release", "()V");
			StartWorkers(1, "VLMediaCodec", Loop);
		}

		private void Loop()
		{
			AndroidJNI.AttachCurrentThread();
			IntPtr target = encoder.GetRawObject();
			try
			{
				Start(target);
				foreach (Frame frame in Queue.GetConsumingEnumerable())
				{
					if (aborted) return;
					Write(target, frame);
					Return(frame.Data);
				}
				if (!aborted)
				{
					AndroidJNI.CallVoidMethod(target, finishMethod, new jvalue[0]);
					ThrowJavaException();
				}
			}
			finally
			{
				AndroidJNI.ExceptionClear();
				AndroidJNI.CallVoidMethod(target, releaseMethod, new jvalue[0]);
				AndroidJNI.ExceptionClear();
				AndroidJNI.DetachCurrentThread();
			}
		}

		private void Start(IntPtr target)
		{
			IntPtr nameString = AndroidJNI.NewStringUTF(name);
			IntPtr wavString = AndroidJNI.NewStringUTF(wavPath ?? string.Empty);
			try
			{
				var args = new jvalue[6];
				args[0].l = nameString;
				args[1].i = width;
				args[2].i = height;
				args[3].i = fps;
				args[4].i = (int)Math.Min(80000000L, (long)width * height * fps / 8);
				args[5].l = wavString;
				string path = AndroidJNI.CallStringMethod(target, startMethod, args);
				ThrowJavaException();
				outputPath = path;
			}
			finally
			{
				AndroidJNI.DeleteLocalRef(nameString);
				AndroidJNI.DeleteLocalRef(wavString);
			}
		}

		private unsafe void Write(IntPtr target, Frame frame)
		{
			fixed (byte* data = frame.Data)
			{
				IntPtr buffer = AndroidJNI.NewDirectByteBuffer(data, frame.Data.Length);
				try
				{
					var args = new jvalue[2];
					args[0].l = buffer;
					args[1].i = frame.Index;
					AndroidJNI.CallVoidMethod(target, writeMethod, args);
					ThrowJavaException();
				}
				finally
				{
					AndroidJNI.DeleteLocalRef(buffer);
				}
			}
		}

		private static void ThrowJavaException()
		{
			IntPtr exception = AndroidJNI.ExceptionOccurred();
			if (exception == IntPtr.Zero) return;
			AndroidJNI.ExceptionClear();
			IntPtr type = AndroidJNI.GetObjectClass(exception);
			IntPtr toString = AndroidJNI.GetMethodID(type, "toString", "()Ljava/lang/String;");
			string text = AndroidJNI.CallStringMethod(exception, toString, new jvalue[0]);
			AndroidJNI.DeleteLocalRef(type);
			AndroidJNI.DeleteLocalRef(exception);
			throw new IOException(text);
		}

		public override void Dispose()
		{
			aborted = true;
			base.Dispose();
			encoder.Dispose();
		}
	}
#endif
}
