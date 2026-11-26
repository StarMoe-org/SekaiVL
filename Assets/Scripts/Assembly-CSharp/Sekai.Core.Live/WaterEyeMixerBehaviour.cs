using System;
using Sekai.Scripts.Live.Character;
using UnityEngine.Events;

namespace Sekai.Core.Live
{
	public class WaterEyeMixerBehaviour : CharacterMixerBehaviour<WaterEyeClip>
	{
		private bool isSetCharacter;

		private WaterEyeTrack track;

		private ITimelineCharacterModel characterModel
		{
			get
			{
				if (track == null)
				{
					return null;
				}
				return track.GetBindingCharacter();
			}
		}

		private global::Sekai.Scripts.Live.Character.CharacterEyeMaterialController TryGetMaterialController()
		{
			if (characterModel != null)
			{
				return global::Sekai.Scripts.Live.Character.CharacterEyeMaterialController.GetController(characterModel);
			}
			return null;
		}

		public override void EnableProcess()
		{
			global::Sekai.Scripts.Live.Character.CharacterEyeMaterialController characterEyeMaterialController = TryGetMaterialController();
			if (!(characterEyeMaterialController == null))
			{
				WaterEyePreset preset = state.Clip.Preset;
				if (preset != null)
				{
					characterEyeMaterialController.Enable();
					characterEyeMaterialController.ApplyBaseEyePreset(preset.BaseEyeMaterial);
					characterEyeMaterialController.ApplyHighlightEyePreset(preset.HighlightEyeMaterial);
				}
				else
				{
					characterEyeMaterialController.Disable();
				}
			}
		}

		public override void DisableProcess()
		{
			global::Sekai.Scripts.Live.Character.CharacterEyeMaterialController characterEyeMaterialController = TryGetMaterialController();
			if (!(characterEyeMaterialController == null))
			{
				characterEyeMaterialController.Disable();
			}
		}

		public void Initialize(CharacterTrackAsset<WaterEyeClip>.State state, WaterEyeTrack track)
		{
			this.track = track;
			base.state = state;
			global::System.Delegate obj = global::System.Delegate.Combine(enableProcessAction, new global::UnityEngine.Events.UnityAction(EnableProcess));
			if (obj is not null)
			{
				if (!(obj is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
				enableProcessAction = obj as global::UnityEngine.Events.UnityAction;
				if (!(obj is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				enableProcessAction = null;
			}
			global::System.Delegate obj2 = global::System.Delegate.Combine(disableProcessAction, new global::UnityEngine.Events.UnityAction(DisableProcess));
			if (obj2 is not null)
			{
				if (!(obj2 is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
				disableProcessAction = obj2 as global::UnityEngine.Events.UnityAction;
				if (!(obj2 is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				disableProcessAction = null;
			}
		}
	}
}
