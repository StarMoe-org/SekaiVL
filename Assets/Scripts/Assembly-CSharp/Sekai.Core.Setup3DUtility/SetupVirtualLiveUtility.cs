using System.Collections.Generic;
using System.Collections.ObjectModel;
using Sekai.Core.Live;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Setup3DUtility
{
	public static class SetupVirtualLiveUtility
	{
		public static void MuteMVPerformTracks(global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableDirector> playableDirectors, global::Sekai.Core.MainCamera mainCamera, global::System.Collections.ObjectModel.ReadOnlyCollection<string> postEffectTrackNames)
		{
			foreach (global::UnityEngine.Playables.PlayableDirector playableDirector in playableDirectors)
			{
				global::UnityEngine.Playables.PlayableAsset playableAsset = playableDirector.playableAsset;
				global::UnityEngine.Timeline.TimelineAsset timelineAsset = ((playableAsset is null || !(playableAsset is global::UnityEngine.Timeline.TimelineAsset)) ? null : (playableAsset as global::UnityEngine.Timeline.TimelineAsset));
				if (timelineAsset == null)
				{
					break;
				}
				foreach (global::UnityEngine.Timeline.TrackAsset outputTrack in timelineAsset.GetOutputTracks())
				{
					if (outputTrack is null)
					{
						continue;
					}
					if (outputTrack is global::Sekai.Core.Live.PostEffectTrackAsset)
					{
						global::Sekai.Core.Live.PostEffectTrackAsset postEffectTrackAsset = outputTrack as global::Sekai.Core.Live.PostEffectTrackAsset;
						if (mainCamera.PostEffect != null)
						{
							for (int num = 0; num < postEffectTrackNames.Count; num++)
							{
								postEffectTrackAsset.muted = postEffectTrackAsset.name != postEffectTrackNames[num];
							}
						}
					}
					bool flag = outputTrack is global::Sekai.Core.Live.CharacterMeshOffTrack;
					if (!flag || !flag)
					{
						bool flag2 = outputTrack is global::Sekai.Core.Live.AccessoryActiveTrack;
						if (!flag2 || !flag2)
						{
							bool flag3 = outputTrack is global::Sekai.Core.Live.CharacterReflectionOffTrack;
							if (!flag3 || !flag3)
							{
								bool flag4 = outputTrack is global::Sekai.Core.Live.CharacterOverrideTrack;
								if (!flag4 || !flag4)
								{
									bool flag5 = outputTrack is global::Sekai.Core.Live.CharacterHeightOverrideTrack;
									if (!flag5 || !flag5)
									{
										bool flag6 = outputTrack is global::Sekai.Core.Live.MusicItemScaleOverrideTrack;
										if (!flag6 || !flag6)
										{
											bool flag7 = outputTrack is global::Sekai.Core.Live.CharacterHeelOffsetOffTrack;
											if (!flag7 || !flag7)
											{
												bool flag8 = outputTrack is global::Sekai.Core.Live.CharacterWindVolumeTrack;
												if (!flag8 || !flag8)
												{
													bool flag9 = outputTrack is global::Sekai.Core.Live.SpringBoneSlowTrack;
													if (!flag9 || !flag9)
													{
														bool flag10 = outputTrack is global::Sekai.Core.Live.EyeFlipbookTrack;
														if (!flag10 || !flag10)
														{
															continue;
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
					outputTrack.muted = true;
				}
			}
		}
	}
}
