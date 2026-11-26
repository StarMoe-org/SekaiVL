using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class FarAvatarPenlightClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public FarAvatarPenlightBehaviour template = new FarAvatarPenlightBehaviour();

		public FarAvatarPenlightBehaviour Behaviour { get; private set; }

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.FarAvatarPenlightBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.FarAvatarPenlightBehaviour>.Create(graph, template);
			Behaviour = scriptPlayable.GetBehaviour();
			return scriptPlayable;
		}
	}
}
