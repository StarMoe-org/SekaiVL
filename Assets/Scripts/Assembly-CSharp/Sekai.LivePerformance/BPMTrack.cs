using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0f, 0f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(BPMClip))]
	public class BPMTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		private global::UnityEngine.Timeline.TimelineClip[] _timelineClips;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Debug.Log("BPMTrack: CreateTrackMixer");
			global::UnityEngine.Playables.Playable playable = base.CreateTrackMixer(graph, go, inputCount);
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.BPMMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.BPMMixerBehaviour>.Create(graph, inputCount);
			_playableDirector = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			if (_playableDirector == null)
			{
				global::UnityEngine.Debug.LogError("BPMTrack: _playableDirector == null");
			}
			else
			{
				Reload();
			}
			return scriptPlayable;
		}

		private void Reload()
		{
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
			if (enumerable != null)
			{
				foreach (global::UnityEngine.Timeline.TimelineClip item in enumerable)
				{
					RenameClipDisplayName(item);
				}
				_timelineClips = enumerable.ToArray();
			}
			else
			{
				global::UnityEngine.Debug.LogError("BPMTrack: clips == null");
			}
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			clip.displayName = "BPM: " + (clip.asset as BPMClip).BPM;
		}

		public void GetBeatTimings(global::System.Collections.Generic.List<float> beatTimings, double beatPerMeasure = 1.0)
		{
			if (beatTimings == null)
			{
				return;
			}
			global::UnityEngine.Timeline.TimelineClip[] timelineClips = _timelineClips;
			if (timelineClips == null)
			{
				return;
			}
			beatTimings.Clear();
			if (timelineClips.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = timelineClips[(nint)num];
				UnityEngine.Object asset = timelineClip.asset;
				BPMClip bPMClip = ((asset is null || !(asset is BPMClip)) ? null : (asset as BPMClip));
				if (!(bPMClip == null))
				{
					double num3 = timelineClip.start;
					double num4 = timelineClip.end;
					if (bPMClip is null)
					{
						throw new global::System.NullReferenceException();
					}
					if (num3 < num4)
					{
						int beatPerMeasure2 = bPMClip.BeatPerMeasure;
						float bPM = bPMClip.BPM;
						while (true)
						{
							double roundedTime = GetRoundedTime(num3);
							if (!beatTimings.Contains((float)roundedTime))
							{
								beatTimings.Add((float)roundedTime);
							}
							if (!((double)beatPerMeasure2 * beatPerMeasure * 60.0 / (double)bPM + num3 < num4))
							{
								break;
							}
							num3 = (double)beatPerMeasure2 * beatPerMeasure * 60.0 / (double)bPM + num3;
						}
					}
				}
				if (num2 + 1 >= timelineClips.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private double GetRoundedTime(double time)
		{
			double num3;
			if (!(time * 60.0 >= 0.0))
			{
				if (((time * 60.0 != global::System.Math.Truncate(time * 60.0)) ? (time * 60.0 - global::System.Math.Truncate(time * 60.0)) : ((time * 60.0 == 0.0) ? (time * 60.0) : ((!(time * 60.0 < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num = -1.0;
					double num2 = global::System.Math.Truncate(time * 60.0);
					num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(time * 60.0) + num) : global::System.Math.Truncate(time * 60.0));
				}
				else
				{
					num3 = global::System.Math.Ceiling(time * 60.0 + -0.5);
				}
			}
			else if (((time * 60.0 != global::System.Math.Truncate(time * 60.0)) ? (time * 60.0 - global::System.Math.Truncate(time * 60.0)) : ((time * 60.0 == 0.0) ? (time * 60.0) : ((!(time * 60.0 < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num = 1.0;
				double num4 = global::System.Math.Truncate(time * 60.0);
				num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(time * 60.0) + num) : global::System.Math.Truncate(time * 60.0));
			}
			else
			{
				num3 = global::System.Math.Floor(time * 60.0 + 0.5);
			}
			double result;
			if (num3 == double.PositiveInfinity)
			{
				result = -35791394.13333333;
			}
			else
			{
				double num5 = num3;
				result = (double)((num5 == num5) ? ((!(num5 < 2147483648.0)) ? int.MaxValue : ((num5 > -2147483648.0) ? ((int)num5) : int.MinValue)) : 0) / 60.0;
			}
			return result;
		}
	}
}
