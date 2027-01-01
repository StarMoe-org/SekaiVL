using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Core;
using Sekai.Core.VirtualLive;
using Sekai.LivePerformance;

namespace Sekai
{
	public class LiveData : BaseVirtualLiveData
	{
		private static readonly string[] timelineBundleNames = new string[2] { "live_pv/timeline/{0}/character", "live_pv/timeline/{0}/camera" };

		public bool IsExistsLivePerformanceTimeline { get; private set; }

		public global::Sekai.Core.MusicVideoData MusicVideoData { get; private set; }

		public global::Sekai.Core.VirtualLive.LivePerformanceData LivePerformanceData { get; private set; }

		public MasterMusicVocal Vocal { get; private set; }

		public string[] TimelineBundleNames { get; private set; }

		public float MusicVideoStartTime { get; private set; }

		public LiveData(MasterVirtualLiveSetlist setlist)
		{
			Setlist = setlist;
		}

		public override void Setup()
		{
			StageModelData = new global::Sekai.Core.VirtualLive.StageModelData(Setlist);
			Character3dIds = Setlist.Character3dIds;
			Vocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(Setlist.musicVocalId.Value);
			if (Vocal == null)
			{
				LogError($"MusicVocalが存在しない(id={Setlist.musicVocalId.Value})");
			}
			global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal> list = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal>();
			list.Add(Vocal);
			MusicVocals = list;
			int musicVideoDataId = VirtualLiveUtility.GetMusicVideoDataId(Setlist, Vocal);
			string musicVideoDataBundleName = AssetBundleNames.GetMusicVideoDataBundleName(musicVideoDataId);
			MusicVideoData = AssetBundleUtility.LoadAsset<global::Sekai.Core.MusicVideoData>(musicVideoDataBundleName, "data", disposeAssetBundle: true);
			if (MusicVideoData == null)
			{
				LogError("MVDataが存在しない(name=" + musicVideoDataBundleName + ")");
			}
			int musicId = ((MusicVideoData != null) ? MusicVideoData.Id : 0);
			string mvTimelineIdStr = musicVideoDataId.ToString("0000");
			string[] array;
			if (IsExistsLivePerformanceTimeline = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(AssetBundleNames.GetVirtualLiveTimelinelName(bundleName: Setlist.assetbundleName, musicId: musicVideoDataId)))
			{
				global::System.Collections.Generic.List<string> list2 = timelineBundleNames.Select((string x) => AssetBundleNames.Side + string.Format(x, mvTimelineIdStr)).ToList();
				list2.Add(AssetBundleNames.GetVirtualLiveTimelinelName(bundleName: Setlist.assetbundleName, musicId: musicVideoDataId));
				array = list2.ToArray();
			}
			else
			{
				LivePerformanceData = AssetBundleUtility.LoadAsset<global::Sekai.Core.VirtualLive.LivePerformanceData>(AssetBundleNames.GetVirtualLivePerformanceDataBundleName(Setlist.assetbundleName), Setlist.assetbundleName, disposeAssetBundle: true);
				array = timelineBundleNames.Select((string x) => AssetBundleNames.Side + string.Format(x, mvTimelineIdStr)).ToArray();
			}
			TimelineBundleNames = array;
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(Vocal?.musicId ?? 0);
			float num;
			if (masterMusicAll == null)
			{
				num = 0f;
			}
			else
			{
				MasterMusic music = masterMusicAll.music;
				if (music == null)
				{
					num = 0f;
				}
				else
				{
					float fillerSec = music.fillerSec;
					float? num2 = null;
					num = new float?(fillerSec).GetValueOrDefault();
				}
			}
			MasterVirtualLiveSetlist setlist = Setlist;
			MusicVideoStartTime = num;
			string virtualLiveAddonSettingsBundleName = AssetBundleNames.GetVirtualLiveAddonSettingsBundleName(musicId, setlist.assetbundleName);
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(virtualLiveAddonSettingsBundleName))
			{
				AddonSettings = AssetBundleUtility.LoadAsset<global::Sekai.LivePerformance.VirtualLiveAddonSettings>(virtualLiveAddonSettingsBundleName, "vladdonsettings", disposeAssetBundle: true);
			}
			else
			{
				AddonSettings = null;
			}
		}

		public override global::System.Collections.Generic.List<string> GetDownloadAssetBundleNameList()
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			bool flag = hashSet.Add(AssetBundleNames.GetLiveMusicName(Vocal.assetbundleName));
			hashSet.UnionWith(TimelineBundleNames);
			if (MusicVideoData != null)
			{
				hashSet.UnionWith(MusicVideoData.CharacterInfos.Where((global::Sekai.Core.CharacterInfo x) => !x.IsInsertCharacter).SelectMany((global::Sekai.Core.CharacterInfo x) => global::System.Linq.Enumerable.Select(x.MusicItemInfos, (global::Sekai.Core.MusicItemInfo y) => AssetBundleNames.GetLiveMusicItemModelName(y.Id.ToString("0000")))));
			}
			if (!IsExistsLivePerformanceTimeline && LivePerformanceData != null)
			{
				global::Sekai.Core.VirtualLive.PerformanceEvent[] performanceArray = LivePerformanceData.GetPerformanceArray();
				hashSet.UnionWith(from x in performanceArray.OfType<global::Sekai.Core.VirtualLive.EffectEvent>()
					select AssetBundleNames.GetVirtualLiveEffectBundleName(x.AssetbundleName));
				hashSet.UnionWith(from x in performanceArray.OfType<global::Sekai.Core.VirtualLive.StageEvent>()
					select AssetBundleNames.GetVirtualLiveStageAnimationBundleName(x.AssetbundleName));
				hashSet.UnionWith(from x in performanceArray.OfType<global::Sekai.Core.VirtualLive.ExtensionModelAnimationEvent>()
					select AssetBundleNames.GetVirtualLiveExtensionModelAnimationBundleName(x.AssetbundleName));
			}
			if (AddonSettings != null)
			{
				bool flag2 = hashSet.Add(AssetBundleNames.GetVirtualLiveMusicExtensionModelBundleName(AddonSettings.MusicExtensionModelName));
			}
			return hashSet.ToList();
		}
	}
}
