using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.855f, 0.8623f, 0.57f)]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(MeshClip))]
	public class MeshTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				RenameClipDisplayName(clip);
			}
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.MeshMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.MeshMixerBehaviour>.Create(graph, inputCount);
			MeshMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.Clips = GetClips().ToArray();
			behaviour.Director = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return scriptPlayable;
		}

		private void RenameClipDisplayName(global::UnityEngine.Timeline.TimelineClip clip)
		{
			MeshBehaviour behaviour = (clip.asset as MeshClip).Behaviour;
			if (behaviour != null)
			{
				if (!(behaviour.prefab != null))
				{
					clip.displayName = "no mesh";
					return;
				}
				int characterID = behaviour.characterID;
				clip.displayName = (((uint)characterID >> 31 << 31 != 0) ? behaviour.prefab.name : $"[{characterID}] {behaviour.prefab.name}");
			}
			else
			{
				clip.displayName = "no mesh";
			}
		}
	}
}
