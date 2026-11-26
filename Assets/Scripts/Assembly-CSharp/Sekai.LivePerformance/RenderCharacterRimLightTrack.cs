using System.Linq;
using Sekai.Core.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(RenderCharacterRimLightClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Core.Rendering.RenderCharacterRimLight))]
	public class RenderCharacterRimLightTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				RenameClipDisplayName(clip);
			}
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.RenderCharacterRimLightMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.RenderCharacterRimLightMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Clips = GetClips().ToArray();
			scriptPlayable.GetBehaviour().Director = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return scriptPlayable;
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Object asset = clip.asset;
			RenderCharacterRimLightClip renderCharacterRimLightClip = ((asset is null) ? null : (asset as RenderCharacterRimLightClip));
			if (renderCharacterRimLightClip != null)
			{
				clip.displayName = "#" + UnityEngine.ColorUtility.ToHtmlStringRGB(renderCharacterRimLightClip.data.color);
			}
		}
	}
}
