using CP;

namespace Sekai.Core.VirtualLive
{
	public class VirtualLiveConfig
	{
		public const int AVATAR_IDOL_MOTION_ID = 1;

		public const string PEFFORMER_BUNDLE_PATH = "VirtualLive/Config/VirtualLivePerformerBundleBuildData";

		public const string PERFORMER_MOTION_BUNDLE_NAME = "PerformerMotionBundleData";

		public const string VIRTUAL_LIVE_SETTING_PATH = "VirtualLive/Config/VirtualLiveSetting";

		public const string VIRTUAL_LIVE_SETTING = "VirtualLiveSetting";

		public static string UNIQUE_CONTROL_FACE_DATA_BUNDLE_NAME => global::Sekai.AssetBundleNames.Side + "virtual_live/mc/unique_control_face_data";

		public static readonly string UNIQUE_CONTROL_FACE_DATA_NAME = "UniqueControlFaceData";

		public static readonly string UNIQUE_CONTROL_FACE_DATA_ASSET_PATH = "Assets/Sekai/AssetBundle/Resources/OnDemand/virtual_live/mc/unique_control_face_data/UniqueControlFaceData.asset";

		public const string VIRTUAL_LIVE_EFFECT = "fx_live_arrival_light";

		public static readonly float MusicStartTime = 6f;

		public static bool AvatarMotionCheck;

		public static float MaxHeight = 1f;

		public static float PowerMin = 0f;

		public static float PowerMax = 5f;

		public static float Gravity = 12f;

		public static int FountainsTimeInterval = 60;

		public static int FountainsTimeDuration = 15;

		public static float RippleInterval = 0.3f;

		public static bool DisplayMusicScore;

		public static long OpeningTimeMs = 900000L;

		public static long StartTimeMsOffset;

		public static long LogoutTimeMs;

		public static long AggregateTimeMs;

		public static float MaintenanceCheckInterval;

		public static float CameraSensitivity;

		public static float MovementSpeed;

		public static float ThirdPersonBaseDistance;

		public static bool IsHighQuality;

		public static bool AutoOtherActionMode;

		public static float AutoStampSpeed;

		public static float AutoItemSpeed;

		public static bool AutoMessageMode;

		public static float AutoMessageSpeed;

		public static int BeginnerLiveValidDays;

		private const float ITEM_COMMIT_INTERVAL_SEC_DEFAULT = 30f;

		public static int AvatarVisibleCountLow;

		public static int AvatarVisibleCountMedium;

		public static int AvatarVisibleCountFull;

		public static float AvatarHudScaleRate;

		public static float AvatarHudViewScaleThreshold;

		public static float TransactionIdResetTime;

		public static bool IsEyeMoveEnabled;

		public static float ItemCommitIntervalSec => 30f;

		static VirtualLiveConfig()
		{
			float fadeOutTime = VirtualLiveController.FadeOutTime;
			long startTimeMsOffset;
			if (fadeOutTime * 1000f == float.PositiveInfinity)
			{
				startTimeMsOffset = -9223372036853885808L;
			}
			else
			{
				ulong num = 890000uL;
				float num2 = fadeOutTime * 1000f;
				startTimeMsOffset = (long)num - ((num2 != num2) ? 0L : ((!(num2 < 9.223372E+18f)) ? long.MaxValue : ((num2 > -9.223372E+18f) ? ((long)num2) : long.MinValue)));
			}
			StartTimeMsOffset = startTimeMsOffset;
			float masterConfigToFloat = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("virtual_live_logout_time");
			long logoutTimeMs;
			if (masterConfigToFloat * 1000f == float.PositiveInfinity)
			{
				logoutTimeMs = long.MinValue;
			}
			else
			{
				float num3 = masterConfigToFloat * 1000f;
				logoutTimeMs = ((num3 != num3) ? 0L : ((!(num3 < 9.223372E+18f)) ? long.MaxValue : ((num3 > -9.223372E+18f) ? ((long)num3) : long.MinValue)));
			}
			LogoutTimeMs = logoutTimeMs;
			float masterConfigToFloat2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("virtual_live_ranking_aggregate_second_before_end");
			long aggregateTimeMs;
			if (masterConfigToFloat2 * 1000f == float.PositiveInfinity)
			{
				aggregateTimeMs = long.MinValue;
			}
			else
			{
				float num4 = masterConfigToFloat2 * 1000f;
				aggregateTimeMs = ((num4 != num4) ? 0L : ((!(num4 < 9.223372E+18f)) ? long.MaxValue : ((num4 > -9.223372E+18f) ? ((long)num4) : long.MinValue)));
			}
			AggregateTimeMs = aggregateTimeMs;
			MaintenanceCheckInterval = 60f;
			CameraSensitivity = 15f;
			MovementSpeed = 2f;
			ThirdPersonBaseDistance = 3f;
			IsHighQuality = false;
			AutoOtherActionMode = false;
			AutoStampSpeed = 10f;
			AutoItemSpeed = 0.7f;
			AutoMessageMode = false;
			AutoMessageSpeed = 3f;
			BeginnerLiveValidDays = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("virtual_live_beginner_valid_day");
			AvatarVisibleCountLow = 15;
			AvatarVisibleCountMedium = 30;
			AvatarVisibleCountFull = 100;
			AvatarHudScaleRate = 0.008f;
			AvatarHudViewScaleThreshold = 0.5f;
			TransactionIdResetTime = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToFloat("virtual_live_seconds_to_leave_from_sleep");
			IsEyeMoveEnabled = true;
		}
	}
}
