using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class WindVolumeOneSelfClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		[global::System.SerializableAttribute]
		public class WindVolumeOneSelfClipParams
		{
			[global::UnityEngine.SerializeField]
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			public float weight = 1f;

			public float strength = 100f;

			public float amplitude = 0.4f;

			public float period = 2.8f;

			public float spinPeriod = 0.4f;

			public float peakDistance = 0.4f;

			[global::UnityEngine.SerializeField]
			public float additionalWindAngle = 75f;

			[global::UnityEngine.SerializeField]
			public float additionalWindStrength = 40.6f;

			[global::UnityEngine.SerializeField]
			public int simulationFrameRate = 60;

			[field: global::UnityEngine.SerializeField]
			public int CharacterId { get; set; }
		}

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Blending;

		[field: global::UnityEngine.SerializeField]
		public global::System.Collections.Generic.List<global::Sekai.LivePerformance.WindVolumeOneSelfClip.WindVolumeOneSelfClipParams> WindVolumeParamsList { get; set; } = new global::System.Collections.Generic.List<global::Sekai.LivePerformance.WindVolumeOneSelfClip.WindVolumeOneSelfClipParams>();

		public global::UnityEngine.Transform CharacterTransform { get; set; }

		public global::UnityEngine.Timeline.TimelineClip TimelineClip { get; private set; }

		public WindVolumeOneSelfTrack WindVolumeOneSelfTrack { get; set; }

		public void SetTimelineClip(global::UnityEngine.Timeline.TimelineClip timelineClip)
		{
			TimelineClip = timelineClip;
		}

		public global::System.Collections.Generic.List<global::Sekai.LivePerformance.WindVolumeOneSelfClip.WindVolumeOneSelfClipParams> GetCloneWindVolumeParamsList()
		{
			global::System.Collections.Generic.List<global::Sekai.LivePerformance.WindVolumeOneSelfClip.WindVolumeOneSelfClipParams> list = new global::System.Collections.Generic.List<global::Sekai.LivePerformance.WindVolumeOneSelfClip.WindVolumeOneSelfClipParams>();
			foreach (WindVolumeOneSelfClipParams item in WindVolumeParamsList)
			{
				WindVolumeOneSelfClipParams windVolumeOneSelfClipParams = new WindVolumeOneSelfClipParams();
				windVolumeOneSelfClipParams.CharacterId = item.CharacterId;
				float weight = item.weight;
				float strength = item.strength;
				float amplitude = item.amplitude;
				float period = item.period;
				windVolumeOneSelfClipParams.weight = weight;
				windVolumeOneSelfClipParams.strength = strength;
				windVolumeOneSelfClipParams.amplitude = amplitude;
				windVolumeOneSelfClipParams.period = period;
				float spinPeriod = item.spinPeriod;
				float peakDistance = item.peakDistance;
				float additionalWindAngle = item.additionalWindAngle;
				float additionalWindStrength = item.additionalWindStrength;
				windVolumeOneSelfClipParams.spinPeriod = spinPeriod;
				windVolumeOneSelfClipParams.peakDistance = peakDistance;
				windVolumeOneSelfClipParams.additionalWindAngle = additionalWindAngle;
				windVolumeOneSelfClipParams.additionalWindStrength = additionalWindStrength;
				windVolumeOneSelfClipParams.simulationFrameRate = item.simulationFrameRate;
				list.Add(windVolumeOneSelfClipParams);
			}
			return list;
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.Playable.Create(graph);
		}
	}
}
