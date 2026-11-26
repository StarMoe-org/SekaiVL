using System.Linq;
using CriWare;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.Timeline.TrackColorAttribute(0.3317462f, 0.6611561f, 105f / 106f)]
	[global::UnityEngine.Timeline.TrackBindingTypeAttribute(typeof(global::CriWare.CriAtomSource))]
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(SekaiAtomClip))]
	public class SekaiAtomTrack : global::UnityEngine.Timeline.TrackAsset
	{
		public string m_AisacControls;

		public bool m_StopOnWrapping = true;

		public bool m_seekPreview;

		private SekaiAtomMixerBehaviour _mixerBehaviour;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.SekaiAtomMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.SekaiAtomMixerBehaviour>.Create(graph, inputCount);
			SekaiAtomMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
			if (behaviour != null)
			{
				behaviour.m_Director = owner.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
				behaviour.m_Clips = GetClips().ToArray();
				global::UnityEngine.Object genericBinding = behaviour.m_Director.GetGenericBinding(this);
				if (genericBinding is not null)
				{
					behaviour.m_Bind = genericBinding as global::CriWare.CriAtomSource;
					if (genericBinding is global::CriWare.CriAtomSource)
					{
						global::CriWare.CriAtomSource criAtomSource = genericBinding as global::CriWare.CriAtomSource;
					}
				}
				else
				{
					behaviour.m_Bind = null;
				}
				if (behaviour.m_Bind != null)
				{
					global::UnityEngine.Timeline.TimelineClip[] array = behaviour.m_Clips;
					if (array.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							SekaiAtomClip sekaiAtomClip = array[(nint)num].asset as SekaiAtomClip;
							if (string.IsNullOrEmpty(sekaiAtomClip.cueSheet))
							{
								sekaiAtomClip.cueSheet = behaviour.m_Bind.cueSheet;
							}
							if (string.IsNullOrEmpty(sekaiAtomClip.cueName))
							{
								sekaiAtomClip.cueName = behaviour.m_Bind.cueName;
							}
							if (num2 + 1 >= array.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
				}
				behaviour.m_AisacControls = m_AisacControls;
				behaviour.m_StopOnWrapping = m_StopOnWrapping;
				_mixerBehaviour = behaviour;
			}
			return scriptPlayable;
		}

		public void SetResolver(IAtomResolver resolver)
		{
			foreach (global::UnityEngine.Timeline.TimelineClip clip in GetClips())
			{
				global::UnityEngine.Object asset = clip.asset;
				SekaiAtomClip sekaiAtomClip = ((asset is null || !(asset is SekaiAtomClip)) ? null : (asset as SekaiAtomClip));
				if (!(sekaiAtomClip == null))
				{
					sekaiAtomClip.SetResolver(resolver);
				}
			}
		}
	}
}
