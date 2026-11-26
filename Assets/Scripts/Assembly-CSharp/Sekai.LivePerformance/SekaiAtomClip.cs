using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class SekaiAtomClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public string cueSheet;

		public string cueName;

		public bool stopWithoutRelease;

		public bool muted;

		public bool ignoreBlend;

		public bool loopWithinClip;

		public SekaiAtomBehaviour templateBehaviour = new SekaiAtomBehaviour();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private double clipDuration;

		public IAtomResolver Resolver { get; private set; }

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Looping | global::UnityEngine.Timeline.ClipCaps.SpeedMultiplier | global::UnityEngine.Timeline.ClipCaps.Blending;

		public override double duration
		{
			get
			{
				double num = clipDuration;
				return (!(num > 0.0)) ? 2.0 : num;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.SekaiAtomBehaviour>.Create(graph, templateBehaviour);
		}

		public void SetClipDuration(double clipDuration)
		{
			this.clipDuration = clipDuration;
		}

		public void SetResolver(IAtomResolver resolver)
		{
			Resolver = resolver;
		}
	}
}
