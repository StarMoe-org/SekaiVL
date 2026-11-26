namespace Sekai.Core.VirtualLive
{
	public interface IPersistentEvent
	{
		int Bar { get; }

		float BarProgress { get; }

		float Duration { get; }
	}
}
