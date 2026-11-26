using System;
using System.Collections.Generic;
using System.Linq;
using CP.Extensions;
using Sekai.Core.VirtualLive;
using Sekai.MCTimeline;
using UnityEngine.Timeline;

namespace Sekai
{
	public class BaseMCTimelineData : BaseVirtualLiveData
	{
		public global::UnityEngine.Timeline.TimelineAsset Timeline { get; private set; }

		public BaseMCTimelineData(MasterVirtualLiveSetlist setlist)
		{
			Setlist = setlist;
		}

		public override void Setup()
		{
			StageModelData = new global::Sekai.Core.VirtualLive.StageModelData(Setlist);
			Timeline = AssetBundleUtility.LoadAsset<global::UnityEngine.Timeline.TimelineAsset>(AssetBundleNames.GetVirtualLivePerformerTimelineBundleName(Setlist.assetbundleName), Setlist.assetbundleName, disposeAssetBundle: true);
			if (Timeline == null)
			{
				LogError("MCDataが存在しない(name=" + Setlist.assetbundleName + ")");
				return;
			}
			Character3dIds = GetSpawnCharacterIdList().ToArray();
			MusicVocals = new global::System.Collections.Generic.List<global::Sekai.MasterMusicVocal>();
		}

		private global::System.Collections.Generic.List<int> GetSpawnCharacterIdList()
		{
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TrackAsset> enumerable = from t in Timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack)
				select t;
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (global::UnityEngine.Timeline.TrackAsset item in enumerable)
			{
				if (!(item is global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack))
				{
					throw new global::System.NullReferenceException();
				}
				list.Add((item as global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack).CharacterId);
			}
			return list;
		}

