using System;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterUnSpawnClip))]
	public class MCTimelineCharacterUnSpawnTrack : MCTimelineCharacterBaseTrack
	{
		[global::UnityEngine.HideInInspector]
		public global::System.Action<int> OnUnspawn;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.IStageManager StageManager;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				CharacterUnSpawnClip characterUnSpawnClip = clip.asset as CharacterUnSpawnClip;
				characterUnSpawnClip.Character3dId = CharacterId;
				characterUnSpawnClip.OnUnspawn = OnUnspawn;
				characterUnSpawnClip.Duration = (float)clip.duration;
				characterUnSpawnClip.Character = Character;
				characterUnSpawnClip.StageManager = StageManager;
			}
			return base.CreateTrackMixer(graph, go, inputCount);
		}
	}
}
