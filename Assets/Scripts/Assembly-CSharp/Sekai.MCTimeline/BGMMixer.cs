using System;
using CP;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	public class BGMMixer : global::UnityEngine.Playables.PlayableBehaviour
	{
		private int? nowPlayingIdx;

		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (Director.state != global::UnityEngine.Playables.PlayState.Playing)
			{
				return;
			}
			double time = Director.time;
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = array.Length;
				if (num >= num3)
				{
					return;
				}
				global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num2];
				UnityEngine.Object asset = timelineClip.asset;
				BGMClip bGMClip = ((asset is null || !(asset is BGMClip)) ? null : (asset as BGMClip));
				double start = timelineClip.start;
				double duration = timelineClip.duration;
				if (num != 0)
				{
					if ((uint)(num + -1) >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Timeline.TimelineClip timelineClip2 = array[(nint)(num2 + -1L)];
					if (timelineClip2 == null)
					{
						break;
					}
					if ((float)((time - start) / duration) <= 1f && (float)((time - start) / duration) >= 0f)
					{
						double start2 = timelineClip2.start;
						double duration2 = timelineClip2.duration;
						if ((float)((time - start2) / duration2) >= 0f && (float)((time - start2) / duration2) <= 1f)
						{
							double end = timelineClip2.end;
							double start3 = timelineClip.start;
							if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsPlayingBGM && ((int?)nowPlayingIdx).HasValue && num + -1 == ((int?)nowPlayingIdx).GetValueOrDefault())
							{
								global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM((float)(end - start3));
								uint num4 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM(bGMClip.BGMKey, (float)(end - start3));
								int? num5 = null;
								nowPlayingIdx = num;
							}
						}
					}
				}
				if ((float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f && !global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsPlayingBGM)
				{
					uint num6 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM(fadeTime: bGMClip.FadeInTime, cueName: bGMClip.BGMKey, startTime: BgmStartSec(bGMClip.BGMKey, time - start));
					int? num7 = null;
					nowPlayingIdx = num;
				}
				else if (timelineClip.end - time <= (double)bGMClip.FadeOutTime && global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsPlayingBGM && ((int?)nowPlayingIdx).HasValue && num == ((int?)nowPlayingIdx).GetValueOrDefault())
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(bGMClip.FadeOutTime);
					nowPlayingIdx = null;
				}
				array = Clips;
				num++;
				num2++;
			}
			throw new global::System.NullReferenceException();
		}

		/// <summary>
		/// The game always starts MC BGM from its head, which only fits a viewer arriving at the clip start.
		/// After a jump into the clip the music should be where the clip is. A cue that ran out and is
		/// started again wraps around, which matches the original restart from the head.
		/// </summary>
		private static float BgmStartSec(string cueName, double sinceClipStartSec)
		{
			global::Sekai.SoundManager soundManager = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			if (sinceClipStartSec <= 0.0 || !soundManager.ExistsCueName(cueName))
			{
				return 0f;
			}
			long lengthMs = soundManager.GetCueLength(cueName);
			if (lengthMs <= 0L)
			{
				// Unknown or endless (looping) cue: keep the original behaviour.
				return 0f;
			}
			return (float)((sinceClipStartSec * 1000.0 % lengthMs) / 1000.0);
		}
	}
}
