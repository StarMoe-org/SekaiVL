using Sekai.Live;

namespace Sekai
{
	public class LiveBootDataBase : BootDataBase
	{
		public int StageId;

		public LiveMusicData MusicData { get; set; }

		public string UserLiveId { get; set; }

		public MusicCategory MusicCategory { get; set; }

		public MVQualityType MVQualityType { get; set; }

		public global::Sekai.Live.LiveBundleBuildData BundleBuildData { get; private set; }

		public bool IsAuto { get; set; }

		public bool IsCustomMusicScore { get; set; }

		public bool canSkipDisplayMusicInfo { get; set; }

		public LiveBootDataBase()
		{
		}
	}
}
