using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Sekai.Core.Setup3DUtility;
using Sekai.Live.Model;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class CharacterOverrideMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::Sekai.Core.CharacterModel _defaultCharacter;

		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		public global::UnityEngine.Playables.PlayableDirector Director { get; private set; }

		public global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> Clips { get; private set; }

		public CharacterOverrideTrack Track { get; set; }

		private global::System.Collections.Generic.IEnumerable<global::UnityEngine.Playables.PlayableBinding> Bindings => Director.playableAsset.outputs;

		public void Initialize(global::UnityEngine.Playables.PlayableDirector director, global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> clips, CharacterOverrideTrack track)
		{
			Track = track;
			Director = director;
			Clips = clips;
			global::Sekai.Live.Model.MusicVideoModel instance = global::Sekai.Live.Model.MusicVideoModel.Instance;
			CharacterOverrideTrack characterOverrideTrack = Track;
			_defaultCharacter = instance.MainCharacterModel.GetCharacter(characterOverrideTrack.FormationId);
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			global::Sekai.Live.Model.MusicVideoModel instance = global::Sekai.Live.Model.MusicVideoModel.Instance;
			if (instance == null)
			{
				return;
			}
			global::Sekai.Live.Model.MusicVideoCharacterModel mainCharacterModel = instance.MainCharacterModel;
			CharacterOverrideTrack characterOverrideTrack = Track;
			global::Sekai.Core.CharacterModel characterModel = mainCharacterModel.trackCharacterBindArray[characterOverrideTrack.FormationId];
			if (characterModel != null)
			{
				characterModel.UpdateMeshView(isVisible: false);
			}
			global::UnityEngine.Timeline.TimelineClip clip = GetClip(playable.GetTime());
			if (clip != null)
			{
				UnityEngine.Object asset = clip.asset;
				if (asset is not null && asset is CharacterOverrideClip)
				{
					CharacterOverrideClip characterOverrideClip = asset as CharacterOverrideClip;
					int characterIndex = characterOverrideClip.characterIndex;
					if ((uint)characterIndex >> 31 << 31 == 0)
					{
						global::Sekai.Core.CharacterModel character = mainCharacterModel.GetCharacter(characterIndex);
						Track.OverrideCharacterIndex = characterOverrideClip.characterIndex;
						if (character != null)
						{
							if (characterModel == null || _currentClip == null || characterModel.formationId != character.formationId)
							{
								BindCharacter(character);
								CharacterOverrideTrack characterOverrideTrack2 = Track;
								character.OverrideRendererFormationId(stencilFormationId: characterOverrideTrack2.CharacterIndex, rendererFormationId: characterOverrideTrack2.FormationId);
								mainCharacterModel.characterUsedMap[character.gameObject] = true;
							}
							character.UpdatePosition(characterOverrideClip.characterPosition);
							character.UpdateMeshView(!characterOverrideClip.hideCharacter);
						}
						CharacterOverrideTrack characterOverrideTrack3 = Track;
						global::Sekai.Core.CharacterModel[] trackCharacterBindArray = mainCharacterModel.trackCharacterBindArray;
						if (trackCharacterBindArray == null)
						{
							throw new global::System.NullReferenceException();
						}
						int formationId = characterOverrideTrack3.FormationId;
						if (character is not null)
						{
							object obj = character;
							if (((!trackCharacterBindArray.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							trackCharacterBindArray[formationId] = character;
							_currentClip = clip;
						}
						else
						{
							trackCharacterBindArray[formationId] = character;
							_currentClip = clip;
						}
					}
				}
			}
			else
			{
				global::Sekai.Core.CharacterModel defaultCharacter;
				if (characterModel == null)
				{
					defaultCharacter = _defaultCharacter;
				}
				else
				{
					if (!(_defaultCharacter != null))
					{
						_currentClip = null;
						goto IL_05ed;
					}
					defaultCharacter = _defaultCharacter;
					if (characterModel.formationId == defaultCharacter.formationId)
					{
						_currentClip = null;
						goto IL_05ed;
					}
				}
				BindCharacter(defaultCharacter);
				CharacterOverrideTrack characterOverrideTrack4 = Track;
				global::Sekai.Core.CharacterModel[] trackCharacterBindArray2 = mainCharacterModel.trackCharacterBindArray;
				if (trackCharacterBindArray2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Sekai.Core.CharacterModel defaultCharacter2 = _defaultCharacter;
				int formationId2 = characterOverrideTrack4.FormationId;
				if (defaultCharacter2 is not null)
				{
					object obj2 = defaultCharacter2;
					if (((!trackCharacterBindArray2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					trackCharacterBindArray2[formationId2] = defaultCharacter2;
				}
				else
				{
					trackCharacterBindArray2[formationId2] = defaultCharacter2;
				}
				_currentClip = null;
			}
			IL_05ed:
			global::Sekai.Live.Model.MusicVideoCharacterModel mainCharacterModel2 = global::Sekai.Live.Model.MusicVideoModel.Instance.MainCharacterModel;
			CharacterOverrideTrack characterOverrideTrack5 = Track;
			mainCharacterModel2.characterOverrideMap[characterOverrideTrack5.FormationId] = characterOverrideTrack5.OverrideCharacterIndex;
		}

		private void BindCharacter(global::Sekai.Core.CharacterModel characterModel)
		{
			if (characterModel == null)
			{
				return;
			}
			foreach (global::UnityEngine.Playables.PlayableBinding binding in Bindings)
			{
				string streamName = binding.streamName;
				CharacterOverrideTrack characterOverrideTrack = Track;
				if (streamName == global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetCharacterTrackName(characterOverrideTrack.CharacterIndex, characterOverrideTrack.IsInsertCharacter) && binding.outputTargetType == typeof(global::UnityEngine.Animator) && characterModel.TryGetComponent<global::UnityEngine.Animator>(out var component))
				{
					Director.SetGenericBinding(binding.sourceObject, component);
				}
				string streamName2 = binding.streamName;
				CharacterOverrideTrack characterOverrideTrack2 = Track;
				if (streamName2 == global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetSpringBoneSlowTrackName(characterOverrideTrack2.CharacterIndex, characterOverrideTrack2.IsInsertCharacter))
				{
					Director.SetGenericBinding(binding.sourceObject, characterModel);
				}
				string streamName3 = binding.streamName;
				CharacterOverrideTrack characterOverrideTrack3 = Track;
				if (streamName3 == global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetWaterEyeTrackName(characterOverrideTrack3.CharacterIndex, characterOverrideTrack3.IsInsertCharacter))
				{
					Director.SetGenericBinding(binding.sourceObject, characterModel);
				}
				string streamName4 = binding.streamName;
				CharacterOverrideTrack characterOverrideTrack4 = Track;
				if (streamName4 == global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetMeshOffTrackName(characterOverrideTrack4.CharacterIndex, characterOverrideTrack4.IsInsertCharacter))
				{
					Director.SetGenericBinding(binding.sourceObject, characterModel);
				}
				string streamName5 = binding.streamName;
				CharacterOverrideTrack characterOverrideTrack5 = Track;
				if (streamName5 == global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetHeelOffsetOffTrackName(characterOverrideTrack5.CharacterIndex, characterOverrideTrack5.IsInsertCharacter))
				{
					Director.SetGenericBinding(binding.sourceObject, characterModel);
				}
				string streamName6 = binding.streamName;
				CharacterOverrideTrack characterOverrideTrack6 = Track;
				if (streamName6 == global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetHeightOverrideTrackName(characterOverrideTrack6.CharacterIndex, characterOverrideTrack6.IsInsertCharacter))
				{
					Director.SetGenericBinding(binding.sourceObject, characterModel);
				}
				string streamName7 = binding.streamName;
				CharacterOverrideTrack characterOverrideTrack7 = Track;
				if (streamName7 == global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetDrawCameraSelectTrackName(characterOverrideTrack7.CharacterIndex, characterOverrideTrack7.IsInsertCharacter))
				{
					Director.SetGenericBinding(binding.sourceObject, characterModel);
				}
				string streamName8 = binding.streamName;
				CharacterOverrideTrack characterOverrideTrack8 = Track;
				if (streamName8 == global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetSpringBoneSlowTrackName(characterOverrideTrack8.CharacterIndex, characterOverrideTrack8.IsInsertCharacter))
				{
					Director.SetGenericBinding(binding.sourceObject, characterModel);
				}
				string streamName9 = binding.streamName;
				CharacterOverrideTrack characterOverrideTrack9 = Track;
				if (streamName9 == global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetCharacterPartsAmbientLight(characterOverrideTrack9.CharacterIndex, characterOverrideTrack9.IsInsertCharacter))
				{
					Director.SetGenericBinding(binding.sourceObject, characterModel);
				}
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::UnityEngine.Timeline.TimelineClip GetClip(double time)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip item in Clips)
			{
				if (!(item.start <= time) || !(item.end > time))
				{
					continue;
				}
				return item;
			}
			return null;
		}
	}
}
