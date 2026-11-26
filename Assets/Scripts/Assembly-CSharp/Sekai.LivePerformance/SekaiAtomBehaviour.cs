using System;
using System.Threading;
using CriWare;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class SekaiAtomBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float volume = 1f;

		[global::UnityEngine.RangeAttribute(-1200f, 1200f)]
		public float pitch;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float AISACValue;

		private static int cPreviewStopTimeMs = 500;

		private global::CriWare.CriAtomExAcb m_acb;

		private string m_lastCueSheetName;

		private bool _IsClipPlaying;

		private double _CueLength;

		public global::CriWare.CriAtomExPlayback playback { get; private set; }

		public bool IsClipPlaying
		{
			get
			{
				return _IsClipPlaying;
			}
			private set
			{
				_IsClipPlaying = value;
			}
		}

		public double CueLength
		{
			get
			{
				return _CueLength;
			}
			private set
			{
				_CueLength = value;
			}
		}

		public override void OnGraphStop(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStop(playable);
			((global::CriWare.CriAtomExPlayback)playback).StopWithoutReleaseTime();
			_IsClipPlaying = false;
		}

		public void Play(global::CriWare.CriAtomSource atomSource, CriAtomClipPlayConfig config)
		{
			_IsClipPlaying = true;
			if (atomSource == null)
			{
				return;
			}
			string lastCueSheetName = m_lastCueSheetName;
			if (config.cueSheetName != lastCueSheetName)
			{
				m_acb = global::CriWare.CriAtom.GetAcb(config.cueSheetName);
			}
			global::CriWare.CriAtomExAcb acb = m_acb;
			if (acb != null)
			{
				atomSource.player.SetCue(acb, config.cueName);
				_CueLength = GetCueLengthSec(m_acb, config.cueName);
				m_lastCueSheetName = config.cueSheetName;
				if (((global::CriWare.CriAtomExPlayback)playback).status != global::CriWare.CriAtomExPlayback.Status.Removed)
				{
					((global::CriWare.CriAtomExPlayback)playback).Stop();
				}
				if (_CueLength > 0.0)
				{
					atomSource.player.SetStartTime(config.startTimeMs);
					atomSource.player.Loop(config.loop);
					playback = atomSource.player.Start();
				}
			}
		}

		public void PreviewPlay(global::System.Guid trackId, bool instantStop, CriAtomClipPlayConfig config, IAtomResolver resolver)
		{
			string lastCueSheetName = m_lastCueSheetName;
			_IsClipPlaying = true;
			if (config.cueSheetName != lastCueSheetName)
			{
				m_acb = CriAtomTimelinePreviewer.Instance.GetAcb(config.cueSheetName, resolver);
			}
			if (m_acb == null)
			{
				return;
			}
			CriAtomTimelinePreviewer.Instance.SetCue(trackId, m_acb, config.cueName);
			_CueLength = GetCueLengthSec(m_acb, config.cueName);
			m_lastCueSheetName = config.cueSheetName;
			if (((global::CriWare.CriAtomExPlayback)playback).status != global::CriWare.CriAtomExPlayback.Status.Removed)
			{
				((global::CriWare.CriAtomExPlayback)playback).Stop();
			}
			if (_CueLength > 0.0)
			{
				CriAtomTimelinePreviewer.Instance.SetStartTime(trackId, config.startTimeMs);
				CriAtomTimelinePreviewer.Instance.SetLoop(trackId, config.loop);
				playback = CriAtomTimelinePreviewer.Instance.Play(trackId);
				if (instantStop)
				{
					WaitAndStop();
				}
			}
		}

		private void WaitAndStop()
		{
			new global::System.Threading.Thread(() =>
			{
				global::System.Threading.Thread.Sleep(cPreviewStopTimeMs);
				((global::CriWare.CriAtomExPlayback)playback).StopWithoutReleaseTime();
				_IsClipPlaying = false;
			}).Start();
		}

		public void Stop(bool noReleaseTime = false)
		{
			global::CriWare.CriAtomExPlayback criAtomExPlayback = playback;
			if (noReleaseTime)
			{
				criAtomExPlayback.StopWithoutReleaseTime();
			}
			else
			{
				criAtomExPlayback.Stop();
			}
			_IsClipPlaying = false;
		}

		private double GetCueLengthSec(global::CriWare.CriAtomExAcb acb, string cueName)
		{
			if (acb == null)
			{
				return 0.0;
			}
			if (!acb.GetWaveFormInfo(cueName, out var info))
			{
				return 0.0;
			}
			return (double)info.numSamples / (double)info.samplingRate;
		}
	}
}
