using System;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class WaitState : StateBase, IState
	{
		private long countdownTimeMs;

		public int? StageId { get; private set; }
		public global::Sekai.BaseVirtualLiveData LiveDate { get; }

		public override void PreLoad(int index, LivePerformanceManager manager)
		{
			base.PreLoad(index, manager);
			countdownTimeMs = (Duration = VirtualLiveConfig.OpeningTimeMs);
		}

		public void Init(long timeMs, LivePerformanceManager livePerformanceManager)
		{
			controller.FrontView?.SetActiveCountDown(this, active: true);
		}

		public void Execute(long timeMs)
		{
			long t = Math.Min(VirtualLiveConfig.OpeningTimeMs - timeMs, countdownTimeMs);
			countdownTimeMs = t;
			controller.FrontView?.UpdateCountDown(t);
		}

		public void Uninit(bool exit = false)
		{
			controller.FrontView?.SetActiveCountDown(this, active: false);
		}

		public void FadeIn(float duration)
		{
			controller.Stage.UpdateGlobalIntensity(0.15f, duration);
			controller.Stage.UpdateStageGrowLight(0f, 0f);
			controller.Avatar?.UpdateVirtualLiveGayaNormal(0.2f, duration);
			controller.Avatar?.UpdateVirtualLiveGayaCheer(0f, 0f);
			controller.Avatar?.UpdateVirtualLiveGayaNormalBuzzAndClap(0f, duration);
			controller.Avatar?.UpdateVirtualLiveGayaCheerBuzzAndClap(0f, 0f);
			controller.FrontView?.Fade(new Color(1f, 1f, 1f, 0f), duration);
		}

		public void FadeOut(float duration)
		{
			controller.Stage.UpdateGlobalIntensity(0f, duration);
			controller.Avatar?.UpdateVirtualLiveGayaNormal(1f, duration);
			controller.Avatar?.UpdateVirtualLiveGayaCheer(1f, duration);
			controller.Avatar?.UpdateVirtualLiveGayaNormalBuzzAndClap(0f, duration);
			controller.Avatar?.UpdateVirtualLiveGayaCheerBuzzAndClap(0f, duration);
		}

		public void Pause() { }
		public void Resume(long timeMs) { }
		public void Skip() { }
	}
}
