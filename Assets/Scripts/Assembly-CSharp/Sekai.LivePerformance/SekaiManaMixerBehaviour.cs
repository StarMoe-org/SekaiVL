using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class SekaiManaMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public static bool EnableMoviePreloadInTimeline = false;
		internal global::UnityEngine.Playables.PlayableDirector m_PlayableDirector;
		internal SekaiManaTrack m_track;
		internal global::UnityEngine.Timeline.TimelineClip[] m_clips;
		internal global::UnityEngine.Texture gridTexture;
		internal global::UnityEngine.Vector2 gridTiling = global::UnityEngine.Vector2.one;

		public void RequestSeekReset() { }
		public void SetUpManaMaterial(global::UnityEngine.Timeline.TimelineClip clip) { }
	}
}
