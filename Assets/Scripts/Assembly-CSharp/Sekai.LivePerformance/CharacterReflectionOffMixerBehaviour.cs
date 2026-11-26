using System;
using Sekai.Core;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class CharacterReflectionOffMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::Sekai.Core.CharacterModel targetCharacterModel;

		private global::UnityEngine.Timeline.TimelineClip[] targetClips;

		private CharacterReflectionOffClip[] targetCharacterReflectionOffClips;

		public void Setup(global::Sekai.Core.CharacterModel characterModel, global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			targetCharacterModel = characterModel;
			targetClips = clips;
			targetCharacterReflectionOffClips = null;
			if (targetClips.IsNullOrEmpty())
			{
				return;
			}
			int num = targetClips.Length;
			targetCharacterReflectionOffClips = new CharacterReflectionOffClip[num];
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = targetClips[(nint)num2];
				CharacterReflectionOffClip[] array = targetCharacterReflectionOffClips;
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				UnityEngine.Object asset = timelineClip.asset;
				CharacterReflectionOffClip characterReflectionOffClip;
				if (asset is not null)
				{
					if (asset is CharacterReflectionOffClip)
					{
						object obj = asset as CharacterReflectionOffClip;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					if (asset is CharacterReflectionOffClip)
					{
						characterReflectionOffClip = asset as CharacterReflectionOffClip;
						goto IL_021b;
					}
				}
				characterReflectionOffClip = null;
				IL_021b:
				array[(nint)num2] = characterReflectionOffClip;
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
			if (targetCharacterModel == null)
			{
				return;
			}
			CharacterReflectionOffClip[] array = targetCharacterReflectionOffClips;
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
			bool reflectionOff = false;
			while (true)
			{
				if (!(array[(nint)num2] == null) && playable.GetInputWeight(num3) > 0f)
				{
					reflectionOff = true;
				}
				if ((uint)num + -1L == num2)
				{
					break;
				}
				array = targetCharacterReflectionOffClips;
				num2++;
				num3++;
			}
			targetCharacterModel.SetReflectionOff(reflectionOff);
		}
	}
}
