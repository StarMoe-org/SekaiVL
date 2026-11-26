using System;
using System.Collections.Generic;
using System.Linq;
using CP.Extensions;
using Sekai.Core.VirtualLive;
using Sekai.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	public class CharacterMoveClip : MCTimelineCharacterBaseClip
	{
		public enum Speed
		{
			Low,
			Middle,
			High,
			Extreme
		}

		[global::UnityEngine.SerializeField]
		private Speed speed;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 position;

		[global::UnityEngine.SerializeField]
		private string targetPosition;

		[global::UnityEngine.SerializeField]
		private string direction;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 directionPos;

		[global::UnityEngine.SerializeField]
		private bool isKeepRotate;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.PerformerModel Character;

		[global::UnityEngine.HideInInspector]
		public bool IsFigureMan;

		[global::UnityEngine.HideInInspector]
		public int Character3dId;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData BuiledData;

		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Timeline.TimelineAsset TimelineAsset;

		private global::UnityEngine.Timeline.TimelineClip timelineClip;

		private global::UnityEngine.Vector3 firstPosition = global::UnityEngine.Vector3.zero;

		public Speed SpeedType
		{
			get
			{
				return speed;
			}
			set
			{
				speed = value;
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

		public string MoveKey => GetMoveKey();

		public bool IsKeepRotate
		{
			get
			{
				return isKeepRotate;
			}
			set
			{
				isKeepRotate = value;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterMoveBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterMoveBehaviour>.Create(graph);
			CharacterMoveBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.Character = Character;
			behaviour.RotationY = global::Sekai.Core.VirtualLive.MCTimelineUtil.GetRotation(direction, directionPos, GetPosition(this), BuiledData);
			behaviour.Position = GetPosition(this);
			behaviour.MotionKey = motionKey;
			behaviour.FacialKey = facialKey;
			behaviour.MoveKey = GetMoveKey();
			behaviour.Speed = speed;
			behaviour.Offset = Offset;
			behaviour.IsKeepRotate = isKeepRotate;
			return scriptPlayable;
		}

		public global::UnityEngine.Vector3 GetPosition(CharacterMoveClip clip)
		{
			float x;
			float z;
			float y;
			if (clip.targetPosition.IsNullOrEmpty())
			{
				x = clip.position.x;
				z = clip.position.z;
				y = 0f;
			}
			else
			{
				global::UnityEngine.Vector3 vector = BuiledData.GetPosition(clip.targetPosition);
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

		public string GetMoveKey()
		{
			Speed speed = this.speed;
			if (IsFigureMan)
			{
				switch (speed)
				{
				case Speed.Low:
					return "m_normal_walk_01";
				default:
					global::UnityEngine.Debug.LogError("移動イベントが不正(男性).");
					return string.Empty;
				case Speed.High:
					return "m_normal_walk_02";
				case Speed.Extreme:
					return "m_normal_walk_03";
				}
			}
			if ((uint)speed < 3u)
			{
				return (speed == Speed.Low) ? "w_normal_walk_01" : ((this.speed != Speed.Middle) ? "w_normal_walk_03" : "w_normal_walk_02");
			}
			global::UnityEngine.Debug.LogError("移動イベントが不正(女性).");
			return string.Empty;
		}

		public void SetDuration()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> list = GetCharacterTrack<MCTimelineCharacterMoveTrack>().GetClips().ToList();
			CharacterMoveClip characterMoveClip;
			if (list.Count() >= 1)
			{
				int num = -1;
				while (true)
				{
					UnityEngine.Object asset = list[num + 1].asset;
					if (!(((asset is null || !(asset is CharacterMoveClip)) ? null : (asset as CharacterMoveClip)) == this))
					{
						if (num + 2 < list.Count())
						{
							num++;
							continue;
						}
						characterMoveClip = null;
						break;
					}
					timelineClip = list[num + 1];
					if (num != -1)
					{
						UnityEngine.Object asset2 = list[num].asset;
						characterMoveClip = ((asset2 is null) ? null : (asset2 as CharacterMoveClip));
						break;
					}
					global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> clips = GetCharacterTrack<MCTimelineCharacterSpawnTrack>().GetClips();
					if (clips.Count() < 1)
					{
						characterMoveClip = null;
						break;
					}
					firstPosition = (clips.First().asset as CharacterSpawnClip).GetPosition();
					characterMoveClip = null;
					break;
				}
			}
			else
			{
				characterMoveClip = null;
			}
			float y;
			float num2;
			float num3;
			if (characterMoveClip != null)
			{
				global::UnityEngine.Vector3 vector = GetPosition(characterMoveClip);
				float z = vector.z;
				float x = vector.x;
				y = vector.y;
				num2 = x;
				num3 = z;
			}
			else
			{
				num2 = firstPosition.x;
				y = firstPosition.y;
				num3 = firstPosition.z;
			}
			global::UnityEngine.Vector3 vector2 = GetPosition(this);
			Speed speed = this.speed;
			float num4 = ((speed != Speed.Low) ? ((float)global::System.Math.Sqrt((num3 - vector2.z) * (num3 - vector2.z) + ((num2 - vector2.x) * (num2 - vector2.x) + (y - vector2.y) * (y - vector2.y))) * ((speed != Speed.High) ? 0.75f : 0.5f)) : ((float)global::System.Math.Sqrt((num3 - vector2.z) * (num3 - vector2.z) + ((num2 - vector2.x) * (num2 - vector2.x) + (y - vector2.y) * (y - vector2.y)))));
			timelineClip.duration = num4 + (isKeepRotate ? 0f : 0.3f);
		}

		public static float GetMoveDuration(float length, Speed speed)
		{
			float num;
			switch (speed)
			{
			case Speed.Low:
				return length;
			case Speed.High:
				num = 0.5f;
				break;
			default:
				num = 0.75f;
				break;
			}
			return length * num;
		}

		private T GetCharacterTrack<T>() where T : MCTimelineCharacterBaseTrack
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = (from t in TimelineAsset.GetOutputTracks()
				where t.GetType() == typeof(T)
				select t).ToList();
			T val;
			if (list.Count != 0)
			{
				using global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>.Enumerator enumerator = list.GetEnumerator();
				do
				{
					if (!enumerator.MoveNext())
					{
						val = null;
						break;
					}
					val = enumerator.Current as T;
					if (val is null)
					{
						throw new global::System.NullReferenceException();
					}
					if (val is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				while (val.CharacterId != Character3dId);
			}
			else
			{
				val = null;
			}
			return val;
		}
	}
}
