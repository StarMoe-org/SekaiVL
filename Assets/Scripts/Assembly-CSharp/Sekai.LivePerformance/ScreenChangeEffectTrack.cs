using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(ScreenChangeEffectClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.6f, 0.5f, 0.4f)]
	public class ScreenChangeEffectTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::System.Collections.Generic.Dictionary<int, global::Sekai.LivePerformance.ScreenChangeEffectInstanceData> _effectInstances = new global::System.Collections.Generic.Dictionary<int, global::Sekai.LivePerformance.ScreenChangeEffectInstanceData>();

		private global::UnityEngine.Playables.PlayableDirector _playableDirector;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.Playable playable = base.CreateTrackMixer(graph, go, inputCount);
			DestroyAllEffects();
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.ScreenChangeEffectMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.ScreenChangeEffectMixerBehaviour>.Create(graph, inputCount);
			_playableDirector = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			if (!(_playableDirector == null))
			{
				global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip> enumerable = GetClips();
				if (enumerable != null)
				{
					ScreenChangeEffectMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
					behaviour.ScreenChangeEffectTrack = this;
					behaviour.PlayableDirector = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
					behaviour.SetClips(enumerable.ToArray());
					foreach (global::UnityEngine.Timeline.TimelineClip item in enumerable)
					{
						global::UnityEngine.Object asset = item.asset;
						ScreenChangeEffectClip screenChangeEffectClip = ((asset is null || !(asset is ScreenChangeEffectClip)) ? null : (asset as ScreenChangeEffectClip));
						if (!(screenChangeEffectClip == null))
						{
							screenChangeEffectClip.TimelineClip = item;
							screenChangeEffectClip.ScreenChangeEffectTrack = this;
							if (!(screenChangeEffectClip.ParticlePrefab == null))
							{
								screenChangeEffectClip.EffectInstanceData = CreateAndGetEffectInstanceData(screenChangeEffectClip.ParticlePrefab);
								screenChangeEffectClip.SetClipDisplayName(screenChangeEffectClip.ParticlePrefab);
							}
						}
					}
				}
			}
			return scriptPlayable;
		}

		public ScreenChangeEffectInstanceData CreateAndGetEffectInstanceData(global::UnityEngine.GameObject effectPrefab)
		{
			ScreenChangeEffectInstanceData screenChangeEffectInstanceData;
			ScreenChangeEffectInstanceData value;
			if (effectPrefab == null)
			{
				screenChangeEffectInstanceData = null;
			}
			else if (_effectInstances.TryGetValue(effectPrefab.GetInstanceID(), out value))
			{
				screenChangeEffectInstanceData = value;
			}
			else
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate(effectPrefab, (UnityEngine.Transform)null);
				gameObject.hideFlags = global::UnityEngine.HideFlags.DontSave;
				screenChangeEffectInstanceData = new ScreenChangeEffectInstanceData();
				screenChangeEffectInstanceData.SetInstance(gameObject);
				_effectInstances.Add(effectPrefab.GetInstanceID(), screenChangeEffectInstanceData);
			}
			return screenChangeEffectInstanceData;
		}

		public void DestroyAllEffects()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.LivePerformance.ScreenChangeEffectInstanceData> effectInstance in _effectInstances)
			{
				if (effectInstance.Value != null)
				{
					effectInstance.Value.DestroyInstance();
				}
			}
			_effectInstances.Clear();
		}
	}
}
