using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 0.9f, 0.4f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::Sekai.SekaiGlobalSpotLight))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(GlobalSpotLightClip))]
	public class GlobalSpotLightTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.GlobalSpotLightMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.GlobalSpotLightMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Object genericBinding = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>().GetGenericBinding(this);
			global::Sekai.SekaiGlobalSpotLight sekaiGlobalSpotLight = ((genericBinding is null) ? null : (genericBinding as global::Sekai.SekaiGlobalSpotLight));
			if (sekaiGlobalSpotLight == null)
			{
				global::UnityEngine.Debug.LogWarning("GlobalSpotLightTrack: トラックにSekaiGlobalSpotLightを設定してください.");
			}
			else
			{
				scriptPlayable.GetBehaviour().Initialize(m_Clips, sekaiGlobalSpotLight);
			}
			return scriptPlayable;
		}
	}
}
