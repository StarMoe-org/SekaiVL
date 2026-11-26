using System;
using Sekai.Core;
using Sekai.Extensions;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class CharacterShadowMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::Sekai.Core.CharacterShadowController targetShadowController;

		private global::UnityEngine.Playables.PlayableDirector targetDirector;

		private global::UnityEngine.Timeline.TimelineClip[] targetClips;

		private CharacterShadowClip[] targetShadowClips;

		private bool enableCharacterShadow;

		private bool isAdjustShadowAlpha;

		public void Setup(global::Sekai.Core.CharacterShadowController shadowController, global::UnityEngine.Playables.PlayableDirector director, bool isAdjustShadowAlpha, global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			targetShadowController = shadowController;
			targetDirector = director;
			targetClips = clips;
			targetShadowClips = null;
			if (targetClips.IsNullOrEmpty())
			{
				return;
			}
			int num = targetClips.Length;
			targetShadowClips = new CharacterShadowClip[num];
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::UnityEngine.Timeline.TimelineClip timelineClip = targetClips[(nint)num2];
					CharacterShadowClip[] array = targetShadowClips;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					UnityEngine.Object asset = timelineClip.asset;
					CharacterShadowClip characterShadowClip;
					if (asset is not null)
					{
						if (asset is CharacterShadowClip)
						{
							object obj = asset as CharacterShadowClip;
							if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
							{
								throw new global::System.ArrayTypeMismatchException();
							}
						}
						if (asset is CharacterShadowClip)
						{
							characterShadowClip = asset as CharacterShadowClip;
							goto IL_0223;
						}
					}
					characterShadowClip = null;
					IL_0223:
					array[(nint)num2] = characterShadowClip;
					if (num == num3 + 1)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				this.isAdjustShadowAlpha = isAdjustShadowAlpha;
			}
			else
			{
				this.isAdjustShadowAlpha = isAdjustShadowAlpha;
			}
		}

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStart(playable);
			if (playable.GetInputCount() < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				((global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.CharacterShadowBehaviour>)playable.GetInput(num)).GetBehaviour().Setup(targetShadowController);
				if (num + 1 >= playable.GetInputCount())
				{
					break;
				}
				num++;
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			if (targetShadowController == null)
			{
				return;
			}
			CharacterShadowClip[] array = targetShadowClips;
			if (array == null)
			{
				return;
			}
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			int currentClipIndex = playable.GetCurrentClipIndex();
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			global::UnityEngine.Color color = default;
			bool isAdjustShadow = false;
			float num6 = 0f;
			float num7 = 0f;
			int num8 = 0;
			bool flag = false;
			long num9 = 0L;
			int num10;
			bool enable;
			while (true)
			{
				global::UnityEngine.Timeline.TimelineClip[] array2 = targetClips;
				if ((uint)num9 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (!flag)
				{
					global::UnityEngine.Timeline.TimelineClip timelineClip = array2[(nint)num9];
					global::UnityEngine.Playables.PlayableDirector playableDirector = targetDirector;
					if (!(timelineClip.start <= playableDirector.time) || !(timelineClip.end >= targetDirector.time))
					{
						num10 = 0;
						enable = false;
						flag = false;
						goto IL_022c;
					}
				}
				num10 = 1;
				enable = true;
				flag = true;
				IL_022c:
				CharacterShadowClip characterShadowClip = targetShadowClips[(nint)num9];
				if (!(characterShadowClip == null))
				{
					float inputWeight = playable.GetInputWeight(num8);
					CharacterShadowBehaviour.Data data = characterShadowClip.Behaviour.data;
					float width = data.width;
					float height = data.height;
					global::UnityEngine.Color color2 = data.color;
					if ((uint)currentClipIndex != num9)
					{
						float num11 = num7 + width * inputWeight;
						float num12 = num6 + height * inputWeight;
						global::UnityEngine.Color color3 = new global::UnityEngine.Color
						{
							r = num5 + color2.r * inputWeight,
							g = num4 + color2.g * inputWeight,
							b = num3 + color2.b * inputWeight,
							a = num2 + color2.a * inputWeight
						};
						float num13 = num5 + color2.r * inputWeight;
						float num14 = num4 + color2.g * inputWeight;
						float num15 = num3 + color2.b * inputWeight;
						num2 += color2.a * inputWeight;
						num3 = num15;
						num4 = num14;
						num5 = num13;
						color = color3;
						num6 = num12;
						num7 = num11;
					}
					else
					{
						bool isAdjustShadow2 = data.isAdjustShadow;
						float num16 = num7 + width * inputWeight;
						float num17 = num6 + height * inputWeight;
						bool flag2 = isAdjustShadow2;
						global::UnityEngine.Color color4 = new global::UnityEngine.Color
						{
							r = num5 + color2.r * inputWeight,
							g = num4 + color2.g * inputWeight,
							b = num3 + color2.b * inputWeight,
							a = num2 + color2.a * inputWeight
						};
						float num18 = num5 + color2.r * inputWeight;
						float num19 = num4 + color2.g * inputWeight;
						float num20 = num3 + color2.b * inputWeight;
						num2 += color2.a * inputWeight;
						num3 = num20;
						num4 = num19;
						num5 = num18;
						color = color4;
						isAdjustShadow = flag2;
						num6 = num17;
						num7 = num16;
					}
				}
				if ((uint)num == num9 + 1L)
				{
					break;
				}
				num9++;
				num8++;
			}
			targetShadowController.SetDirectionalShadowData(num7, num6, isAdjustShadow, color, isAdjustShadowAlpha);
			if ((enableCharacterShadow ? 1 : 0) != num10)
			{
				targetShadowController.RequestEnableDirectionalShadow(enable);
				enableCharacterShadow = enable;
			}
		}
	}
}
