using System;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class PenlightTimeBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public class EventData
		{
			[CustomLabel("ペンライトカラーID")]
			public int colorID = 1;
		}

		public EventData eventData;

		private global::System.Action<global::Sekai.LivePerformance.PenlightTimeBehaviour.EventData> onBegin;

		private global::System.Action onEnd;

		public void Setup(global::System.Action<global::Sekai.LivePerformance.PenlightTimeBehaviour.EventData> onBegin, global::System.Action onEnd)
		{
			this.onBegin = onBegin;
			this.onEnd = onEnd;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			onBegin?.Invoke(eventData);
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			if (playable.GetPlayState() == global::UnityEngine.Playables.PlayState.Paused)
			{
				onEnd?.Invoke();
			}
		}
	}
}
