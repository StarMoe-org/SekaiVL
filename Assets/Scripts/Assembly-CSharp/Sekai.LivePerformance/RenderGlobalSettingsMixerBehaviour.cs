using System;
using Sekai.Core.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class RenderGlobalSettingsMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Timeline.TrackAsset Track { get; set; }

		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			global::Sekai.Core.Rendering.RenderGlobalSettings renderGlobalSettings = ((playerData != null) ? (playerData as global::Sekai.Core.Rendering.RenderGlobalSettings) : null);
			if (renderGlobalSettings == null)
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
			float num13 = 0f;
			float num14 = 0f;
			float num15 = 0f;
			float num16 = 0f;
			float num17 = 0f;
			float num18 = 0f;
			while (num < array.Length)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num2];
				UnityEngine.Object asset = timelineClip.asset;
				RenderGlobalSettingsClip renderGlobalSettingsClip = ((asset is null || !(asset is RenderGlobalSettingsClip)) ? null : (asset as RenderGlobalSettingsClip));
				if (!(renderGlobalSettingsClip == null))
				{
					float heightFogFar = renderGlobalSettingsClip.data.heightFogFar;
					float x = renderGlobalSettingsClip.data.directionalLightVector.x;
					float y = renderGlobalSettingsClip.data.directionalLightVector.y;
					float z = renderGlobalSettingsClip.data.directionalLightVector.z;
					float g = renderGlobalSettingsClip.data.heightFogColor.g;
					float b = renderGlobalSettingsClip.data.heightFogColor.b;
					float a = renderGlobalSettingsClip.data.heightFogColor.a;
					float heightFogNear = renderGlobalSettingsClip.data.heightFogNear;
					float a2 = renderGlobalSettingsClip.data.fogColor.a;
					float fogStart = renderGlobalSettingsClip.data.fogStart;
					float fogEnd = renderGlobalSettingsClip.data.fogEnd;
					float r = renderGlobalSettingsClip.data.heightFogColor.r;
					float globalIntensity = renderGlobalSettingsClip.data.globalIntensity;
					float r2 = renderGlobalSettingsClip.data.fogColor.r;
					float g2 = renderGlobalSettingsClip.data.fogColor.g;
					float b2 = renderGlobalSettingsClip.data.fogColor.b;
					float inputWeight = playable.GetInputWeight(num);
					double start = timelineClip.start;
					double duration = timelineClip.duration;
					if ((float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f)
					{
						num3 += globalIntensity * inputWeight;
						num4 += x * inputWeight;
						num5 += y * inputWeight;
						num6 += z * inputWeight;
						num7 += r2 * inputWeight;
						num8 += g2 * inputWeight;
						num9 += b2 * inputWeight;
						num10 += a2 * inputWeight;
						num11 += fogStart * inputWeight;
						num12 += fogEnd * inputWeight;
						num13 += r * inputWeight;
						num14 += g * inputWeight;
						num15 += b * inputWeight;
						num16 += a * inputWeight;
						num17 += heightFogNear * inputWeight;
						num18 += heightFogFar * inputWeight;
					}
				}
				array = Clips;
				num++;
				num2++;
			}
			global::UnityEngine.Timeline.TrackAsset trackAsset = Track;
			RenderGlobalSettingsTrack renderGlobalSettingsTrack = ((trackAsset is null) ? null : (trackAsset as RenderGlobalSettingsTrack));
			if (renderGlobalSettingsTrack != null)
			{
				if (!renderGlobalSettingsTrack.IsIgnoreIntensity)
				{
					renderGlobalSettings.GlobalIntensity = num3;
				}
				else if (renderGlobalSettings is null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			else
			{
				renderGlobalSettings.GlobalIntensity = num3;
			}
			renderGlobalSettings.DirectionalLightVector = new global::UnityEngine.Vector3
			{
				x = num4,
				y = num5,
				z = num6
			};
			renderGlobalSettings.FogColor = new global::UnityEngine.Color
			{
				r = num7,
				g = num8,
				b = num9,
				a = num10
			};
			renderGlobalSettings.FogStart = num11;
			renderGlobalSettings.FogEnd = num12;
			renderGlobalSettings.heightFogColor.r = num13;
			renderGlobalSettings.heightFogColor.g = num14;
			renderGlobalSettings.heightFogColor.b = num15;
			renderGlobalSettings.heightFogColor.a = num16;
			renderGlobalSettings.HeightFogNear = num17;
			renderGlobalSettings.HeightFogFar = num18;
		}
	}
}
