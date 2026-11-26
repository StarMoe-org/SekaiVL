using Sekai.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterMoveClip))]
	public class MCTimelineCharacterMoveTrack : MCTimelineCharacterBaseTrack
	{
		[global::UnityEngine.HideInInspector]
		public bool IsFigureMan;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData BuiledData;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				CharacterMoveClip characterMoveClip = clip.asset as CharacterMoveClip;
				characterMoveClip.Character = Character;
				characterMoveClip.IsFigureMan = IsFigureMan;
				characterMoveClip.BuiledData = BuiledData;
				characterMoveClip.Character3dId = CharacterId;
			}
			return base.CreateTrackMixer(graph, go, inputCount);
		}
	}
}
