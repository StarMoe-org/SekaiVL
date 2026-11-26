using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Sekai.Core.Rendering;
using Sekai.Live.Model;
using Sekai.Rendering.Setup3DUtility;
using UnityEngine;

namespace Sekai.Core.Setup3DUtility
{
	public static class SetupLightUtility
	{
		public enum LightCategory
		{
			GlobalSettings,
			AmbientLight,
			DirectionalLight,
			SpotLight,
			CharacterRimLight,
			CharacterAmbientLight,
			ShadowLight,
			ShadowLight_VL,
			FlareLight,
			PointLight
		}

		public static void BindCharacterPartsAmbientLight(global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> timelineBindingObj, global::Sekai.Core.CharacterModel characterModel, int characterId, bool isInsert)
		{
			timelineBindingObj[TimelineTrackNames.GetCharacterPartsAmbientLight(characterId, isInsert)] = characterModel;
		}

		private static global::UnityEngine.GameObject LoadModel(global::UnityEngine.GameObject prefab, global::UnityEngine.Transform root)
		{
			if (prefab == null)
			{
				global::UnityEngine.Debug.LogError("fail to load " + prefab.name);
			}
			return UnityEngine.Object.Instantiate(prefab, root, worldPositionStays: true);
		}

		private static global::Sekai.Core.Rendering.RenderStagePointLight LoadStagePointLight(global::UnityEngine.Transform root, int lightId)
		{
			global::Sekai.Core.Rendering.RenderStagePointLight renderStagePointLight = global::Sekai.Core.GraphicsUtility.CreateStagePointLight(root);
			renderStagePointLight.gameObject.name = $"StagePointLight{lightId}";
			renderStagePointLight.LightId = lightId;
			return renderStagePointLight;
		}

		private static global::UnityEngine.GameObject LoadSekaiGlobalSettingsModel(global::UnityEngine.Transform root)
		{
			global::Sekai.Core.SekaiGlobalSettings sekaiGlobalSettings = global::Sekai.Core.GraphicsUtility.CreateGlobalSettings(root);
			sekaiGlobalSettings.name = "SekaiGlobalSettings";
			return sekaiGlobalSettings.gameObject;
		}

		private static global::UnityEngine.GameObject LoadSekaiAmbientLight(global::UnityEngine.Transform root)
		{
			global::Sekai.SekaiAmbientLight sekaiAmbientLight = global::Sekai.Core.GraphicsUtility.CreateAmbientLight(root);
			sekaiAmbientLight.name = "AmbientLight";
			return sekaiAmbientLight.gameObject;
		}

		private static global::UnityEngine.GameObject LoadSekaiDirectionalLight(global::UnityEngine.Transform root)
		{
			global::Sekai.SekaiDirectionalLight sekaiDirectionalLight = global::Sekai.Core.GraphicsUtility.CreateDirectionalLight(root);
			sekaiDirectionalLight.name = "DirectionalLight";
			return sekaiDirectionalLight.gameObject;
		}

		private static global::UnityEngine.GameObject LoadSekaiGlobalSpotLight(global::UnityEngine.Transform root)
		{
			global::Sekai.SekaiGlobalSpotLight sekaiGlobalSpotLight = global::Sekai.Core.GraphicsUtility.CreateGlobalSpotLight(root);
			sekaiGlobalSpotLight.name = "GlobalSpotLight";
			return sekaiGlobalSpotLight.gameObject;
		}

		private static global::UnityEngine.GameObject LoadSekaiCharacterAmbientLight(global::UnityEngine.Transform root, int formationId, int trackCharacterNumber, bool isInsert)
		{
			global::Sekai.Core.SekaiCharacterAmbientLight sekaiCharacterAmbientLight = global::Sekai.Core.GraphicsUtility.CreateCharacterAmbientLight(formationId, root);
			sekaiCharacterAmbientLight.name = TimelineTrackNames.GetCharacterAmbientLightName(trackCharacterNumber, isInsert);
			sekaiCharacterAmbientLight.GetComponent<global::Sekai.Core.SekaiCharacterAmbientLight>().FormationId = formationId;
			return sekaiCharacterAmbientLight.gameObject;
		}

