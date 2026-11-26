using System;
using System.Collections.Generic;

namespace Sekai.Core.VirtualLive
{
	public class StateFactory
	{
		public static IState[] Create(global::Sekai.VirtualLiveBootData bootData)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.IState> list = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.IState>();
			bool flag = bootData.VirtualLiveDataList.Any((global::Sekai.BaseVirtualLiveData virtualLiveData) =>
			{
				if (virtualLiveData != null)
				{
					bool flag5 = virtualLiveData is global::Sekai.VirtualMessageData;
					if (!flag5)
					{
						return false;
					}
					global::Sekai.VirtualMessageData virtualMessageData3 = virtualLiveData as global::Sekai.VirtualMessageData;
					return flag5;
				}
				return false;
			});
			if (!flag)
			{
				list.Add(new WaitState());
			}
			foreach (global::Sekai.BaseVirtualLiveData virtualLiveData in bootData.VirtualLiveDataList)
			{
				if (virtualLiveData == null)
				{
					continue;
				}
				if (virtualLiveData is global::Sekai.MCData)
				{
					global::Sekai.MCData mCData = virtualLiveData as global::Sekai.MCData;
					bool flag2 = virtualLiveData is global::Sekai.MCData;
					global::Sekai.MCData data;
					if (!flag2)
					{
						data = null;
					}
					else
					{
						global::Sekai.MCData mCData2 = virtualLiveData as global::Sekai.MCData;
						data = ((!flag2) ? null : mCData);
					}
					list.Add(new MCState(data));
				}
				if (virtualLiveData is global::Sekai.LiveData)
				{
					list.Add(new LiveState(virtualLiveData as global::Sekai.LiveData));
				}
				if (virtualLiveData is global::Sekai.MCTimelineData)
				{
					global::Sekai.MCTimelineData mCTimelineData = virtualLiveData as global::Sekai.MCTimelineData;
					bool flag3 = virtualLiveData is global::Sekai.MCTimelineData;
					global::Sekai.MCTimelineData timelineData;
					if (!flag3)
					{
						timelineData = null;
					}
					else
					{
						global::Sekai.MCTimelineData mCTimelineData2 = virtualLiveData as global::Sekai.MCTimelineData;
						timelineData = ((!flag3) ? null : mCTimelineData);
					}
					list.Add(new MCTimelineState(timelineData));
				}
				if (virtualLiveData is global::Sekai.VirtualMessageData)
				{
					global::Sekai.VirtualMessageData virtualMessageData = virtualLiveData as global::Sekai.VirtualMessageData;
					bool flag4 = virtualLiveData is global::Sekai.VirtualMessageData;
					global::Sekai.VirtualMessageData timelineData2;
					if (!flag4)
					{
						timelineData2 = null;
					}
					else
					{
						global::Sekai.VirtualMessageData virtualMessageData2 = virtualLiveData as global::Sekai.VirtualMessageData;
						timelineData2 = ((!flag4) ? null : virtualMessageData);
					}
					list.Add(new VirtualMessageState(timelineData2));
				}
			}
			if (flag)
			{
				if (list != null)
				{
					return list.ToArray();
				}
				throw new global::System.NullReferenceException();
			}
			list.Add(new FinalState());
			return list.ToArray();
		}
	}
}
