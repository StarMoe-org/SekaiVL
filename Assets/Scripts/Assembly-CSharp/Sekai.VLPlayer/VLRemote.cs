using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Sekai.VLPlayer
{
	/// <summary>
	/// Optional remote control for AI agents: a small MCP server (Streamable HTTP, JSON replies only) inside the player.
	/// Off unless switched on in the settings or started with <c>-remote [port]</c>; every request needs the token.
	/// Times are seconds from the start of the live, performers are numbered from 1 as in the UI.
	/// </summary>
	public sealed class VLRemote : MonoBehaviour
	{
		public const int DefaultPort = 8765;
		private const string PrefToken = "VL_REMOTE_TOKEN";
		private const string PrefLan = "VL_REMOTE_LAN";
		private const int MaxHeader = 16 * 1024;
		private const int MaxBody = 1024 * 1024;
		private static readonly string[] ProtocolVersions = { "2025-06-18", "2025-03-26" };

		private static VLRemote instance;
		private static TcpListener listener;
		private static volatile string token = string.Empty;
		private static readonly ConcurrentQueue<Call> calls = new ConcurrentQueue<Call>();
		private static readonly object authLock = new object();
		private static int failedAttempts;
		private static DateTime lockedUntil;
		private static List<Tool> tools;
		private static string appVersion = string.Empty;
		private static List<string> urls = new List<string>();

		private Call current;
		private VLPlayerController guardPlayer;
		private VLRenderGuard renderGuard;
		private GUIStyle badgeStyle;

		public static bool IsRunning => listener != null;
		public static int Port { get; private set; } = DefaultPort;
		public static bool Lan { get; private set; }
		public static string Token => token;
		public static string LastError { get; private set; } = string.Empty;

		public static bool LanPreference
		{
			get => PlayerPrefs.GetInt(PrefLan, 0) != 0;
			set => PlayerPrefs.SetInt(PrefLan, value ? 1 : 0);
		}

		// ------------------------------------------------------------------ start / stop

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void StartFromCommandLine()
		{
			string[] args = CommandLine();
			int i = Array.IndexOf(args, "-remote");
			if (i < 0) return;
			int port = DefaultPort;
			if (i + 1 < args.Length && int.TryParse(args[i + 1], out int p) && p > 0 && p < 65536) port = p;
			int t = Array.IndexOf(args, "-remote-token");
			string given = t >= 0 && t + 1 < args.Length ? args[t + 1] : null;
			Start(port, given, Array.IndexOf(args, "-remote-lan") >= 0);
		}

		/// <summary>Main thread only. A given token must have at least 16 characters; otherwise the saved one is used.</summary>
		public static bool Start(int port, string givenToken, bool lan)
		{
			Stop();
			if (!string.IsNullOrEmpty(givenToken) && givenToken.Length < 16)
			{
				LastError = "令牌至少 16 个字符";
				return false;
			}
			token = !string.IsNullOrEmpty(givenToken) ? givenToken : SavedToken();
			try
			{
				var l = new TcpListener(lan ? IPAddress.Any : IPAddress.Loopback, port);
				l.Start();
				listener = l;
			}
			catch (Exception ex)
			{
				LastError = $"端口 {port} 无法使用：{ex.Message}";
				return false;
			}
			Port = port;
			Lan = lan;
			LastError = string.Empty;
			appVersion = Application.version;
			urls = FindUrls();
			if (instance == null)
			{
				var go = new GameObject("VLRemote");
				DontDestroyOnLoad(go);
				instance = go.AddComponent<VLRemote>();
			}
			new Thread(AcceptLoop) { IsBackground = true, Name = "VLRemote" }.Start(listener);
			Debug.Log($"[VLRemote] listening on {(lan ? "all addresses" : "127.0.0.1")}:{port}");
			return true;
		}

		public static void Stop()
		{
			TcpListener l = listener;
			listener = null;
			try
			{
				l?.Stop();
			}
			catch (SocketException)
			{
			}
		}

		public static void NewToken()
		{
			PlayerPrefs.SetString(PrefToken, RandomToken());
			PlayerPrefs.Save();
			if (IsRunning) token = PlayerPrefs.GetString(PrefToken);
		}

		private static string SavedToken()
		{
			string saved = PlayerPrefs.GetString(PrefToken, string.Empty);
			if (saved.Length >= 16) return saved;
			NewToken();
			return PlayerPrefs.GetString(PrefToken);
		}

		private static string RandomToken()
		{
			var bytes = new byte[16];
			using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
			return BitConverter.ToString(bytes).Replace("-", string.Empty).ToLowerInvariant();
		}

		public static IReadOnlyList<string> Urls => urls;

		private static List<string> FindUrls()
		{
			var hosts = new List<string> { "127.0.0.1" };
			if (Lan)
			{
				try
				{
					foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
					{
						if (ni.OperationalStatus != OperationalStatus.Up || ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
						foreach (UnicastIPAddressInformation address in ni.GetIPProperties().UnicastAddresses)
						{
							if (address.Address.AddressFamily == AddressFamily.InterNetwork) hosts.Add(address.Address.ToString());
						}
					}
				}
				catch (Exception)
				{
					// Not every platform lists its interfaces; the loopback address still works with port forwarding.
				}
			}
			return hosts.Distinct().Select(h => $"http://{h}:{Port}/mcp").ToList();
		}

		private static string[] CommandLine()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			// adb shell am start -n <package>/com.unity3d.player.UnityPlayerActivity -e unity "-remote 8765"
			try
			{
				using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
				using (var intent = activity.Call<AndroidJavaObject>("getIntent"))
				{
					string extra = intent.Call<string>("getStringExtra", "unity");
					return string.IsNullOrEmpty(extra) ? new string[0] : extra.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				}
			}
			catch (Exception)
			{
				return new string[0];
			}
#else
			return Environment.GetCommandLineArgs();
#endif
		}

		// ------------------------------------------------------------------ HTTP (worker threads)

		private static void AcceptLoop(object state)
		{
			var l = (TcpListener)state;
			while (true)
			{
				TcpClient client;
				try
				{
					client = l.AcceptTcpClient();
				}
				catch (Exception)
				{
					return;
				}
				ThreadPool.QueueUserWorkItem(_ => Serve(client));
			}
		}

		private static void Serve(TcpClient client)
		{
			using (client)
			{
				try
				{
					client.ReceiveTimeout = 15000;
					client.SendTimeout = 15000;
					NetworkStream stream = client.GetStream();
					if (!ReadRequest(stream, out string method, out string path, out Dictionary<string, string> headers, out byte[] body))
					{
						Respond(stream, 400, null);
						return;
					}
					Respond(stream, Handle(method, path, headers, body, out byte[] reply), reply);
				}
				catch (Exception)
				{
					// The client went away; nothing to report to.
				}
			}
		}

		private static bool ReadRequest(Stream stream, out string method, out string path, out Dictionary<string, string> headers, out byte[] body)
		{
			method = path = null;
			headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			body = null;
			var buffer = new byte[MaxHeader];
			int filled = 0, headerEnd = -1;
			while (headerEnd < 0)
			{
				if (filled == buffer.Length) return false;
				int n = stream.Read(buffer, filled, buffer.Length - filled);
				if (n <= 0) return false;
				filled += n;
				for (int i = Math.Max(0, filled - n - 3); i + 3 < filled; i++)
				{
					if (buffer[i] == '\r' && buffer[i + 1] == '\n' && buffer[i + 2] == '\r' && buffer[i + 3] == '\n')
					{
						headerEnd = i;
						break;
					}
				}
			}
			string[] lines = Encoding.ASCII.GetString(buffer, 0, headerEnd).Split(new[] { "\r\n" }, StringSplitOptions.None);
			string[] first = lines[0].Split(' ');
			if (first.Length < 2) return false;
			method = first[0];
			path = first[1];
			for (int i = 1; i < lines.Length; i++)
			{
				int colon = lines[i].IndexOf(':');
				if (colon > 0) headers[lines[i].Substring(0, colon).Trim()] = lines[i].Substring(colon + 1).Trim();
			}
			int length = 0;
			if (headers.TryGetValue("Content-Length", out string text) && (!int.TryParse(text, out length) || length < 0 || length > MaxBody)) return false;
			body = new byte[length];
			int have = Math.Min(length, filled - headerEnd - 4);
			Array.Copy(buffer, headerEnd + 4, body, 0, have);
			while (have < length)
			{
				int n = stream.Read(body, have, length - have);
				if (n <= 0) return false;
				have += n;
			}
			return true;
		}

		private static void Respond(Stream stream, int status, byte[] body)
		{
			string reason = status == 200 ? "OK" : status == 202 ? "Accepted" : status == 401 ? "Unauthorized" : status == 403 ? "Forbidden"
				: status == 404 ? "Not Found" : status == 405 ? "Method Not Allowed" : status == 429 ? "Too Many Requests" : "Bad Request";
			var header = new StringBuilder();
			header.Append("HTTP/1.1 ").Append(status).Append(' ').Append(reason).Append("\r\n");
			if (body != null) header.Append(body.Length > 0 && body[0] == (byte)'{' ? "Content-Type: application/json\r\n" : "Content-Type: text/markdown; charset=utf-8\r\n");
			if (status == 405) header.Append("Allow: POST\r\n");
			header.Append("Content-Length: ").Append(body?.Length ?? 0).Append("\r\nConnection: close\r\n\r\n");
			byte[] head = Encoding.ASCII.GetBytes(header.ToString());
			stream.Write(head, 0, head.Length);
			if (body != null) stream.Write(body, 0, body.Length);
		}

		private static int Handle(string method, string path, Dictionary<string, string> headers, byte[] body, out byte[] reply)
		{
			reply = null;
			string route = path.Split('?')[0].TrimEnd('/');
			if (method == "GET" && (route == string.Empty || route == "/help"))
			{
				// The manual needs no token: it holds nothing secret and tells a model how to connect.
				reply = Encoding.UTF8.GetBytes(HelpText());
				return 200;
			}
			if (route != "/mcp") return 404;
			// Web pages must not reach the player through the browser.
			if (headers.TryGetValue("Origin", out string origin) && !origin.StartsWith("http://127.0.0.1", StringComparison.Ordinal)
				&& !origin.StartsWith("http://localhost", StringComparison.Ordinal)) return 403;
			if (!Authorize(headers)) return 401;
			if (method != "POST") return 405;

			JObject request;
			try
			{
				request = JObject.Parse(Encoding.UTF8.GetString(body));
			}
			catch (Exception)
			{
				reply = Json(RpcError(null, -32700, "JSON 解析失败"));
				return 400;
			}
			JToken id = request["id"];
			if (id == null) return 202; // notification
			JObject parameters = request["params"] as JObject ?? new JObject();
			switch ((string)request["method"])
			{
				case "initialize":
					string asked = (string)parameters["protocolVersion"];
					reply = Json(RpcResult(id, new JObject
					{
						["protocolVersion"] = ProtocolVersions.Contains(asked) ? asked : ProtocolVersions[0],
						["capabilities"] = new JObject { ["tools"] = new JObject() },
						["serverInfo"] = new JObject { ["name"] = "resekai-vl", ["version"] = appVersion },
						["instructions"] = "ReSekai 虚拟演唱会播放器。完整说明（坐标、构图、例子）请调用 help 工具。先调用 status。列表页用 list_lives、enter_live 进入演出（会先下载），"
							+ "进入后用 screenshot 看画面、camera 摆机位、playback 控制播放、record 录制视频。时间单位是秒，从演出开头算；角色编号从 1 开始。"
					}));
					return 200;
				case "ping":
					reply = Json(RpcResult(id, new JObject()));
					return 200;
				case "tools/list":
					reply = Json(RpcResult(id, new JObject
					{
						["tools"] = new JArray(Tools().Select(t => new JObject { ["name"] = t.Name, ["description"] = t.Description, ["inputSchema"] = t.Schema }))
					}));
					return 200;
				case "tools/call":
					Tool tool = Tools().FirstOrDefault(t => t.Name == (string)parameters["name"]);
					if (tool == null)
					{
						reply = Json(RpcError(id, -32602, "没有这个工具：" + parameters["name"]));
						return 200;
					}
					var call = new Call(tool, parameters["arguments"] as JObject ?? new JObject());
					calls.Enqueue(call);
					if (!call.Finished.Wait(TimeSpan.FromSeconds(120)))
					{
						call.Abandoned = true;
						call.Fail("超时：程序可能在后台或卡住了");
					}
					reply = Json(RpcResult(id, new JObject { ["content"] = call.Content, ["isError"] = call.IsError }));
					return 200;
				default:
					reply = Json(RpcError(id, -32601, "不支持：" + request["method"]));
					return 200;
			}
		}

		private static bool Authorize(Dictionary<string, string> headers)
		{
			lock (authLock)
			{
				if (DateTime.UtcNow < lockedUntil) return false;
				headers.TryGetValue("Authorization", out string given);
				byte[] a = Encoding.UTF8.GetBytes(given ?? string.Empty);
				byte[] b = Encoding.UTF8.GetBytes("Bearer " + token);
				int diff = a.Length ^ b.Length;
				for (int i = 0; i < a.Length && i < b.Length; i++) diff |= a[i] ^ b[i];
				if (diff == 0 && token.Length >= 16)
				{
					failedAttempts = 0;
					return true;
				}
				if (++failedAttempts >= 5)
				{
					failedAttempts = 0;
					lockedUntil = DateTime.UtcNow.AddMinutes(1);
				}
				return false;
			}
		}

		private static JObject RpcResult(JToken id, JToken result) => new JObject { ["jsonrpc"] = "2.0", ["id"] = id, ["result"] = result };

		private static JObject RpcError(JToken id, int code, string message) => new JObject
		{
			["jsonrpc"] = "2.0", ["id"] = id, ["error"] = new JObject { ["code"] = code, ["message"] = message }
		};

		private static byte[] Json(JToken value) => Encoding.UTF8.GetBytes(value.ToString(Newtonsoft.Json.Formatting.None));

		// ------------------------------------------------------------------ main thread

		private sealed class Tool
		{
			public string Name;
			public string Description;
			public JObject Schema;
			public Func<VLRemote, Call, IEnumerator> Run;
		}

		private sealed class Call
		{
			public readonly Tool Tool;
			public readonly JObject Args;
			public readonly JArray Content = new JArray();
			public readonly ManualResetEventSlim Finished = new ManualResetEventSlim();
			public volatile bool Abandoned;
			public bool IsError;

			public Call(Tool tool, JObject args)
			{
				Tool = tool;
				Args = args;
			}

			public void Text(string text) => Content.Add(new JObject { ["type"] = "text", ["text"] = text });

			public void Json(JToken value) => Text(value.ToString(Newtonsoft.Json.Formatting.None));

			public void Image(byte[] jpg) => Content.Add(new JObject { ["type"] = "image", ["data"] = Convert.ToBase64String(jpg), ["mimeType"] = "image/jpeg" });

			public void Fail(string message)
			{
				lock (Content)
				{
					if (IsError) return;
					IsError = true;
					Content.Clear();
					Text(message);
				}
			}
		}

		private void Update()
		{
			if (current != null) return;
			while (calls.TryDequeue(out Call call))
			{
				if (call.Abandoned) continue;
				current = call;
				StartCoroutine(Execute(call));
				break;
			}
		}

		private IEnumerator Execute(Call call)
		{
			IEnumerator steps = null;
			try
			{
				steps = call.Tool.Run(this, call);
			}
			catch (Exception ex)
			{
				call.Fail(ex.Message);
			}
			while (steps != null && !call.Abandoned)
			{
				object step;
				try
				{
					if (!steps.MoveNext()) break;
					step = steps.Current;
				}
				catch (Exception ex)
				{
					call.Fail(ex.Message);
					break;
				}
				yield return step;
			}
			call.Finished.Set();
			current = null;
		}

		private void OnGUI()
		{
			if (!IsRunning) return;
			GUI.depth = -1000;
			VLGui.Begin();
			if (badgeStyle == null) badgeStyle = new GUIStyle(VLGui.Small) { alignment = TextAnchor.MiddleCenter, wordWrap = false };
			badgeStyle.normal.textColor = Color.white;
			Rect rect = new Rect(VLGui.Area.center.x - 64f, VLGui.Area.y + 2f, 128f, 22f);
			VLGui.Fill(rect, new Color(0.65f, 0.12f, 0.12f, 0.8f));
			GUI.Label(rect, current != null ? "● 远程操作中" : "● 远程控制已开启", badgeStyle);
			VLGui.End();
		}

		private void OnDestroy()
		{
			renderGuard?.Dispose();
			if (instance == this) instance = null;
		}

		// ------------------------------------------------------------------ tools

		private static List<Tool> Tools()
		{
			if (tools != null) return tools;
			tools = new List<Tool>
			{
				new Tool { Name = "help", Run = (r, c) => r.Help(c), Schema = Schema("{}"),
					Description = "使用说明：工作流程、坐标和时间约定、构图建议、限制。第一次使用先读。" },
				new Tool { Name = "status", Run = (r, c) => r.Status(c), Schema = Schema("{}"),
					Description = "当前状态：在列表页还是演出里、播放时间、章节、机位、角色数、录制进度。" },
				new Tool { Name = "list_lives", Run = (r, c) => r.ListLives(c),
					Schema = Schema("{\"query\":{\"type\":\"string\",\"description\":\"名称或编号的一部分\"},\"limit\":{\"type\":\"integer\",\"default\":30}}"),
					Description = "在列表页查找演出，返回编号、名称和节目单。" },
				new Tool { Name = "enter_live", Run = (r, c) => r.EnterLive(c),
					Schema = Schema("{\"id\":{\"type\":\"integer\"},\"audience\":{\"type\":\"boolean\",\"default\":true,\"description\":\"加载观众席\"}}", "id"),
					Description = "从列表页进入演出（缺资源会先下载）。立刻返回，用 status 看进度，screen 变成 live 且 phase 为 Ready 即可操作。" },
				new Tool { Name = "exit_live", Run = (r, c) => r.ExitLive(c), Schema = Schema("{}"), Description = "退出演出，回到列表页。" },
				new Tool { Name = "playback", Run = (r, c) => r.Playback(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"play\",\"pause\",\"seek\",\"speed\",\"step\",\"chapter\"]},"
						+ "\"time\":{\"type\":\"number\",\"description\":\"seek 的目标，秒\"},\"value\":{\"type\":\"number\",\"description\":\"speed 的倍速（0.25/0.5/1/2）、step 的帧数（±1）或 chapter 的章节序号\"}}", "action"),
					Description = "播放控制：播放、暂停、跳到某秒、倍速、逐帧、跳到章节。" },
				new Tool { Name = "camera", Run = (r, c) => r.MoveCamera(c),
					Schema = Schema("{\"preset\":{\"type\":\"string\",\"enum\":[\"front\",\"close\",\"high\",\"left\",\"right\"]},"
						+ "\"position\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"相机位置 [x,y,z]，舞台中心在原点，y 向上，观众席在 -z\"},"
						+ "\"look_at\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"看向的点 [x,y,z]\"},"
						+ "\"fov\":{\"type\":\"number\",\"description\":\"视角，度\"},\"roll\":{\"type\":\"number\"},"
						+ "\"follow\":{\"type\":\"integer\",\"description\":\"跟随第几个角色，0 为不跟随\"},"
						+ "\"use_keyframes\":{\"type\":\"boolean\",\"description\":\"按用户的镜头关键帧运动\"}}"),
					Description = "摆机位：预设、指定位置和朝向、视角、跟随角色。改机位时会关掉关键帧路径，除非 use_keyframes 为 true。" },
				new Tool { Name = "screenshot", Run = (r, c) => r.Screenshot(c),
					Schema = Schema("{\"time\":{\"type\":\"number\",\"description\":\"先暂停并跳到这一秒\"},\"width\":{\"type\":\"integer\",\"default\":960},"
						+ "\"ui\":{\"type\":\"boolean\",\"default\":false,\"description\":\"截整个屏幕（含界面），否则只截舞台画面\"}}"),
					Description = "截图（JPG），附带各角色头部在图中的像素位置和世界坐标，用来判断构图。" },
				new Tool { Name = "record", Run = (r, c) => r.Record(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"start\",\"cancel\"],\"default\":\"start\"},"
						+ "\"start\":{\"type\":\"number\",\"description\":\"秒\"},\"end\":{\"type\":\"number\",\"description\":\"秒\"},"
						+ "\"format\":{\"type\":\"string\",\"enum\":[\"mp4\",\"jpg\",\"png\"],\"default\":\"mp4\"},"
						+ "\"height\":{\"type\":\"integer\",\"enum\":[720,1080,1440,2160],\"default\":1080},\"fps\":{\"type\":\"integer\",\"enum\":[30,60],\"default\":60},"
						+ "\"audio\":{\"type\":\"boolean\",\"default\":true,\"description\":\"录声音和 MC 口型，要先实时播放一遍\"},"
						+ "\"use_keyframes\":{\"type\":\"boolean\",\"default\":false,\"description\":\"按用户的镜头关键帧运动，否则用当前机位\"}}"),
					Description = "录制视频或图片序列，用当前机位（或跟随设置）。立刻返回，用 status 看进度和输出路径；cancel 会保留已渲染的部分。" },
			};
			return tools;
		}

		private static JObject Schema(string properties, params string[] required)
		{
			var schema = new JObject { ["type"] = "object", ["properties"] = JObject.Parse(properties) };
			if (required.Length > 0) schema["required"] = new JArray(required.Cast<object>().ToArray());
			return schema;
		}

		private static VLPlayerController Player() => FindObjectOfType<VLPlayerController>();

		private static VLPlayerController ReadyPlayer()
		{
			VLPlayerController player = Player();
			if (player == null || player.Phase != VLPlayerController.PlayerPhase.Ready) throw new InvalidOperationException("没有在播放的演出（先 enter_live，等 status 的 phase 为 Ready）");
			return player;
		}

		private static VLPlayerController IdlePlayer()
		{
			VLPlayerController player = ReadyPlayer();
			if (player.IsRecorderBusy) throw new InvalidOperationException("正在录制（可以 record action=cancel）");
			return player;
		}

		private static double Sec(long ms) => Math.Round(ms / 1000.0, 2);

		private static long Ms(VLPlayerController player, JToken seconds) => player.Clock.StartMs + (long)Math.Round((double)seconds * 1000.0);

		private static JArray Vec(Vector3 v) => new JArray(Math.Round(v.x, 2), Math.Round(v.y, 2), Math.Round(v.z, 2));

		private static Vector3 ToVec(JToken token)
		{
			if (!(token is JArray a) || a.Count != 3) throw new ArgumentException("坐标要写成 [x,y,z]");
			return new Vector3((float)a[0], (float)a[1], (float)a[2]);
		}

		private IEnumerator Help(Call c)
		{
			c.Text(HelpText());
			yield break;
		}

		private static string HelpText() => $@"# ReSekai 虚拟演唱会 · 远程控制说明

本程序播放《世界计划》虚拟演唱会，可以截图、摆机位、录制视频。下面的接口给 AI 助手或脚本使用。

## 连接
- MCP（Streamable HTTP）：`POST http://127.0.0.1:{Port}/mcp`，请求头 `Authorization: Bearer <令牌>`。
- 令牌在程序「设置 → 远程控制」里，或启动时用 `-remote-token` 指定（至少 16 个字符）。连续 5 次令牌错误会锁 1 分钟。
- 本说明：`GET /help`，不需要令牌。
- Claude Code：`claude mcp add --transport http resekai-vl http://127.0.0.1:{Port}/mcp --header ""Authorization: Bearer <令牌>""`
- 不用 MCP 也行：直接 POST JSON-RPC，例如 `{{""jsonrpc"":""2.0"",""id"":1,""method"":""tools/call"",""params"":{{""name"":""status"",""arguments"":{{}}}}}}`。
- 启动参数：`-remote [端口]`、`-remote-token <令牌>`、`-remote-lan`（允许局域网）。无界面自动化可加 `-batchmode`。
  安卓：`adb shell am start -n com.metamiku.resekai.virtuallive/com.unity3d.player.UnityPlayerActivity -e unity ""-remote {Port}""`，再 `adb forward tcp:{Port} tcp:{Port}`。

## 约定
- 时间：秒，从演出开头（第一首歌或 MC）算起；开场倒计时是负数。
- 坐标：米。舞台中心在原点，y 向上，观众席在 -z 方向，人物站在 z≈0 附近，头高约 1.2–1.5。
- 角色编号从 1 开始，和界面一致；follow=0 表示不跟随。
- 同一时间只做一件事；录制时只能查状态或取消。

## 工作流程
1. `status`：screen 为 list（列表页）、loading 或 live（演出里）。
2. 列表页：`list_lives` 查编号 → `enter_live` → 每隔几秒 `status`，直到 phase 为 Ready（首次要下载，可能要几分钟）。
3. 看章节：`status` 的 chapters 给出每首歌和 MC 的起止秒数。
4. 构图：`camera` 摆机位 → `screenshot`（可带 time 先跳到某秒）看画面 → 按返回的 head_px 调整。
5. 录制：`record` 给 start、end（秒）→ 每隔十几秒 `status`，看 recorder 的 progress、last_result、last_output。
6. `exit_live` 回列表页。

## 工具
- `status`：位置、播放时间、章节、机位、角色数、录制进度。
- `list_lives` {{query, limit}}：编号、名称、节目单。
- `enter_live` {{id, audience}}：进入演出（会先下载）；立刻返回。
- `exit_live`：退出演出。
- `playback` {{action: play|pause|seek|speed|step|chapter, time, value}}：倍速只能 0.25/0.5/1/2。
- `camera` {{preset: front|close|high|left|right, position:[x,y,z], look_at:[x,y,z], fov, roll, follow, use_keyframes}}。
  改机位会关掉用户的关键帧路径，除非 use_keyframes=true。follow 会让镜头一直看着该角色的头。
- `screenshot` {{time, width, ui}}：返回 JPG 和每个角色的 head_px（图中像素，null 表示不在画面里）、head_world、distance。
  ui=true 截整个屏幕（含界面），只在有桌面时有效。
- `record` {{action: start|cancel, start, end, format: mp4|jpg|png, height: 720|1080|1440|2160, fps: 30|60, audio, use_keyframes}}。

## 构图建议
- 全体：position [0,3,-10.5]、look_at [0,2.2,0]、fov 50（即 front）。
- 半身：离人物 3–4 米，look_at 取头部下方约 0.2 米，fov 30–40。
- 特写：follow 某角色，fov 15–25；机位放在人物前方偏上。
- 先在几个时刻截图确认人物没出画、没被遮挡，再录制。

## 限制
- 录声音（audio=true）要先实时播放一遍所选范围，然后再逐帧渲染。
- Windows 输出 MP4 需要 ffmpeg（放在程序目录或 PATH 里）；图片序列不需要。
- 输出位置：Windows 在「视频/ReSekai VL」，安卓 MP4 在相册 Movies/ReSekai VL。
- 程序切到后台（安卓）时不会响应。
";

		private IEnumerator Status(Call c)
		{
			var o = new JObject();
			VLPlayerController p = Player();
			if (p == null)
			{
				VLBootDashboard d = FindObjectOfType<VLBootDashboard>();
				o["screen"] = d != null ? "list" : "loading";
				if (d != null)
				{
					o["busy"] = d.IsBusy;
					o["message"] = d.StatusLine;
					if (d.IsBusy) o["progress"] = Math.Round(d.Progress, 2);
				}
				c.Json(o);
				yield break;
			}
			o["screen"] = "live";
			o["phase"] = p.Phase.ToString();
			o["live"] = new JObject { ["id"] = p.VirtualLiveId, ["name"] = p.VirtualLiveName };
			if (p.Phase == VLPlayerController.PlayerPhase.Loading) o["loading"] = $"{p.LoadingText} {p.LoadingProgress:P0}";
			if (p.Phase == VLPlayerController.PlayerPhase.Failed) o["error"] = p.FailureText;
			if (p.Phase == VLPlayerController.PlayerPhase.Ready)
			{
				VLClock clock = p.Clock;
				o["time"] = Sec(clock.CurrentTimeMs - clock.StartMs);
				o["duration"] = Sec(clock.EndMs - clock.StartMs);
				o["paused"] = clock.IsPaused;
				o["speed"] = clock.PlaybackSpeed;
				var chapters = new JArray();
				var playing = p.ReplayTimeline.GetChapterAt(clock.CurrentTimeMs);
				for (int i = 0; i < p.ReplayTimeline.Chapters.Count; i++)
				{
					var ch = p.ReplayTimeline.Chapters[i];
					chapters.Add(new JObject { ["index"] = i, ["label"] = ch.label, ["start"] = Sec(ch.startMs - clock.StartMs), ["end"] = Sec(ch.endMs - clock.StartMs), ["current"] = ch == playing });
				}
				o["chapters"] = chapters;
				o["characters"] = p.VlResource.CharacterCount;
				o["camera"] = CameraState(p);
				VLOfflineRecorder rec = p.Recorder;
				o["recorder"] = new JObject
				{
					["busy"] = rec.IsBusy, ["stage"] = rec.CurrentStage.ToString(), ["progress"] = Math.Round(rec.Progress, 3), ["status"] = rec.StatusText,
					["last_result"] = rec.LastResult, ["last_output"] = rec.LastOutputPath, ["last_ok"] = rec.LastSucceeded
				};
			}
			c.Json(o);
		}

		private static JObject CameraState(VLPlayerController p)
		{
			VLFreeCamera cam = p.FreeCamera;
			Camera main = p.VirtualLiveCameraManager.Camera;
			return new JObject
			{
				["position"] = Vec(main.transform.position),
				["forward"] = Vec(main.transform.forward),
				["fov"] = Math.Round(main.fieldOfView, 1),
				["follow"] = cam.LockOnCharacterIndex + 1,
				["keyframes"] = p.ReplayTimeline.Keyframes.Count,
				["use_keyframes"] = p.ReplayTimeline.PathPlaybackEnabled
			};
		}

		private IEnumerator ListLives(Call c)
		{
			string query = (string)c.Args["query"] ?? string.Empty;
			int limit = Mathf.Clamp((int?)c.Args["limit"] ?? 30, 1, 200);
			var found = VLBootDashboard.FindLives(query).ToList();
			if (found.Count == 0)
			{
				c.Text(VLBootDashboard.IsMasterLoaded ? "没有找到" : "演出列表还没加载（在列表页等一下或先同步）");
				yield break;
			}
			var text = new StringBuilder($"共 {found.Count} 场" + (found.Count > limit ? $"，只列出前 {limit} 场" : string.Empty) + "\n");
			foreach (var vl in found.Take(limit))
			{
				text.Append(vl.id).Append("  ").Append(vl.name).Append("  | ").Append(string.Join("，", VLBootDashboard.DescribeSetlist(vl).Select(s => s.Replace(".  ", ". ")))).Append('\n');
			}
			c.Text(text.ToString());
		}

		private IEnumerator EnterLive(Call c)
		{
			if (Player() != null) throw new InvalidOperationException("已经在演出里，先 exit_live");
			VLBootDashboard d = FindObjectOfType<VLBootDashboard>();
			if (d == null) throw new InvalidOperationException("列表页还没准备好");
			string error = d.RemoteEnter((int)c.Args["id"], (bool?)c.Args["audience"] ?? true);
			if (error != null) throw new InvalidOperationException(error);
			c.Text("已开始（下载后进入），用 status 查看进度。");
			yield break;
		}

		private IEnumerator ExitLive(Call c)
		{
			VLPlayerController p = Player();
			if (p == null) throw new InvalidOperationException("不在演出里");
			if (p.IsRecorderBusy) throw new InvalidOperationException("正在录制，先 record action=cancel");
			p.ReturnToDashboard();
			c.Text("正在回到列表页。");
			yield break;
		}

		private IEnumerator Playback(Call c)
		{
			VLPlayerController p = IdlePlayer();
			string action = (string)c.Args["action"];
			JToken value = c.Args["value"];
			switch (action)
			{
				case "play": p.SetPaused(false); break;
				case "pause": p.SetPaused(true); break;
				case "seek":
					if (c.Args["time"] == null) throw new ArgumentException("seek 需要 time");
					p.Seek(Ms(p, c.Args["time"]));
					break;
				case "speed":
					float speed = value != null ? (float)value : 1f;
					if (!new[] { 0.25f, 0.5f, 1f, 2f }.Contains(speed)) throw new ArgumentException("倍速只能是 0.25、0.5、1、2");
					p.SetSpeed(speed);
					break;
				case "step": p.StepFrame(value != null && (double)value < 0 ? -1 : 1); break;
				case "chapter":
					int index = value != null ? (int)value : -1;
					if (index < 0 || index >= p.ReplayTimeline.Chapters.Count) throw new ArgumentException("章节序号不对，见 status 的 chapters");
					p.Seek(p.ReplayTimeline.Chapters[index].startMs);
					break;
				default: throw new ArgumentException("action 不对");
			}
			for (int i = 0; i < 3; i++) yield return null;
			c.Json(new JObject
			{
				["time"] = Sec(p.Clock.CurrentTimeMs - p.Clock.StartMs), ["paused"] = p.Clock.IsPaused, ["speed"] = p.Clock.PlaybackSpeed,
				["chapter"] = p.ReplayTimeline.GetChapterAt(p.Clock.CurrentTimeMs)?.label
			});
		}

		private IEnumerator MoveCamera(Call c)
		{
			VLPlayerController p = IdlePlayer();
			VLFreeCamera cam = p.FreeCamera;
			JObject a = c.Args;
			bool moved = false;
			string preset = (string)a["preset"];
			if (preset != null)
			{
				VLFreeCamera.Preset found = VLFreeCamera.Presets.FirstOrDefault(x => x.Key == preset);
				if (found.Key == null) throw new ArgumentException("没有这个预设");
				cam.ApplyPreset(found);
				moved = true;
			}
			if (a["position"] != null)
			{
				cam.Position = ToVec(a["position"]);
				moved = true;
			}
			if (a["look_at"] != null)
			{
				cam.LockOnCharacterIndex = -1;
				cam.LookAtPoint(ToVec(a["look_at"]));
				moved = true;
			}
			if (a["fov"] != null) cam.FieldOfView = Mathf.Clamp((float)a["fov"], 10f, 110f);
			if (a["roll"] != null) cam.Roll = Mathf.Clamp((float)a["roll"], -45f, 45f);
			if (a["follow"] != null)
			{
				int follow = (int)a["follow"];
				if (follow < 0 || follow > p.VlResource.CharacterCount) throw new ArgumentException($"follow 要在 0 到 {p.VlResource.CharacterCount} 之间");
				cam.LockOnCharacterIndex = follow - 1;
				moved = true;
			}
			if (a["use_keyframes"] != null) p.ReplayTimeline.PathPlaybackEnabled = (bool)a["use_keyframes"];
			else if (moved || a["fov"] != null || a["roll"] != null) p.ReplayTimeline.PathPlaybackEnabled = false;
			for (int i = 0; i < 2; i++) yield return null;
			c.Json(CameraState(p));
		}

		private IEnumerator Screenshot(Call c)
		{
			VLPlayerController p = ReadyPlayer();
			if (c.Args["time"] != null)
			{
				if (p.IsRecorderBusy) throw new InvalidOperationException("录制中不能跳转");
				p.SetPaused(true);
				p.Seek(Ms(p, c.Args["time"]));
				for (int i = 0; i < 5; i++) yield return null;
			}
			yield return null;
			yield return new WaitForEndOfFrame();

			int width = Mathf.Clamp((int?)c.Args["width"] ?? 960, 320, 1920);
			bool ui = (bool?)c.Args["ui"] ?? false;
			Texture source;
			Texture2D screen = null;
			if (ui)
			{
				screen = ScreenCapture.CaptureScreenshotAsTexture();
				source = screen;
			}
			else
			{
				if (guardPlayer != p)
				{
					renderGuard?.Dispose();
					renderGuard = new VLRenderGuard(p.VirtualLiveCameraManager.Camera);
					guardPlayer = p;
				}
				renderGuard.EnsureRendered();
				source = p.VirtualLiveCameraManager.VLRenderTexture;
				if (source == null) throw new InvalidOperationException("画面纹理丢失");
			}
			int height = Mathf.Max(2, Mathf.RoundToInt(width * (float)source.height / source.width));
			RenderTexture target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
			var picture = new Texture2D(width, height, TextureFormat.RGB24, false);
			byte[] jpg;
			try
			{
				if (ui)
				{
					Graphics.Blit(source, target);
				}
				else
				{
					// The recorder's pass, so the picture matches the video (including fades).
					var material = new Material(Resources.Load<Shader>("vlplayer/vlcapture"));
					material.SetColor("_VLFade", p.VlFrontView.VisibleFade);
					Graphics.Blit(source, target, material, 0);
					Destroy(material);
				}
				RenderTexture previous = RenderTexture.active;
				RenderTexture.active = target;
				picture.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
				RenderTexture.active = previous;
				jpg = picture.EncodeToJPG(85);
			}
			finally
			{
				RenderTexture.ReleaseTemporary(target);
				Destroy(picture);
				if (screen != null) Destroy(screen);
			}

			Camera main = p.VirtualLiveCameraManager.Camera;
			var people = new JArray();
			for (int i = 0; i < p.VlResource.CharacterCount; i++)
			{
				Sekai.Core.CharacterModel ch = p.VlResource.GetCharacterAtIndex(i);
				if (ch == null || !ch.gameObject.activeInHierarchy) continue;
				Vector3 head = ch.HeadJoint != null ? ch.HeadJoint.transform.position : ch.transform.position + Vector3.up * 1.4f;
				Vector3 view = main.WorldToViewportPoint(head);
				bool inPicture = view.z > 0f && view.x >= 0f && view.x <= 1f && view.y >= 0f && view.y <= 1f;
				people.Add(new JObject
				{
					["n"] = i + 1, ["id"] = ch.CharacterDataId, ["head_world"] = Vec(head),
					["head_px"] = inPicture ? new JArray(Mathf.RoundToInt(view.x * width), Mathf.RoundToInt((1f - view.y) * height)) : null,
					["distance"] = Math.Round(view.z, 2)
				});
			}
			c.Image(jpg);
			c.Json(new JObject
			{
				["time"] = Sec(p.Clock.CurrentTimeMs - p.Clock.StartMs), ["size"] = new JArray(width, height),
				["chapter"] = p.ReplayTimeline.GetChapterAt(p.Clock.CurrentTimeMs)?.label, ["camera"] = CameraState(p), ["characters"] = people
			});
		}

		private IEnumerator Record(Call c)
		{
			VLPlayerController p = ReadyPlayer();
			VLOfflineRecorder rec = p.Recorder;
			if ((string)c.Args["action"] == "cancel")
			{
				if (!rec.IsBusy) throw new InvalidOperationException("没有在录制");
				rec.Cancel();
				c.Text("正在停止，已渲染的部分会保留。");
				yield break;
			}
			if (rec.IsBusy) throw new InvalidOperationException("已经在录制");
			if (c.Args["start"] == null || c.Args["end"] == null) throw new ArgumentException("需要 start 和 end（秒）");
			long startMs = Math.Max(p.Clock.StartMs, Ms(p, c.Args["start"]));
			long endMs = Math.Min(p.Clock.EndMs, Ms(p, c.Args["end"]));
			if (endMs - startMs < 100L) throw new ArgumentException("范围太短或超出演出");

			string format = (string)c.Args["format"] ?? "mp4";
			int height = (int?)c.Args["height"] ?? 1080;
			if (!new[] { 720, 1080, 1440, 2160 }.Contains(height)) throw new ArgumentException("height 只能是 720、1080、1440、2160");
			int fps = (int?)c.Args["fps"] ?? 60;
			if (fps != 30 && fps != 60) throw new ArgumentException("fps 只能是 30 或 60");
			rec.Mode = format == "jpg" ? VLOfflineRecorder.OutputMode.JpgSequence
				: format == "png" ? VLOfflineRecorder.OutputMode.PngSequence : VLOfflineRecorder.OutputMode.Video;
			rec.Height = height;
			rec.Width = height * 16 / 9;
			rec.Fps = fps;
			rec.IncludeAudio = (bool?)c.Args["audio"] ?? true;
			if (rec.Mode == VLOfflineRecorder.OutputMode.Video && !rec.CanEncodeVideo) throw new InvalidOperationException(rec.VideoUnavailableReason);
			long bytes = rec.EstimateBytes(startMs, endMs);
			long free = VLOfflineRecorder.FreeBytes();
			if (free >= 0L && bytes > free - (1L << 30)) throw new InvalidOperationException("空间不足（会预留 1 GB）");

			rec.StartRender(startMs, endMs, (bool?)c.Args["use_keyframes"] ?? false);
			c.Text($"已开始：{rec.Width}×{rec.Height} {rec.Fps} 帧，共 {rec.CountFrames(startMs, endMs)} 帧"
				+ (rec.IncludeAudio ? "，先实时播放录声音" : string.Empty) + "。用 status 看 recorder 的进度和输出路径。");
		}
	}
}
