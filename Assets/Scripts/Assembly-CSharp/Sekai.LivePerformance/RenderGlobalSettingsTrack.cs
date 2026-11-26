using System.Linq;
using Sekai.Core.Rendering;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(RenderGlobalSettingsClip))]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.Core.Rendering.RenderGlobalSettings))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	public class RenderGlobalSettingsTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public bool IsIgnoreIntensity { get; set; }

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.RenderGlobalSettingsMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.RenderGlobalSettingsMixerBehaviour>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().Track = this;
			scriptPlayable.GetBehaviour().Clips = GetClips().ToArray();
			scriptPlayable.GetBehaviour().Director = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return scriptPlayable;
		}
	}
}
