using System;
using System.Collections.Generic;
using System.Linq;
using CP.Extensions;
using Sekai.MCTimeline;
using Sekai.VirtualLive;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Core.VirtualLive
{
	public class MCTimelineUtil
	{
		public static void SetMotion(int characterId, PerformerModel character, global::UnityEngine.Timeline.TimelineAsset timeline)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			global::System.Collections.Generic.List<string> list2 = new global::System.Collections.Generic.List<string>();
			global::System.Collections.Generic.List<string> list3 = new global::System.Collections.Generic.List<string>();
			list3.Add("w_lookleft_02");
			list3.Add("w_lookleft_01");
			list3.Add("w_lookright_02");
			list3.Add("w_lookright_01");
			global::Sekai.MCTimeline.MCTimelineCharacterMoveTrack characterTrack = GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterMoveTrack>(characterId, timeline);
			if (characterTrack != null)
			{
				list.AddRange(GetMoveMotionKey(characterId, characterTrack));
				list2.AddRange(GetFacialKey<global::Sekai.MCTimeline.CharacterMoveClip>(characterId, characterTrack));
			}
			foreach (global::Sekai.MCTimeline.MCTimelineCharacterMotionTrack characterTrack3 in GetCharacterTracks<global::Sekai.MCTimeline.MCTimelineCharacterMotionTrack>(characterId, timeline))
			{
				list.AddRange(GetMotionKey<global::Sekai.MCTimeline.CharacterMotionClip>(characterId, characterTrack3));
				list2.AddRange(GetFacialKey<global::Sekai.MCTimeline.CharacterMotionClip>(characterId, characterTrack3));
			}
			global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack characterTrack2 = GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack>(characterId, timeline);
			if (characterTrack2 != null)
			{
				list.AddRange(GetMotionKey<global::Sekai.MCTimeline.CharacterSpawnClip>(characterId, characterTrack2));
				list2.AddRange(GetFacialKey<global::Sekai.MCTimeline.CharacterSpawnClip>(characterId, characterTrack2));
			}
			foreach (string item in list)
			{
				character.SetupMotion(item);
			}
			foreach (string item2 in list2)
			{
				character.SetupFacial(item2);
			}
			foreach (string item3 in list3)
			{
				character.SetupFootMotion(item3);
			}
		}

		public static global::System.Collections.Generic.List<string> GetMoveMotionKey(int characterId, global::Sekai.MCTimeline.MCTimelineCharacterBaseTrack track)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (track == null)
			{
				return new global::System.Collections.Generic.List<string>();
			}
			if (track.CharacterId != characterId)
			{
				return list;
			}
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
			return list;
		}

		public static global::System.Collections.Generic.List<string> GetMotionKey<T>(int characterId, global::Sekai.MCTimeline.MCTimelineCharacterBaseTrack track) where T : global::Sekai.MCTimeline.MCTimelineCharacterBaseClip
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (track == null)
			{
				return new global::System.Collections.Generic.List<string>();
			}
			if (track.CharacterId != characterId)
			{
				return list;
			}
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
			return list;
		}

		public static global::System.Collections.Generic.List<string> GetFacialKey<T>(int characterId, global::Sekai.MCTimeline.MCTimelineCharacterBaseTrack track) where T : global::Sekai.MCTimeline.MCTimelineCharacterBaseClip
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (track == null)
			{
				return new global::System.Collections.Generic.List<string>();
			}
			if (track.CharacterId != characterId)
			{
				return list;
			}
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
			return list;
		}

		public static T GetCharacterTrack<T>(int characterId, global::UnityEngine.Timeline.TimelineAsset timeline) where T : global::Sekai.MCTimeline.MCTimelineCharacterBaseTrack
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = (from t in timeline.GetOutputTracks()
				where t.GetType() == typeof(T)
				select t).ToList();
			T val;
			if (list.Count != 0)
			{
				using global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset>.Enumerator enumerator = list.GetEnumerator();
				do
				{
					if (!enumerator.MoveNext())
					{
						val = null;
						break;
					}
					val = enumerator.Current as T;
					if (val is null)
					{
						throw new global::System.NullReferenceException();
					}
					if (val is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				while (val.CharacterId != characterId);
			}
			else
			{
				val = null;
			}
			return val;
		}

		public static global::System.Collections.Generic.List<T> GetCharacterTracks<T>(int characterId, global::UnityEngine.Timeline.TimelineAsset timeline) where T : global::Sekai.MCTimeline.MCTimelineCharacterBaseTrack
		{
			global::System.Collections.Generic.List<global::UnityEngine.Timeline.TrackAsset> list = (from t in timeline.GetOutputTracks()
				where t.GetType() == typeof(T)
				select t).ToList();
			global::System.Collections.Generic.List<T> list2 = new global::System.Collections.Generic.List<T>();
			if (list.Count != 0)
			{
				foreach (global::UnityEngine.Timeline.TrackAsset item in list)
				{
					if (!(item is T val))
					{
						throw new global::System.NullReferenceException();
					}
					if (val is null)
					{
						throw new global::System.InvalidCastException();
					}
					if (val.CharacterId == characterId)
					{
						list2.Add(val);
					}
				}
			}
			else
			{
				list2 = null;
			}
			return list2;
		}

		public static global::UnityEngine.Vector3 GetLastPosition(int characterId, double time, global::UnityEngine.Timeline.TimelineAsset timeline)
		{
			float x = global::UnityEngine.Vector3.zero.x;
			float y = global::UnityEngine.Vector3.zero.y;
			float z = global::UnityEngine.Vector3.zero.z;
			global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack characterTrack = GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack>(characterId, timeline);
			if (characterTrack != null)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>.Enumerator enumerator = characterTrack.GetClips().ToList().GetEnumerator();
				global::Sekai.MCTimeline.CharacterSpawnClip characterSpawnClip = null;
				try
				{
					while (enumerator.MoveNext())
					{
						global::UnityEngine.Timeline.TimelineClip current = enumerator.Current;
						if (current.end <= time)
						{
							UnityEngine.Object asset = current.asset;
							characterSpawnClip = ((asset is null || !(asset is global::Sekai.MCTimeline.CharacterSpawnClip)) ? null : (asset as global::Sekai.MCTimeline.CharacterSpawnClip));
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				if (!(characterSpawnClip != null))
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
					return new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					};
				}
				global::UnityEngine.Vector3 position = characterSpawnClip.GetPosition();
				float x2 = position.x;
				float y2 = position.y;
				z = position.z;
				y = y2;
				x = x2;
			}
			global::Sekai.MCTimeline.MCTimelineCharacterMoveTrack characterTrack2 = GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterMoveTrack>(characterId, timeline);
			if (characterTrack2 != null)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>.Enumerator enumerator2 = characterTrack2.GetClips().ToList().GetEnumerator();
				global::Sekai.MCTimeline.CharacterMoveClip characterMoveClip = null;
				try
				{
					while (enumerator2.MoveNext())
					{
						global::UnityEngine.Timeline.TimelineClip current2 = enumerator2.Current;
						if (current2.end <= time)
						{
							UnityEngine.Object asset2 = current2.asset;
							characterMoveClip = ((asset2 is null || !(asset2 is global::Sekai.MCTimeline.CharacterMoveClip)) ? null : (asset2 as global::Sekai.MCTimeline.CharacterMoveClip));
						}
					}
				}
				finally
				{
					enumerator2.Dispose();
				}
				if (!(characterMoveClip != null))
				{
					return new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					};
				}
				global::UnityEngine.Vector3 position2 = characterMoveClip.GetPosition(characterMoveClip);
				float x3 = position2.x;
				float y3 = position2.y;
				z = position2.z;
				y = y3;
				x = x3;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public static global::UnityEngine.Vector3 GetLastRotate(int characterId, double time, global::UnityEngine.Timeline.TimelineAsset timeline, global::UnityEngine.Vector3 lastPosition)
		{
			global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack characterTrack = GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack>(characterId, timeline);
			float num;
			float x;
			float y;
			float z;
			if (!(characterTrack != null))
			{
				num = 0f;
			}
			else
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>.Enumerator enumerator = characterTrack.GetClips().ToList().GetEnumerator();
				global::Sekai.MCTimeline.CharacterSpawnClip characterSpawnClip = null;
				try
				{
					while (enumerator.MoveNext())
					{
						global::UnityEngine.Timeline.TimelineClip current = enumerator.Current;
						if (current.end <= time)
						{
							UnityEngine.Object asset = current.asset;
							characterSpawnClip = ((asset is null || !(asset is global::Sekai.MCTimeline.CharacterSpawnClip)) ? null : (asset as global::Sekai.MCTimeline.CharacterSpawnClip));
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				if (!(characterSpawnClip != null))
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
					return new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					};
				}
				num = GetRotation(characterSpawnClip.Direction, characterSpawnClip.DirectionPos, characterSpawnClip.GetPosition(), characterSpawnClip.BuiledData);
			}
			global::Sekai.MCTimeline.MCTimelineCharacterMoveTrack characterTrack2 = GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterMoveTrack>(characterId, timeline);
			double num2;
			if (!(characterTrack2 != null))
			{
				num2 = 0.0;
			}
			else
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>.Enumerator enumerator2 = characterTrack2.GetClips().ToList().GetEnumerator();
				global::Sekai.MCTimeline.CharacterMoveClip characterMoveClip = null;
				num2 = 0.0;
				try
				{
					while (enumerator2.MoveNext())
					{
						global::UnityEngine.Timeline.TimelineClip current2 = enumerator2.Current;
						if (current2.end <= time)
						{
							UnityEngine.Object asset2 = current2.asset;
							characterMoveClip = ((asset2 is null || !(asset2 is global::Sekai.MCTimeline.CharacterMoveClip)) ? null : (asset2 as global::Sekai.MCTimeline.CharacterMoveClip));
							num2 = current2.end;
						}
					}
				}
				finally
				{
					enumerator2.Dispose();
				}
				if (characterMoveClip != null)
				{
					num = GetRotation(characterMoveClip.Direction, characterMoveClip.DirectionPos, characterMoveClip.GetPosition(characterMoveClip), characterMoveClip.BuiledData);
				}
			}
			global::Sekai.MCTimeline.MCTimelineCharacterRotateTrack characterTrack3 = GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterRotateTrack>(characterId, timeline);
			float x2;
			float y2;
			float z2;
			if (characterTrack3 != null)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>.Enumerator enumerator3 = characterTrack3.GetClips().ToList().GetEnumerator();
				global::Sekai.MCTimeline.CharacterRotateClip characterRotateClip = null;
				try
				{
					while (enumerator3.MoveNext())
					{
						global::UnityEngine.Timeline.TimelineClip current3 = enumerator3.Current;
						if (current3.end <= time && current3.end > num2)
						{
							UnityEngine.Object asset3 = current3.asset;
							characterRotateClip = ((asset3 is null || !(asset3 is global::Sekai.MCTimeline.CharacterRotateClip)) ? null : (asset3 as global::Sekai.MCTimeline.CharacterRotateClip));
							num2 = current3.end;
						}
					}
				}
				finally
				{
					enumerator3.Dispose();
				}
				if (!(characterRotateClip != null))
				{
					x2 = global::UnityEngine.Vector3.up.x;
					y2 = global::UnityEngine.Vector3.up.y;
					z2 = global::UnityEngine.Vector3.up.z;
					x = num * x2;
					y = num * y2;
					z = num * z2;
					return new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					};
				}
				num = GetRotation(characterRotateClip.Direction, characterRotateClip.DirectionPos, lastPosition, characterRotateClip.BuiledData);
			}
			x2 = global::UnityEngine.Vector3.up.x;
			y2 = global::UnityEngine.Vector3.up.y;
			z2 = global::UnityEngine.Vector3.up.z;
			x = num * x2;
			y = num * y2;
			z = num * z2;
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public static float GetRotation(string direction, global::UnityEngine.Vector3 directionPos, global::UnityEngine.Vector3 position, global::Sekai.VirtualLive.VirtualLivePerformerBundleBuildData builedData)
		{
			float x;
			float y;
			float z;
			float x2;
			float y2;
			float z2;
			float z3;
			float y3;
			float x3;
			if (string.IsNullOrEmpty(direction))
			{
				x = global::UnityEngine.Vector3.forward.x;
				y = global::UnityEngine.Vector3.forward.y;
				z = global::UnityEngine.Vector3.forward.z;
				z2 = global::UnityEngine.Vector3.up.z;
				x2 = global::UnityEngine.Vector3.up.x;
				y2 = global::UnityEngine.Vector3.up.y;
				float num = directionPos.x - position.x;
				float num2 = 0f - position.y;
				z3 = directionPos.z - position.z;
				y3 = num2;
				x3 = num;
				return global::UnityEngine.Vector3.SignedAngle(new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				}, new global::UnityEngine.Vector3
				{
					x = x3,
					y = y3,
					z = z3
				}, new global::UnityEngine.Vector3
				{
					x = x2,
					y = y2,
					z = z2
				});
			}
			if (direction == "Front")
			{
				return -180f;
			}
			if (direction == "Back")
			{
				return 0f;
			}
			global::UnityEngine.Vector3 position2 = builedData.GetPosition(direction);
			x = global::UnityEngine.Vector3.forward.x;
			y = global::UnityEngine.Vector3.forward.y;
			z = global::UnityEngine.Vector3.forward.z;
			x2 = global::UnityEngine.Vector3.up.x;
			y2 = global::UnityEngine.Vector3.up.y;
			z2 = global::UnityEngine.Vector3.up.z;
			float num3 = position2.x - position.x;
			float num4 = position2.y - position.y;
			z3 = position2.z - position.z;
			y3 = num4;
			x3 = num3;
			return global::UnityEngine.Vector3.SignedAngle(new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			}, new global::UnityEngine.Vector3
			{
				x = x3,
				y = y3,
				z = z3
			}, new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			});
		}

		public static (string, string) GetLastMotion(int characterId, double time, global::UnityEngine.Timeline.TimelineAsset timeline)
		{
			global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack characterTrack = GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack>(characterId, timeline);
			string item;
			string item2;
			(string, string) tuple;
			if (!(characterTrack != null))
			{
				item = "";
				item2 = "";
			}
			else
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>.Enumerator enumerator = characterTrack.GetClips().ToList().GetEnumerator();
				global::Sekai.MCTimeline.CharacterSpawnClip characterSpawnClip = null;
				try
				{
					while (enumerator.MoveNext())
					{
						global::UnityEngine.Timeline.TimelineClip current = enumerator.Current;
						if (current.end <= time)
						{
							UnityEngine.Object asset = current.asset;
							characterSpawnClip = ((asset is null || !(asset is global::Sekai.MCTimeline.CharacterSpawnClip)) ? null : (asset as global::Sekai.MCTimeline.CharacterSpawnClip));
						}
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				if (!(characterSpawnClip != null))
				{
					item2 = "";
					item = "";
					tuple = default;
					return (item, item2);
				}
				item = characterSpawnClip.MotionKey;
				item2 = characterSpawnClip.FacialKey;
			}
			global::Sekai.MCTimeline.MCTimelineCharacterMoveTrack characterTrack2 = GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterMoveTrack>(characterId, timeline);
			double num;
			global::System.Collections.Generic.List<global::Sekai.MCTimeline.MCTimelineCharacterMotionTrack>.Enumerator enumerator3;
			if (!(characterTrack2 != null))
			{
				num = 0.0;
			}
			else
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>.Enumerator enumerator2 = characterTrack2.GetClips().ToList().GetEnumerator();
				global::Sekai.MCTimeline.CharacterMoveClip characterMoveClip = null;
				num = 0.0;
				try
				{
					while (enumerator2.MoveNext())
					{
						global::UnityEngine.Timeline.TimelineClip current2 = enumerator2.Current;
						if (current2.end <= time)
						{
							UnityEngine.Object asset2 = current2.asset;
							characterMoveClip = ((asset2 is null || !(asset2 is global::Sekai.MCTimeline.CharacterMoveClip)) ? null : (asset2 as global::Sekai.MCTimeline.CharacterMoveClip));
							num = current2.end;
						}
					}
				}
				finally
				{
					enumerator2.Dispose();
				}
				if (!(characterMoveClip != null))
				{
					enumerator3 = GetCharacterTracks<global::Sekai.MCTimeline.MCTimelineCharacterMotionTrack>(characterId, timeline).GetEnumerator();
					goto IL_03de;
				}
				item = characterMoveClip.MotionKey;
			}
			enumerator3 = GetCharacterTracks<global::Sekai.MCTimeline.MCTimelineCharacterMotionTrack>(characterId, timeline).GetEnumerator();
			IL_03de:
			try
			{
				while (enumerator3.MoveNext())
				{
					global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>.Enumerator enumerator4 = enumerator3.Current.GetClips().ToList().GetEnumerator();
					global::Sekai.MCTimeline.CharacterMotionClip characterMotionClip = null;
					try
					{
						while (enumerator4.MoveNext())
						{
							global::UnityEngine.Timeline.TimelineClip current3 = enumerator4.Current;
							if (current3.end <= time && current3.end > num)
							{
								UnityEngine.Object asset3 = current3.asset;
								characterMotionClip = ((asset3 is null || !(asset3 is global::Sekai.MCTimeline.CharacterMotionClip)) ? null : (asset3 as global::Sekai.MCTimeline.CharacterMotionClip));
								num = current3.end;
							}
						}
					}
					finally
					{
						enumerator4.Dispose();
					}
					if (characterMotionClip != null)
					{
						if (characterMotionClip.MotionKey != "")
						{
							item = characterMotionClip.MotionKey;
						}
						if (characterMotionClip.FacialKey != "")
						{
							item2 = characterMotionClip.FacialKey;
						}
					}
				}
			}
			finally
			{
				enumerator3.Dispose();
			}
			tuple = default;
			return (item, item2);
		}

		public static global::UnityEngine.Timeline.TimelineClip GetPenlightColorSetting(global::UnityEngine.Timeline.TimelineAsset timeline, double time)
		{
			using global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TrackAsset> enumerator = (from t in timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelinePenlightColorTrack)
				select t).GetEnumerator();
			global::UnityEngine.Timeline.TimelineClip timelineClip = null;
			timelineClip = null;
			while (enumerator.MoveNext())
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>.Enumerator enumerator2 = (enumerator.Current as global::Sekai.MCTimeline.MCTimelinePenlightColorTrack).GetClips().ToList().GetEnumerator();
				global::System.Exception ex2;
				while (true)
				{
					double end;
					try
					{
						if (enumerator2.MoveNext())
						{
							end = enumerator2.Current.end;
							goto IL_0162;
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						break;
					}
					ex2 = null;
					break;
					IL_0162:
					if (end <= time)
					{
						if (timelineClip == null)
						{
							timelineClip = enumerator2.Current;
						}
						else if (timelineClip.start < enumerator2.Current.start)
						{
							timelineClip = enumerator2.Current;
						}
					}
				}
				enumerator2.Dispose();
				if (ex2 == null)
				{
					continue;
				}
				throw ex2;
			}
			return timelineClip;
		}

		public static void SetLightSetting(global::UnityEngine.Timeline.TimelineAsset timeline, IStageManager stageManager, double time, global::System.Collections.Generic.Dictionary<int, global::Sekai.Core.VirtualLive.PerformerModel> performerModels)
		{
			foreach (global::UnityEngine.Timeline.TrackAsset item in from t in timeline.GetOutputTracks()
				where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineLightTrack)
				select t)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>.Enumerator enumerator2 = (item as global::Sekai.MCTimeline.MCTimelineLightTrack).GetClips().ToList().GetEnumerator();
				global::Sekai.MCTimeline.LightClip lightClip = null;
				global::Sekai.MCTimeline.LightClip lightClip2 = null;
				try
				{
					while (enumerator2.MoveNext())
					{
						global::UnityEngine.Timeline.TimelineClip current = enumerator2.Current;
						if (current.end <= time)
						{
							UnityEngine.Object asset = current.asset;
							if (!(asset is global::Sekai.MCTimeline.LightClip))
							{
								throw new global::System.NullReferenceException();
							}
							global::Sekai.MCTimeline.LightClip lightClip3 = asset as global::Sekai.MCTimeline.LightClip;
							switch (lightClip3.SelectedTargetType)
							{
							case global::Sekai.MCTimeline.LightClip.TargetType.Character:
								lightClip = lightClip3;
								break;
							case global::Sekai.MCTimeline.LightClip.TargetType.Stage:
								lightClip2 = lightClip3;
								break;
							}
						}
					}
				}
				finally
				{
					enumerator2.Dispose();
				}
				if (lightClip != null)
				{
					int formationId = performerModels[lightClip.CharacterId].Character.formationId;
					stageManager.UpdateCharacterAmbientLight(intensity: lightClip.Intensity, color: new global::UnityEngine.Color
					{
						r = 0.5f,
						g = 0.5f,
						b = 0.5f,
						a = 1f
					}, characterIndex: formationId, duration: 0f);
					stageManager.UpdateCharacterRimLight(new global::UnityEngine.Color
					{
						r = 0.5f,
						g = 0.5f,
						b = 0.5f,
						a = 1f
					}, formationId, 0f);
				}
				if (lightClip2 != null)
				{
					stageManager.UpdateStageAmbientLight(intensity: lightClip2.Intensity, color: new global::UnityEngine.Color
					{
						r = 0.5f,
						g = 0.5f,
						b = 0.5f,
						a = 1f
					}, duration: 0f);
				}
				foreach (global::UnityEngine.Timeline.TrackAsset item2 in from t in timeline.GetOutputTracks()
					where t.GetType() == typeof(global::Sekai.MCTimeline.MCTimelineGlobalSpotLightTrack)
					select t)
				{
					global::System.Collections.Generic.List<global::UnityEngine.Timeline.TimelineClip>.Enumerator enumerator4 = (item2 as global::Sekai.MCTimeline.MCTimelineGlobalSpotLightTrack).GetClips().ToList().GetEnumerator();
					global::Sekai.MCTimeline.GlobalSpotLightClip globalSpotLightClip = null;
					try
					{
						while (enumerator4.MoveNext())
						{
							global::UnityEngine.Timeline.TimelineClip current2 = enumerator4.Current;
							if (current2.end <= time)
							{
								UnityEngine.Object asset2 = current2.asset;
								globalSpotLightClip = ((asset2 is null || !(asset2 is global::Sekai.MCTimeline.GlobalSpotLightClip)) ? null : (asset2 as global::Sekai.MCTimeline.GlobalSpotLightClip));
							}
						}
					}
					finally
					{
						enumerator4.Dispose();
					}
					if (globalSpotLightClip != null)
					{
						stageManager.UpdateGlobalSpotLight(stageManager.GlobalSpotLight.OuterColor, globalSpotLightClip.CenterPosition, globalSpotLightClip.FadeStartRadius, globalSpotLightClip.FadeEndRadius);
					}
				}
			}
		}

		public static bool IsSpawnedCharacter(int characterId, global::UnityEngine.Timeline.TimelineAsset timeline, double time)
		{
			global::Sekai.MCTimeline.MCTimelineCharacterUnSpawnTrack characterTrack = GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterUnSpawnTrack>(characterId, timeline);
			if (characterTrack != null)
			{
				foreach (global::UnityEngine.Timeline.TimelineClip item in characterTrack.GetClips().ToList())
				{
					if (!(item.end <= time))
					{
						continue;
					}
					return false;
				}
			}
			global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack characterTrack2 = GetCharacterTrack<global::Sekai.MCTimeline.MCTimelineCharacterSpawnTrack>(characterId, timeline);
			if (characterTrack2 != null)
			{
				foreach (global::UnityEngine.Timeline.TimelineClip item2 in characterTrack2.GetClips().ToList())
				{
					if (item2.end <= time)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		public static void KeepLockOnCharacter(LockOnModule lockOnModule, global::Sekai.Core.CharacterModel character)
		{
			if (lockOnModule != null)
			{
				bool flag = lockOnModule.CheckAndSwapTargetIfSameCharacter(new LockOnModule.TargetDescription
				{
					characterModel = character
				});
			}
		}
	}
}
