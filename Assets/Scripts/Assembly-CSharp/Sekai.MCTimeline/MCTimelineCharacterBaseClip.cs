using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	public class MCTimelineCharacterBaseClip : MCTimelineBaseClip
	{
		[global::UnityEngine.SerializeField]
		protected string motionKey;

		[global::UnityEngine.SerializeField]
		protected string facialKey;

		public string MotionKey
		{
			get
			{
				return motionKey;
			}
			set
			{
				motionKey = value;
			}
		}

		public string FacialKey
		{
			get
			{
				return facialKey;
			}
			set
			{
				facialKey = value;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.Playable.Null;
		}
	}
}
