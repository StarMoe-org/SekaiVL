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
using Sekai;
using Sekai.VLPlayer;

namespace ReSekai
{
	/// <summary>SekaiVL's part of the remote control: its name, the list page tools (list_lives, enter_live, exit_live) and status.</summary>
	public sealed partial class ReSekaiRemote
	{
		static partial void ConfigureCameraApi(ref bool enabled) => enabled = true;

		private const string AgentName = "SekaiVL 虚拟演唱会播放器";

		private const string McpInstructions = "SekaiVL 虚拟演唱会播放器。完整说明（调用方式、动态舞台坐标、关键帧无损编辑与运镜工作流）请先调用 help 工具（同 GET /help，无需令牌）。"
			+ "进入演出后建议先调用 status {\"include\":[\"capabilities\",\"capture_context\"]} 获取版本令牌（version_token）与真实舞台坐标基底；"
			+ "用 export_poses 无渲染高速导出 19 点姿态与舞台事件，用 keyframes 的无损 list / patch_range（dry_run:true 预览、dry_run:false 带 expected_version_token 原子写入并备份）安全编辑，用 contact_sheet 与 record（支持 wav 缓存 audio_cache_id、360p/12fps 预览、临时 keyframes 与 frame_origin_ms）快速验证并录制。";

		private static List<Tool> Tools()
		{
			if (tools != null) return tools;
			tools = new List<Tool>
			{
				new Tool { Name = "help", Run = (r, c) => r.Help(c), Schema = Schema("{}"),
					Description = "完整使用说明（同 GET /help）：调用方式、坐标和时间约定、关键帧的确切行为、工作流程、构图建议、限制。第一次使用先读。" },
				new Tool { Name = "status", Run = (r, c) => r.Status(c),
					Schema = Schema("{\"include\":{\"type\":\"array\",\"items\":{\"type\":\"string\",\"enum\":[\"capabilities\",\"capture_context\"]},\"description\":\"可选扩展：capabilities（契约版本与可用能力）、capture_context（版本令牌/坐标基底/完整相机/画幅/演员）\"}}"),
					Description = "当前状态：在列表页还是演出里、播放时间、章节（每首歌和 MC 的起止秒数）、机位、角色名单（cast）、录制进度；可选 include 返回能力与拍摄上下文。" },
				new Tool { Name = "list_lives", Run = (r, c) => r.ListLives(c),
					Schema = Schema("{\"query\":{\"type\":\"string\",\"description\":\"演出名称、歌名或编号的一部分\"},\"limit\":{\"type\":\"integer\",\"default\":30}}"),
					Description = "在列表页查找演出，返回编号、名称、收录的区服和节目单（JSON）；按歌名找到时另有 song。" },
				new Tool { Name = "enter_live", Run = (r, c) => r.EnterLive(c),
					Schema = Schema("{\"id\":{\"type\":\"integer\"},\"audience\":{\"type\":\"boolean\",\"default\":true,\"description\":\"加载观众席\"}}", "id"),
					Description = "从列表页进入演出（缺资源会先下载）。立刻返回，用 status 看进度，screen 变成 live 且 phase 为 Ready 即可操作。" },
				new Tool { Name = "exit_live", Run = (r, c) => r.ExitLive(c), Schema = Schema("{}"), Description = "退出演出，回到列表页。" }
			};
			tools.AddRange(DownloadTools("live（演出编号）"));
			tools.AddRange(PlayerTools());
			return tools;
		}

		/// <summary>The gamepad's part of status: the focus ring (null when it is not showing) and the mapping.</summary>
		private static void PadStatus(JObject o)
		{
			o["nav"] = ReSekai.ReSekaiGui.NavFocusInfo;
			o["nav_controls"] = ReSekai.ReSekaiGui.NavDump;
			o["gamepad_map"] = ReSekaiGamepad.MapText;
			o["volume"] = Math.Round(ReSekaiAudio.Volume, 3);
		}

		private IEnumerator Status(Call c)
		{
			var o = new JObject { ["update"] = ReSekaiUpdate.ToJson() };
			IReSekaiPlayer p = Player();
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
				PadStatus(o);
				PlayerCameraStatus(o, null, c.Args);
				c.Json(o);
				yield break;
			}
			o["screen"] = "live";
			o["live"] = new JObject { ["id"] = p.ContentId, ["name"] = p.ContentTitle };
			PlayerStatus(o, p);
			PlayerCameraStatus(o, p, c.Args);
			PadStatus(o);
			c.Json(o);
		}

		private IEnumerator ListLives(Call c)
		{
			string query = (string)c.Args["query"] ?? string.Empty;
			int limit = Mathf.Clamp((int?)c.Args["limit"] ?? 30, 1, 200);
			if (!VLBootDashboard.IsLoaded) throw new InvalidOperationException("演出列表尚未加载，请在列表页稍候或先同步");
			var found = VLCatalog.Find(query).ToList();
			var lives = new JArray();
			foreach (VLLive vl in found.Take(limit))
			{
				VLCatalog.Matches(vl, query, out string song);
				var entry = new JObject
				{
					["id"] = vl.Key, ["name"] = vl.Name, ["servers"] = new JArray(vl.Owners.Select(o => o.Key).ToArray()),
					["setlist"] = new JArray(VLBootDashboard.DescribeSetlist(vl).Select(line => line.Replace(".  ", ". ")).Cast<object>().ToArray())
				};
				if (song != null) entry["song"] = song;
				lives.Add(entry);
			}
			c.Json(new JObject { ["total"] = found.Count, ["shown"] = lives.Count, ["lives"] = lives });
			yield break;
		}

		private IEnumerator EnterLive(Call c)
		{
			if (Player() != null) throw new InvalidOperationException("已经在演出里，先 exit_live");
			VLBootDashboard d = FindObjectOfType<VLBootDashboard>();
			if (d == null) throw new InvalidOperationException("列表页尚未就绪，请稍后再试");
			string error = d.RemoteEnter((int)c.Args["id"], (bool?)c.Args["audience"] ?? true);
			if (error != null) throw new InvalidOperationException(error);
			c.Text("已开始（下载后进入），用 status 查看进度。");
			yield break;
		}

		private IEnumerator ExitLive(Call c)
		{
			IReSekaiPlayer p = Player();
			if (p == null) throw new InvalidOperationException("不在演出里");
			AssertNotBusyForMotion(p);
			p.ReturnToDashboard();
			c.Text("正在回到列表页。");
			yield break;
		}
	}
}
