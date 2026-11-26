using Sekai.Core.VirtualLive;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class PenlightColorBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::Sekai.Core.VirtualLive.AvatarManager AvatarManager { get; set; }

		public int ColorID { get; set; }

		public global::Sekai.UnitType UnitType { get; set; }

		public float Start { get; set; }

		public float End { get; set; }

		public float Noise { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			global::Sekai.Core.VirtualLive.AvatarManager avatarManager = AvatarManager;
			if (avatarManager != null)
			{
				global::Sekai.UnitType unitType = UnitType;
				if (unitType != global::Sekai.UnitType.none)
				{
					avatarManager.ChangeOtherPenlightRandomColor(unitType, Start, End, Noise);
				}
				else
				{
					avatarManager.ChangeOtherPenlightColor(ColorID, Start, End, Noise);
				}
			}
		}
	}
}
