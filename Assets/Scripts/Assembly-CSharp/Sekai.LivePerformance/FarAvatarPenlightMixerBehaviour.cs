using System.Collections.Generic;
using JetBrains.Annotations;
using Sekai.Core.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class FarAvatarPenlightMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private FarAvatarPenlightTrack _track;

		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		public global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> Clips { get; private set; }

		public void Initialize(global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> clips, FarAvatarPenlightTrack track)
		{
			Clips = clips;
			_track = track;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			base.ProcessFrame(playable, info, playerData);
			global::Sekai.Core.VirtualLive.FarAvatarGroup farAvatarGroup = _track?.FarAvatarGroup;
			if (farAvatarGroup == null)
			{
				return;
			}
			global::UnityEngine.Timeline.TimelineClip clip = GetClip(playable.GetTime());
			if (clip != null)
			{
				global::UnityEngine.Object asset = clip.asset;
				if (asset is not null && asset is FarAvatarPenlightClip)
				{
					bool isVisible = (asset as FarAvatarPenlightClip).template.eventData.isVisible;
					if (farAvatarGroup != null)
					{
						farAvatarGroup.SetPenlightVisible(isVisible);
					}
					_currentClip = clip;
				}
			}
			else if (_currentClip != null)
			{
				if (farAvatarGroup != null)
				{
					farAvatarGroup.ResetPenlightVisibleOverride();
				}
				_currentClip = null;
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::UnityEngine.Timeline.TimelineClip GetClip(double time)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip item in Clips)
			{
				if (!(item.start <= time) || !(item.end > time))
				{
					continue;
				}
				return item;
			}
			return null;
		}
	}
}
