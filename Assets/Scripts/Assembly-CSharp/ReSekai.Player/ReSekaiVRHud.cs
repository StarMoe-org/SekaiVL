using UnityEngine;
using G = global::ReSekai.ReSekaiGui;

namespace ReSekai
{
	/// <summary>
	/// The VR drawer (Windows and Quest): how to watch (off, both eyes in the window, SteamVR; a Quest has no choice), the
	/// eye sharpness, the viewing spot, and which parts of the live the VR picture shows. The VR itself is <see cref="ReSekaiVR"/>.
	/// </summary>
	public partial class ReSekaiPlayerHud
	{
		private static readonly string[] SpotButtonLabels = { "上一个", "下一个", "复位" };

		private static readonly string[] PreviewKeys =
		{
			"拖动画面", "转动视角", "W A S D", "移动", "Q E", "下降 / 上升", "Tab", "切换位置", "R", "复位",
		};
		private static readonly string[] HeadsetKeys =
		{
			"左摇杆", "移动，按下复位", "右摇杆", "转向与升降", "A", "播放 / 暂停", "B", "切换位置", "X Y", "后退 / 前进 10 秒", "键盘", "同预览",
		};
		/// <summary>A Quest: the same, then the panel this drawer is on, with the controllers and with the hands.</summary>
		private static readonly string[] QuestKeys =
		{
			"左摇杆", "移动，按下复位", "右摇杆", "转向与升降", "A", "播放 / 暂停", "B", "切换位置", "X Y", "后退 / 前进 10 秒",
			"左手菜单键", "显示 / 隐藏面板", "扳机", "点按面板", "摇杆", "滚动面板", "侧键", "按住移动面板",
			"拇指食指捏合", "点按、拖动", "拇指中指捏合", "移动面板", "左手掌心捏合", "同菜单键（左利手为右手）",
		};

		private ReSekaiVR vr;
		private bool vrHelpOpen, vrHelpLaidOut;

		/// <summary>The player's VR; null where there is none (it is added on Windows and on a Quest only).</summary>
		private ReSekaiVR VR
		{
			get
			{
				if (vr == null && player is Component owner) vr = owner.GetComponent<ReSekaiVR>();
				return vr;
			}
		}

		private void DrawVRTab()
		{
			ReSekaiVR v = VR;
			if (v == null) return;
			bool quest = ReSekaiVRBase.Headset != null;
			if (Event.current.type == EventType.Layout) vrHelpLaidOut = vrHelpOpen;
			G.LHeading(quest ? "观看" : "观看方式");
			int pick;
			if (!quest)
			{
				pick = G.LSegmented(ReSekaiVR.ModeLabels, (int)v.Mode);
				if (pick >= 0 && pick != (int)v.Mode) v.SetMode((ReSekaiVRMode)pick);
			}
			if (v.StatusText != null) G.LCaption(v.StatusText, G.TextDim);
			if (v.Mode != ReSekaiVRMode.Off)
			{
				GUILayout.Space(4f);
				G.LLabel("清晰度");
				pick = G.LSegmented(ReSekaiVR.ScaleLabels, v.ScaleIndex);
				if (pick >= 0) v.ScaleIndex = pick;
				if (v.ScaleIndex == ReSekaiVR.ScaleLabels.Length - 1) G.LCaption("出现卡顿时请降低清晰度");
				if (v.Mode != ReSekaiVRMode.Preview)
				{
					GUILayout.Space(4f);
					G.LLabel("转向方式");
					pick = G.LSegmented(ReSekaiVR.TurnLabels, v.SmoothTurn ? 1 : 0);
					if (pick >= 0) v.SmoothTurn = pick == 1;
				}
				if (v.IsRendering)
				{
					GUILayout.Space(4f);
					G.LLabel("观看位置");
					int button = G.LButtonRow(SpotButtonLabels);
					if (button == 0) v.NextSpot(-1);
					else if (button == 1) v.NextSpot(1);
					else if (button == 2) v.Recenter();
				}
				GUILayout.Space(4f);
				if (G.Button(G.LRect(40f), "操作说明", ReSekaiIcon.None, G.Look.Line, fontSize: 13, trail: vrHelpLaidOut ? ReSekaiIcon.ChevronUp : ReSekaiIcon.ChevronDown)) vrHelpOpen = !vrHelpOpen;
				if (vrHelpLaidOut) G.KeyTable(G.LRect, v.Mode == ReSekaiVRMode.Preview ? PreviewKeys : quest ? QuestKeys : HeadsetKeys);
			}

			GUILayout.Space(8f);
			G.LHeading("显示内容");
			ReSekaiVRLayers layers = v.Layers;
			int last = ReSekaiVRLayers.Order.Length - 1;
			for (int i = 0; i <= last; i++)
			{
				ReSekaiVRLayer layer = ReSekaiVRLayers.Order[i];
				bool shown = layers.IsShown(layer);
				bool wanted = G.LSwitch(ReSekaiVRLayers.Labels[i], shown, null, null, i > 0, i < last);
				if (wanted != shown) layers.SetShown(layer, wanted);
			}
			if (player.AudienceVisible == false && layers.IsShown(ReSekaiVRLayer.Audience)) G.LCaption("观众席已在「画面」中关闭");
			if (quest && ReSekaiVRBase.Headset.CanSeeThrough) G.LCaption("关闭「舞台」后可看到真实环境");
			G.LCaption("仅影响 VR 画面，不影响录制");
		}
	}
}
