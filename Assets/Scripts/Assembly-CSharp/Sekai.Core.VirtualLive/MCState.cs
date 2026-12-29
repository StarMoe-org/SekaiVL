using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class MCState : StateBase, IState
	{
		private global::Sekai.MCData mcData;

		private BaseEvent[] eventArray;

		public int startMCIndex { get; set; }

		public int? StageId { get; private set; }

		public global::Sekai.BaseVirtualLiveData LiveDate => mcData;

		public MCState(global::Sekai.MCData data)
		{
			mcData = data;
			int id = mcData.StageModelData.StageInfo.Id;
			int? num = null;
			StageId = id;
		}

		public override void PreLoad(int index, LivePerformanceManager manager)
		{
			base.PreLoad(index, manager);
			eventArray = mcData.MasterOfCeremonyData.GetEventArray();
			long duration = eventArray.Max((BaseEvent x) =>
			{
				float time = x.Time;
				float duration2 = x.Duration;
				long result;
				if ((time + duration2) * 1000f == float.PositiveInfinity)
				{
					result = long.MinValue;
				}
				else
				{
					float num = (time + duration2) * 1000f;
					result = ((num != num) ? 0L : ((!(num < 9.223372E+18f)) ? long.MaxValue : ((num > -9.223372E+18f) ? ((long)num) : long.MinValue)));
				}
				return result;
			});
			global::Sekai.MCData mCData = mcData;
			Duration = duration;
			string id = mCData.MasterOfCeremonyData.Id;
			string virtualLivePerformerVoiceBundleName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerVoiceBundleName((id != null) ? id : "");
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(virtualLivePerformerVoiceBundleName))
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(virtualLivePerformerVoiceBundleName);
			}
			string virtualLivePerformerSeBundleName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerSeBundleName("mc_common");
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(virtualLivePerformerSeBundleName))
			{
				bool flag2 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(virtualLivePerformerSeBundleName);
			}
			foreach (BGMEvent item in eventArray.OfType<BGMEvent>())
			{
				string virtualLivePerformerBGMBundleName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerBGMBundleName(item.BGMKey);
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(virtualLivePerformerBGMBundleName))
				{
					bool flag3 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(virtualLivePerformerBGMBundleName);
				}
			}
			controller.Avatar?.UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_normal_buzz, 0f, 0f);
			controller.Avatar?.UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_normal_clap, 0f, 0f);
			controller.Avatar?.UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_cheer_buzz, 0f, 0f);
			controller.Avatar?.UpdateVirtualLiveAisac(global::Sekai.AisacKey.gaya_cheer_clap, 0f, 0f);
		}

		public void Init(long timeMs, LivePerformanceManager livePerformanceManager)
		{
			// The game enters an MC once; here it can be a second visit, whose events start over (or nobody would come on).
			startMCIndex = 0;
			controller.Stage.Reset();
			controller.VlResource.LoadStateCharacter(mcData.Character3dIds, isMcState: true);
			StageObject stageObject = controller.Stage.SpawnStage(mcData.StageModelData, livePerformanceManager, null, useMcExtension: true);
			VirtualLiveController virtualLiveController = controller;
			StageModelData stageModelData = mcData.StageModelData;
			virtualLiveController.Avatar?.RelayoutStage(stageModelData.StageInfo.Id);
			manager.MasterOfCeremonyManager.Load();
		}

		public void FadeIn(float duration)
		{
			controller.Stage.UpdateGlobalIntensity(1f, duration);
			controller.Stage.UpdateStageGrowLight(1f, duration);
			controller.FrontView?.Fade(new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f
			}, duration);
		}

		public void FadeOut(float duration)
		{
			controller.Stage.UpdateGlobalIntensity(0f, duration);
			manager.TryChangeSekai(Index, duration);
		}

		public void Execute(long timeMs)
		{
			ExecutePerformance(timeMs);
		}

		public long GetEventTimeMs(int sequenceId)
		{
			float time = eventArray.First((BaseEvent x) => x.Id == sequenceId).Time;
			long result;
			if (time == float.PositiveInfinity)
			{
				result = 0L;
			}
			else
			{
				float num = time;
				result = ((num != num) ? 0L : ((!(num < 9.223372E+18f)) ? long.MaxValue : ((num > -9.223372E+18f) ? ((long)num) : long.MinValue))) * 1000L;
			}
			return result;
		}

		public bool ExistsEvent(int sequenceId)
		{
			return eventArray.Any((BaseEvent x) => x.Id == sequenceId);
		}

		public int GetEventIdx(int sequenceId)
		{
			return global::System.Array.IndexOf(eventArray, eventArray.First((BaseEvent x) => x.Id == sequenceId));
		}

		private void ExecutePerformance(long timeMs)
		{
			BaseEvent[] array = eventArray;
			int num = startMCIndex;
			int num2 = num;
			while (true)
			{
				int num3 = array.Length;
				if (num >= num3)
				{
					break;
				}
				if ((uint)num >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				BaseEvent baseEvent = array[num2];
				float time = baseEvent.Time;
				if ((float)timeMs / 1000f - time < 0f)
				{
					break;
				}
				startMCIndex++;
				if (baseEvent is CharacterSpawnEvent)
				{
					ExecuteCharacterSpawnEvent(baseEvent as CharacterSpawnEvent, (float)timeMs / 1000f - time);
				}
				else if (baseEvent is CharacterUnspawnEvent)
				{
					ExecuteCharacterUnspawnEvent(baseEvent as CharacterUnspawnEvent, (float)timeMs / 1000f - time);
				}
				else if (baseEvent is CharacterMotionEvent)
				{
					ExecuteCharacterMotionEvent(baseEvent as CharacterMotionEvent, (float)timeMs / 1000f - time);
				}
				else if (baseEvent is CharacterRotateEvent)
				{
					ExecuteCharacterRotateEvent(baseEvent as CharacterRotateEvent, (float)timeMs / 1000f - time);
				}
				else if (baseEvent is CharacterMoveEvent)
				{
					ExecuteCharacterMoveEvent(baseEvent as CharacterMoveEvent, (float)timeMs / 1000f - time);
				}
				else if (baseEvent is CharacterTalkEvent)
				{
					ExecuteCharacterTalkEvent(baseEvent as CharacterTalkEvent, (float)timeMs / 1000f - time);
				}
				else if (baseEvent is LightEvent)
				{
					ExecuteLightEvent(baseEvent as LightEvent, (float)timeMs / 1000f - time);
				}
				else if (baseEvent is EffectMCEvent)
				{
					ExecuteEffectEvent(baseEvent as EffectMCEvent, (float)timeMs / 1000f - time);
				}
				else
				{
					bool flag = baseEvent is CharacterIntaractionEvent;
					if (!flag || !flag)
					{
						if (baseEvent is SoundEvent)
						{
							ExecuteSoundEffectEvent(baseEvent as SoundEvent, (float)timeMs / 1000f - time);
						}
						else if (baseEvent is BGMEvent)
						{
							ExecuteBgmEvent(baseEvent as BGMEvent, (float)timeMs / 1000f - time);
						}
						else if (baseEvent is AudienceEvent)
						{
							ExecuteAudienceEvent(baseEvent as AudienceEvent);
						}
						else if (baseEvent is StageObjectSpawnEvent)
						{
							ExecuteStageObjectSpawnEvent(baseEvent as StageObjectSpawnEvent);
						}
						else if (baseEvent is GlobalSpotlightEvent)
						{
							ExecuteGlobalSpotlightEvent(baseEvent as GlobalSpotlightEvent, (float)timeMs / 1000f - time);
						}
						else if (baseEvent is AisacEvent)
						{
							ExecuteAisacEvent(baseEvent as AisacEvent, (float)timeMs / 1000f - time);
						}
						else if (baseEvent is ScreenFadeEvent)
						{
							ExecuteScreenFadeEvent(baseEvent as ScreenFadeEvent, (float)timeMs / 1000f - time);
						}
						else if (baseEvent is StartLookAtByPosEvent)
						{
							ExecuteStartLookAtByPosEvent(baseEvent as StartLookAtByPosEvent, (float)timeMs / 1000f - time);
						}
						else if (baseEvent is StartLookAtByAngleEvent)
						{
							ExecuteStartLookAtByAngleEvent(baseEvent as StartLookAtByAngleEvent, (float)timeMs / 1000f - time);
						}
						else if (baseEvent is StartLookAtByCharaEvent)
						{
							ExecuteStartLookAtByCharaEvent(baseEvent as StartLookAtByCharaEvent, (float)timeMs / 1000f - time);
						}
						else if (baseEvent is StartLookAtByPlayerEvent)
						{
							ExecuteStartLookAtByPlayerEvent(baseEvent as StartLookAtByPlayerEvent, (float)timeMs / 1000f - time);
						}
						else if (baseEvent is StopLookAtEvent)
						{
							ExecuteStopLookAtEvent(baseEvent as StopLookAtEvent, (float)timeMs / 1000f - time);
						}
					}
				}
				array = eventArray;
				num++;
				num2++;
			}
		}

		private void ExecuteCharacterSpawnEvent(CharacterSpawnEvent characterSpawnEvent, float offset)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			global::System.Collections.Generic.List<string> list2 = new global::System.Collections.Generic.List<string>();
			global::System.Collections.Generic.List<string> list3 = new global::System.Collections.Generic.List<string>();
			eventArray = mcData.MasterOfCeremonyData.GetEventArray();
			foreach (CharacterMotionEvent item in eventArray.OfType<CharacterMotionEvent>())
			{
				if (item.Character3dId == characterSpawnEvent.Character3dId)
				{
					list.Add(item.MotionKey);
					list2.Add(item.FaicialKey);
				}
			}
			foreach (CharacterMoveEvent item2 in eventArray.OfType<CharacterMoveEvent>())
			{
				if (item2.Character3dId == characterSpawnEvent.Character3dId)
				{
					list.Add(item2.MotionKey);
					list.Add(item2.MoveKey);
				}
			}
			foreach (CharacterRotateEvent item3 in eventArray.OfType<CharacterRotateEvent>())
			{
				if (item3.Character3dId == characterSpawnEvent.Character3dId)
				{
					list3.Add(item3.RotationKey);
				}
			}
			list.Add(characterSpawnEvent.MotionKey);
			list2.Add(characterSpawnEvent.FaicialKey);
			manager.MasterOfCeremonyManager.SpawnCharacter(characterSpawnEvent, list, list2, list3, offset);
		}

		private void ExecuteCharacterUnspawnEvent(CharacterUnspawnEvent characterUnspawnEvent, float offset)
		{
			manager.MasterOfCeremonyManager.UnspawnCharacter(characterUnspawnEvent, offset);
		}

		private void ExecuteCharacterMotionEvent(CharacterMotionEvent characterMotionEvent, float offset)
		{
			manager.MasterOfCeremonyManager.MotionCharacter(characterMotionEvent, offset);
		}

		private void ExecuteCharacterRotateEvent(CharacterRotateEvent characterRotateEvent, float offset)
		{
			manager.MasterOfCeremonyManager.RotateCharacter(characterRotateEvent, offset);
		}

		private void ExecuteCharacterMoveEvent(CharacterMoveEvent characterMoveEvent, float offset)
		{
			manager.MasterOfCeremonyManager.MoveCharacter(characterMoveEvent, offset);
		}

		private void ExecuteCharacterTalkEvent(CharacterTalkEvent characterTalkEvent, float offset)
		{
			manager.MasterOfCeremonyManager.TalkCharacter(characterTalkEvent, offset);
		}

		private void ExecuteLightEvent(LightEvent lightEvent, float offset)
		{
			MasterOfCeremonyManager masterOfCeremonyManager = manager.MasterOfCeremonyManager;
			if (lightEvent.Target != LightEvent.TargetLight.Stage)
			{
				masterOfCeremonyManager.UpdateCharacterLight(lightEvent, offset);
			}
			else
			{
				masterOfCeremonyManager.UpdateStageLight(lightEvent, offset);
			}
		}

		private void ExecuteSoundEffectEvent(SoundEvent soundEvent, float offset)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVirtualLiveSEOneShot(soundEvent.SoundKey, offset);
		}

		private void ExecuteBgmEvent(BGMEvent bgmEvent, float offset)
		{
			BGMEvent.BGMPlayState play = bgmEvent.Play;
			float duration = bgmEvent.Duration;
			switch (play)
			{
			case BGMEvent.BGMPlayState.ON:
			{
				bool isPlayingBGM = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsPlayingBGM;
				global::Sekai.SoundManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				if (isPlayingBGM)
				{
					global::Sekai.SoundManager soundManager = instance2;
					float num5 = 0.25f;
					float num6 = duration;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					soundManager.StopBGM((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 > num5)) ? num5 : num6))))));
					instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
					if (instance2 is null)
					{
						throw new global::System.NullReferenceException();
					}
					string bGMKey = bgmEvent.BGMKey;
					global::Sekai.SoundManager soundManager2 = instance2;
					string cueName = bGMKey;
					float num9 = 0.25f;
					float num10 = duration;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					soundManager2.PlayBGM(cueName, (num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 > num9)) ? num9 : num10))))));
				}
				else
				{
					string bGMKey = bgmEvent.BGMKey;
					global::Sekai.SoundManager soundManager3 = instance2;
					string cueName2 = bGMKey;
					float num13 = 0.25f;
					float num14 = duration;
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					soundManager3.PlayBGM(cueName2, (num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 > num13)) ? num13 : num14))))));
				}
				break;
			}
			case BGMEvent.BGMPlayState.OFF:
			{
				global::Sekai.SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				float num = 0.25f;
				float num2 = duration;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				instance.StopBGM((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 & num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 > num)) ? num : num2))))));
				break;
			}
			}
		}

		private void ExecuteAudienceEvent(AudienceEvent audienceEvent)
		{
			if (audienceEvent.MotionId != 0)
			{
				global::Sekai.MasterAvatarMotion masterAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(audienceEvent.MotionId);
				if (masterAvatarMotion != null)
				{
					controller.Avatar?.ChangeOtherAvatarMotion(masterAvatarMotion);
				}
			}
		}

		private void ExecuteStageObjectSpawnEvent(StageObjectSpawnEvent stageObjectSpawnEvent)
		{
			manager.MasterOfCeremonyManager.SpawnStageObject(stageObjectSpawnEvent);
		}

		private void ExecuteGlobalSpotlightEvent(GlobalSpotlightEvent globalSpotlightEvent, float offset)
		{
			manager.MasterOfCeremonyManager.UpdateGlobalSpotlight(globalSpotlightEvent, offset);
		}

		private void ExecuteAisacEvent(AisacEvent aisacEvent, float offset)
		{
			controller.Avatar?.UpdateVirtualLiveAisac(aisacEvent.AisacKey, aisacEvent.Volume, aisacEvent.Duration);
		}

		private void ExecuteScreenFadeEvent(ScreenFadeEvent screenFadeEvent, float offset)
		{
			controller.FrontView?.Fade(screenFadeEvent.Color, screenFadeEvent.Duration, offset);
		}

		private void ExecuteStartLookAtByPosEvent(StartLookAtByPosEvent eventData, float offset)
		{
			manager.MasterOfCeremonyManager.StartLookAtByPos(eventData, offset);
		}

		private void ExecuteStartLookAtByAngleEvent(StartLookAtByAngleEvent eventData, float offset)
		{
			manager.MasterOfCeremonyManager.StartLookAtByAngle(eventData, offset);
		}

		private void ExecuteStartLookAtByCharaEvent(StartLookAtByCharaEvent eventData, float offset)
		{
			manager.MasterOfCeremonyManager.StartLookAtByChara(eventData, offset);
		}

		private void ExecuteStartLookAtByPlayerEvent(StartLookAtByPlayerEvent eventData, float offset)
		{
			manager.MasterOfCeremonyManager.StartLookAtByPlayer(eventData, offset);
		}

		private void ExecuteStopLookAtEvent(StopLookAtEvent eventData, float offset)
		{
			manager.MasterOfCeremonyManager.StopLookAt(eventData, offset);
		}

		private void ExecuteEffectEvent(EffectMCEvent effectMcEvent, float offset)
		{
			manager.MasterOfCeremonyManager.SpawnEffect(effectMcEvent, offset);
		}

		public void Uninit(bool exit = false)
		{
			controller.Stage.Reset();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(0.25f);
			manager.MasterOfCeremonyManager.UnLoad();
			controller.VlResource.UnloadCharacter();
			global::UnityEngine.AsyncOperation asyncOperation = global::UnityEngine.Resources.UnloadUnusedAssets();
			controller.Avatar?.FarAvatarGroup?.ResetPenlightVisibleOverride();
			controller.Stage.GlobalSpotLight.Reset();
		}

		public void Pause()
		{
		}

		public void Resume(long timeMs)
		{
		}

		public void Skip()
		{
		}

		public void StopAllVoices()
		{
			manager.MasterOfCeremonyManager.StopAllVoices();
		}
	}
}
