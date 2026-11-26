using System;
using UnityEngine.Events;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class CharacterReflectionOffAllMixerBehaviour : CharacterMixerBehaviour<CharacterReflectionOffAllClip>
	{
		public override void EnableProcess()
		{
			SekaiCharacterReflectionOffSettings.SetIsHidingAll(useAnyClip: true);
		}

		public override void DisableProcess()
		{
			SekaiCharacterReflectionOffSettings.SetIsHidingAll(useAnyClip: false);
		}

		public void Initialize(CharacterTrackAsset<CharacterReflectionOffAllClip>.State state)
		{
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
