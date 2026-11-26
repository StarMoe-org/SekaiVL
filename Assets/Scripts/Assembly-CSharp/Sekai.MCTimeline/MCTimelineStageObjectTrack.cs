using System.Collections.Generic;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(StageObjectClip))]
	public class MCTimelineStageObjectTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.IStageManager StageManager;

		[global::UnityEngine.HideInInspector]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterGameCharacter> GameCharacters;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				StageObjectClip stageObjectClip = clip.asset as StageObjectClip;
				stageObjectClip.Stage = StageManager;
				stageObjectClip.GameCharacters = GameCharacters;
			}
			return base.CreateTrackMixer(graph, go, inputCount);
		}
	}
}
