using System;
using UnityEngine.Playables;

namespace Sekai.Core.Live
{
	public class CharacterBehaviour<TClip> : global::UnityEngine.Playables.PlayableBehaviour
	{
		private CharacterTrackAsset<TClip>.State state;

		private TClip clip;

		public void Initialize(TClip clip, CharacterTrackAsset<TClip>.State state)
		{
			this.clip = clip;
			this.state = state;
		}

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			if (this == null)
			{
				throw new global::System.NullReferenceException();
			}
			base.PrepareFrame(playable, info);
			state.OnProcessClip(clip);
		}
	}
}
