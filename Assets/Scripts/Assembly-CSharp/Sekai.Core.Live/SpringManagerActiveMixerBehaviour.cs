using UTJ;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class SpringManagerActiveMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UTJ.SpringManager[] springManagers;

		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public void Setup(global::UnityEngine.GameObject go)
		{
			if (go == null)
			{
				springManagers = null;
			}
			else
			{
				springManagers = go.transform.GetComponentsInChildren<global::UTJ.SpringManager>();
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			RefreshSpringManager();
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			RefreshSpringManager();
		}

		private void RefreshSpringManager()
		{
			if (springManagers == null)
			{
				return;
			}
			double time = Director.time;
			global::UnityEngine.Timeline.TimelineClip[] array = Clips;
			int num = array.Length;
			bool enabled;
			int num4;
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
						num4 = 0;
						break;
					}
					double duration = timelineClip.duration;
					if (!(duration <= 0.0))
					{
						double start = timelineClip.start;
						if ((float)((time - start) / duration) >= 0f && (float)((time - start) / duration) <= 1f)
						{
							enabled = true;
							num4 = 1;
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
					num4 = 0;
					break;
				}
			}
			else
			{
				enabled = false;
				num4 = 0;
			}
			global::UTJ.SpringManager[] array2 = springManagers;
			if (array2.Length < 1)
			{
				return;
			}
			long num5 = 0L;
			while (true)
			{
				global::UTJ.SpringManager springManager = array2[(nint)num5];
				if (!(springManager == null))
				{
					bool enabled2 = springManager.enabled;
					springManager.enabled = enabled;
					if ((num4 & ((enabled2 ? 1 : 0) ^ 1)) == 1 && springManager.simulationFrameRate >= 1)
					{
						int num6 = 0;
						while (true)
						{
							springManager.UpdateDynamics();
							if (num6 + 1 >= springManager.simulationFrameRate)
							{
								break;
							}
							num6++;
						}
					}
				}
				if (num5 + 1L >= array2.Length)
				{
					break;
				}
				num5++;
			}
		}
	}
}
