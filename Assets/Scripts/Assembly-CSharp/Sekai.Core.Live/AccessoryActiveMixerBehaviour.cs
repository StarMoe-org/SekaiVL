using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class AccessoryActiveMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.MeshRenderer[] meshRenderers;

		private const string headObject = "Position/PositionOffset/Hip/Waist/Spine/Chest/Neck/Head";

		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public void Setup(global::UnityEngine.GameObject go)
		{
			if (go == null)
			{
				meshRenderers = null;
				return;
			}
			global::UnityEngine.Transform transform = go.transform.Find("Position/PositionOffset/Hip/Waist/Spine/Chest/Neck/Head");
			if (transform != null)
			{
				meshRenderers = transform.gameObject.GetComponentsInChildren<global::UnityEngine.MeshRenderer>();
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			RefreshMeshRenderer();
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			RefreshMeshRenderer();
		}

		private void RefreshMeshRenderer()
		{
			if (meshRenderers == null || Director == null)
			{
				return;
			}
			double time = Director.time;
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			int num = array.Length;
			bool enabled;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num2];
					if (timelineClip.parentTrack.muted)
					{
						enabled = false;
						break;
					}
					double duration = timelineClip.duration;
					if (!(duration <= 0.0))
					{
						double start = timelineClip.start;
						if ((float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f)
						{
							enabled = true;
							break;
						}
					}
					if (num3 + 1 < num)
					{
						num2 = (uint)(num3 + 1);
						num3++;
						continue;
					}
					enabled = false;
					break;
				}
			}
			else
			{
				enabled = false;
			}
			global::UnityEngine.MeshRenderer[] array2 = meshRenderers;
			if (array2.Length < 1)
			{
				return;
			}
			long num4 = 0L;
			while (true)
			{
				global::UnityEngine.MeshRenderer meshRenderer = array2[(nint)num4];
				if (!(meshRenderer == null))
				{
					meshRenderer.enabled = enabled;
				}
				if (num4 + 1L >= array2.Length)
				{
					break;
				}
				num4++;
			}
		}
	}
}
