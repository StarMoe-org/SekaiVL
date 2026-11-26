using System;
using Sekai.Core.VirtualLive;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class CheerStopBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public string AisacKey { get; set; }

		public global::Sekai.Core.VirtualLive.AvatarManager AvatarManager { get; set; }

		public float Duration { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			bool flag = global::System.Enum.TryParse<global::Sekai.AisacKey>(AisacKey, out var result);
			global::Sekai.Core.VirtualLive.AvatarManager avatarManager = AvatarManager;
			if (avatarManager != null)
			{
				avatarManager.UpdateVirtualLiveAisac(duration: Duration, aisacKey: result, volume: 0f);
			}
		}
	}
}
