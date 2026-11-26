using System;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class AvatarBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public class EventData
		{
			[CustomLabel("アバターモーションID")]
			public int motionID = 1;

			[CustomLabel("1小節内での繰り返し回数")]
			public float repeatCount = 1f;

			[CustomLabel("アバターごとのゆらぎ")]
			public float noise = 0.05f;
		}

		public EventData eventData;

		private global::System.Action<global::Sekai.LivePerformance.AvatarBehaviour.EventData> onBegin;

		public void Setup(global::System.Action<global::Sekai.LivePerformance.AvatarBehaviour.EventData> onBegin)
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
