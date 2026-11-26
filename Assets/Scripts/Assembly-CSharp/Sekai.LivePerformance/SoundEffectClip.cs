using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class SoundEffectClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public SoundEffectBehaviour template = new SoundEffectBehaviour();

		public SoundEffectBehaviour Behaviour { get; private set; }

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.SoundEffectBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.SoundEffectBehaviour>.Create(graph, template);
			Behaviour = scriptPlayable.GetBehaviour();
			return scriptPlayable;
		}
	}
}