		public global::System.Collections.Generic.List<string> GetBGMList()
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list2 = (from t in Timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineBGMTrack)
				select t).ToList();
			if (list2.Count >= 1)
			{
				foreach (global::UnityEngine.Timeline.TrackAsset item in list2)
				{
					if (item is null)
					{
						throw new global::System.NullReferenceException();
					}
					if (!(item is global::Sekai.MCTimeline.MCTimelineBGMTrack))
					{
						throw new global::System.NullReferenceException();
					}
					foreach (global::UnityEngine.Timeline.TimelineClip clip in (item as global::Sekai.MCTimeline.MCTimelineBGMTrack).GetClips())
					{
						global::Sekai.MCTimeline.BGMClip bGMClip = clip.asset as global::Sekai.MCTimeline.BGMClip;
						if (!list.Contains(bGMClip.BGMKey))
						{
							list.Add(bGMClip.BGMKey);
						}
					}
				}
			}
			return list;
		}

		private global::System.Collections.Generic.List<string> GetMoveMotionKey(global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> tracks)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (tracks.Count() != 0)
			{
				foreach (global::UnityEngine.Timeline.TrackAsset track in tracks)
				{
					foreach (global::UnityEngine.Timeline.TimelineClip clip in track.GetClips())
					{
						global::Sekai.MCTimeline.CharacterMoveClip characterMoveClip = clip.asset as global::Sekai.MCTimeline.CharacterMoveClip;
						if (!characterMoveClip.MotionKey.IsNullOrEmpty())
						{
							list.Add(characterMoveClip.MotionKey);
						}
						if (!characterMoveClip.MoveKey.IsNullOrEmpty())
						{
							list.Add(characterMoveClip.MoveKey);
						}
					}
				}
			}
			else
			{
				list = new global::System.Collections.Generic.List<string>();
			}
			return list;
		}

		private global::System.Collections.Generic.List<string> GetMotionKey<T>(global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> tracks) where T : global::Sekai.MCTimeline.MCTimelineCharacterBaseClip
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (tracks.Count != 0)
			{
				foreach (global::UnityEngine.Timeline.TrackAsset track in tracks)
				{
					foreach (global::UnityEngine.Timeline.TimelineClip clip in track.GetClips())
					{
						if (!(clip.asset is T val))
						{
							throw new global::System.NullReferenceException();
						}
						if (val is null)
						{
							throw new global::System.InvalidCastException();
						}
						if (!val.MotionKey.IsNullOrEmpty())
						{
							list.Add(val.MotionKey);
						}
					}
				}
			}
			else
			{
				list = new global::System.Collections.Generic.List<string>();
			}
			return list;
		}

		private global::System.Collections.Generic.List<string> GetFacialKey<T>(global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> tracks) where T : global::Sekai.MCTimeline.MCTimelineCharacterBaseClip
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (tracks.Count != 0)
			{
				foreach (global::UnityEngine.Timeline.TrackAsset track in tracks)
				{
					foreach (global::UnityEngine.Timeline.TimelineClip clip in track.GetClips())
					{
						if (!(clip.asset is T val))
						{
							throw new global::System.NullReferenceException();
						}
						if (val is null)
						{
							throw new global::System.InvalidCastException();
						}
						if (!val.FacialKey.IsNullOrEmpty())
						{
							list.Add(val.FacialKey);
						}
					}
				}
			}
			else
			{
				list = new global::System.Collections.Generic.List<string>();
			}
			return list;
		}

		private global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> GetClips(global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> tracks)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> list = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>();
			foreach (global::UnityEngine.Timeline.TrackAsset track in tracks)
			{
				list.AddRange(track.GetClips());
			}
			return list;
		}

		public global::System.Collections.Generic.List<string> GetStageObjectKeyList()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> clips = GetClips((from t in Timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineStageObjectTrack)
				select t).ToList());
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (global::UnityEngine.Timeline.TimelineClip item in clips)
			{
				foreach (global::Sekai.MCTimeline.StageObjectData stageObjectData in (item.asset as global::Sekai.MCTimeline.StageObjectClip).StageObjectDataList)
				{
					list.Add(stageObjectData.ObjectKey);
				}
			}
			return list;
		}

		public global::System.Collections.Generic.List<string> GetEffectKeyList()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip> clips = GetClips((from t in Timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack) || t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineCharacterUnSpawnTrack) || t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineEffectTrack)
				select t).ToList());
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			foreach (global::UnityEngine.Timeline.TimelineClip item in clips)
			{
				global::System.Type type = item.asset.GetType();
				if (type is null)
				{
					continue;
				}
				if (type == typeof(global::Sekai.MCTimeline.EffectClip))
				{
					global::Sekai.MCTimeline.EffectClip effectClip = item.asset as global::Sekai.MCTimeline.EffectClip;
					if (!effectClip.Effect.IsNullOrEmpty())
					{
						list.Add(effectClip.Effect);
					}
				}
				else if (type == typeof(global::Sekai.MCTimeline.CharacterSpawnClip))
				{
					global::Sekai.MCTimeline.CharacterSpawnClip characterSpawnClip = item.asset as global::Sekai.MCTimeline.CharacterSpawnClip;
					if (!characterSpawnClip.EffectKey.IsNullOrEmpty())
					{
						list.Add(characterSpawnClip.EffectKey);
					}
				}
				else if (type == typeof(global::Sekai.MCTimeline.CharacterUnSpawnClip))
				{
					global::Sekai.MCTimeline.CharacterUnSpawnClip characterUnSpawnClip = item.asset as global::Sekai.MCTimeline.CharacterUnSpawnClip;
					if (!characterUnSpawnClip.EffectKey.IsNullOrEmpty())
					{
						list.Add(characterUnSpawnClip.EffectKey);
					}
				}
			}
			return list;
		}

		public override global::System.Collections.Generic.List<string> GetDownloadAssetBundleNameList()
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			if (!(Timeline == null))
			{
				bool flag = hashSet.Add(AssetBundleNames.GetVirtualLiveSEBundleName("se_vl"));
				string name = Timeline.name;
				bool flag2 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerVoiceBundleName((name != null) ? name : ""));
				foreach (string bGM in GetBGMList())
				{
					bool flag3 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerBGMBundleName(bGM));
				}
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
				global::System.Collections.Generic.List<string> list2 = new global::System.Collections.Generic.List<string>();
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> tracks = (from t in Timeline.GetOutputTracks()
					where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineCharacterMoveTrack)
					select t).ToList();
				list.AddRange(GetMoveMotionKey(tracks));
				list2.AddRange(GetFacialKey<global::Sekai.MCTimeline.CharacterMoveClip>(tracks));
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> tracks2 = (from t in Timeline.GetOutputTracks()
					where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineCharacterMotionTrack)
					select t).ToList();
				list.AddRange(GetMotionKey<global::Sekai.MCTimeline.CharacterMotionClip>(tracks2));
				list2.AddRange(GetFacialKey<global::Sekai.MCTimeline.CharacterMotionClip>(tracks2));
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> tracks3 = (from t in Timeline.GetOutputTracks()
					where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack)
					select t).ToList();
				list.AddRange(GetMotionKey<global::Sekai.MCTimeline.CharacterSpawnClip>(tracks3));
				list2.AddRange(GetFacialKey<global::Sekai.MCTimeline.CharacterSpawnClip>(tracks3));
				global::System.Collections.Generic.List<string> list3 = new global::System.Collections.Generic.List<string>();
				list3.Add("w_lookleft_02");
				list3.Add("w_lookleft_01");
				list3.Add("w_lookright_02");
				list3.Add("w_lookright_01");
				list.AddRange(list3);
				foreach (string item in list)
				{
					if (!item.IsNullOrEmpty())
					{
						bool flag4 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerMotionBundleName(item));
					}
				}
				foreach (string item2 in list2)
				{
					if (!item2.IsNullOrEmpty())
					{
						bool flag5 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerFacialBundleName(item2));
					}
				}
				foreach (string stageObjectKey in GetStageObjectKeyList())
				{
					bool flag6 = hashSet.Add(AssetBundleNames.GetStageObjectBundleName(stageObjectKey));
				}
				foreach (string effectKey in GetEffectKeyList())
				{
					bool flag7 = hashSet.Add(AssetBundleNames.GetVirtualLivePerformerEffectBundleName(effectKey));
				}
				bool flag8 = hashSet.Add(global::Sekai.Core.VirtualLive.VirtualLiveConfig.UNIQUE_CONTROL_FACE_DATA_BUNDLE_NAME);
			}
			return hashSet.ToList();
		}
	}
}
