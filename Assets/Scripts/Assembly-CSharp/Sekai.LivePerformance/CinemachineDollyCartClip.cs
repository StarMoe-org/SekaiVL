using Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class CinemachineDollyCartClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public enum ValueMode
		{
			Value_0_To_1,
			Value_1_To_0,
			Value_Always_0,
			Value_Always_1
		}

		private global::Cinemachine.CinemachineSmoothPath _smoothPath;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("DollyCartが移動するCinemachineSmoothPath")]
		private global::UnityEngine.ExposedReference<global::Cinemachine.CinemachineSmoothPath> _exposeSmoothPath;

		[global::UnityEngine.SerializeField]
		private string _smoothPathName;

		[global::UnityEngine.TooltipAttribute("クリップ内の値の変化方法")]
		[global::UnityEngine.SerializeField]
		private ValueMode _valueMode;

		[global::UnityEngine.TooltipAttribute("始点と終点付近の変化量をゆっくりにする")]
		[global::UnityEngine.SerializeField]
		private bool isEaseInOut = true;

		private float _begin;

		private float _end = 1f;

		private global::UnityEngine.Playables.PlayableGraph _playableGraph;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public global::Cinemachine.CinemachineSmoothPath SmoothPath => _smoothPath;

		public string SmoothPathName => _smoothPathName;

		public bool IsEaseInOut => isEaseInOut;

		public float Begin => _begin;

		public float End => _end;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			_playableGraph = graph;
			UpdateValueMode();
			return global::UnityEngine.Playables.Playable.Create(graph);
		}

		public void SetSmoothPath(global::Cinemachine.CinemachineSmoothPath smoothPath)
		{
			_smoothPath = smoothPath;
		}

		public global::Cinemachine.CinemachineSmoothPath GetSmoothPathFromExposedReference()
		{
			if (_playableGraph.IsValid())
			{
				global::UnityEngine.IExposedPropertyTable resolver = _playableGraph.GetResolver();
				return _exposeSmoothPath.Resolve(resolver);
			}
			return null;
		}

		private void OnValidate()
		{
			UpdateValueMode();
			global::Cinemachine.CinemachineSmoothPath smoothPathFromExposedReference = GetSmoothPathFromExposedReference();
			if (!(smoothPathFromExposedReference == null))
			{
				_smoothPathName = smoothPathFromExposedReference.name;
			}
		}

		private void UpdateValueMode()
		{
			ValueMode valueMode = _valueMode;
			if ((uint)valueMode <= 3u)
			{
				_begin = valueMode switch
				{
					ValueMode.Value_0_To_1 => 0f, 
					ValueMode.Value_1_To_0 => 1f, 
					ValueMode.Value_Always_0 => 0f, 
					_ => 1f, 
				};
				_end = valueMode switch
				{
					ValueMode.Value_0_To_1 => 1f, 
					ValueMode.Value_1_To_0 => 0f, 
					ValueMode.Value_Always_0 => 0f, 
					_ => 1f, 
				};
			}
		}
	}
}
