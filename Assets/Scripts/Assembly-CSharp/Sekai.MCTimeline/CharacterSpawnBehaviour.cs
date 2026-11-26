using System;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class CharacterSpawnBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::Sekai.Core.VirtualLive.PerformerModel Character { get; set; }

		public float RotationY { get; set; }

		public string MotionKey { get; set; }

		public string FacialKey { get; set; }

		public string EffectKey { get; set; }

		public global::UnityEngine.Vector3 Position { get; set; }

		public float Duration { get; set; }

		public bool UseCharacterFade { get; set; }

		public global::Sekai.Core.VirtualLive.IStageManager StageManager { get; set; }

		public global::Sekai.Core.VirtualLive.LockOnModule LockOnModule { get; set; }

		public global::System.Action<int> OnCharacterSpawn { get; set; }

		public float Offset { get; set; }

		public int Character3dId { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			SpawnCharacter();
		}

		public void SpawnCharacter()
		{
			OnCharacterSpawn?.Invoke(Character3dId);
			Character.SetPosition(Position);
			Character.Rotation(RotationY);
			Character.ChangeMotion(startTime: Offset, motionName: MotionKey, fade: 0f);
			Character.ChangeFacial(startTime: Offset, motionName: FacialKey, fade: 0f);
			StageManager.SpawnEffect(EffectKey, offset: Offset, position: Position);
			Character.ResetSpringBone();
			Character.gameObject.SetActive(value: true);
			bool flag = UseCharacterFade;
			global::Sekai.Core.VirtualLive.PerformerModel performerModel = Character;
			if (flag)
			{
				float num = Duration;
				float num2 = Offset;
				if (!(num - num2 > 0f))
				{
					global::Sekai.Core.VirtualLive.MCTimelineUtil.KeepLockOnCharacter(LockOnModule, performerModel.Character);
				}
				else
				{
					performerModel.PlayAlphaTween(0f, 1f, num - num2, () =>
					{
						global::Sekai.Core.VirtualLive.MCTimelineUtil.KeepLockOnCharacter(LockOnModule, Character.Character);
					});
				}
			}
			else
			{
				global::Sekai.Core.VirtualLive.MCTimelineUtil.KeepLockOnCharacter(LockOnModule, performerModel.Character);
			}
		}
	}
}
