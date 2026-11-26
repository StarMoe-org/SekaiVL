using Sekai.Core.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class RenderCharacterAmbientLightMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			global::Sekai.Core.Rendering.RenderCharacterAmbientLight renderCharacterAmbientLight = ((playerData != null) ? (playerData as global::Sekai.Core.Rendering.RenderCharacterAmbientLight) : null);
			if (renderCharacterAmbientLight == null)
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
			for (int num8 = 0; num8 < array.Length; num8++)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num7];
				global::UnityEngine.Object asset = timelineClip.asset;
				RenderCharacterAmbientLightClip renderCharacterAmbientLightClip = ((asset is null || !(asset is RenderCharacterAmbientLightClip)) ? null : (asset as RenderCharacterAmbientLightClip));
				if (!(renderCharacterAmbientLightClip == null))
				{
					RenderCharacterAmbientLightBehaviour behaviour = renderCharacterAmbientLightClip.behaviour;
					float inputWeight = playable.GetInputWeight(num8);
					double start = timelineClip.start;
					double duration = timelineClip.duration;
					if ((float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f)
					{
						global::UnityEngine.Color lightColor = behaviour.lightColor;
						float intensity = behaviour.intensity;
						float brightness = behaviour.brightness;
						float num9 = num6 + intensity * inputWeight;
						float num10 = num5 + brightness * inputWeight;
						global::UnityEngine.Color color2 = new global::UnityEngine.Color
						{
							r = num4 + lightColor.r * inputWeight,
							g = num3 + lightColor.g * inputWeight,
							b = num2 + lightColor.b * inputWeight,
							a = num + lightColor.a * inputWeight
						};
						float num11 = num4 + lightColor.r * inputWeight;
						float num12 = num3 + lightColor.g * inputWeight;
						float num13 = num2 + lightColor.b * inputWeight;
						num += lightColor.a * inputWeight;
						num2 = num13;
						num3 = num12;
						num4 = num11;
						color = color2;
						num5 = num10;
						num6 = num9;
					}
				}
				array = Clips;
				num7 = (uint)(num8 + 1);
			}
			renderCharacterAmbientLight.Intensity = num6;
			renderCharacterAmbientLight.Brightness = num5;
			renderCharacterAmbientLight.Color = color;
		}
	}
}
