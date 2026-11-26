using System;
using Sekai.Core;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class MusicItemOpacityMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::Sekai.Core.MusicItemModel targetMusicItemModel;

		private global::UnityEngine.Playables.PlayableDirector targetDirector;

		private global::UnityEngine.Timeline.TimelineClip[] targetClips;

		private MusicItemOpacityClip[] targetMusicItemOpacityClips;

		public void Setup(global::Sekai.Core.MusicItemModel musicItemModel, global::UnityEngine.Playables.PlayableDirector director, global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			targetMusicItemModel = musicItemModel;
			targetDirector = director;
			targetClips = clips;
			targetMusicItemOpacityClips = null;
			if (targetClips.IsNullOrEmpty())
			{
				return;
			}
			int num = targetClips.Length;
			targetMusicItemOpacityClips = new MusicItemOpacityClip[num];
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = targetClips[(nint)num2];
				MusicItemOpacityClip[] array = targetMusicItemOpacityClips;
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				UnityEngine.Object asset = timelineClip.asset;
				MusicItemOpacityClip musicItemOpacityClip;
				if (asset is not null)
				{
					if (asset is MusicItemOpacityClip)
					{
						object obj = asset as MusicItemOpacityClip;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					if (asset is MusicItemOpacityClip)
					{
						musicItemOpacityClip = asset as MusicItemOpacityClip;
						goto IL_0225;
					}
				}
				musicItemOpacityClip = null;
				IL_0225:
				array[(nint)num2] = musicItemOpacityClip;
				if (num == num3 + 1)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			if (targetMusicItemModel == null)
			{
				return;
			}
			MusicItemOpacityClip[] array = targetMusicItemOpacityClips;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			bool flag = false;
			float num4 = 0f;
			while (true)
			{
				MusicItemOpacityClip musicItemOpacityClip = array[(nint)num2];
				if (!(musicItemOpacityClip == null))
				{
					float inputWeight = playable.GetInputWeight(num3);
					float opacity = musicItemOpacityClip.Behaviour.data.opacity;
					if (!(inputWeight > 0f))
					{
						num4 += inputWeight * opacity;
					}
					else
					{
						flag = true;
						num4 += inputWeight * opacity;
					}
				}
				if ((uint)num + -1L == num2)
				{
					break;
				}
				array = targetMusicItemOpacityClips;
				num2++;
				num3++;
			}
			targetMusicItemModel.SetOpacity((!flag) ? 1f : num4);
		}
	}
}
