using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Ik;
using Sekai.Live;
using Sekai.Live.Model;
using Sekai.Rendering.Setup3DUtility;
using Sekai.Scripts.Live.Common;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	[global::System.SerializableAttribute]
	public class VLResourceManager : IVLResourceManager, IVLCharacterResource
	{
		private VirtualLiveController controller;

		private global::UnityEngine.Transform root;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.CharacterModel> characterModels = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.CharacterModel>();

		private global::System.Collections.Generic.List<global::Sekai.Core.CharacterModel> characterModelList = new global::System.Collections.Generic.List<global::Sekai.Core.CharacterModel>();

		private global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.Core.MusicItemModel>> musicItemModels = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.Core.MusicItemModel>>();

		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject> stageModels = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject>();

		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject> stageMcExtensions = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject>();

		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject[]> stageDecorationModels = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject[]>();

		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject> extensionModels = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.GameObject>();

		private global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.EffectController>> effects = new global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.EffectController>>();

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.VirtualLive.VirtualLiveStageSettings> stageSettings = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.VirtualLive.VirtualLiveStageSettings>();

		private global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D>> stageOverrideTextures = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D>>();

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> defaultTextures = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D>();

		/// <summary>By stage: its own textures that songs have replaced, by name.</summary>
		private readonly global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D>> ownTextures = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D>>();

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.GameObject> stageObjectModels = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.GameObject>();

		public int CharacterCount { get; private set; }

		public void Setup(VirtualLiveController controller, global::UnityEngine.Transform parent)
		{
			this.controller = controller;
			root = new global::UnityEngine.GameObject("VLResourceRoot").transform;
			root.SetParent(parent, worldPositionStays: false);
		}

		public void Load()
		{
			foreach (int item in from x in (from x in (from x in controller.BootData.VirtualLiveDataList.OfType<global::Sekai.LiveData>()
						select x.MusicVideoData).ToArray().SelectMany((global::Sekai.Core.MusicVideoData x) => x.CharacterInfos)
					where !x.IsInsertCharacter
					select x).SelectMany((global::Sekai.Core.CharacterInfo x) => x.MusicItemInfos)
				select x.Id)
			{
				global::Sekai.Core.MusicItemModel musicItemModel = global::Sekai.Live.ModelUtility.CreateMusicItemModel(item, root);
				global::CP.GameObjectUtility.ChangeLayer(musicItemModel.gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
				musicItemModel.gameObject.SetActive(value: false);
				if (!musicItemModels.ContainsKey(item))
				{
					musicItemModels.Add(item, new global::System.Collections.Generic.List<global::Sekai.Core.MusicItemModel>());
				}
				musicItemModels[item].Add(musicItemModel);
			}
			foreach (StageModelData stageModelData in controller.BootData.StageModelDataList)
			{
				if (!stageModels.ContainsKey(stageModelData.StageInfo.Id))
				{
					global::UnityEngine.GameObject gameObject = global::Sekai.Core.StageFactory.CreateVirtualLiveStage(stageModelData, root);
					global::CP.GameObjectUtility.ChangeLayer(gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
					gameObject.SetActive(value: false);
					stageModels.Add(stageModelData.StageInfo.Id, gameObject);
				}
				if (!stageMcExtensions.ContainsKey(stageModelData.StageInfo.Id))
				{
					if (global::Sekai.Core.StageFactory.TryCreateVirtualLiveMcExtension(stageModelData, root, out var extension))
					{
						global::CP.GameObjectUtility.ChangeLayer(extension, global::Sekai.LayerID.LiveMV, true);
						extension.SetActive(value: false);
						stageMcExtensions.Add(stageModelData.StageInfo.Id, extension);
					}
					else
					{
						stageMcExtensions.Add(stageModelData.StageInfo.Id, null);
					}
				}
				int? musicId = stageModelData.MusicId;
				if (!musicId.HasValue)
				{
					continue;
				}
				if (!stageDecorationModels.ContainsKey(musicId.Value))
				{
					global::UnityEngine.GameObject[] array = global::Sekai.Core.StageFactory.CreateVirtualLiveDecorations(stageModelData.StageInfo.StageDecorationInfos, root);
					if (array.Length >= 1)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							global::UnityEngine.GameObject gameObject2 = array[(nint)num];
							global::CP.GameObjectUtility.ChangeLayer(gameObject2, global::Sekai.LayerID.LiveMV, includeChildren: true);
							gameObject2.SetActive(value: false);
							if (num2 + 1 >= array.Length)
							{
								break;
							}
							num = (uint)(num2 + 1);
							num2++;
						}
					}
					stageDecorationModels.Add(stageModelData.MusicId.Value, array);
				}
				if (!stageOverrideTextures.ContainsKey(stageModelData.MusicId.Value) && stageModelData.StageInfo.OverrideTexture)
				{
					global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> value = global::Sekai.Core.StageFactory.CreateVirtualLiveOverrideTextures(stageModelData.MusicId.Value, stageModelData.StageInfo);
					stageOverrideTextures.Add(stageModelData.MusicId.Value, value);
				}
			}
			foreach (StageModelData stageModelData2 in controller.BootData.StageModelDataList)
			{
				string virtualLiveExtensionModelBundleName = global::Sekai.AssetBundleNames.GetVirtualLiveExtensionModelBundleName(stageModelData2.StageInfo.Id.ToString("0000"));
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(virtualLiveExtensionModelBundleName) && !extensionModels.ContainsKey(stageModelData2.StageInfo.Id))
				{
					global::UnityEngine.GameObject gameObject3 = global::Sekai.Core.StageFactory.CreateVirtualLiveExtentionModel(stageModelData2, root);
					global::CP.GameObjectUtility.ChangeLayer(gameObject3, global::Sekai.LayerID.LiveMV, includeChildren: true);
					gameObject3.SetActive(value: false);
					extensionModels.Add(stageModelData2.StageInfo.Id, gameObject3);
				}
			}
			foreach (string item2 in new global::System.Collections.Generic.HashSet<string>(from x in controller.BootData.VirtualLiveDataList.OfType<global::Sekai.MCData>().SelectMany((global::Sekai.MCData x) => x.MasterOfCeremonyData.GetEventArray()).OfType<StageObjectSpawnEvent>()
					.ToArray()
				where !string.IsNullOrEmpty(x.ObjectKey)
				select x.ObjectKey))
			{
				LoadStageObject(item2);
			}
			foreach (string item3 in new global::System.Collections.Generic.HashSet<string>(controller.BootData.VirtualLiveDataList.OfType<global::Sekai.MCTimelineData>().SelectMany((global::Sekai.MCTimelineData x) => x.GetStageObjectKeyList())))
			{
				LoadStageObject(item3);
			}
			IMCEffect[] array2 = (from x in controller.BootData.VirtualLiveDataList.OfType<global::Sekai.MCData>().SelectMany((global::Sekai.MCData x) => x.MasterOfCeremonyData.GetEventArray()).OfType<IMCEffect>()
				where !string.IsNullOrEmpty(x.EffectKey)
				select x).ToArray();
			if (array2.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					IMCEffect iMCEffect = array2[(nint)num3];
					EffectController effectController = UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadGameObject(global::Sekai.AssetBundleNames.GetVirtualLivePerformerEffectBundleName(iMCEffect.EffectKey), iMCEffect.EffectKey), root).AddComponent<EffectController>();
					effectController.Setup();
					if (!effects.ContainsKey(iMCEffect.EffectKey))
					{
						effects[iMCEffect.EffectKey] = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.EffectController>();
					}
					effects[iMCEffect.EffectKey].Add(effectController);
					if (num4 + 1 >= array2.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			foreach (string item4 in new global::System.Collections.Generic.HashSet<string>(controller.BootData.VirtualLiveDataList.OfType<global::Sekai.MCTimelineData>().SelectMany((global::Sekai.MCTimelineData x) => x.GetEffectKeyList())))
			{
				EffectController effectController2 = UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadGameObject(global::Sekai.AssetBundleNames.GetVirtualLivePerformerEffectBundleName(item4), item4), root).AddComponent<EffectController>();
				effectController2.Setup();
				if (!effects.ContainsKey(item4))
				{
					effects[item4] = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.EffectController>();
				}
				effects[item4].Add(effectController2);
			}
			EffectEvent[] array3 = (from x in (from x in controller.BootData.VirtualLiveDataList.OfType<global::Sekai.LiveData>()
					where !x.IsExistsLivePerformanceTimeline
					select x).SelectMany((global::Sekai.LiveData x) => x.LivePerformanceData.GetPerformanceArray()).OfType<EffectEvent>()
				where !string.IsNullOrEmpty(x.AssetbundleName)
				select x).ToArray();
			if (array3.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					EffectEvent effectEvent = array3[(nint)num5];
					EffectController effectController3 = UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadGameObject(global::Sekai.AssetBundleNames.GetVirtualLiveEffectBundleName(effectEvent.AssetbundleName), effectEvent.AssetbundleName), root).AddComponent<EffectController>();
					effectController3.Setup();
					if (!effects.ContainsKey(effectEvent.AssetbundleName))
					{
						effects[effectEvent.AssetbundleName] = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.EffectController>();
					}
					effects[effectEvent.AssetbundleName].Add(effectController3);
					if (num6 + 1 >= array3.Length)
					{
						break;
					}
					num5 = (uint)(num6 + 1);
					num6++;
				}
			}
			foreach (StageModelData stageModelData3 in controller.BootData.StageModelDataList)
			{
				if (!stageSettings.ContainsKey(stageModelData3.StageInfo.Id))
				{
					string text = stageModelData3.StageInfo.Id.ToString("0000");
					VirtualLiveStageSettings virtualLiveStageSettings = global::Sekai.AssetBundleUtility.LoadAsset<VirtualLiveStageSettings>(global::Sekai.AssetBundleNames.GetVirtualLiveStageSettingsBundleName(text), text);
					if (virtualLiveStageSettings != null)
					{
						virtualLiveStageSettings.Setup();
						stageSettings.Add(stageModelData3.StageInfo.Id, virtualLiveStageSettings);
					}
					else
					{
						global::CP.LogUtility.LogError($"ステージ設定ファイルが存在しません ID : {stageModelData3.StageInfo.Id}");
					}
				}
			}
			string virtualLiveSEBundleName = global::Sekai.AssetBundleNames.GetVirtualLiveSEBundleName("se_vl");
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(virtualLiveSEBundleName))
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(virtualLiveSEBundleName);
			}
		}

		public void LoadStageObject(string bundleName)
		{
			if (!stageObjectModels.ContainsKey(bundleName))
			{
				global::UnityEngine.GameObject gameObject = global::Sekai.Live.ModelUtility.CreateStageObject(bundleName, root);
				global::CP.GameObjectUtility.ChangeLayer(gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
				gameObject.gameObject.SetActive(value: false);
				stageObjectModels.Add(bundleName, gameObject);
			}
		}

		public void InstanceMusicVideoModel()
		{
			global::Sekai.Live.Model.MusicVideoModel.CreateInstance(0);
			global::Sekai.Live.Model.MusicVideoModel.Instance.RegisterSetup3DType(global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.VirtualLive);
			foreach (global::Sekai.LiveData item in controller.BootData.VirtualLiveDataList.OfType<global::Sekai.LiveData>())
			{
				if (item.AddonSettings != null && item.MusicVideoData != null)
				{
					global::Sekai.Core.MusicVideoData musicVideoData = item.MusicVideoData;
					global::Sekai.Live.Model.MusicVideoModel.Instance.RegisterVLAddonSettings(musicVideoData.Id, item.AddonSettings);
				}
			}
		}

		public void RegisterMusicVideoCameraModel(global::UnityEngine.Camera avatarCamera, global::Sekai.Core.SubCamera subCamera)
		{
			if (global::Sekai.Live.Model.MusicVideoModel.Instance != null)
			{
				global::Sekai.Live.Model.MusicVideoCameraModel cameraModel = new global::Sekai.Live.Model.MusicVideoCameraModel(avatarCamera, subCamera);
				global::Sekai.Live.Model.MusicVideoModel.Instance.RegisterMainCameraModel(cameraModel);
			}
			else
			{
				global::CP.LogUtility.LogError("MusicVideoModelのインスタンスが存在しません.");
			}
		}

		public void RegisterMusicVideoLightModel(StageManager stageManager)
		{
			if (global::Sekai.Live.Model.MusicVideoModel.Instance != null)
			{
				global::Sekai.SekaiDirectionalLight directionalLight;
				if (stageManager.DirectionalLight == null)
				{
					global::CP.LogUtility.LogError("SekaiDirectionalLightが存在しません.");
					directionalLight = null;
				}
				else
				{
					directionalLight = stageManager.DirectionalLight;
				}
				global::System.Collections.Generic.Dictionary<string, global::Sekai.Core.SekaiCharacterRimLight> characterRimLights = stageManager.CharacterRimLights;
				global::Sekai.Core.SekaiCharacterRimLight[] array;
				if (characterRimLights != null)
				{
					array = new global::Sekai.Core.SekaiCharacterRimLight[characterRimLights.Values.Count];
					characterRimLights.Values.CopyTo(array, 0);
				}
				else
				{
					global::CP.LogUtility.LogError("SekaiCharacterRimLightが存在しません.");
					array = null;
				}
				global::Sekai.Live.Model.MusicVideoLightModel lightModel = new global::Sekai.Live.Model.MusicVideoLightModel(null, null, directionalLight, null, array);
				global::Sekai.Live.Model.MusicVideoModel.Instance.RegisterMainLightModel(lightModel);
			}
			else
			{
				global::CP.LogUtility.LogError("MusicVideoModelのインスタンスが存在しません.");
			}
		}

		public void RegisterMusicVideoCharacterModel(IVLCharacterResource characterResource)
		{
			if (global::Sekai.Live.Model.MusicVideoModel.Instance != null)
			{
				global::Sekai.Live.Model.MusicVideoCharacterModel characterModel = new global::Sekai.Live.Model.MusicVideoCharacterModel(characterResource);
				global::Sekai.Live.Model.MusicVideoModel.Instance.RegisterMainCharacterModel(characterModel);
			}
			else
			{
				global::CP.LogUtility.LogError("MusicVideoModelのインスタンスが存在しません.");
			}
		}

		public void LoadStateCharacter(int[] character3dIds, bool isMcState, int musicId = 0)
		{
			global::Sekai.Core.MusicVideoData musicVideoData = ((musicId == 0) ? null : global::Sekai.AssetBundleUtility.LoadAsset<global::Sekai.Core.MusicVideoData>(global::Sekai.AssetBundleNames.GetMusicVideoDataBundleName(musicId), "data"));
			IVirtualLiveCamera virtualLiveCamera = controller.VirtualLiveCameraManager.VirtualLiveCamera;
			GyroCamera gyroCamera = ((virtualLiveCamera == null || !(virtualLiveCamera is GyroCamera)) ? null : (virtualLiveCamera as GyroCamera));
			int num = character3dIds.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			global::Sekai.Core.MusicVideoData musicVideoData2 = musicVideoData;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<int, global::Sekai.LiveCharacterModelData> characterModelDataDict = controller.BootData.CharacterModelDataDict;
				if (characterModelDataDict == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num4 = character3dIds[(nint)num2];
				if (characterModelDataDict.ContainsKey(num4))
				{
					global::Sekai.LiveCharacterModelData liveCharacterModelData = controller.BootData.CharacterModelDataDict[num4];
					int num5;
					global::Sekai.Core.CharacterInfo characterInfo2;
					if (musicVideoData2 == null)
					{
						global::Sekai.Core.CharacterInfo characterInfo = new global::Sekai.Core.CharacterInfo
						{
							FaceModelType = global::Sekai.Core.FaceModelType.Mc
						};
						num5 = 0;
						characterInfo2 = characterInfo;
					}
					else
					{
						int characterId = 0;
						int id;
						if (global::Sekai.CharacterUtility.IsMiku(liveCharacterModelData.Character.id))
						{
							global::Sekai.MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
							global::Sekai.MasterGameCharacter character = liveCharacterModelData.Character;
							id = instance.GetMasterGameCharacterUnit(character.id, liveCharacterModelData.Character3D.GetUnitType()).id;
							musicVideoData2 = musicVideoData;
						}
						else
						{
							id = liveCharacterModelData.Character.id;
						}
						characterId = id;
						characterInfo2 = musicVideoData2.CharacterInfos.Where((global::Sekai.Core.CharacterInfo info) => !info.IsInsertCharacter).FirstOrDefault((global::Sekai.Core.CharacterInfo x) =>
						{
							int num9 = characterId;
							return x.Id == num9;
						});
						num5 = (characterInfo2.IsUseSpringBoneController ? 1 : 0);
					}
					global::Sekai.Core.CharacterModel characterModel = global::Sekai.Live.ModelUtility.CreateCharacterModel(characterLightData: new global::Sekai.Scripts.Live.Common.CharacterLightData(global::Sekai.Live.Model.MusicVideoModel.Instance.MainLightModel.DirectionalLight), parent: root, position: global::UnityEngine.Vector3.zero, loadType: global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.VirtualLive, characterModelData: liveCharacterModelData, characterInfo: characterInfo2);
					if (isMcState)
					{
						characterModel.SetupShadowController();
					}
					else
					{
						characterModel.SetupOriginalSpringParams(num5 != 0);
					}
					global::Sekai.MasterCharacter3D character3D = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCharacter3D(num4);
					float lookAtLimitX = character3D.lookAtLimitX;
					global::Sekai.Ik.IKUtility.LookAtIKSetupDescription desc;
					if (!(lookAtLimitX > 0f))
					{
						desc = default;
					}
					else
					{
						float? num6 = null;
						num6 = lookAtLimitX;
						desc = new global::Sekai.Ik.IKUtility.LookAtIKSetupDescription
						{
							lookAtLimitX = num6
						};
					}
					float lookAtLimitY = character3D.lookAtLimitY;
					if (lookAtLimitY > 0f)
					{
						float? num7 = null;
						num7 = lookAtLimitY;
						global::Sekai.Ik.IKUtility.LookAtIKSetupDescription lookAtIKSetupDescription = desc;
						lookAtIKSetupDescription.lookAtLimitY = num7;
						desc = lookAtIKSetupDescription;
					}
					bool flag = global::Sekai.Ik.IKUtility.SetupCharacterLookAtIK(characterModel.gameObject, in desc);
					LockOnHitCollision componentInChildren = characterModel.gameObject.GetComponentInChildren<LockOnHitCollision>();
					bool flag2 = componentInChildren != null;
					if (gyroCamera != null && flag2)
					{
						componentInChildren.OnUpdateZoom(gyroCamera.ZoomRate);
						global::System.Delegate obj = global::System.Delegate.Combine(gyroCamera.OnUpdateZoom, new global::System.Action<float>(componentInChildren.OnUpdateZoom));
						global::System.Action<float> action;
						if (obj is not null)
						{
							action = obj as global::System.Action<float>;
							if (action == null)
							{
								throw new global::System.InvalidCastException();
							}
						}
						else
						{
							action = null;
						}
						gyroCamera.OnUpdateZoom = action;
					}
					characterModel.gameObject.SetActive(value: false);
					global::Sekai.MasterCharacter3D character3D2 = liveCharacterModelData.Character3D;
					characterModels.Add(character3D2.id, characterModel);
					characterModelList.Add(characterModel);
					CharacterCount++;
					musicVideoData2 = musicVideoData;
				}
				int num8 = character3dIds.Length;
				if (num2 + 1L >= num8)
				{
					break;
				}
				num2++;
				num3 = (uint)num8;
			}
		}

		public void UnloadCharacter()
		{
			int[] array = characterModels.Keys.ToArray();
			IVirtualLiveCamera virtualLiveCamera = controller.VirtualLiveCameraManager.VirtualLiveCamera;
			GyroCamera gyroCamera = ((virtualLiveCamera == null) ? null : (virtualLiveCamera as GyroCamera));
			foreach (global::Sekai.Core.CharacterModel value in characterModels.Values)
			{
				if (!(value != null))
				{
					continue;
				}
				if (gyroCamera != null)
				{
					LockOnHitCollision componentInChildren = value.gameObject.GetComponentInChildren<LockOnHitCollision>();
					if (componentInChildren != null)
					{
						global::System.Delegate obj = global::System.Delegate.Remove(gyroCamera.OnUpdateZoom, new global::System.Action<float>(componentInChildren.OnUpdateZoom));
						global::System.Action<float> action;
						if (obj is not null)
						{
							action = obj as global::System.Action<float>;
							if (action == null)
							{
								throw new global::System.InvalidCastException();
							}
						}
						else
						{
							action = null;
						}
						gyroCamera.OnUpdateZoom = action;
					}
				}
				UnityEngine.Object.Destroy(value.gameObject);
			}
			characterModels.Clear();
			global::System.Collections.Generic.List<global::Sekai.Core.CharacterModel> list = characterModelList;
			int count = list.Count;
			list.Clear();
			CharacterCount = 0;
		}

		public global::Sekai.Core.CharacterModel GetCharacter(int character3dId)
		{
			return characterModels[character3dId];
		}

		public global::Sekai.Core.CharacterModel GetCharacterAtIndex(int index)
		{
			return characterModelList[index];
		}

		public global::Sekai.Core.MusicItemModel GetMusicItemModel(int musicItemId)
		{
			global::Sekai.Core.MusicItemModel musicItemModel = musicItemModels[musicItemId].FirstOrDefault((global::Sekai.Core.MusicItemModel x) => !x.gameObject.activeSelf);
			if (musicItemModel == null)
			{
				global::CP.LogUtility.LogError($"設定可能なアイテムが見つかりませんでした : {musicItemId}");
			}
			return musicItemModel;
		}

		public global::UnityEngine.GameObject GetStageObject(string assetName)
		{
			return stageObjectModels[assetName];
		}

		public void SetCharacterFormation(int character3dId, int formationId)
		{
			characterModels[character3dId].SetupFormation(formationId);
		}

		public global::UnityEngine.GameObject GetStage(StageModelData stageModelData)
		{
			global::UnityEngine.GameObject gameObject = stageModels[stageModelData.StageInfo.Id];
			int? musicId = stageModelData.MusicId;
			if (musicId.HasValue)
			{
				if (!stageOverrideTextures.ContainsKey(musicId.Value))
				{
					return gameObject;
				}
				int? musicId2 = stageModelData.MusicId;
				global::Sekai.Core.StageFactory.OverrideStageTextures(gameObject, stageOverrideTextures[musicId2.Value], defaultTextures);
				if (!ownTextures.TryGetValue(stageModelData.StageInfo.Id, out var own))
				{
					ownTextures.Add(stageModelData.StageInfo.Id, own = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D>());
				}
				foreach (global::System.Collections.Generic.KeyValuePair<string, global::UnityEngine.Texture2D> texture in defaultTextures)
				{
					own.TryAdd(texture.Key, texture.Value);
				}
			}
			return gameObject;
		}

		public bool TryGetMcExtension(int stageId, out global::UnityEngine.GameObject extension)
		{
			if (stageMcExtensions.TryGetValue(stageId, out extension))
			{
				return !(extension == null);
			}
			return false;
		}

		public global::UnityEngine.GameObject[] GetStageDecorations(int musicId)
		{
			return stageDecorationModels[musicId];
		}

		public VirtualLiveStageSettings GetStageSettings(int stageId)
		{
			VirtualLiveStageSettings value;
			return (!stageSettings.TryGetValue(stageId, out value)) ? null : value;
		}

		public global::UnityEngine.GameObject GetExtentionModel(int stageId)
		{
			if (extensionModels.ContainsKey(stageId))
			{
				return extensionModels[stageId];
			}
			return null;
		}

		public EffectController GetEffect(string effectKey)
		{
			if (!string.IsNullOrEmpty(effectKey))
			{
				if (effects.ContainsKey(effectKey))
				{
					global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.EffectController> list = effects[effectKey];
					if (list.Count < 1)
					{
						global::CP.LogUtility.LogError("利用できるエフェクトがありません:" + effectKey);
					}
					else
					{
						int num = 0;
						while (true)
						{
							if (list[num].IsPlaying)
							{
								if (num + 1 >= list.Count)
								{
									break;
								}
								num++;
								continue;
							}
							return list[num];
						}
						global::CP.LogUtility.LogError("利用できるエフェクトがありません:" + effectKey);
					}
				}
				else
				{
					global::CP.LogUtility.LogError("利用できるエフェクトがありません:" + effectKey);
				}
			}
			return null;
		}

		/// <summary>
		/// A stage's parts anew, as they are before a song has played on them. There is one instance of each, and the game,
		/// which only plays forward, never needs them back as they were. None of them may be in use.
		/// </summary>
		public void RenewStage(StageModelData stageModelData)
		{
			// Every creation counts its bundle once more, and Unload takes back only the one of Load.
			int stageId = stageModelData.StageInfo.Id;
			if (stageModels.TryGetValue(stageId, out global::UnityEngine.GameObject stage))
			{
				global::UnityEngine.GameObject renewed = global::Sekai.Core.StageFactory.CreateVirtualLiveStage(stageModelData, root);
				if (ownTextures.TryGetValue(stageId, out var own))
				{
					// A song's textures go into the loaded materials; recycling puts only the old stage's copies of them back.
					global::Sekai.Core.StageFactory.OverrideStageTextures(renewed, own);
				}
				stageModels[stageId] = Renew(stage, renewed);
				global::Sekai.Core.StageFactory.UnloadVirtualLiveStage(stageModelData);
			}
			if (extensionModels.TryGetValue(stageId, out global::UnityEngine.GameObject extension))
			{
				extensionModels[stageId] = Renew(extension, global::Sekai.Core.StageFactory.CreateVirtualLiveExtentionModel(stageModelData, root));
				global::Sekai.Core.StageFactory.UnloadVirtualLiveExtentionModel(stageModelData);
			}
			if (stageModelData.MusicId.HasValue && stageDecorationModels.TryGetValue(stageModelData.MusicId.Value, out global::UnityEngine.GameObject[] decorations))
			{
				global::UnityEngine.GameObject[] renewed = global::Sekai.Core.StageFactory.CreateVirtualLiveDecorations(stageModelData.StageInfo.StageDecorationInfos, root);
				for (int i = 0; i < renewed.Length; i++)
				{
					Renew(i < decorations.Length ? decorations[i] : null, renewed[i]);
				}
				stageDecorationModels[stageModelData.MusicId.Value] = renewed;
				global::Sekai.Core.StageFactory.UnloadVirtualLiveDecorations(stageModelData.StageInfo.StageDecorationInfos);
			}
		}

		private static global::UnityEngine.GameObject Renew(global::UnityEngine.GameObject old, global::UnityEngine.GameObject renewed)
		{
			global::CP.GameObjectUtility.ChangeLayer(renewed, global::Sekai.LayerID.LiveMV, includeChildren: true);
			renewed.SetActive(value: false);
			if (old != null)
			{
				UnityEngine.Object.Destroy(old);
			}
			return renewed;
		}

		public void RecycleStage(global::UnityEngine.GameObject stage)
		{
			if (stage != null)
			{
				global::Sekai.Core.StageFactory.OverrideStageTextures(stage, defaultTextures);
				defaultTextures.Clear();
			}
			RecycleObject(stage);
		}

		public void RecycleObject(global::UnityEngine.GameObject obj)
		{
			if (obj is not null)
			{
				obj.transform.SetParent(root, worldPositionStays: false);
				obj.SetActive(value: false);
			}
		}

		public void RecycleObjects(global::UnityEngine.GameObject[] objects)
		{
			if (objects == null || objects.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::UnityEngine.GameObject gameObject = objects[(nint)num];
				if (gameObject is not null)
				{
					gameObject.transform.SetParent(root, worldPositionStays: false);
					gameObject?.SetActive(value: false);
				}
				if (num + 1L >= objects.Length)
				{
					break;
				}
				num++;
			}
		}

		public void Unload()
		{
			string virtualLiveSEBundleName = global::Sekai.AssetBundleNames.GetVirtualLiveSEBundleName("se_vl");
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(virtualLiveSEBundleName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(virtualLiveSEBundleName);
			}
			foreach (int item in from x in (from x in (from x in controller.BootData.VirtualLiveDataList.OfType<global::Sekai.LiveData>()
						select x.MusicVideoData).ToArray().SelectMany((global::Sekai.Core.MusicVideoData x) => x.CharacterInfos)
					where !x.IsInsertCharacter
					select x).SelectMany((global::Sekai.Core.CharacterInfo x) => x.MusicItemInfos)
				select x.Id)
			{
				global::Sekai.Live.ModelUtility.UnloadMusicItemModel(item);
				bool flag = musicItemModels.Remove(item);
			}
			musicItemModels.Clear();
			foreach (StageModelData stageModelData in controller.BootData.StageModelDataList)
			{
				if (stageModels.ContainsKey(stageModelData.StageInfo.Id))
				{
					global::Sekai.Core.StageFactory.UnloadVirtualLiveStage(stageModelData);
					bool flag2 = stageModels.Remove(stageModelData.StageInfo.Id);
				}
				int? musicId = stageModelData.MusicId;
				if (musicId.HasValue)
				{
					if (stageDecorationModels.ContainsKey(musicId.Value))
					{
						global::Sekai.Core.StageFactory.UnloadVirtualLiveDecorations(stageModelData.StageInfo.StageDecorationInfos);
						bool flag3 = stageDecorationModels.Remove(stageModelData.MusicId.Value);
					}
					if (stageOverrideTextures.ContainsKey(stageModelData.MusicId.Value) && stageModelData.StageInfo.OverrideTexture)
					{
						global::Sekai.Core.StageFactory.UnloadVirtualLiveOverrideTextures(stageModelData.MusicId.Value);
						bool flag4 = stageOverrideTextures.Remove(stageModelData.MusicId.Value);
					}
				}
			}
			stageModels.Clear();
			stageDecorationModels.Clear();
			stageOverrideTextures.Clear();
			foreach (StageModelData stageModelData2 in controller.BootData.StageModelDataList)
			{
				string virtualLiveExtensionModelBundleName = global::Sekai.AssetBundleNames.GetVirtualLiveExtensionModelBundleName(stageModelData2.StageInfo.Id.ToString("0000"));
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(virtualLiveExtensionModelBundleName) && extensionModels.ContainsKey(stageModelData2.StageInfo.Id))
				{
					global::Sekai.Core.StageFactory.UnloadVirtualLiveExtentionModel(stageModelData2);
					bool flag5 = extensionModels.Remove(stageModelData2.StageInfo.Id);
				}
			}
			extensionModels.Clear();
			global::Sekai.Core.CharacterShadowController.ClearShadowMeshAndMaterial();
			foreach (string item2 in new global::System.Collections.Generic.HashSet<string>(from x in controller.BootData.VirtualLiveDataList.OfType<global::Sekai.MCData>().SelectMany((global::Sekai.MCData x) => x.MasterOfCeremonyData.GetEventArray()).OfType<StageObjectSpawnEvent>()
					.ToArray()
				where !string.IsNullOrEmpty(x.ObjectKey)
				select x.ObjectKey))
			{
				global::Sekai.Live.ModelUtility.UnloadStageObject(item2);
				bool flag6 = stageObjectModels.Remove(item2);
			}
			stageObjectModels.Clear();
			IMCEffect[] array = (from x in controller.BootData.VirtualLiveDataList.OfType<global::Sekai.MCData>().SelectMany((global::Sekai.MCData x) => x.MasterOfCeremonyData.GetEventArray()).OfType<IMCEffect>()
				where !string.IsNullOrEmpty(x.EffectKey)
				select x).ToArray();
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					IMCEffect iMCEffect = array[(nint)num];
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(global::Sekai.AssetBundleNames.GetVirtualLivePerformerEffectBundleName(iMCEffect.EffectKey));
					bool flag7 = effects.Remove(iMCEffect.EffectKey);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			EffectEvent[] array2 = (from x in (from x in controller.BootData.VirtualLiveDataList.OfType<global::Sekai.LiveData>()
					where !x.IsExistsLivePerformanceTimeline
					select x).SelectMany((global::Sekai.LiveData x) => x.LivePerformanceData.GetPerformanceArray()).OfType<EffectEvent>()
				where !string.IsNullOrEmpty(x.AssetbundleName)
				select x).ToArray();
			if (array2.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					EffectEvent effectEvent = array2[(nint)num3];
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(global::Sekai.AssetBundleNames.GetVirtualLiveEffectBundleName(effectEvent.AssetbundleName));
					bool flag8 = effects.Remove(effectEvent.AssetbundleName);
					if (num4 + 1 >= array2.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			effects.Clear();
			foreach (StageModelData stageModelData3 in controller.BootData.StageModelDataList)
			{
				if (stageSettings.ContainsKey(stageModelData3.StageInfo.Id))
				{
					string assetName = stageModelData3.StageInfo.Id.ToString("0000");
					global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.Dispose(assetName);
					bool flag9 = stageSettings.Remove(stageModelData3.StageInfo.Id);
				}
			}
			stageSettings.Clear();
			defaultTextures.Clear();
			ownTextures.Clear();
			global::Sekai.Live.Model.MusicVideoModel.Instance.OnDestroy();
		}
	}
}
