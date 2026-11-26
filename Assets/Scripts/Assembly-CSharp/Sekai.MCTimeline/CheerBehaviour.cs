using Sekai.Core.VirtualLive;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class CheerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public string AisacKey { get; set; }

		public global::Sekai.Core.VirtualLive.AvatarManager AvatarManager { get; set; }

		public float Volume { get; set; }

		public float FadeOutTime { get; set; }

		public float FadeInTime { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }
	}
}
