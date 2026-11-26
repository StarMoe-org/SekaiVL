using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class EffectClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public EffectBehaviour template = new EffectBehaviour();

		public EffectBehaviour Behaviour { get; private set; }

		public global::UnityEngine.GameObject EffectObject { get; set; }

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.EffectBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.EffectBehaviour>.Create(graph, template);
			Behaviour = scriptPlayable.GetBehaviour();
			Behaviour.SetEffectInstance(EffectObject);
			Behaviour.OnDestroy = OnDestroyPlayable;
			return scriptPlayable;
		}

		private void OnDestroyPlayable()
		{
			if (!(EffectObject == null))
			{
				UnityEngine.Object.Destroy(EffectObject);
				EffectObject = null;
			}
		}
	}
}
