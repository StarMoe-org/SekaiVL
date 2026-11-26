using System.Linq;
using Sekai.Core.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(RenderCharacterAmbientLightClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Core.Rendering.RenderCharacterAmbientLight))]
	public class RenderCharacterAmbientLightTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				RenameClipDisplayName(clip);
			}
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.RenderCharacterAmbientLightMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.RenderCharacterAmbientLightMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Clips = GetClips().ToArray();
			scriptPlayable.GetBehaviour().Director = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return scriptPlayable;
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			RenderCharacterAmbientLightBehaviour behaviour = (clip.asset as RenderCharacterAmbientLightClip).behaviour;
			if (behaviour != null)
			{
				clip.displayName = "#" + UnityEngine.ColorUtility.ToHtmlStringRGB(behaviour.lightColor);
			}
		}
	}
}
