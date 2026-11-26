using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sekai.VirtualLive
{
	public class VirtualLivePerformerBundleBuildData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.TooltipAttribute("演者の立ち位置設定")]
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.VirtualLive.PerformerStandingPositionData> performerStandingPositionDatas;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.VirtualLive.PerformerStandingPositionData> standingPositionList = new global::System.Collections.Generic.List<global::Sekai.VirtualLive.PerformerStandingPositionData>();

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Vector3> performerStandingPositionDataDict = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Vector3>();

		public global::System.Collections.Generic.List<global::Sekai.VirtualLive.PerformerStandingPositionData> PerformerStandingPositionDatas
		{
			get
			{
				return performerStandingPositionDatas;
			}
			set
			{
				performerStandingPositionDatas = value;
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.VirtualLive.PerformerStandingPositionData> StandingPositionList
		{
			get
			{
				return standingPositionList;
			}
			set
			{
				standingPositionList = value;
			}
		}

		public void Initialize()
		{
			performerStandingPositionDataDict.Clear();
			performerStandingPositionDataDict = performerStandingPositionDatas.Union(standingPositionList).ToDictionary((PerformerStandingPositionData data) => data.PositionKey, (PerformerStandingPositionData data) => data.Position);
		}

		public global::UnityEngine.Vector3 GetPosition(string key)
		{
			return performerStandingPositionDataDict[key];
		}
	}
}
