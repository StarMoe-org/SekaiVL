namespace Sekai.Core.VirtualLive
{
	public interface IRhythmEvent
	{
		int Bar { get; }

		float BarProgress { get; }

		string AssetbundleName { get; }

		float LoopBars { get; }

		float Fade { get; }
	}
}
