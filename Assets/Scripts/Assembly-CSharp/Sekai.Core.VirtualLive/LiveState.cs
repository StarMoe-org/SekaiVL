using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CriWare;
using ReSekai.Decompiler;
using Sekai.Live;
using Sekai.LivePerformance;
using Sekai.Rendering.Utility.System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.VirtualLive
{
	public class LiveState : StateBase, IState
	{
		private static readonly string characterTimelineKeyword = "character";

		private static readonly string characterTimelineAssetName = "character_timeline";

		private static readonly string livePerformanceTimelineAssetName = "timeline";

		private global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableDirector> playableDirectors = new global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableDirector>();

		private uint bgmId;

		private global::Sekai.LiveData liveData;

		private global::Sekai.Live.MusicScore musicScore;

		private PerformanceEvent[] performanceEventArray;

		private int startPerformanceIndex;

		private bool isCatchingUp;

		private AvatarEvent currentAvatarEvent;

		private global::Sekai.LivePerformance.AvatarBehaviour.EventData currentAvatarEventTimeline;

		private long startTimeMs;

		private long startAt;

		public int? StageId { get; private set; }

		public global::Sekai.BaseVirtualLiveData LiveDate => liveData;

		public global::Sekai.LiveData LiveData => liveData;

		public global::System.Collections.Generic.IReadOnlyList<global::UnityEngine.Playables.PlayableDirector> PlayableDirectors => playableDirectors;

		public LiveState(global::Sekai.LiveData liveData)
		{
			this.liveData = liveData;
			int id = liveData.StageModelData.StageInfo.Id;
			int? num = null;
			StageId = id;
		}

		public override void PreLoad(int index, LivePerformanceManager manager)
		{
			base.PreLoad(index, manager);
			string liveMusicName = global::Sekai.AssetBundleNames.GetLiveMusicName(liveData.Vocal.assetbundleName);
			if (!CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(liveMusicName))
			{
				bool flag = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(liveMusicName);
			}
			global::CriWare.CriAtomEx.CueInfo[] cueInfos = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetCueInfos(liveData.Vocal.assetbundleName);
			int num = cueInfos.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					string assetbundleName = liveData.Vocal.assetbundleName;
					string name = cueInfos[(nint)num2].name;
					long length = cueInfos[(nint)num2].length;
					if (name == assetbundleName + "_VR")
					{
						float musicVideoStartTime = liveData.MusicVideoStartTime;
						long num4 = length;
						long num5;
						if (musicVideoStartTime * 1000f == float.PositiveInfinity)
						{
							num5 = long.MinValue;
						}
						else
						{
							float num6 = musicVideoStartTime * 1000f;
							num5 = ((num6 != num6) ? 0L : ((!(num6 < 9.223372E+18f)) ? long.MaxValue : ((num6 > -9.223372E+18f) ? ((long)num6) : long.MinValue)));
						}
						Duration = num4 - num5;
					}
					int num7 = cueInfos.Length;
					if (num2 + 1L >= num7)
					{
						break;
					}
					num2++;
					num3 = (uint)num7;
				}
			}
			if (Duration <= 0L)
			{
				global::CP.LogUtility.LogError("楽曲の尺が正常に読めませんでした:" + liveData.Vocal.assetbundleName);
			}
			musicScore = global::Sekai.Live.MusicScoreFactory.Create(liveData.Vocal.musicId.ToString("0000") + "_01");
		}

		public void Init(long timeMs, LivePerformanceManager livePerformanceManager)
		{
			float musicVideoStartTime = this.liveData.MusicVideoStartTime;
			startTimeMs = timeMs;
			startPerformanceIndex = 0;
			currentAvatarEvent = null;
			currentAvatarEventTimeline = null;
			long currentTimestamp = global::Sekai.TimeUtility.GetCurrentTimestamp();
			VirtualLiveController virtualLiveController = controller;
			startAt = currentTimestamp;
			virtualLiveController.Stage.Reset();
			global::Sekai.LiveData liveData = this.liveData;
			if (!liveData.IsExistsLivePerformanceTimeline)
			{
				performanceEventArray = liveData.LivePerformanceData.GetPerformanceArray();
				liveData = this.liveData;
			}
			int num = 0;
			long num2 = 0L;
			while (num < liveData.TimelineBundleNames.Length)
			{
				global::UnityEngine.Playables.PlayableDirector playableDirector = new global::UnityEngine.GameObject("Timeline").AddComponent<global::UnityEngine.Playables.PlayableDirector>();
				if (this.liveData.TimelineBundleNames[(nint)num2].EndsWith(characterTimelineKeyword, global::System.StringComparison.Ordinal))
				{
					global::Sekai.LiveData liveData2 = this.liveData;
					playableDirector.playableAsset = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Timeline.TimelineAsset>(global::Sekai.AssetBundleNames.GetVirtualLiveTimelinelName(global::Sekai.VirtualLiveUtility.GetMusicVideoDataId(liveData2.Setlist, liveData2.Vocal), this.liveData.Setlist.assetbundleName), characterTimelineAssetName);
				}
				if (playableDirector.playableAsset == null)
				{
					playableDirector.playableAsset = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Timeline.TimelineAsset>(this.liveData.TimelineBundleNames[(nint)num2], livePerformanceTimelineAssetName);
				}
				playableDirector.gameObject.AddComponent<global::Sekai.Live.LiveEffectTimelineManager>().Setup(isCutIn: false, -1);
				playableDirector.transform.SetParent(controller.transform);
				playableDirectors.Add(playableDirector);
				liveData = this.liveData;
				num2 = (uint)(num + 1);
				num++;
			}
			IVLResourceManager vlResource = controller.VlResource;
			global::Sekai.LiveData liveData3 = this.liveData;
			vlResource.LoadStateCharacter(musicId: liveData3.Vocal.musicId, character3dIds: liveData3.Character3dIds, isMcState: false);
			LivePerformanceManager livePerformanceManager2 = manager;
			global::Sekai.LiveData liveData4 = this.liveData;
			livePerformanceManager2.MusicVideo.BindObjects(playableDirectors, character3dIds: liveData4.Character3dIds, addonSettings: liveData4.AddonSettings, stageModelData: liveData4.StageModelData, musicVideoData: liveData4.MusicVideoData);
			if (!this.liveData.IsExistsLivePerformanceTimeline)
			{
				controller.Stage.SetAnimationLayer(StageAnimationTarget.StageModel, (from x in performanceEventArray.OfType<StageEvent>()
					where x.StageIndex == -1
					select x.AssetbundleName).ToArray());
				controller.Stage.SetAnimationLayer(StageAnimationTarget.StageDecorationModel1, (from x in performanceEventArray.OfType<StageEvent>()
					where x.StageIndex == 0
					select x.AssetbundleName).ToArray());
				controller.Stage.SetAnimationLayer(StageAnimationTarget.StageDecorationModel2, (from x in performanceEventArray.OfType<StageEvent>()
					where x.StageIndex == 1
					select x.AssetbundleName).ToArray());
				controller.Stage.SetAnimationLayer(StageAnimationTarget.StageDecorationModel3, (from x in performanceEventArray.OfType<StageEvent>()
					where x.StageIndex < 3
					select x.AssetbundleName).ToArray());
				controller.Stage.SetAnimationLayer(StageAnimationTarget.ExtensionModel, (from x in performanceEventArray.OfType<ExtensionModelAnimationEvent>()
					select x.AssetbundleName).ToArray());
			}
			VirtualLiveController virtualLiveController2 = controller;
			StageModelData stageModelData = this.liveData.StageModelData;
			virtualLiveController2.Avatar?.RelayoutStage(stageModelData.StageInfo.Id);
			float seekSec = global::UnityEngine.Mathf.Max(0f, (float)timeMs / 1000f) + musicVideoStartTime;
			if (!controller.IsAudioMutedForRender)
			{
				global::Sekai.SoundManager instance = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
				string cueName = this.liveData.Vocal.assetbundleName + "_VR";
				bgmId = instance.PlayVRBGM(cueName, seekSec);
			}
			else
			{
				bgmId = 0u;
			}
			foreach (global::UnityEngine.Playables.PlayableDirector current in playableDirectors)
			{
				current.time = seekSec;
				current.Play();
			}
			manager.MusicVideo.BindClipObjects(playableDirectors);
			BindingAction(playableDirectors);
			controller.Avatar?.StartAdjustRhythm();
			if (controller.IsExternalClockDriven)
			{
				// The first evaluation enters the clips that are already active, so it has to come after the bindings,
				// as it does when the engine drives the director.
				SetDirectorTime(seekSec, evaluateNow: true);
			}
			string virtualLivePerformerSeBundleName = global::Sekai.AssetBundleNames.GetVirtualLivePerformerSeBundleName("mc_common");
			if (!CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle(virtualLivePerformerSeBundleName))
			{
				bool flag = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle(virtualLivePerformerSeBundleName);
			}
		}

		private void BindingAction(global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableDirector> playableDirectors)
		{
			foreach (global::UnityEngine.Playables.PlayableDirector playableDirector in playableDirectors)
			{
				global::UnityEngine.Timeline.TimelineAsset timelineAsset = playableDirector.playableAsset as global::UnityEngine.Timeline.TimelineAsset;
				foreach (global::UnityEngine.Timeline.TrackAsset item in timelineAsset.GetOutputTracks().Where((global::UnityEngine.Timeline.TrackAsset track) =>
				{
					if (track is not null)
					{
						bool flag = track is global::Sekai.LivePerformance.JumpTimeTrack;
						if (!flag)
						{
							return false;
						}
						global::Sekai.LivePerformance.JumpTimeTrack jumpTimeTrack = track as global::Sekai.LivePerformance.JumpTimeTrack;
						return flag;
					}
					return false;
				}))
				{
					foreach (global::UnityEngine.Timeline.TimelineClip item2 in item.GetClips().Where((global::UnityEngine.Timeline.TimelineClip clip) =>
					{
						UnityEngine.Object asset = clip.asset;
						if (asset is not null)
						{
							bool flag = asset is global::Sekai.LivePerformance.JumpTimeClip;
							if (!flag)
							{
								return false;
							}
							global::Sekai.LivePerformance.JumpTimeClip jumpTimeClip = asset as global::Sekai.LivePerformance.JumpTimeClip;
							return flag;
						}
						return false;
					}))
					{
						(item2.asset as global::Sekai.LivePerformance.JumpTimeClip).Behaviour.Setup((global::Sekai.LivePerformance.JumpTimeBehaviour.EventData eventData) =>
						{
							manager.Controller.Avatar?.StartJumpTime(eventData);
						}, () =>
						{
							manager.Controller.Avatar?.FinishJumpTime();
						});
					}
				}
				foreach (global::UnityEngine.Timeline.TrackAsset item3 in timelineAsset.GetOutputTracks().Where((global::UnityEngine.Timeline.TrackAsset track) =>
				{
					if (track is not null)
					{
						bool flag = track is global::Sekai.LivePerformance.PenlightTimeTrack;
						if (!flag)
						{
							return false;
						}
						global::Sekai.LivePerformance.PenlightTimeTrack penlightTimeTrack = track as global::Sekai.LivePerformance.PenlightTimeTrack;
						return flag;
					}
					return false;
				}))
				{
					foreach (global::UnityEngine.Timeline.TimelineClip item4 in item3.GetClips().Where((global::UnityEngine.Timeline.TimelineClip clip) =>
					{
						UnityEngine.Object asset = clip.asset;
						if (asset is not null)
						{
							bool flag = asset is global::Sekai.LivePerformance.PenlightTimeClip;
							if (!flag)
							{
								return false;
							}
							global::Sekai.LivePerformance.PenlightTimeClip penlightTimeClip = asset as global::Sekai.LivePerformance.PenlightTimeClip;
							return flag;
						}
						return false;
					}))
					{
						(item4.asset as global::Sekai.LivePerformance.PenlightTimeClip).Behaviour.Setup((global::Sekai.LivePerformance.PenlightTimeBehaviour.EventData eventData) =>
						{
							manager.Controller.Avatar?.StartPenlightTime(eventData);
						}, () =>
						{
							manager.Controller.Avatar?.FinishPenlightTime();
						});
					}
				}
				foreach (global::UnityEngine.Timeline.TrackAsset item5 in timelineAsset.GetOutputTracks().Where((global::UnityEngine.Timeline.TrackAsset track) =>
				{
					if (track is not null)
					{
						bool flag = track is global::Sekai.LivePerformance.ActionTimeTrack;
						if (!flag)
						{
							return false;
						}
						global::Sekai.LivePerformance.ActionTimeTrack actionTimeTrack = track as global::Sekai.LivePerformance.ActionTimeTrack;
						return flag;
					}
					return false;
				}))
				{
					foreach (global::UnityEngine.Timeline.TimelineClip item6 in item5.GetClips().Where((global::UnityEngine.Timeline.TimelineClip clip) =>
					{
						UnityEngine.Object asset = clip.asset;
						if (asset is not null)
						{
							bool flag = asset is global::Sekai.LivePerformance.ActionTimeClip;
							if (!flag)
							{
								return false;
							}
							global::Sekai.LivePerformance.ActionTimeClip actionTimeClip = asset as global::Sekai.LivePerformance.ActionTimeClip;
							return flag;
						}
						return false;
					}))
					{
						(item6.asset as global::Sekai.LivePerformance.ActionTimeClip).Behaviour.Setup((global::Sekai.LivePerformance.ActionTimeBehaviour.EventData eventData) =>
						{
							manager.Controller.Avatar?.StartActionTime(eventData);
						}, () =>
						{
							manager.Controller.Avatar?.FinishActionTime();
						});
					}
				}
				foreach (global::UnityEngine.Timeline.TrackAsset item9 in timelineAsset.GetOutputTracks().Where((global::UnityEngine.Timeline.TrackAsset track) =>
				{
					if (track is not null)
					{
						bool flag = track is global::Sekai.LivePerformance.AvatarTrack;
						if (!flag)
						{
							return false;
						}
						global::Sekai.LivePerformance.AvatarTrack avatarTrack = track as global::Sekai.LivePerformance.AvatarTrack;
						return flag;
					}
					return false;
				}))
				{
					foreach (global::UnityEngine.Timeline.TimelineClip item10 in item9.GetClips().Where((global::UnityEngine.Timeline.TimelineClip clip) =>
					{
						UnityEngine.Object asset = clip.asset;
						if (asset is not null)
						{
							bool flag = asset is global::Sekai.LivePerformance.AvatarClip;
							if (!flag)
							{
								return false;
							}
							global::Sekai.LivePerformance.AvatarClip avatarClip = asset as global::Sekai.LivePerformance.AvatarClip;
							return flag;
						}
						return false;
					}))
					{
						(item10.asset as global::Sekai.LivePerformance.AvatarClip).Behaviour.Setup((global::Sekai.LivePerformance.AvatarBehaviour.EventData eventData) =>
						{
							ExecuteAvatarEvent(eventData);
						});
					}
				}
				foreach (global::UnityEngine.Timeline.TrackAsset item11 in timelineAsset.GetOutputTracks().Where((global::UnityEngine.Timeline.TrackAsset track) =>
				{
					if (track is not null)
					{
						bool flag = track is global::Sekai.LivePerformance.PenlightTrack;
						if (!flag)
						{
							return false;
						}
						global::Sekai.LivePerformance.PenlightTrack penlightTrack = track as global::Sekai.LivePerformance.PenlightTrack;
						return flag;
					}
					return false;
				}))
				{
					foreach (global::UnityEngine.Timeline.TimelineClip item12 in item11.GetClips().Where((global::UnityEngine.Timeline.TimelineClip clip) =>
					{
						UnityEngine.Object asset = clip.asset;
						if (asset is not null)
						{
							bool flag = asset is global::Sekai.LivePerformance.PenlightClip;
							if (!flag)
							{
								return false;
							}
							global::Sekai.LivePerformance.PenlightClip penlightClip = asset as global::Sekai.LivePerformance.PenlightClip;
							return flag;
						}
						return false;
					}))
					{
						(item12.asset as global::Sekai.LivePerformance.PenlightClip).Behaviour.Setup((global::Sekai.LivePerformance.PenlightBehaviour.EventData eventData) =>
						{
							ExecutePenlightEvent(eventData);
						});
					}
				}
				foreach (global::UnityEngine.Timeline.TrackAsset item13 in timelineAsset.GetOutputTracks().Where((global::UnityEngine.Timeline.TrackAsset track) =>
				{
					if (track is not null)
					{
						bool flag = track is global::Sekai.LivePerformance.SoundEffectTrack;
						if (!flag)
						{
							return false;
						}
						global::Sekai.LivePerformance.SoundEffectTrack soundEffectTrack = track as global::Sekai.LivePerformance.SoundEffectTrack;
						return flag;
					}
					return false;
				}))
				{
					foreach (global::UnityEngine.Timeline.TimelineClip item14 in item13.GetClips().Where((global::UnityEngine.Timeline.TimelineClip clip) =>
					{
						UnityEngine.Object asset = clip.asset;
						if (asset is not null)
						{
							bool flag = asset is global::Sekai.LivePerformance.SoundEffectClip;
							if (!flag)
							{
								return false;
							}
							global::Sekai.LivePerformance.SoundEffectClip soundEffectClip = asset as global::Sekai.LivePerformance.SoundEffectClip;
							return flag;
						}
						return false;
					}))
					{
						global::Sekai.LivePerformance.SoundEffectBehaviour behaviour = (item14.asset as global::Sekai.LivePerformance.SoundEffectClip).Behaviour;
						behaviour.Setup((global::Sekai.LivePerformance.SoundEffectBehaviour.EventData eventData) =>
						{
							global::Sekai.LivePerformance.SoundEffectBehaviour soundEffectBehaviour = behaviour;
							this.ExecuteSoundEffectEvent(soundEffectBehaviour.eventData);
						});
					}
				}
				foreach (global::UnityEngine.Timeline.TrackAsset item15 in timelineAsset.GetOutputTracks().Where((global::UnityEngine.Timeline.TrackAsset track) =>
				{
					if (track is not null)
					{
						bool flag = track is global::Sekai.LivePerformance.FarAvatarPenlightTrack;
						if (!flag)
						{
							return false;
						}
						global::Sekai.LivePerformance.FarAvatarPenlightTrack farAvatarPenlightTrack = track as global::Sekai.LivePerformance.FarAvatarPenlightTrack;
						return flag;
					}
					return false;
				}))
				{
					AvatarManager avatar = controller.Avatar;
					if (avatar != null && avatar.FarAvatarGroup != null)
					{
						((global::Sekai.LivePerformance.FarAvatarPenlightTrack)item15).FarAvatarGroup = avatar.FarAvatarGroup;
					}
				}
			}
		}

		public void FadeIn(float duration)
		{
			controller.Stage.UpdateGlobalIntensity(1f, duration);
			controller.Stage.UpdateStageGrowLight(1f, duration);
			controller.Avatar?.UpdateVirtualLiveGayaNormal(0f, duration);
			controller.Avatar?.UpdateVirtualLiveGayaCheer(0f, duration);
			controller.Avatar?.UpdateVirtualLiveGayaNormalBuzzAndClap(0f, duration);
			controller.Avatar?.UpdateVirtualLiveGayaCheerBuzzAndClap(0f, duration);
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
			float musicVideoStartTime = this.liveData.MusicVideoStartTime;
			float timelineSec;
			if (controller.IsExternalClockDriven || bgmId == 0u)
			{
				timelineSec = global::UnityEngine.Mathf.Max(0f, (float)timeMs / 1000f) + musicVideoStartTime;
				SetDirectorTime(timelineSec, isCatchingUp);
			}
			else
			{
				long num = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Time(bgmId);
				timelineSec = (num >= 0L)
					? global::UnityEngine.Mathf.Max(0f, (float)num / 1000f)
					: (global::UnityEngine.Mathf.Max(0f, (float)timeMs / 1000f) + musicVideoStartTime);
			}
			this.musicScore.Update(timelineSec - musicVideoStartTime);
			global::Sekai.Live.MusicScoreInfo currentFrameInfo = global::Sekai.Live.MusicScore.CurrentFrameInfo;
			int bar = currentFrameInfo.bar;
			float barProgress = currentFrameInfo.barProgress;
			var monitorMgr = Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Core.LiveMonitorManager>.Instance;
			if (monitorMgr != null) monitorMgr.SetTime(timelineSec);
			global::Sekai.Core.SekaiGlobalFlipBookProjector.SetTime(timelineSec);
			global::Sekai.Core.CharacterModel.MusicTime = timelineSec;
			if (bar > 0 || barProgress > 0f)
			{
				ExecutePerformance(currentFrameInfo);
				AvatarManager avatar = controller.Avatar;
				if (avatar != null)
				{
					if (this.liveData.IsExistsLivePerformanceTimeline)
					{
						avatar.UpdateRhythm(currentFrameInfo, currentAvatarEventTimeline);
					}
					else
					{
						avatar.UpdateRhythm(currentFrameInfo, currentAvatarEvent);
					}
				}
				controller.Stage.UpdateRhythm(currentFrameInfo);
			}
		}

		/// <summary>
		/// The engine evaluates the directors as in the original, so they stay ordered behind the stage's own animation
		/// graph. Only the time comes from the replay clock: the graph itself stands still, also while paused.
		/// </summary>
		private void SetDirectorTime(float timelineSec, bool evaluateNow)
		{
			for (int i = 0; i < playableDirectors.Count; i++)
			{
				var director = playableDirectors[i];
				if (director == null)
				{
					continue;
				}
				if (director.playableGraph.IsValid() && director.playableGraph.GetRootPlayableCount() > 0)
				{
					global::UnityEngine.Playables.PlayableExtensions.SetSpeed(director.playableGraph.GetRootPlayable(0), 0.0);
				}
				// A director that reaches its end stops and drops its last pose.
				double lastSec = global::System.Math.Max(0.0, director.duration - 0.001);
				director.time = global::System.Math.Min(timelineSec, lastSec);
				if (evaluateNow)
				{
					director.Evaluate();
				}
			}
		}

		/// <summary>Move inside the running song. Event-driven songs are rebuilt from the first event.</summary>
		public void SeekTo(long timeMs, bool restartAudio)
		{
			if (restartAudio)
			{
				RestartAudio(timeMs);
			}
			else
			{
				StopAudio();
			}
			if (!liveData.IsExistsLivePerformanceTimeline)
			{
				startPerformanceIndex = 0;
				currentAvatarEvent = null;
				currentAvatarEventTimeline = null;
				controller.Stage.UnspawnEffects();
				controller.Stage.Reset();
			}
			global::UnityEngine.ParticleSystem[] particles = controller.GetComponentsInChildren<global::UnityEngine.ParticleSystem>();
			float[] particleTimes = global::System.Array.ConvertAll(particles, x => x.time);
			CatchUp(timeMs);
			// Bursts from before the jump would hang on, in a paused replay forever. Effects entered by the jump have been restarted.
			for (int i = 0; i < particles.Length; i++)
			{
				if (particles[i] != null && !particles[i].isEmitting && particles[i].time == particleTimes[i])
				{
					particles[i].Clear(withChildren: false);
				}
			}
		}

		/// <summary>Leaves this song's stage as the end of the song does, without its performers, sound and effects.</summary>
		public void ShowStageEnd()
		{
			// With the manager given, a song with a timeline gets its stage put at the end of it (SetupMCStage).
			controller.Stage.SpawnStage(liveData.StageModelData, manager, null, useMcExtension: false);
			if (!liveData.IsExistsLivePerformanceTimeline)
			{
				// It plays on while the stage fades out.
				float endSec = (float)Duration / 1000f + VirtualLiveController.FadeOutTime;
				musicScore.Update(endSec);
				float endBars = global::Sekai.Live.MusicScore.CurrentFrameInfo.bar + global::Sekai.Live.MusicScore.CurrentFrameInfo.barProgress;
				StageAnimationSample Sample(StageAnimationTarget target, PerformanceEvent x) => new StageAnimationSample(target, (IRhythmEvent)x,
					endSec - musicScore.GetTimeFromBar(x.Bar, x.BarProgress), endBars - x.Bar - x.BarProgress);
				controller.Stage.SampleAnimations(from x in liveData.LivePerformanceData.GetPerformanceArray()
					where x is StageEvent || x is ExtensionModelAnimationEvent
					select Sample(!(x is StageEvent stageEvent) ? StageAnimationTarget.ExtensionModel
						: stageEvent.StageIndex < 0 ? StageAnimationTarget.StageModel
						: controller.Stage.GetStageDecorationAnimationTarget(stageEvent.StageIndex), x));
			}
			controller.Stage.Reset();
			controller.Avatar?.FarAvatarGroup?.ResetPenlightVisibleOverride();
		}

		/// <summary>First evaluation after a jump: applies past events without their one-shot sounds.</summary>
		public void CatchUp(long timeMs)
		{
			isCatchingUp = true;
			try
			{
				Execute(timeMs);
			}
			finally
			{
				isCatchingUp = false;
			}
		}

		public void RestartAudio(long timeMs)
		{
			StopAudio();
			if (!controller.IsAudioMutedForRender && timeMs >= 0L && timeMs < Duration)
			{
				float seekSec = (float)timeMs / 1000f + liveData.MusicVideoStartTime;
				bgmId = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVRBGM(liveData.Vocal.assetbundleName + "_VR", seekSec);
			}
		}

		private void StopAudio()
		{
			if (bgmId != 0u)
			{
				CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(bgmId);
				bgmId = 0u;
			}
		}

		/// <summary>The original drives the song from the sound driver's position; the replay clock is corrected towards it.</summary>
		public bool TryGetAudioTimeMs(out long timeMs)
		{
			timeMs = 0L;
			if (bgmId == 0u)
			{
				return false;
			}
			long audioMs = CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.Time(bgmId);
			if (audioMs <= 0L)
			{
				return false;
			}
			timeMs = audioMs - (long)(liveData.MusicVideoStartTime * 1000f);
			return true;
		}

		private void ExecutePerformance(global::Sekai.Live.MusicScoreInfo info)
		{
			if (liveData.IsExistsLivePerformanceTimeline)
			{
				return;
			}
			PerformanceEvent[] array = performanceEventArray;
			int num = startPerformanceIndex;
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
				PerformanceEvent performanceEvent = array[num2];
				int bar = performanceEvent.Bar;
				if (info.bar < bar)
				{
					break;
				}
				if (info.bar == bar)
				{
					float barProgress = performanceEvent.BarProgress;
					if (info.barProgress < barProgress)
					{
						break;
					}
				}
				startPerformanceIndex++;
				if (performanceEvent is AvatarEvent)
				{
					ExecuteAvatarEvent(performanceEvent as AvatarEvent);
				}
				else if (performanceEvent is PenlightEvent)
				{
					ExecutePenlightEvent(performanceEvent as PenlightEvent);
				}
				else if (performanceEvent is SoundEffectEvent)
				{
					ExecuteSoundEffectEvent(performanceEvent as SoundEffectEvent);
				}
				else if (performanceEvent is AmbientLightEvent)
				{
					ExecuteAmbientLightEvent(performanceEvent as AmbientLightEvent);
				}
				else if (performanceEvent is FogEvent)
				{
					ExecuteFogEvent(performanceEvent as FogEvent);
				}
				else if (performanceEvent is StageEvent)
				{
					ExecuteStageEvent(performanceEvent as StageEvent);
				}
				else if (performanceEvent is ExtensionModelAnimationEvent)
				{
					ExecuteExtensionModelAnimationEvent(performanceEvent as ExtensionModelAnimationEvent);
				}
				else if (performanceEvent is EffectEvent)
				{
					ExecuteEffectEvent(performanceEvent as EffectEvent);
				}
				else
				{
					bool flag = performanceEvent is JumpEvent;
					if (!flag || !flag)
					{
						bool flag2 = performanceEvent is ActionTimeEvent;
						if (!flag2 || !flag2)
						{
							bool flag3 = performanceEvent is PenlightTimeEvent;
							if (!flag3 || !flag3)
							{
								goto IL_04be;
							}
						}
					}
					ExecuteTimeEvent((IPersistentEvent)performanceEvent);
				}
				IL_04be:
				array = performanceEventArray;
				num++;
				num2++;
			}
		}

		private void ExecuteAvatarEvent(AvatarEvent avatarEvent)
		{
			currentAvatarEvent = avatarEvent;
			global::Sekai.MasterAvatarMotion masterAvatarMotion = CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(avatarEvent.AvatarMotionId);
			controller.Avatar?.ChangeOtherAvatarMotion(masterAvatarMotion);
		}

		private void ExecuteAvatarEvent(global::Sekai.LivePerformance.AvatarBehaviour.EventData avatarEvent)
		{
			currentAvatarEventTimeline = avatarEvent;
			global::Sekai.MasterAvatarMotion masterAvatarMotion = CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(avatarEvent.motionID);
			controller.Avatar?.ChangeOtherAvatarMotion(masterAvatarMotion);
		}

		private void ExecutePenlightEvent(PenlightEvent penlightEvent)
		{
			controller.Avatar?.ChangeOtherPenlightColor(end: penlightEvent.PenlightRangeEnd, offset: penlightEvent.Offset, start: penlightEvent.PenlightRangeStart, colorId: penlightEvent.PenlightColorId);
		}

		private void ExecutePenlightEvent(global::Sekai.LivePerformance.PenlightBehaviour.EventData penlightEvent)
		{
			controller.Avatar?.ChangeOtherPenlightColor(penlightEvent.colorID, penlightEvent.start, penlightEvent.end, penlightEvent.noise);
		}

		private void ExecuteSoundEffectEvent(SoundEffectEvent soundEffectEvent)
		{
			// Replaying every past one-shot at once after a seek would be a wall of noise.
			if (isCatchingUp)
			{
				return;
			}
			if (CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ExistsCueName(soundEffectEvent.SoundEffect))
			{
				CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSEOneShot(soundEffectEvent.SoundEffect);
			}
		}

		private void ExecuteSoundEffectEvent(global::Sekai.LivePerformance.SoundEffectBehaviour.EventData soundEffectEvent)
		{
			if (CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.ExistsCueName(soundEffectEvent.cueName))
			{
				CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSEOneShot(soundEffectEvent.cueName);
			}
		}

		private void ExecuteAmbientLightEvent(AmbientLightEvent ambientLightEvent)
		{
			VirtualLiveController virtualLiveController = controller;
			int characterIndex = ambientLightEvent.CharacterIndex;
			IStageManager stage = virtualLiveController.Stage;
			global::UnityEngine.Color color = ambientLightEvent.Color;
			float intensity = ambientLightEvent.Intensity;
			if ((uint)characterIndex >> 31 << 31 == 0)
			{
				stage.UpdateCharacterAmbientLight(color, intensity, ambientLightEvent.CharacterIndex, ambientLightEvent.Duration);
			}
			else
			{
				stage.UpdateStageAmbientLight(color, intensity, ambientLightEvent.Duration);
			}
		}

		private void ExecuteFogEvent(FogEvent fogEvent)
		{
			controller.Stage.UpdateFog(near: fogEvent.Near, far: fogEvent.Far, duration: fogEvent.Duration, color: fogEvent.Color);
		}

		private void ExecuteEffectEvent(EffectEvent effectEvent)
		{
			float eventDurationTime = GetEventDurationTime(effectEvent);
			float eventOffsetTime = GetEventOffsetTime(effectEvent);
			if (isCatchingUp && eventDurationTime <= eventOffsetTime)
			{
				return;
			}
			VirtualLiveController virtualLiveController = controller;
			int characterIndex = effectEvent.CharacterIndex;
			IStageManager stage = virtualLiveController.Stage;
			string assetbundleName = effectEvent.AssetbundleName;
			if ((uint)characterIndex >> 31 << 31 == 0)
			{
				stage.SpawnCharacterEffect(assetbundleName, effectEvent.CharacterIndex, eventDurationTime - eventOffsetTime, eventOffsetTime);
			}
			else
			{
				stage.SpawnStageEffect(assetbundleName, eventDurationTime - eventOffsetTime, eventOffsetTime);
			}
		}

		private void ExecuteStageEvent(StageEvent stageEvent)
		{
			VirtualLiveController virtualLiveController = controller;
			int stageIndex = stageEvent.StageIndex;
			IStageManager stage = virtualLiveController.Stage;
			if ((uint)stageIndex >> 31 << 31 == 0)
			{
				stage.PlayAnimation(controller.Stage.GetStageDecorationAnimationTarget(stageEvent.StageIndex), stageEvent);
			}
			else
			{
				stage.PlayAnimation(StageAnimationTarget.StageModel, stageEvent);
			}
		}

		private void ExecuteExtensionModelAnimationEvent(ExtensionModelAnimationEvent extensionModelAnimationEvent)
		{
			controller.Stage.PlayAnimation(StageAnimationTarget.ExtensionModel, extensionModelAnimationEvent);
		}

		private void ExecuteTimeEvent(IPersistentEvent timeEvent)
		{
			float eventDurationTime = GetEventDurationTime(timeEvent);
			float eventOffsetTime = GetEventOffsetTime(timeEvent);
			manager.OnTriggerTimeEvent(timeEvent, eventDurationTime - eventOffsetTime);
		}

		private float GetEventDurationTime(IPersistentEvent persistentEvent)
		{
			float timeFromBar = this.musicScore.GetTimeFromBar(persistentEvent.Bar, persistentEvent.BarProgress);
			global::Sekai.Live.MusicScore musicScore = this.musicScore;
			int bar = persistentEvent.Bar;
			float duration = persistentEvent.Duration;
			float barProgress = persistentEvent.BarProgress;
			float duration2 = persistentEvent.Duration;
			if (musicScore == null)
			{
				throw new global::System.NullReferenceException();
			}
			float num = global::ReSekai.Decompiler.NativeImports.fmodf(duration2, 1f);
			int num2;
			if (duration == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = duration;
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			return musicScore.GetTimeFromBar(num2 + bar, barProgress + num) - timeFromBar;
		}

		private float GetEventOffsetTime(IPersistentEvent persistentEvent)
		{
			global::Sekai.Live.MusicScore musicScore = this.musicScore;
			int bar = global::Sekai.Live.MusicScore.CurrentFrameInfo.bar;
			float barProgress = global::Sekai.Live.MusicScore.CurrentFrameInfo.barProgress;
			float timeFromBar = musicScore.GetTimeFromBar(persistentEvent.Bar, persistentEvent.BarProgress);
			float num = this.musicScore.GetTimeFromBar(bar, barProgress) - timeFromBar;
			float num2 = 0f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			return (num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3)))));
		}

		public void Uninit(bool exit = false)
		{
			CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopBGM(bgmId);
			manager.MusicVideo.ReleaseClipObjects(playableDirectors);
			foreach (global::UnityEngine.Playables.PlayableDirector playableDirector in playableDirectors)
			{
				if (playableDirector == null) continue;
				playableDirector.Stop();
				UnityEngine.Object.Destroy(playableDirector.gameObject);
			}
			// States are re-entered when seeking, so never keep the destroyed directors.
			playableDirectors.Clear();
			bgmId = 0u;
			controller.Avatar?.EndAdjustRhythm();
			controller.Stage.Reset();
			LivePerformanceManager livePerformanceManager = manager;
			global::Sekai.LiveData liveData = this.liveData;
			livePerformanceManager.MusicVideo.UnbindObjects(stageModelData: liveData.StageModelData, character3dIds: liveData.Character3dIds, musicVideoData: liveData.MusicVideoData);
			controller.Stage.UnspawnEffects();
			controller.VlResource.UnloadCharacter();
			global::Sekai.LiveData liveData2 = this.liveData;
			for (long num = 0L; num < liveData2.TimelineBundleNames.Length; num++)
			{
				global::Sekai.AssetManager instance = CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance;
				string[] timelineBundleNames = this.liveData.TimelineBundleNames;
				if ((uint)num >= (uint)timelineBundleNames.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (instance is null)
				{
					throw new global::System.NullReferenceException();
				}
				instance.Dispose(timelineBundleNames[(nint)num]);
				liveData2 = this.liveData;
			}
			global::UnityEngine.AsyncOperation asyncOperation = global::UnityEngine.Resources.UnloadUnusedAssets();
			controller.Avatar?.FarAvatarGroup?.ResetPenlightVisibleOverride();
			controller.Stage.GlobalSpotLight.Reset();
		}

		public void Pause()
		{
			StopAudio();
			if (controller.IsExternalClockDriven)
			{
				// The time already stands still; a paused director would leave the stage to its idle graph.
				return;
			}
			foreach (global::UnityEngine.Playables.PlayableDirector playableDirector in playableDirectors)
			{
				playableDirector.Pause();
			}
		}

		public void Resume(long timeMs)
		{
			float seekSec = global::UnityEngine.Mathf.Max(0f, (float)timeMs / 1000f) + liveData.MusicVideoStartTime;
			RestartAudio(global::System.Math.Max(0L, timeMs));
			if (controller.IsExternalClockDriven)
			{
				SetDirectorTime(seekSec, evaluateNow: true);
				return;
			}
			foreach (global::UnityEngine.Playables.PlayableDirector item in playableDirectors)
			{
				item.time = seekSec;
				item.Play();
			}
		}

		public void Skip()
		{
			foreach (global::UnityEngine.Playables.PlayableDirector playableDirector in playableDirectors)
			{
				playableDirector.Stop();
			}
		}
	}
}
