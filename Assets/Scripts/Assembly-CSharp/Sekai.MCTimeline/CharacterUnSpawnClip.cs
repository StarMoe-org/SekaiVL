using System;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class CharacterUnSpawnClip : MCTimelineBaseClip
	{
		[global::UnityEngine.SerializeField]
		private string effectKey;

		[global::UnityEngine.SerializeField]
		private bool useCharacterFade;

		[global::UnityEngine.HideInInspector]
		public float Duration;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.PerformerModel Character;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.IStageManager StageManager;

		[global::UnityEngine.HideInInspector]
		public global::System.Action<int> OnUnspawn;

		[global::UnityEngine.HideInInspector]
		public int Character3dId;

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
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterUnSpawnBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CharacterUnSpawnBehaviour>.Create(graph);
			CharacterUnSpawnBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.OnUnspawn = OnUnspawn;
			behaviour.EffectKey = effectKey;
			behaviour.Duration = Duration;
			behaviour.UseCharacterFade = useCharacterFade;
			behaviour.Character3dId = Character3dId;
			behaviour.Character = Character;
			behaviour.StageManager = StageManager;
			return scriptPlayable;
		}
	}
}
