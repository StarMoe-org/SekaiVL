using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	/// <summary>An animation a song starts on its stage, and how long before the song's end that is.</summary>
	public readonly struct StageAnimationSample
	{
		public readonly StageAnimationTarget Target;

		public readonly IRhythmEvent Event;

		private readonly float seconds;

		private readonly float bars;

		public StageAnimationSample(StageAnimationTarget target, IRhythmEvent rhythmEvent, float seconds, float bars)
		{
			Target = target;
			Event = rhythmEvent;
			this.seconds = seconds;
			this.bars = bars;
		}

		/// <summary>Where the clip is at the song's end, as StageManager.UpdateRhythm and the clip's own playing have it.</summary>
		public float TimeIn(AnimationClip clip)
		{
			if (Event.LoopBars > 0f)
			{
				return Mathf.Repeat(bars / Event.LoopBars, 1f) * clip.length;
			}
			return clip.isLooping ? Mathf.Repeat(seconds, clip.length) : Mathf.Min(seconds, clip.length);
		}
	}
}
