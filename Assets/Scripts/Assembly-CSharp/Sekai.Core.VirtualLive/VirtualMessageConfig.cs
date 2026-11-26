using System.Collections.Generic;

namespace Sekai.Core.VirtualLive
{
	public class VirtualMessageConfig
	{
		public enum AvatarCameraHeightOffsetGroup
		{
			GROUP_SS = 28,
			GROUP_S = 30,
			GROUP_M = 32,
			GROUP_L = 34,
			GROUP_LL = 36,
			GROUP_XL = 38
		}

		public static float VirtualMessageCameraZoomRate = 0.3f;

		public static float VirtualMessageCameraMaxZoomRate = 0.8f;

		public static global::System.Collections.Generic.Dictionary<int, float> VirtualMessageCharacterIdCameraHeightOffsetDic = new global::System.Collections.Generic.Dictionary<int, float>
		{
			{ 1, 32f },
			{ 2, 30f },
			{ 3, 34f },
			{ 4, 30f },
			{ 5, 30f },
			{ 6, 32f },
			{ 7, 30f },
			{ 8, 34f },
			{ 9, 30f },
			{ 10, 32f },
			{ 11, 36f },
			{ 12, 38f },
			{ 13, 36f },
			{ 14, 28f },
			{ 15, 30f },
			{ 16, 38f },
			{ 17, 28f },
			{ 18, 32f },
			{ 19, 30f },
			{ 20, 32f },
			{ 21, 30f },
			{ 22, 28f },
			{ 23, 30f },
			{ 24, 32f },
			{ 25, 34f },
			{ 26, 36f }
		};
	}
}