		private static global::UnityEngine.GameObject LoadSekaiCharacterRimLight(global::UnityEngine.Transform root, int formationId, int trackCharacterNumber, bool isInsert)
		{
			global::Sekai.Core.SekaiCharacterRimLight sekaiCharacterRimLight = global::Sekai.Core.GraphicsUtility.CreateCharacterRimLight(root);
			sekaiCharacterRimLight.name = TimelineTrackNames.GetCharacterRimLightName(trackCharacterNumber, isInsert);
			sekaiCharacterRimLight.GetComponent<global::Sekai.Core.SekaiCharacterRimLight>().Setup(formationId, global::Sekai.Live.Model.MusicVideoModel.Instance.MainCameraModel.MainCameraModel.MainCamera);
			return sekaiCharacterRimLight.gameObject;
		}

		private static global::UnityEngine.GameObject LoadSekaiGlobalCharacterShadowLight(global::UnityEngine.Transform root)
		{
			global::Sekai.Core.SekaiGlobalCharacterShadowLight sekaiGlobalCharacterShadowLight = global::Sekai.Core.GraphicsUtility.CreateGlobalCharacterShadowLight(root);
			sekaiGlobalCharacterShadowLight.name = "SekaiGlobalCharacterShadowLight";
			return sekaiGlobalCharacterShadowLight.gameObject;
		}

		private static global::UnityEngine.GameObject LoadSekaiFlareLight(global::UnityEngine.Transform root)
		{
			global::Sekai.Core.SekaiFlareLight sekaiFlareLight = global::Sekai.Core.GraphicsUtility.CreateFlareLight(root);
			sekaiFlareLight.name = "FlareLight";
			return sekaiFlareLight.gameObject;
		}

		public static void SetupAndBindLights(global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType setupType, global::Sekai.Core.RuntimeMusicVideoData runtimeMusicVideoData, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> timelineBindingObj, LightCategory[] lightCategories, global::UnityEngine.Transform root, int characterLength = 0, int maxPointLight = 0, int baseStageId = 1)
		{
			SetupAndBindLights(setupType, null, runtimeMusicVideoData, timelineBindingObj, lightCategories, root, characterLength, maxPointLight, baseStageId);
		}

