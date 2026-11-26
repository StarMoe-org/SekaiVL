using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class StageSwitchClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		[CustomLabel("ステージ拡張モデル番号")]
		[global::UnityEngine.SerializeField]
		private int decorationIndex;

		private global::UnityEngine.GameObject decoration;

		public int DecorationIndex => decorationIndex;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.EmptyPlayableBehaviour>.Create(graph);
		}

		public void BindDecoration(global::UnityEngine.GameObject decoration)
		{
			this.decoration = decoration;
		}

		public void SetActiveDecoration(bool active)
		{
			if (decoration != null)
			{
				decoration.SetActive(active);
			}
		}
	}
}
