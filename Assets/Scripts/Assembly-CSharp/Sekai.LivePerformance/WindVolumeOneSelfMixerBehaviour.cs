using System;
using System.Collections.Generic;
using UTJ;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class WindVolumeOneSelfMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Transform _characterRoot;

		private WindVolumeOneSelfTrack _windVolumeOneSelfTrack;

		private global::UnityEngine.Timeline.TimelineClip[] _clips;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.LivePerformance.WindVolumeOneSelf> _windVolumeProviderDictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.LivePerformance.WindVolumeOneSelf>();

		public void SetWindVolumeOneSelfTrack(WindVolumeOneSelfTrack windVolumeOneSelfTrack)
		{
			_windVolumeOneSelfTrack = windVolumeOneSelfTrack;
		}

		public void SetClips(global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			_clips = clips;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (_windVolumeOneSelfTrack == null)
			{
				return;
			}
			global::UnityEngine.Timeline.TimelineClip[] clips = _clips;
			if (clips == null)
			{
				return;
			}
			int num = clips.Length;
			if (num == 0)
			{
				return;
			}
			float num4;
			if (num >= 1)
			{
				int num2 = 0;
				float num3 = 0f;
				float inputWeight;
				while (true)
				{
					inputWeight = playable.GetInputWeight(num2);
					clips = _clips;
					num = clips.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num2++;
					num3 += inputWeight;
				}
				num4 = num3 + inputWeight;
			}
			else
			{
				num4 = 0f;
			}
			if (num >= 1)
			{
				int num5 = 0;
				long num6 = 0L;
				while (true)
				{
					if ((uint)num5 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					UnityEngine.Object asset = clips[(nint)num6].asset;
					WindVolumeOneSelfClip windVolumeOneSelfClip = ((asset is null || !(asset is WindVolumeOneSelfClip)) ? null : (asset as WindVolumeOneSelfClip));
					if (windVolumeOneSelfClip == null)
					{
						return;
					}
					UpdateWindVolumeParams(windVolumeOneSelfClip, num4);
					clips = _clips;
					num = clips.Length;
					if (num5 + 1 >= num)
					{
						break;
					}
					num6 = (uint)(num5 + 1);
					num5++;
				}
			}
			SetActiveWindVolume(num4 > 0f);
		}

		private global::UTJ.SpringManager GetSpringManagerFromCharacterId(int characterId)
		{
			global::UnityEngine.Transform transform = FindCharacter(characterId);
			if (transform == null)
			{
				return null;
			}
			return transform.GetComponentInChildren<global::UTJ.SpringManager>();
		}

		private WindVolumeOneSelf GetWindVolumeProviderFromCharacterId(int characterId, global::UTJ.SpringManager springManager)
		{
			WindVolumeOneSelf windVolumeOneSelf;
			if (springManager == null)
			{
				windVolumeOneSelf = null;
			}
			else
			{
				if (_windVolumeProviderDictionary.TryGetValue(characterId, out var value))
				{
					windVolumeOneSelf = value;
				}
				else
				{
					windVolumeOneSelf = ((!springManager.gameObject.TryGetComponent<WindVolumeOneSelf>(out var component)) ? springManager.gameObject.AddComponent<WindVolumeOneSelf>() : component);
					_windVolumeProviderDictionary.Add(characterId, windVolumeOneSelf);
				}
				windVolumeOneSelf.SpringManager = springManager;
			}
			return windVolumeOneSelf;
		}

		private void UpdateWindVolumeParams(WindVolumeOneSelfClip windVolumeOneSelfClip, float totalWeight = 1f)
		{
			foreach (WindVolumeOneSelfClip.WindVolumeOneSelfClipParams windVolumeParams in windVolumeOneSelfClip.WindVolumeParamsList)
			{
				int characterId = windVolumeParams.CharacterId;
				global::UTJ.SpringManager springManagerFromCharacterId = GetSpringManagerFromCharacterId(characterId);
				WindVolumeOneSelf windVolumeProviderFromCharacterId = GetWindVolumeProviderFromCharacterId(characterId, springManagerFromCharacterId);
				if (!(windVolumeProviderFromCharacterId == null))
				{
					windVolumeProviderFromCharacterId.SpringManager = springManagerFromCharacterId;
					float weight = windVolumeParams.weight;
					float strength = windVolumeParams.strength;
					windVolumeProviderFromCharacterId.weight = weight * totalWeight;
					windVolumeProviderFromCharacterId.strength = strength * totalWeight;
					float amplitude = windVolumeParams.amplitude;
					float period = windVolumeParams.period;
					float spinPeriod = windVolumeParams.spinPeriod;
					float peakDistance = windVolumeParams.peakDistance;
					windVolumeProviderFromCharacterId.amplitude = amplitude;
					windVolumeProviderFromCharacterId.period = period;
					windVolumeProviderFromCharacterId.spinPeriod = spinPeriod;
					windVolumeProviderFromCharacterId.peakDistance = peakDistance;
					windVolumeProviderFromCharacterId.additionalWindAngle = windVolumeParams.additionalWindAngle;
					windVolumeProviderFromCharacterId.additionalWindStrength = windVolumeParams.additionalWindStrength * totalWeight;
					windVolumeProviderFromCharacterId.simulationFrameRate = windVolumeParams.simulationFrameRate;
				}
			}
		}

		private void SetActiveWindVolume(bool active)
		{
			global::UnityEngine.Timeline.TimelineClip[] clips = _clips;
			if (clips == null || clips.Length == 0)
			{
				return;
			}
			UnityEngine.Object asset = clips[0].asset;
			WindVolumeOneSelfClip windVolumeOneSelfClip = ((asset is null) ? null : (asset as WindVolumeOneSelfClip));
			if (windVolumeOneSelfClip == null)
			{
				return;
			}
			foreach (WindVolumeOneSelfClip.WindVolumeOneSelfClipParams windVolumeParams in windVolumeOneSelfClip.WindVolumeParamsList)
			{
				if (_windVolumeProviderDictionary.TryGetValue(windVolumeParams.CharacterId, out var value))
				{
					value.isActive = active;
				}
			}
		}

		private void RemoveWindVolumeProvider()
		{
			foreach (WindVolumeOneSelf value in _windVolumeProviderDictionary.Values)
			{
				if (!(value == null))
				{
					UnityEngine.Object.Destroy(value);
				}
			}
			_windVolumeProviderDictionary.Clear();
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableDestroy(playable);
			RemoveWindVolumeProvider();
		}

		private global::UnityEngine.Transform GetCharacterRoot()
		{
			return null;
		}

		private global::UnityEngine.Transform FindCharacter(int characterId)
		{
			if (_characterRoot == null)
			{
				_characterRoot = GetCharacterRoot();
			}
			if (_characterRoot == null)
			{
				return null;
			}
			string text = $"Character{characterId}";
			global::UnityEngine.Transform characterRoot = _characterRoot;
			for (int num = 0; num < characterRoot.childCount; num++)
			{
				global::UnityEngine.Transform child = _characterRoot.GetChild(num);
				global::UnityEngine.GameObject gameObject = child.gameObject;
				if (gameObject.activeSelf && gameObject.name == text)
				{
					return child;
				}
				characterRoot = _characterRoot;
			}
			return null;
		}
	}
}
