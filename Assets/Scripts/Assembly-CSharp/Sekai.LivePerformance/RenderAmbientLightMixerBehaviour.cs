using Sekai.Core.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class RenderAmbientLightMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			global::Sekai.Core.Rendering.RenderStageAmbientLight renderStageAmbientLight = ((playerData != null) ? (playerData as global::Sekai.Core.Rendering.RenderStageAmbientLight) : null);
			if (renderStageAmbientLight == null)
			{
				return;
			}
			double time = Director.time;
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			global::UnityEngine.Color ambientColor = default;
			float num5 = 0f;
			long num6 = 0L;
			for (int num7 = 0; num7 < array.Length; num7++)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num6];
				global::UnityEngine.Object asset = timelineClip.asset;
				RenderAmbientLightClip renderAmbientLightClip = ((asset is null || !(asset is RenderAmbientLightClip)) ? null : (asset as RenderAmbientLightClip));
				if (!(renderAmbientLightClip == null))
				{
					RenderAmbientLightBehaviour behaviour = renderAmbientLightClip.behaviour;
					float inputWeight = playable.GetInputWeight(num7);
					double start = timelineClip.start;
					double duration = timelineClip.duration;
					if ((float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f)
					{
						global::UnityEngine.Color lightColor = behaviour.lightColor;
						float num8 = num5 + inputWeight * behaviour.intensity;
						global::UnityEngine.Color color = new global::UnityEngine.Color
						{
							r = num4 + lightColor.r * inputWeight,
							g = num3 + lightColor.g * inputWeight,
							b = num2 + lightColor.b * inputWeight,
							a = num + lightColor.a * inputWeight
						};
						float num9 = num4 + lightColor.r * inputWeight;
						float num10 = num3 + lightColor.g * inputWeight;
						float num11 = num2 + lightColor.b * inputWeight;
						num += lightColor.a * inputWeight;
						num2 = num11;
						num3 = num10;
						num4 = num9;
						ambientColor = color;
						num5 = num8;
					}
				}
				array = Clips;
				num6 = (uint)(num7 + 1);
			}
			renderStageAmbientLight.Intensity = num5;
			renderStageAmbientLight.AmbientColor = ambientColor;
		}
	}
}
