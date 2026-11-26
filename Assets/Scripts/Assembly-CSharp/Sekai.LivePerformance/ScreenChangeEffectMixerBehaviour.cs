using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class ScreenChangeEffectMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Timeline.TimelineClip[] _clips;

		private global::UnityEngine.Timeline.TimelineClip _currentClip;

		private global::UnityEngine.Transform _userHeadTransform;

		private double _currentPlayableTime;

		private global::UnityEngine.Transform _parentTransform;

		public ScreenChangeEffectTrack ScreenChangeEffectTrack { get; set; }

		public global::UnityEngine.Playables.PlayableDirector PlayableDirector { get; set; }

		public void SetClips(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			_clips = clips;
		}

		public void SetParent(global::UnityEngine.Transform parent)
		{
			_parentTransform = parent;
		}

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			if (_parentTransform == null)
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.FindGameObjectWithTag("MVCamera");
				if (gameObject != null)
				{
					_parentTransform = gameObject.transform;
				}
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			global::UnityEngine.Timeline.TimelineClip currentClip = GetCurrentClip(_currentPlayableTime = playable.GetTime());
			global::UnityEngine.Timeline.TimelineClip currentClip2 = _currentClip;
			if (currentClip2 != currentClip)
			{
				if (currentClip != null && currentClip2 == null)
				{
					_currentClip = currentClip;
					PlayParticle();
				}
				else if (currentClip == null && currentClip2 != null)
				{
					StopParticle();
					_currentClip = null;
				}
				else
				{
					OnChangeClip(currentClip);
				}
			}
			if (!global::UnityEngine.Application.isPlaying)
			{
				_currentClip = currentClip;
				SimulateParticle();
			}
		}

		private void OnEnterClip(global::UnityEngine.Timeline.TimelineClip newCurrentClip)
		{
			_currentClip = newCurrentClip;
			PlayParticle();
		}

		private void OnChangeClip(global::UnityEngine.Timeline.TimelineClip newCurrentClip)
		{
			StopParticle();
			_currentClip = newCurrentClip;
			PlayParticle();
		}

		private void OnExitClip()
		{
			StopParticle();
			_currentClip = null;
		}

		private void PlayParticle()
		{
			global::UnityEngine.Timeline.TimelineClip currentClip = _currentClip;
			if (currentClip == null)
			{
				return;
			}
			UnityEngine.Object asset = currentClip.asset;
			ScreenChangeEffectClip screenChangeEffectClip = ((asset is null) ? null : (asset as ScreenChangeEffectClip));
			if (screenChangeEffectClip == null)
			{
				return;
			}
			ScreenChangeEffectInstanceData effectInstanceData = screenChangeEffectClip.EffectInstanceData;
			if (effectInstanceData == null)
			{
				return;
			}
			global::UnityEngine.ParticleSystem rootParticleSystem = effectInstanceData.RootParticleSystem;
			if (rootParticleSystem == null)
			{
				return;
			}
			global::UnityEngine.GameObject effectInstance = effectInstanceData.EffectInstance;
			if (effectInstance == null)
			{
				return;
			}
			effectInstance.SetActive(value: true);
			foreach (global::UnityEngine.Renderer renderer in effectInstanceData.Renderers)
			{
				if (!(renderer == null))
				{
					renderer.enabled = true;
				}
			}
			global::UnityEngine.Timeline.TimelineClip currentClip2 = _currentClip;
			double currentPlayableTime = _currentPlayableTime;
			double start = currentClip2.start;
			float num = (float)(currentPlayableTime - start);
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			rootParticleSystem.Simulate((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3))))), withChildren: true, restart: true);
			foreach (global::UnityEngine.ParticleSystem particleSystem in effectInstanceData.ParticleSystems)
			{
				particleSystem.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
			}
			SetupParticleProperty();
			rootParticleSystem.Play();
		}

		private void StopParticle()
		{
			global::UnityEngine.Timeline.TimelineClip currentClip = _currentClip;
			if (currentClip == null)
			{
				return;
			}
			UnityEngine.Object asset = currentClip.asset;
			ScreenChangeEffectClip screenChangeEffectClip = ((asset is null) ? null : (asset as ScreenChangeEffectClip));
			if (screenChangeEffectClip == null)
			{
				return;
			}
			ScreenChangeEffectInstanceData effectInstanceData = screenChangeEffectClip.EffectInstanceData;
			if (effectInstanceData == null)
			{
				return;
			}
			global::UnityEngine.ParticleSystem rootParticleSystem = effectInstanceData.RootParticleSystem;
			if (rootParticleSystem == null)
			{
				return;
			}
			rootParticleSystem.Stop();
			foreach (global::UnityEngine.Renderer renderer in effectInstanceData.Renderers)
			{
				if (!(renderer == null))
				{
					renderer.enabled = false;
				}
			}
			global::UnityEngine.GameObject effectInstance = effectInstanceData.EffectInstance;
			if (!(effectInstance == null))
			{
				effectInstance.SetActive(value: false);
			}
		}

		private void SimulateParticle()
		{
			global::UnityEngine.Timeline.TimelineClip currentClip = _currentClip;
			if (currentClip == null)
			{
				return;
			}
			UnityEngine.Object asset = currentClip.asset;
			ScreenChangeEffectClip screenChangeEffectClip = ((asset is null) ? null : (asset as ScreenChangeEffectClip));
			if (screenChangeEffectClip == null)
			{
				return;
			}
			ScreenChangeEffectInstanceData effectInstanceData = screenChangeEffectClip.EffectInstanceData;
			if (effectInstanceData == null)
			{
				return;
			}
			effectInstanceData.EffectInstance.SetActive(value: true);
			foreach (global::UnityEngine.Renderer renderer in effectInstanceData.Renderers)
			{
				if (!(renderer == null))
				{
					renderer.enabled = true;
				}
			}
			global::UnityEngine.Timeline.TimelineClip currentClip2 = _currentClip;
			global::UnityEngine.ParticleSystem rootParticleSystem = effectInstanceData.RootParticleSystem;
			double currentPlayableTime = _currentPlayableTime;
			double start = currentClip2.start;
			float num = (float)(currentPlayableTime - start);
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			rootParticleSystem.Simulate((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3))))), withChildren: true, restart: true);
		}

		private void SetupParticleProperty()
		{
			global::UnityEngine.Timeline.TimelineClip currentClip = _currentClip;
			if (currentClip == null)
			{
				return;
			}
			UnityEngine.Object asset = currentClip.asset;
			ScreenChangeEffectClip screenChangeEffectClip = ((asset is null) ? null : (asset as ScreenChangeEffectClip));
			if (screenChangeEffectClip == null)
			{
				return;
			}
			ScreenChangeEffectInstanceData effectInstanceData = screenChangeEffectClip.EffectInstanceData;
			if (effectInstanceData == null)
			{
				return;
			}
			global::UnityEngine.GameObject effectInstance = effectInstanceData.EffectInstance;
			if (effectInstance == null)
			{
				return;
			}
			bool isMatchedDuration = screenChangeEffectClip.IsMatchedDuration;
			global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> particleSystems = effectInstanceData.ParticleSystems;
			if (isMatchedDuration)
			{
				double duration = _currentClip.duration;
				foreach (global::UnityEngine.ParticleSystem item in particleSystems)
				{
					global::UnityEngine.ParticleSystem.MainModule main = item.main;
					main.duration = (float)duration;
				}
			}
			if (!screenChangeEffectClip.IsEnabledPresetSeed)
			{
				int randomSeed = UnityEngine.Random.Range(0, int.MaxValue);
				foreach (global::UnityEngine.ParticleSystem item2 in particleSystems)
				{
					item2.randomSeed = (uint)randomSeed;
				}
			}
			if (_parentTransform != null)
			{
				effectInstance.transform.SetParent(_parentTransform, worldPositionStays: false);
			}
			effectInstance.transform.localPosition = screenChangeEffectClip.PositionOffset;
			global::UnityEngine.Transform transform = effectInstance.transform;
			float x = screenChangeEffectClip.RotationOffset.x;
			float y = screenChangeEffectClip.RotationOffset.y;
			float z = screenChangeEffectClip.RotationOffset.z;
			transform.localRotation = global::UnityEngine.Quaternion.Euler(x, y, z);
		}

		private global::UnityEngine.Timeline.TimelineClip GetCurrentClip(double time)
		{
			global::UnityEngine.Timeline.TimelineClip[] clips = _clips;
			if (clips != null)
			{
				int num = clips.Length;
				if (num == 0)
				{
					return null;
				}
				if (num < 1)
				{
					return null;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::UnityEngine.Timeline.TimelineClip timelineClip = clips[(nint)num2];
					if (timelineClip.start <= time)
					{
						if (timelineClip.end >= time)
						{
							return timelineClip;
						}
						num = clips.Length;
					}
					if (num3 + 1 >= num)
					{
						break;
					}
					num2++;
					num3++;
				}
				return null;
			}
			return null;
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			if (!(ScreenChangeEffectTrack == null))
			{
				ScreenChangeEffectTrack.DestroyAllEffects();
			}
		}
	}
}
