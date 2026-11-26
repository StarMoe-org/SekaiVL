using Sekai.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterRotateClip))]
	public class MCTimelineCharacterRotateTrack : MCTimelineCharacterBaseTrack
	{
		[global::UnityEngine.HideInInspector]
		public global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData BuiledData;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				CharacterRotateClip characterRotateClip = clip.asset as CharacterRotateClip;
				characterRotateClip.Character = Character;
				characterRotateClip.BuiledData = BuiledData;
				characterRotateClip.Clip = clip;
			}
			return base.CreateTrackMixer(graph, go, inputCount);
		}
	}
}
