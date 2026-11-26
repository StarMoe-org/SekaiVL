using System;
using CP;
using DG.Tweening;
using Sekai.Live;
using Sekai.LivePerformance;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[Serializable]
	public class AvatarManager
	{
		private struct AisacParameter
		{
			public Tweener tween;
			public float volume;
		}

		private VirtualLiveController controller;
		private Transform root;
		private int? currentStageId;
		private AisacParameter[] aisacParameters = new AisacParameter[Enum.GetValues(typeof(global::Sekai.AisacKey)).Length];
		private bool audienceVisible = false;

		public FarAvatarGroup FarAvatarGroup { get; private set; }
		public bool AudienceVisible
		{
			get => audienceVisible;
			set
			{
				audienceVisible = value;
				if (FarAvatarGroup != null)
				{
					FarAvatarGroup.gameObject.SetActive(value);
				}
			}
		}

		public void Setup(VirtualLiveController controller, Transform parent)
		{
			this.controller = controller;
			root = new GameObject("AvatarRoot").transform;
			root.SetParent(parent, worldPositionStays: false);
			audienceVisible = controller?.BootData?.IncludeAudienceAvatars ?? false;
		}

		public void Load()
		{
			if (controller?.BootData != null && controller.BootData.IncludeAudienceAvatars)
			{
				SetupFarAvatar();
				var stageList = controller.BootData.StageModelDataList;
				if (stageList != null && stageList.Count > 0)
				{
					RelayoutStage(stageList[0].StageInfo.Id, isInit: true);
				}
			}
			if (FarAvatarGroup != null)
			{
				FarAvatarGroup.gameObject.SetActive(audienceVisible);
			}
		}

		private void SetupFarAvatar()
		{
			try
			{
				FarAvatarGroup = new GameObject("FarAvatarGroup").AddComponent<FarAvatarGroup>();
				FarAvatarGroup.transform.SetParent(root, worldPositionStays: false);
				FarAvatarGroup.Setup(controller);
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[AvatarManager] FarAvatarGroup skipped: {ex}");
				FarAvatarGroup = null;
			}
		}

		public void OnExit()
		{
			if (FarAvatarGroup != null)
			{
				FarAvatarGroup.enabled = false;
			}
			for (int i = 0; i < aisacParameters.Length; i++)
			{
				aisacParameters[i].tween?.Kill();
			}
		}

		public void RelayoutStage(int stageId, bool isInit = false)
		{
			if (currentStageId.HasValue && currentStageId.Value == stageId) return;
			currentStageId = stageId;
			if (FarAvatarGroup == null) return;
			string idStr = stageId.ToString("0000");
			string bundleName = global::Sekai.AssetBundleNames.GetVirtualLiveAvatarMapName(idStr);
			if (!CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(bundleName)) return;
			var avatarMap = global::Sekai.AssetBundleUtility.LoadAsset<AvatarMap>(bundleName, idStr);
			if (avatarMap == null || avatarMap.AvatarPositions == null) return;
			FarAvatarGroup.InitializeFarAvatars();
			var positions = avatarMap.AvatarPositions;
			var center = avatarMap.CenterPosition;
			for (int i = 0; i < positions.Length; i++)
			{
				FarAvatarGroup.Relayout(positions[i], center, i);
			}
		}

		public void ChangeOtherAvatarMotion(global::Sekai.MasterAvatarMotion motion)
		{
			if (FarAvatarGroup != null && motion != null)
			{
				FarAvatarGroup.ChangeMotion(motion);
			}
		}

		public void ChangeOtherPenlightRandomColor(global::Sekai.UnitType unitType, float start, float end, float offset)
		{
			FarAvatarGroup?.ChangePenlightRandomColor(unitType, start, end, offset);
		}

		public void ChangeOtherPenlightColor(int colorId, float start, float end, float offset)
		{
			if (FarAvatarGroup == null) return;
			var master = CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlightColor(colorId);
			var model = new global::Sekai.MasterPenlightColorModel(master);
			var data = new PenlightColorData(model, null);
			FarAvatarGroup.ChangePenlightColor(data, start, end, offset);
		}

		public void StartAdjustRhythm() => FarAvatarGroup?.StartAdjustRhythm();
		public void EndAdjustRhythm() => FarAvatarGroup?.EndAdjustRhythm();

		public void UpdateRhythm(MusicScoreInfo info, AvatarEvent performanceEvent)
		{
			if (FarAvatarGroup != null && performanceEvent != null && info.time > 0f && performanceEvent.LoopBars > 0f)
			{
				FarAvatarGroup.UpdateRhythm(info, performanceEvent);
			}
		}

		public void UpdateRhythm(MusicScoreInfo info, AvatarBehaviour.EventData timelineEvent)
		{
			if (FarAvatarGroup != null && timelineEvent != null && info.time > 0f)
			{
				FarAvatarGroup.UpdateRhythm(info, timelineEvent);
			}
		}

		public void StartJumpTime(JumpEvent jumpEvent)
		{
			FarAvatarGroup?.StartJumpMode(cpuRandomTimeMax: jumpEvent.CpuRandomTimeMax, autoJumpRandomness: jumpEvent.AutoJumpRandomness, cpuRandomTimeMin: jumpEvent.CpuRandomTimeMin, powerMax: jumpEvent.PowerMax, gravity: jumpEvent.Gravity, powerMin: jumpEvent.PowerMin);
		}

		public void StartJumpTime(JumpTimeBehaviour.EventData jumpEvent)
		{
			FarAvatarGroup?.StartJumpMode(jumpEvent.powerMin, jumpEvent.powerMax, jumpEvent.gravity, jumpEvent.cpuRandomTimeMin, jumpEvent.cpuRandomTimeMax, jumpEvent.autoRandomness);
		}

		public void FinishJumpTime()
		{
			FarAvatarGroup?.FinishJumpMode();
		}

		// Action / penlight time only drove the removed local player avatar.
		public void StartActionTime(ActionTimeEvent actionTimeEvent) { }
		public void StartActionTime(ActionTimeBehaviour.EventData actionTimeEvent) { }
		public void FinishActionTime() { }
		public void StartPenlightTime(PenlightTimeEvent penlightTimeEvent) { }
		public void StartPenlightTime(PenlightTimeBehaviour.EventData penlightTimeEvent) { }
		public void FinishPenlightTime() { }

		public void UpdateVirtualLiveAisac(global::Sekai.AisacKey aisacKey, float volume, float duration)
		{
			int idx = (int)aisacKey;
			if (idx < 0 || idx >= aisacParameters.Length) return;
			var sm = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			string controlName = (sm != null && sm.AisacKeyStrings != null && sm.AisacKeyStrings.TryGetValue(aisacKey, out var s)) ? s : aisacKey.ToString();
			aisacParameters[idx].tween?.Kill();
			if (duration <= 0f)
			{
				aisacParameters[idx].volume = volume;
				sm?.UpdateVirtualLiveAisacSe(controlName, volume);
				return;
			}
			float cur = aisacParameters[idx].volume;
			aisacParameters[idx].tween = DOVirtual.Float(cur, volume, duration, v =>
			{
				aisacParameters[idx].volume = v;
				CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance?.UpdateVirtualLiveAisacSe(controlName, v);
			}).SetEase(Ease.InOutQuad);
		}

		public void UpdateVirtualLiveGayaNormal(float volume, float duration)
			=> UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_normal, volume, duration);

		public void UpdateVirtualLiveGayaCheer(float volume, float duration)
			=> UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_cheer, volume, duration);

		public void UpdateVirtualLiveGayaNormalBuzzAndClap(float volume, float duration)
		{
			UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_normal_buzz, volume, duration);
			UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_normal_clap, volume, duration);
		}

		public void UpdateVirtualLiveGayaCheerBuzzAndClap(float volume, float duration)
		{
			UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_cheer_buzz, volume, duration);
			UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_cheer_clap, volume, duration);
		}
	}
}
