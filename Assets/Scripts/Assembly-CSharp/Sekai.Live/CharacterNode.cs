using System;
using System.Collections.Generic;
using CP;
using Sekai.Core;
using Sekai.Core.Live;
using Sekai.Core.Setup3DUtility;
using Sekai.Extensions;
using Sekai.Live.Model;
using Sekai.Rendering;
using Sekai.Rendering.Setup3DUtility;
using Sekai.Scripts.Live.Common;
using UnityEngine;

namespace Sekai.Live
{
	public class CharacterNode : NodeBase
	{
		private global::Sekai.Core.CharacterModel[] _characterModels;

		private global::Sekai.Core.MusicItemModel[] _musicItemModels;

		public override string NodeName { get; } = "Character";

		protected override global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> TimelineBindingObject { get; set; }

		public override void OnLoad(global::Sekai.Core.RuntimeMusicVideoData runtimeMvData, global::Sekai.Core.MusicVideoData mvData)
		{
			SetupAndBindCharacter(runtimeMvData, mvData);
			SetupAndBindMusicItem(runtimeMvData, mvData);
		}

		private void SetupAndBindCharacter(global::Sekai.Core.RuntimeMusicVideoData runtimeMvData, global::Sekai.Core.MusicVideoData mvData)
		{
			global::Sekai.Core.CharacterInfo[] characterInfos = mvData.CharacterInfos;
			int mainCharacterCount = GetMainCharacterCount(mvData);
			global::Sekai.Live.Model.MusicVideoLightModel mainLightModel = global::Sekai.Live.Model.MusicVideoModel.Instance.MainLightModel;
			global::Sekai.Scripts.Live.Common.CharacterLightData characterLightData = new global::Sekai.Scripts.Live.Common.CharacterLightData(mainLightModel.DirectionalLight);
			_characterModels = new global::Sekai.Core.CharacterModel[characterInfos.Length];
			if (TimelineBindingObject.ContainsKey("ReflectionColorBlend"))
			{
				TimelineBindingObject["ReflectionColorBlend"] = Transform.gameObject;
			}
			if (runtimeMvData.Members != null && 0L < runtimeMvData.Members.Length)
			{
				long num = 0L;
				int num2 = 0;
				int num3 = 0;
				while (num < characterInfos.Length)
				{
					global::Sekai.LiveCharacterModelData liveCharacterModelData = runtimeMvData.Members[(nint)num];
					if (liveCharacterModelData != null)
					{
						bool isLoadInActive = ((global::Sekai.Core.CharacterInfo)characterInfos[(nint)num]).IsLoadInActive;
						global::Sekai.Core.CharacterInfo characterInfo = characterInfos[(nint)num];
						bool isInsertCharacter = ((global::Sekai.Core.CharacterInfo)characterInfos[(nint)num]).IsInsertCharacter;
						global::Sekai.Core.CharacterModel characterModel = ModelUtility.CreateCharacterModel(global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.MusicVideo, liveCharacterModelData, characterInfo, Transform, global::UnityEngine.Vector3.zero, 1f, immediateAssetBundle: true, combineMesh: false, characterLightData);
						global::UnityEngine.GameObject gameObject = characterModel.gameObject;
						characterModel.SetupFormation(num2);
						characterModel.SetupHairShadow(characterInfos[(nint)num].useHairShadow);
						characterModel.SetupShadowController();
						characterModel.CalmDownSpringBone();
						characterModel.SetupOriginalSpringParams(((global::Sekai.Core.CharacterInfo)characterInfos[(nint)num]).IsUseSpringBoneController);
						global::Sekai.Core.CharacterShadowController shadowController = characterModel.ShadowController;
						bool flag = shadowController != null;
						if (flag)
						{
							shadowController.SetTargetLight(mainLightModel.ShadowLight.transform);
						}
						global::Sekai.Core.CharacterModel[] characterModels = _characterModels;
						object obj = characterModel;
						if (((!characterModels.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						if ((uint)num >= (uint)characterModels.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						characterModels[num3] = characterModel;
						if ((uint)num >= (uint)characterInfos.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						string characterKey = GetCharacterKey(((global::Sekai.Core.CharacterInfo)characterInfos[(nint)num]).MotionInfo, liveCharacterModelData, num2, num2 + (0 - (isInsertCharacter ? mainCharacterCount : 0)), isInsertCharacter);
						if (!TimelineBindingObject.ContainsKey(characterKey) && !TimelineBindingObject.ContainsKey(characterKey + "_MV"))
						{
							if (isLoadInActive && isInsertCharacter)
							{
								characterModel.UpdateMeshView(isVisible: false);
							}
							else
							{
								global::CP.LogUtility.LogError("キャラに該当するTimelineBindingObjectが見つかりませんでした key=" + characterKey);
							}
						}
						else
						{
							if (TimelineBindingObject.ContainsKey(characterKey))
							{
								TimelineBindingObject[characterKey] = gameObject;
							}
							if (TimelineBindingObject.ContainsKey(characterKey + "_MV"))
							{
								TimelineBindingObject[characterKey + "_MV"] = gameObject;
							}
							TimelineBindingObject[global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetMeshOffTrackName(num2 + (0 - (isInsertCharacter ? mainCharacterCount : 0)), isInsertCharacter)] = characterModel;
							if (flag)
							{
								TimelineBindingObject[shadowController.name] = shadowController;
							}
							TimelineBindingObject[global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetReflectionOffTrackName(num2 + (0 - (isInsertCharacter ? mainCharacterCount : 0)), isInsertCharacter)] = characterModel;
							TimelineBindingObject["ReflectionOff_All"] = characterModel;
							TimelineBindingObject[global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetHeelOffsetOffTrackName(num2 + (0 - (isInsertCharacter ? mainCharacterCount : 0)), isInsertCharacter)] = characterModel;
							TimelineBindingObject[global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetHeightOverrideTrackName(num2 + (0 - (isInsertCharacter ? mainCharacterCount : 0)), isInsertCharacter)] = characterModel;
							TimelineBindingObject[global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetWaterEyeTrackName(num2 + (0 - (isInsertCharacter ? mainCharacterCount : 0)), isInsertCharacter)] = characterModel;
							TimelineBindingObject[global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetEyeFlipbookTrackName(num2 + (0 - (isInsertCharacter ? mainCharacterCount : 0)), isInsertCharacter)] = characterModel;
							TimelineBindingObject[global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetDrawCameraSelectTrackName(num2 + (0 - (isInsertCharacter ? mainCharacterCount : 0)), isInsertCharacter)] = characterModel;
							TimelineBindingObject[global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetSpringBoneSlowTrackName(num2 + (0 - (isInsertCharacter ? mainCharacterCount : 0)), isInsertCharacter)] = characterModel;
							TimelineBindingObject[global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetSpringBoneControlTrackName(num2 + (0 - (isInsertCharacter ? mainCharacterCount : 0)), isInsertCharacter)] = characterModel;
							TimelineBindingObject[global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetCharacterWindVolumeTrackName(num2 + (0 - (isInsertCharacter ? mainCharacterCount : 0)), isInsertCharacter)] = characterModel;
							global::Sekai.Core.Setup3DUtility.SetupLightUtility.BindCharacterPartsAmbientLight(TimelineBindingObject, characterModel, num2 + (0 - (isInsertCharacter ? mainCharacterCount : 0)), isInsertCharacter);
							characterModel.UpdateMeshView(!isLoadInActive);
						}
					}
					if (runtimeMvData.Members != null && num + 1L < runtimeMvData.Members.Length)
					{
						num++;
						num3 = num2 + 1;
						num2++;
						continue;
					}
					break;
				}
			}
			global::Sekai.WaterEyePresetLoader.LoadPresetTable();
			global::Sekai.Core.CharacterModel[] characterModels2 = _characterModels;
			if (characterModels2.Length >= 1)
			{
				long num4 = 0L;
				int num5 = 0;
				while (true)
				{
					global::CP.GameObjectUtility.ChangeLayer(characterModels2[(nint)num4].gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
					if (num5 + 1 >= characterModels2.Length)
					{
						break;
					}
					num4 = (uint)(num5 + 1);
					num5++;
				}
			}
			global::Sekai.Live.Model.MusicVideoCharacterModel characterModel2 = new global::Sekai.Live.Model.MusicVideoCharacterModel(_characterModels, characterInfos);
			global::Sekai.Live.Model.MusicVideoModel instance = global::Sekai.Live.Model.MusicVideoModel.Instance;
			if (!runtimeMvData.isCutIn)
			{
				instance.RegisterMainCharacterModel(characterModel2);
			}
			else
			{
				instance.RegisterCutInCharacterModel(characterModel2, runtimeMvData.cutInOrder);
			}
			SekaiCharacterReflectionOffSettings.SetMemberNum(characterInfos.Length);
			SekaiCharacterReflectionOffSettings.ClearCharacterReflection();
			global::Sekai.Live.Model.MusicVideoModel instance2 = global::Sekai.Live.Model.MusicVideoModel.Instance;
			global::Sekai.Live.Model.MusicVideoCameraModel cameraModel;
			global::Sekai.Live.Model.MusicVideoCharacterModel characterModel3;
			if (!runtimeMvData.isCutIn)
			{
				cameraModel = instance2.MainCameraModel;
				characterModel3 = instance2.MainCharacterModel;
			}
			else
			{
				global::Sekai.Live.Model.MusicVideoCameraModel[] cutInCameraModels = instance2.CutInCameraModels;
				int num6 = cutInCameraModels.Length;
				if ((uint)runtimeMvData.cutInOrder >= (uint)num6)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.Live.Model.MusicVideoCharacterModel[] cutInCharacterModels = instance2.CutInCharacterModels;
				int num7 = cutInCharacterModels.Length;
				if ((uint)runtimeMvData.cutInOrder >= (uint)num7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				cameraModel = cutInCameraModels[runtimeMvData.cutInOrder];
				characterModel3 = cutInCharacterModels[runtimeMvData.cutInOrder];
			}
			global::Sekai.Core.Setup3DUtility.SetupCameraUtility.SetupCameraOffset(cameraModel, characterModel3);
		}

		private static int GetMainCharacterCount(global::Sekai.Core.MusicVideoData mvData)
		{
			global::Sekai.Core.CharacterInfo[] characterInfos = mvData.CharacterInfos;
			int num = characterInfos.Length;
			if ((long)((ulong)(uint)num << 32) >= 1L)
			{
				long num2 = (uint)num;
				long num3 = 0L;
				long num4 = num;
				int num5 = 0;
				bool isInsertCharacter;
				while (true)
				{
					if (num2 == 0L)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					isInsertCharacter = ((global::Sekai.Core.CharacterInfo)characterInfos[(nint)num3]).IsInsertCharacter;
					if (num4 + -1L == 0L)
					{
						break;
					}
					long num6 = num2 + -1L;
					long num7 = num3 + 1L;
					long num8 = num4 + -1L;
					num5 = ((!isInsertCharacter) ? (num5 + 1) : num5);
					num4 = num8;
					num3 = num7;
					num2 = num6;
				}
				return (!isInsertCharacter) ? (num5 + 1) : num5;
			}
			return 0;
		}

		private void SetupAndBindMusicItem(global::Sekai.Core.RuntimeMusicVideoData runtimeMvData, global::Sekai.Core.MusicVideoData mvData)
		{
			global::Sekai.Core.CharacterInfo[] characterInfos = mvData.CharacterInfos;
			global::System.Collections.Generic.List<global::Sekai.Core.MusicItemModel> list = new global::System.Collections.Generic.List<global::Sekai.Core.MusicItemModel>();
			if (runtimeMvData.Members != null)
			{
				int num = 0;
				long num2 = 0L;
				int num3 = 0;
				while (num < runtimeMvData.Members.Length)
				{
					int num4 = characterInfos.Length;
					if (num >= num4)
					{
						break;
					}
					global::Sekai.LiveCharacterModelData liveCharacterModelData = runtimeMvData.Members[(nint)num2];
					if (liveCharacterModelData != null)
					{
						if ((uint)num >= (uint)num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num5 = 0;
						int num6 = 0;
						while (num5 < ((global::Sekai.Core.CharacterInfo)characterInfos[(nint)num2]).MusicItemInfos.Length)
						{
							string text = "MusicItem" + num3.ToString("0") + "_" + num6.ToString("0");
							string key = text + "_Opacity";
							string key2 = text + "_MV";
							string key3 = text + "_UvScroll";
							string key4 = text + "_ScaleOverride";
							global::Sekai.Core.MusicItemInfo[] musicItemInfos = ((global::Sekai.Core.CharacterInfo)characterInfos[num3]).MusicItemInfos;
							int num7 = musicItemInfos.Length;
							global::Sekai.Core.MusicItemInfo musicItemInfo = musicItemInfos[num6];
							if (TimelineBindingObject.ContainsKey(text) || TimelineBindingObject.ContainsKey(key2))
							{
								global::Sekai.Live.Model.MusicVideoModel instance = global::Sekai.Live.Model.MusicVideoModel.Instance;
								global::Sekai.Core.CharacterModel characterModel = (runtimeMvData.isCutIn ? instance.CutInCharacterModels[runtimeMvData.cutInOrder] : instance.MainCharacterModel).CharacterModelList[num3];
								global::Sekai.Core.MusicItemModel musicItemModel = ModelUtility.CreateMusicItemModel(parent: Transform, musicItemId: musicItemInfo.Id);
								musicItemModel.Setup(liveCharacterModelData.Character.height * 0.01f, characterModel.HeelOffset);
								musicItemModel.SetUseNonDefaultShader((musicItemInfo.UseNonDefaultShader ? 1uL : 0uL) << 32 != 0L);
								musicItemModel.FormationId = num3;
								list.Add(musicItemModel);
								if (TimelineBindingObject.ContainsKey(text))
								{
									global::UnityEngine.GameObject gameObject = musicItemModel.gameObject;
									TimelineBindingObject[text] = gameObject;
									TimelineBindingObject[key] = gameObject;
									TimelineBindingObject[key3] = musicItemModel;
									TimelineBindingObject[key4] = musicItemModel;
								}
								if (TimelineBindingObject.ContainsKey(key2))
								{
									global::UnityEngine.GameObject gameObject2 = musicItemModel.gameObject;
									TimelineBindingObject[key2] = gameObject2;
									TimelineBindingObject[key] = gameObject2;
								}
							}
							if ((uint)num3 < (uint)characterInfos.Length)
							{
								num2 = (uint)num3;
								num5 = num6 + 1;
								num6++;
								num = num3;
								continue;
							}
							throw new global::System.IndexOutOfRangeException();
						}
					}
					if (runtimeMvData.Members == null)
					{
						break;
					}
					num2 = (uint)(num + 1);
					num3 = num + 1;
					num++;
				}
			}
			_musicItemModels = list.ToArray();
			global::Sekai.Rendering.SekaiMusicItemSettings.ClearTransparentMusicItem();
			if (_musicItemModels.IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.Core.MusicItemModel[] musicItemModels = _musicItemModels;
			if (musicItemModels.Length < 1)
			{
				return;
			}
			long num8 = 0L;
			int num9 = 0;
			while (true)
			{
				global::CP.GameObjectUtility.ChangeLayer(musicItemModels[(nint)num8].gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
				if (num9 + 1 >= musicItemModels.Length)
				{
					break;
				}
				num8 = (uint)(num9 + 1);
				num9++;
			}
		}

		private string GetCharacterKey(global::Sekai.Core.MotionInfo motionInfo, global::Sekai.LiveCharacterModelData characterModelData, int index, int trackCharacterIndex, bool isInsert)
		{
			if (characterModelData != null)
			{
				if (motionInfo.MotionType == global::Sekai.Core.MotionType.Gender)
				{
					return string.Format("Character{0}_{1}", index, (!characterModelData.Character.IsFigureMan) ? "Female" : "Male");
				}
				return global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetCharacterTrackName(trackCharacterIndex, isInsert);
			}
			return string.Empty;
		}

		public void OnUpdateCharacterState(global::Sekai.Core.CharacterModel.ModelState state)
		{
			global::Sekai.Core.CharacterModel[] characterModels = _characterModels;
			int num = characterModels.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if (num == num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				characterModels[(nint)num3].UpdateModelState(state);
				if (num == num2 + 1)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		public void OnMusicStart()
		{
			global::Sekai.Core.CharacterModel[] characterModels = _characterModels;
			int num = 0;
			long num2 = 0L;
			while (num < characterModels.Length)
			{
				characterModels[(nint)num2].PauseSpringBone(isPaused: false);
				characterModels = _characterModels;
				num++;
				num2++;
			}
		}

		public void OnResume()
		{
			global::Sekai.Core.CharacterModel[] characterModels = _characterModels;
			int num = 0;
			long num2 = 0L;
			while (num < characterModels.Length)
			{
				characterModels[(nint)num2].PauseSpringBone(isPaused: false);
				characterModels = _characterModels;
				num++;
				num2++;
			}
		}

		public void OnPause()
		{
			global::Sekai.Core.CharacterModel[] characterModels = _characterModels;
			int num = 0;
			long num2 = 0L;
			while (num < characterModels.Length)
			{
				characterModels[(nint)num2].PauseSpringBone(isPaused: true);
				characterModels = _characterModels;
				num++;
				num2++;
			}
		}

		public void OnSuppressSpringBoneUpdate(bool onSuppressSpringBoneDuration)
		{
			Transform.gameObject.SetActive(value: true);
			OnUpdateCharacterState(global::Sekai.Core.CharacterModel.ModelState.Suppressing);
			global::Sekai.Core.CharacterModel[] characterModels = _characterModels;
			global::Sekai.Core.MusicItemModel[] musicItemModels;
			int num3;
			long num4;
			if (characterModels.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					characterModels[(nint)num].UpdateMeshViewCutIn((!onSuppressSpringBoneDuration) ? global::Sekai.Core.Live.CharacterMeshOffClip.MeshOffState.None : global::Sekai.Core.Live.CharacterMeshOffClip.MeshOffState.AllHide);
					if (num2 + 1 >= characterModels.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				musicItemModels = _musicItemModels;
				num3 = 0;
				num4 = 0L;
			}
			else
			{
				musicItemModels = _musicItemModels;
				num3 = 0;
				num4 = 0L;
			}
			while (num3 < musicItemModels.Length)
			{
				musicItemModels[(nint)num4].UpdateMeshVisible(!onSuppressSpringBoneDuration);
				musicItemModels = _musicItemModels;
				num3++;
				num4++;
			}
		}
	}
}
