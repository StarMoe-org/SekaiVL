using System;
using CP.Extensions;
using Sekai.Core.VirtualLive;
using Sekai.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class CharacterSpawnClip : MCTimelineCharacterBaseClip
	{
		[global::UnityEngine.SerializeField]
		private string effectKey;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 position;

		[global::UnityEngine.SerializeField]
		private string targetPosition;

		[global::UnityEngine.SerializeField]
		private string direction;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 directionPos;

		[global::UnityEngine.SerializeField]
		private bool useCharacterFade;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.PerformerModel Character;

		[global::UnityEngine.HideInInspector]
		public float Duration;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData BuiledData;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.IStageManager StageManager;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.LockOnModule LockOnModule;

		[global::UnityEngine.HideInInspector]
		public global::System.Action<int> OnCharacterSpawn;

		[global::UnityEngine.HideInInspector]
		public int Character3dId;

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

		public string Direction
		{
			get
			{
				return direction;
			}
			set
			{
				direction = value;
			}
		}

		public global::UnityEngine.Vector3 DirectionPos
		{
			get
			{
				return directionPos;
			}
			set
			{
				directionPos = value;
			}
		}

		public string EffectKey
		{
			get
			{
				return effectKey;
			}
			set
			{
				effectKey = value;
			}
		}

		public bool UseCharacterFade
		{
			get
			{
				return useCharacterFade;
			}
			set
			{
				useCharacterFade = value;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterSpawnBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterSpawnBehaviour>.Create(graph);
			CharacterSpawnBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.Character = Character;
			behaviour.RotationY = global::Sekai.Core.VirtualLive.MCTimelineUtil.GetRotation(direction, directionPos, GetPosition(), BuiledData);
			behaviour.Position = GetPosition();
			behaviour.MotionKey = motionKey;
			behaviour.FacialKey = facialKey;
			behaviour.EffectKey = effectKey;
			behaviour.StageManager = StageManager;
			behaviour.Duration = Duration;
			behaviour.UseCharacterFade = useCharacterFade;
			behaviour.LockOnModule = LockOnModule;
			behaviour.OnCharacterSpawn = OnCharacterSpawn;
			behaviour.Character3dId = Character3dId;
			behaviour.Offset = Offset;
			return scriptPlayable;
		}

		public global::UnityEngine.Vector3 GetPosition()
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
