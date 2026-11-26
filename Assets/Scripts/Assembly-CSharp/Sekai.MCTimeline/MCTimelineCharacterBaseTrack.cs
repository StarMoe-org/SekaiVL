using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	public class MCTimelineCharacterBaseTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.SerializeField]
		public int CharacterId;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.PerformerModel Character;
	}
}
