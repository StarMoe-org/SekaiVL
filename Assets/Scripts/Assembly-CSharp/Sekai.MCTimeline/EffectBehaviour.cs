using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class EffectBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Vector3 Position { get; set; }

		public global::Sekai.Core.VirtualLive.IStageManager StageManager { get; set; }

		public string EffectKey { get; set; }

		public float Offset { get; set; }

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			StageManager.SpawnEffect(EffectKey, offset: Offset, position: Position);
		}
	}
}
