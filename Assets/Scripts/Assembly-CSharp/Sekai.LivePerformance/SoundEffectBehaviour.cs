using System;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class SoundEffectBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public class EventData
		{
			[CustomLabel("効果音キュー名")]
			public string cueName;
		}

		public EventData eventData;

		private global::System.Action<global::Sekai.LivePerformance.SoundEffectBehaviour.EventData> onBegin;

		public void Setup(global::System.Action<global::Sekai.LivePerformance.SoundEffectBehaviour.EventData> onBegin)
		{
			this.onBegin = onBegin;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			onBegin?.Invoke(eventData);
		}
	}
}
