using System;
using System.Diagnostics;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class LivePerformanceManager
	{
		private IState[] states;

		private IState currentState;

		private global::System.Threading.CancellationTokenSource timeEventCancellationTokenSource;

		private IPersistentEvent playingTimeEvent;

		private uint cheerId;

		private uint normalId;

		private global::System.Threading.CancellationTokenSource transitionStateCancellationTokenSource;

		public VirtualLiveController Controller { get; private set; }

		public MusicVideoManager MusicVideo { get; private set; }

		public MasterOfCeremonyManager MasterOfCeremonyManager { get; private set; }

		public MasterOfCeremonyTimelineManager MasterOfCeremonyTimelineManager { get; private set; }

		public bool IsTransitionState { get; set; }

		public bool EnableForward { get; set; } = true;

		public global::System.Action<int[]> OnChangeAppearanceCharacters { get; set; }

		public global::System.Action OnFinishLive { get; set; }

		public global::System.Action OnErrorLive { get; set; }

		public bool IsTimelineMC { get; private set; }

		public IState[] States => states;
		public IState CurrentState => currentState;
		public long TotalDurationMs => states != null ? states.CalculateLiveTime(VirtualLiveController.FadeOutTime) : 0L;

		public long GetStateStartTimeMs(int stateIndex)
		{
			if (states == null || stateIndex <= 0) return 0L;
			long acc = 0L;
			long fadeMs = (long)(VirtualLiveController.FadeOutTime * 1000f);
			for (int i = 0; i < stateIndex && i < states.Length; i++)
			{
				acc += states[i].Duration + fadeMs;
			}
			return acc;
		}

		/// <summary>
		/// Jump to a global time. A song that is already running is moved in place; every other state is torn
		/// down and rebuilt the same way a viewer joining late would build it.
		/// </summary>
		/// <param name="restartAudio">False while frame-stepping or dragging: the song audio is restarted later.</param>
		public void ForceSeekToGlobalTimeMs(long targetGlobalMs, bool restartAudio = true)
		{
			if (states == null || states.Length == 0) return;
			CancelTransition();
			CancelTimeEvent();
			int targetIdx = states.CalculateCurrentStateIndex(targetGlobalMs, VirtualLiveController.FadeOutTime);
			targetIdx = Math.Max(0, Math.Min(targetIdx, states.Length - 1));
			long stateTimeMs = Math.Max(0L, states.CalculateCurrentStateTime(targetGlobalMs, VirtualLiveController.FadeOutTime));

			if (currentState is LiveState live && live.Index == targetIdx)
			{
				live.SeekTo(stateTimeMs, restartAudio);
				live.FadeIn(0f);
				return;
			}

			IState previous = currentState;
			currentState = null;
			try
			{
				StopStateSound(previous);
				previous?.Uninit();
			}
			catch (global::System.Exception ex)
			{
				// A half-built state must not block leaving it.
				global::UnityEngine.Debug.LogException(ex);
			}
			IState next = states[targetIdx];
			if (previous == null || previous.Index != targetIdx)
			{
				PrepareStage(next);
			}
			next.Init(stateTimeMs, this);
			currentState = next;
			OnChangeAppearanceCharacters?.Invoke(next.LiveDate?.GetCharacterIds());
			next.FadeIn(0f);
			if (next is LiveState enteredLive)
			{
				enteredLive.CatchUp(stateTimeMs);
			}
			else
			{
				next.Execute(stateTimeMs);
			}
		}

		/// <summary>
		/// The stage as playing up to that part leaves it: new, then changed by every earlier song on it in turn (a part one
		/// song hides stays hidden through the next). What is on it now is from wherever the jump started.
		/// </summary>
		private void PrepareStage(IState next)
		{
			StageModelData stage = next.LiveDate?.StageModelData;
			if (stage == null)
			{
				return;
			}
			try
			{
				Controller.Stage.RenewStage(stage);
				for (int i = 0; i < next.Index; i++)
				{
					if (states[i] is LiveState song && song.StageId == next.StageId)
					{
						song.ShowStageEnd();
					}
				}
			}
			catch (global::System.Exception ex)
			{
				// The part itself can still be entered.
				global::UnityEngine.Debug.LogException(ex);
			}
		}

		/// <summary>
		/// Silence an MC that is left by a jump.
		/// Voices play on the shared voice player and Uninit only destroys the performers, so a running line
		/// kept talking over the new position.
		/// Uninit fades the MC BGM out over 0.25 s, which is meant for an MC ending into a song. After a jump the
		/// BGM of the new position waits for that fade (and a song would play under it), so it is cut here.
		/// </summary>
		private static void StopStateSound(IState state)
		{
			if (state is MCTimelineStateBase timelineMc)
			{
				timelineMc.StopAllVoices();
			}
			else if (state is MCState mc)
			{
				mc.StopAllVoices();
			}
			else
			{
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(0f);
		}

		public bool IsSameLiveState(long globalMs)
		{
			return currentState is LiveState && states.CalculateCurrentStateIndex(globalMs, VirtualLiveController.FadeOutTime) == currentState.Index;
		}

		/// <summary>Song position measured by the sound driver, when the running state is a song with audible audio.</summary>
		public bool TryGetAudioDriftSec(out double driftSec)
		{
			driftSec = 0.0;
			if (IsTransitionState && currentState != null && currentState.Index != states.CalculateCurrentStateIndex(GetCurrentLiveElapsedTime(), VirtualLiveController.FadeOutTime))
			{
				return false;
			}
			if (!(currentState is LiveState live) || !live.TryGetAudioTimeMs(out long audioMs))
			{
				return false;
			}
			long stateMs = GetCurrentLiveElapsedTime() - GetStateStartTimeMs(live.Index);
			if (stateMs < 0L || audioMs >= live.Duration)
			{
				return false;
			}
			driftSec = (audioMs - stateMs) / 1000.0;
			return true;
		}

		/// <summary>Restart the song audio at the current clock position (after stepping, dragging or a speed change).</summary>
		public void RestartSongAudio()
		{
			if (currentState is LiveState live)
			{
				live.RestartAudio(GetCurrentLiveElapsedTime() - GetStateStartTimeMs(live.Index));
			}
		}

		private void CancelTransition()
		{
			transitionStateCancellationTokenSource?.Cancel();
			transitionStateCancellationTokenSource = null;
			IsTransitionState = false;
		}

		private void CancelTimeEvent()
		{
			timeEventCancellationTokenSource?.Cancel();
			timeEventCancellationTokenSource = null;
			if (playingTimeEvent != null)
			{
				playingTimeEvent = null;
				Controller.Avatar?.FinishJumpTime();
				Controller.Avatar?.FinishActionTime();
				Controller.Avatar?.FinishPenlightTime();
			}
		}

		public void Setup(VirtualLiveController controller)
		{
			Controller = controller;
			MusicVideo = new MusicVideoManager();
			MusicVideo.Setup(controller, controller.transform);
			if (IsTimelineMC = controller.BootData.VirtualLiveDataList.Any((global::Sekai.BaseVirtualLiveData data) =>
			{
				if (data != null)
				{
					if (data is global::Sekai.MCTimelineData)
					{
						global::Sekai.MCTimelineData mCTimelineData = data as global::Sekai.MCTimelineData;
						return true;
					}
					bool flag = data is global::Sekai.VirtualMessageData;
					if (!flag)
					{
						return false;
					}
					global::Sekai.VirtualMessageData virtualMessageData = data as global::Sekai.VirtualMessageData;
					return flag;
				}
				return false;
			}))
			{
				MasterOfCeremonyTimelineManager = new MasterOfCeremonyTimelineManager();
				MasterOfCeremonyTimelineManager.Setup(controller, controller.transform);
			}
			MasterOfCeremonyManager = new MasterOfCeremonyManager();
			MasterOfCeremonyManager.Setup(controller, controller.transform);
			states = StateFactory.Create(controller.BootData);
		}

		public void Load()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(0.25f);
			MusicVideo.Load();
			if (MasterOfCeremonyManager == null)
			{
				throw new global::System.NullReferenceException();
			}
			Controller.Stage.UpdateGlobalIntensity(0f);
			IState[] array = states;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].PreLoad(num, this);
				array = states;
				num2 = (uint)(num + 1);
				num++;
			}
			cheerId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVirtualLiveSE("SE_GAYA_CHEER");
			normalId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVirtualLiveSE("SE_GAYA_NORMAL");
		}

		public void Unload()
		{
			CancelTransition();
			CancelTimeEvent();
			currentState?.Uninit(exit: true);
			currentState = null;
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(cheerId);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(normalId);
			MasterOfCeremonyManager.UnLoad();
		}

		public void StartLive()
		{
			global::System.Threading.CancellationTokenSource cancellationTokenSource = transitionStateCancellationTokenSource;
			IsTransitionState = true;
			cancellationTokenSource?.Cancel();
			transitionStateCancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			ChangeStateAsync(transitionStateCancellationTokenSource.Token).Forget();
		}

		public bool OnUpdate()
		{
			if (currentState != null)
			{
				if (!EnableForward)
				{
					return false;
				}
				CheckAndChangeState();
				int num = states.CalculateCurrentStateIndex(GetCurrentLiveElapsedTime(), VirtualLiveController.FadeOutTime);
				IState state = currentState;
				if (state != null)
				{
					if (state.Index != num)
					{
						// The original directors run on their own, so they keep playing through the fade-out.
						if (Controller.IsExternalClockDriven && IsTransitionState && (state is LiveState || state is MCTimelineStateBase))
						{
							state.Execute(GetCurrentLiveElapsedTime() - GetStateStartTimeMs(state.Index));
						}
						return true;
					}
					long timeMs = states.CalculateCurrentStateTime(GetCurrentLiveElapsedTime(), VirtualLiveController.FadeOutTime);
					IState state2 = currentState;
					if (state2 == null)
					{
						return true;
					}
					state2.Execute(timeMs);
					return true;
				}
				return true;
			}
			return false;
		}

		private void CheckAndChangeState()
		{
			int num = states.CalculateCurrentStateIndex(GetCurrentLiveElapsedTime(), VirtualLiveController.FadeOutTime);
			IState state = currentState;
			if (state != null && state.Index != num && !IsTransitionState)
			{
				global::System.Threading.CancellationTokenSource cancellationTokenSource = transitionStateCancellationTokenSource;
				IsTransitionState = true;
				cancellationTokenSource?.Cancel();
				transitionStateCancellationTokenSource = new global::System.Threading.CancellationTokenSource();
				ChangeStateAsync(transitionStateCancellationTokenSource.Token).Forget();
			}
		}

		private long GetCurrentLiveElapsedTime()
		{
			// The replay clock starts at 0 for the first state, so the server schedule offset does not apply.
			if (Controller.IsExternalClockDriven)
			{
				return Controller.CurrentLiveElapsedTime;
			}
			IState[] array = states;
			if (array.Length != 0)
			{
				IState state = array[0];
				if (state == null)
				{
					return Controller.CurrentLiveElapsedTime;
				}
				if (!(state is VirtualMessageState))
				{
					return Controller.CurrentLiveElapsedTime;
				}
				VirtualMessageState virtualMessageState = state as VirtualMessageState;
				return Controller.CurrentLiveElapsedTime - VirtualLiveConfig.StartTimeMsOffset;
			}
			return Controller.CurrentLiveElapsedTime;
		}

		public async global::Cysharp.Threading.Tasks.UniTask ChangeStateAsync(global::System.Threading.CancellationToken cancellationToken)
		{
			try
			{
				IState state = currentState;
				if (state != null)
				{
					state.FadeOut(VirtualLiveController.FadeOutTime);
					float fadeOutTime = VirtualLiveController.FadeOutTime;
					int millisecondsDelay;
					if (fadeOutTime * 1000f == float.PositiveInfinity)
					{
						millisecondsDelay = int.MinValue;
					}
					else
					{
						float num = fadeOutTime * 1000f;
						millisecondsDelay = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
					}
					await global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
					currentState?.Uninit();
				}
				int num2 = states.CalculateCurrentStateIndex(GetCurrentLiveElapsedTime(), VirtualLiveController.FadeOutTime);
				long timeMs = states.CalculateCurrentStateTime(GetCurrentLiveElapsedTime(), VirtualLiveController.FadeOutTime);
				IState[] array = states;
				if (!(num2 >= array.Length))
				{
					IState state2 = array[num2];
					if (state2 == null)
					{
						goto IL_05e2;
					}
					currentState = state2;
					currentState.Init(timeMs, this);
					int[] obj;
					if (currentState.LiveDate != null)
					{
						obj = currentState.LiveDate.GetCharacterIds();
					}
					else
					{
						IState[] array2 = states;
						obj = ((num2 + 1 >= array2.Length || array2[num2 + 1].LiveDate == null) ? null : states[num2 + 1].LiveDate.GetCharacterIds());
					}
					OnChangeAppearanceCharacters?.Invoke(obj);
					currentState.FadeIn(VirtualLiveController.FadeInTime);
					float fadeInTime = VirtualLiveController.FadeInTime;
					int millisecondsDelay2;
					if (fadeInTime * 1000f == float.PositiveInfinity)
					{
						millisecondsDelay2 = int.MinValue;
					}
					else
					{
						float num3 = fadeInTime * 1000f;
						millisecondsDelay2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
					}
					await global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay2, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
					goto end_IL_007c;
				}
				IL_05e2:
				currentState = null;
				OnFinishLive?.Invoke();
				return;
				end_IL_007c:;
			}
			catch (global::System.Exception ex)
			{
				if (this == null)
				{
					return;
				}
				if (ex != null)
				{
					bool flag = ex is global::System.OperationCanceledException;
					if (flag && flag)
					{
						return;
					}
				}
				global::CP.LogUtility.LogException(ex);
				OnErrorLive?.Invoke();
				return;
			}
			IsTransitionState = false;
		}

		public void TryChangeSekai(int currentIndex, float duration)
		{
			IState[] array = states;
			int num = array.Length;
			if (currentIndex + 1 < num)
			{
				if ((uint)currentIndex >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(currentIndex + 1) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				IState state = array[currentIndex];
				if (state == null)
				{
					throw new global::System.NullReferenceException();
				}
				IState state2 = array[currentIndex + 1];
				if (state.StageId.HasValue && state2.StageId.HasValue && state.StageId.Value != state2.StageId.Value)
				{
					uint num2 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVirtualLiveSE("SE_AREA_TRANSITION_SEKAI");
					Controller.FrontView?.Fade(new global::UnityEngine.Color
					{
						r = 1f,
						g = 1f,
						b = 1f,
						a = 1f
					}, duration);
				}
			}
		}

		public global::Sekai.LiveData GetLiveData(int musicId)
		{
			IState[] array = states;
			global::Sekai.LiveData result;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					IState state = array[(nint)num];
					global::Sekai.BaseVirtualLiveData liveDate = state.LiveDate;
					if (liveDate != null && liveDate is global::Sekai.LiveData)
					{
						global::Sekai.LiveData liveData = liveDate as global::Sekai.LiveData;
						global::Sekai.MasterVirtualLiveSetlist setlist = state.LiveDate.Setlist;
						if (((int?)setlist.musicId).HasValue && ((int?)setlist.musicId).GetValueOrDefault() == musicId)
						{
							global::Sekai.BaseVirtualLiveData liveDate2 = state.LiveDate;
							if (liveDate2 == null)
							{
								result = null;
								break;
							}
							bool flag = liveDate2 is global::Sekai.LiveData;
							if (!flag)
							{
								throw new global::System.InvalidCastException();
							}
							result = liveDate2 as global::Sekai.LiveData;
							if (!flag)
							{
								throw new global::System.InvalidCastException();
							}
							break;
						}
					}
					if (num2 + 1 < array.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					result = null;
					break;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		public void OnTriggerTimeEvent(IPersistentEvent timeEvent, float duration)
		{
			if (playingTimeEvent != null)
			{
				global::CP.LogUtility.LogError("TimeEventの重複実行はできません");
			}
			else
			{
				if (duration <= 0f)
				{
					return;
				}
				timeEventCancellationTokenSource = new global::System.Threading.CancellationTokenSource();
				global::System.Threading.CancellationToken token = timeEventCancellationTokenSource.Token;
				IPersistentEvent persistentEvent = timeEvent;
				TimeEventType timeEventType = TimeEventType.None;
				if (persistentEvent == null)
				{
					return;
				}
				TimeEventType timeEventType2;
				if (persistentEvent is JumpEvent)
				{
					Controller.Avatar.StartJumpTime(persistentEvent as JumpEvent);
					timeEventType2 = TimeEventType.Jump;
				}
				else if (persistentEvent is ActionTimeEvent)
				{
					Controller.Avatar.StartActionTime(persistentEvent as ActionTimeEvent);
					timeEventType2 = TimeEventType.Action;
				}
				else
				{
					if (!(persistentEvent is PenlightTimeEvent))
					{
						return;
					}
					Controller.Avatar.StartPenlightTime(persistentEvent as PenlightTimeEvent);
					timeEventType2 = TimeEventType.Penlight;
				}
				IPersistentEvent persistentEvent2 = timeEvent;
				timeEventType = timeEventType2;
				playingTimeEvent = persistentEvent2;
				int millisecondsDelay;
				if (duration * 1000f == float.PositiveInfinity)
				{
					millisecondsDelay = int.MinValue;
				}
				else
				{
					float num = duration * 1000f;
					millisecondsDelay = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
				}
				global::Cysharp.Threading.Tasks.UniTask.Delay(millisecondsDelay, ignoreTimeScale: false, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, token).ContinueWith(() =>
				{
					IPersistentEvent persistentEvent3 = timeEvent;
					if (persistentEvent3 != null)
					{
						if (persistentEvent3 is JumpEvent)
						{
							JumpEvent jumpEvent = persistentEvent3 as JumpEvent;
							Controller.Avatar.FinishJumpTime();
						}
						else if (persistentEvent3 is ActionTimeEvent)
						{
							ActionTimeEvent actionTimeEvent = persistentEvent3 as ActionTimeEvent;
							Controller.Avatar.FinishActionTime();
						}
						else if (persistentEvent3 is PenlightTimeEvent)
						{
							PenlightTimeEvent penlightTimeEvent = persistentEvent3 as PenlightTimeEvent;
							Controller.Avatar.FinishPenlightTime();
						}
					}
					playingTimeEvent = null;
				}).Forget();
			}
		}

		public void OnPause()
		{
			currentState?.Pause();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopVoiceAll(requreCallback: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PauseVirtualLive();
		}

		public void OnResume()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ResumeVirtualLive();
			if (currentState != null)
			{
				int num = states.CalculateCurrentStateIndex(GetCurrentLiveElapsedTime(), VirtualLiveController.FadeOutTime);
				if (currentState.Index == num)
				{
					long timeMs = states.CalculateCurrentStateTime(GetCurrentLiveElapsedTime(), VirtualLiveController.FadeOutTime);
					currentState?.Resume(timeMs);
				}
				else
				{
					currentState?.Skip();
					transitionStateCancellationTokenSource?.Cancel();
					IsTransitionState = false;
				}
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("BUILD_DEBUG")]
		[global::System.Diagnostics.ConditionalAttribute("BUILD_DEVELOP")]
		private void CheckLiveError()
		{
			global::Sekai.MasterVirtualLive masterVirtualLive = Controller.BootData.MasterVirtualLive;
			if (masterVirtualLive == null)
			{
				return;
			}
			global::Sekai.MasterVirtualLiveSchedule masterVirtualLiveSchedule = masterVirtualLive.virtualLiveSchedules.FirstOrDefault();
			global::Sekai.MasterVirtualLiveBeginnerSchedule masterVirtualLiveBeginnerSchedule = Controller.BootData.MasterVirtualLive.virtualLiveBeginnerSchedules.FirstOrDefault();
			if (masterVirtualLiveSchedule == null && masterVirtualLiveBeginnerSchedule == null)
			{
				return;
			}
			IState[] array = states;
			long num;
			long startAt;
			long num3;
			if (array.Length != 0)
			{
				IState state = array[0];
				if (state != null && state is VirtualMessageState)
				{
					VirtualMessageState virtualMessageState = state as VirtualMessageState;
					num = array.CalculateLiveTime(VirtualLiveController.FadeOutTime);
					if (masterVirtualLiveBeginnerSchedule == null)
					{
						startAt = masterVirtualLiveSchedule.startAt;
						num3 = masterVirtualLiveSchedule.endAt - startAt;
						goto IL_024e;
					}
					num3 = masterVirtualLiveBeginnerSchedule.FirstLiveEndTimeStamp - masterVirtualLiveBeginnerSchedule.FirstLiveStartTimeStamp;
					goto IL_024e;
				}
			}
			long num2 = array.CalculateLiveTime(VirtualLiveController.FadeOutTime);
			long openingTimeMs = VirtualLiveConfig.OpeningTimeMs;
			if (masterVirtualLiveBeginnerSchedule != null)
			{
				num = num2 - openingTimeMs;
				num3 = masterVirtualLiveBeginnerSchedule.FirstLiveEndTimeStamp - masterVirtualLiveBeginnerSchedule.FirstLiveStartTimeStamp;
			}
			else
			{
				num = num2 - openingTimeMs;
				startAt = masterVirtualLiveSchedule.startAt;
				num3 = masterVirtualLiveSchedule.endAt - startAt;
			}
			IL_024e:
			string text = (num3 / 60000L).ToString("00") + ":" + (num3 / 1000L % 60L).ToString("00");
			string text2 = (num / 60000L).ToString("00") + ":" + (num / 1000L % 60L).ToString("00");
			if (global::System.Math.Abs((float)(num3 - num)) >= 1000f)
			{
				global::CP.LogUtility.LogError("MasterScheduleの設定時間が正しくありません マスタ:" + text + " 実値:" + text2);
			}
			return;
		}
	}
}
