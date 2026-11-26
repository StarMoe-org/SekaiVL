using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class GlobalSpotLightMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::Sekai.SekaiGlobalSpotLight globalSpotLight;

		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		public global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> Clips { get; private set; }

		public void Initialize(global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> clips, global::Sekai.SekaiGlobalSpotLight globalSpotLight)
		{
			Clips = clips;
			this.globalSpotLight = globalSpotLight;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (globalSpotLight == null)
			{
				return;
			}
			global::UnityEngine.Timeline.TimelineClip clip = GetClip(playable.GetTime());
			if (clip != null)
			{
				UnityEngine.Object asset = clip.asset;
				if (asset is not null && asset is GlobalSpotLightClip)
				{
					GlobalSpotLightBehaviour.EventData eventData = (asset as GlobalSpotLightClip).template.eventData;
					globalSpotLight.OuterColor = eventData.outerColor;
					globalSpotLight.transform.position = eventData.position;
					global::Sekai.SekaiGlobalSpotLight sekaiGlobalSpotLight = globalSpotLight;
					float radiusNear = eventData.radiusNear;
					float radiusFar = eventData.radiusFar;
					sekaiGlobalSpotLight.RadiusNear = radiusNear;
					sekaiGlobalSpotLight.RadiusFar = radiusFar;
					_currentClip = clip;
				}
			}
			else if (_currentClip != null)
			{
				globalSpotLight.Reset();
				_currentClip = null;
			}
		}

		private global::UnityEngine.Timeline.TimelineClip GetClip(double time)
		{
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TimelineClip> enumerator = Clips.GetEnumerator();
			global::UnityEngine.Timeline.TimelineClip timelineClip;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					timelineClip = enumerator.Current;
					if (timelineClip.start <= time && timelineClip.end > time)
					{
						goto IL_00b2;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_00e8;
			}
			ex2 = null;
			IL_00e8:
			if (enumerator != null)
			{
				timelineClip = null;
				goto IL_010a;
			}
			timelineClip = null;
			goto IL_0119;
			IL_00b2:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_010a;
			}
			ex2 = null;
			IL_0119:
			if (ex2 == null)
			{
				return timelineClip;
			}
			throw ex2;
			IL_010a:
			enumerator.Dispose();
			goto IL_0119;
		}
	}
}
