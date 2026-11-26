using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.6f, 0f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::UnityEngine.Transform))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(CharacterConstraintClip))]
	public class CharacterConstraintTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.SerializeField]
		private int _characterId = -1;

		public int CharacterId => _characterId;
		public global::UnityEngine.Transform CharacterTransform => null;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			var scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.CharacterConstraintMixerBehaviour>.Create(graph, inputCount);
			var enumerable = GetClips();
			if (enumerable != null)
			{
				var behaviour = scriptPlayable.GetBehaviour();
				behaviour.SetCharacterConstraintTrack(this);
				behaviour.SetClips(enumerable.ToArray());
			}
			return scriptPlayable;
		}

		public bool UpdateCharacterBinding() => false;
	}
}
