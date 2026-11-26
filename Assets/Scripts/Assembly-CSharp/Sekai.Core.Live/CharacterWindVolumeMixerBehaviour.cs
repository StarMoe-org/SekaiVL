using UTJ;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class CharacterWindVolumeMixerBehaviour : CharacterMixerBehaviour<CharacterWindVolumeClip>
	{
		private global::Sekai.Core.CharacterModel _characterModel;

		private global::UTJ.SpringManager _hipSpringManager;

		private global::UTJ.SpringManager _neckSpringManager;

		private global::UnityEngine.Timeline.TimelineClip[] _clips;

		private CharacterWindVolumeProvider _hipProvider;

		private CharacterWindVolumeProvider _neckProvider;

		public void Initialize(CharacterTrackAsset<CharacterWindVolumeClip>.State state, global::Sekai.Core.CharacterModel characterModel, global::UTJ.SpringManager hipSpringManager, global::UTJ.SpringManager neckSpringManager, global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			base.state = state;
			_characterModel = characterModel;
			_hipSpringManager = hipSpringManager;
			_neckSpringManager = neckSpringManager;
			_clips = clips;
			if (global::UnityEngine.Application.isPlaying)
			{
				_hipProvider = CreateProvider(_hipSpringManager);
				_neckProvider = CreateProvider(_neckSpringManager);
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (!global::UnityEngine.Application.isPlaying || _characterModel == null)
			{
				return;
			}
			global::UnityEngine.Timeline.TimelineClip[] clips = _clips;
			if (clips == null || clips.Length == 0)
			{
				return;
			}
			global::UnityEngine.Timeline.TimelineClip[] clips2;
			int num;
			float num2;
			if (_hipProvider == null)
			{
				if (_neckProvider == null)
				{
					return;
				}
				clips2 = _clips;
				num = 0;
				num2 = 0f;
			}
			else
			{
				clips2 = _clips;
				num = 0;
				num2 = 0f;
			}
			while (num < clips2.Length)
			{
				float inputWeight = playable.GetInputWeight(num);
				clips2 = _clips;
				num++;
				num2 += inputWeight;
			}
			bool activeProviders;
			if (!(num2 <= 0f))
			{
				ApplyBlendedParams(playable, num2);
				activeProviders = true;
			}
			else
			{
				activeProviders = false;
			}
			SetActiveProviders(activeProviders);
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableDestroy(playable);
			DestroyProvider(ref _hipProvider);
			DestroyProvider(ref _neckProvider);
		}

		private CharacterWindVolumeProvider CreateProvider(global::UTJ.SpringManager springManager)
		{
			CharacterWindVolumeProvider characterWindVolumeProvider;
			if (springManager == null)
			{
				characterWindVolumeProvider = null;
			}
			else
			{
				characterWindVolumeProvider = _characterModel.gameObject.AddComponent<CharacterWindVolumeProvider>();
				characterWindVolumeProvider.SetSpringManager(springManager);
				characterWindVolumeProvider.SetWindActive(active: false);
			}
			return characterWindVolumeProvider;
		}

		private void ApplyBlendedParams(global::UnityEngine.Playables.Playable playable, float totalWeight)
		{
			global::UnityEngine.Timeline.TimelineClip[] clips = _clips;
			long num = 0L;
			int num2 = 0;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			float num8 = 0f;
			float num9 = 0f;
			float num10 = 0f;
			float num11 = 0f;
			float num12 = 0f;
			while (num < clips.Length)
			{
				float inputWeight = playable.GetInputWeight(num2);
				if (!(inputWeight <= 0f))
				{
					global::UnityEngine.Object asset = _clips[(nint)num].asset;
					CharacterWindVolumeClip characterWindVolumeClip = ((asset is null || !(asset is CharacterWindVolumeClip)) ? null : (asset as CharacterWindVolumeClip));
					if (!(characterWindVolumeClip == null))
					{
						float weight = characterWindVolumeClip.Params.weight;
						float rootBoneInfluence = characterWindVolumeClip.Params.rootBoneInfluence;
						float strength = characterWindVolumeClip.Params.strength;
						float period = characterWindVolumeClip.Params.period;
						float spinPeriod = characterWindVolumeClip.Params.spinPeriod;
						float periodRandomness = characterWindVolumeClip.Params.periodRandomness;
						float amplitude = characterWindVolumeClip.Params.amplitude;
						float peakDistance = characterWindVolumeClip.Params.peakDistance;
						float additionalWindStrength = characterWindVolumeClip.Params.additionalWindStrength;
						float additionalWindAngle = characterWindVolumeClip.Params.additionalWindAngle;
						num3 += weight * inputWeight;
						num4 += rootBoneInfluence * inputWeight;
						num5 += strength * inputWeight;
						num6 += period * inputWeight;
						num7 += spinPeriod * inputWeight;
						num8 += periodRandomness * inputWeight;
						num9 += amplitude * inputWeight;
						num10 += peakDistance * inputWeight;
						num11 += additionalWindStrength * inputWeight;
						num12 += additionalWindAngle * inputWeight;
					}
				}
				clips = _clips;
				num++;
				num2++;
			}
			if (_hipProvider != null)
			{
				_hipProvider.windParams = new CharacterWindVolumeParams
				{
					weight = num3,
					rootBoneInfluence = num4 / totalWeight,
					strength = num5,
					period = num6 / totalWeight,
					spinPeriod = num7 / totalWeight,
					periodRandomness = num8 / totalWeight,
					amplitude = num9 / totalWeight,
					peakDistance = num10 / totalWeight,
					additionalWindStrength = num11,
					additionalWindAngle = num12 / totalWeight
				};
			}
			if (_neckProvider != null)
			{
				_neckProvider.windParams = new CharacterWindVolumeParams
				{
					weight = num3,
					rootBoneInfluence = num4 / totalWeight,
					strength = num5,
					period = num6 / totalWeight,
					spinPeriod = num7 / totalWeight,
					periodRandomness = num8 / totalWeight,
					amplitude = num9 / totalWeight,
					peakDistance = num10 / totalWeight,
					additionalWindStrength = num11,
					additionalWindAngle = num12 / totalWeight
				};
			}
		}

		private void SetActiveProviders(bool active)
		{
			if (_hipProvider != null)
			{
				_hipProvider.SetWindActive(active);
			}
			if (_neckProvider != null)
			{
				_neckProvider.SetWindActive(active);
			}
		}

		private void RemoveProviders()
		{
			DestroyProvider(ref _hipProvider);
			DestroyProvider(ref _neckProvider);
		}

		private void DestroyProvider(ref CharacterWindVolumeProvider provider)
		{
			if (!(provider == null))
			{
				global::UnityEngine.Object.Destroy(provider);
				provider = null;
			}
		}
	}
}
