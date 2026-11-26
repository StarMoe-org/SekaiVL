using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.2f, 0.8f, 0.3f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(WindVolumeOneSelf))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(WindVolumeOneSelfClip))]
	public class WindVolumeOneSelfTrack : CinemachineTrack
	{
		private global::UnityEngine.Timeline.TimelineClip[] _clips;

		public global::UnityEngine.Playables.PlayableDirector PlayableDirector { get; private set; }

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.Playable playable = base.CreateTrackMixer(graph, go, inputCount);
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.WindVolumeOneSelfMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.WindVolumeOneSelfMixerBehaviour>.Create(graph, inputCount);
			PlayableDirector = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			if (!(PlayableDirector == null))
			{
				global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
				if (enumerable != null)
				{
					_clips = enumerable.ToArray();
					WindVolumeOneSelfMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
					behaviour.SetWindVolumeOneSelfTrack(this);
					behaviour.SetClips(_clips);
					global::UnityEngine.Timeline.TimelineClip[] array = _clips;
					if (array.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							global::UnityEngine.Timeline.TimelineClip timelineClip = array[(nint)num];
							global::UnityEngine.Object asset = timelineClip.asset;
							WindVolumeOneSelfClip windVolumeOneSelfClip = ((asset is null || !(asset is WindVolumeOneSelfClip)) ? null : (asset as WindVolumeOneSelfClip));
							if (!(windVolumeOneSelfClip == null))
							{
								windVolumeOneSelfClip.SetTimelineClip(timelineClip);
								windVolumeOneSelfClip.WindVolumeOneSelfTrack = this;
							}
							if (num2 + 1 >= array.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
				}
			}
			return scriptPlayable;
		}
	}
}
