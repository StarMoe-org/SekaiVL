using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CPE.Live
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(ExpressionClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 0f, 0f)]
	public class ExpressionTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.SerializeField]
		private ExpressionLipSyncExcludeShape _lipSyncExcludeShape;

		[global::UnityEngine.SerializeField]
		private bool _isResetBlendShape = true;

		[global::UnityEngine.SerializeField]
		private bool useCharacterDataId;

		[global::UnityEngine.SerializeField]
		private int characterDataId;

		public bool UseCharacterDataId => useCharacterDataId;
		public int CharacterDataId => characterDataId;
		public ExpressionLipSyncExcludeShape LipSyncExcludeShape => _lipSyncExcludeShape;
		public bool IsResetBlendShape => _isResetBlendShape;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::CPE.Live.ExpressionMixerBehaviour>.Create(graph, inputCount);
		}
	}
}
