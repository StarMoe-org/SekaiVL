namespace Sekai.Core.VirtualLive
{
	public interface IState
	{
		int Index { get; }

		long Duration { get; }

		int? StageId { get; }

		global::Sekai.BaseVirtualLiveData LiveDate { get; }

		void PreLoad(int index, LivePerformanceManager manager);

		void Init(long timeMs, LivePerformanceManager manager);

		void Execute(long timeMs);

		void Uninit(bool exit = false);

		void FadeIn(float duration);

		void FadeOut(float duration);

		void Pause();

		void Resume(long timeMs);

		void Skip();
	}
}
