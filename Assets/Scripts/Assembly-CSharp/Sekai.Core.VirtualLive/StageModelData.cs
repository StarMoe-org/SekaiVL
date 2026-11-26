using CP;

namespace Sekai.Core.VirtualLive
{
	public class StageModelData
	{
		private int? _MusicId;

		public int? MusicId
		{
			get
			{
				return _MusicId;
			}
			private set
			{
				_MusicId = value;
			}
		}

		public global::Sekai.Core.StageInfo StageInfo { get; private set; }

		public StageModelData(global::Sekai.MasterVirtualLiveSetlist setlist)
		{
			global::Sekai.Core.StageInfo stageInfo;
			if (((int?)setlist.musicVocalId).HasValue)
			{
				global::Sekai.Core.MusicVideoData musicVideoData = global::Sekai.AssetBundleUtility.LoadAsset<global::Sekai.Core.MusicVideoData>(global::Sekai.AssetBundleNames.GetMusicVideoDataBundleName(global::Sekai.VirtualLiveUtility.GetMusicVideoDataId(setlist, global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(setlist.musicVocalId.Value))), "data");
				int id = musicVideoData.Id;
				int? num = null;
				_MusicId = id;
				stageInfo = musicVideoData.StageInfo;
			}
			else
			{
				_MusicId = null;
				int id2 = ((!((int?)setlist.virtualLiveStageId).HasValue) ? 1 : setlist.virtualLiveStageId.Value);
				stageInfo = default;
				stageInfo = new global::Sekai.Core.StageInfo(id2);
			}
			StageInfo = stageInfo;
		}
	}
}
