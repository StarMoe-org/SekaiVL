namespace Sekai.Core.VirtualLive
{
	public class VirtualMessageState : MCTimelineStateBase
	{
		public VirtualMessageState(global::Sekai.VirtualMessageData timelineData)
			: base(timelineData)
		{
		}

		public override void Init(long timeMs, LivePerformanceManager livePerformanceManager)
		{
			base.Init(timeMs, livePerformanceManager);
			if (controller.BootData != null)
			{
				controller.BootData.ParticipationFlg = true;
			}
		}
	}
}
