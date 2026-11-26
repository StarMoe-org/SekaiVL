using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CP;
using Sekai.Core;
using Sekai.Core.Live;
using Sekai.Extensions;
using Sekai.Live.Model;
using Sekai.LivePerformance;
using Sekai.Rendering;
using Sekai.Rendering.Setup3DUtility;
using Sekai.Scripts.Core.Common.Setup3D;
using Sekai.Timeline.Common;
using TMPro;
using UnityEngine;

namespace Sekai.Live
{
	public class StageNode : NodeBase
	{
		private global::UnityEngine.GameObject _heightFogObj;

		public override string NodeName { get; } = "Stage";

		protected override global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> TimelineBindingObject { get; set; }

		public override void OnLoad(global::Sekai.Core.RuntimeMusicVideoData runtimeMvData, global::Sekai.Core.MusicVideoData mvData, global::Sekai.Core.MusicVideoData parentMvData)
		{
			global::Sekai.Core.StageDecorationInfo[] stageDecorationInfos = mvData.StageInfo.StageDecorationInfos;
			if (mvData.StageInfo.InheritStage)
			{
				global::Sekai.Core.PenlightInfo penlightInfo = mvData.StageInfo.PenlightInfo;
				bool enablePlanarReflection = mvData.StageInfo.EnablePlanarReflection;
				bool enablePlanarReflectionSorting = mvData.StageInfo.EnablePlanarReflectionSorting;
				bool skipBaseStageLoad = mvData.StageInfo.SkipBaseStageLoad;
				if (parentMvData == null)
				{
					global::CP.LogUtility.LogError($"ステージ引き継ぎが設定されていますが、元MVデータがnullです。id={mvData.Id}");
				}
				else
				{
					int id = parentMvData.StageInfo.Id;
					bool overrideTexture = parentMvData.StageInfo.OverrideTexture;
					bool enableWaterCaustics = parentMvData.StageInfo.EnableWaterCaustics;
					bool enableHeightFog = parentMvData.StageInfo.EnableHeightFog;
					global::Sekai.Core.StageDecorationInfo[] stageDecorationInfos2 = parentMvData.StageInfo.StageDecorationInfos;
					bool enableEffectDistortion = parentMvData.StageInfo.EnableEffectDistortion;
					bool enableLensFlare = parentMvData.StageInfo.EnableLensFlare;
					int[] additionalOverrideTextureMusicVideoIds = new int[1] { parentMvData.Id };
					global::Sekai.Core.StageInfo stageInfo = default;
					mvData.StageInfo = new global::Sekai.Core.StageInfo(id, overrideTexture: true, penlightInfo, stageDecorationInfos, enableLensFlare, enableWaterCaustics, enableHeightFog, enablePlanarReflection, enablePlanarReflectionSorting, enableEffectDistortion, inheritStage: true, additionalOverrideTextureMusicVideoIds, overrideTexture, stageDecorationInfos2, skipBaseStageLoad);
				}
			}
			OnLoad(runtimeMvData, mvData);
		}

