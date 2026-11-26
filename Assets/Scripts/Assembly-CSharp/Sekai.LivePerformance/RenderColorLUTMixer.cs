using System;
using Sekai.Core.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class RenderColorLUTMixer : global::UnityEngine.Playables.PlayableBehaviour
	{
		private static readonly global::UnityEngine.Vector2 WHOLE_LUT_POINT = new global::UnityEngine.Vector2
		{
			x = 2f,
			y = 2f
		};

		private static readonly global::UnityEngine.Vector2 WHOLE_NON_LUT_POINT = new global::UnityEngine.Vector2
		{
			x = 3f,
			y = 3f
		};

		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public global::Sekai.Core.Rendering.RenderColorLUT RenderColorLUT { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (RenderColorLUT == null)
			{
				return;
			}
			double time = Director.time;
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			int num = 0;
			long num2 = 0L;
			int num3 = 0;
			bool flag = true;
			while (num < array.Length)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num2];
				UnityEngine.Object asset = timelineClip.asset;
				RenderColorLUTClip renderColorLUTClip = ((asset is null || !(asset is RenderColorLUTClip)) ? null : (asset as RenderColorLUTClip));
				if (!(renderColorLUTClip == null))
				{
					float inputWeight = playable.GetInputWeight(num);
					if (renderColorLUTClip is null)
					{
						throw new global::System.NullReferenceException();
					}
					double start = timelineClip.start;
					double duration = timelineClip.duration;
					if ((float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f)
					{
						RenderColorLUTBehaviour template = renderColorLUTClip.template;
						switch (num3)
						{
						case 0:
						{
							RenderColorLUT.Lut3DTexture = template.texture3D;
							global::Sekai.Core.Rendering.RenderColorLUT renderColorLUT2 = RenderColorLUT;
							renderColorLUT2.LutBlend = inputWeight * template.amount;
							if (template.isWholeLut)
							{
								renderColorLUT2.LutPoint = WHOLE_LUT_POINT;
								RenderColorLUT.NonLutPoint = WHOLE_NON_LUT_POINT;
							}
							else
							{
								renderColorLUT2.LutPoint = template.lutPoint;
								RenderColorLUT.NonLutPoint = template.nonLutPoint;
							}
							num3 = 1;
							flag = false;
							break;
						}
						default:
							num3++;
							flag = false;
							break;
						case 1:
						{
							global::Sekai.Core.Rendering.RenderColorLUT renderColorLUT = RenderColorLUT;
							float amount = template.amount;
							renderColorLUT.LutBlend += inputWeight * amount;
							num3 = 2;
							flag = false;
							break;
						}
						}
					}
				}
				array = Clips;
				num2 = (uint)(num + 1);
				num++;
			}
			if (flag)
			{
				RenderColorLUT.Lut3DTexture = null;
				RenderColorLUT.LutBlend = 0f;
			}
		}
	}
}
