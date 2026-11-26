using Sekai.Core.VirtualLive;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace Sekai.MCTimeline
{
	public class CharacterTalkBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::Sekai.Core.VirtualLive.PerformerModel Character { get; set; }

		public string CueName { get; set; }

		public string Serif { get; set; }

		public global::UnityEngine.UI.Text SerifText { get; set; }

		public float Offset { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (SerifText != null)
			{
				SerifText.gameObject.SetActive(value: true);
			}
			TalkCharacter();
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (SerifText != null)
			{
				SerifText.gameObject.SetActive(value: false);
			}
		}

		public void TalkCharacter()
		{
			if (SerifText != null)
			{
				SerifText.text = Serif;
			}
			Character.PlayVoice(startTime: Offset, cueName: CueName);
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (SerifText != null && !SerifText.gameObject.activeSelf)
			{
				SerifText.gameObject.SetActive(value: true);
			}
		}
	}
}
