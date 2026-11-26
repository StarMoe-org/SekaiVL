using Sekai.Core.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class RenderFlareLightMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public global::UnityEngine.AnimationCurve IntensityFactorCurve { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			global::Sekai.Core.Rendering.RenderFlareLight renderFlareLight = ((playerData != null) ? (playerData as global::Sekai.Core.Rendering.RenderFlareLight) : null);
			if (renderFlareLight == null)
			{
				return;
			}
			double time = Director.time;
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			global::UnityEngine.Color color = default;
			float num5 = 0f;
			float num6 = 0f;
			long num7 = 0L;
			int num8 = 0;
			while (num8 < array.Length)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num7];
				global::UnityEngine.Object asset = timelineClip.asset;
				RenderFlareLightClip renderFlareLightClip = ((asset is null || !(asset is RenderFlareLightClip)) ? null : (asset as RenderFlareLightClip));
				if (!(renderFlareLightClip == null))
				{
					global::UnityEngine.Color color2 = renderFlareLightClip.data.color;
					float intensity = renderFlareLightClip.data.intensity;
					float size = renderFlareLightClip.data.size;
					float inputWeight = playable.GetInputWeight(num8);
					double start = timelineClip.start;
					double duration = timelineClip.duration;
					if ((float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f)
					{
						float num9 = num6 + intensity * inputWeight;
						float num10 = num5 + size * inputWeight;
						global::UnityEngine.Color color3 = new global::UnityEngine.Color
						{
							r = num4 + color2.r * inputWeight,
							g = num3 + color2.g * inputWeight,
							b = num2 + color2.b * inputWeight,
							a = num + color2.a * inputWeight
						};
						float num11 = num4 + color2.r * inputWeight;
						float num12 = num3 + color2.g * inputWeight;
						float num13 = num2 + color2.b * inputWeight;
						num += color2.a * inputWeight;
						num2 = num13;
						num3 = num12;
						num4 = num11;
						color = color3;
						num5 = num10;
						num6 = num9;
					}
				}
				array = Clips;
				num8++;
				num7++;
			}
			renderFlareLight.Intensity = num6;
			renderFlareLight.Size = num5;
			renderFlareLight.Color = color;
			renderFlareLight.IntensityFactorCurve = IntensityFactorCurve;
		}
	}
}
