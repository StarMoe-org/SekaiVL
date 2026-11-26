using Sekai.Core;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class LightBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public float Intensity { get; set; }

		public float Duration { get; set; }

		public global::Sekai.Core.VirtualLive.IStageManager StageManager { get; set; }

		public global::Sekai.Core.CharacterModel CharacterModel { get; set; }

		public LightClip.TargetType Target { get; set; }

		public float Offset { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			switch (Target)
			{
			case LightClip.TargetType.Stage:
				UpdateStageLight();
				break;
			case LightClip.TargetType.Character:
				UpdateCharacterLight();
				break;
			}
		}

		public void UpdateCharacterLight()
		{
			global::Sekai.Core.CharacterModel characterModel = CharacterModel;
			StageManager.UpdateCharacterAmbientLight(characterIndex: characterModel.formationId, intensity: Intensity, duration: Duration, startTime: Offset, color: new global::UnityEngine.Color
			{
				r = 0.5f,
				g = 0.5f,
				b = 0.5f,
				a = 1f
			});
			global::Sekai.Core.CharacterModel characterModel2 = CharacterModel;
			StageManager.UpdateCharacterRimLight(characterIndex: characterModel2.formationId, duration: Duration, startTime: Offset, color: new global::UnityEngine.Color
			{
				r = 0.5f,
				g = 0.5f,
				b = 0.5f,
				a = 1f
			});
		}

		public void UpdateStageLight()
		{
			StageManager.UpdateStageAmbientLight(intensity: Intensity, duration: Duration, startTime: Offset, color: new global::UnityEngine.Color
			{
				r = 0.5f,
				g = 0.5f,
				b = 0.5f,
				a = 1f
			});
		}
	}
}
