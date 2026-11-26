using System;
using CP;
using Sekai.Core.VirtualLive;

namespace Sekai
{
	public static class VirtualLiveUtility
	{
		public static int CurrentVirtualLiveId => VirtualLiveBootData.ActiveBootData?.MasterVirtualLive?.id ?? 0;

		public static int GetMusicVideoDataId(MasterVirtualLiveSetlist setlist, MasterMusicVocal vocal)
		{
			if (setlist == null) return vocal?.musicId ?? 0;
			if (!setlist.musicVideoDataId.HasValue)
			{
				return vocal?.musicId ?? 0;
			}
			int num = setlist.musicVideoDataId.Value;
			string text = num.ToString();
			if (text.Length == 6 && (text[0] == '1' || text[0] == '2'))
			{
				CP.LogUtility.LogError($"musicVideoDataId invalid for VL: setlist={setlist.id}, id={num}");
				return 0;
			}
			return num;
		}
	}
}
