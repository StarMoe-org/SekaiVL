using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.MCTimeline;
using Sekai.VirtualLive;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.VirtualLive
{
	public class MasterOfCeremonyTimelineManager
	{
		private static readonly int MaxCharacterCount = 6;

		private VirtualLiveController controller;

		private global::UnityEngine.Transform root;

		private global::UnityEngine.Playables.PlayableDirector playableDirector;

		private int?[] spawnCharacterIds = new int?[MaxCharacterCount];

		private PerformerModel[] spawnCharacters = new PerformerModel[MaxCharacterCount];

		[global::UnityEngine.HideInInspector]
		public global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.VirtualLive.PerformerModel> spawnCharacterDic = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.VirtualLive.PerformerModel>();

		private global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.PerformerModel> disposingCharacters = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.PerformerModel>(MaxCharacterCount);

		private global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData virtualLivePerformerBundleBuildData;

		private global::UnityEngine.Timeline.TimelineAsset timeline;

		public global::UnityEngine.Playables.PlayState PlayState => playableDirector.state;

		public void Setup(VirtualLiveController controller, global::UnityEngine.Transform parent)
		{
			this.controller = controller;
			root = new global::UnityEngine.GameObject("McTimelineRoot").transform;
			root.SetParent(parent, worldPositionStays: false);
			virtualLivePerformerBundleBuildData = global::UnityEngine.Resources.Load<global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData>("VirtualLive/Config/VirtualLivePerformerBundleBuildData");
			virtualLivePerformerBundleBuildData.Initialize();
			playableDirector = new global::UnityEngine.GameObject("PlayableDirector").AddComponent<global::UnityEngine.Playables.PlayableDirector>();
			playableDirector.transform.SetParent(root, worldPositionStays: false);
			playableDirector.playOnAwake = false;
		}

		public void SetTimelineAsset(global::UnityEngine.Timeline.TimelineAsset timelineAsset)
		{
			playableDirector.playableAsset = timelineAsset;
			timeline = timelineAsset;
		}

		public void Play(float time = 0f)
		{
			playableDirector.Pause();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.Core.VirtualLive.PerformerModel> item in spawnCharacterDic)
			{
				if (MCTimelineUtil.IsSpawnedCharacter(timeline: timeline, characterId: item.Key, time: time))
				{
					SpawnCharacter(item.Key);
					MCTimelineUtil.KeepLockOnCharacter(controller.LockOnModule, item.Value.Character);
					item.Value.transform.position = MCTimelineUtil.GetLastPosition(timeline: timeline, characterId: item.Key, time: time);
					global::UnityEngine.Transform transform = item.Value.transform;
					global::UnityEngine.Vector3 vector = MCTimelineUtil.GetLastRotate(timeline: timeline, lastPosition: item.Value.transform.position, characterId: item.Key, time: time);
					transform.rotation = global::UnityEngine.Quaternion.Euler(vector.x, vector.y, vector.z);
					(string, string) tuple = MCTimelineUtil.GetLastMotion(timeline: timeline, characterId: item.Key, time: time);
					if (tuple.Item1 != "")
					{
						item.Value.ChangeMotion(tuple.Item1, 0f);
					}
					if (tuple.Item2 != "")
					{
						item.Value.ChangeFacial(tuple.Item2, 0f);
					}
					item.Value.gameObject.SetActive(MCTimelineUtil.IsSpawnedCharacter(timeline: timeline, characterId: item.Key, time: time));
				}
			}
			MCTimelineUtil.SetLightSetting(timeline, controller.Stage, time, spawnCharacterDic);
			global::UnityEngine.Timeline.TimelineClip penlightColorSetting = MCTimelineUtil.GetPenlightColorSetting(timeline, time);
			if (penlightColorSetting != null)
			{
				global::UnityEngine.Timeline.TimelineClip penlightColorSetting2 = MCTimelineUtil.GetPenlightColorSetting(timeline, penlightColorSetting.start);
				if (penlightColorSetting2 != null)
				{
					global::Sekai.MCTimeline.PenlightColorClip penlightColorClip = penlightColorSetting2.asset as global::Sekai.MCTimeline.PenlightColorClip;
					VirtualLiveController virtualLiveController = controller;
					global::Sekai.UnitType unitType = penlightColorClip.unitType;
					AvatarManager avatar = virtualLiveController.Avatar;
					if (unitType == global::Sekai.UnitType.none)
					{
						avatar?.ChangeOtherPenlightColor(penlightColorClip.colorID, penlightColorClip.start, penlightColorClip.end, 0f);
					}
					else
					{
						avatar?.FarAvatarGroup?.ChangePenlightRandomColor(unitType, penlightColorClip.start, penlightColorClip.end, 0f);
					}
				}
				global::Sekai.MCTimeline.PenlightColorClip penlightColorClip2 = penlightColorSetting.asset as global::Sekai.MCTimeline.PenlightColorClip;
				VirtualLiveController virtualLiveController2 = controller;
				global::Sekai.UnitType unitType2 = penlightColorClip2.unitType;
				AvatarManager avatar2 = virtualLiveController2.Avatar;
				if (unitType2 == global::Sekai.UnitType.none)
				{
					avatar2?.ChangeOtherPenlightColor(penlightColorClip2.colorID, penlightColorClip2.start, penlightColorClip2.end, 0f);
				}
				else
				{
					avatar2?.FarAvatarGroup?.ChangePenlightRandomColor(unitType2, penlightColorClip2.start, penlightColorClip2.end, 0f);
				}
			}
			SetOffset(time);
			// Talk clips copy Offset into their behaviours when the graph is built. A graph that already exists
			// (built by the Pause above or by an earlier entry) would start the line at the wrong position.
			if (playableDirector.playableGraph.IsValid())
			{
				playableDirector.RebuildGraph();
			}
			playableDirector.time = time;
			if (controller.IsExternalClockDriven)
			{
				playableDirector.timeUpdateMode = global::UnityEngine.Playables.DirectorUpdateMode.Manual;
				playableDirector.Play();
				playableDirector.Evaluate();
			}
			else
			{
				playableDirector.Play();
			}
		}

		public void EvaluateAt(float timeSec)
		{
			if (playableDirector == null || playableDirector.playableAsset == null) return;
			// Evaluating at or past the end of a manual director stops it and drops its last pose.
			playableDirector.time = global::System.Math.Min(timeSec, global::System.Math.Max(0.0, playableDirector.duration - 0.001));
			playableDirector.Evaluate();
		}

		public void Pause()
		{
			if (playableDirector != null) playableDirector.Pause();
		}

		public void Stop()
		{
			playableDirector.Stop();
		}

		private void SetOffset(float time)
		{
			foreach (global::UnityEngine.Timeline.TrackAsset item in timeline.GetOutputTracks().ToList())
			{
				if (item.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineBGMTrack))
				{
					continue;
				}
				foreach (global::UnityEngine.Timeline.TimelineClip clip in item.GetClips())
				{
					UnityEngine.Object asset = clip.asset;
					global::Sekai.MCTimeline.MCTimelineBaseClip mCTimelineBaseClip = ((asset is null || !(asset is global::Sekai.MCTimeline.MCTimelineBaseClip)) ? null : (asset as global::Sekai.MCTimeline.MCTimelineBaseClip));
					if (!(mCTimelineBaseClip == null))
					{
						mCTimelineBaseClip.Offset = ((!(clip.start <= (double)time) || !(clip.end >= (double)time)) ? 0f : ((float)((double)time - clip.start)));
					}
				}
			}
		}

		public void UnLoad()
		{
			controller.Stage.UnspawnCharacters();
			foreach (PerformerModel value in spawnCharacterDic.Values)
			{
				if (!(value == null))
				{
					UnityEngine.Object.Destroy(value.gameObject);
				}
			}
			spawnCharacterDic.Clear();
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

		public void SpawnCharacter(int character3dId)
		{
			if (spawnCharacterDic.ContainsKey(character3dId))
			{
				PerformerModel performerModel = spawnCharacterDic[character3dId];
				int spawnCharacterIndex = GetSpawnCharacterIndex(character3dId);
				global::Sekai.Core.CharacterModel characterModel = controller.Stage.SpawnCharacter(spawnCharacterIndex, character3dId);
				performerModel.SetCharacterParent(performerModel.Character.transform);
				int?[] array = spawnCharacterIds;
				int? num = null;
				array[spawnCharacterIndex] = character3dId;
				PerformerModel[] array2 = spawnCharacters;
				object obj = performerModel;
				if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array2[spawnCharacterIndex] = performerModel;
			}
		}

		public void SetupCharacter(int characterId)
		{
			global::Sekai.Core.CharacterModel character = controller.VlResource.GetCharacter(characterId);
			PerformerModel performerModel = global::CP.GameObjectUtility.Instantiate<PerformerModel>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("VirtualLive/Performer"), root);
			UniqueControlFaceData uniqueControlFaceData = global::Sekai.AssetBundleUtility.LoadAsset<UniqueControlFaceData>(VirtualLiveConfig.UNIQUE_CONTROL_FACE_DATA_BUNDLE_NAME, VirtualLiveConfig.UNIQUE_CONTROL_FACE_DATA_NAME);
			performerModel.SetUp(new PerformerModel.SetupDescription
			{
				model = character,
				uniqueControlFaceData = uniqueControlFaceData
			});
			spawnCharacterDic.Add(characterId, performerModel);
			MCTimelineUtil.SetMotion(characterId, performerModel, timeline);
			performerModel.ResetSpringBone();
			global::CP.GameObjectUtility.ChangeLayer(performerModel.gameObject, global::Sekai.LayerID.LiveMV, includeChildren: true);
			performerModel.gameObject.SetActive(value: false);
		}

		public void UnspawnCharacter(int character3dId)
		{
			int spawnCharacterIndex = GetSpawnCharacterIndex(character3dId);
			controller.Stage.UnspawnCharacter(spawnCharacterIndex);
			UnityEngine.Object.Destroy(spawnCharacters[spawnCharacterIndex].gameObject);
			spawnCharacterIds[spawnCharacterIndex] = null;
			spawnCharacters[spawnCharacterIndex] = null;
		}

		public void StopAllVoices()
		{
			foreach (PerformerModel value in spawnCharacterDic.Values)
			{
				if (!(value == null) && value.IsPlayingVoice())
				{
					value.StopVoice();
				}
			}
		}

		public void SetupTracks()
		{
			SetFadeTrack();
			SetEffectTrack();
			SetAudienceTrack();
			SetPenlightColorTrack();
			SetCheerTrack();
			SetGlobalSpotLightTrack();
			SetLightTrack();
			SetFadeTrack();
			SetStageObjectTrack();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::Sekai.Core.VirtualLive.PerformerModel> item in spawnCharacterDic)
			{
				SetCharacterTrack(item.Key);
			}
		}

		private void SetStageObjectTrack()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = (from t in timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineStageObjectTrack)
				select t).ToList();
			if (list.Count < 1)
			{
				return;
			}
			foreach (global::UnityEngine.Timeline.TrackAsset item in list)
			{
				global::Sekai.MCTimeline.MCTimelineStageObjectTrack mCTimelineStageObjectTrack = ((item is null || !(item is global::Sekai.MCTimeline.MCTimelineStageObjectTrack)) ? null : (item as global::Sekai.MCTimeline.MCTimelineStageObjectTrack));
				mCTimelineStageObjectTrack.StageManager = controller.Stage;
				mCTimelineStageObjectTrack.GameCharacters = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterMap();
			}
		}

		private void SetFadeTrack()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = (from t in timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineFadeTrack)
				select t).ToList();
			if (list.Count < 1)
			{
				return;
			}
			foreach (global::UnityEngine.Timeline.TrackAsset item in list)
			{
				VirtualLiveController virtualLiveController = controller;
				if (item is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(item is global::Sekai.MCTimeline.MCTimelineFadeTrack))
				{
					throw new global::System.NullReferenceException();
				}
				(item as global::Sekai.MCTimeline.MCTimelineFadeTrack).FrontView = virtualLiveController.FrontView;
				if (!(item is global::Sekai.MCTimeline.MCTimelineFadeTrack))
				{
				}
			}
		}

		private void SetEffectTrack()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = (from t in timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineEffectTrack)
				select t).ToList();
			if (list.Count < 1)
			{
				return;
			}
			foreach (global::UnityEngine.Timeline.TrackAsset item in list)
			{
				if (item is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(item is global::Sekai.MCTimeline.MCTimelineEffectTrack))
				{
					throw new global::System.NullReferenceException();
				}
				global::Sekai.MCTimeline.MCTimelineEffectTrack mCTimelineEffectTrack = item as global::Sekai.MCTimeline.MCTimelineEffectTrack;
				mCTimelineEffectTrack.BuiledData = virtualLivePerformerBundleBuildData;
				mCTimelineEffectTrack.StageManager = controller.Stage;
			}
		}

		private void SetAudienceTrack()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = (from t in timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineAudienceTrack)
				select t).ToList();
			if (list.Count < 1)
			{
				return;
			}
			foreach (global::UnityEngine.Timeline.TrackAsset item in list)
			{
				VirtualLiveController virtualLiveController = controller;
				if (item is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(item is global::Sekai.MCTimeline.MCTimelineAudienceTrack))
				{
					throw new global::System.NullReferenceException();
				}
				(item as global::Sekai.MCTimeline.MCTimelineAudienceTrack).AvatarManager = virtualLiveController.Avatar;
				if (!(item is global::Sekai.MCTimeline.MCTimelineAudienceTrack))
				{
				}
			}
		}

		private void SetPenlightColorTrack()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = (from t in timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelinePenlightColorTrack)
				select t).ToList();
			if (list.Count < 1)
			{
				return;
			}
			foreach (global::UnityEngine.Timeline.TrackAsset item in list)
			{
				VirtualLiveController virtualLiveController = controller;
				if (item is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(item is global::Sekai.MCTimeline.MCTimelinePenlightColorTrack))
				{
					throw new global::System.NullReferenceException();
				}
				(item as global::Sekai.MCTimeline.MCTimelinePenlightColorTrack).AvatarManager = virtualLiveController.Avatar;
				if (!(item is global::Sekai.MCTimeline.MCTimelinePenlightColorTrack))
				{
				}
			}
		}

		private void SetCheerTrack()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = (from t in timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineCheerTrack)
				select t).ToList();
			if (list.Count < 1)
			{
				return;
			}
			foreach (global::UnityEngine.Timeline.TrackAsset item in list)
			{
				VirtualLiveController virtualLiveController = controller;
				if (item is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(item is global::Sekai.MCTimeline.MCTimelineCheerTrack))
				{
					throw new global::System.NullReferenceException();
				}
				(item as global::Sekai.MCTimeline.MCTimelineCheerTrack).AvatarManager = virtualLiveController.Avatar;
				if (!(item is global::Sekai.MCTimeline.MCTimelineCheerTrack))
				{
				}
			}
		}

		private void SetGlobalSpotLightTrack()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = (from t in timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineGlobalSpotLightTrack)
				select t).ToList();
			if (list.Count < 1)
			{
				return;
			}
			foreach (global::UnityEngine.Timeline.TrackAsset item in list)
			{
				IStageManager stage = controller.Stage;
				if (item is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!(item is global::Sekai.MCTimeline.MCTimelineGlobalSpotLightTrack))
				{
					throw new global::System.NullReferenceException();
				}
				(item as global::Sekai.MCTimeline.MCTimelineGlobalSpotLightTrack).StageManager = stage;
				if (!(item is global::Sekai.MCTimeline.MCTimelineGlobalSpotLightTrack))
				{
				}
			}
		}

		private void SetLightTrack()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = (from t in timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineLightTrack)
				select t).ToList();
			if (list.Count < 1)
			{
				return;
			}
			foreach (global::UnityEngine.Timeline.TrackAsset item in list)
			{
				global::Sekai.MCTimeline.MCTimelineLightTrack mCTimelineLightTrack = ((item is null || !(item is global::Sekai.MCTimeline.MCTimelineLightTrack)) ? null : (item as global::Sekai.MCTimeline.MCTimelineLightTrack));
				mCTimelineLightTrack.StageManager = controller.Stage;
				mCTimelineLightTrack.PerformerModels = spawnCharacterDic;
			}
		}

		private void SetCharacterTrack(int characterId)
		{
			PerformerModel character = spawnCharacterDic[characterId];
			global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData builedData = virtualLivePerformerBundleBuildData;
			global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack characterTrack = MCTimelineUtil.GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack>(characterId, timeline);
			if (characterTrack != null)
			{
				characterTrack.Character = character;
				characterTrack.BuiledData = builedData;
				characterTrack.StageManager = controller.Stage;
				characterTrack.LockOnModule = controller.LockOnModule;
				characterTrack.OnCharacterSpawn = SpawnCharacter;
				characterTrack.CharacterId = characterId;
			}
			global::Sekai.MCTimeline.MCTimelineCharacterTalkTrack characterTrack2 = MCTimelineUtil.GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterTalkTrack>(characterId, timeline);
			if (characterTrack2 != null)
			{
				characterTrack2.Character = character;
				characterTrack2.CharacterId = characterId;
			}
			global::Sekai.MCTimeline.MCTimelineCharacterMoveTrack characterTrack3 = MCTimelineUtil.GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterMoveTrack>(characterId, timeline);
			if (characterTrack3 != null)
			{
				characterTrack3.Character = character;
				characterTrack3.BuiledData = builedData;
				characterTrack3.CharacterId = characterId;
			}
			global::Sekai.MCTimeline.MCTimelineCharacterRotateTrack characterTrack4 = MCTimelineUtil.GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterRotateTrack>(characterId, timeline);
			if (characterTrack4 != null)
			{
				characterTrack4.Character = character;
				characterTrack4.BuiledData = builedData;
				characterTrack4.CharacterId = characterId;
			}
			foreach (global::Sekai.MCTimeline.MCTimelineCharacterMotionTrack characterTrack7 in MCTimelineUtil.GetCharacterTracks<global::Sekai.MCTimeline.MCTimelineCharacterMotionTrack>(characterId, timeline))
			{
				characterTrack7.Character = character;
				characterTrack7.CharacterId = characterId;
			}
			global::Sekai.MCTimeline.MCTimelineCharacterLookAtTrack characterTrack5 = MCTimelineUtil.GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterLookAtTrack>(characterId, timeline);
			if (characterTrack5 != null)
			{
				characterTrack5.Character = character;
				global::UnityEngine.Transform transform = controller.CameraRootTransform;
				characterTrack5.PlayerObj = ((!(transform == null)) ? transform.gameObject : null);
				characterTrack5.BuiledData = builedData;
				characterTrack5.SpawnCharacterDic = spawnCharacterDic;
				characterTrack5.CharacterId = characterId;
			}
			global::Sekai.MCTimeline.MCTimelineCharacterUnSpawnTrack characterTrack6 = MCTimelineUtil.GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterUnSpawnTrack>(characterId, timeline);
			if (characterTrack6 != null)
			{
				characterTrack6.CharacterId = characterId;
				characterTrack6.OnUnspawn = UnspawnCharacter;
				characterTrack6.Character = character;
				characterTrack6.StageManager = controller.Stage;
			}
		}
	}
}
