using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::UnityEngine.GameObject))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(AccessoryActiveClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 0f)]
	public class AccessoryActiveTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.AccessoryActiveMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.AccessoryActiveMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Timeline.TimelineClip[] array = GetClips().ToArray();
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Object genericBinding = component.GetGenericBinding(this);
			global::UnityEngine.GameObject go2 = ((genericBinding is null) ? null : (genericBinding as global::UnityEngine.GameObject));
			scriptPlayable.GetBehaviour().Clips = array;
			scriptPlayable.GetBehaviour().Director = component;
			scriptPlayable.GetBehaviour().Setup(go2);
			return scriptPlayable;
		}
	}
}
