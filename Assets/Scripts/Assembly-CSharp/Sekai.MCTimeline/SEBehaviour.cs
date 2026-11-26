using CP;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class SEBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public string SoundKey { get; set; }

		public float Offset { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (Director.state == global::UnityEngine.Playables.PlayState.Playing)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVirtualLiveSEOneShot(startTime: Offset, cueName: SoundKey);
			}
		}
	}
}
