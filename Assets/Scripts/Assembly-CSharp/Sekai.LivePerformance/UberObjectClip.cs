using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class UberObjectClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public UberObjectBehaviour template = new UberObjectBehaviour();

		public UberObjectBehaviour Behaviour { get; private set; }

		public global::UnityEngine.GameObject UberObject { get; set; }

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.UberObjectBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.UberObjectBehaviour>.Create(graph, template);
			Behaviour = scriptPlayable.GetBehaviour();
			Behaviour.SetUberObjectInstance(UberObject);
			Behaviour.OnDestroy = OnDestroyPlayable;
			return scriptPlayable;
		}

		private void OnDestroyPlayable()
		{
			if (!(UberObject == null))
			{
				UnityEngine.Object.Destroy(UberObject);
			}
		}
	}
}
