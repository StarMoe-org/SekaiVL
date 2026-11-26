using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class CharacterHeightOverrideClip : CharacterClip, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public const float MIN_HEIGHT = 1.5f;

		public const float MAX_HEIGHT = 2f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(1.5f, 2f)]
		private float height = 1.5f;

		public float Height => height;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;
	}
}
