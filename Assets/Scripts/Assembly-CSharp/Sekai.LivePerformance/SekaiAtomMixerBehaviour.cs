using System;
using CriWare;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class SekaiAtomMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		internal global::UnityEngine.Playables.PlayableDirector m_Director;

		internal global::UnityEngine.Timeline.TimelineClip[] m_Clips;

		internal global::CriWare.CriAtomSource m_Bind;

		internal string m_AisacControls;

		internal bool m_StopOnWrapping;

		internal bool m_seekPreview;

		private const int cScratchTimeIntervalMs = 200;

		private global::System.DateTime m_lastScrubTime;

		private double m_lastDirectorTime;

		private const string SE_AISAC_KEY = "SE_SL";

		public global::System.Guid m_Guid { get; private set; }

		private static bool IsEditor => false;

		public override void OnPlayableCreate(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableCreate(playable);
			m_Guid = global::System.Guid.NewGuid();
			m_lastDirectorTime = 0.0;
		}

		public override void OnGraphStop(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStop(playable);
			if (m_Bind != null)
			{
				m_Bind.Stop();
			}
			m_lastDirectorTime = 0.0;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (playerData == null || m_Director.time == m_lastDirectorTime)
			{
				return;
			}
			int num = ((m_Director.state == global::UnityEngine.Playables.PlayState.Playing) ? ((m_Director.time < m_lastDirectorTime) ? 1 : 0) : 0);
			double time = m_Director.time;
			global::UnityEngine.Timeline.TimelineClip[] clips = m_Clips;
			m_lastDirectorTime = time;
			if (clips.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			int num4 = num;
			while (true)
			{
				global::UnityEngine.Timeline.TimelineClip timelineClip = clips[(nint)num2];
				SekaiAtomBehaviour behaviour = ((global::UnityEngine.Playables.ScriptPlayable<global::Sekai.LivePerformance.SekaiAtomBehaviour>)playable.GetInput(num3)).GetBehaviour();
				SekaiAtomClip sekaiAtomClip = timelineClip.asset as SekaiAtomClip;
				float num5;
				if (sekaiAtomClip.ignoreBlend)
				{
					if (behaviour != null)
					{
						num5 = 1f;
						goto IL_0244;
					}
				}
				else
				{
					num5 = playable.GetInputWeight(num3);
					if (behaviour != null)
					{
						goto IL_0244;
					}
				}
				goto IL_0704;
				IL_0244:
				if ((num4 & (m_StopOnWrapping ? 1 : 0)) != 0 && behaviour.IsClipPlaying)
				{
					behaviour.Stop(sekaiAtomClip.stopWithoutRelease);
				}
				if (!(m_Director.time >= timelineClip.end) && !(m_Director.time <= timelineClip.start))
				{
					if (!sekaiAtomClip.muted)
					{
						double time2 = m_Director.time;
						global::UnityEngine.Playables.PlayableDirector director = m_Director;
						double start = timelineClip.start;
						global::UnityEngine.Playables.PlayState state = director.state;
						string cueSheet = sekaiAtomClip.cueSheet;
						string cueName = sekaiAtomClip.cueName;
						double timeScale = timelineClip.timeScale;
						bool loopWithinClip = sekaiAtomClip.loopWithinClip;
						if (behaviour.IsClipPlaying)
						{
							global::System.DateTime now = global::System.DateTime.Now;
						}
						else
						{
							global::CriWare.CriAtomSource bind = m_Bind;
							CriAtomClipPlayConfig config = new CriAtomClipPlayConfig
							{
								cueSheetName = cueSheet,
								cueName = cueName
							};
							long startTimeMs;
							if ((time2 - start) * 1000.0 == double.PositiveInfinity)
							{
								startTimeMs = long.MinValue;
							}
							else
							{
								double num6 = (time2 - start) * 1000.0;
								startTimeMs = ((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue)));
							}
							config.startTimeMs = startTimeMs;
							config.speedRate = timeScale;
							config.loop = loopWithinClip;
							behaviour.Play(bind, config);
							sekaiAtomClip.SetClipDuration(behaviour.CueLength);
						}
						float num7 = sekaiAtomClip.Resolver?.GetBaseVolume() ?? 1f;
						m_Bind.player.SetVolume(num7 * (num5 * behaviour.volume));
						m_Bind.player.SetPitch(behaviour.pitch);
						if (!string.IsNullOrEmpty(m_AisacControls))
						{
							m_Bind.player.SetAisacControl(m_AisacControls, behaviour.AISACValue);
						}
						m_Bind.player.Update(behaviour.playback);
						num4 = num;
					}
				}
				else if (behaviour.IsClipPlaying)
				{
					behaviour.Stop(sekaiAtomClip.stopWithoutRelease);
				}
				IL_0704:
				if (num3 + 1 >= clips.Length)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}
	}
}
