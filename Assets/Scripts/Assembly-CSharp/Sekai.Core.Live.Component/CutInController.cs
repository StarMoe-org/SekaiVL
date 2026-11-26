using System;
using System.Collections.Generic;
using System.Diagnostics;
using CP;
using Sekai.Rendering.Utility.System;
using UnityEngine;

namespace Sekai.Core.Live.Component
{
	[global::UnityEngine.ExecuteAlways]
	public class CutInController : global::UnityEngine.MonoBehaviour
	{
		private struct CutInTimeSpan
		{
			public double Start;

			public double End;

			public CutInTimeSpan(double start, double end)
			{
				this.Start = start;
				this.End = end;
			}

			public bool Contains(double x)
			{
				if (!(Start <= x))
				{
					return false;
				}
				return End > x;
			}
		}

		public enum PlayerType
		{
			Main,
			CutIn
		}

		private global::Sekai.Core.Live.IMusicVideo3DPlayer _mainPlayer;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.Live.IMusicVideo3DPlayer> _cutinPlayers = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.Live.IMusicVideo3DPlayer>();

		private global::Sekai.Core.Live.CutInClip _currentCutIn;

		private bool[] _isUseSubCameraArray;

		public static CutInController Instance { get; private set; }

		private bool IsRegisteredTimeline
		{
			get
			{
				if (_mainPlayer != null)
				{
					return _cutinPlayers.Count != 0;
				}
				return false;
			}
		}

		private void Awake()
		{
			Setup();
		}

		private void OnEnable()
		{
			Setup();
		}

		private void Setup()
		{
			Instance = this;
		}

		public void RegisterMainTimeline(global::Sekai.Core.Live.IMusicVideo3DPlayer player)
		{
			_mainPlayer = player;
		}

		public void RegisterCutinTimeline(int cutInOrder, global::Sekai.Core.Live.IMusicVideo3DPlayer player)
		{
			_cutinPlayers[cutInOrder] = player;
		}

		public void BeginCutIn(global::Sekai.Core.Live.CutInClip clip, double time)
		{
			SetTransition(new global::UnityEngine.Color
			{
				a = 1f
			}, 0f);
			if (!IsRegisteredTimeline)
			{
				return;
			}
			OnSuppressSpringBoneUpdate(PlayerType.CutIn, offscreenSimulate: false, clip.CutinIndex);
			_mainPlayer.UpdateCharacterState(global::Sekai.Core.CharacterModel.ModelState.Disable);
			_mainPlayer.SetNodeActive(active: false);
			if (_cutinPlayers.TryGetValue(clip.CutinIndex, out var value))
			{
				_currentCutIn = clip;
				value.SetNodeActive(active: true);
				value.UpdateCharacterState(global::Sekai.Core.CharacterModel.ModelState.Normal);
				if (Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.subCameraRenderTexture != null)
				{
					global::Sekai.Core.LiveMonitorManager instance = Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance;
					bool[] isUseSubCameraArray = _isUseSubCameraArray;
					int cutinIndex = clip.CutinIndex;
					int num = isUseSubCameraArray.Length;
					instance.isForceUseAnotherCutSubCamera = isUseSubCameraArray[cutinIndex];
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"CutInClip 配列外アクセス : CutIn Players Count = {_cutinPlayers.Count}");
			}
		}

		public void EndCutIn(double time)
		{
			SetTransition(new global::UnityEngine.Color
			{
				a = 1f
			}, 0f);
			if (IsRegisteredTimeline)
			{
				OnSuppressSpringBoneUpdate(PlayerType.Main, offscreenSimulate: false);
				_mainPlayer.SetNodeActive(active: true);
				_mainPlayer.UpdateCharacterState(global::Sekai.Core.CharacterModel.ModelState.Normal);
				global::Sekai.Core.Live.CutInClip currentCutIn = _currentCutIn;
				if (_cutinPlayers.TryGetValue(currentCutIn.CutinIndex, out var value))
				{
					value.UpdateCharacterState(global::Sekai.Core.CharacterModel.ModelState.Disable);
					value.SetNodeActive(active: false);
				}
				if (Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.subCameraRenderTexture != null)
				{
					Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance.isForceUseAnotherCutSubCamera = false;
				}
				_currentCutIn = null;
			}
		}

