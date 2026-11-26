using UnityEngine.Events;
using UnityEngine.Playables;

namespace Sekai.Core.Live
{
	public class CharacterMixerBehaviour<TClip> : global::UnityEngine.Playables.PlayableBehaviour, ICharacterMixerBehaviour
	{
		protected CharacterTrackAsset<TClip>.State state;

		protected global::UnityEngine.Events.UnityAction enableProcessAction = () =>
		{
		};

		protected global::UnityEngine.Events.UnityAction disableProcessAction = () =>
		{
		};

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			((!state.IsProcessClip) ? disableProcessAction : enableProcessAction)();
			state.BeforeProcessTrack();
			base.ProcessFrame(playable, info, playerData);
		}

		public virtual void EnableProcess()
		{
		}

		public virtual void DisableProcess()
		{
		}
	}
}
