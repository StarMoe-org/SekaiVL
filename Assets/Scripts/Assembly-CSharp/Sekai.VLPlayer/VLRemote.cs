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
	/// Optional remote control for AI agents and scripts, inside the player. Plain HTTP first: <c>GET /help</c> is the
	/// whole manual (one sentence with its address and the token sets up any agent), <c>/api/&lt;tool&gt;</c> takes JSON
	/// and answers JSON. The same tools are also served as MCP (Streamable HTTP) on <c>/mcp</c>.
	/// Off unless switched on in the settings or started with <c>-remote [port]</c>; everything but the manual needs the
	/// token, which only unlocks this player (no commands, no files outside its own outputs).
	/// Times are seconds from the start of the live, performers are numbered from 1 as in the UI.
	/// </summary>
	public sealed class VLRemote : MonoBehaviour
	{
		public const int DefaultPort = 8765;
		private const string PrefToken = "VL_REMOTE_TOKEN";
		private const string PrefLan = "VL_REMOTE_LAN";
		private const int MaxHeader = 16 * 1024;
		private const int MaxBody = 4 * 1024 * 1024;
		private const int CallTimeoutSec = 120;
		private const int MaxBatch = 200;
		private const int MaxImages = 64;
		private const string JsonType = "application/json; charset=utf-8";
		private const string MarkdownType = "text/markdown; charset=utf-8";
		private static readonly string[] ProtocolVersions = { "2025-06-18", "2025-03-26" };

		private static VLRemote instance;
		private static TcpListener listener;
		private static volatile string token = string.Empty;
		private static readonly ConcurrentQueue<Call> calls = new ConcurrentQueue<Call>();
		private static readonly object authLock = new object();
		/// <summary>Wrong tokens per LAN address. Loopback is never locked: a 16+ character token cannot be guessed, and a lock only shut out the owner.</summary>
		private static readonly Dictionary<IPAddress, (int failures, DateTime lockedUntil)> authFailures = new Dictionary<IPAddress, (int, DateTime)>();
		private static List<Tool> tools;
		private static string appVersion = string.Empty;
		private static List<string> urls = new List<string>();
		private static string helpTemplate;
		private static readonly object imageLock = new object();
		private static readonly Dictionary<string, byte[]> images = new Dictionary<string, byte[]>();
		private static readonly Queue<string> imageOrder = new Queue<string>();
		private static int imageCounter;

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
			if (helpTemplate == null) helpTemplate = Resources.Load<TextAsset>("vlplayer/remote_help")?.text ?? "说明文件缺失（Resources/vlplayer/remote_help.md）。工具列表见 GET /tools。";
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

		/// <summary>Base addresses (http://host:port), this machine first.</summary>
		public static IReadOnlyList<string> Urls => urls;

		/// <summary>
		/// The one sentence to paste into any agent: where the manual is and the token. The token can be shown in
		/// plain text; it only unlocks this player.
		/// </summary>
		public static string AgentPrompt()
		{
			string baseUrl = urls.Count > 0 ? urls[urls.Count - 1] : $"http://127.0.0.1:{Port}";
			return $"请通过 HTTP 远程控制我电脑上的 ReSekai 虚拟演唱会播放器：先用 GET 打开 {baseUrl}/help?token={token} 读完整说明，再按说明调用 {baseUrl}/api/ 下的接口（令牌：{token}）。";
		}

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
			return hosts.Distinct().Select(h => $"http://{h}:{Port}").ToList();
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
						Respond(stream, 400, null, null);
						return;
					}
					IPAddress from = (client.Client.RemoteEndPoint as IPEndPoint)?.Address;
					int status = Handle(method, path, headers, body, from, out byte[] reply, out string type);
					Respond(stream, status, reply, type);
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

		private static void Respond(Stream stream, int status, byte[] body, string type)
		{
			string reason = status == 200 ? "OK" : status == 202 ? "Accepted" : status == 401 ? "Unauthorized" : status == 403 ? "Forbidden"
				: status == 404 ? "Not Found" : status == 405 ? "Method Not Allowed" : status == 409 ? "Conflict" : status == 429 ? "Too Many Requests"
				: status == 500 ? "Internal Server Error" : status == 504 ? "Gateway Timeout" : "Bad Request";
			var header = new StringBuilder();
			header.Append("HTTP/1.1 ").Append(status).Append(' ').Append(reason).Append("\r\n");
			if (body != null) header.Append("Content-Type: ").Append(type ?? JsonType).Append("\r\n");
			if (status == 405) header.Append("Allow: GET, POST\r\n");
			header.Append("Content-Length: ").Append(body?.Length ?? 0).Append("\r\nConnection: close\r\n\r\n");
			byte[] head = Encoding.ASCII.GetBytes(header.ToString());
			stream.Write(head, 0, head.Length);
			if (body != null) stream.Write(body, 0, body.Length);
		}

		private static int Handle(string method, string path, Dictionary<string, string> headers, byte[] body, IPAddress from, out byte[] reply, out string type)
		{
			reply = null;
			type = JsonType;
			int mark = path.IndexOf('?');
			string route = (mark >= 0 ? path.Substring(0, mark) : path).TrimEnd('/');
			Dictionary<string, string> query = ParseQuery(mark >= 0 ? path.Substring(mark + 1) : string.Empty);
			headers.TryGetValue("Host", out string host);
			string baseUrl = "http://" + (string.IsNullOrEmpty(host) ? $"127.0.0.1:{Port}" : host);
			if (method == "GET" && (route == string.Empty || route == "/help"))
			{
				// The manual needs no token: it tells any agent how to connect. With the right token it fills it into the examples.
				bool known = query.TryGetValue("token", out string given) && TokenEquals(given);
				reply = Encoding.UTF8.GetBytes(HelpText(baseUrl, known ? token : null));
				type = MarkdownType;
				return 200;
			}
			if (method == "GET" && route == "/tools")
			{
				reply = Json(new JObject { ["tools"] = ToolList() });
				return 200;
			}
			bool api = route.StartsWith("/api/", StringComparison.Ordinal);
			bool file = route.StartsWith("/files/", StringComparison.Ordinal);
			if (!api && !file && route != "/mcp")
			{
				reply = Json(HttpError("没有这个地址；说明见 GET /help"));
				return 404;
			}
			// Web pages must not reach the player through the browser.
			if (headers.TryGetValue("Origin", out string origin) && !origin.StartsWith("http://127.0.0.1", StringComparison.Ordinal)
				&& !origin.StartsWith("http://localhost", StringComparison.Ordinal)) return 403;
			if (!Authorize(headers, query, from))
			{
				reply = Json(HttpError("令牌不对或没给：加请求头 Authorization: Bearer <令牌>，或在地址后加 ?token=<令牌>"));
				return 401;
			}
			if (file) return ServeImage(method, route.Substring("/files/".Length), out reply, out type);
			if (api) return HandleApi(method, route.Substring("/api/".Length), query, body, baseUrl, out reply);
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
						["instructions"] = "ReSekai 虚拟演唱会播放器。完整说明（坐标、关键帧行为、构图、例子）请调用 help 工具（同 GET /help）。先调用 status。列表页用 list_lives、enter_live 进入演出（会先下载），"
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
					Call call = RunCall(tool, parameters["arguments"] as JObject ?? new JObject(), true);
					reply = Json(RpcResult(id, new JObject { ["content"] = call.Content, ["isError"] = call.IsError }));
					return 200;
				default:
					reply = Json(RpcError(id, -32601, "不支持：" + request["method"]));
					return 200;
			}
		}

		/// <summary>
		/// Token from the Authorization header or <c>?token=</c>. In LAN mode an address with 5 wrong tokens in a row
		/// waits a minute; only that address, so nobody on the network can lock the owner out. Connections from this
		/// machine are never locked.
		/// </summary>
		private static bool Authorize(Dictionary<string, string> headers, Dictionary<string, string> query, IPAddress from)
		{
			if (from != null && from.IsIPv4MappedToIPv6) from = from.MapToIPv4();
			bool limited = from != null && !IPAddress.IsLoopback(from);
			lock (authLock)
			{
				DateTime now = DateTime.UtcNow;
				(int failures, DateTime lockedUntil) state = default;
				if (limited && authFailures.TryGetValue(from, out state) && now < state.lockedUntil) return false;
				string given = null;
				if (headers.TryGetValue("Authorization", out string header) && header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) given = header.Substring(7).Trim();
				else if (query.TryGetValue("token", out string fromQuery)) given = fromQuery;
				if (TokenEquals(given))
				{
					if (limited) authFailures.Remove(from);
					return true;
				}
				if (!limited) return false;
				if (authFailures.Count > 256) authFailures.Clear();
				authFailures[from] = state.failures + 1 >= 5 ? (0, now.AddMinutes(1)) : (state.failures + 1, default(DateTime));
				return false;
			}
		}

		/// <summary>Constant-time comparison with the current token.</summary>
		private static bool TokenEquals(string given)
		{
			string expected = token;
			if (string.IsNullOrEmpty(given) || expected.Length < 16) return false;
			byte[] a = Encoding.UTF8.GetBytes(given);
			byte[] b = Encoding.UTF8.GetBytes(expected);
			int diff = a.Length ^ b.Length;
			for (int i = 0; i < a.Length && i < b.Length; i++) diff |= a[i] ^ b[i];
			return diff == 0;
		}

		// ------------------------------------------------------------------ plain HTTP API

		/// <summary>Arguments from the query string (minus the token), then the JSON body on top.</summary>
		private static int HandleApi(string method, string name, Dictionary<string, string> query, byte[] body, string baseUrl, out byte[] reply)
		{
			reply = null;
			if (method != "GET" && method != "POST") return 405;
			var args = new JObject();
			foreach (KeyValuePair<string, string> pair in query)
			{
				if (pair.Key != "token") args[pair.Key] = QueryValue(pair.Value);
			}
			string text = method == "POST" && body != null ? Encoding.UTF8.GetString(body).Trim() : string.Empty;
			if (text.Length > 0)
			{
				JToken parsed;
				try
				{
					parsed = JToken.Parse(text);
				}
				catch (Exception)
				{
					reply = Json(HttpError("请求体不是合法的 JSON"));
					return 400;
				}
				if (!(parsed is JObject fields))
				{
					reply = Json(HttpError("请求体要是 JSON 对象，例如 {\"time\":12.5}"));
					return 400;
				}
				foreach (JProperty field in fields.Properties()) args[field.Name] = field.Value;
			}
			if (name == "batch") return RunBatch(args, baseUrl, out reply);
			Tool tool = Tools().FirstOrDefault(t => t.Name == name);
			if (tool == null)
			{
				reply = Json(HttpError($"没有这个工具：{name}。可用：{string.Join("、", Tools().Select(t => t.Name))}、batch；说明见 GET /help"));
				return 404;
			}
			Call call = RunCall(tool, args, false);
			reply = Json(CallReply(call, baseUrl));
			return call.IsError ? call.Status : 200;
		}

		private static int RunBatch(JObject args, string baseUrl, out byte[] reply)
		{
			if (!(args["calls"] is JArray list) || list.Count == 0)
			{
				reply = Json(HttpError("batch 需要 calls：[{\"tool\":\"工具名\",\"args\":{…}}, …]"));
				return 400;
			}
			if (list.Count > MaxBatch)
			{
				reply = Json(HttpError($"batch 一次最多 {MaxBatch} 个调用"));
				return 400;
			}
			bool stopOnError = args["stop_on_error"]?.Type != JTokenType.Boolean || (bool)args["stop_on_error"];
			var results = new JArray();
			bool allOk = true;
			foreach (JToken item in list)
			{
				string name = (item as JObject)?["tool"]?.ToString();
				Tool tool = Tools().FirstOrDefault(t => t.Name == name);
				JObject result = tool == null
					? new JObject { ["ok"] = false, ["tool"] = name, ["error"] = "没有这个工具" }
					: CallReply(RunCall(tool, item["args"] as JObject ?? new JObject(), false), baseUrl);
				results.Add(result);
				if (!(bool)result["ok"])
				{
					allOk = false;
					if (stopOnError) break;
				}
			}
			reply = Json(new JObject { ["ok"] = allOk, ["done"] = results.Count, ["total"] = list.Count, ["results"] = results });
			return 200;
		}

		/// <summary>Hands the call to the main thread and waits for it.</summary>
		private static Call RunCall(Tool tool, JObject args, bool forMcp)
		{
			var call = new Call(tool, args, forMcp);
			calls.Enqueue(call);
			if (!call.Finished.Wait(TimeSpan.FromSeconds(CallTimeoutSec)))
			{
				call.Abandoned = true;
				call.Fail("超时：程序可能在后台或卡住了", 504);
			}
			return call;
		}

		private static JObject CallReply(Call call, string baseUrl)
		{
			var o = new JObject { ["ok"] = !call.IsError, ["tool"] = call.Tool.Name };
			if (call.IsError)
			{
				o["error"] = call.Error;
				return o;
			}
			if (call.Result != null) o["result"] = call.Result;
			if (call.Messages.Count > 0) o["message"] = string.Join("\n", call.Messages);
			// The token is in the address so that agents which can only open a URL can fetch the picture.
			if (call.Images.Count > 0) o["image"] = $"{baseUrl}/files/{call.Images[0]}?token={Uri.EscapeDataString(token)}";
			return o;
		}

		private static string StoreImage(byte[] jpg)
		{
			lock (imageLock)
			{
				string name = $"shot-{++imageCounter:D5}.jpg";
				images[name] = jpg;
				imageOrder.Enqueue(name);
				while (imageOrder.Count > MaxImages) images.Remove(imageOrder.Dequeue());
				return name;
			}
		}

		private static int ServeImage(string method, string name, out byte[] reply, out string type)
		{
			type = JsonType;
			reply = null;
			if (method != "GET") return 405;
			lock (imageLock)
			{
				images.TryGetValue(name, out reply);
			}
			if (reply == null)
			{
				reply = Json(HttpError($"图片不存在或已过期（只保留最近 {MaxImages} 张），重新截图"));
				return 404;
			}
			type = "image/jpeg";
			return 200;
		}

		private static Dictionary<string, string> ParseQuery(string query)
		{
			var result = new Dictionary<string, string>(StringComparer.Ordinal);
			foreach (string pair in query.Split('&'))
			{
				if (pair.Length == 0) continue;
				int eq = pair.IndexOf('=');
				string key = Uri.UnescapeDataString((eq >= 0 ? pair.Substring(0, eq) : pair).Replace('+', ' '));
				result[key] = eq >= 0 ? Uri.UnescapeDataString(pair.Substring(eq + 1).Replace('+', ' ')) : string.Empty;
			}
			return result;
		}

		/// <summary>Numbers, true/false/null, [arrays] and {objects} as JSON; anything else as text.</summary>
		private static JToken QueryValue(string text)
		{
			string t = text.Trim();
			if (t.Length > 0 && (char.IsDigit(t[0]) || t[0] == '-' || t[0] == '[' || t[0] == '{' || t[0] == '"' || t == "true" || t == "false" || t == "null"))
			{
				try
				{
					return JToken.Parse(t);
				}
				catch (Exception)
				{
				}
			}
			return text;
		}

		private static JObject HttpError(string message) => new JObject { ["ok"] = false, ["error"] = message };

		private static JArray ToolList() =>
			new JArray(Tools().Select(t => new JObject { ["name"] = t.Name, ["description"] = t.Description, ["input_schema"] = t.Schema }));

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
			/// <summary>MCP clients get pictures inline (base64); HTTP clients get an address.</summary>
			public readonly bool ForMcp;
			public readonly JArray Content = new JArray();
			public readonly List<string> Messages = new List<string>();
			public readonly List<string> Images = new List<string>();
			public readonly ManualResetEventSlim Finished = new ManualResetEventSlim();
			public volatile bool Abandoned;
			public JToken Result;
			public bool IsError;
			public string Error;
			public int Status = 200;

			public Call(Tool tool, JObject args, bool forMcp)
			{
				Tool = tool;
				Args = args;
				ForMcp = forMcp;
			}

			public void Text(string text)
			{
				Messages.Add(text);
				Content.Add(new JObject { ["type"] = "text", ["text"] = text });
			}

			public void Json(JToken value)
			{
				Result = value;
				Content.Add(new JObject { ["type"] = "text", ["text"] = value.ToString(Newtonsoft.Json.Formatting.None) });
			}

			public void Image(byte[] jpg)
			{
				Images.Add(StoreImage(jpg));
				if (ForMcp) Content.Add(new JObject { ["type"] = "image", ["data"] = Convert.ToBase64String(jpg), ["mimeType"] = "image/jpeg" });
			}

			/// <param name="status">HTTP status for the plain API: 400 bad arguments, 409 wrong state, 504 timeout.</param>
			public void Fail(string message, int status)
			{
				lock (Content)
				{
					if (IsError) return;
					IsError = true;
					Error = message;
					Status = status;
					Content.Clear();
					Content.Add(new JObject { ["type"] = "text", ["text"] = message });
				}
			}
		}

		/// <summary>Bad arguments 400, wrong state 409, missing file 404, anything else 500.</summary>
		private static int StatusFor(Exception ex) =>
			ex is ArgumentException || ex is FormatException || ex is InvalidCastException || ex is OverflowException ? 400
			: ex is FileNotFoundException ? 404
			: ex is InvalidOperationException ? 409
			: 500;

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
				call.Fail(ex.Message, StatusFor(ex));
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
					call.Fail(ex.Message, StatusFor(ex));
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
					Description = "完整使用说明（同 GET /help）：调用方式、坐标和时间约定、关键帧的确切行为、工作流程、构图建议、限制。第一次使用先读。" },
				new Tool { Name = "status", Run = (r, c) => r.Status(c), Schema = Schema("{}"),
					Description = "当前状态：在列表页还是演出里、播放时间、章节（每首歌和 MC 的起止秒数）、机位、角色名单（cast）、录制进度。" },
				new Tool { Name = "list_lives", Run = (r, c) => r.ListLives(c),
					Schema = Schema("{\"query\":{\"type\":\"string\",\"description\":\"名称或编号的一部分\"},\"limit\":{\"type\":\"integer\",\"default\":30}}"),
					Description = "在列表页查找演出，返回编号、名称和节目单（JSON）。" },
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
				new Tool { Name = "keyframes", Run = (r, c) => r.EditKeyframes(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"list\",\"set\",\"add\",\"update\",\"delete\",\"clear\",\"undo\",\"redo\",\"save_scheme\",\"load_scheme\",\"list_schemes\",\"delete_scheme\"],\"default\":\"list\"},"
						+ "\"keyframes\":{\"type\":\"array\",\"items\":{\"type\":\"object\"},\"description\":\"set：整套替换（一步可撤销）。每项 {time, position, look_at 或 forward, fov, roll, follow, ease}，格式同 list 的输出\"},"
						+ "\"name\":{\"type\":\"string\",\"description\":\"方案名（save_scheme、load_scheme、delete_scheme）\"},"
						+ "\"forward\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"镜头朝向 [x,y,z]，可代替 look_at\"},"
						+ "\"use_keyframes\":{\"type\":\"boolean\",\"description\":\"同时打开或关闭关键帧机位\"},"
						+ "\"index\":{\"type\":\"integer\",\"description\":\"关键帧序号，从 1 开始（update、delete）\"},"
						+ "\"time\":{\"type\":\"number\",\"description\":\"秒。add 默认为当前时间；update 时把关键帧移到这一秒\"},"
						+ "\"position\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"相机位置 [x,y,z]\"},"
						+ "\"look_at\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"看向的点 [x,y,z]\"},"
						+ "\"fov\":{\"type\":\"number\"},\"roll\":{\"type\":\"number\"},"
						+ "\"follow\":{\"type\":\"integer\",\"description\":\"跟随第几个角色，0 为不跟随\"},"
						+ "\"ease\":{\"type\":\"string\",\"enum\":[\"smooth\",\"linear\",\"ease\",\"cut\"],\"description\":\"从上一个关键帧到这一个怎么走：平滑、匀速、缓入缓出、硬切\"}}"),
					Description = "编辑镜头关键帧（和界面上的是同一份，自动保存）：list 列出、set 整套替换、add/update/delete 单个、clear、undo/redo，以及命名方案 save_scheme/load_scheme/list_schemes/delete_scheme。改用户的关键帧前先 save_scheme 备份。ease=cut 是切镜。" },
				new Tool { Name = "screenshot", Run = (r, c) => r.Screenshot(c),
					Schema = Schema("{\"time\":{\"type\":\"number\",\"description\":\"先暂停并跳到这一秒\"},\"width\":{\"type\":\"integer\",\"default\":960},"
						+ "\"ui\":{\"type\":\"boolean\",\"default\":false,\"description\":\"截整个屏幕（含界面），否则只截舞台画面\"}}"),
					Description = "截图（JPG），附带各角色名字、头部在图中的像素位置、世界坐标、离镜头的距离和脸的朝向（正面/侧面/背面）。HTTP 返回图片地址，MCP 直接返回图片。" },
				new Tool { Name = "characters", Run = (r, c) => r.Characters(c),
					Schema = Schema("{\"time\":{\"type\":\"number\",\"description\":\"秒；time、times、start/end 都不给就取当前时刻\"},"
						+ "\"times\":{\"type\":\"array\",\"items\":{\"type\":\"number\"},\"description\":\"一次取多个时刻\"},"
						+ "\"start\":{\"type\":\"number\"},\"end\":{\"type\":\"number\"},\"step\":{\"type\":\"number\",\"default\":0.5,\"description\":\"和 start、end 一起用：每隔多少秒取一次\"},"
						+ "\"width\":{\"type\":\"integer\",\"default\":960,\"description\":\"head_px 按这个宽度的画面算\"}}"),
					Description = "不截图，取各角色的头部和腰部位置、脸的朝向，以及在机位画面里的位置；一次最多 200 个时刻，每个约 0.05–0.3 秒（看画质设置），比截图快得多。开着关键帧机位时，每个时刻的机位按关键帧算，可以用来检查整段运镜的构图。" },
				new Tool { Name = "record", Run = (r, c) => r.Record(c),
					Schema = Schema("{\"action\":{\"type\":\"string\",\"enum\":[\"start\",\"cancel\"],\"default\":\"start\"},"
						+ "\"start\":{\"type\":\"number\",\"description\":\"秒\"},\"end\":{\"type\":\"number\",\"description\":\"秒\"},"
						+ "\"format\":{\"type\":\"string\",\"enum\":[\"mp4\",\"jpg\",\"png\"],\"default\":\"mp4\"},"
						+ "\"height\":{\"type\":\"integer\",\"enum\":[360,540,720,1080,1440,2160,2880,4320],\"default\":1080,\"description\":\"360、540 只用于 jpg/png（分析用）\"},\"fps\":{\"type\":\"integer\",\"enum\":[30,60],\"default\":60},"
						+ "\"output_dir\":{\"type\":\"string\",\"description\":\"只用于这一次的输出文件夹（完整路径）；不给就用程序设置里的\"},"
						+ "\"audio\":{\"type\":\"boolean\",\"default\":true,\"description\":\"录声音和 MC 口型，要先实时播放一遍\"},"
						+ "\"use_keyframes\":{\"type\":\"boolean\",\"default\":false,\"description\":\"按用户的镜头关键帧运动，否则用当前机位\"},"
						+ "\"quality\":{\"type\":\"object\",\"description\":\"只用于这一次的画质，字段同 quality 工具；没给的取录制画质\"}}"),
					Description = "录制视频或图片序列，用当前机位（或跟随设置）。立刻返回，用 status 看进度和输出路径；cancel 会保留已渲染的部分（编码器 10 秒内收不完尾就不保留）。" },
				new Tool { Name = "quality", Run = (r, c) => r.Quality(c),
					Schema = Schema("{\"target\":{\"type\":\"string\",\"enum\":[\"preview\",\"record\"],\"default\":\"preview\",\"description\":\"改观看画质还是录制画质\"},"
						+ "\"preset\":{\"type\":\"string\",\"enum\":[\"original\",\"high\",\"best\",\"extreme\"],\"description\":\"先套用预设（原版/高/最佳/极限），再改下面给出的项\"},"
						+ "\"super_sample\":{\"type\":\"number\",\"description\":\"超采样倍数 1–4（按输出尺寸的这个倍数渲染再缩小）\"},\"smaa\":{\"type\":\"boolean\"},"
						+ "\"msaa\":{\"type\":\"integer\",\"enum\":[1,2,4,8]},"
						+ "\"aniso\":{\"type\":\"integer\",\"enum\":[0,2,4,8,16]},"
						+ "\"lod_bias\":{\"type\":\"number\",\"description\":\"模型细节，游戏原值 0.3\"},\"bloom\":{\"type\":\"number\",\"description\":\"泛光倍数，1 为原样\"},"
						+ "\"dither\":{\"type\":\"boolean\"},\"monitor\":{\"type\":\"integer\",\"enum\":[0,1,2,3],\"description\":\"舞台大屏 低/中/高/极高\"},"
						+ "\"codec\":{\"type\":\"string\",\"enum\":[\"h264\",\"h265\",\"h265_gpu\"],\"description\":\"h265_gpu 用 NVIDIA 显卡编码，快得多\"},\"crf\":{\"type\":\"integer\",\"description\":\"0–51，越小越清晰\"},"
						+ "\"ten_bit\":{\"type\":\"boolean\"},\"chroma444\":{\"type\":\"boolean\"},\"encoder_preset\":{\"type\":\"string\",\"enum\":[\"fast\",\"medium\",\"slow\",\"veryslow\"]},"
						+ "\"png16\":{\"type\":\"boolean\",\"description\":\"PNG 序列存 16 位\"}}"),
					Description = "查看或修改画质：观看用一套（要实时），录制用一套（不在乎速度）。不给参数只返回当前设置。" },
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

		private static JArray Vec(Vector3 v, int digits = 2) => new JArray(Math.Round(v.x, digits), Math.Round(v.y, digits), Math.Round(v.z, digits));

		private static Vector3 ToVec(JToken token)
		{
			if (!(token is JArray a) || a.Count != 3) throw new ArgumentException("坐标要写成 [x,y,z]");
			return new Vector3((float)a[0], (float)a[1], (float)a[2]);
		}

		private IEnumerator Help(Call c)
		{
			c.Text(HelpText($"http://127.0.0.1:{Port}", token));
			yield break;
		}

		/// <summary>The manual (Resources/vlplayer/remote_help.md) with this player's address and, when known, its token.</summary>
		private static string HelpText(string baseUrl, string knownToken) => (helpTemplate ?? string.Empty)
			.Replace("{{BASE}}", baseUrl).Replace("{{PORT}}", Port.ToString()).Replace("{{TOKEN}}", knownToken ?? "<令牌>").Replace("{{VERSION}}", appVersion);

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
				o["cast"] = Cast(p);
				o["camera"] = CameraState(p);
				o["quality"] = new JObject
				{
					["active"] = p.ActiveQuality?.Summary(), ["output_size"] = new JArray(p.CurrentOutputSize.x, p.CurrentOutputSize.y),
					["render_size"] = new JArray(p.RenderSize.x, p.RenderSize.y)
				};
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

		/// <summary>Name from the game's character table (e.g. 初音ミク); null when the table is not loaded.</summary>
		private static string CharacterName(int id)
		{
			try
			{
				MasterGameCharacter m = CP.SingletonMonoBehaviour<MasterDataManager>.Instance?.GetMasterGameCharacter(id);
				string name = m != null ? (m.firstName ?? string.Empty) + (m.givenName ?? string.Empty) : string.Empty;
				return name.Length > 0 ? name : null;
			}
			catch (Exception)
			{
				return null;
			}
		}

		private static JArray Cast(VLPlayerController p)
		{
			var list = new JArray();
			for (int i = 0; i < p.VlResource.CharacterCount; i++)
			{
				Sekai.Core.CharacterModel ch = p.VlResource.GetCharacterAtIndex(i);
				if (ch != null) list.Add(new JObject { ["n"] = i + 1, ["id"] = ch.CharacterDataId, ["name"] = CharacterName(ch.CharacterDataId) });
			}
			return list;
		}

		/// <summary>
		/// One performer as the camera sees them. facing compares where the face points (the game's own face-front
		/// direction) with the direction to the camera: front above 0.5, back below -0.3.
		/// </summary>
		private static JObject DescribeCharacter(int index, Sekai.Core.CharacterModel ch, Camera cam, int width, int height)
		{
			Vector3 head = ch.HeadJoint != null ? ch.HeadJoint.transform.position : ch.transform.position + Vector3.up * 1.4f;
			Vector3 view = cam.WorldToViewportPoint(head);
			bool inPicture = view.z > 0f && view.x >= 0f && view.x <= 1f && view.y >= 0f && view.y <= 1f;
			var o = new JObject
			{
				["n"] = index + 1, ["id"] = ch.CharacterDataId, ["name"] = CharacterName(ch.CharacterDataId),
				["head_world"] = Vec(head),
				["hip_world"] = ch.Hip != null ? Vec(ch.Hip.transform.position) : null,
				["head_px"] = inPicture ? new JArray(Mathf.RoundToInt(view.x * width), Mathf.RoundToInt((1f - view.y) * height)) : null,
				["distance"] = Math.Round(view.z, 2)
			};
			if (ch.HeadTransform != null)
			{
				Vector3 face = ch.HeadTransform.forward;
				Vector3 toCamera = cam.transform.position - head;
				float dot = toCamera.sqrMagnitude > 1e-6f ? Vector3.Dot(face.normalized, toCamera.normalized) : 0f;
				o["face_dir"] = new JArray(Math.Round(face.x, 2), Math.Round(face.y, 2), Math.Round(face.z, 2));
				o["facing"] = dot > 0.5f ? "front" : dot < -0.3f ? "back" : "side";
				o["facing_dot"] = Math.Round(dot, 2);
			}
			return o;
		}

		private IEnumerator ListLives(Call c)
		{
			string query = (string)c.Args["query"] ?? string.Empty;
			int limit = Mathf.Clamp((int?)c.Args["limit"] ?? 30, 1, 200);
			if (!VLBootDashboard.IsMasterLoaded) throw new InvalidOperationException("演出列表还没加载（在列表页等一下或先同步）");
			var found = VLBootDashboard.FindLives(query).ToList();
			var lives = new JArray();
			foreach (var vl in found.Take(limit))
			{
				lives.Add(new JObject
				{
					["id"] = vl.id, ["name"] = vl.name,
					["setlist"] = new JArray(VLBootDashboard.DescribeSetlist(vl).Select(line => line.Replace(".  ", ". ")).Cast<object>().ToArray())
				});
			}
			c.Json(new JObject { ["total"] = found.Count, ["shown"] = lives.Count, ["lives"] = lives });
			yield break;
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

		private static readonly string[] EaseNames = { "smooth", "linear", "ease", "cut" };

		private static VLReplayTimeline.KeyEase ParseEase(JToken token)
		{
			int i = Array.IndexOf(EaseNames, ((string)token ?? string.Empty).ToLowerInvariant());
			if (i < 0) throw new ArgumentException("ease 只能是 smooth、linear、ease、cut");
			return (VLReplayTimeline.KeyEase)i;
		}

		private static VLReplayTimeline.CameraKeyframe KeyAt(VLReplayTimeline tl, JObject a)
		{
			if (a["index"] == null) throw new ArgumentException("需要 index（从 1 开始）");
			int index = (int)a["index"];
			if (index < 1 || index > tl.Keyframes.Count) throw new ArgumentException($"index 要在 1 到 {tl.Keyframes.Count} 之间");
			return tl.Keyframes[index - 1];
		}

		private static bool HasPose(JObject a) => a["position"] != null || a["look_at"] != null || a["forward"] != null || a["fov"] != null || a["roll"] != null || a["follow"] != null;

		/// <summary>The basis keyframe (or the current camera) with the given position / look_at / fov / roll / follow applied.</summary>
		private static VLReplayTimeline.CameraKeyframe PoseFrom(VLPlayerController p, JObject a, VLReplayTimeline.CameraKeyframe basis)
		{
			VLFreeCamera cam = p.FreeCamera;
			Vector3 pos = basis?.Position ?? cam.Position;
			Quaternion rot = basis?.Rotation ?? cam.CurrentRotation;
			float fov = basis?.fov ?? cam.FieldOfView;
			float roll = basis?.roll ?? cam.Roll;
			int follow = basis?.lockOnCharIndex ?? cam.LockOnCharacterIndex;
			if (a["position"] != null) pos = ToVec(a["position"]);
			if (a["roll"] != null) roll = Mathf.Clamp((float)a["roll"], -45f, 45f);
			Vector3 euler = rot.eulerAngles;
			if (a["look_at"] != null || a["forward"] != null)
			{
				Vector3 dir = a["look_at"] != null ? ToVec(a["look_at"]) - pos : ToVec(a["forward"]);
				if (dir.sqrMagnitude < 1e-6f) throw new ArgumentException(a["look_at"] != null ? "look_at 和 position 重合" : "forward 不能是零向量");
				euler = Quaternion.LookRotation(dir.normalized, Vector3.up).eulerAngles;
				follow = -1;
			}
			rot = Quaternion.Euler(euler.x, euler.y, roll);
			if (a["fov"] != null) fov = Mathf.Clamp((float)a["fov"], 10f, 110f);
			if (a["follow"] != null)
			{
				int f = (int)a["follow"];
				if (f < 0 || f > p.VlResource.CharacterCount) throw new ArgumentException($"follow 要在 0 到 {p.VlResource.CharacterCount} 之间");
				follow = f - 1;
			}
			return new VLReplayTimeline.CameraKeyframe { Position = pos, Rotation = rot, fov = fov, roll = roll, lockOnCharIndex = follow };
		}

		private static JObject KeyframeList(VLPlayerController p)
		{
			VLReplayTimeline tl = p.ReplayTimeline;
			var list = new JArray();
			for (int i = 0; i < tl.Keyframes.Count; i++)
			{
				var k = tl.Keyframes[i];
				int ease = (int)k.ease;
				list.Add(new JObject
				{
					["index"] = i + 1, ["time"] = Math.Round((k.timeMs - p.Clock.StartMs) / 1000.0, 3),
					["ease"] = ease >= 0 && ease < EaseNames.Length ? EaseNames[ease] : ease.ToString(),
					["position"] = Vec(k.Position, 3), ["forward"] = Vec(k.Rotation * Vector3.forward, 4),
					["fov"] = Math.Round(k.fov, 2), ["roll"] = Math.Round(k.roll, 2), ["follow"] = k.lockOnCharIndex + 1
				});
			}
			return new JObject
			{
				["keyframes"] = list, ["use_keyframes"] = tl.PathPlaybackEnabled, ["can_undo"] = tl.CanUndo, ["can_redo"] = tl.CanRedo,
				["schemes"] = new JArray(VLReplayTimeline.ListSchemes(p.VirtualLiveId).Cast<object>().ToArray())
			};
		}

		private IEnumerator EditKeyframes(Call c)
		{
			VLPlayerController p = IdlePlayer();
			VLReplayTimeline tl = p.ReplayTimeline;
			JObject a = c.Args;
			string action = (string)a["action"] ?? "list";
			switch (action)
			{
				case "list":
					break;
				case "add":
				{
					long t = a["time"] != null ? Ms(p, a["time"]) : p.Clock.CurrentTimeMs;
					if (t < p.Clock.StartMs || t > p.Clock.EndMs) throw new ArgumentException("time 超出演出范围");
					var pose = PoseFrom(p, a, null);
					var k = tl.AddOrUpdateKeyframe(t, pose.Position, pose.Rotation, pose.fov, pose.roll, pose.lockOnCharIndex);
					if (a["ease"] != null) tl.SetEase(k, ParseEase(a["ease"]));
					break;
				}
				case "update":
				{
					var k = KeyAt(tl, a);
					if (HasPose(a))
					{
						var pose = PoseFrom(p, a, k);
						tl.AddOrUpdateKeyframe(k.timeMs, pose.Position, pose.Rotation, pose.fov, pose.roll, pose.lockOnCharIndex);
					}
					if (a["ease"] != null) tl.SetEase(k, ParseEase(a["ease"]));
					if (a["time"] != null)
					{
						long t = Ms(p, a["time"]);
						if (t < p.Clock.StartMs || t > p.Clock.EndMs) throw new ArgumentException("time 超出演出范围");
						if (t != k.timeMs && !tl.MoveKeyframe(k, t)) throw new ArgumentException("那一帧已经有关键帧");
					}
					break;
				}
				case "set": tl.ReplaceKeyframes(ParseKeyframeSet(p, a["keyframes"])); break;
				case "delete": tl.RemoveKeyframe(KeyAt(tl, a)); break;
				case "clear": tl.ClearKeyframes(); break;
				case "undo": if (!tl.Undo()) throw new InvalidOperationException("没有可以撤销的操作"); break;
				case "redo": if (!tl.Redo()) throw new InvalidOperationException("没有可以重做的操作"); break;
				case "save_scheme": tl.SaveScheme(p.VirtualLiveId, p.VirtualLiveName, SchemeName(a)); break;
				case "load_scheme":
					if (!VLReplayTimeline.ListSchemes(p.VirtualLiveId).Contains(SchemeName(a))) throw new FileNotFoundException("没有这个方案，见 list_schemes");
					tl.LoadScheme(p.VirtualLiveId, SchemeName(a));
					break;
				case "delete_scheme": VLReplayTimeline.DeleteScheme(p.VirtualLiveId, SchemeName(a)); break;
				case "list_schemes": break;
				default: throw new ArgumentException("action 不对，见 help");
			}
			if (a["use_keyframes"] != null) tl.PathPlaybackEnabled = (bool)a["use_keyframes"];
			if (action != "list" && action != "list_schemes" && action != "save_scheme" && action != "delete_scheme") p.SaveKeyframes();
			for (int i = 0; i < 2; i++) yield return null;
			c.Json(KeyframeList(p));
		}

		private static string SchemeName(JObject a)
		{
			string name = VLReplayTimeline.CleanSchemeName((string)a["name"]);
			if (name.Length == 0) throw new ArgumentException("需要 name（方案名）");
			return name;
		}

		/// <summary>The keyframes of a set call, checked and sorted. Fields as in list; fov, roll and follow default to 50, 0 and none.</summary>
		private static List<VLReplayTimeline.CameraKeyframe> ParseKeyframeSet(VLPlayerController p, JToken token)
		{
			if (!(token is JArray items)) throw new ArgumentException("set 需要 keyframes 数组（每项格式同 list 的 keyframes）");
			var keys = new List<VLReplayTimeline.CameraKeyframe>();
			foreach (JToken item in items)
			{
				int n = keys.Count + 1;
				if (!(item is JObject k)) throw new ArgumentException($"第 {n} 个关键帧不是对象");
				if (k["time"] == null || k["position"] == null || (k["look_at"] == null && k["forward"] == null))
					throw new ArgumentException($"第 {n} 个关键帧要有 time、position，以及 look_at 或 forward");
				long t = Ms(p, k["time"]);
				if (t < p.Clock.StartMs || t > p.Clock.EndMs) throw new ArgumentException($"第 {n} 个关键帧的 time 超出演出范围");
				var basis = new VLReplayTimeline.CameraKeyframe { Position = Vector3.zero, Rotation = Quaternion.identity, fov = 50f, roll = 0f, lockOnCharIndex = -1 };
				VLReplayTimeline.CameraKeyframe key;
				try
				{
					key = PoseFrom(p, k, basis);
				}
				catch (ArgumentException ex)
				{
					throw new ArgumentException($"第 {n} 个关键帧：{ex.Message}");
				}
				key.timeMs = t;
				key.ease = k["ease"] != null ? ParseEase(k["ease"]) : VLReplayTimeline.KeyEase.Smooth;
				keys.Add(key);
			}
			keys.Sort((x, y) => x.timeMs.CompareTo(y.timeMs));
			for (int i = 1; i < keys.Count; i++)
			{
				if (keys[i].timeMs - keys[i - 1].timeMs <= VLReplayTimeline.SameKeyframeMs)
					throw new ArgumentException($"{Sec(keys[i].timeMs - p.Clock.StartMs)} 秒附近有两个关键帧（间隔至少 0.01 秒）");
			}
			return keys;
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
					// The recorder's pass, so the picture matches the video (including fades and supersampling).
					var material = new Material(Resources.Load<Shader>("vlplayer/vlcapture"));
					VLRenderQuality.Configure(material, source, width, height, p.VlFrontView.VisibleFade, 0f, false);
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
				people.Add(DescribeCharacter(i, ch, main, width, height));
			}
			c.Image(jpg);
			c.Json(new JObject
			{
				["time"] = Sec(p.Clock.CurrentTimeMs - p.Clock.StartMs), ["size"] = new JArray(width, height),
				["chapter"] = p.ReplayTimeline.GetChapterAt(p.Clock.CurrentTimeMs)?.label, ["camera"] = CameraState(p), ["characters"] = people
			});
		}

		// Three frames each: 0.05–0.3 s depending on the picture settings, so 200 stay well inside the call timeout.
		private const int MaxSamples = 200;

		/// <summary>Positions without pictures: seek, let the animation settle for three frames, read the joints.</summary>
		private IEnumerator Characters(Call c)
		{
			VLPlayerController p = ReadyPlayer();
			JObject a = c.Args;
			var times = new List<double>();
			if (a["times"] is JArray list)
			{
				foreach (JToken t in list) times.Add((double)t);
			}
			else if (a["start"] != null || a["end"] != null)
			{
				if (a["start"] == null || a["end"] == null) throw new ArgumentException("start 和 end 要一起给");
				double start = (double)a["start"], end = (double)a["end"], step = (double?)a["step"] ?? 0.5;
				if (step < 1.0 / 60.0) throw new ArgumentException("step 至少 1/60 秒");
				if (end < start) throw new ArgumentException("end 要大于 start");
				for (int i = 0; start + i * step <= end + 1e-6 && times.Count <= MaxSamples; i++) times.Add(Math.Round(start + i * step, 4));
			}
			else if (a["time"] != null)
			{
				times.Add((double)a["time"]);
			}
			if (times.Count > MaxSamples) throw new ArgumentException($"一次最多 {MaxSamples} 个时刻，分几次取");
			int width = Mathf.Clamp((int?)a["width"] ?? 960, 64, 7680);
			Vector2Int size = p.CurrentOutputSize;
			int height = Mathf.Max(2, Mathf.RoundToInt(width * (float)size.y / Mathf.Max(1, size.x)));
			var samples = new JArray();
			if (times.Count == 0)
			{
				samples.Add(Sample(p, width, height));
			}
			else
			{
				if (p.IsRecorderBusy) throw new InvalidOperationException("录制中不能跳转");
				long backMs = p.Clock.CurrentTimeMs;
				bool wasPaused = p.Clock.IsPaused;
				p.SetPaused(true);
				foreach (double t in times)
				{
					p.Seek(Ms(p, t));
					for (int i = 0; i < 3; i++) yield return null;
					if (c.Abandoned) yield break;
					samples.Add(Sample(p, width, height));
				}
				// Leave the playhead where it was.
				p.Seek(backMs);
				p.SetPaused(wasPaused);
				yield return null;
			}
			c.Json(new JObject { ["count"] = samples.Count, ["size"] = new JArray(width, height), ["samples"] = samples });
		}

		private static JObject Sample(VLPlayerController p, int width, int height)
		{
			Camera main = p.VirtualLiveCameraManager.Camera;
			var people = new JArray();
			for (int i = 0; i < p.VlResource.CharacterCount; i++)
			{
				Sekai.Core.CharacterModel ch = p.VlResource.GetCharacterAtIndex(i);
				if (ch == null || !ch.gameObject.activeInHierarchy) continue;
				people.Add(DescribeCharacter(i, ch, main, width, height));
			}
			return new JObject
			{
				["time"] = Math.Round((p.Clock.CurrentTimeMs - p.Clock.StartMs) / 1000.0, 3),
				["chapter"] = p.ReplayTimeline.GetChapterAt(p.Clock.CurrentTimeMs)?.label,
				["camera"] = new JObject { ["position"] = Vec(main.transform.position), ["forward"] = Vec(main.transform.forward, 3), ["fov"] = Math.Round(main.fieldOfView, 1) },
				["characters"] = people
			};
		}

		private IEnumerator Record(Call c)
		{
			VLPlayerController p = ReadyPlayer();
			VLOfflineRecorder rec = p.Recorder;
			if ((string)c.Args["action"] == "cancel")
			{
				if (!rec.IsBusy) throw new InvalidOperationException("没有在录制");
				rec.Cancel();
				c.Text("正在停止。已渲染的部分会保留，除非编码器 10 秒内收不完尾。");
				yield break;
			}
			if (rec.IsBusy) throw new InvalidOperationException("已经在录制");
			if (c.Args["start"] == null || c.Args["end"] == null) throw new ArgumentException("需要 start 和 end（秒）");
			long startMs = Math.Max(p.Clock.StartMs, Ms(p, c.Args["start"]));
			long endMs = Math.Min(p.Clock.EndMs, Ms(p, c.Args["end"]));
			if (endMs - startMs < 100L) throw new ArgumentException("范围太短或超出演出");

			string format = (string)c.Args["format"] ?? "mp4";
			if (format != "mp4" && format != "jpg" && format != "png") throw new ArgumentException("format 只能是 mp4、jpg、png");
			int height = (int?)c.Args["height"] ?? 1080;
			int[] heights = format == "mp4" ? new[] { 720, 1080, 1440, 2160, 2880, 4320 } : new[] { 360, 540, 720, 1080, 1440, 2160, 2880, 4320 };
			if (!heights.Contains(height)) throw new ArgumentException($"{format} 的 height 只能是 {string.Join("、", heights)}");
			string outputDir = (string)c.Args["output_dir"];
			if (!string.IsNullOrWhiteSpace(outputDir))
			{
				outputDir = outputDir.Trim().Trim('"');
				if (!Path.IsPathRooted(outputDir)) throw new ArgumentException("output_dir 要写完整路径，例如 E:\\Renders");
				try
				{
					Directory.CreateDirectory(outputDir);
				}
				catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException)
				{
					throw new ArgumentException($"output_dir 用不了：{ex.Message}");
				}
			}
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

			VLQualityProfile quality = VLRenderQuality.Record.Clone();
			if (c.Args["quality"] is JObject qa) ReadQuality(quality, qa, true);
			string encoderProblem = rec.Mode == VLOfflineRecorder.OutputMode.Video ? VLOfflineRecorder.EncoderUnavailableReason(quality) : null;
			if (encoderProblem != null) throw new InvalidOperationException(encoderProblem);
			rec.StartRender(startMs, endMs, (bool?)c.Args["use_keyframes"] ?? false, quality, outputDir);
			if (!rec.IsBusy) throw new InvalidOperationException(rec.LastResult);
			VLQualityProfile fitted = rec.Quality;
			float scale = fitted.superSample;
			int renderWidth = Mathf.RoundToInt(rec.Width * scale), renderHeight = Mathf.RoundToInt(rec.Height * scale);
			c.Json(new JObject
			{
				["started"] = true, ["format"] = format, ["frames"] = rec.CountFrames(startMs, endMs), ["fps"] = rec.Fps,
				["output_size"] = new JArray(rec.Width, rec.Height), ["render_size"] = new JArray(renderWidth, renderHeight),
				["quality"] = fitted.Summary(), ["audio"] = rec.IncludeAudio,
				["output_dir"] = string.IsNullOrWhiteSpace(outputDir) ? VLOfflineRecorder.OutputRoot : outputDir
			});
			c.Text($"已开始：{rec.Width}×{rec.Height} {rec.Fps} 帧，共 {rec.CountFrames(startMs, endMs)} 帧，按 {renderWidth}×{renderHeight} 渲染"
				+ (rec.IncludeAudio ? "，先实时播放一遍录声音" : string.Empty) + "。用 status 看 recorder 的 progress、last_result、last_output。");
		}

		private static readonly string[] PresetNames = { "original", "high", "best", "extreme" };

		private IEnumerator Quality(Call c)
		{
			string target = (string)c.Args["target"] ?? "preview";
			if (target != "preview" && target != "record") throw new ArgumentException("target 只能是 preview 或 record");
			bool forRecording = target == "record";
			VLQualityProfile q = forRecording ? VLRenderQuality.Record : VLRenderQuality.Preview;
			if (ReadQuality(q, c.Args, forRecording))
			{
				VLRenderQuality.Save();
				VLPlayerController p = Player();
				if (!forRecording && p != null && p.Phase == VLPlayerController.PlayerPhase.Ready && !p.IsRecorderBusy) p.ApplyQuality(VLRenderQuality.Preview);
			}
			c.Json(new JObject
			{
				["preview"] = JObject.Parse(JsonUtility.ToJson(VLRenderQuality.Preview)), ["preview_summary"] = VLRenderQuality.Preview.Summary(),
				["record"] = JObject.Parse(JsonUtility.ToJson(VLRenderQuality.Record)), ["record_summary"] = VLRenderQuality.Record.Summary(),
				["max_texture_size"] = SystemInfo.maxTextureSize, ["h265"] = VLRenderQuality.CanUseH265,
				["h265_gpu"] = VLRenderQuality.CanUseGpuEncoder is bool gpu ? (JToken)gpu : "checking"
			});
			yield break;
		}

		/// <summary>Applies the quality fields that are present. Returns whether anything changed.</summary>
		private static bool ReadQuality(VLQualityProfile q, JObject a, bool forRecording)
		{
			bool changed = false;
			if (a["preset"] != null)
			{
				int index = Array.IndexOf(PresetNames, (string)a["preset"]);
				if (index < 0) throw new ArgumentException("preset 只能是 original、high、best、extreme");
				JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(VLRenderQuality.Preset(index, forRecording)), q);
				changed = true;
			}
			if (a["super_sample"] != null) { q.superSample = Mathf.Clamp((float)a["super_sample"], 1f, 4f); changed = true; }
			if (a["smaa"] != null) { q.smaa = (bool)a["smaa"]; changed = true; }
			if (a["msaa"] != null) { q.msaa = Mathf.Clamp((int)a["msaa"], 1, 8); changed = true; }
			if (a["aniso"] != null) { q.aniso = Mathf.Clamp((int)a["aniso"], 0, 16); changed = true; }
			if (a["lod_bias"] != null) { q.lodBias = Mathf.Clamp((float)a["lod_bias"], 0.1f, 16f); changed = true; }
			if (a["bloom"] != null) { q.bloom = Mathf.Clamp((float)a["bloom"], 0f, 4f); changed = true; }
			if (a["dither"] != null) { q.dither = (bool)a["dither"]; changed = true; }
			if (a["monitor"] != null) { q.monitor = Mathf.Clamp((int)a["monitor"], 0, 3); changed = true; }
			if (a["codec"] != null)
			{
				string codec = (string)a["codec"];
				int index = Array.IndexOf(new[] { "h264", "h265", "h265_gpu" }, codec);
				if (index < 0) throw new ArgumentException("codec 只能是 h264、h265 或 h265_gpu");
				q.codec = index;
				changed = true;
			}
			if (a["crf"] != null) { q.crf = Mathf.Clamp((int)a["crf"], 0, 51); changed = true; }
			if (a["ten_bit"] != null) { q.tenBit = (bool)a["ten_bit"]; changed = true; }
			if (a["chroma444"] != null) { q.chroma444 = (bool)a["chroma444"]; changed = true; }
			if (a["encoder_preset"] != null)
			{
				int index = Array.IndexOf(VLRenderQuality.EncoderPresets, (string)a["encoder_preset"]);
				if (index < 0) throw new ArgumentException("encoder_preset 只能是 fast、medium、slow、veryslow");
				q.encoderPreset = index;
				changed = true;
			}
			if (a["png16"] != null) { q.png16 = (bool)a["png16"]; changed = true; }
			return changed;
		}
	}
}
