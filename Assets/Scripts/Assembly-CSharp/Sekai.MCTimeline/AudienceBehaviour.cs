using CP;
using Sekai.Core.VirtualLive;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class AudienceBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::Sekai.Core.VirtualLive.AvatarManager AvatarManager { get; set; }

		public int MotionId { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			global::Sekai.MasterAvatarMotion masterAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(MotionId);
			if (masterAvatarMotion != null)
			{
				AvatarManager?.ChangeOtherAvatarMotion(masterAvatarMotion);
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			global::Sekai.MasterAvatarMotion masterAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(1);
			if (masterAvatarMotion != null)
			{
				AvatarManager?.ChangeOtherAvatarMotion(masterAvatarMotion);
			}
		}
	}
}
