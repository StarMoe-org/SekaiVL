using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace Sekai.MCTimeline
{
	public class CommentClip : MCTimelineBaseClip
	{
		[global::UnityEngine.SerializeField]
		[global::NaughtyAttributes.LabelAttribute("コメント")]
		public string Comment;

		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.GameObject TextObj;

		public new global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CommentBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CommentBehaviour>.Create(graph);
			if (TextObj != null)
			{
				CommentBehaviour behaviour = scriptPlayable.GetBehaviour();
				behaviour.CommentText = TextObj.GetComponent<global::UnityEngine.UI.Text>();
				behaviour.Comment = Comment;
			}
			return scriptPlayable;
		}
	}
}