		public void OnSuppressSpringBoneUpdate(PlayerType playerType, bool offscreenSimulate, int id = -1)
		{
			global::Sekai.Core.Live.IMusicVideo3DPlayer musicVideo3DPlayer = playerType switch
			{
				PlayerType.Main => _mainPlayer, 
				PlayerType.CutIn => _cutinPlayers[id], 
				_ => throw new global::System.InvalidOperationException(), 
			};
			musicVideo3DPlayer.OnOffScreenSimulateUpdate(offscreenSimulate);
			if (offscreenSimulate)
			{
				musicVideo3DPlayer.UpdateCharacterState(global::Sekai.Core.CharacterModel.ModelState.Suppressing);
			}
		}

		public void OnUpdateCutIn(double globalTime, global::Sekai.Core.Live.CutInClip clip)
		{
			float entryTransitionInDuration = clip.EntryTransitionInDuration;
			float entryTransitionOutDuration = clip.EntryTransitionOutDuration;
			double start = clip.Start;
			double duration = clip.Duration;
			float exitTransitionInDuration = clip.ExitTransitionInDuration;
			float exitTransitionOutDuration = clip.ExitTransitionOutDuration;
			float r;
			float g;
			float b;
			float a;
			double num;
			if (globalTime - start >= (double)(-entryTransitionInDuration) && globalTime - start < 0.0)
			{
				r = clip.EntryTransitionColor.r;
				g = clip.EntryTransitionColor.g;
				b = clip.EntryTransitionColor.b;
				a = clip.EntryTransitionColor.a;
				num = (globalTime - start - (double)(-entryTransitionInDuration)) / (0.0 - (double)(-entryTransitionInDuration)) + 0.0;
			}
			else if (globalTime - start >= 0.0 && globalTime - start < (double)entryTransitionOutDuration)
			{
				r = clip.EntryTransitionColor.r;
				g = clip.EntryTransitionColor.g;
				b = clip.EntryTransitionColor.b;
				a = clip.EntryTransitionColor.a;
				num = 1.0 - (globalTime - start) / (double)entryTransitionOutDuration;
			}
			else if (duration - (double)exitTransitionInDuration <= globalTime - start && duration > globalTime - start)
			{
				r = clip.ExitTransitionColor.r;
				g = clip.ExitTransitionColor.g;
				b = clip.ExitTransitionColor.b;
				a = clip.ExitTransitionColor.a;
				num = (globalTime - start - (duration - (double)exitTransitionInDuration)) / (duration - (duration - (double)exitTransitionInDuration)) + 0.0;
			}
			else if (duration <= globalTime - start)
			{
				if (!(duration + (double)exitTransitionOutDuration > globalTime - start))
				{
					r = 0f;
					g = 0f;
					b = 0f;
					a = 1f;
					num = 0.0;
				}
				else
				{
					r = clip.ExitTransitionColor.r;
					g = clip.ExitTransitionColor.g;
					b = clip.ExitTransitionColor.b;
					a = clip.ExitTransitionColor.a;
					num = 1.0 - (globalTime - start - duration) / (duration + (double)exitTransitionOutDuration - duration);
				}
			}
			else
			{
				r = 0f;
				g = 0f;
				b = 0f;
				a = 1f;
				num = 0.0;
			}
			SetTransition(new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			}, (float)num);
		}

		[global::System.Diagnostics.ConditionalAttribute("PROJECT_3D")]
		public void ClearTransitionColor()
		{
		}

		private double Remap(double x, double a, double b, double c, double d)
		{
			return (x - a) / (b - a) * (d - c) + c;
		}

		private void SetTransition(global::UnityEngine.Color color, float alpha)
		{
		}

		public void SetIsUseSubCameraArray(bool[] isUseArray)
		{
			_isUseSubCameraArray = isUseArray;
		}
	}
}
