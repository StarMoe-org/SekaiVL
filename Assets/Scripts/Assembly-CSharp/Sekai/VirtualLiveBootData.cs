using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Core;
using Sekai.Core.VirtualLive;
using Sekai.VirtualLive;
using UnityEngine;

namespace Sekai
{
	public class VirtualLiveBootData : BootDataBase
	{
		public static VirtualLiveBootData ActiveBootData { get; set; }

		public IReadOnlyList<MasterMusicVocal> MusicVocals { get; private set; }
		public MasterVirtualLive MasterVirtualLive { get; set; }
		public int StartSequenceId { get; set; }
		public int StartTimelineTime { get; set; }
		public MasterVirtualLiveSetlist[] Setlists { get; set; }
		public List<BaseVirtualLiveData> VirtualLiveDataList { get; set; }
		public Dictionary<int, LiveCharacterModelData> CharacterModelDataDict { get; set; }
		public List<StageModelData> StageModelDataList { get; set; }
		public VirtualLvePlayMode PlayMode { get; set; } = VirtualLvePlayMode.Debug;
		public VirtualLiveFromEnter FromEnter { get; set; }
		public bool ParticipationFlg { get; set; }
		public VirtualLiveSetting VirtualLiveSettingData { get; set; }
		public string TransactionId { get; set; }
		public bool HasColorfulPass { get; set; }
		public bool IsForceAfterEvent { get; set; }
		public bool IncludeAudienceAvatars { get; set; } = true;

		/// <summary>SekaiVL: the live as the page lists it (its number is not always the one in the tables played from).</summary>
		public global::Sekai.VLPlayer.VLLive Listed { get; set; }

		/// <summary>SekaiVL: what is said in the MCs, in the languages of the open servers; null without any.</summary>
		public global::Sekai.VLPlayer.VLSubtitles Subtitles { get; set; }

		public VirtualLiveBootData()
		{
			VirtualLiveSettingData = Resources.Load<VirtualLiveSetting>("VirtualLive/Config/VirtualLiveSetting");
		}

		public List<string> GetPreDownloadAssetBundleNameList()
		{
			var hashSet = new HashSet<string>();
			if (Setlists == null) return hashSet.ToList();

			foreach (var x in Setlists)
			{
				if (x.musicVocalId.HasValue)
				{
					var vocal = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterMusicVocal(x.musicVocalId.Value);
					if (vocal != null)
					{
						hashSet.Add(AssetBundleNames.GetMusicVideoDataBundleName(VirtualLiveUtility.GetMusicVideoDataId(x, vocal)));
					}
				}
				if (x.VirtualLiveSetlistType == VirtualLiveSetlistType.mc)
				{
					hashSet.Add(AssetBundleNames.GetVirtualLivePerformerScenarioBundleName(x.assetbundleName));
				}
				else if (x.VirtualLiveSetlistType == VirtualLiveSetlistType.mc_timeline || x.VirtualLiveSetlistType == VirtualLiveSetlistType.virtual_message)
				{
					hashSet.Add(AssetBundleNames.GetVirtualLivePerformerTimelineBundleName(x.assetbundleName));
				}
				else if (x.VirtualLiveSetlistType == VirtualLiveSetlistType.music)
				{
					hashSet.Add(AssetBundleNames.GetVirtualLivePerformanceDataBundleName(x.assetbundleName));
					if (x.musicVocalId.HasValue)
					{
						var vocal = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterMusicVocal(x.musicVocalId.Value);
						if (vocal != null)
						{
							hashSet.Add(AssetBundleNames.GetVirtualLiveAddonSettingsBundleName(VirtualLiveUtility.GetMusicVideoDataId(x, vocal), x.assetbundleName));
						}
					}
				}
			}
			hashSet.RemoveWhere(string.IsNullOrEmpty);
			return hashSet.ToList();
		}

		public bool PrepareSetlists(int virtualLiveId)
		{
			MasterVirtualLive = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetMasterVirtualLive(virtualLiveId);
			if (MasterVirtualLive == null)
			{
				CP.LogUtility.LogError($"[VirtualLiveBootData] MasterVirtualLive id={virtualLiveId} not found");
				return false;
			}
			FromEnter = VirtualLiveFromEnter.Normal;
			PlayMode = VirtualLvePlayMode.Debug;
			Setlists = (MasterVirtualLive.virtualLiveSetlists ?? Array.Empty<MasterVirtualLiveSetlist>())
				.OrderBy(x => x.seq)
				.ToArray();
			VirtualLiveDataList = CreateLiveDataList(Setlists);
			TransactionId = Guid.NewGuid().ToString();
			return true;
		}

