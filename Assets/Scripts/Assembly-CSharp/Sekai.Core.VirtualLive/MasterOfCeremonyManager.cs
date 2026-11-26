using System;
using System.Collections.Generic;
using CP;
using DG.Tweening;
using Sekai.Core.Model;
using Sekai.VirtualLive;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class MasterOfCeremonyManager
	{
		private static readonly int MaxCharacterCount = 6;

		private VirtualLiveController controller;

		private global::UnityEngine.Transform root;

		private int?[] spawnCharacterIds = new int?[MaxCharacterCount];

		private PerformerModel[] spawnCharacters = new PerformerModel[MaxCharacterCount];

		private global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.PerformerModel> disposingCharacters = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.PerformerModel>(MaxCharacterCount);

		private global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData virtualLivePerformerBundleBuildData;

		public void Setup(VirtualLiveController controller, global::UnityEngine.Transform parent)
		{
			this.controller = controller;
			root = new global::UnityEngine.GameObject("McRoot").transform;
			root.SetParent(parent, worldPositionStays: false);
			virtualLivePerformerBundleBuildData = global::UnityEngine.Resources.Load<global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData>("VirtualLive/Config/VirtualLivePerformerBundleBuildData");
			virtualLivePerformerBundleBuildData.Initialize();
		}

		public void Load()
		{
		}

		public void UnLoad()
		{
			controller.Stage.UnspawnCharacters();
			for (long num = 0L; num < MaxCharacterCount; num++)
			{
				if (spawnCharacters[(nint)num] != null)
				{
					UnityEngine.Object.Destroy(spawnCharacters[(nint)num].gameObject);
				}
				spawnCharacterIds[(nint)num] = null;
				spawnCharacters[(nint)num] = null;
			}
			foreach (PerformerModel disposingCharacter in disposingCharacters)
			{
				if (!(disposingCharacter == null))
				{
					UnityEngine.Object.Destroy(disposingCharacter.gameObject);
				}
			}
			global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.PerformerModel> list = disposingCharacters;
			int count = list.Count;
			list.Clear();
			controller.Stage.UnspawnStageObjects();
			controller.Stage.UnspawnEffects();
		}

		private int GetSpawnCharacterIndex(int character3dId)
		{
			int?[] array = spawnCharacterIds;
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				int num3 = array.Length;
				if (num < num3)
				{
					if (((int?)array[(nint)num]).HasValue)
					{
						if (array[(nint)num].Value == character3dId)
						{
							break;
						}
						array = spawnCharacterIds;
					}
					num++;
					num2++;
					continue;
				}
				if (num3 >= 1)
				{
					long num4 = 0L;
					num2 = 0;
					while (true)
					{
						if (!((int?)array[(nint)num4]).HasValue)
						{
							return num2;
						}
						if (num3 == num2 + 1)
						{
							break;
						}
						num4 = (uint)(num2 + 1);
						num2++;
					}
					global::CP.LogUtility.LogError("表示キャラクター上限を超えています.");
					num2 = 0;
				}
				else
				{
					global::CP.LogUtility.LogError("表示キャラクター上限を超えています.");
					num2 = 0;
				}
				break;
			}
			return num2;
		}

		public void SpawnCharacter(CharacterSpawnEvent spawnEvent, global::System.Collections.Generic.List<string> motionKeyList, global::System.Collections.Generic.List<string> facialKeyList, global::System.Collections.Generic.List<string> footMotionKeyList, float offset = 0f)
		{
			int spawnCharacterIndex = GetSpawnCharacterIndex(spawnEvent.Character3dId);
			int character3dId = spawnEvent.Character3dId;
			int?[] array = spawnCharacterIds;
			int? num = null;
			array[spawnCharacterIndex] = character3dId;
			global::Sekai.Core.CharacterModel model = controller.Stage.SpawnCharacter(spawnCharacterIndex, spawnEvent.Character3dId);
			PerformerModel character = global::CP.GameObjectUtility.Instantiate<PerformerModel>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("VirtualLive/Performer"), root);
			UniqueControlFaceData uniqueControlFaceData = global::Sekai.AssetBundleUtility.LoadAsset<UniqueControlFaceData>(VirtualLiveConfig.UNIQUE_CONTROL_FACE_DATA_BUNDLE_NAME, VirtualLiveConfig.UNIQUE_CONTROL_FACE_DATA_NAME);
			character.SetUp(new PerformerModel.SetupDescription
			{
				model = model,
				uniqueControlFaceData = uniqueControlFaceData
			});
			PerformerModel[] array2 = spawnCharacters;
			if (array2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			PerformerModel performerModel = character;
			if (performerModel is not null)
			{
				object obj = performerModel;
				if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array2[spawnCharacterIndex] = performerModel;
			character.SetPosition(spawnEvent.Position);
			character.Rotation(spawnEvent.RotationY);
			foreach (string motionKey in motionKeyList)
			{
				character.SetupMotion(motionKey);
			}
			foreach (string facialKey in facialKeyList)
			{
				character.SetupFacial(facialKey);
			}
			foreach (string footMotionKey in footMotionKeyList)
			{
				character.SetupFootMotion(footMotionKey);
			}
			character.ChangeMotion(spawnEvent.MotionKey, 0f, offset);
			character.ChangeFacial(spawnEvent.FaicialKey, 0f, offset);
			character.ResetSpringBone();
			global::CP.GameObjectUtility.ChangeLayer(character.gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
			controller.Stage.SpawnEffect(spawnEvent.EffectKey, spawnEvent.Position, offset);
			if (spawnEvent.UseCharacterFade)
			{
				float duration = spawnEvent.Duration;
				if (duration - offset > 0f)
				{
					character.PlayAlphaTween(0f, 1f, duration - offset, () =>
					{
						global::Sekai.Core.CharacterModel character3 = character.Character;
						bool flag2 = controller.LockOnModule.CheckAndSwapTargetIfSameCharacter(new LockOnModule.TargetDescription
						{
							characterModel = character3
						});
					});
					return;
				}
			}
			global::Sekai.Core.CharacterModel character2 = character.Character;
			bool flag = controller.LockOnModule.CheckAndSwapTargetIfSameCharacter(new LockOnModule.TargetDescription
			{
				characterModel = character2
			});
		}

		public void UnspawnCharacter(CharacterUnspawnEvent unspawnEvent, float offset = 0f)
		{
			CharacterUnspawnEvent characterUnspawnEvent = unspawnEvent;
			float offset2 = offset;
			int index;
			int num = (index = GetSpawnCharacterIndex(characterUnspawnEvent.Character3dId));
			PerformerModel character = spawnCharacters[num];
			spawnCharacterIds[index] = null;
			spawnCharacters[index] = null;
			CharacterUnspawnEvent characterUnspawnEvent2 = unspawnEvent;
			PerformerModel performerModel = character;
			float num2 = offset2;
			float duration = characterUnspawnEvent2.Duration;
			performerModel.OnUnspawn(num2);
			CharacterUnspawnEvent characterUnspawnEvent3 = unspawnEvent;
			if (characterUnspawnEvent3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (duration - num2 > 0f)
			{
				if (!characterUnspawnEvent3.UseCharacterFade)
				{
					Unspawn();
					return;
				}
				disposingCharacters.Add(character);
				character.PlayAlphaTween(1f, 0f, duration - num2, () =>
				{
					bool flag = disposingCharacters.Remove(character);
					Unspawn();
				});
			}
			else
			{
				Unspawn();
			}
			void Unspawn()
			{
				controller.Stage.UnspawnCharacter(index);
				IStageManager stage = controller.Stage;
				CharacterUnspawnEvent characterUnspawnEvent4 = unspawnEvent;
				stage.SpawnEffect(characterUnspawnEvent4.EffectKey, character.transform.position, offset2);
				UnityEngine.Object.Destroy(character.gameObject);
			}
		}

		public void MotionCharacter(CharacterMotionEvent motionEvent, float offset = 0f)
		{
			int spawnCharacterIndex = GetSpawnCharacterIndex(motionEvent.Character3dId);
			PerformerModel performerModel = spawnCharacters[spawnCharacterIndex];
			performerModel.ChangeMotion(motionEvent.MotionKey, 0.5f, offset);
			performerModel.ChangeFacial(motionEvent.FaicialKey, 0.5f, offset);
		}

		public void RotateCharacter(CharacterRotateEvent characterRotateEvent, float offset = 0f)
		{
			int spawnCharacterIndex = GetSpawnCharacterIndex(characterRotateEvent.Character3dId);
			PerformerModel[] array = spawnCharacters;
			int num = array.Length;
			PerformerModel character = array[spawnCharacterIndex];
			float duration = characterRotateEvent.Duration;
			PerformerModel performerModel = character;
			float fadeTime = duration * 0.3f;
			performerModel.Rotation(characterRotateEvent.RotationY, duration, offset);
			character.SetLayerWeight(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, 1f, fadeTime, offset);
			character.SetSpeed(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, 1f / characterRotateEvent.Duration);
			character.ChangeFootMotion(characterRotateEvent.RotationKey, 0f, offset);
			float duration2 = characterRotateEvent.Duration;
			float num2 = fadeTime;
			float delay = duration2 - num2 - offset;
			DG.Tweening.Tween tween = global::DG.Tweening.DOVirtual.DelayedCall(duration2 - num2 - offset, () =>
			{
				PerformerModel performerModel2 = character;
				if (performerModel2 is not null)
				{
					float duration3 = fadeTime;
					float num3 = delay;
					float num4 = -num3;
					float num5 = 0f;
					float num6 = num4;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					performerModel2.SetLayerWeight(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, 0f, duration3, (num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 > num5)) ? num5 : num6))))));
				}
			});
			global::DG.Tweening.DOVirtual.DelayedCall(characterRotateEvent.Duration - offset, () =>
			{
				character?.SetSpeed(global::Sekai.Core.Model.MotionController.PLAYABLE_LAYER.MOTION_OVERRIDE, 1f);
			});
		}

		public void MoveCharacter(CharacterMoveEvent moveEvent, float offset = 0f)
		{
			int spawnCharacterIndex = GetSpawnCharacterIndex(moveEvent.Character3dId);
			PerformerModel character = spawnCharacters[spawnCharacterIndex];
			CharacterMoveEvent characterMoveEvent = moveEvent;
			float rotateSpeed = 0.3f;
			character.Rotation(characterMoveEvent.Position, 0.3f, offset);
			CharacterMoveEvent characterMoveEvent2 = moveEvent;
			character.ChangeMotion(characterMoveEvent2.MoveKey, rotateSpeed, offset);
			CharacterMoveEvent characterMoveEvent3 = moveEvent;
			character.Move(characterMoveEvent3.Position, characterMoveEvent3.Duration, offset);
			float duration = moveEvent.Duration;
			float num = rotateSpeed;
			float delay = duration - num - offset;
			global::DG.Tweening.DOVirtual.DelayedCall(duration - num - offset, () =>
			{
				CharacterMoveEvent characterMoveEvent4 = moveEvent;
				PerformerModel performerModel = character;
				float duration2 = rotateSpeed;
				float num2 = delay;
				float rotationY = characterMoveEvent4.RotationY;
				float num3 = -num2;
				float num4 = 0f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				performerModel.Rotation(rotationY, duration2, (num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 > num4)) ? num4 : num5))))));
				CharacterMoveEvent characterMoveEvent5 = moveEvent;
				PerformerModel performerModel2 = character;
				float fade = rotateSpeed;
				float num8 = delay;
				string motionKey = characterMoveEvent5.MotionKey;
				float num9 = -num8;
				float num10 = 0f;
				float num11 = num9;
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
				uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				performerModel2.ChangeMotion(motionKey, fade, (num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 > num10)) ? num10 : num11))))));
			});
		}

		public void TalkCharacter(CharacterTalkEvent characterTalkEvent, float offset = 0f)
		{
			int spawnCharacterIndex = GetSpawnCharacterIndex(characterTalkEvent.Character3dId);
			spawnCharacters[spawnCharacterIndex].PlayVoice(characterTalkEvent.VoiceKey, offset);
		}

		public void StopAllVoices()
		{
			PerformerModel[] array = spawnCharacters;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				PerformerModel performerModel = array[(nint)num];
				if (!(performerModel == null) && performerModel.IsPlayingVoice())
				{
					performerModel.StopVoice();
				}
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		public void StartLookAtByPos(StartLookAtByPosEvent eventData, float offset = 0f)
		{
			int spawnCharacterIndex = GetSpawnCharacterIndex(eventData.Character3dId);
			spawnCharacters[spawnCharacterIndex].LookAt.StartLookAt(speedLate: eventData.speedRate, pos: in eventData.pos, isForceContinue: false, addTime: offset);
		}

		public void StartLookAtByAngle(StartLookAtByAngleEvent eventData, float offset = 0f)
		{
			int spawnCharacterIndex = GetSpawnCharacterIndex(eventData.Character3dId);
			spawnCharacters[spawnCharacterIndex].LookAt.StartLookAtByAngle(speedLate: eventData.speedRate, angle: in eventData.angle, isForceContinue: false, addTime: offset);
		}

		public void StartLookAtByChara(StartLookAtByCharaEvent eventData, float offset = 0f)
		{
			int spawnCharacterIndex = GetSpawnCharacterIndex(eventData.Character3dId);
			PerformerModel[] array = spawnCharacters;
			int targetCharacter3dId = eventData.targetCharacter3dId;
			PerformerModel performerModel = array[spawnCharacterIndex];
			int spawnCharacterIndex2 = GetSpawnCharacterIndex(targetCharacter3dId);
			PerformerModel performerModel2 = spawnCharacters[spawnCharacterIndex2];
			if ((bool)performerModel2.HeadJoint)
			{
				performerModel.LookAt.StartLookAtByPerformer(performerModel2, eventData.speedRate, isForceContinue: false, offset);
			}
			else
			{
				global::CP.LogUtility.LogError("注視対象キャラクターのHeadが見つかりません");
			}
		}

		public void StartLookAtByPlayer(StartLookAtByPlayerEvent eventData, float offset = 0f)
		{
			int spawnCharacterIndex = GetSpawnCharacterIndex(eventData.Character3dId);
			PerformerModel[] array = spawnCharacters;
			int num = array.Length;
			VirtualLiveController virtualLiveController = controller;
			PerformerModel performerModel = array[spawnCharacterIndex];
			global::UnityEngine.Transform transform = virtualLiveController.CameraRootTransform;
			global::UnityEngine.GameObject gameObject = ((!(transform == null)) ? transform.gameObject : null);
			if ((bool)gameObject)
			{
				performerModel.LookAt.StartLookAtByGameObject(new global::System.WeakReference<global::UnityEngine.GameObject>(gameObject), eventData.speedRate, isForceContinue: false, offset);
			}
			else
			{
				global::CP.LogUtility.LogError("プレイヤーのCameraRootが見つかりません");
			}
		}

		public void StopLookAt(StopLookAtEvent eventData, float offset = 0f)
		{
			int spawnCharacterIndex = GetSpawnCharacterIndex(eventData.Character3dId);
			spawnCharacters[spawnCharacterIndex].LookAt.EndLookAt(eventData.speedRate, offset);
		}

		public void UpdateStageLight(LightEvent lightEvent, float offset = 0f)
		{
			controller.Stage.UpdateStageAmbientLight(lightEvent.LightColor, lightEvent.Intensity, lightEvent.Duration, offset);
		}

		public void UpdateCharacterLight(LightEvent lightEvent, float offset = 0f)
		{
			int spawnCharacterIndex = GetSpawnCharacterIndex(lightEvent.Character3dId);
			controller.Stage.UpdateCharacterAmbientLight(lightEvent.LightColor, lightEvent.Intensity, spawnCharacterIndex, lightEvent.Duration, offset);
			controller.Stage.UpdateCharacterRimLight(lightEvent.LightColor, spawnCharacterIndex, lightEvent.Duration, offset);
		}

		public void UpdateGlobalSpotlight(GlobalSpotlightEvent globalSpotlightEvent, float offset = 0f)
		{
			controller.Stage.UpdateGlobalSpotLight(controller.Stage.GlobalSpotLight.OuterColor, globalSpotlightEvent.CenterPosition, globalSpotlightEvent.FadeStartRadius, globalSpotlightEvent.FadeEndRadius, globalSpotlightEvent.Duration, offset);
		}

		public void SpawnStageObject(StageObjectSpawnEvent spawnEvent)
		{
			global::UnityEngine.GameObject gameObject = controller.Stage.SpawnStageObject(spawnEvent.ObjectKey);
			gameObject.transform.localPosition = spawnEvent.Position;
			global::UnityEngine.Transform transform = gameObject.transform;
			float rotation = spawnEvent.Rotation;
			float y = global::UnityEngine.Vector3.up.y;
			float z = global::UnityEngine.Vector3.up.z;
			float x = global::UnityEngine.Vector3.up.x;
			transform.localEulerAngles = new global::UnityEngine.Vector3
			{
				x = rotation * x,
				y = rotation * y,
				z = rotation * z
			};
			global::Sekai.MasterCharacter3D character3D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCharacter3D(spawnEvent.Character3dId);
			global::UnityEngine.Transform transform2;
			float x2;
			float y3;
			float z3;
			if (character3D != null)
			{
				global::Sekai.MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(character3D.characterId);
				transform2 = gameObject.transform;
				if (masterGameCharacter == null)
				{
					float num = 1f;
					float y2 = global::UnityEngine.Vector3.one.y;
					float z2 = global::UnityEngine.Vector3.one.z;
					x2 = global::UnityEngine.Vector3.one.x * num;
					y3 = y2 * num;
					z3 = z2 * num;
				}
				else
				{
					float height = masterGameCharacter.height;
					if (transform2 is null)
					{
						throw new global::System.NullReferenceException();
					}
					float num = height * 0.01f;
					float y2 = global::UnityEngine.Vector3.one.y;
					float z2 = global::UnityEngine.Vector3.one.z;
					x2 = global::UnityEngine.Vector3.one.x * num;
					y3 = y2 * num;
					z3 = z2 * num;
				}
			}
			else
			{
				transform2 = gameObject.transform;
				y3 = global::UnityEngine.Vector3.one.y;
				z3 = global::UnityEngine.Vector3.one.z;
				x2 = global::UnityEngine.Vector3.one.x;
			}
			transform2.localScale = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y3,
				z = z3
			};
		}

		public void SpawnEffect(EffectMCEvent effectMcEvent, float offset)
		{
			controller.Stage.SpawnEffect(effectMcEvent.EffectKey, effectMcEvent.Position, offset);
		}
	}
}
