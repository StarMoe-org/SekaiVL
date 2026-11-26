using Sekai.Core;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class FlareLightMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public global::Sekai.Core.SekaiFlareLight FlareLight { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (FlareLight == null)
			{
				return;
			}
			double time = Director.time;
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			global::UnityEngine.Color color = default;
			long num7 = 0L;
			for (int num8 = 0; num8 < array.Length; num8++)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num7];
				global::UnityEngine.Object asset = timelineClip.asset;
				FlareLightClip flareLightClip = ((asset is null || !(asset is FlareLightClip)) ? null : (asset as FlareLightClip));
				if (!(flareLightClip == null))
				{
					global::UnityEngine.Color color2 = flareLightClip.data.color;
					float intensity = flareLightClip.data.intensity;
					float size = flareLightClip.data.size;
					float inputWeight = playable.GetInputWeight(num8);
					double start = timelineClip.start;
					double duration = timelineClip.duration;
					if ((float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f)
					{
						global::UnityEngine.Color color3 = new global::UnityEngine.Color
						{
							r = num4 + color2.r * inputWeight,
							g = num3 + color2.g * inputWeight,
							b = num2 + color2.b * inputWeight,
							a = num + color2.a * inputWeight
						};
						float num9 = num6 + intensity * inputWeight;
						float num10 = num5 + size * inputWeight;
						float num11 = num4 + color2.r * inputWeight;
						float num12 = num3 + color2.g * inputWeight;
						float num13 = num2 + color2.b * inputWeight;
						num += color2.a * inputWeight;
						num2 = num13;
						num3 = num12;
						num4 = num11;
						num5 = num10;
						num6 = num9;
						color = color3;
					}
				}
				array = Clips;
				num7 = (uint)(num8 + 1);
			}
			FlareLight.Color = color;
			global::Sekai.Core.SekaiFlareLight sekaiFlareLight = FlareLight;
			sekaiFlareLight.Intensity = num6;
			sekaiFlareLight.Size = num5;
		}
	}
}
