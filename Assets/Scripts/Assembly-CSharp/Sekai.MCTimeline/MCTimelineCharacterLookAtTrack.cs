using System.Collections.Generic;
using Sekai.Core.VirtualLive;
using Sekai.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterLookAtClip))]
	public class MCTimelineCharacterLookAtTrack : MCTimelineCharacterBaseTrack
	{
		[global::UnityEngine.HideInInspector]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.VirtualLive.PerformerModel> SpawnCharacterDic = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.VirtualLive.PerformerModel>();

		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.GameObject PlayerObj;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData BuiledData;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				CharacterLookAtClip characterLookAtClip = clip.asset as CharacterLookAtClip;
				characterLookAtClip.Character = Character;
				characterLookAtClip.SpawnCharacterDic = SpawnCharacterDic;
				characterLookAtClip.PlayerObj = PlayerObj;
				characterLookAtClip.BuiledData = BuiledData;
			}
			return base.CreateTrackMixer(graph, go, inputCount);
		}
	}
}
