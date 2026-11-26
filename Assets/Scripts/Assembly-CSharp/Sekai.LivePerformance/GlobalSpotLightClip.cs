using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class GlobalSpotLightClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public GlobalSpotLightBehaviour template = new GlobalSpotLightBehaviour();

		public GlobalSpotLightBehaviour Behaviour { get; private set; }

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.GlobalSpotLightBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.GlobalSpotLightBehaviour>.Create(graph, template);
			Behaviour = scriptPlayable.GetBehaviour();
			return scriptPlayable;
		}
	}
}
