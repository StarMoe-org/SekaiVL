using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class CharacterOverrideClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		public int characterIndex;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		public int characterUnitId;

		public global::UnityEngine.Vector3 characterPosition = global::UnityEngine.Vector3.zero;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		public bool hideCharacter;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		[global::NaughtyAttributes.ShowNativePropertyAttribute]
		public CharacterOverrideTrack Track { get; private set; }

		public void SetTrack(global::UnityEngine.Timeline.TrackAsset track)
		{
			Track = ((track is null) ? null : (track as CharacterOverrideTrack));
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.CharacterOverrideBehaviour>.Create(graph);
		}
	}
}
