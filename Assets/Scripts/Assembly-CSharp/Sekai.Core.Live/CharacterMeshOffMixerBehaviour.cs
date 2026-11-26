using System;
using UnityEngine.Events;

namespace Sekai.Core.Live
{
	public class CharacterMeshOffMixerBehaviour : CharacterMixerBehaviour<CharacterMeshOffClip>
	{
		private global::Sekai.Core.CharacterModel targetCharacterModel;

		public override void EnableProcess()
		{
			if (!(targetCharacterModel == null))
			{
				CharacterMeshOffClip clip = state.Clip;
				targetCharacterModel.UpdateMeshViewTimeline(clip.State);
			}
		}

		public override void DisableProcess()
		{
			if (!(targetCharacterModel == null))
			{
				targetCharacterModel.UpdateMeshViewTimeline(CharacterMeshOffClip.MeshOffState.None);
			}
		}

		public void Initialize(CharacterTrackAsset<CharacterMeshOffClip>.State state, global::Sekai.Core.CharacterModel characterModel)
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
		}
	}
}
