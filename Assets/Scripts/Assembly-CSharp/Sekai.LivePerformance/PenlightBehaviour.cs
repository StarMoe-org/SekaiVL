using System;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class PenlightBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public class EventData
		{
			[CustomLabel("ペンライトカラーID")]
			public int colorID = 1;

			[CustomLabel("色開智箇所(0.0 - 1.0)")]
			public float start = 1f;

			[CustomLabel("色終了箇所(0.0 - 1.0)")]
			public float end = 1f;

			[CustomLabel("アバターごとのゆらぎ")]
			public float noise = 0.05f;
		}

		public EventData eventData;

		private global::System.Action<global::Sekai.LivePerformance.PenlightBehaviour.EventData> onBegin;

		public void Setup(global::System.Action<global::Sekai.LivePerformance.PenlightBehaviour.EventData> onBegin)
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
