namespace Sekai
{
	public class VirtualLiveSoundDefine
	{
		public const string CUE_ASSET_NAME = "se_vl";

		public const string SE_VL_ITEM_USE = "SE_VL_ITEM_USE";

		public const string SE_VL_ITEM_BASE = "SE_VL_ITEM_{0}";

		public const string SE_VL_MESSAGE = "SE_VL_MESSAGE";

		public const string SE_VL_BALL_KICK = "SE_VL_BALL_KICK";

		public const string SE_SL_TIME_EVENT_BUTTON = "SE_SL_01_000";

		public const int VL_SE_PRIORITY = -1;

		public static string GetVirtualLiveItemSEDefine(int id)
		{
			return string.Format("SE_VL_ITEM_{0}", ((int)id).ToString("000"));
		}
	}
}
