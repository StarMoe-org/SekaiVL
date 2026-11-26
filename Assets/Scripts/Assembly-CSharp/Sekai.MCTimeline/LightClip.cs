using System.Collections.Generic;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class LightClip : MCTimelineBaseClip
	{
		public enum TargetType
		{
			Stage,
			Character
		}

		[global::UnityEngine.SerializeField]
		private TargetType targetType;

		[global::UnityEngine.SerializeField]
		private float intensity;

		[global::UnityEngine.SerializeField]
		private int characterId;

		[global::UnityEngine.HideInInspector]
		public float Duration;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.IStageManager StageManager;

		[global::UnityEngine.HideInInspector]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.VirtualLive.PerformerModel> PerformerModels;

		public TargetType SelectedTargetType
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

		public float Intensity
		{
			get
			{
				return intensity;
			}
			set
			{
				intensity = value;
			}
		}

		public int CharacterId
		{
			get
			{
				return characterId;
			}
			set
			{
				characterId = value;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.LightBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.LightBehaviour>.Create(graph);
			LightBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.Target = targetType;
			behaviour.Intensity = intensity;
			behaviour.Duration = Duration;
			behaviour.StageManager = StageManager;
			behaviour.Offset = Offset;
			if (targetType == TargetType.Character)
			{
				behaviour.CharacterModel = PerformerModels[characterId].Character;
			}
			return scriptPlayable;
		}
	}
}
