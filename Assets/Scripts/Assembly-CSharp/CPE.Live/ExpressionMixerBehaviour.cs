using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CPE.Live
{
	public class ExpressionMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }
		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }
	}
}
