using System.Linq;
using Sekai.Core.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(RenderFlareLightClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Core.Rendering.RenderFlareLight))]
	public class RenderFlareLightTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.AnimationCurve IntensityFactorCurve = global::UnityEngine.AnimationCurve.Linear(0f, 1f, 1f, 1f);

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				RenameClipDisplayName(clip);
			}
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.RenderFlareLightMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.RenderFlareLightMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Clips = GetClips().ToArray();
			scriptPlayable.GetBehaviour().Director = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			scriptPlayable.GetBehaviour().IntensityFactorCurve = IntensityFactorCurve;
			return scriptPlayable;
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Object asset = clip.asset;
			RenderFlareLightClip renderFlareLightClip = ((asset is null) ? null : (asset as RenderFlareLightClip));
			if (renderFlareLightClip != null)
			{
				clip.displayName = "#" + UnityEngine.ColorUtility.ToHtmlStringRGB(renderFlareLightClip.data.color);
			}
		}
	}
}
