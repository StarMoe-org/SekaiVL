using System;
using Sekai.Core.VirtualLive;
using Sekai.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterSpawnClip))]
	public class MCTimelineCharacterSpawnTrack : MCTimelineCharacterBaseTrack
	{
		[global::UnityEngine.HideInInspector]
		public global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData BuiledData;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.IStageManager StageManager;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.LockOnModule LockOnModule;

		[global::UnityEngine.HideInInspector]
		public global::System.Action<int> OnCharacterSpawn;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				CharacterSpawnClip characterSpawnClip = clip.asset as CharacterSpawnClip;
				characterSpawnClip.Character = Character;
				characterSpawnClip.BuiledData = BuiledData;
				characterSpawnClip.StageManager = StageManager;
				characterSpawnClip.Duration = (float)clip.duration;
				characterSpawnClip.LockOnModule = LockOnModule;
				characterSpawnClip.OnCharacterSpawn = OnCharacterSpawn;
				characterSpawnClip.Character3dId = CharacterId;
			}
			return base.CreateTrackMixer(graph, go, inputCount);
		}
	}
}
