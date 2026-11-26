using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterMotionClip))]
	public class MCTimelineCharacterMotionTrack : MCTimelineCharacterBaseTrack
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				CharacterMotionClip characterMotionClip = clip.asset as CharacterMotionClip;
				characterMotionClip.Character = Character;
				characterMotionClip.Clip = clip;
			}
			return base.CreateTrackMixer(graph, go, inputCount);
		}
	}
}
