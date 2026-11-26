using Sekai.Core;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	public class AmbientLightMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::Sekai.Core.SekaiCharacterAmbientLight characterAmbientLight;

		private global::Sekai.SekaiAmbientLight stageAmbientLight;

		public void Setup(global::Sekai.Core.SekaiCharacterAmbientLight characterAmbientLight)
		{
			this.characterAmbientLight = characterAmbientLight;
		}

		public void Setup(global::Sekai.SekaiAmbientLight stageAmbientLight)
		{
			this.stageAmbientLight = stageAmbientLight;
		}

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			if (playable.GetInputCount() < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				AmbientLightBehaviour behaviour = ((global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.AmbientLightBehaviour>)playable.GetInput(num)).GetBehaviour();
				if (stageAmbientLight != null)
				{
					behaviour.Setup(stageAmbientLight);
				}
				else if (characterAmbientLight != null)
				{
					behaviour.Setup(characterAmbientLight);
				}
				if (num + 1 >= playable.GetInputCount())
				{
					break;
				}
				num++;
			}
		}
	}
}