		public override void OnLoad(global::Sekai.Core.RuntimeMusicVideoData runtimeMvData, global::Sekai.Core.MusicVideoData mvData)
		{
			global::Sekai.Core.StageInfo stageInfo = mvData.StageInfo;
			bool overrideTexture = mvData.StageInfo.OverrideTexture;
			global::Sekai.Core.StageDecorationInfo[] stageDecorationInfos = mvData.StageInfo.StageDecorationInfos;
			bool enableLensFlare = mvData.StageInfo.EnableLensFlare;
			bool enableHeightFog = mvData.StageInfo.EnableHeightFog;
			bool enableEffectDistortion = mvData.StageInfo.EnableEffectDistortion;
			global::Sekai.Core.StageDecorationInfo[] additionalStageDecorationInfos = mvData.StageInfo.AdditionalStageDecorationInfos;
			bool skipBaseStageLoad = mvData.StageInfo.SkipBaseStageLoad;
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> dictionary = ((!overrideTexture) ? null : global::Sekai.Core.StageFactory.CreateOverrideTextureDict(mvData.Id, stageInfo));
			global::Sekai.Core.CharacterAdjuster.CharacterAdjustData[] array = new global::Sekai.Core.CharacterAdjuster.CharacterAdjustData[mvData.CharacterInfos.Length];
			float[] array2 = new float[runtimeMvData.Members.Length];
			global::Sekai.Core.CharacterInfo[] characterInfos;
			long num3;
			long num4;
			long num5;
			if (0 < runtimeMvData.Members.Length)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array2[(nint)num] = runtimeMvData.Members[(nint)num].Character.height;
					if (runtimeMvData.Members == null)
					{
						throw new global::System.NullReferenceException();
					}
					if (num2 + 1 < runtimeMvData.Members.Length)
					{
						num++;
						num2++;
						continue;
					}
					break;
				}
				characterInfos = mvData.CharacterInfos;
				num3 = 8L;
				num4 = 0L;
				num5 = 0L;
			}
			else
			{
				characterInfos = mvData.CharacterInfos;
				num3 = 8L;
				num4 = 0L;
				num5 = 0L;
			}
			while (true)
			{
				int num6 = characterInfos.Length;
				if (num3 + -8L >= num6)
				{
					break;
				}
				int num7 = array2.Length;
				if (num3 + -8L >= num7)
				{
					break;
				}
				if ((uint)(num3 + -8L) >= (uint)num6)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(num3 + -8L) >= (uint)num7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.Core.CharacterAdjuster.CharacterAdjustData characterAdjustData = new global::Sekai.Core.CharacterAdjuster.CharacterAdjustData(((global::Sekai.Core.CharacterInfo)characterInfos[(nint)num4]).Id, array2[(nint)(num3 + -8L)]);
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (characterAdjustData != null && !(characterAdjustData is global::Sekai.Core.CharacterAdjuster.CharacterAdjustData))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				if ((uint)(num3 + -8L) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num5] = characterAdjustData;
				characterInfos = mvData.CharacterInfos;
				num3++;
				num4++;
				num5++;
			}
			global::Sekai.Live.Model.MusicVideoModel instance = global::Sekai.Live.Model.MusicVideoModel.Instance;
			if (instance.current3DType == global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.VirtualLive)
			{
				global::Sekai.LivePerformance.VirtualLiveAddonSettings vLAddonSettings = instance.GetVLAddonSettings(mvData.Id);
				if ((((vLAddonSettings is not null && vLAddonSettings.SkipBaseStageLoad) ? 1 : 0) ^ 1) != 0)
				{
					goto IL_05cd;
				}
			}
			else if (!skipBaseStageLoad)
			{
				goto IL_05cd;
			}
			global::UnityEngine.Transform transform;
			global::UnityEngine.GameObject gameObject;
			if (enableLensFlare)
			{
				transform = Transform;
				gameObject = null;
			}
			else
			{
				gameObject = null;
				goto IL_0731;
			}
			IL_06e0:
			global::UnityEngine.GameObject targetObject = global::Sekai.Core.StageFactory.LoadLensFlareManager(transform);
			bool flag;
			if (enableHeightFog)
			{
				flag = true;
				goto IL_076b;
			}
			flag = true;
			IL_08b3:
			bool enablePlanarReflection = mvData.StageInfo.EnablePlanarReflection;
			global::Sekai.Rendering.PlanarReflectionPass.Instance.EnablePlanarReflection = enablePlanarReflection;
			global::Sekai.Rendering.PlanarReflectionPass.Instance.SetShaderEnableKeyword(enablePlanarReflection);
			if (enablePlanarReflection)
			{
				global::Sekai.Rendering.PlanarReflectionPass.Instance.EnableObjectTransparentSorting = mvData.StageInfo.EnablePlanarReflectionSorting;
			}
			global::Sekai.Rendering.EffectDistortionManager instance2 = global::Sekai.Rendering.EffectDistortionManager.Instance;
			instance2.EnableUseEffectDistortion |= enableEffectDistortion;
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> list = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
			int alreadyInstancedCount;
			if (stageDecorationInfos.IsNullOrEmpty())
			{
				alreadyInstancedCount = 0;
			}
			else
			{
				list = global::Sekai.Core.StageFactory.LoadStageDecorations(stageDecorationInfos, Transform, 0);
				alreadyInstancedCount = list.Count;
			}
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> list2 = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
			if (!additionalStageDecorationInfos.IsNullOrEmpty())
			{
				list2 = global::Sekai.Core.StageFactory.LoadStageDecorations(additionalStageDecorationInfos, Transform, alreadyInstancedCount);
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (overrideTexture)
				{
					foreach (global::UnityEngine.GameObject item in list2)
					{
						global::UnityEngine.GameObject gameObject2 = global::Sekai.Core.StageFactory.OverrideStageTextures(item, dictionary, runtimeMvData.isCutIn, dictionary);
					}
				}
			}
			list.AddRange(list2);
			if (list.Count >= 1)
			{
				int num8 = 0;
				while (true)
				{
					global::UnityEngine.GameObject gameObject3 = list[num8];
					global::Sekai.Core.CharacterAdjuster.AdjustGameObjects(gameObject3, array);
					TimelineBindingObject[gameObject3.name] = gameObject3;
					global::TMPro.TextMeshPro[] array3 = (from o in gameObject3.GetComponentsInChildren<global::TMPro.TextMeshPro>()
						where global::System.Text.RegularExpressions.Regex.IsMatch(o.name, "TypeWriter[0-9]{1,}") || global::System.Text.RegularExpressions.Regex.IsMatch(o.name, "TextOverwrite[0-9]{1,}")
						select o).ToArray();
					int num9 = array3.Length;
					if (num9 >= 1)
					{
						int num10 = 0;
						long num11 = 0L;
						while (true)
						{
							if ((uint)num10 >= (uint)num9)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::TMPro.TextMeshPro textMeshPro = array3[(nint)num11];
							TimelineBindingObject[textMeshPro.gameObject.name] = textMeshPro;
							num9 = array3.Length;
							if (num10 + 1 >= num9)
							{
								break;
							}
							num11 = (uint)(num10 + 1);
							num10++;
						}
					}
					global::Sekai.Core.Live.StageObjDrawCameraSelectController[] componentsInChildren = gameObject3.GetComponentsInChildren<global::Sekai.Core.Live.StageObjDrawCameraSelectController>(includeInactive: true);
					int num12 = componentsInChildren.Length;
					if (num12 >= 1)
					{
						int num13 = 0;
						long num14 = 0L;
						int num15 = 0;
						while (true)
						{
							if ((uint)num13 >= (uint)num12)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							global::Sekai.Core.Live.StageObjDrawCameraSelectController value = componentsInChildren[(nint)num14];
							TimelineBindingObject["StageObjDrawCameraSelectTrack" + num15] = value;
							num12 = componentsInChildren.Length;
							if (num15 + 1 >= num12)
							{
								break;
							}
							num13 = num15 + 1;
							num14 = (uint)(num15 + 1);
							num15++;
						}
					}
					BindControlGroup(gameObject3);
					if (num8 + 1 >= list.Count)
					{
						break;
					}
					num8++;
				}
			}
			if (enablePlanarReflection)
			{
				global::Sekai.Rendering.WaterSurfaceController waterSurfaceController = gameObject?.GetComponentInChildren<global::Sekai.Rendering.WaterSurfaceController>(includeInactive: true);
				if (waterSurfaceController == null)
				{
					foreach (global::UnityEngine.GameObject item2 in list)
					{
						waterSurfaceController = item2.GetComponentInChildren<global::Sekai.Rendering.WaterSurfaceController>(includeInactive: true);
						if (!(waterSurfaceController != null))
						{
							continue;
						}
						break;
					}
				}
				if (waterSurfaceController != null)
				{
					TimelineBindingObject["WaterSurface"] = waterSurfaceController;
				}
			}
			if (gameObject != null)
			{
				global::CP.GameObjectUtility.ChangeLayer(gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
			}
			foreach (global::UnityEngine.GameObject item3 in list)
			{
				global::CP.GameObjectUtility.ChangeLayer(item3, global::Sekai.LayerID.LiveMV, includeChildren: true);
			}
			if (flag)
			{
				global::CP.GameObjectUtility.ChangeLayer(targetObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
			}
			if (enableHeightFog)
			{
				global::CP.GameObjectUtility.ChangeLayer(_heightFogObj, global::Sekai.LayerID.MainCamera, includeChildren: false);
			}
			global::Sekai.Live.Model.MusicVideoStageModel stageModel = new global::Sekai.Live.Model.MusicVideoStageModel(gameObject, list.ToArray(), null);
			global::Sekai.Live.Model.MusicVideoModel instance3 = global::Sekai.Live.Model.MusicVideoModel.Instance;
			if (!runtimeMvData.isCutIn)
			{
				instance3.RegisterMainStageModel(stageModel);
			}
			else
			{
				instance3.RegisterCutInStageModel(stageModel, runtimeMvData.cutInOrder);
			}
			return;
			IL_05cd:
			gameObject = global::Sekai.Core.StageFactory.LoadBaseStage(stageInfo, "Stage", Transform);
			if (dictionary != null)
			{
				global::UnityEngine.GameObject gameObject4 = global::Sekai.Core.StageFactory.OverrideStageTextures(gameObject, dictionary, runtimeMvData.isCutIn, dictionary);
			}
			TimelineBindingObject[gameObject.name] = gameObject;
			BindControlGroup(gameObject);
			global::Sekai.Core.CharacterAdjuster.AdjustGameObjects(gameObject, array);
			if (enableLensFlare)
			{
				transform = gameObject.transform;
				goto IL_06e0;
			}
			IL_0731:
			if (enableHeightFog)
			{
				flag = false;
				targetObject = null;
			}
			else
			{
				flag = false;
				targetObject = null;
				goto IL_08b3;
			}
			IL_076b:
			global::Sekai.Live.Model.MusicVideoModel instance4 = global::Sekai.Live.Model.MusicVideoModel.Instance;
			global::Sekai.Live.Model.MusicVideoCameraModel.MusicVideoMainCameraModel mainCameraModel = instance4.MainCameraModel.MainCameraModel;
			global::Sekai.SekaiDirectionalLight directionalLight = instance4.MainLightModel.DirectionalLight;
			_heightFogObj = global::Sekai.Core.StageFactory.LoadHeightFog(targetCamera: mainCameraModel.MainCamera, dirLightTransform: directionalLight.transform, mvId: mvData.Id, rootTransform: Transform, isCutIn: runtimeMvData.isCutIn);
			if (_heightFogObj != null)
			{
				global::Sekai.Rendering.HeightFogController component = _heightFogObj.GetComponent<global::Sekai.Rendering.HeightFogController>();
				if (component != null)
				{
					TimelineBindingObject[_heightFogObj.name] = component;
				}
			}
			goto IL_08b3;
		}

		private void SetupStageDecoration(global::Sekai.Core.StageInfo stageInfo, global::Sekai.Core.StageDecorationInfo[] stageDecorationInfos, global::System.Collections.Generic.List<global::UnityEngine.GameObject> stageDecorationObjs, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D> overrideTextureDict, bool overrideTexture)
		{
			if (stageDecorationObjs == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (stageDecorationInfos.Length < 1)
			{
				return;
			}
			int count = stageDecorationObjs.Count;
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.Core.StageDecorationInfo stageDecorationInfo = stageDecorationInfos[(nint)num];
				global::UnityEngine.GameObject gameObject = global::Sekai.Core.StageFactory.LoadStageDecoration(stageName: "StageDecoration" + (count + num2), root: Transform, decorationId: stageDecorationInfo.Id, worldPositionStays: false);
				if (overrideTexture && stageInfo.OverrideTexture)
				{
					global::UnityEngine.GameObject gameObject2 = global::Sekai.Core.StageFactory.OverrideStageTextures(gameObject, overrideTextureDict, isCutin: true, overrideTextureDict);
				}
				stageDecorationObjs[num2] = gameObject;
				if (num + 1L >= stageDecorationInfos.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void BindControlGroup(global::UnityEngine.GameObject stage)
		{
			global::Sekai.Timeline.Common.ControlGroupBase[] componentsInChildren = stage.GetComponentsInChildren<global::Sekai.Timeline.Common.ControlGroupBase>();
			int num = componentsInChildren.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.Timeline.Common.ControlGroupBase controlGroupBase = componentsInChildren[(nint)num3];
				TimelineBindingObject[controlGroupBase.name] = controlGroupBase;
				num = componentsInChildren.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		public override void Unload()
		{
			base.Unload();
			if (_heightFogObj != null)
			{
				UnityEngine.Object.Destroy(_heightFogObj);
			}
			if (global::Sekai.Scripts.Core.Common.Setup3D.SetupFlipBookProjectorUtility.EnableShaderKeyword)
			{
				global::Sekai.Scripts.Core.Common.Setup3D.SetupFlipBookProjectorUtility.ResetFlipBookProjector();
			}
			global::Sekai.Rendering.EffectDistortionManager.Dispose();
		}
	}
}
