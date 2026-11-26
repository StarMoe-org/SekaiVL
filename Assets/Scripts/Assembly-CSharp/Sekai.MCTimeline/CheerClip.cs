using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.MCTimeline
{
	public class CheerClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		[global::UnityEngine.SerializeField]
		private string aisacKey;

		[global::UnityEngine.SerializeField]
		private float volume;

		[global::UnityEngine.SerializeField]
		public float fadeOutTime;

		[global::UnityEngine.SerializeField]
		public float fadeInTime;

		[global::UnityEngine.HideInInspector]
		public global::Sekai.Core.VirtualLive.AvatarManager AvatarManager;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Blending;

		public string AisacKey
		{
			get
			{
				return aisacKey;
			}
			set
			{
				aisacKey = value;
			}
		}

		public float Volume
		{
			get
			{
				return volume;
			}
			set
			{
				volume = value;
			}
		}

		public float FadeOutTime
		{
			get
			{
				return fadeOutTime;
			}
			set
			{
				fadeOutTime = value;
			}
		}

		public float FadeInTime
		{
			get
			{
				return fadeInTime;
			}
			set
			{
				fadeInTime = value;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CheerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.MCTimeline.CheerBehaviour>.Create(graph);
			CheerBehaviour behaviour = scriptPlayable.GetBehaviour();
			behaviour.AisacKey = aisacKey;
			float num = fadeOutTime;
			float num2 = fadeInTime;
			behaviour.FadeOutTime = num;
			behaviour.FadeInTime = num2;
			behaviour.AvatarManager = AvatarManager;
			behaviour.Volume = volume;
			behaviour.Director = owner.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			return scriptPlayable;
		}
	}
}
