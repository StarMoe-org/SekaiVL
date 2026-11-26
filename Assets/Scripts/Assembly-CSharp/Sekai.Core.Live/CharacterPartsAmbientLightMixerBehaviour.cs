using System;
using System.Linq;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class CharacterPartsAmbientLightMixerBehaviour : CharacterMixerBehaviour<CharacterPartsAmbientLightClip>
	{
		private global::Sekai.Core.CharacterModel targetCharacterModel;

		protected global::UnityEngine.Playables.PlayableDirector director { get; private set; }

		public override void EnableProcess()
		{
			if (!(targetCharacterModel == null) && !(director == null))
			{
				CharacterPartsAmbientLightClip clip = state.Clip;
				global::Sekai.Core.CharacterModel characterModel = targetCharacterModel;
				CharacterPartsAmbientLightClip.BlendMode mode = clip.Mode;
				bool[] flags = clip.flags;
				CharacterPartsAmbientLightClip clip2 = state.Clip;
				global::UnityEngine.Playables.PlayableDirector playableDirector = director;
				characterModel.UpdateAmbientColor(mode, flags, clip2.Color.CalcBlend(playableDirector.time));
			}
		}

		public override void DisableProcess()
		{
			if (!(targetCharacterModel == null))
			{
				bool[] flags = new bool[9];
				targetCharacterModel.UpdateAmbientColor(CharacterPartsAmbientLightClip.BlendMode.Multiply, flags, new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				});
			}
		}

		public void Initialize(global::UnityEngine.Playables.PlayableDirector director, global::UnityEngine.Timeline.TimelineClip[] clips, CharacterTrackAsset<CharacterPartsAmbientLightClip>.State state, global::Sekai.Core.CharacterModel characterModel)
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
			this.director = director;
			targetCharacterModel = characterModel;
			global::Sekai.Timeline.Common.BlendBase<global::UnityEngine.Color>.Setup((from c in clips.Select((global::UnityEngine.Timeline.TimelineClip c) => c.asset).OfType<CharacterPartsAmbientLightClip>().ToArray()
				select c.Color).ToArray(), clips);
		}
	}
}