		public static void SetupAndBindLights(global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType setupType, [global::JetBrains.Annotations.CanBeNullAttribute] global::Sekai.Core.MusicVideoData mvData, global::Sekai.Core.RuntimeMusicVideoData runtimeMusicVideoData, global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Object> timelineBindingObj, LightCategory[] lightCategories, global::UnityEngine.Transform root, int characterLength = 0, int maxPointLight = 0, int baseStageId = 1)
		{
			if (lightCategories.Length < 1)
			{
				return;
			}
			long num = 0L;
			global::Sekai.Core.SekaiGlobalSettings sekaiGlobalSettings = null;
			global::Sekai.SekaiAmbientLight ambientLight = null;
			global::Sekai.SekaiDirectionalLight directionalLight = null;
			global::Sekai.SekaiGlobalSpotLight sekaiGlobalSpotLight = null;
			global::Sekai.Core.SekaiCharacterRimLight[] array = null;
			global::Sekai.Core.SekaiCharacterAmbientLight[] array2 = null;
			global::Sekai.Core.SekaiGlobalCharacterShadowLight shadowLights = null;
			global::Sekai.Core.SekaiFlareLight flareLight = null;
			global::Sekai.Core.Rendering.RenderStagePointLight[] array3 = null;
			while (true)
			{
				LightCategory lightCategory = lightCategories[(nint)num];
				if ((uint)lightCategory <= 9u)
				{
					global::UnityEngine.GameObject gameObject;
					string key;
					UnityEngine.Object value;
					switch (lightCategory)
					{
					case LightCategory.PointLight:
					{
						array3 = new global::Sekai.Core.Rendering.RenderStagePointLight[maxPointLight];
						if (maxPointLight < 1)
						{
							break;
						}
						int num2 = 0;
						long num3 = 0L;
						while (true)
						{
							global::Sekai.Core.Rendering.RenderStagePointLight renderStagePointLight = LoadStagePointLight(root, num2);
							timelineBindingObj[renderStagePointLight.name] = renderStagePointLight;
							if (array3 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (renderStagePointLight is global::Sekai.Core.Rendering.RenderStagePointLight)
							{
								array3[(nint)num3] = renderStagePointLight;
								if ((uint)maxPointLight == num3 + 1L)
								{
									break;
								}
								num2++;
								num3++;
								continue;
							}
							throw new global::System.ArrayTypeMismatchException();
						}
						break;
					}
					case LightCategory.FlareLight:
						gameObject = LoadSekaiFlareLight(root);
						if (setupType == global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.VirtualLive && (bool)gameObject)
						{
							gameObject.transform.localPosition = new global::UnityEngine.Vector3
							{
								y = -50f
							};
						}
						flareLight = gameObject.GetComponent<global::Sekai.Core.SekaiFlareLight>();
						goto IL_033f;
					case LightCategory.ShadowLight_VL:
						gameObject = LoadSekaiGlobalCharacterShadowLight(root);
						shadowLights = gameObject.GetComponent<global::Sekai.Core.SekaiGlobalCharacterShadowLight>();
						key = gameObject.name + "_VL";
						goto IL_0a07;
					case LightCategory.ShadowLight:
						gameObject = LoadSekaiGlobalCharacterShadowLight(root);
						shadowLights = gameObject.GetComponent<global::Sekai.Core.SekaiGlobalCharacterShadowLight>();
						goto IL_033f;
					case LightCategory.CharacterAmbientLight:
					{
						array2 = new global::Sekai.Core.SekaiCharacterAmbientLight[(characterLength >= 12) ? 12 : characterLength];
						if (characterLength < 1)
						{
							break;
						}
						long num10 = 0L;
						int num11 = 0;
						int num12 = 0;
						int num13 = 0;
						while (true)
						{
							int num15;
							bool isInsert2;
							int trackCharacterNumber2;
							if (mvData != null)
							{
								bool isInsertCharacter2 = ((global::Sekai.Core.CharacterInfo)mvData.CharacterInfos[(nint)num10]).IsInsertCharacter;
								int num14 = ((!isInsertCharacter2) ? num13 : num12);
								bool flag2 = isInsertCharacter2;
								num15 = (isInsertCharacter2 ? 1 : 0) & 1;
								isInsert2 = flag2;
								trackCharacterNumber2 = num14;
							}
							else
							{
								trackCharacterNumber2 = num13;
								isInsert2 = false;
								num15 = 0;
							}
							global::UnityEngine.GameObject gameObject3 = LoadSekaiCharacterAmbientLight(root, num11, trackCharacterNumber2, isInsert2);
							global::Sekai.Core.SekaiCharacterAmbientLight component2 = gameObject3.GetComponent<global::Sekai.Core.SekaiCharacterAmbientLight>();
							if (array2 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (component2 is not null && !(component2 is global::Sekai.Core.SekaiCharacterAmbientLight))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array2[(nint)num10] = component2;
							timelineBindingObj[gameObject3.name] = gameObject3;
							if (((((characterLength >= 12) ? 12 : characterLength) <= 1) ? 1L : ((characterLength >= 12) ? 12L : ((uint)characterLength))) == num10 + 1L)
							{
								break;
							}
							num10++;
							num11++;
							num12 += num15;
							num13 += num15 ^ 1;
						}
						break;
					}
					case LightCategory.CharacterRimLight:
					{
						array = new global::Sekai.Core.SekaiCharacterRimLight[(characterLength >= 12) ? 12 : characterLength];
						if (characterLength < 1)
						{
							break;
						}
						long num4 = 0L;
						int num5 = 0;
						int num6 = 0;
						int num7 = 0;
						while (true)
						{
							int num9;
							bool isInsert;
							int trackCharacterNumber;
							if (mvData != null)
							{
								bool isInsertCharacter = ((global::Sekai.Core.CharacterInfo)mvData.CharacterInfos[(nint)num4]).IsInsertCharacter;
								int num8 = ((!isInsertCharacter) ? num7 : num6);
								bool flag = isInsertCharacter;
								num9 = (isInsertCharacter ? 1 : 0) & 1;
								isInsert = flag;
								trackCharacterNumber = num8;
							}
							else
							{
								trackCharacterNumber = num7;
								isInsert = false;
								num9 = 0;
							}
							global::UnityEngine.GameObject gameObject2 = LoadSekaiCharacterRimLight(root, num5, trackCharacterNumber, isInsert);
							global::Sekai.Core.SekaiCharacterRimLight component = gameObject2.GetComponent<global::Sekai.Core.SekaiCharacterRimLight>();
							if (array == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (component is not null && !(component is global::Sekai.Core.SekaiCharacterRimLight))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							array[(nint)num4] = component;
							timelineBindingObj[gameObject2.name] = gameObject2;
							if (((((characterLength >= 12) ? 12 : characterLength) <= 1) ? 1L : ((characterLength >= 12) ? 12L : ((uint)characterLength))) == num4 + 1L)
							{
								break;
							}
							num4++;
							num5++;
							num6 += num9;
							num7 += num9 ^ 1;
						}
						break;
					}
					case LightCategory.SpotLight:
						sekaiGlobalSpotLight = LoadSekaiGlobalSpotLight(root).GetComponent<global::Sekai.SekaiGlobalSpotLight>();
						value = sekaiGlobalSpotLight;
						key = "GlobalSpotLight";
						goto IL_0a15;
					case LightCategory.DirectionalLight:
						gameObject = LoadSekaiDirectionalLight(root);
						directionalLight = gameObject.GetComponent<global::Sekai.SekaiDirectionalLight>();
						key = "DirectionalLight";
						goto IL_0a07;
					case LightCategory.AmbientLight:
						gameObject = LoadSekaiAmbientLight(root);
						ambientLight = gameObject.GetComponent<global::Sekai.SekaiAmbientLight>();
						key = "AmbientLight";
						goto IL_0a07;
					default:
						{
							gameObject = LoadSekaiGlobalSettingsModel(root);
							sekaiGlobalSettings = gameObject.GetComponent<global::Sekai.Core.SekaiGlobalSettings>();
							sekaiGlobalSettings.Quality = setupType switch
							{
								global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.StreamingLive => global::Sekai.Core.SekaiGlobalSettings.GraphicsQuality.Low, 
								global::Sekai.Rendering.Setup3DUtility.SetupType.Setup3DType.VirtualLive => global::Sekai.Core.SekaiGlobalSettings.GraphicsQuality.Middle, 
								_ => global::Sekai.Core.SekaiGlobalSettings.GraphicsQuality.High, 
							};
							key = "GlobalSettings";
							goto IL_0a07;
						}
						IL_0a07:
						value = gameObject;
						goto IL_0a15;
						IL_033f:
						key = gameObject.name;
						goto IL_0a07;
						IL_0a15:
						timelineBindingObj[key] = value;
						break;
					}
				}
				global::Sekai.Live.Model.MusicVideoLightModel lightModel = new global::Sekai.Live.Model.MusicVideoLightModel(sekaiGlobalSettings, ambientLight, directionalLight, sekaiGlobalSpotLight, array, array2, shadowLights, flareLight, array3);
				global::Sekai.Live.Model.MusicVideoModel.Instance.RegisterMainLightModel(lightModel);
				global::Sekai.Live.Model.MusicVideoModel instance = global::Sekai.Live.Model.MusicVideoModel.Instance;
				if (!runtimeMusicVideoData.isCutIn)
				{
					instance.RegisterMainLightModel(lightModel);
				}
				else
				{
					instance.RegisterCutInLightModel(lightModel, runtimeMusicVideoData.cutInOrder);
				}
				if (num + 1L >= lightCategories.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}
