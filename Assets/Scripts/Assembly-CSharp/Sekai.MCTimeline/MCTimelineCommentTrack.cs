using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace Sekai.MCTimeline
{
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::UnityEngine.UI.Text))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CommentClip))]
	public class MCTimelineCommentTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
			global::UnityEngine.Object genericBinding = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>().GetGenericBinding(this);
			global::UnityEngine.UI.Text text = ((genericBinding is null) ? null : (genericBinding as global::UnityEngine.UI.Text));
			foreach (global::UnityEngine.Timeline.TimelineClip item in enumerable)
			{
				global::UnityEngine.Object asset = item.asset;
				CommentClip commentClip = ((asset is null || !(asset is CommentClip)) ? null : (asset as CommentClip));
				if (text != null)
				{
					commentClip.TextObj = text.gameObject;
				}
			}
			return base.CreateTrackMixer(graph, go, inputCount);
		}
	}
}
