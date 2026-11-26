using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class FadeBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private bool isEndTweening;

		public global::Sekai.Core.VirtualLive.BaseFrontView FrontView { get; set; }

		public global::UnityEngine.Color Color { get; set; }

		public float Duration { get; set; }

		public float Offset { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			global::Sekai.Core.VirtualLive.BaseFrontView baseFrontView = FrontView;
			isEndTweening = false;
			baseFrontView.Fade(offset: Offset, color: Color, duration: Duration);
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			double time = playable.GetTime();
			double duration = playable.GetDuration();
			float num = Duration;
			if (duration - time <= (double)num && !isEndTweening)
			{
				global::Sekai.Core.VirtualLive.BaseFrontView baseFrontView = FrontView;
				isEndTweening = true;
				float g = Color.g;
				float b = Color.b;
				float r = Color.r;
				baseFrontView.Fade(new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b
				}, num, (float)((double)num - (duration - time)));
			}
		}
	}
}
