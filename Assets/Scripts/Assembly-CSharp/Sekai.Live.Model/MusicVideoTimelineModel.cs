using UnityEngine.Playables;

namespace Sekai.Live.Model
{
	public class MusicVideoTimelineModel
	{
		public readonly global::UnityEngine.Playables.PlayableDirector[] PlayableDirectors;

		public global::UnityEngine.Playables.PlayableDirector CutInControlDirector { get; private set; }

		public MusicVideoTimelineModel(global::UnityEngine.Playables.PlayableDirector[] playableDirectors)
		{
			PlayableDirectors = playableDirectors;
		}

		public void RegisterCutInControlDirector(global::UnityEngine.Playables.PlayableDirector cutInControlDirector)
		{
			CutInControlDirector = cutInControlDirector;
		}
	}
}
