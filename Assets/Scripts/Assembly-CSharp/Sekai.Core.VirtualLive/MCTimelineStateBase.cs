using System;
using CP;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public abstract class MCTimelineStateBase : StateBase, IState
	{
		private global::Sekai.BaseMCTimelineData baseMcTimelineData;

		public float startMCSec { get; set; }

		public int? StageId { get; private set; }

		public global::Sekai.BaseVirtualLiveData LiveDate => baseMcTimelineData;

		public MCTimelineStateBase(global::Sekai.BaseMCTimelineData timelineData)
		{
			baseMcTimelineData = timelineData;
			int id = baseMcTimelineData.StageModelData.StageInfo.Id;
			int? num = null;
			StageId = id;
		}

		public override void PreLoad(int index, LivePerformanceManager manager)
		{
			base.PreLoad(index, manager);
			double duration = baseMcTimelineData.Timeline.duration;
			global::Sekai.BaseMCTimelineData baseMCTimelineData = baseMcTimelineData;
			long duration2;
			if (duration * 1000.0 == double.PositiveInfinity)
			{
				duration2 = long.MinValue;
			}
			else
			{
				double num = duration * 1000.0;
				duration2 = ((num != num) ? 0L : ((!(num < 9.223372036854776E+18)) ? long.MaxValue : ((num > -9.223372036854776E+18) ? ((long)num) : long.MinValue)));
			}
			Duration = duration2;
			string name = baseMCTimelineData.Timeline.name;
			string virtualLivePerformerVoiceBundleName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerVoiceBundleName((name != null) ? name : "");
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(virtualLivePerformerVoiceBundleName))
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(virtualLivePerformerVoiceBundleName);
			}
			foreach (string bGM in baseMcTimelineData.GetBGMList())
			{
				string virtualLivePerformerBGMBundleName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerBGMBundleName(bGM);
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(virtualLivePerformerBGMBundleName))
				{
					bool flag2 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(virtualLivePerformerBGMBundleName);
				}
			}
			controller.Avatar?.UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_normal_buzz, 0f, 0f);
			controller.Avatar?.UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_normal_clap, 0f, 0f);
			controller.Avatar?.UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_cheer_buzz, 0f, 0f);
			controller.Avatar?.UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_cheer_clap, 0f, 0f);
		}

		public virtual void Init(long timeMs, LivePerformanceManager livePerformanceManager)
		{
			LivePerformanceManager livePerformanceManager2 = manager;
			global::Sekai.BaseMCTimelineData baseMCTimelineData = baseMcTimelineData;
			livePerformanceManager2.MasterOfCeremonyTimelineManager.SetTimelineAsset(baseMCTimelineData.Timeline);
			controller.Stage.Reset();
			controller.VlResource.LoadStateCharacter(baseMcTimelineData.Character3dIds, isMcState: true);
			StageObject stageObject = controller.Stage.SpawnStage(baseMcTimelineData.StageModelData, livePerformanceManager, null, useMcExtension: true);
			VirtualLiveController virtualLiveController = controller;
			StageModelData stageModelData = baseMcTimelineData.StageModelData;
			virtualLiveController.Avatar?.RelayoutStage(stageModelData.StageInfo.Id);
			int[] character3dIds = baseMcTimelineData.Character3dIds;
			int num = character3dIds.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MasterOfCeremonyTimelineManager masterOfCeremonyTimelineManager = manager.MasterOfCeremonyTimelineManager;
					if (masterOfCeremonyTimelineManager == null)
					{
						throw new global::System.NullReferenceException();
					}
					masterOfCeremonyTimelineManager.SetupCharacter(character3dIds[(nint)num2]);
					int num4 = character3dIds.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
			}
			manager.MasterOfCeremonyTimelineManager.SetupTracks();
			manager.MasterOfCeremonyTimelineManager.Play((float)timeMs / 1000f);
		}

		public virtual void FadeIn(float duration)
		{
			controller.Stage.UpdateGlobalIntensity(1f, duration);
			controller.Stage.UpdateStageGrowLight(1f, duration);
			controller.FrontView?.Fade(new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f
			}, duration);
		}

		public virtual void FadeOut(float duration)
		{
			controller.Stage.UpdateGlobalIntensity(0f, duration);
			manager.TryChangeSekai(Index, duration);
		}

		public virtual void Execute(long timeMs)
		{
			if (controller.IsExternalClockDriven)
			{
				manager.MasterOfCeremonyTimelineManager?.EvaluateAt(global::UnityEngine.Mathf.Max(0f, (float)timeMs / 1000f));
			}
		}

		public virtual void Uninit(bool exit = false)
		{
			manager.MasterOfCeremonyTimelineManager.Stop();
			controller.Stage.Reset();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(0.25f);
			manager.MasterOfCeremonyTimelineManager.UnLoad();
			controller.VlResource.UnloadCharacter();
			global::UnityEngine.AsyncOperation asyncOperation = global::UnityEngine.Resources.UnloadUnusedAssets();
			controller.Avatar?.FarAvatarGroup?.ResetPenlightVisibleOverride();
			controller.Stage.GlobalSpotLight.Reset();
		}

		public virtual void Pause()
		{
			manager.MasterOfCeremonyTimelineManager?.Pause();
		}

		public virtual void Resume(long timeMs)
		{
			manager.MasterOfCeremonyTimelineManager?.Play(global::UnityEngine.Mathf.Max(0f, (float)timeMs / 1000f));
		}

		public virtual void Skip()
		{
		}

		public virtual void StopAllVoices()
		{
			manager.MasterOfCeremonyTimelineManager.StopAllVoices();
		}
	}
}
