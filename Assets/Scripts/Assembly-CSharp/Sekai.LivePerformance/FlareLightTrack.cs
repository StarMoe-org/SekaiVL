using System.Linq;
using Sekai.Core;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 1f, 1f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::UnityEngine.GameObject))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(FlareLightClip))]
	public class FlareLightTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				RenameClipDisplayName(clip);
			}
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.FlareLightMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.FlareLightMixerBehaviour>.Create(graph, inputCount);
			FlareLightMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.Clips = GetClips().ToArray();
			behaviour.FlareLight = ((behaviour.Director = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>()).GetGenericBinding(this) as global::UnityEngine.GameObject).GetComponent<global::Sekai.Core.SekaiFlareLight>();
			return scriptPlayable;
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			global::UnityEngine.Object asset = clip.asset;
			FlareLightClip flareLightClip = ((asset is null) ? null : (asset as FlareLightClip));
			if (flareLightClip != null)
			{
				clip.displayName = "#" + UnityEngine.ColorUtility.ToHtmlStringRGB(flareLightClip.data.color);
			}
		}
	}
}
