using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class ScreenChangeEffectClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		private const string NO_EFFECT_PREFAB_TEXT = "no effect prefab";

		[global::UnityEngine.SerializeField]
		[CustomLabel("画面張り付きエフェクト")]
		private global::UnityEngine.GameObject _particlePrefab;

		[global::UnityEngine.SerializeField]
		[CustomLabel("位置オフセット")]
		private global::UnityEngine.Vector3 _positionOffset;

		[global::UnityEngine.SerializeField]
		[CustomLabel("回転オフセット")]
		private global::UnityEngine.Vector3 _rotationOffset;

		[CustomLabel("durationをclipに合わせる")]
		[global::UnityEngine.SerializeField]
		private bool _isMatchedDuration;

		[CustomLabel("設定されたSeed値を使用する")]
		[global::UnityEngine.SerializeField]
		private bool _isEnabledPresetSeed;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public global::UnityEngine.GameObject ParticlePrefab => _particlePrefab;

		public global::UnityEngine.Vector3 PositionOffset => _positionOffset;

		public global::UnityEngine.Vector3 RotationOffset => _rotationOffset;

		public bool IsMatchedDuration => _isMatchedDuration;

		public bool IsEnabledPresetSeed => _isEnabledPresetSeed;

		[global::UnityEngine.SerializeField]
		public ScreenChangeEffectInstanceData EffectInstanceData { get; set; }

		public global::UnityEngine.Timeline.TimelineClip TimelineClip { get; set; }

		public ScreenChangeEffectTrack ScreenChangeEffectTrack { get; set; }

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.ScreenChangeEffectMixerBehaviour>.Create(graph);
		}

		public void SetClipDisplayName(global::UnityEngine.GameObject effectPrefab)
		{
			bool flag = effectPrefab == null;
			TimelineClip.displayName = ((!flag) ? effectPrefab.name : "no effect prefab");
		}
	}
}
