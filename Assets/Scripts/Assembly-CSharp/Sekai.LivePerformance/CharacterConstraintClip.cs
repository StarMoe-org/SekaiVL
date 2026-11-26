using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class CharacterConstraintClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		private global::UnityEngine.Transform _constraintTargetTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ExposedReference<global::UnityEngine.Transform> _exposeConstraintTargetTransform;

		[global::UnityEngine.SerializeField]
		private string _constraintTargetTransformName;

		private global::UnityEngine.Playables.PlayableGraph _playableGraph;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Blending;

		public global::UnityEngine.Transform ConstraintTargetTransform => _constraintTargetTransform;

		public string ConstraintTargetTransformName => _constraintTargetTransformName;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			_playableGraph = graph;
			return global::UnityEngine.Playables.Playable.Create(graph);
		}

		public void SetConstraintTargetTransform(global::UnityEngine.Transform constraintTargetTransform)
		{
			_constraintTargetTransform = constraintTargetTransform;
		}

		public global::UnityEngine.Transform GetConstraintTargetTransformFromExposedReference()
		{
			if (_playableGraph.IsValid())
			{
				global::UnityEngine.IExposedPropertyTable resolver = _playableGraph.GetResolver();
				return _exposeConstraintTargetTransform.Resolve(resolver);
			}
			return null;
		}

		private void OnValidate()
		{
			global::UnityEngine.Transform constraintTargetTransformFromExposedReference = GetConstraintTargetTransformFromExposedReference();
			if (!(constraintTargetTransformFromExposedReference == null))
			{
				_constraintTargetTransformName = constraintTargetTransformFromExposedReference.name;
			}
		}
	}
}
