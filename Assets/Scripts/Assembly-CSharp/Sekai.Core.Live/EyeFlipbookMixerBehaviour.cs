using System;
using Sekai.Scripts.Live.Character;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

namespace Sekai.Core.Live
{
	public class EyeFlipbookMixerBehaviour : CharacterMixerBehaviour<EyeFlipbookClip>
	{
		private EyeFlipbookTrack _track;

		private float _clipLocalTime;

		private EyeFlipbookClip _cachedClip;

		private global::UnityEngine.Vector3 _sheetValue;

		private int _totalFrames;

		private ITimelineCharacterModel characterModel
		{
			get
			{
				if (_track == null)
				{
					return null;
				}
				return _track.GetBindingCharacter();
			}
		}

		private global::Sekai.Scripts.Live.Character.CharacterEyeMaterialController TryGetMaterialController()
		{
			if (characterModel != null)
			{
				return global::Sekai.Scripts.Live.Character.CharacterEyeMaterialController.GetController(characterModel);
			}
			return null;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			_clipLocalTime = 0f;
			if (playable.GetInputCount() >= 1)
			{
				int num = 0;
				float num2 = 0f;
				while (true)
				{
					float inputWeight = playable.GetInputWeight(num);
					if (inputWeight > num2)
					{
						_clipLocalTime = (float)playable.GetInput(num).GetTime();
						num2 = inputWeight;
					}
					if (num + 1 >= playable.GetInputCount())
					{
						break;
					}
					num++;
				}
				base.ProcessFrame(playable, info, playerData);
			}
			else
			{
				base.ProcessFrame(playable, info, playerData);
			}
		}

		public override void EnableProcess()
		{
			global::Sekai.Scripts.Live.Character.CharacterEyeMaterialController characterEyeMaterialController = TryGetMaterialController();
			if (characterEyeMaterialController == null)
			{
				return;
			}
			EyeFlipbookClip clip = state.Clip;
			if (!(clip == null) && !(clip.EyeFlipbookTex == null))
			{
				if (clip != _cachedClip)
				{
					_cachedClip = clip;
					int columns = clip.Columns;
					int rows = clip.Rows;
					_totalFrames = ((columns <= 1) ? 1 : columns) * ((rows <= 1) ? 1 : rows);
					_sheetValue = new global::UnityEngine.Vector3
					{
						x = 1f / (float)((columns <= 1) ? 1 : columns),
						y = 1f / (float)((rows <= 1) ? 1 : rows),
						z = ((columns <= 1) ? 1 : columns) * ((rows <= 1) ? 1 : rows)
					};
				}
				characterEyeMaterialController.ApplyEyeFlipbook(offsetX: clip.OffsetX, offsetY: clip.OffsetY, clipLocalTime: _clipLocalTime, fps: clip.Fps, totalFrames: _totalFrames, sheetValue: _sheetValue, eyeFlipbookTex: clip.EyeFlipbookTex);
			}
		}

		public override void DisableProcess()
		{
			TryGetMaterialController()?.DisableEyeFlipbook();
		}

		public void Initialize(CharacterTrackAsset<EyeFlipbookClip>.State state, EyeFlipbookTrack track)
		{
			_track = track;
			base.state = state;
			global::System.Delegate obj = global::System.Delegate.Combine(enableProcessAction, new global::UnityEngine.Events.UnityAction(EnableProcess));
			if (obj is not null)
			{
				if (!(obj is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
				enableProcessAction = obj as global::UnityEngine.Events.UnityAction;
				if (!(obj is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				enableProcessAction = null;
			}
			global::System.Delegate obj2 = global::System.Delegate.Combine(disableProcessAction, new global::UnityEngine.Events.UnityAction(DisableProcess));
			if (obj2 is not null)
			{
				if (!(obj2 is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
				disableProcessAction = obj2 as global::UnityEngine.Events.UnityAction;
				if (!(obj2 is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				disableProcessAction = null;
			}
		}
	}
}
