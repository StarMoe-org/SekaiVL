using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(ImageSequenceTextureBuffer))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(ImageSequenceClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.15f, 0.5f, 1f)]
	public class ImageSequenceTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.Playable playable = base.CreateTrackMixer(graph, go, inputCount);
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.ImageSequenceMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.ImageSequenceMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			if (component != null)
			{
				global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
				if (enumerable == null)
				{
					return scriptPlayable;
				}
				global::UnityEngine.Object genericBinding = component.GetGenericBinding(this);
				ImageSequenceTextureBuffer imageSequenceTextureBuffer = ((genericBinding is null) ? null : (genericBinding as ImageSequenceTextureBuffer));
				ImageSequenceMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
				behaviour.Clips = GetClips().ToArray();
				behaviour.Director = component;
				behaviour.Setup(imageSequenceTextureBuffer);
				foreach (global::UnityEngine.Timeline.TimelineClip item in enumerable)
				{
					(item.asset as ImageSequenceClip).Setup();
				}
			}
			return scriptPlayable;
		}
	}
}
