using System;
using System.Collections.Generic;
using Sekai.Core.VirtualLive;
using Sekai.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class CharacterLookAtClip : MCTimelineBaseClip
	{
		public enum TargetType
		{
			Position,
			Angle,
			Character,
			Player
		}

		public enum Speed
		{
			Low,
			Middle,
			High,
			Extreme
		}

		[global::UnityEngine.SerializeField]
		private TargetType targetType = TargetType.Character;

		[global::UnityEngine.SerializeField]
		private string direction;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 position;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 angle;

		[global::UnityEngine.SerializeField]
		private int targerCharacterId;

		[global::UnityEngine.SerializeField]
		private bool isContinuousLookAt;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.PerformerModel Character;

		[global::UnityEngine.HideInInspector]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.VirtualLive.PerformerModel> SpawnCharacterDic = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.VirtualLive.PerformerModel>();

		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.GameObject PlayerObj;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData BuiledData;

		public Speed SpeedType { get; set; } = Speed.Middle;

		public TargetType LookAtTargetType
		{
			get
			{
				return targetType;
			}
			set
			{
				targetType = value;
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

		public global::UnityEngine.Vector2 Angle
		{
			get
			{
				return angle;
			}
			set
			{
				angle = value;
			}
		}

		public int TargerCharacterId
		{
			get
			{
				return targerCharacterId;
			}
			set
			{
				targerCharacterId = value;
			}
		}

		public bool IsContinuousLookAt
		{
			get
			{
				return isContinuousLookAt;
			}
			set
			{
				isContinuousLookAt = value;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterLookAtBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterLookAtBehaviour>.Create(graph);
			CharacterLookAtBehaviour behaviour = scriptPlayable.GetBehaviour();
			Speed speed = SpeedType;
			behaviour.SpeedRate = global::System.BitConverter.Int32BitsToSingle(((uint)speed <= 3u) ? (speed switch
			{
				Speed.Low => 1060320051, 
				Speed.Middle => 1065353216, 
				Speed.High => 1069547520, 
				_ => 1075838976, 
			}) : 1065353216);
			behaviour.Character = Character;
			behaviour.Position = GetLookAtPosition();
			behaviour.Angle = angle;
			behaviour.TargerCharacter = ((!SpawnCharacterDic.ContainsKey(targerCharacterId)) ? null : SpawnCharacterDic[targerCharacterId]);
			behaviour.TargetType = targetType;
			behaviour.Player = PlayerObj;
			behaviour.IsContinuousLookAt = isContinuousLookAt;
			return scriptPlayable;
		}

		private float GetLookAtSpeedLate()
		{
			Speed speed = SpeedType;
			if ((uint)speed <= 3u)
			{
				return speed switch
				{
					Speed.Low => 0.7f, 
					Speed.Middle => 1f, 
					Speed.High => 1.5f, 
					_ => 2.5f, 
				};
			}
			return 1f;
		}

		private global::UnityEngine.Vector3 GetLookAtPosition()
		{
			float x;
			float y;
			float z;
			if (string.IsNullOrEmpty(direction))
			{
				x = position.x;
				y = position.y;
				z = position.z;
				return new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
			}
			string text = direction;
			string message;
			if (!(text == "Front"))
			{
				if (!(text == "Back"))
				{
					global::UnityEngine.Vector3 vector = BuiledData.GetPosition(direction);
					float x2 = vector.x;
					float y2 = vector.y;
					z = vector.z;
					y = y2;
					x = x2;
					return new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					};
				}
				message = "注視のdirection指定で後ろが使われています";
			}
			else
			{
				message = "注視のdirection指定で正面が使われています";
			}
			throw new global::System.Exception(message);
		}
	}
}
