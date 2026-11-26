using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(UberObjectClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(0.855f, 0.8623f, 0.87f)]
	public class UberObjectTrack : global::UnityEngine.Timeline.TrackAsset
	{
		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject> effectInstances = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject>();

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			effectInstances.Clear();
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				RenameClipDisplayName(clip);
				global::UnityEngine.Object asset = clip.asset;
				CreateEffectObject((asset is null || !(asset is UberObjectClip)) ? null : (asset as UberObjectClip));
			}
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.UberObjectMixerBehaviour>.Create(graph, inputCount);
		}

		private void CreateEffectObject(UberObjectClip clip)
		{
			global::UnityEngine.GameObject prefab = clip.template.prefab;
			if (!(prefab == null))
			{
				int instanceID = prefab.GetInstanceID();
				global::UnityEngine.GameObject gameObject;
				if (effectInstances.TryGetValue(instanceID, out var value))
				{
					gameObject = value;
				}
				else
				{
					prefab.SetActive(value: false);
					gameObject = global::UnityEngine.Object.Instantiate(prefab, (UnityEngine.Transform)null);
					gameObject.hideFlags = global::UnityEngine.HideFlags.DontSave;
					effectInstances[instanceID] = gameObject;
				}
				clip.UberObject = gameObject;
			}
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			UberObjectBehaviour behaviour = (clip.asset as UberObjectClip).Behaviour;
			if (behaviour != null)
			{
				if (!(behaviour.prefab != null))
				{
					clip.displayName = "no prefab";
					return;
				}
				int characterID = behaviour.characterID;
				if ((uint)characterID >> 31 << 31 == 0)
				{
					clip.displayName = $"[{characterID}] {behaviour.prefab.name}";
				}
				else
				{
					clip.displayName = behaviour.prefab.name;
				}
			}
			else
			{
				clip.displayName = "no prefab";
			}
		}
	}
}
