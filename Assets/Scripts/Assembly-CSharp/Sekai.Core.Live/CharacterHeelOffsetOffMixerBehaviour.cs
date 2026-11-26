using System;
using UnityEngine.Events;

namespace Sekai.Core.Live
{
	public class CharacterHeelOffsetOffMixerBehaviour : CharacterMixerBehaviour<CharacterHeelOffsetOffClip>
	{
		private global::Sekai.Core.CharacterModel targetCharacterModel;

		private float heelOffset;

		private const int HEEL_OFFSET_OFF_VALUE = 0;

		public override void EnableProcess()
		{
			if (!(targetCharacterModel == null))
			{
				targetCharacterModel.SetPositionOffsetNoteY(0f);
			}
		}

		public override void DisableProcess()
		{
			if (!(targetCharacterModel == null))
			{
				targetCharacterModel.SetPositionOffsetNoteY(heelOffset);
			}
		}

		public void Initialize(CharacterTrackAsset<CharacterHeelOffsetOffClip>.State state, global::Sekai.Core.CharacterModel characterModel)
		{
			base.state = state;
			targetCharacterModel = characterModel;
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
			heelOffset = characterModel.HeelOffset;
		}
	}
}