		public bool FinalizeAfterPreDownload()
		{
			VirtualLiveDataList.ForEach(x => x.Setup());
			CharacterModelDataDict = new Dictionary<int, LiveCharacterModelData>();
			foreach (int chara3dId in new HashSet<int>(VirtualLiveDataList.SelectMany(x => x.Character3dIds ?? Array.Empty<int>())))
			{
				var c3d = CP.SingletonMonoBehaviour<MasterDataManager>.Instance.GetCharacter3D(chara3dId);
				if (c3d != null)
				{
					CharacterModelDataDict[c3d.id] = new LiveCharacterModelData(c3d);
				}
				else
				{
					CP.LogUtility.LogError($"[VirtualLiveBootData] Character3D={chara3dId} not found");
				}
			}
			StageModelDataList = VirtualLiveDataList.Select(x => x.StageModelData).Where(x => x != null).ToList();
			MusicVocals = VirtualLiveDataList
				.Where(x => x.MusicVocals != null)
				.SelectMany(x => x.MusicVocals)
				.Where(x => x != null)
				.ToList();
			return true;
		}

		public async UniTask<bool> Setup(int virtualLiveId, int startSequenceId = 0, bool showIndicator = false)
		{
			StartSequenceId = startSequenceId;
			if (!PrepareSetlists(virtualLiveId)) return false;
			bool ok = await DownloadAssetBundle(GetPreDownloadAssetBundleNameList(), showIndicator);
			if (!ok) return false;
			return FinalizeAfterPreDownload();
		}

		private List<BaseVirtualLiveData> CreateLiveDataList(MasterVirtualLiveSetlist[] setLists)
		{
			var list = new List<BaseVirtualLiveData>();
			if (setLists == null) return list;
			foreach (var item in setLists)
			{
				switch (item.VirtualLiveSetlistType)
				{
					case VirtualLiveSetlistType.mc:
						list.Add(new MCData(item));
						break;
					case VirtualLiveSetlistType.music:
						list.Add(new LiveData(item));
						break;
					case VirtualLiveSetlistType.mc_timeline:
						list.Add(new MCTimelineData(item));
						break;
					case VirtualLiveSetlistType.virtual_message:
						list.Add(new VirtualMessageData(item));
						break;
				}
			}
			return list;
		}

		private async UniTask<bool> DownloadAssetBundle(List<string> assetBundleList, bool showIndicator = false)
		{
			if (assetBundleList == null || assetBundleList.Count == 0) return true;
			bool isFinished = false;
			AssetBundleUtility.DownLoadAssetBundle(assetBundleList, () => { isFinished = true; });
			await UniTask.WaitUntil(() => isFinished);
			return true;
		}

