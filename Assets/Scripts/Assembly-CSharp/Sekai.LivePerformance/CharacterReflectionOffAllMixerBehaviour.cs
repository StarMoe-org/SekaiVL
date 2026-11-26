using System;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class CharacterReflectionOffAllMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Timeline.TimelineClip[] targetClips;

		private CharacterReflectionOffAllClip[] targetCharacterReflectionOffAllClips;

		public void Setup(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			targetClips = clips;
			targetCharacterReflectionOffAllClips = null;
			if (targetClips.IsNullOrEmpty())
			{
				return;
			}
			int num = targetClips.Length;
			targetCharacterReflectionOffAllClips = new CharacterReflectionOffAllClip[num];
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = targetClips[(nint)num2];
				CharacterReflectionOffAllClip[] array = targetCharacterReflectionOffAllClips;
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				UnityEngine.Object asset = timelineClip.asset;
				CharacterReflectionOffAllClip characterReflectionOffAllClip;
				if (asset is not null)
				{
					if (asset is CharacterReflectionOffAllClip)
					{
						object obj = asset as CharacterReflectionOffAllClip;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					if (asset is CharacterReflectionOffAllClip)
					{
						characterReflectionOffAllClip = asset as CharacterReflectionOffAllClip;
						goto IL_0211;
					}
				}
				characterReflectionOffAllClip = null;
				IL_0211:
				array[(nint)num2] = characterReflectionOffAllClip;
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
			CharacterReflectionOffAllClip[] array = targetCharacterReflectionOffAllClips;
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
			bool isHidingAll = false;
			while (true)
			{
				if (!(array[(nint)num2] == null) && playable.GetInputWeight(num3) > 0f)
				{
					isHidingAll = true;
				}
				if ((uint)num + -1L == num2)
				{
					break;
				}
				array = targetCharacterReflectionOffAllClips;
				num2++;
				num3++;
			}
			SekaiCharacterReflectionOffSettings.SetIsHidingAll(isHidingAll);
		}
	}
}
