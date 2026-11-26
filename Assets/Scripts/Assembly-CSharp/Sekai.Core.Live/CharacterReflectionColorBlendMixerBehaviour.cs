using System;
using System.Collections.Generic;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Events;

namespace Sekai.Core.Live
{
	public class CharacterReflectionColorBlendMixerBehaviour : CharacterMixerBehaviour<CharacterReflectionColorBlendClip>
	{
		private global::Sekai.Core.CharacterModel[] _targetCharacterModelArray;

		private global::Sekai.Core.MusicItemModel[] _targetMusicItemModelArray;

		private ReflectionBlendMode _beforeBlendMode;

		private global::UnityEngine.Color _beforeColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		private bool _isReset;

		public void Initialize(CharacterTrackAsset<CharacterReflectionColorBlendClip>.State state, global::System.Collections.Generic.List<global::Sekai.Core.CharacterModel> characterModelList, global::System.Collections.Generic.List<global::Sekai.Core.MusicItemModel> musicItemModelList)
		{
			base.state = state;
			_targetCharacterModelArray = characterModelList.ToArray();
			_targetMusicItemModelArray = musicItemModelList.ToArray();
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

		public override void EnableProcess()
		{
			if (_targetCharacterModelArray.IsNullOrEmpty() && _targetMusicItemModelArray.IsNullOrEmpty())
			{
				return;
			}
			CharacterReflectionColorBlendClip clip = state.Clip;
			ReflectionBlendMode blendMode = clip.BlendMode;
			ReflectionBlendMode beforeBlendMode = _beforeBlendMode;
			float r = clip.BlendColor.r;
			global::UnityEngine.Color blendColor = clip.BlendColor;
			float g = clip.BlendColor.g;
			float b = clip.BlendColor.b;
			float a = clip.BlendColor.a;
			if (beforeBlendMode == blendMode)
			{
				float r2 = _beforeColor.r;
				float g2 = _beforeColor.g;
				float b2 = _beforeColor.b;
				float a2 = _beforeColor.a;
				if ((a2 - a) * (a2 - a) + ((b2 - b) * (b2 - b) + ((r2 - r) * (r2 - r) + (g2 - g) * (g2 - g))) < 9.9999994E-11f)
				{
					return;
				}
			}
			if (!_targetCharacterModelArray.IsNullOrEmpty())
			{
				global::Sekai.Core.CharacterModel[] targetCharacterModelArray = _targetCharacterModelArray;
				int num = 0;
				long num2 = 0L;
				while (num < targetCharacterModelArray.Length)
				{
					targetCharacterModelArray[(nint)num2].UpdateReflectionColorBlend(blendMode, blendColor);
					targetCharacterModelArray = _targetCharacterModelArray;
					num++;
					num2++;
				}
			}
			if (!_targetMusicItemModelArray.IsNullOrEmpty())
			{
				global::Sekai.Core.MusicItemModel[] targetMusicItemModelArray = _targetMusicItemModelArray;
				int num3 = 0;
				long num4 = 0L;
				while (num3 < targetMusicItemModelArray.Length)
				{
					targetMusicItemModelArray[(nint)num4].UpdateReflectionColorBlend(blendMode, blendColor);
					targetMusicItemModelArray = _targetMusicItemModelArray;
					num3++;
					num4++;
				}
				_beforeBlendMode = blendMode;
				_beforeColor = blendColor;
				_isReset = false;
			}
			else
			{
				_beforeBlendMode = blendMode;
				_beforeColor = blendColor;
				_isReset = false;
			}
		}

		public override void DisableProcess()
		{
			if ((_targetCharacterModelArray.IsNullOrEmpty() && _targetMusicItemModelArray.IsNullOrEmpty()) || _isReset)
			{
				return;
			}
			if (!_targetCharacterModelArray.IsNullOrEmpty())
			{
				global::Sekai.Core.CharacterModel[] targetCharacterModelArray = _targetCharacterModelArray;
				int num = 0;
				long num2 = 0L;
				while (num < targetCharacterModelArray.Length)
				{
					targetCharacterModelArray[(nint)num2].UpdateReflectionColorBlend(ReflectionBlendMode.None, new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					});
					targetCharacterModelArray = _targetCharacterModelArray;
					num++;
					num2++;
				}
			}
			if (!_targetMusicItemModelArray.IsNullOrEmpty())
			{
				global::Sekai.Core.MusicItemModel[] targetMusicItemModelArray = _targetMusicItemModelArray;
				int num3 = 0;
				long num4 = 0L;
				while (num3 < targetMusicItemModelArray.Length)
				{
					targetMusicItemModelArray[(nint)num4].UpdateReflectionColorBlend(ReflectionBlendMode.None, new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					});
					targetMusicItemModelArray = _targetMusicItemModelArray;
					num3++;
					num4++;
				}
				_beforeBlendMode = ReflectionBlendMode.None;
				_beforeColor = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				};
				_isReset = true;
			}
			else
			{
				_beforeBlendMode = ReflectionBlendMode.None;
				_beforeColor = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				};
				_isReset = true;
			}
		}
	}
}
