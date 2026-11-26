using CP.Extensions;
using Sekai.Core.VirtualLive;
using Sekai.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class EffectClip : MCTimelineBaseClip
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 position;

		[global::UnityEngine.SerializeField]
		private string targetPosition;

		[global::UnityEngine.SerializeField]
		private string effect;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.IStageManager StageManager;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData BuiledData;

		public string Effect
		{
			get
			{
				return effect;
			}
			set
			{
				effect = value;
			}
		}

		public global::UnityEngine.Vector3 Position
		{
			get
			{
				return position;
			}
			set
			{
				position = value;
			}
		}

		public string TargetPosition
		{
			get
			{
				return targetPosition;
			}
			set
			{
				targetPosition = value;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.EffectBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.EffectBehaviour>.Create(graph);
			EffectBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.StageManager = StageManager;
			behaviour.Position = GetPosition();
			behaviour.EffectKey = effect;
			behaviour.Offset = Offset;
			return scriptPlayable;
		}

		private global::UnityEngine.Vector3 GetPosition()
		{
			float x;
			float z;
			float y;
			if (targetPosition.IsNullOrEmpty())
			{
				x = position.x;
				z = position.z;
				y = 0f;
			}
			else
			{
				global::UnityEngine.Vector3 vector = BuiledData.GetPosition(targetPosition);
				float x2 = vector.x;
				float y2 = vector.y;
				z = vector.z;
				y = y2;
				x = x2;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}
	}
}
