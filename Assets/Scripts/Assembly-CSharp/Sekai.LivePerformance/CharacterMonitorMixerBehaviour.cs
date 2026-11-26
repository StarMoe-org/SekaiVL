using System;
using System.Collections.Generic;
using CP;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class CharacterMonitorMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private CharacterMonitorTrack _characterMonitorTrack;

		private CharacterMonitorCamera _characterMonitorCamera;

		public global::UnityEngine.Timeline.TimelineClip[] Clips { get; set; }

		public global::UnityEngine.Playables.PlayableDirector Director { get; set; }

		public void Setup(CharacterMonitorTrack characterMonitorTrack, CharacterMonitorCamera characterMotionCamera)
		{
			_characterMonitorTrack = characterMonitorTrack;
			_characterMonitorCamera = characterMotionCamera;
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			int inputCount = playable.GetInputCount();
			if (playerData == null || inputCount < 1)
			{
				return;
			}
			double time = Director.time;
			global::System.Collections.Generic.List<int> currentClipIndexes = global::Sekai.Timeline.Common.PlayableUtil.GetCurrentClipIndexes(Clips, time);
			if (currentClipIndexes != null)
			{
				int count = currentClipIndexes.Count;
				if (count != 0)
				{
					_characterMonitorCamera.IsDisableDelayedFollow = CheckDisableDelayedFollow(currentClipIndexes);
					_characterMonitorCamera.IsHeadTracking = CheckHeadTracking(currentClipIndexes);
					global::UnityEngine.Timeline.TimelineClip timelineClip = Clips[currentClipIndexes[0]];
					int characterId;
					int[] monitorVisible;
					float meshIntensity;
					float followSpeedZ3;
					float cameraDelayLimitDistanceFar3;
					float cameraDelayLimitDistanceNear3;
					float cameraDelayFar3;
					float cameraDelayNear3;
					float followBufferFar3;
					float followBufferNear3;
					float shakeFrequency3;
					float shakeAmount3;
					float followSpeedY3;
					float followSpeedX3;
					float fov3;
					float maxSpeed3;
					float z5;
					float y5;
					float x5;
					float z6;
					float y6;
					float x6;
					if (count > 1)
					{
						global::UnityEngine.Timeline.TimelineClip timelineClip2 = Clips[currentClipIndexes[1]];
						UnityEngine.Object asset = timelineClip.asset;
						CharacterMonitorClip characterMonitorClip = ((asset is null) ? null : (asset as CharacterMonitorClip));
						UnityEngine.Object asset2 = timelineClip2.asset;
						CharacterMonitorClip characterMonitorClip2 = ((asset2 is null) ? null : (asset2 as CharacterMonitorClip));
						double start = timelineClip2.start;
						if (characterMonitorClip == null || characterMonitorClip2 == null)
						{
							return;
						}
						double end = timelineClip.end;
						CharacterMonitorClip.CameraParamData cameraData = characterMonitorClip.CameraData;
						CharacterMonitorClip.CameraParamData cameraData2 = characterMonitorClip2.CameraData;
						double start2 = timelineClip2.start;
						float x = cameraData.cameraOffset.x;
						float x2 = cameraData2.cameraOffset.x;
						float y = cameraData2.cameraOffset.y;
						float z = cameraData.cameraOffset.z;
						float z2 = cameraData2.cameraOffset.z;
						float x3 = cameraData.targetOffset.x;
						float y2 = cameraData.targetOffset.y;
						float x4 = cameraData2.targetOffset.x;
						float y3 = cameraData2.targetOffset.y;
						float z3 = cameraData.targetOffset.z;
						float fov = cameraData.fov;
						float z4 = cameraData2.targetOffset.z;
						float fov2 = cameraData2.fov;
						float followSpeedX = cameraData.followSpeedX;
						float followSpeedY = cameraData.followSpeedY;
						float followSpeedX2 = cameraData2.followSpeedX;
						float followSpeedY2 = cameraData2.followSpeedY;
						float followSpeedZ = cameraData.followSpeedZ;
						float followSpeedZ2 = cameraData2.followSpeedZ;
						float shakeAmount = cameraData.shakeAmount;
						float shakeFrequency = cameraData.shakeFrequency;
						float followBufferNear = cameraData.followBufferNear;
						float followBufferFar = cameraData.followBufferFar;
						float shakeAmount2 = cameraData2.shakeAmount;
						float shakeFrequency2 = cameraData2.shakeFrequency;
						float followBufferNear2 = cameraData2.followBufferNear;
						float followBufferFar2 = cameraData2.followBufferFar;
						float cameraDelayNear = cameraData.cameraDelayNear;
						float cameraDelayFar = cameraData.cameraDelayFar;
						float cameraDelayLimitDistanceNear = cameraData.cameraDelayLimitDistanceNear;
						float cameraDelayLimitDistanceFar = cameraData.cameraDelayLimitDistanceFar;
						float cameraDelayNear2 = cameraData2.cameraDelayNear;
						float cameraDelayFar2 = cameraData2.cameraDelayFar;
						float cameraDelayLimitDistanceNear2 = cameraData2.cameraDelayLimitDistanceNear;
						float cameraDelayLimitDistanceFar2 = cameraData2.cameraDelayLimitDistanceFar;
						float maxSpeed = cameraData.maxSpeed;
						float maxSpeed2 = cameraData2.maxSpeed;
						float intensity = characterMonitorClip.Intensity;
						float intensity2 = characterMonitorClip2.Intensity;
						float y4 = cameraData.cameraOffset.y;
						characterId = characterMonitorClip.CharacterId;
						monitorVisible = characterMonitorClip.MonitorVisible;
						float num = x2 - x;
						float num7;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num2 = (float)((double)(float)(time - start) / (end - start2));
							float num3 = 1f;
							float num4 = num2;
							uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
							uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
							num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
						}
						else
						{
							num7 = 0f;
						}
						float num8 = x + num * num7;
						float num9 = y - y4;
						float num15;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num10 = (float)((double)(float)(time - start) / (end - start2));
							float num11 = 1f;
							float num12 = num10;
							uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
							uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
							num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
						}
						else
						{
							num15 = 0f;
						}
						float num16 = y4 + num9 * num15;
						float num22;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num17 = (float)((double)(float)(time - start) / (end - start2));
							float num18 = 1f;
							float num19 = num17;
							uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
							uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
							num22 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 < num18)) ? num18 : num19))))));
						}
						else
						{
							num22 = 0f;
						}
						float num23 = z + num22 * (z2 - z);
						float num24 = x4 - x3;
						float num30;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num25 = (float)((double)(float)(time - start) / (end - start2));
							float num26 = 1f;
							float num27 = num25;
							uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
							uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
							num30 = ((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(num27 < num26)) ? num26 : num27))))));
						}
						else
						{
							num30 = 0f;
						}
						float num31 = x3 + num24 * num30;
						float num32 = y3 - y2;
						float num38;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num33 = (float)((double)(float)(time - start) / (end - start2));
							float num34 = 1f;
							float num35 = num33;
							uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
							uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
							num38 = ((num35 == num34) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | num37)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : ((!(num35 < num34)) ? num34 : num35))))));
						}
						else
						{
							num38 = 0f;
						}
						float num39 = y2 + num32 * num38;
						float num45;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num40 = (float)((double)(float)(time - start) / (end - start2));
							float num41 = 1f;
							float num42 = num40;
							uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
							uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
							num45 = ((num42 == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : ((!(num42 < num41)) ? num41 : num42))))));
						}
						else
						{
							num45 = 0f;
						}
						float num46 = z3 + num45 * (z4 - z3);
						float num52;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num47 = (float)((double)(float)(time - start) / (end - start2));
							float num48 = 1f;
							float num49 = num47;
							uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
							uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
							num52 = ((num49 == num48) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | num51)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : ((!(num49 < num48)) ? num48 : num49))))));
						}
						else
						{
							num52 = 0f;
						}
						float num53 = maxSpeed + num52 * (maxSpeed2 - maxSpeed);
						float num59;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num54 = (float)((double)(float)(time - start) / (end - start2));
							float num55 = 1f;
							float num56 = num54;
							uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
							uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
							num59 = ((num56 == num55) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | num58)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : ((!(num56 < num55)) ? num55 : num56))))));
						}
						else
						{
							num59 = 0f;
						}
						float num60 = fov + num59 * (fov2 - fov);
						float num61 = followSpeedX2 - followSpeedX;
						float num67;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num62 = (float)((double)(float)(time - start) / (end - start2));
							float num63 = 1f;
							float num64 = num62;
							uint num65 = (uint)global::System.BitConverter.SingleToInt32Bits(num64);
							uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(num63);
							num67 = ((num64 == num63) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | num66)) : (((num65 & 0x7FFFFFFF) > 2139095040 && (num65 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : ((!(num64 < num63)) ? num63 : num64))))));
						}
						else
						{
							num67 = 0f;
						}
						float num68 = followSpeedX + num61 * num67;
						float num69 = followSpeedY2 - followSpeedY;
						float num75;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num70 = (float)((double)(float)(time - start) / (end - start2));
							float num71 = 1f;
							float num72 = num70;
							uint num73 = (uint)global::System.BitConverter.SingleToInt32Bits(num72);
							uint num74 = (uint)global::System.BitConverter.SingleToInt32Bits(num71);
							num75 = ((num72 == num71) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | num74)) : (((num73 & 0x7FFFFFFF) > 2139095040 && (num73 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040 && (num74 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : (((num73 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num73 | 0x400000)) : (((num74 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num74 | 0x400000)) : ((!(num72 < num71)) ? num71 : num72))))));
						}
						else
						{
							num75 = 0f;
						}
						float num76 = followSpeedY + num69 * num75;
						float num77 = shakeAmount2 - shakeAmount;
						float num83;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num78 = (float)((double)(float)(time - start) / (end - start2));
							float num79 = 1f;
							float num80 = num78;
							uint num81 = (uint)global::System.BitConverter.SingleToInt32Bits(num80);
							uint num82 = (uint)global::System.BitConverter.SingleToInt32Bits(num79);
							num83 = ((num80 == num79) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | num82)) : (((num81 & 0x7FFFFFFF) > 2139095040 && (num81 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040 && (num82 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : ((!(num80 < num79)) ? num79 : num80))))));
						}
						else
						{
							num83 = 0f;
						}
						float num84 = shakeAmount + num77 * num83;
						float num85 = shakeFrequency2 - shakeFrequency;
						float num91;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num86 = (float)((double)(float)(time - start) / (end - start2));
							float num87 = 1f;
							float num88 = num86;
							uint num89 = (uint)global::System.BitConverter.SingleToInt32Bits(num88);
							uint num90 = (uint)global::System.BitConverter.SingleToInt32Bits(num87);
							num91 = ((num88 == num87) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | num90)) : (((num89 & 0x7FFFFFFF) > 2139095040 && (num89 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num90 & 0x7FFFFFFF) > 2139095040 && (num90 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num90 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num90 | 0x400000)) : ((!(num88 < num87)) ? num87 : num88))))));
						}
						else
						{
							num91 = 0f;
						}
						float num92 = shakeFrequency + num85 * num91;
						float num93 = followBufferNear2 - followBufferNear;
						float num99;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num94 = (float)((double)(float)(time - start) / (end - start2));
							float num95 = 1f;
							float num96 = num94;
							uint num97 = (uint)global::System.BitConverter.SingleToInt32Bits(num96);
							uint num98 = (uint)global::System.BitConverter.SingleToInt32Bits(num95);
							num99 = ((num96 == num95) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | num98)) : (((num97 & 0x7FFFFFFF) > 2139095040 && (num97 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040 && (num98 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : ((!(num96 < num95)) ? num95 : num96))))));
						}
						else
						{
							num99 = 0f;
						}
						float num100 = followBufferNear + num93 * num99;
						float num101 = followBufferFar2 - followBufferFar;
						float num107;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num102 = (float)((double)(float)(time - start) / (end - start2));
							float num103 = 1f;
							float num104 = num102;
							uint num105 = (uint)global::System.BitConverter.SingleToInt32Bits(num104);
							uint num106 = (uint)global::System.BitConverter.SingleToInt32Bits(num103);
							num107 = ((num104 == num103) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | num106)) : (((num105 & 0x7FFFFFFF) > 2139095040 && (num105 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040 && (num106 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num105 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : ((!(num104 < num103)) ? num103 : num104))))));
						}
						else
						{
							num107 = 0f;
						}
						float num108 = followBufferFar + num101 * num107;
						float num109 = cameraDelayNear2 - cameraDelayNear;
						float num115;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num110 = (float)((double)(float)(time - start) / (end - start2));
							float num111 = 1f;
							float num112 = num110;
							uint num113 = (uint)global::System.BitConverter.SingleToInt32Bits(num112);
							uint num114 = (uint)global::System.BitConverter.SingleToInt32Bits(num111);
							num115 = ((num112 == num111) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | num114)) : (((num113 & 0x7FFFFFFF) > 2139095040 && (num113 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040 && (num114 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : ((!(num112 < num111)) ? num111 : num112))))));
						}
						else
						{
							num115 = 0f;
						}
						float num116 = cameraDelayNear + num109 * num115;
						float num117 = cameraDelayFar2 - cameraDelayFar;
						float num123;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num118 = (float)((double)(float)(time - start) / (end - start2));
							float num119 = 1f;
							float num120 = num118;
							uint num121 = (uint)global::System.BitConverter.SingleToInt32Bits(num120);
							uint num122 = (uint)global::System.BitConverter.SingleToInt32Bits(num119);
							num123 = ((num120 == num119) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 | num122)) : (((num121 & 0x7FFFFFFF) > 2139095040 && (num121 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 | 0x400000)) : (((num122 & 0x7FFFFFFF) > 2139095040 && (num122 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : (((num121 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 | 0x400000)) : (((num122 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : ((!(num120 < num119)) ? num119 : num120))))));
						}
						else
						{
							num123 = 0f;
						}
						float num124 = cameraDelayFar + num117 * num123;
						float num125 = cameraDelayLimitDistanceNear2 - cameraDelayLimitDistanceNear;
						float num131;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num126 = (float)((double)(float)(time - start) / (end - start2));
							float num127 = 1f;
							float num128 = num126;
							uint num129 = (uint)global::System.BitConverter.SingleToInt32Bits(num128);
							uint num130 = (uint)global::System.BitConverter.SingleToInt32Bits(num127);
							num131 = ((num128 == num127) ? global::System.BitConverter.Int32BitsToSingle((int)(num129 | num130)) : (((num129 & 0x7FFFFFFF) > 2139095040 && (num129 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num129 | 0x400000)) : (((num130 & 0x7FFFFFFF) > 2139095040 && (num130 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num129 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num129 | 0x400000)) : (((num130 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : ((!(num128 < num127)) ? num127 : num128))))));
						}
						else
						{
							num131 = 0f;
						}
						float num132 = cameraDelayLimitDistanceNear + num125 * num131;
						float num133 = cameraDelayLimitDistanceFar2 - cameraDelayLimitDistanceFar;
						float num139;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num134 = (float)((double)(float)(time - start) / (end - start2));
							float num135 = 1f;
							float num136 = num134;
							uint num137 = (uint)global::System.BitConverter.SingleToInt32Bits(num136);
							uint num138 = (uint)global::System.BitConverter.SingleToInt32Bits(num135);
							num139 = ((num136 == num135) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | num138)) : (((num137 & 0x7FFFFFFF) > 2139095040 && (num137 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : (((num138 & 0x7FFFFFFF) > 2139095040 && (num138 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : (((num137 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : (((num138 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : ((!(num136 < num135)) ? num135 : num136))))));
						}
						else
						{
							num139 = 0f;
						}
						float num140 = cameraDelayLimitDistanceFar + num133 * num139;
						float num146;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num141 = (float)((double)(float)(time - start) / (end - start2));
							float num142 = 1f;
							float num143 = num141;
							uint num144 = (uint)global::System.BitConverter.SingleToInt32Bits(num143);
							uint num145 = (uint)global::System.BitConverter.SingleToInt32Bits(num142);
							num146 = ((num143 == num142) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | num145)) : (((num144 & 0x7FFFFFFF) > 2139095040 && (num144 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : (((num145 & 0x7FFFFFFF) > 2139095040 && (num145 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num145 | 0x400000)) : (((num144 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : (((num145 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num145 | 0x400000)) : ((!(num143 < num142)) ? num142 : num143))))));
						}
						else
						{
							num146 = 0f;
						}
						float num147 = followSpeedZ + num146 * (followSpeedZ2 - followSpeedZ);
						float num153;
						if (!((float)((double)(float)(time - start) / (end - start2)) < 0f))
						{
							float num148 = (float)((double)(float)(time - start) / (end - start2));
							float num149 = 1f;
							float num150 = num148;
							uint num151 = (uint)global::System.BitConverter.SingleToInt32Bits(num150);
							uint num152 = (uint)global::System.BitConverter.SingleToInt32Bits(num149);
							num153 = ((num150 == num149) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | num152)) : (((num151 & 0x7FFFFFFF) > 2139095040 && (num151 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040 && (num152 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : (((num151 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : ((!(num150 < num149)) ? num149 : num150))))));
						}
						else
						{
							num153 = 0f;
						}
						meshIntensity = intensity + num153 * (intensity2 - intensity);
						followSpeedZ3 = num147;
						cameraDelayLimitDistanceFar3 = num140;
						cameraDelayLimitDistanceNear3 = num132;
						cameraDelayFar3 = num124;
						cameraDelayNear3 = num116;
						followBufferFar3 = num108;
						followBufferNear3 = num100;
						shakeFrequency3 = num92;
						shakeAmount3 = num84;
						followSpeedY3 = num76;
						followSpeedX3 = num68;
						fov3 = num60;
						maxSpeed3 = num53;
						z5 = num46;
						y5 = num39;
						x5 = num31;
						z6 = num23;
						y6 = num16;
						x6 = num8;
					}
					else
					{
						CharacterMonitorClip characterMonitorClip3 = timelineClip.asset as CharacterMonitorClip;
						CharacterMonitorClip.CameraParamData cameraData3 = characterMonitorClip3.CameraData;
						shakeAmount3 = cameraData3.shakeAmount;
						shakeFrequency3 = cameraData3.shakeFrequency;
						followBufferNear3 = cameraData3.followBufferNear;
						followBufferFar3 = cameraData3.followBufferFar;
						cameraDelayNear3 = cameraData3.cameraDelayNear;
						cameraDelayFar3 = cameraData3.cameraDelayFar;
						cameraDelayLimitDistanceNear3 = cameraData3.cameraDelayLimitDistanceNear;
						cameraDelayLimitDistanceFar3 = cameraData3.cameraDelayLimitDistanceFar;
						characterId = characterMonitorClip3.CharacterId;
						x6 = cameraData3.cameraOffset.x;
						y6 = cameraData3.cameraOffset.y;
						z6 = cameraData3.cameraOffset.z;
						x5 = cameraData3.targetOffset.x;
						y5 = cameraData3.targetOffset.y;
						z5 = cameraData3.targetOffset.z;
						fov3 = cameraData3.fov;
						followSpeedX3 = cameraData3.followSpeedX;
						followSpeedY3 = cameraData3.followSpeedY;
						followSpeedZ3 = cameraData3.followSpeedZ;
						maxSpeed3 = cameraData3.maxSpeed;
						monitorVisible = characterMonitorClip3.MonitorVisible;
						meshIntensity = characterMonitorClip3.Intensity;
					}
					bool flag;
					sbyte b2;
					if (monitorVisible != null)
					{
						int num154 = monitorVisible.Length;
						byte b = (byte)(((num154 == 0) ? 1u : 0u) & 1u);
						flag = num154 == 0;
						b2 = (sbyte)b;
					}
					else
					{
						b2 = 1;
						flag = true;
					}
					_characterMonitorCamera.gameObject.SetActive((byte)(sbyte)((byte)b2 ^ (byte)1) != 0);
					if (flag)
					{
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "CharacterMonitorClip.MonitorVisible is null or empty.");
						_characterMonitorTrack.SetActiveTargetMesh(active: false);
					}
					else
					{
						_characterMonitorTrack.SetActiveTargetMesh(monitorVisible);
					}
					CharacterMonitorCamera characterMonitorCamera = _characterMonitorCamera;
					characterMonitorCamera.CharacterId = characterId;
					characterMonitorCamera.CameraOffset = new global::UnityEngine.Vector3
					{
						x = x6,
						y = y6,
						z = z6
					};
					_characterMonitorCamera.TargetOffset = new global::UnityEngine.Vector3
					{
						x = x5,
						y = y5,
						z = z5
					};
					CharacterMonitorCamera characterMonitorCamera2 = _characterMonitorCamera;
					characterMonitorCamera2.MaxSpeed = maxSpeed3;
					characterMonitorCamera2.Fov = fov3;
					characterMonitorCamera2.FollowSpeedX = followSpeedX3;
					characterMonitorCamera2.FollowSpeedY = followSpeedY3;
					characterMonitorCamera2.ShakeAmount = shakeAmount3;
					characterMonitorCamera2.ShakeFrequency = shakeFrequency3;
					characterMonitorCamera2.FollowBufferNear = followBufferNear3;
					characterMonitorCamera2.FollowBufferFar = followBufferFar3;
					characterMonitorCamera2.CameraDelayNear = cameraDelayNear3;
					characterMonitorCamera2.CameraDelayFar = cameraDelayFar3;
					characterMonitorCamera2.CameraDelayLimitDistanceNear = cameraDelayLimitDistanceNear3;
					characterMonitorCamera2.CameraDelayLimitDistanceFar = cameraDelayLimitDistanceFar3;
					characterMonitorCamera2.FollowSpeedZ = followSpeedZ3;
					characterMonitorCamera2.UpdateCamera();
					_characterMonitorTrack.SetMeshIntensity(meshIntensity);
					return;
				}
			}
			_characterMonitorCamera.gameObject.SetActive(value: false);
			_characterMonitorTrack.SetActiveTargetMesh(active: false);
		}

		private bool CheckDisableDelayedFollow(global::System.Collections.Generic.List<int> clipIndexes)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<int>.Enumerator enumerator = clipIndexes.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						flag = false;
						num = 5;
						break;
					}
					int current = enumerator.Current;
					if ((uint)current >> 31 << 31 != 0)
					{
						continue;
					}
					global::UnityEngine.Timeline.TimelineClip[] array = Clips;
					if (current >= array.Length)
					{
						continue;
					}
					global::UnityEngine.Timeline.TimelineClip timelineClip = array[current];
					if (timelineClip != null)
					{
						UnityEngine.Object asset = timelineClip.asset;
						if (asset is not null && asset is CharacterMonitorClip)
						{
							bool flag2 = (asset as CharacterMonitorClip).IsDisableDelayedFollow;
							num = 4;
							flag = flag2;
							break;
						}
					}
				}
			}
			return flag && num == 4;
		}

		private bool CheckHeadTracking(global::System.Collections.Generic.List<int> clipIndexes)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<int>.Enumerator enumerator = clipIndexes.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						flag = false;
						num = 5;
						break;
					}
					int current = enumerator.Current;
					if ((uint)current >> 31 << 31 != 0)
					{
						continue;
					}
					global::UnityEngine.Timeline.TimelineClip[] array = Clips;
					if (current >= array.Length)
					{
						continue;
					}
					global::UnityEngine.Timeline.TimelineClip timelineClip = array[current];
					if (timelineClip != null)
					{
						UnityEngine.Object asset = timelineClip.asset;
						if (asset is not null && asset is CharacterMonitorClip)
						{
							bool flag2 = (asset as CharacterMonitorClip).IsHeadTracking;
							num = 4;
							flag = flag2;
							break;
						}
					}
				}
			}
			return flag && num == 4;
		}
	}
}
