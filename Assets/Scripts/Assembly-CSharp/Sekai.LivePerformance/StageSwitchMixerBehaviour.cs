using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class StageSwitchMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Timeline.TimelineClip[] _clips { get; set; }

		private global::UnityEngine.Playables.PlayableDirector _director { get; set; }

		public void Setup(global::UnityEngine.Timeline.TimelineClip[] clips, global::UnityEngine.Playables.PlayableDirector director)
		{
			_clips = clips;
			_director = director;
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableDestroy(playable);
			SetActiveDecoration(active: false);
			_clips = null;
			_director = null;
		}

		public override void OnGraphStop(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStop(playable);
			RefreshDecoration();
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			RefreshDecoration();
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			RefreshDecoration();
		}

		private void RefreshDecoration()
		{
			if (_clips == null || _director == null)
			{
				return;
			}
			StageSwitchProcess((global::UnityEngine.Timeline.TimelineClip clip, StageSwitchClip stageSwitchClip) =>
			{
				bool flag = IsActiveClip(clip, _director.time);
				if (flag)
				{
					stageSwitchClip.SetActiveDecoration(active: true);
				}
				return flag;
			});
		}

		private bool IsActiveClip(global::UnityEngine.Timeline.TimelineClip clip, double time)
		{
			if (clip.parentTrack.muted)
			{
				return false;
			}
			double start = clip.start;
			double duration = clip.duration;
			return (float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f;
		}

		private void SetActiveDecoration(bool active)
		{
			StageSwitchProcess((global::UnityEngine.Timeline.TimelineClip clip, StageSwitchClip stageSwitchClip) =>
			{
				stageSwitchClip.SetActiveDecoration(active);
				return false;
			});
		}

		private void StageSwitchProcess(global::System.Func<global::UnityEngine.Timeline.TimelineClip, global::Sekai.LivePerformance.StageSwitchClip, bool> onProcess)
		{
			if (onProcess == null)
			{
				return;
			}
			global::UnityEngine.Timeline.TimelineClip[] array = _clips;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num2];
				UnityEngine.Object asset = timelineClip.asset;
				if (asset is not null && asset is StageSwitchClip)
				{
					if (onProcess(timelineClip, asset as StageSwitchClip))
					{
						break;
					}
					array = _clips;
				}
				num++;
				num2++;
			}
		}
	}
}
