using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Core.CharacterModel))]
	public class CharacterTrackAsset<TClip> : global::UnityEngine.Timeline.TrackAsset
	{
		public class State
		{
			public bool IsProcessClip { get; private set; }

			public TClip Clip { get; private set; }

			public void BeforeProcessTrack()
			{
				Clip = default;
				IsProcessClip = false;
			}

			public void OnProcessClip(TClip clip)
			{
				Clip = clip;
				IsProcessClip = true;
			}
		}

		protected State state = new State();

		protected global::Sekai.Core.CharacterModel GetCharacterModel(global::UnityEngine.GameObject gameObject)
		{
			global::UnityEngine.Object genericBinding = gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>().GetGenericBinding(this);
			if (genericBinding is null)
			{
				return null;
			}
			if (!(genericBinding is global::Sekai.Core.CharacterModel))
			{
				return null;
			}
			return genericBinding as global::Sekai.Core.CharacterModel;
		}
	}
}