		public List<string> GetDownloadAssetBundleNameList()
		{
			var hashSet = new HashSet<string>();
			var abm = CP.SingletonMonoBehaviour<AssetBundleManager>.Instance;

			// Audience/FarAvatar bundles (only required if audience toggle is enabled)
			if (IncludeAudienceAvatars)
			{
				hashSet.Add(AssetBundleNames.GetVirtualLiveAvatarBundleName("default"));
				hashSet.Add(AssetBundleNames.GetVirtualLiveAvatarBundleName("low_both"));
				hashSet.Add(AssetBundleNames.GetVirtualLiveAvatarBundleName("low_left"));
				hashSet.Add(AssetBundleNames.GetVirtualLiveAvatarBundleName("low_right"));
				hashSet.Add(AssetBundleNames.GetVirtualLiveAvatarMotionBundleName());
			}

			// Stage, character common motion & SE bundles (normally in StartApp category)
			hashSet.Add(AssetBundleNames.GetModel3DCommonMotionBundleName("default"));
			hashSet.Add(AssetBundleNames.GetVirtualLivePerformerSeBundleName("mc_common"));
			hashSet.Add(AssetBundleNames.GetVirtualLiveSEBundleName("se_vl"));
			hashSet.Add(AssetBundleNames.GetLiveCharacterWaterEyePresetTableName());
			hashSet.Add(AssetBundleNames.GetLiveSekaiLensFlareMegaPresetsPath());
			hashSet.Add(AssetBundleNames.GetLiveMeshFlareParaControllerFolderPath());
			hashSet.Add(AssetBundleNames.GetWaterCausticsProjectorBundleName());

			if (CharacterModelDataDict != null)
			{
				foreach (var value in CharacterModelDataDict.Values)
				{
					if (value == null) continue;
					var acc = value.AccessoryCostumeModel;
					var hair = value.HairCostumeModel;
					var body = value.BodyCostumeModel;
					if (acc != null)
					{
						if (acc.HeadCostume3dAssetbundleType == HeadCostume3dAssetbundleType.head_and_hair)
						{
							string face = AssetBundleNames.GetLiveCharacterFaceModelName(acc.assetbundleName, HeadCostume3dAssetbundleType.head_and_hair);
							hashSet.Add(face);
							if (abm.ExistsBundleFile(face + "_mc")) hashSet.Add(face + "_mc");
						}
						else
						{
							if (!string.IsNullOrEmpty(acc.assetbundleName))
							{
								hashSet.Add(AssetBundleNames.GetLiveHeadOptionalModelName(acc.assetbundleName));
								if (!string.IsNullOrEmpty(acc.colorAssetbundleName))
									hashSet.Add(AssetBundleNames.GetLiveHeadOptionalColorTextureName(acc.assetbundleName, acc.colorAssetbundleName));
							}
							if (hair != null)
							{
								string face = AssetBundleNames.GetLiveCharacterFaceModelName(hair.assetbundleName, acc.HeadCostume3dAssetbundleType);
								hashSet.Add(face);
								if (abm.ExistsBundleFile(face + "_mc")) hashSet.Add(face + "_mc");
							}
						}
					}
					else if (hair != null)
					{
						string face = AssetBundleNames.GetLiveCharacterFaceModelName(hair.assetbundleName);
						hashSet.Add(face);
						if (abm.ExistsBundleFile(face + "_mc")) hashSet.Add(face + "_mc");
					}

					if (body != null && value.Character != null)
					{
						hashSet.Add(AssetBundleNames.GetLiveCharacterBodyModelName(value.Character, body.assetbundleName));
						if (!string.IsNullOrEmpty(body.colorAssetbundleName))
							hashSet.Add(AssetBundleNames.GetLiveCharacterColorTextureName(value.Character, body.assetbundleName, body.colorAssetbundleName));
					}
				}
			}

			if (StageModelDataList != null)
			{
				foreach (var item in StageModelDataList)
				{
					if (item?.StageInfo == null) continue;
					string stageIdStr = item.StageInfo.Id.ToString("0000");
					hashSet.Add(AssetBundleNames.GetLiveStageModelName(stageIdStr));
					if (IncludeAudienceAvatars)
					{
						hashSet.Add(AssetBundleNames.GetVirtualLiveAvatarMapName(stageIdStr));
					}
					if (item.StageInfo.OverrideTexture && item.MusicId.HasValue)
					{
						hashSet.Add(AssetBundleNames.GetLiveStageOverrideTextureName(item.MusicId.Value));
					}
					string mcExt = AssetBundleNames.GetVirtualLiveMcExtensionBundleName(stageIdStr);
					if (abm.ExistsBundleFile(mcExt)) hashSet.Add(mcExt);

					if (item.StageInfo.StageDecorationInfos != null)
					{
						foreach (var dec in item.StageInfo.StageDecorationInfos)
							hashSet.Add(AssetBundleNames.GetLiveStageDecorationModelName(dec.Id));
					}
					string extModel = AssetBundleNames.GetVirtualLiveExtensionModelBundleName(stageIdStr);
					if (abm.ExistsBundleFile(extModel)) hashSet.Add(extModel);
					hashSet.Add(AssetBundleNames.GetVirtualLiveStageSettingsBundleName(stageIdStr));
				}
			}

			if (VirtualLiveDataList != null)
			{
				foreach (var item in VirtualLiveDataList)
				{
					if (item == null) continue;
					hashSet.UnionWith(item.GetDownloadAssetBundleNameList());
					if (item is LiveData ld && ld.Vocal != null)
					{
						string scoreBundle = AssetBundleNames.GetLiveMusicScoreName(ld.Vocal.musicId.ToString("0000") + "_01");
						if (abm.ExistsBundleFile(scoreBundle)) hashSet.Add(scoreBundle);
					}
				}
			}

			hashSet.RemoveWhere(s => string.IsNullOrEmpty(s) || !abm.ExistsBundleFile(s));
			return hashSet.ToList();
		}
	}
}
