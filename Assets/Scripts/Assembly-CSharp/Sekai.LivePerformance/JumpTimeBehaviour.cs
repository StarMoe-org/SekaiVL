using System;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class JumpTimeBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public class EventData
		{
			[CustomLabel("飛べる最大の高さ")]
			public float maxHeight = 5f;

			[CustomLabel("重力")]
			public float gravity = 10f;

			[CustomLabel("ジャンプ力の最小値")]
			public float powerMin = 0.8f;

			[CustomLabel("ジャンプ力の最大値")]
			public float powerMax = 5f;

			[CustomLabel("CPUのジャンプまでの時間最小")]
			public float cpuRandomTimeMin = 1.5f;

			[CustomLabel("CPUのジャンプまでの時間最大")]
			public float cpuRandomTimeMax = 4f;

			[CustomLabel("自動ジャンプのばらつき具合(0.0 - 1.0)")]
			public float autoRandomness = 0.4f;

			[CustomLabel("無限ジャンプモードか否か")]
			public bool isInfinite;
		}

		public EventData eventData;

		private global::System.Action<global::Sekai.LivePerformance.JumpTimeBehaviour.EventData> onBegin;

		private global::System.Action onEnd;

		public void Setup(global::System.Action<global::Sekai.LivePerformance.JumpTimeBehaviour.EventData> onBegin, global::System.Action onEnd)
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
