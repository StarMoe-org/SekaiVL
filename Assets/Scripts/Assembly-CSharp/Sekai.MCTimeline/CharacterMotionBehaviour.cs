using Sekai.Core.Model;
using Sekai.Core.VirtualLive;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class CharacterMotionBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::Sekai.Core.VirtualLive.PerformerModel Character { get; set; }

		public string FacialKey { get; set; }

		public string MotionKey { get; set; }

		public float Offset { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (!(Character == null))
			{
				bool flag = Character.MotionController.IsEyeballControlFace(FacialKey);
				global::Sekai.Core.Model.MotionController motionController = Character.MotionController;
				if (flag)
				{
					motionController.EnableEyeballControl();
				}
				else
				{
					motionController.DisableEyeballControl();
				}
				MotionCharacter();
			}
		}

		public void MotionCharacter()
		{
			Character.ChangeMotion(startTime: Offset, motionName: MotionKey);
			Character.ChangeFacial(startTime: Offset, motionName: FacialKey);
		}
	}
}
