using Sekai.Core;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.855f, 0.8623f, 0.87f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(FogClip))]
	public class FogTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				RenameClipDisplayName(clip);
			}
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.FogMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.FogMixerBehaviour>.Create(graph, inputCount);
			FogMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
			global::Sekai.Core.SekaiGlobalSettings sekaiGlobalSettings = global::UnityEngine.Object.FindObjectOfType<global::Sekai.Core.SekaiGlobalSettings>();
			if (sekaiGlobalSettings != null)
			{
				behaviour.Setup(sekaiGlobalSettings);
			}
			else
			{
				global::UnityEngine.Debug.LogError("シーン内に環境設定オブジェクト（SekaiGlobalSettings）がありません.");
			}
			return scriptPlayable;
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			FogBehaviour behaviour = (clip.asset as FogClip).Behaviour;
			if (behaviour != null)
			{
				clip.displayName = "#" + UnityEngine.ColorUtility.ToHtmlStringRGB(behaviour.color);
			}
		}
	}
}
