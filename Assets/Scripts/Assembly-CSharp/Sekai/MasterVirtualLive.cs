using System;
using System.Linq;
using CP;
using MessagePack;

namespace Sekai
{
	[MessagePackObject(false)]
	public class MasterVirtualLive : IMessagePackSerializationCallbackReceiver
	{
		public const string V2_BANNER_PREFIX = "_v2";

		[Key("id")] public int id;
		[Key("seq")] public int seq;
		[Key("name")] public string name;
		[Key("archiveReleaseConditionId")] public int? archiveReleaseConditionId;
		[Key("assetbundleName")] public string assetbundleName;
		[Key("startAt")] public long startAt;
		[Key("endAt")] public long endAt;
		[Key("virtualLiveType")] public string virtualLiveType;
		[Key("virtualLivePlatform")] public string virtualLivePlatform;
		[Key("screenMvMusicVocalId")] public int screenMvMusicVocalId;
		[Key("rankingAnnounceAt")] public long rankingAnnounceAt;
		[Key("virtualLiveSetlists")] public MasterVirtualLiveSetlist[] virtualLiveSetlists;
		[Key("virtualLiveSchedules")] public MasterVirtualLiveSchedule[] virtualLiveSchedules;
		[Key("virtualLiveBeginnerSchedules")] public MasterVirtualLiveBeginnerSchedule[] virtualLiveBeginnerSchedules;
		[Key("virtualLiveCharacters")] public MasterVirtualLiveCharacter[] virtualLiveCharacters;
		[Key("virtualLiveRewards")] public MasterVirtualLiveReward[] virtualLiveRewards;
		[Key("virtualLiveCheerPointRewards")] public MasterVirtualLiveCheerPointReward[] virtualLiveCheerPointRewards;
		[Key("virtualLiveWaitingRoom")] public VirtualLiveWaitingRoom virtualLiveWaitingRoom;
		[Key("virtualItems")] public MasterVirtualItem[] virtualItems;
		[Key("virtualLiveAppeals")] public MasterVirtualLiveAppeal[] virtualLiveAppeals;
		[Key("virtualLiveBackgroundMusics")] public MasterVirtualLiveBackgroundMusic[] virtualLiveBackgroundMusics;
		[Key("virtualLiveInformation")] public MasterVirtualLiveInformation virtualLiveInformation;
		[Key("subGameCharacterPenlightColorGroupId")] public int subGameCharacterPenlightColorGroupId;
		[Key("virtualLiveGroupId")] public int virtualLiveGroupId;

		[IgnoreMember] public VirtualLiveType VirtualLiveType { get; private set; }
		[IgnoreMember] public VirtualLivePlatformType VirtualLivePlatformType { get; set; }
		[IgnoreMember] public DateTime StartTime { get; private set; }
		[IgnoreMember] public DateTime EndTime { get; private set; }
		[IgnoreMember] public DateTime RankingAnnounceTime { get; private set; }
		[IgnoreMember] public MasterVirtualLiveSchedule[] SortedVirtualLiveSchedules { get; private set; }
		[IgnoreMember] public bool IsGroupingVirtualLive => virtualLiveGroupId != 0;
		[IgnoreMember] public bool HasAfterEvent => virtualLiveSchedules != null && virtualLiveSchedules.Any(x => x.isAfterEvent);

		void IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			StartTime = TimeUtility.TimestampToDateTime(startAt);
			EndTime = TimeUtility.TimestampToDateTime(endAt);
			RankingAnnounceTime = TimeUtility.TimestampToDateTime(rankingAnnounceAt);
			VirtualLivePlatformType = CP.TextUtility.StringToEnum(virtualLivePlatform, VirtualLivePlatformType.v1);
			SortedVirtualLiveSchedules = virtualLiveSchedules != null
				? virtualLiveSchedules.OrderBy(s => s.startAt).ToArray()
				: Array.Empty<MasterVirtualLiveSchedule>();
			VirtualLiveType = CP.TextUtility.StringToEnum(virtualLiveType, VirtualLiveType.normal);
		}

		public void UpdateVirtualLiveType()
		{
			VirtualLiveType = CP.TextUtility.StringToEnum(virtualLiveType, VirtualLiveType.normal);
		}

		void IMessagePackSerializationCallbackReceiver.OnBeforeSerialize() { }

		public string GetAppealText(string state)
		{
			if (virtualLiveAppeals == null) return string.Empty;
			foreach (var a in virtualLiveAppeals)
			{
				if (a.virtualLiveStageStatus == state) return a.appealText;
			}
			return string.Empty;
		}
	}
}
