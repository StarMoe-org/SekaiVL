using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class SEClip : MCTimelineBaseClip
	{
		[global::UnityEngine.SerializeField]
		private string soundKey;

		public string SoundKey
		{
			get
			{
				return soundKey;
			}
			set
			{
				soundKey = value;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.SEBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.SEBehaviour>.Create(graph);
			SEBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.SoundKey = soundKey;
			behaviour.Offset = Offset;
			behaviour.Director = owner.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return scriptPlayable;
		}
	}
}
