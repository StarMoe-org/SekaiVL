using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.8f, 0.2f, 0.2f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(SekaiManaBlackoutClip))]
	public class SekaiManaBlackoutTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.SekaiManaBlackoutMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.SekaiManaBlackoutMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			if (component != null)
			{
				SekaiManaBlackoutMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
				global::UnityEngine.Playables.PlayableAsset playableAsset = component.playableAsset;
				global::UnityEngine.Timeline.TimelineAsset timelineAsset = ((playableAsset is null) ? null : (playableAsset as global::UnityEngine.Timeline.TimelineAsset));
				behaviour.Setup(component, (!(timelineAsset != null)) ? new SekaiManaTrack[0] : timelineAsset.GetOutputTracks().OfType<SekaiManaTrack>().ToArray());
			}
			return scriptPlayable;
		}
	}
}
