using System;
using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class CinemachineDollyCartMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private CinemachineDollyCartTrack _cinemachineDollyCartTrack;

		private global::UnityEngine.Timeline.TimelineClip[] _clips;

		private global::System.Collections.Generic.List<float> weights = new global::System.Collections.Generic.List<float>();

		public void SetCinemachineDollyCartTrack(CinemachineDollyCartTrack cinemachineDollyCartTrack)
		{
			_cinemachineDollyCartTrack = cinemachineDollyCartTrack;
		}

		public void SetClips(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			_clips = clips;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			global::Cinemachine.CinemachineDollyCart cinemachineDollyCart = _cinemachineDollyCartTrack.CinemachineDollyCart;
			if (cinemachineDollyCart == null || playable.GetInputCount() == 0)
			{
				return;
			}
			if (_clips != null)
			{
				weights.Clear();
				int inputCount = playable.GetInputCount();
				global::System.Collections.Generic.List<float> list = weights;
				if (inputCount >= 1)
				{
					int num = 0;
					while (true)
					{
						list.Add(playable.GetInputWeight(num));
						int inputCount2 = playable.GetInputCount();
						list = weights;
						if (num + 1 >= inputCount2)
						{
							break;
						}
						num++;
					}
				}
				int num2 = list.IndexOf(list.Max());
				global::UnityEngine.Timeline.TimelineClip timelineClip = _clips[num2];
				UnityEngine.Object asset = timelineClip.asset;
				CinemachineDollyCartClip cinemachineDollyCartClip = ((asset is null) ? null : (asset as CinemachineDollyCartClip));
				if (!(cinemachineDollyCartClip == null))
				{
					double time = playable.GetGraph().GetRootPlayable(0).GetTime();
					double start = timelineClip.start;
					double end = timelineClip.end;
					if (time >= start && time <= end)
					{
						float num3 = (cinemachineDollyCartClip.IsEaseInOut ? ((global::ReSekai.Decompiler.NativeImports.cosf((float)((time - start) / (end - start)) * (float)3.141592653589793) + -1f) * -0.5f) : ((float)((time - start) / (end - start))));
						float begin = cinemachineDollyCartClip.Begin;
						float end2 = cinemachineDollyCartClip.End;
						cinemachineDollyCart.m_Path = cinemachineDollyCartClip.SmoothPath;
						cinemachineDollyCart.m_PositionUnits = global::Cinemachine.CinemachinePathBase.PositionUnits.Normalized;
						cinemachineDollyCart.m_Position = begin + num3 * (end2 - begin);
					}
				}
				else
				{
					global::UnityEngine.Debug.LogError("[CinemachineDollyCartMixerBehaviour]: cinemachineDollyCartClip == null");
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError("[CinemachineDollyCartMixerBehaviour]: clips == null");
			}
		}

		public float NormalizeToRange(float value, float begin, float end)
		{
			return (end - begin) * value + begin;
		}

		public float EaseInOutSine(float value)
		{
			return (global::ReSekai.Decompiler.NativeImports.cosf(value * (float)3.141592653589793) + -1f) * -0.5f;
		}
	}
}
