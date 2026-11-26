using System;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	public class CheerMixer : global::UnityEngine.Playables.PlayableBehaviour
	{
		private bool isPlaying;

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
				if (num >= array.Length)
				{
					return;
				}
				global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num2];
				UnityEngine.Object asset = timelineClip.asset;
				CheerClip cheerClip = ((asset is null || !(asset is CheerClip)) ? null : (asset as CheerClip));
				if (!(cheerClip == null))
				{
					double start = timelineClip.start;
					double duration = timelineClip.duration;
					bool flag = global::System.Enum.TryParse<global::Sekai.AisacKey>(cheerClip.AisacKey, out var result);
					if (num != 0)
					{
						global::UnityEngine.Timeline.TimelineClip[] array2 = Clips;
						if ((uint)(num + -1) >= (uint)array2.Length)
						{
							break;
						}
						global::UnityEngine.Timeline.TimelineClip timelineClip2 = array2[(nint)(num2 + -1L)];
						UnityEngine.Object asset2 = timelineClip2.asset;
						CheerClip cheerClip2 = ((asset2 is null || !(asset2 is CheerClip)) ? null : (asset2 as CheerClip));
						if ((float)((time - start) / duration) <= 1f && (float)((time - start) / duration) >= 0f)
						{
							double start2 = timelineClip2.start;
							double duration2 = timelineClip2.duration;
							if ((float)((time - start2) / duration2) >= 0f && (float)((time - start2) / duration2) <= 1f)
							{
								double end = timelineClip2.end;
								if (isPlaying && ((int?)nowPlayingIdx).HasValue && num + -1 == ((int?)nowPlayingIdx).GetValueOrDefault())
								{
									if (cheerClip.AvatarManager != null)
									{
										double start3 = timelineClip.start;
										if (cheerClip2.AisacKey != cheerClip.AisacKey)
										{
											bool flag2 = global::System.Enum.TryParse<global::Sekai.AisacKey>(cheerClip.AisacKey, out var result2);
											cheerClip.AvatarManager.UpdateVirtualLiveAisac(result2, 0f, (float)(end - start3));
										}
										cheerClip.AvatarManager.UpdateVirtualLiveAisac(volume: cheerClip.Volume, aisacKey: result, duration: (float)(end - start3));
									}
									isPlaying = true;
									int? num3 = null;
									nowPlayingIdx = num;
								}
							}
						}
					}
					if ((float)((time - start) / duration) >= 0f && timelineClip.end - time > (double)cheerClip.fadeOutTime && !isPlaying)
					{
						global::Sekai.Core.VirtualLive.AvatarManager avatarManager = cheerClip.AvatarManager;
						if (avatarManager != null)
						{
							avatarManager.UpdateVirtualLiveAisac(volume: cheerClip.Volume, duration: cheerClip.fadeInTime, aisacKey: result);
						}
						isPlaying = true;
						int? num4 = null;
						nowPlayingIdx = num;
					}
					else
					{
						double end2 = timelineClip.end;
						float fadeOutTime = cheerClip.fadeOutTime;
						if (end2 - time <= (double)fadeOutTime && isPlaying && ((int?)nowPlayingIdx).HasValue && num == ((int?)nowPlayingIdx).GetValueOrDefault())
						{
							cheerClip.AvatarManager?.UpdateVirtualLiveAisac(result, 0f, fadeOutTime);
							isPlaying = false;
							nowPlayingIdx = null;
						}
					}
				}
				array = Clips;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}
	}
}
