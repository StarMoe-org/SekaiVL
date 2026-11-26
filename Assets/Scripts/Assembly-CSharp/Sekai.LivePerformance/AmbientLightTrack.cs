using Sekai.Core;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::UnityEngine.GameObject))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(AmbientLightClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.855f, 0.8623f, 0.87f)]
	public class AmbientLightTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				RenameClipDisplayName(clip);
			}
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.AmbientLightMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.AmbientLightMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Object genericBinding = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>().GetGenericBinding(this);
			global::UnityEngine.GameObject gameObject = ((genericBinding is null) ? null : (genericBinding as global::UnityEngine.GameObject));
			if (gameObject == null)
			{
				global::UnityEngine.Debug.LogWarning("{0} トラックに対応する環境光を設定してください.");
			}
			else
			{
				AmbientLightMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
				global::Sekai.SekaiAmbientLight component = gameObject.GetComponent<global::Sekai.SekaiAmbientLight>();
				if (component != null)
				{
					behaviour.Setup(component);
				}
				else
				{
					global::Sekai.Core.SekaiCharacterAmbientLight component2 = gameObject.GetComponent<global::Sekai.Core.SekaiCharacterAmbientLight>();
					if (component2 != null)
					{
						behaviour.Setup(component2);
					}
					else
					{
						global::UnityEngine.Debug.LogError("{0} トラックに環境光以外のオブジェクトが設定されています.");
					}
				}
			}
			return scriptPlayable;
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			AmbientLightBehaviour behaviour = (clip.asset as AmbientLightClip).Behaviour;
			if (behaviour != null)
			{
				clip.displayName = "#" + UnityEngine.ColorUtility.ToHtmlStringRGB(behaviour.color);
			}
		}
	}
}
