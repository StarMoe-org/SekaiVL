using Sekai.Core;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	public class FogMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::Sekai.Core.SekaiGlobalSettings globalSettings;

		public void Setup(global::Sekai.Core.SekaiGlobalSettings globalSettings)
		{
			this.globalSettings = globalSettings;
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
				FogBehaviour behaviour = ((global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.FogBehaviour>)playable.GetInput(num)).GetBehaviour();
				if (globalSettings != null)
				{
					behaviour.Setup(globalSettings);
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
