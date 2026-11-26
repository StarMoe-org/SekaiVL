using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class MeshMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			double time = Director.time;
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num2];
				global::UnityEngine.Object asset = timelineClip.asset;
				MeshClip meshClip = ((asset is null || !(asset is MeshClip)) ? null : (asset as MeshClip));
				if (!(meshClip == null))
				{
					MeshBehaviour template = meshClip.template;
					float inputWeight = playable.GetInputWeight(num);
					double start = timelineClip.start;
					double duration = timelineClip.duration;
					if ((float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f)
					{
						meshClip.Behaviour.SetProperty(template.color, inputWeight * template.intensity);
						meshClip.Behaviour.FollowingCharacter();
					}
				}
				array = Clips;
				num2 = (uint)(num + 1);
				num++;
			}
		}
	}
}
