using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class GlobalSpotLightBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Vector3 CenterPosition { get; set; }

		public float FadeStartRadius { get; set; }

		public float FadeEndRadius { get; set; }

		public float Duration { get; set; }

		public global::Sekai.Core.VirtualLive.IStageManager StageManager { get; set; }

		public float Offset { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			global::Sekai.Core.VirtualLive.IStageManager stageManager = StageManager;
			stageManager.UpdateGlobalSpotLight(stageManager.GlobalSpotLight.OuterColor, CenterPosition, FadeStartRadius, FadeEndRadius, Duration, Offset);
		}
	}
}
