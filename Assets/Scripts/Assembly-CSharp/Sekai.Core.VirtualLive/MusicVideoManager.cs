using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CP;
using Sekai.Core.Graphics;
using Sekai.Core.Setup3DUtility;
using Sekai.Extensions;
using Sekai.LivePerformance;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.VirtualLive
{
	public class MusicVideoManager
	{
		private VirtualLiveController controller;

		private global::UnityEngine.Transform root;

		private global::System.Collections.Generic.Dictionary<int, string> _characterBindingKeyDictionary = new global::System.Collections.Generic.Dictionary<int, string>();

		private global::Sekai.Core.SekaiGlobalCharacterShadowLight shadowLight;

		private static readonly global::System.Collections.ObjectModel.ReadOnlyCollection<string> PostEffectTrackNames = global::System.Array.AsReadOnly(new string[1] { "Fade Out Track" });

		public global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> TimelineBindingObject { get; private set; }

		public void Setup(VirtualLiveController controller, global::UnityEngine.Transform parent)
		{
			this.controller = controller;
			root = new global::UnityEngine.GameObject("MusicVideoRoot").transform;
			global::UnityEngine.Transform transform = root;
			float y = global::UnityEngine.Vector3.up.y;
			float z = global::UnityEngine.Vector3.up.z;
			float x = global::UnityEngine.Vector3.up.x;
			transform.localEulerAngles = new global::UnityEngine.Vector3
			{
				x = x * 180f,
				y = y * 180f,
				z = z * 180f
			};
			root.SetParent(parent, worldPositionStays: false);
			TimelineBindingObject = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object>();
		}

		public void Load()
		{
			VirtualLiveController virtualLiveController = controller;
			TimelineBindingObject["AmbientLight"] = virtualLiveController.Stage.AmbientLight.gameObject;
			foreach (global::System.Collections.Generic.KeyValuePair<string, global::Sekai.Core.SekaiCharacterAmbientLight> characterAmbientLight in controller.Stage.CharacterAmbientLights)
			{
				global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> dictionary = TimelineBindingObject;
				global::UnityEngine.GameObject gameObject = characterAmbientLight.Value.gameObject;
				dictionary[characterAmbientLight.Key] = gameObject;
			}
			VirtualLiveController virtualLiveController2 = controller;
			TimelineBindingObject["FlareLight"] = virtualLiveController2.Stage.FlareLight.gameObject;
			VirtualLiveController virtualLiveController3 = controller;
			TimelineBindingObject["SekaiGlobalCharacterShadowLight_VL"] = virtualLiveController3.Stage.CharacterShadowLight.gameObject;
			VirtualLiveController virtualLiveController4 = controller;
			TimelineBindingObject["GlobalSpotLight"] = virtualLiveController4.Stage.GlobalSpotLight;
			VirtualLiveController virtualLiveController5 = controller;
			TimelineBindingObject["MainCamera"] = virtualLiveController5.Stage.MainCamera.gameObject;
			VirtualLiveController virtualLiveController6 = controller;
			TimelineBindingObject["MonitorCamera"] = virtualLiveController6.Stage.SubCamera.gameObject;
			global::Sekai.Core.Graphics.PostEffectV2 postEffect = controller.Stage.MainCamera.PostEffect;
			if (postEffect != null)
			{
				for (int num = 0; num < PostEffectTrackNames.Count; num++)
				{
					TimelineBindingObject[PostEffectTrackNames[num]] = postEffect;
				}
			}
			global::CP.GameObjectUtility.ChangeLayer(root.gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
		}

		public void BindObjects(global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableDirector> playableDirectors, global::Sekai.Core.MusicVideoData musicVideoData, StageModelData stageModelData, global::Sekai.LivePerformance.VirtualLiveAddonSettings addonSettings, int[] character3dIds)
		{
			global::Sekai.VLPlayer.VLTimelineMutes.Restore(playableDirectors);
			StageObject stageObject = controller.Stage.SpawnStage(stageModelData, null, addonSettings, useMcExtension: false);
			stageObject.stage.gameObject.transform.SetParent(root, worldPositionStays: false);
			stageObject.stage.gameObject.SetActive(value: true);
			TimelineBindingObject["Stage"] = stageObject.stage;
			global::Sekai.Timeline.Common.ControlGroupBase[] componentsInChildren = stageObject.stage.GetComponentsInChildren<global::Sekai.Timeline.Common.ControlGroupBase>();
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.Timeline.Common.ControlGroupBase controlGroupBase = componentsInChildren[(nint)num];
					TimelineBindingObject[controlGroupBase.name] = controlGroupBase;
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			if (stageObject.decorations.Length >= 1)
			{
				int num3 = 0;
				while (true)
				{
					string key = "StageDecoration" + num3;
					stageObject.decorations[num3].gameObject.transform.SetParent(root, worldPositionStays: false);
					stageObject.decorations[num3].gameObject.SetActive(value: true);
					int num4 = stageObject.decorations.Length;
					if ((uint)num3 >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> dictionary = TimelineBindingObject;
					if (dictionary == null)
					{
						throw new global::System.NullReferenceException();
					}
					dictionary[key] = stageObject.decorations[num3];
					global::Sekai.Timeline.Common.ControlGroupBase[] componentsInChildren2 = stageObject.decorations[num3].GetComponentsInChildren<global::Sekai.Timeline.Common.ControlGroupBase>();
					if (componentsInChildren2.Length >= 1)
					{
						long num5 = 0L;
						int num6 = 0;
						while (true)
						{
							global::Sekai.Timeline.Common.ControlGroupBase controlGroupBase2 = componentsInChildren2[(nint)num5];
							TimelineBindingObject[controlGroupBase2.name] = controlGroupBase2;
							if (num6 + 1 >= componentsInChildren2.Length)
							{
								break;
							}
							num5 = (uint)(num6 + 1);
							num6++;
						}
					}
					int num7 = stageObject.decorations.Length;
					if (num3 + 1 >= num7)
					{
						break;
					}
					num3++;
				}
			}
			_characterBindingKeyDictionary.Clear();
			TimelineBindingObject["StageExtention"] = stageObject.extentionModel;
			TimelineBindingObject["MusicExtension"] = stageObject.musicExtensionModel;
			VirtualLiveController virtualLiveController = controller;
			TimelineBindingObject["SubCamera"] = virtualLiveController.Stage.SubCameraRootObject;
			global::Sekai.Core.CharacterInfo[] array = musicVideoData.CharacterInfos.Where((global::Sekai.Core.CharacterInfo info) => !info.IsInsertCharacter).ToArray();
			global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableDirector>.Enumerator enumerator;
			if (array.Count() >= 1)
			{
				int num8 = 0;
				while (true)
				{
					global::Sekai.VirtualLiveBootData bootData = controller.BootData;
					if (bootData == null)
					{
						throw new global::System.NullReferenceException();
					}
					if ((uint)num8 >= (uint)character3dIds.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.Dictionary<int, global::Sekai.LiveCharacterModelData> characterModelDataDict = bootData.CharacterModelDataDict;
					if (characterModelDataDict == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Sekai.LiveCharacterModelData liveCharacterModelData = characterModelDataDict[character3dIds[num8]];
					if ((uint)num8 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (liveCharacterModelData == null)
					{
						throw new global::System.NullReferenceException();
					}
					string characterKey = GetCharacterKey(((global::Sekai.Core.CharacterInfo)array[num8]).MotionInfo, liveCharacterModelData.Character, num8);
					IStageManager stage = controller.Stage;
					if ((uint)num8 >= (uint)character3dIds.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (stage == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Sekai.Core.CharacterModel characterModel = stage.SpawnCharacter(character3dId: character3dIds[num8], i: num8);
					characterModel.gameObject.transform.SetParent(root, worldPositionStays: false);
					_characterBindingKeyDictionary[num8] = characterKey;
					global::UnityEngine.Transform transform = characterModel.gameObject.transform;
					global::UnityEngine.Vector3 position = characterModel.gameObject.transform.position;
					global::UnityEngine.Vector3 position2 = characterModel.gameObject.transform.position;
					float depthMusicVideoOffset = controller.BootData.VirtualLiveSettingData.DepthMusicVideoOffset;
					transform.position = new global::UnityEngine.Vector3
					{
						x = position.x,
						y = position2.y,
						z = depthMusicVideoOffset
					};
					characterModel.gameObject.SetActive(value: true);
					TimelineBindingObject[characterKey] = characterModel.gameObject;
					characterModel.SetupShadowController();
					VirtualLiveController virtualLiveController2 = controller;
					global::Sekai.Core.CharacterShadowController shadowController = characterModel.ShadowController;
					shadowController.SetTargetLight(virtualLiveController2.Stage.CharacterShadowLight.transform);
					TimelineBindingObject[shadowController.name + "_VL"] = shadowController;
					if ((uint)num8 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num9 = (uint)num8;
					int num10 = 0;
					int num11 = 0;
					while (num10 < ((global::Sekai.Core.CharacterInfo)array[(nint)num9]).MusicItemInfos.Length)
					{
						string text = "MusicItem" + num8 + "_" + num11;
						string key2 = text + "_Opacity";
						global::Sekai.Core.MusicItemInfo[] musicItemInfos = ((global::Sekai.Core.CharacterInfo)array[num8]).MusicItemInfos;
						int num12 = musicItemInfos.Length;
						VirtualLiveController virtualLiveController3 = controller;
						global::Sekai.Core.MusicItemInfo musicItemInfo = musicItemInfos[num11];
						global::Sekai.Core.MusicItemModel musicItemModel = virtualLiveController3.VlResource.GetMusicItemModel(musicItemInfo.Id);
						musicItemModel.gameObject.transform.SetParent(root, worldPositionStays: false);
						global::UnityEngine.Transform transform2 = musicItemModel.gameObject.transform;
						global::UnityEngine.Vector3 position3 = musicItemModel.gameObject.transform.position;
						global::UnityEngine.Vector3 position4 = musicItemModel.gameObject.transform.position;
						float depthMusicVideoOffset2 = controller.BootData.VirtualLiveSettingData.DepthMusicVideoOffset;
						transform2.position = new global::UnityEngine.Vector3
						{
							x = position3.x,
							y = position4.y,
							z = depthMusicVideoOffset2
						};
						musicItemModel.gameObject.SetActive(value: true);
						musicItemModel.FormationId = num8;
						musicItemModel.Setup(characterModel.Height, characterModel.HeelOffset);
						musicItemModel.SetUseNonDefaultShader((musicItemInfo.UseNonDefaultShader ? 1uL : 0uL) << 32 != 0L);
						TimelineBindingObject[text] = musicItemModel.gameObject;
						TimelineBindingObject[key2] = musicItemModel;
						if ((uint)num8 < (uint)array.Length)
						{
							num9 = (uint)num8;
							num10 = num11 + 1;
							num11++;
							continue;
						}
						throw new global::System.IndexOutOfRangeException();
					}
					bool flag = controller.LockOnModule.CheckAndSwapTargetIfSameCharacter(new LockOnModule.TargetDescription
					{
						characterModel = characterModel
					});
					string key3 = $"Water Eye Track {num8}";
					TimelineBindingObject[key3] = characterModel;
					string springBoneControlTrackName = global::Sekai.Core.Setup3DUtility.TimelineTrackNames.GetSpringBoneControlTrackName(num8, isInsert: false);
					TimelineBindingObject[springBoneControlTrackName] = characterModel;
					int num13 = array.Count();
					if (num8 + 1 >= num13)
					{
						break;
					}
					num8++;
				}
				enumerator = playableDirectors.GetEnumerator();
			}
			else
			{
				enumerator = playableDirectors.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					global::UnityEngine.Playables.PlayableDirector current = enumerator.Current;
					foreach (global::UnityEngine.Playables.PlayableBinding output in (current.playableAsset as global::UnityEngine.Timeline.TimelineAsset).outputs)
					{
						current.SetGenericBinding(output.sourceObject, (!TimelineBindingObject.ContainsKey(output.streamName)) ? null : TimelineBindingObject[output.streamName]);
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			global::Sekai.Core.Setup3DUtility.SetupVirtualLiveUtility.MuteMVPerformTracks(playableDirectors, controller.Stage.MainCamera, PostEffectTrackNames);
			global::CP.GameObjectUtility.ChangeLayer(root.gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
		}

		public void MCBindObjects(global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableDirector> playableDirectors, StageObject stageObject)
		{
			global::Sekai.VLPlayer.VLTimelineMutes.Restore(playableDirectors);
			TimelineBindingObject["Stage"] = stageObject.stage;
			global::Sekai.Timeline.Common.ControlGroupBase[] componentsInChildren = stageObject.stage.GetComponentsInChildren<global::Sekai.Timeline.Common.ControlGroupBase>();
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.Timeline.Common.ControlGroupBase controlGroupBase = componentsInChildren[(nint)num];
					TimelineBindingObject[controlGroupBase.name] = controlGroupBase;
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			if (stageObject.decorations != null && 0 < stageObject.decorations.Length)
			{
				int num3 = 0;
				while (true)
				{
					string key = "StageDecoration" + num3;
					stageObject.decorations[num3].gameObject.transform.SetParent(root, worldPositionStays: false);
					stageObject.decorations[num3].gameObject.SetActive(value: true);
					int num4 = stageObject.decorations.Length;
					if ((uint)num3 >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> dictionary = TimelineBindingObject;
					if (dictionary == null)
					{
						throw new global::System.NullReferenceException();
					}
					dictionary[key] = stageObject.decorations[num3];
					global::Sekai.Timeline.Common.ControlGroupBase[] componentsInChildren2 = stageObject.decorations[num3].GetComponentsInChildren<global::Sekai.Timeline.Common.ControlGroupBase>();
					if (componentsInChildren2.Length >= 1)
					{
						long num5 = 0L;
						int num6 = 0;
						while (true)
						{
							global::Sekai.Timeline.Common.ControlGroupBase controlGroupBase2 = componentsInChildren2[(nint)num5];
							TimelineBindingObject[controlGroupBase2.name] = controlGroupBase2;
							if (num6 + 1 >= componentsInChildren2.Length)
							{
								break;
							}
							num5 = (uint)(num6 + 1);
							num6++;
						}
					}
					int num7 = stageObject.decorations.Length;
					if (num3 + 1 < num7)
					{
						num3++;
						continue;
					}
					break;
				}
			}
			TimelineBindingObject["StageExtention"] = stageObject.extentionModel;
			TimelineBindingObject["MusicExtension"] = stageObject.musicExtensionModel;
			_characterBindingKeyDictionary.Clear();
			foreach (global::UnityEngine.Playables.PlayableDirector playableDirector in playableDirectors)
			{
				foreach (global::UnityEngine.Playables.PlayableBinding output in (playableDirector.playableAsset as global::UnityEngine.Timeline.TimelineAsset).outputs)
				{
					if ((uint)output.streamName.IndexOf("Stage", 0, global::System.StringComparison.OrdinalIgnoreCase) >> 31 << 31 != 0)
					{
						UnityEngine.Object sourceObject = output.sourceObject;
						global::UnityEngine.Timeline.TrackAsset trackAsset = ((sourceObject is null || !(sourceObject is global::UnityEngine.Timeline.TrackAsset)) ? null : (sourceObject as global::UnityEngine.Timeline.TrackAsset));
						if ((bool)trackAsset)
						{
							trackAsset.muted = true;
						}
					}
					else
					{
						playableDirector.SetGenericBinding(output.sourceObject, (!TimelineBindingObject.ContainsKey(output.streamName)) ? null : TimelineBindingObject[output.streamName]);
					}
				}
			}
			global::Sekai.Core.Setup3DUtility.SetupVirtualLiveUtility.MuteMVPerformTracks(playableDirectors, controller.Stage.MainCamera, PostEffectTrackNames);
			global::CP.GameObjectUtility.ChangeLayer(root.gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
		}

		public void MCMeshTrackCharacterMute(global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableDirector> playableDirectors)
		{
			foreach (global::UnityEngine.Playables.PlayableDirector playableDirector in playableDirectors)
			{
				foreach (global::UnityEngine.Timeline.TrackAsset item in from track in (playableDirector.playableAsset as global::UnityEngine.Timeline.TimelineAsset).GetOutputTracks()
					where track is not null && track is global::Sekai.LivePerformance.MeshTrack && !(track as global::Sekai.LivePerformance.MeshTrack).mutedInHierarchy
					select track)
				{
					foreach (global::UnityEngine.Timeline.TimelineClip item2 in item.GetClips().Where((global::UnityEngine.Timeline.TimelineClip clip) =>
					{
						UnityEngine.Object asset = clip.asset;
						if (asset is not null)
						{
							bool flag = asset is global::Sekai.LivePerformance.MeshClip;
							if (!flag)
							{
								return false;
							}
							global::Sekai.LivePerformance.MeshClip meshClip = asset as global::Sekai.LivePerformance.MeshClip;
							return flag;
						}
						return false;
					}))
					{
						global::Sekai.LivePerformance.MeshBehaviour behaviour = (item2.asset as global::Sekai.LivePerformance.MeshClip).Behaviour;
						if (_characterBindingKeyDictionary.TryGetValue(behaviour.characterID, out var _))
						{
							item.muted = true;
						}
						else
						{
							behaviour.SetTarget(controller.Stage.Root, global::UnityEngine.Vector3.one);
						}
					}
				}
			}
		}

		public void BindClipObjects(global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableDirector> playableDirectors)
		{
			foreach (global::UnityEngine.Playables.PlayableDirector playableDirector in playableDirectors)
			{
				global::UnityEngine.Timeline.TimelineAsset timelineAsset = playableDirector.playableAsset as global::UnityEngine.Timeline.TimelineAsset;
				foreach (global::UnityEngine.Timeline.TrackAsset item in from track in timelineAsset.GetOutputTracks()
					where track is not null && track is global::Sekai.LivePerformance.EffectTrack && !(track as global::Sekai.LivePerformance.EffectTrack).mutedInHierarchy
					select track)
				{
					foreach (global::UnityEngine.Timeline.TimelineClip item2 in item.GetClips().Where((global::UnityEngine.Timeline.TimelineClip clip) =>
					{
						UnityEngine.Object asset = clip.asset;
						if (asset is not null)
						{
							bool flag = asset is global::Sekai.LivePerformance.EffectClip;
							if (!flag)
							{
								return false;
							}
							global::Sekai.LivePerformance.EffectClip effectClip = asset as global::Sekai.LivePerformance.EffectClip;
							return flag;
						}
						return false;
					}))
					{
						global::Sekai.LivePerformance.EffectBehaviour behaviour = (item2.asset as global::Sekai.LivePerformance.EffectClip).Behaviour;
						if (_characterBindingKeyDictionary.TryGetValue(behaviour.characterID, out var value))
						{
							UnityEngine.Object obj = TimelineBindingObject[value];
							global::Sekai.Core.CharacterModel characterModel = ((obj is null || !(obj is global::UnityEngine.GameObject)) ? null : (obj as global::UnityEngine.GameObject).GetComponent<global::Sekai.Core.CharacterModel>());
							if (characterModel != null)
							{
								behaviour.SetParent(characterModel.PositionNote);
							}
						}
						else
						{
							behaviour.SetParent(controller.Stage.Root);
						}
					}
				}
				foreach (global::UnityEngine.Timeline.TrackAsset item3 in from track in timelineAsset.GetOutputTracks()
					where track is not null && track is global::Sekai.LivePerformance.MeshTrack && !(track as global::Sekai.LivePerformance.MeshTrack).mutedInHierarchy
					select track)
				{
					foreach (global::UnityEngine.Timeline.TimelineClip item4 in item3.GetClips().Where((global::UnityEngine.Timeline.TimelineClip clip) =>
					{
						UnityEngine.Object asset = clip.asset;
						if (asset is not null)
						{
							bool flag = asset is global::Sekai.LivePerformance.MeshClip;
							if (!flag)
							{
								return false;
							}
							global::Sekai.LivePerformance.MeshClip meshClip = asset as global::Sekai.LivePerformance.MeshClip;
							return flag;
						}
						return false;
					}))
					{
						global::Sekai.LivePerformance.MeshBehaviour behaviour2 = (item4.asset as global::Sekai.LivePerformance.MeshClip).Behaviour;
						if (_characterBindingKeyDictionary.TryGetValue(behaviour2.characterID, out var value2))
						{
							UnityEngine.Object obj2 = TimelineBindingObject[value2];
							global::Sekai.Core.CharacterModel characterModel2 = ((obj2 is null || !(obj2 is global::UnityEngine.GameObject)) ? null : (obj2 as global::UnityEngine.GameObject).GetComponent<global::Sekai.Core.CharacterModel>());
							if (characterModel2 != null)
							{
								behaviour2.SetTarget(characterModel2.PositionNote, global::UnityEngine.Vector3.one);
							}
						}
						else
						{
							behaviour2.SetTarget(controller.Stage.Root, global::UnityEngine.Vector3.one);
						}
					}
				}
			}
		}

		public void ReleaseClipObjects(global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableDirector> playableDirectors)
		{
			foreach (global::UnityEngine.Playables.PlayableDirector playableDirector in playableDirectors)
			{
				foreach (global::UnityEngine.Timeline.TrackAsset item in from track in (playableDirector.playableAsset as global::UnityEngine.Timeline.TimelineAsset).GetOutputTracks()
					where track is not null && track is global::Sekai.LivePerformance.EffectTrack && !(track as global::Sekai.LivePerformance.EffectTrack).mutedInHierarchy
					select track)
				{
					(item as global::Sekai.LivePerformance.EffectTrack).DestroyEffects();
				}
			}
		}

		private string GetCharacterKey(global::Sekai.Core.MotionInfo motionInfo, global::Sekai.MasterGameCharacter character, int index)
		{
			if (character != null)
			{
				if (motionInfo.MotionType == global::Sekai.Core.MotionType.Gender)
				{
					return string.Format("Character{0}_{1}", index, (!character.IsFigureMan) ? "Female" : "Male");
				}
				return $"Character{index}";
			}
			return string.Empty;
		}

		public void UnbindObjects(global::Sekai.Core.MusicVideoData musicVideoData, StageModelData stageModelData, int[] character3dIds)
		{
			if (TimelineBindingObject.ContainsKey("Stage") && TimelineBindingObject["Stage"] != null)
			{
				UnityEngine.Object obj = TimelineBindingObject["Stage"];
				bool flag = TimelineBindingObject.Remove("Stage");
			}
			global::Sekai.Timeline.Common.ControlGroupBase[] array = TimelineBindingObject.OfType<global::Sekai.Timeline.Common.ControlGroupBase>().ToArray();
			int num;
			if (!array.IsNullOrEmpty())
			{
				if (array.Length < 1)
				{
					num = 0;
				}
				else
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						global::Sekai.Timeline.Common.ControlGroupBase controlGroupBase = array[(nint)num2];
						bool flag2 = TimelineBindingObject.Remove(controlGroupBase.name);
						if (num3 + 1 >= array.Length)
						{
							break;
						}
						num2 = (uint)(num3 + 1);
						num3++;
					}
					num = 0;
				}
			}
			else
			{
				num = 0;
			}
			while (true)
			{
				string key = "StageDecoration" + num;
				if (TimelineBindingObject.ContainsKey(key) && TimelineBindingObject[key] != null)
				{
					UnityEngine.Object obj2 = TimelineBindingObject[key];
					bool flag3 = TimelineBindingObject.Remove(key);
				}
				if (num + 1 >= 3)
				{
					break;
				}
				num++;
			}
			if (TimelineBindingObject.ContainsKey("StageExtention") && TimelineBindingObject["StageExtention"] != null)
			{
				bool flag4 = TimelineBindingObject.Remove("StageExtention");
			}
			global::Sekai.Core.CharacterInfo[] array2 = musicVideoData.CharacterInfos.Where((global::Sekai.Core.CharacterInfo info) => !info.IsInsertCharacter).ToArray();
			VirtualLiveController virtualLiveController = controller;
			int num4 = 0;
			long num5 = 0L;
			int num6 = 0;
			while (num4 < array2.Length)
			{
				global::Sekai.VirtualLiveBootData bootData = virtualLiveController.BootData;
				if (bootData == null)
				{
					throw new global::System.NullReferenceException();
				}
				if ((uint)num4 >= (uint)character3dIds.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<int, global::Sekai.LiveCharacterModelData> characterModelDataDict = bootData.CharacterModelDataDict;
				if (characterModelDataDict == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::Sekai.LiveCharacterModelData liveCharacterModelData = characterModelDataDict[character3dIds[(nint)num5]];
				if ((uint)num6 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (liveCharacterModelData == null)
				{
					throw new global::System.NullReferenceException();
				}
				string characterKey = GetCharacterKey(((global::Sekai.Core.CharacterInfo)array2[num6]).MotionInfo, liveCharacterModelData.Character, num6);
				if (TimelineBindingObject.ContainsKey(characterKey) && TimelineBindingObject[characterKey] != null)
				{
					UnityEngine.Object obj3 = TimelineBindingObject[characterKey];
					bool flag5 = TimelineBindingObject.Remove(characterKey);
					(obj3 as global::UnityEngine.GameObject).gameObject.transform.position = global::UnityEngine.Vector3.zero;
				}
				int num7 = 0;
				while (true)
				{
					string key2 = "MusicItem" + num6 + "_" + num7;
					if (TimelineBindingObject.ContainsKey(key2) && TimelineBindingObject[key2] != null)
					{
						UnityEngine.Object obj4 = TimelineBindingObject[key2];
						global::UnityEngine.GameObject gameObject = ((obj4 is null) ? null : (obj4 as global::UnityEngine.GameObject));
						bool flag6 = TimelineBindingObject.Remove(key2);
						gameObject.gameObject.transform.position = global::UnityEngine.Vector3.zero;
						controller.VlResource.RecycleObject(gameObject);
					}
					if (num7 + 1 >= 3)
					{
						break;
					}
					num7++;
				}
				virtualLiveController = controller;
				if (virtualLiveController is not null)
				{
					num4 = num6 + 1;
					num5 = (uint)(num6 + 1);
					num6++;
					continue;
				}
				throw new global::System.NullReferenceException();
			}
			bool flag7 = virtualLiveController.LockOnModule.ClearTarget(LockOnModule.ClearTargetType.ModelLost);
			controller.Stage.UnspawnCharacters();
		}
	}
}
