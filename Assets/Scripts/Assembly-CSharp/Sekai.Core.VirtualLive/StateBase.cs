namespace Sekai.Core.VirtualLive
{
	public abstract class StateBase
	{
		protected LivePerformanceManager manager;

		protected VirtualLiveController controller;

		public int Index { get; private set; }

		public long Duration { get; protected internal set; }

		public virtual void PreLoad(int index, LivePerformanceManager manager)
		{
			this.manager = manager;
			Index = index;
			controller = manager.Controller;
		}
	}
}
