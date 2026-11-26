using Sekai.Core.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class RenderStagePointLightMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			global::Sekai.Core.Rendering.RenderStagePointLight renderStagePointLight = ((playerData != null) ? (playerData as global::Sekai.Core.Rendering.RenderStagePointLight) : null);
			if (renderStagePointLight == null)
			{
				return;
			}
			double time = Director.time;
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			int num = 0;
			long num2 = 0L;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			float num8 = 0f;
			float num9 = 0f;
			float num10 = 0f;
			float num11 = 0f;
			float num12 = 0f;
			while (num < array.Length)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num2];
				global::UnityEngine.Object asset = timelineClip.asset;
				RenderStagePointLightClip renderStagePointLightClip = ((asset is null || !(asset is RenderStagePointLightClip)) ? null : (asset as RenderStagePointLightClip));
				if (!(renderStagePointLightClip == null))
				{
					float far = renderStagePointLightClip.data.far;
					float x = renderStagePointLightClip.data.position.x;
					float y = renderStagePointLightClip.data.position.y;
					float z = renderStagePointLightClip.data.position.z;
					float b = renderStagePointLightClip.data.color.b;
					float a = renderStagePointLightClip.data.color.a;
					float intensity = renderStagePointLightClip.data.intensity;
					float near = renderStagePointLightClip.data.near;
					float r = renderStagePointLightClip.data.color.r;
					float g = renderStagePointLightClip.data.color.g;
					float inputWeight = playable.GetInputWeight(num);
					double start = timelineClip.start;
					double duration = timelineClip.duration;
					if ((float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f)
					{
						num3 += r * inputWeight;
						num4 += g * inputWeight;
						num5 += b * inputWeight;
						num6 += a * inputWeight;
						num7 += intensity * inputWeight;
						num8 += near * inputWeight;
						num9 += far * inputWeight;
						num10 += x * inputWeight;
						num11 += y * inputWeight;
						num12 += z * inputWeight;
					}
				}
				array = Clips;
				num++;
				num2++;
			}
			renderStagePointLight.lightColor.r = num3;
			renderStagePointLight.lightColor.g = num4;
			renderStagePointLight.lightColor.b = num5;
			renderStagePointLight.lightColor.a = num6;
			renderStagePointLight.Intensity = num7;
			renderStagePointLight.Near = num8;
			renderStagePointLight.Far = num9;
			renderStagePointLight.Position = new global::UnityEngine.Vector3
			{
				x = num10,
				y = num11,
				z = num12
			};
		}
	}
}
