using System.Linq;
using Sekai.Core.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 0f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(RenderColorLUTClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Core.Rendering.RenderColorLUT))]
	public class RenderColorLUTTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				RenameClipDisplayName(clip);
			}
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.RenderColorLUTMixer> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.RenderColorLUTMixer>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Clips = GetClips().ToArray();
			scriptPlayable.GetBehaviour().Director = component;
			RenderColorLUTMixer behaviour = scriptPlayable.GetBehaviour();
			global::UnityEngine.Object genericBinding = component.GetGenericBinding(this);
			behaviour.RenderColorLUT = ((genericBinding is null) ? null : (genericBinding as global::Sekai.Core.Rendering.RenderColorLUT));
			return scriptPlayable;
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Object asset = clip.asset;
			RenderColorLUTClip renderColorLUTClip = ((asset is null) ? null : (asset as RenderColorLUTClip));
			if (!(renderColorLUTClip == null))
			{
				RenderColorLUTBehaviour behaviour = renderColorLUTClip.Behaviour;
				if (behaviour != null)
				{
					clip.displayName = ((!(behaviour.texture3D != null)) ? "None" : behaviour.texture3D.name);
				}
			}
		}
	}
}
