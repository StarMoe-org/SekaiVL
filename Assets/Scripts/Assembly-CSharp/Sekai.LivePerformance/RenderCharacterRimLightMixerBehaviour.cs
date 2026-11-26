using Sekai.Core.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class RenderCharacterRimLightMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			global::Sekai.Core.Rendering.RenderCharacterRimLight renderCharacterRimLight = ((playerData != null) ? (playerData as global::Sekai.Core.Rendering.RenderCharacterRimLight) : null);
			if (renderCharacterRimLight == null)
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
			while (num < array.Length)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num2];
				global::UnityEngine.Object asset = timelineClip.asset;
				RenderCharacterRimLightClip renderCharacterRimLightClip = ((asset is null || !(asset is RenderCharacterRimLightClip)) ? null : (asset as RenderCharacterRimLightClip));
				if (!(renderCharacterRimLightClip == null))
				{
					float brightness = renderCharacterRimLightClip.data.brightness;
					float x = renderCharacterRimLightClip.data.vector.x;
					float y = renderCharacterRimLightClip.data.vector.y;
					float z = renderCharacterRimLightClip.data.vector.z;
					float g = renderCharacterRimLightClip.data.color.g;
					float b = renderCharacterRimLightClip.data.color.b;
					float a = renderCharacterRimLightClip.data.color.a;
					float intensity = renderCharacterRimLightClip.data.intensity;
					float r = renderCharacterRimLightClip.data.color.r;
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
						num8 += brightness * inputWeight;
						num9 += x * inputWeight;
						num10 += y * inputWeight;
						num11 += z * inputWeight;
					}
				}
				array = Clips;
				num2 = (uint)(num + 1);
				num++;
			}
			global::UnityEngine.Color color = renderCharacterRimLight.Color;
			color.r = num3;
			renderCharacterRimLight.Color = color;
			renderCharacterRimLight.color.g = num4;
			renderCharacterRimLight.color.b = num5;
			renderCharacterRimLight.color.a = num6;
			renderCharacterRimLight.Intensity = num7;
			renderCharacterRimLight.Brightness = num8;
			renderCharacterRimLight.Vector = new global::UnityEngine.Vector3
			{
				x = num9,
				y = num10,
				z = num11
			};
		}
	}
}
