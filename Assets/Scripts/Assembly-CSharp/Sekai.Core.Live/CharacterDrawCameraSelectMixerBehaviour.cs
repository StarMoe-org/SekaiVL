using System;
using UnityEngine.Events;

namespace Sekai.Core.Live
{
	public class CharacterDrawCameraSelectMixerBehaviour : CharacterMixerBehaviour<CharacterDrawCameraSelectClip>
	{
		private global::Sekai.Core.CharacterModel _targetCharacterModel;

		public override void EnableProcess()
		{
			if (!(_targetCharacterModel == null))
			{
				CharacterDrawCameraSelectClip clip = state.Clip;
				_targetCharacterModel.UpdateInSubCameraAssetHiddenLayer(clip.DisplayCameraLayerKind);
			}
		}

		public override void DisableProcess()
		{
			if (!(_targetCharacterModel == null))
			{
				_targetCharacterModel.UpdateInSubCameraAssetHiddenLayer(DisplayCameraLayerKinds.Both);
			}
		}

		public void Initialize(CharacterTrackAsset<CharacterDrawCameraSelectClip>.State state, global::Sekai.Core.CharacterModel characterModel)
		{
			base.state = state;
			_targetCharacterModel = characterModel;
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
