using UnityEngine.Playables;
using UnityEngine.UI;

namespace Sekai.MCTimeline
{
	public class CommentBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public string Comment { get; set; }

		public global::UnityEngine.UI.Text CommentText { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (CommentText != null)
			{
				CommentText.gameObject.SetActive(value: true);
				CommentText.text = Comment;
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (CommentText != null)
			{
				CommentText.gameObject.SetActive(value: false);
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (CommentText != null && !CommentText.gameObject.activeSelf)
			{
				CommentText.gameObject.SetActive(value: true);
			}
		}
	}
}
