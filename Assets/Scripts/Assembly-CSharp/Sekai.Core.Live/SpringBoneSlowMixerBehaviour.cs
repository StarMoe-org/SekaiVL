using System;
using UTJ;
using UnityEngine.Events;

namespace Sekai.Core.Live
{
	public class SpringBoneSlowMixerBehaviour : CharacterMixerBehaviour<SpringBoneSlowClip>
	{
		private global::UTJ.SpringManager springManager;

		public override void EnableProcess()
		{
			if (!(springManager == null))
			{
				SpringBoneSlowClip clip = state.Clip;
				springManager.SetSlowMotionScale(clip.slowMotionScale);
			}
		}

		public override void DisableProcess()
		{
			if (!(springManager == null))
			{
				springManager.SetSlowMotionScale(1f);
			}
		}

		public void Initialize(CharacterTrackAsset<SpringBoneSlowClip>.State state, global::UTJ.SpringManager springManager)
		{
			base.state = state;
			this.springManager = springManager;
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
