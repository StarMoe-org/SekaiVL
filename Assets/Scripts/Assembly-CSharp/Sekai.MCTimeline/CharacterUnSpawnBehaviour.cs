using System;
using Sekai.Core.VirtualLive;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class CharacterUnSpawnBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::Sekai.Core.VirtualLive.PerformerModel Character { get; set; }

		public string EffectKey { get; set; }

		public float Duration { get; set; }

		public bool UseCharacterFade { get; set; }

		public global::Sekai.Core.VirtualLive.IStageManager StageManager { get; set; }

		public global::System.Action<int> OnUnspawn { get; set; }

		public int Character3dId { get; set; }

		public float Offset { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			Character.OnUnspawn(Offset);
			if (UseCharacterFade)
			{
				float num = Duration;
				float num2 = Offset;
				if (!(num - num2 > 0f))
				{
					Unspawn();
					return;
				}
				Character.PlayAlphaTween(1f, 0f, num - num2, () =>
				{
					Unspawn();
				});
			}
			else
			{
				Unspawn();
			}
			void Unspawn()
			{
				global::Sekai.Core.VirtualLive.PerformerModel performerModel = Character;
				StageManager.SpawnEffect(EffectKey, performerModel.transform.position, Offset);
				OnUnspawn?.Invoke(Character3dId);
			}
		}
	}
}
