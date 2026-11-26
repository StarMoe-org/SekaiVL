using System;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.8f, 0.2f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterOverrideClip))]
	public class CharacterOverrideTrack : global::UnityEngine.Timeline.TrackAsset, ICustomizableTrackDisplayLabel
	{
		[global::UnityEngine.SerializeField]
		private int _characterIndex;

		[global::UnityEngine.SerializeField]
		private bool _isInsertCharacter;

		[global::UnityEngine.SerializeField]
		private int _formationId;

		public int CharacterIndex => _characterIndex;

		public bool IsInsertCharacter => _isInsertCharacter;

		public int FormationId => _formationId;

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public int OverrideCharacterIndex { get; set; } = -1;

		public void Setup(int characterIndex, bool isInsertCharacter, int formationId)
		{
			_characterIndex = characterIndex;
			_isInsertCharacter = isInsertCharacter;
			_formationId = formationId;
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject gameObject, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in m_Clips)
			{
				UnityEngine.Object asset = clip.asset;
				if (asset is not null && asset is CharacterOverrideClip)
				{
					(asset as CharacterOverrideClip).SetTrack(this);
				}
			}
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterOverrideMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterOverrideMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			scriptPlayable.GetBehaviour().Initialize(component, m_Clips, this);
			return scriptPlayable;
		}

		public string GetDisplayLabel()
		{
			return "";
		}
	}
}
