using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;
using CamKey = ReSekai.ReSekaiReplayTimeline.CameraKeyframe;
using KeyEase = ReSekai.ReSekaiReplayTimeline.KeyEase;
using ApiException = ReSekai.ReSekaiRemote.ReSekaiApiException;

namespace ReSekai
{
	/// <summary>
	/// Stateless Camera API v1 lossless keyframe reader, shared pose/keyframe parser, and atomic range patcher.
	/// </summary>
	public static class ReSekaiCameraPatch
	{
		public static readonly string[] EaseNames = { "smooth", "linear", "ease", "cut" };
		private static readonly string[] ReadOnlyForbidden =
			{ "use_keyframes", "keyframes", "time", "position", "look_at", "forward", "index", "name", "backup_name", "dry_run" };

		private const float OutsidePosEps = 1e-4f;
		private const float OutsideRotDegEps = 1e-3f;
		private const float OutsideFovEps = 1e-3f;
		private const float OutsideRollEps = 1e-3f;
		private const float OutsideBlurEps = 1e-4f;

		public static bool IsExtendedListRequest(JObject args) =>
			args != null && (args["range_ms"] != null || args["format"] != null || args["neighbors"] != null);

		// ------------------------------------------------------------------ lossless list (read-only)

		public static JObject BuildExtendedList(ReSekaiReplayTimeline timeline, long clockStartMs, string sourceId, JObject args)
		{
			foreach (string k in ReadOnlyForbidden)
			{
				if (HasValue(args[k]))
				{
					throw new ApiException(400, "READ_ONLY_VIOLATION",
						$"keyframes.list 是严格只读查询，不允许携带修改参数 '{k}'", new JObject { ["field"] = k });
				}
			}

			string format = OptStr(args, "format") ?? "legacy";
			if (format != "legacy" && format != "lossless")
			{
				throw new ApiException(400, "INVALID_ARGUMENT", "format 只能是 legacy 或 lossless", new JObject { ["field"] = "format" });
			}
			int neighbors = OptInt(args, "neighbors", 0, 0, 8);
			bool hasRange = HasValue(args["range_ms"]);
			long rangeStartRel = 0L, rangeEndRel = 0L;
			if (hasRange) ParseRangeMs(args["range_ms"], out rangeStartRel, out rangeEndRel);
			long rangeStartAbs = clockStartMs + rangeStartRel;
			long rangeEndAbs = clockStartMs + rangeEndRel;

			IReadOnlyList<CamKey> sourceKeys = timeline.Keyframes;
			var inRange = new List<int>();
			int firstAfterIdx = sourceKeys.Count;
			for (int i = 0; i < sourceKeys.Count; i++)
			{
				long t = sourceKeys[i].timeMs;
				if (!hasRange || (t >= rangeStartAbs && t < rangeEndAbs)) inRange.Add(i);
				if (hasRange && t >= rangeEndAbs && firstAfterIdx == sourceKeys.Count) firstAfterIdx = i;
			}

			JObject FormatKey(int i) => format == "lossless"
				? SerializeLosslessKey(sourceKeys[i], i + 1, clockStartMs)
				: SerializeLegacyKey(sourceKeys[i], i + 1, clockStartMs);

			var keysArr = new JArray();
			for (int i = 0; i < inRange.Count; i++) keysArr.Add(FormatKey(inRange[i]));

			var beforeNeighbors = new JArray();
			var afterNeighbors = new JArray();
			var neighborMs = new JArray();
			if (hasRange && neighbors > 0)
			{
				int beforeEnd = inRange.Count > 0 ? inRange[0] - 1 : firstAfterIdx - 1;
				for (int i = Math.Max(0, beforeEnd - neighbors + 1); i <= beforeEnd; i++)
				{
					beforeNeighbors.Add(FormatKey(i));
					neighborMs.Add(sourceKeys[i].timeMs - clockStartMs);
				}
				int afterStart = inRange.Count > 0 ? inRange[inRange.Count - 1] + 1 : firstAfterIdx;
				for (int i = afterStart; i <= Math.Min(sourceKeys.Count - 1, afterStart + neighbors - 1); i++)
				{
					afterNeighbors.Add(FormatKey(i));
					neighborMs.Add(sourceKeys[i].timeMs - clockStartMs);
				}
			}

			return new JObject
			{
				["contract_version"] = ReSekaiCameraContext.ContractVersion,
				["source_id"] = sourceId,
				["version_token"] = timeline.VersionToken,
				["revision"] = timeline.Revision,
				["format"] = format,
				["range_ms"] = hasRange ? (JToken)new JArray(rangeStartRel, rangeEndRel) : JValue.CreateNull(),
				["total"] = sourceKeys.Count,
				["count_in_range"] = inRange.Count,
				["use_keyframes"] = timeline.PathPlaybackEnabled,
				["can_undo"] = timeline.CanUndo,
				["can_redo"] = timeline.CanRedo,
				["keyframes"] = keysArr,
				["read_only_neighbors"] = new JObject { ["before"] = beforeNeighbors, ["after"] = afterNeighbors },
				["read_only_neighbors_ms"] = neighborMs
			};
		}

		// ------------------------------------------------------------------ stateless patch_range

		public static JObject PatchRange(
			ReSekaiReplayTimeline timeline, int contentId, string contentTitle,
			long clockStartMs, long clockEndMs, long minAllowedAbsMs, int characterCount,
			string sourceId, bool recorderBusy, JObject args)
		{
			bool dryRun = OptBool(args, "dry_run") ?? true;
			bool allowOutside = OptBool(args, "allow_outside_changes") ?? false;
			bool? setUseKeyframes = OptBool(args, "use_keyframes");

			string expectedSrc = OptStr(args, "expected_source_id");
			if (expectedSrc != null && !string.Equals(expectedSrc, sourceId, StringComparison.Ordinal))
			{
				throw new ApiException(409, "SESSION_MISMATCH", $"演出来源不匹配（期望 {expectedSrc}，当前 {sourceId}）",
					new JObject { ["expected_source_id"] = expectedSrc, ["current_source_id"] = sourceId });
			}
			ValidateOptimisticLock(timeline, args, required: !dryRun);

			ParseRangeMs(args["range_ms"], out long startRel, out long endRel);
			long startAbs = clockStartMs + startRel;
			long endAbs = clockStartMs + endRel;
			if (startAbs < minAllowedAbsMs || endAbs > clockEndMs + 1L)
			{
				throw new ApiException(400, "INVALID_RANGE",
					$"range_ms [{startRel}, {endRel}) 超出演出范围 [{minAllowedAbsMs - clockStartMs}, {clockEndMs - clockStartMs + 1L})");
			}

			string rawBackup = OptStr(args, "backup_name");
			string cleanBackup = null;
			if (rawBackup != null)
			{
				cleanBackup = ReSekaiReplayTimeline.CleanSchemeName(rawBackup);
				if (cleanBackup.Length == 0)
					throw new ApiException(400, "INVALID_ARGUMENT", "backup_name 不能为空或全为非法文件名字符", new JObject { ["field"] = "backup_name" });
			}

			if (!((args["keyframes"] ?? args["replacement_keys"]) is JArray keysArr))
			{
				throw new ApiException(400, "INVALID_ARGUMENT", "patch_range 需要提供 keyframes 数组（允许为空数组以清空区间）",
					new JObject { ["field"] = "keyframes" });
			}

			var warnings = new List<string>();
			List<CamKey> replacementKeys = ParseLosslessKeyframes(
				keysArr, clockStartMs, clockEndMs, minAllowedAbsMs, characterCount,
				enforceRange: true, rangeStartAbs: startAbs, rangeEndAbs: endAbs, warnings: warnings);

			IReadOnlyList<CamKey> liveBefore = timeline.Keyframes;
			int startIdx = LowerBound(liveBefore, startAbs);
			int endIdx = LowerBound(liveBefore, endAbs);
			int removedCount = endIdx - startIdx;
			WarnLostBlur(liveBefore, startIdx, endIdx, keysArr, warnings);

			var conflicts = new JArray();
			if (replacementKeys.Count > 0)
			{
				// Sorted boundary check: inspect only the ±SameKeyframeMs window at the left/right outer boundaries.
				if (startIdx > 0 && replacementKeys[0].timeMs - liveBefore[startIdx - 1].timeMs <= ReSekaiReplayTimeline.SameKeyframeMs)
				{
					for (int j = startIdx - 1; j >= 0 && replacementKeys[0].timeMs - liveBefore[j].timeMs <= ReSekaiReplayTimeline.SameKeyframeMs; j--)
					{
						for (int i = 0; i < replacementKeys.Count; i++)
						{
							long delta = replacementKeys[i].timeMs - liveBefore[j].timeMs;
							if (delta > ReSekaiReplayTimeline.SameKeyframeMs) break;
							AddBoundaryConflict(conflicts, replacementKeys[i].timeMs, liveBefore[j].timeMs, delta, clockStartMs);
						}
					}
				}
				if (endIdx < liveBefore.Count && liveBefore[endIdx].timeMs - replacementKeys[replacementKeys.Count - 1].timeMs <= ReSekaiReplayTimeline.SameKeyframeMs)
				{
					for (int j = endIdx; j < liveBefore.Count && liveBefore[j].timeMs - replacementKeys[replacementKeys.Count - 1].timeMs <= ReSekaiReplayTimeline.SameKeyframeMs; j++)
					{
						for (int i = replacementKeys.Count - 1; i >= 0; i--)
						{
							long delta = liveBefore[j].timeMs - replacementKeys[i].timeMs;
							if (delta > ReSekaiReplayTimeline.SameKeyframeMs) break;
							AddBoundaryConflict(conflicts, replacementKeys[i].timeMs, liveBefore[j].timeMs, delta, clockStartMs);
						}
					}
				}
			}
			if (conflicts.Count > 0)
			{
				throw new ApiException(400, "INVALID_KEY",
					$"替换关键帧与区间外邻帧间隔 ≤ {ReSekaiReplayTimeline.SameKeyframeMs} ms（最小合法间隔 {ReSekaiReplayTimeline.SameKeyframeMs + 1L} ms）",
					new JObject { ["conflicts"] = conflicts });
			}

			var mergedKeys = new List<CamKey>(liveBefore.Count - removedCount + replacementKeys.Count);
			for (int i = 0; i < startIdx; i++) mergedKeys.Add(liveBefore[i]);
			for (int i = 0; i < replacementKeys.Count; i++) mergedKeys.Add(replacementKeys[i]);
			for (int i = endIdx; i < liveBefore.Count; i++) mergedKeys.Add(liveBefore[i]);

			EvaluateOutsideRangeDiff(liveBefore, mergedKeys, startAbs, endAbs, clockStartMs, clockEndMs,
				out int outsideChanges, out long? firstChangedRelMs);

			bool workfileCorrupted = timeline.LoadState == ReSekaiReplayTimeline.TimelineLoadState.LoadFailed;
			bool timelineDragging = timeline.IsDragging;
			bool backupExists = false;
			if (!workfileCorrupted && !string.IsNullOrEmpty(cleanBackup) && contentId > 0)
			{
				try { backupExists = ReSekaiReplayTimeline.SchemeExistsCaseInsensitive(contentId, cleanBackup); }
				catch (Exception ex) when (ex is System.IO.IOException || ex is UnauthorizedAccessException)
				{
					throw new ApiException(500, "SAVE_FAILED", $"检查备份方案失败：{ex.Message}",
						new JObject { ["backup_name"] = cleanBackup });
				}
			}
			bool outsideBlocked = outsideChanges > 0 && !allowOutside;

			if (workfileCorrupted) conflicts.Add(new JObject { ["code"] = "WORKFILE_CORRUPTED" });
			if (timelineDragging) conflicts.Add(new JObject { ["code"] = "TIMELINE_DRAGGING" });
			if (backupExists) conflicts.Add(new JObject { ["code"] = "BACKUP_EXISTS", ["backup_name"] = cleanBackup });
			if (outsideBlocked)
			{
				conflicts.Add(new JObject
				{
					["code"] = "OUTSIDE_RANGE_CHANGED",
					["outside_pose_changes"] = outsideChanges,
					["first_changed_ms"] = firstChangedRelMs.HasValue ? (JToken)firstChangedRelMs.Value : JValue.CreateNull()
				});
			}

			bool canApply = !workfileCorrupted && !timelineDragging && !backupExists && !outsideBlocked && !recorderBusy;
			JObject BuildReply(bool applied) => new JObject
			{
				["contract_version"] = ReSekaiCameraContext.ContractVersion,
				["dry_run"] = !applied,
				["applied"] = applied,
				["source_id"] = sourceId,
				["version_token"] = timeline.VersionToken,
				["revision"] = timeline.Revision,
				["range_ms"] = new JArray(startRel, endRel),
				["removed_keys"] = removedCount,
				["inserted_keys"] = replacementKeys.Count,
				["total_keys_before"] = liveBefore.Count,
				["total_keys_after"] = mergedKeys.Count,
				["outside_changed"] = outsideChanges > 0,
				["outside_pose_changes"] = outsideChanges,
				["first_changed_ms"] = firstChangedRelMs.HasValue ? (JToken)firstChangedRelMs.Value : JValue.CreateNull(),
				["warnings"] = new JArray(warnings)
			};

			if (dryRun)
			{
				JObject preview = BuildReply(applied: false);
				preview["conflicts"] = conflicts;
				preview["can_apply"] = canApply;
				return preview;
			}

			if (recorderBusy) throw new ApiException(409, "RECORDER_BUSY", "录制中不能写入关键帧");
			if (timelineDragging) throw new ApiException(409, "TIMELINE_DRAGGING", "界面正在拖动关键帧，请稍后再写入");
			if (workfileCorrupted) throw new ApiException(409, "WORKFILE_CORRUPTED", "磁盘上的工作关键帧文件已损坏或版本不受支持，拒绝自动覆写；请先修复或显式加载/清空后再写入");
			if (outsideBlocked)
			{
				throw new ApiException(409, "OUTSIDE_RANGE_CHANGED",
					$"检测到区间外有 {outsideChanges} 处求值变化（首次于 {firstChangedRelMs} ms），请调整边界缓冲帧或显式传 allow_outside_changes:true",
					new JObject { ["outside_pose_changes"] = outsideChanges, ["first_changed_ms"] = firstChangedRelMs.HasValue ? (JToken)firstChangedRelMs.Value : JValue.CreateNull() });
			}

			string backupName = null, backupPath = null;
			if (!string.IsNullOrEmpty(cleanBackup))
			{
				try
				{
					if (!ReSekaiReplayTimeline.TrySaveSchemeExclusive(contentId, contentTitle, cleanBackup, liveBefore, out backupName, out backupPath))
					{
						throw new ApiException(409, "BACKUP_EXISTS", $"备份方案 '{cleanBackup}' 已存在（禁止覆盖已有备份）",
							new JObject { ["backup_name"] = cleanBackup });
					}
				}
				catch (ApiException) { throw; }
				catch (Exception ex) { throw new ApiException(500, "SAVE_FAILED", $"写入备份方案失败：{ex.Message}"); }
			}

			string savedPath = null;
			if (contentId > 0)
			{
				try { savedPath = ReSekaiReplayTimeline.SaveToDiskStrict(contentId, contentTitle, mergedKeys); }
				catch (Exception ex)
				{
					throw new ApiException(500, "SAVE_FAILED", $"原子保存关键帧失败（内存状态未改动）：{ex.Message}",
						new JObject { ["backup_path"] = backupPath != null ? (JToken)backupPath : JValue.CreateNull() });
				}
			}

			timeline.ReplaceKeyframes(mergedKeys);
			if (setUseKeyframes.HasValue) timeline.PathPlaybackEnabled = setUseKeyframes.Value;

			JObject result = BuildReply(applied: true);
			result["backup_name"] = backupName != null ? (JToken)backupName : JValue.CreateNull();
			result["backup_path"] = backupPath != null ? (JToken)backupPath : JValue.CreateNull();
			result["saved_path"] = savedPath;
			result["use_keyframes"] = timeline.PathPlaybackEnabled;
			result["can_undo"] = timeline.CanUndo;
			result["can_redo"] = timeline.CanRedo;
			return result;
		}

		// ------------------------------------------------------------------ shared lossless parsing & serialization

		/// <summary>Parses a single lossless camera pose object (shared by <c>patch_range</c>, <c>record</c>, and <c>contact_sheet</c>).</summary>
		public static void ParsePoseSpec(
			JObject ko, string label, int characterCount, bool allowForward,
			out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx,
			out bool usedRotation, out ReSekaiLens lens, List<string> warnings = null)
		{
			if (!TryReadVec3(ko["position_m"], out pos))
				throw new ApiException(400, "INVALID_KEY", $"{label}.position_m 必须是 3 个有限数值");

			fov = 50f;
			if (HasValue(ko["fov_y_deg"]) && (!TryReadFloat(ko["fov_y_deg"], out fov) || fov < 10f || fov > 110f))
				throw new ApiException(400, "INVALID_KEY", $"{label}.fov_y_deg 必须在 10 到 110 之间");

			lockOnIdx = OptInt(ko, "follow", 0, 0, characterCount, "INVALID_KEY") - 1;
			lens = ParseLens(ko, label, characterCount);

			bool hasRot = HasValue(ko["rotation_xyzw"]);
			bool hasLookAt = HasValue(ko["look_at_m"]);
			bool hasForward = allowForward && HasValue(ko["forward"]);
			if ((hasRot ? 1 : 0) + (hasLookAt ? 1 : 0) + (hasForward ? 1 : 0) != 1)
			{
				throw new ApiException(400, "INVALID_KEY",
					allowForward ? $"{label} 必须在 rotation_xyzw、look_at_m、forward 中严格提供一项" : $"{label} 必须在 rotation_xyzw、look_at_m 中严格提供一项");
			}

			roll = 0f;
			bool hasRoll = HasValue(ko["roll_deg"]);
			if (hasRoll && (!TryReadFloat(ko["roll_deg"], out roll) || Mathf.Abs(roll) > 36000f))
				throw new ApiException(400, "INVALID_KEY", $"{label}.roll_deg 必须是 [-36000, 36000] 内的有限数值");

			usedRotation = hasRot;
			if (hasRot)
			{
				if (!TryReadQuat(ko["rotation_xyzw"], out rot, out float mag))
					throw new ApiException(400, "INVALID_KEY", $"{label}.rotation_xyzw 必须是模长在 [0.99, 1.01] 的单位四元数");
				if (Mathf.Abs(mag - 1f) > 1e-5f)
					rot = new Quaternion(rot.x / mag, rot.y / mag, rot.z / mag, rot.w / mag);
				if (!hasRoll)
				{
					float ez = rot.eulerAngles.z;
					roll = ez > 180f ? ez - 360f : ez;
				}
				else if (warnings != null)
				{
					Vector3 eu = rot.eulerAngles;
					if (Mathf.Abs(NormalizeAngle(eu.x)) < 85f && Mathf.Abs(Mathf.DeltaAngle(eu.z, roll)) > 1f)
						warnings.Add($"{label} 的 roll_deg={roll:F2}° 与 rotation_xyzw 欧拉 Z={NormalizeAngle(eu.z):F2}° 偏差超过 1°");
				}
			}
			else
			{
				Vector3 dir;
				if (hasLookAt)
				{
					if (!TryReadVec3(ko["look_at_m"], out Vector3 target))
						throw new ApiException(400, "INVALID_KEY", $"{label}.look_at_m 必须是 3 个有限数值");
					dir = target - pos;
				}
				else if (!TryReadVec3(ko["forward"], out dir))
				{
					throw new ApiException(400, "INVALID_KEY", $"{label}.forward 必须是 3 个有限数值");
				}
				if (dir.sqrMagnitude < 1e-6f)
					throw new ApiException(400, "INVALID_KEY", $"{label} 朝向向量为零，无法构造旋转");
				Vector3 eu = Quaternion.LookRotation(dir.normalized, Vector3.up).eulerAngles;
				rot = Quaternion.Euler(eu.x, eu.y, roll);
			}
		}

		/// <summary>dof / focus / focus_distance_m as the keyframes tool has them: none is a sharp picture, a distance alone focuses by hand.</summary>
		private static ReSekaiLens ParseLens(JObject ko, string label, int characterCount)
		{
			var lens = new ReSekaiLens { Distance = ReSekaiLens.DefaultDistance };
			if (HasValue(ko["dof"]))
			{
				if (!TryReadFloat(ko["dof"], out float dof) || dof < 0f || dof > 100f)
					throw new ApiException(400, "INVALID_KEY", $"{label}.dof 必须在 0 到 100 之间");
				lens.Blur = (float)((double)ko["dof"] / 100.0);   // in double: what the list gave comes back to the bit
			}
			if (HasValue(ko["focus_distance_m"]))
			{
				if (!TryReadFloat(ko["focus_distance_m"], out lens.Distance) || lens.Distance < ReSekaiLens.MinDistance || lens.Distance > ReSekaiLens.MaxDistance)
					throw new ApiException(400, "INVALID_KEY", $"{label}.focus_distance_m 必须在 {ReSekaiLens.MinDistance} 到 {ReSekaiLens.MaxDistance} 之间");
				lens.Focus = ReSekaiLens.Manual;
			}
			lens.Focus = OptInt(ko, "focus", lens.Focus, ReSekaiLens.Manual, characterCount, "INVALID_KEY");
			return lens;
		}

		/// <summary>Whoever does not know of the depth of field sends keyframes without it, which would take the user's away unnoticed.</summary>
		private static void WarnLostBlur(IReadOnlyList<CamKey> before, int start, int end, JArray replacement, List<string> warnings)
		{
			int blurred = 0, without = 0;
			for (int i = start; i < end; i++) { if (before[i].blur > 0f) blurred++; }
			foreach (JToken key in replacement) { if (!HasValue(key["dof"])) without++; }
			if (blurred > 0 && without > 0) warnings.Add($"区间内原有 {blurred} 个关键帧带虚化，替换数据中有 {without} 个没有给 dof，将按 0（不虚化）写入");
		}

		public static List<CamKey> ParseLosslessKeyframes(
			JArray arr, long clockStartMs, long clockEndMs, long minAllowedAbsMs, int characterCount,
			bool enforceRange = false, long rangeStartAbs = 0L, long rangeEndAbs = 0L, List<string> warnings = null)
		{
			if (arr == null) throw new ApiException(400, "INVALID_ARGUMENT", "keyframes 必须是数组");
			var parsed = new List<CamKey>(arr.Count);
			for (int i = 0; i < arr.Count; i++)
			{
				if (!(arr[i] is JObject ko))
					throw new ApiException(400, "INVALID_KEY", $"keyframes[{i}] 必须是 JSON 对象");
				if (ko["time_ms"] == null || ko["time_ms"].Type != JTokenType.Integer)
					throw new ApiException(400, "INVALID_KEY", $"keyframes[{i}].time_ms 必须是整数毫秒");
				long relMs = (long)ko["time_ms"];
				long absMs = clockStartMs + relMs;
				if (absMs < minAllowedAbsMs || absMs > clockEndMs)
					throw new ApiException(400, "INVALID_KEY", $"keyframes[{i}].time_ms ({relMs}) 超出演出范围");
				if (enforceRange && (absMs < rangeStartAbs || absMs >= rangeEndAbs))
					throw new ApiException(400, "INVALID_KEY", $"keyframes[{i}].time_ms ({relMs}) 超出指定半开区间 [{rangeStartAbs - clockStartMs}, {rangeEndAbs - clockStartMs})");

				KeyEase ease = KeyEase.Smooth;
				string easeStr = OptStr(ko, "ease", "INVALID_KEY");
				if (easeStr != null)
				{
					int ei = Array.IndexOf(EaseNames, easeStr.ToLowerInvariant());
					if (ei < 0) throw new ApiException(400, "INVALID_KEY", $"keyframes[{i}].ease 只能是 smooth、linear、ease、cut");
					ease = (KeyEase)ei;
				}

				ParsePoseSpec(ko, $"keyframes[{i}]", characterCount, allowForward: true,
					out Vector3 pos, out Quaternion rot, out float fov, out float roll, out int lockOnIdx, out _, out ReSekaiLens lens, warnings);

				parsed.Add(new CamKey
				{
					timeMs = absMs, px = pos.x, py = pos.y, pz = pos.z,
					rx = rot.x, ry = rot.y, rz = rot.z, rw = rot.w,
					fov = fov, roll = roll, lockOnCharIndex = lockOnIdx, ease = ease, Lens = lens
				});
			}

			parsed.Sort((a, b) => a.timeMs.CompareTo(b.timeMs));
			for (int i = 1; i < parsed.Count; i++)
			{
				long delta = parsed[i].timeMs - parsed[i - 1].timeMs;
				if (delta <= ReSekaiReplayTimeline.SameKeyframeMs)
				{
					throw new ApiException(400, "INVALID_KEY",
						$"替换关键帧之间间隔 {delta} ms ≤ {ReSekaiReplayTimeline.SameKeyframeMs} ms（最小合法间隔 {ReSekaiReplayTimeline.SameKeyframeMs + 1L} ms）");
				}
			}
			return parsed;
		}

		public static JObject SerializeLosslessKey(CamKey k, int oneBasedIndex, long clockStartMs) => new JObject
		{
			["index"] = oneBasedIndex,
			["time_ms"] = k.timeMs - clockStartMs,
			["position_m"] = new JArray(new JValue(k.px), new JValue(k.py), new JValue(k.pz)),
			["rotation_xyzw"] = new JArray(new JValue(k.rx), new JValue(k.ry), new JValue(k.rz), new JValue(k.rw)),
			["roll_deg"] = new JValue(k.roll),
			["fov_y_deg"] = new JValue(k.fov),
			["dof"] = k.blur * 100.0,
			["focus"] = k.focus,
			["focus_distance_m"] = new JValue(k.focusDistance),
			["follow"] = k.lockOnCharIndex + 1,
			["ease"] = EaseNames[(int)k.ease]
		};

		public static JObject SerializeLegacyKey(CamKey k, int oneBasedIndex, long clockStartMs)
		{
			Vector3 f = k.Rotation * Vector3.forward;
			int ease = (int)k.ease;
			return new JObject
			{
				["index"] = oneBasedIndex,
				["time"] = Math.Round((k.timeMs - clockStartMs) / 1000.0, 3),
				["ease"] = ease >= 0 && ease < EaseNames.Length ? EaseNames[ease] : ease.ToString(),
				["position"] = new JArray(Math.Round(k.px, 3), Math.Round(k.py, 3), Math.Round(k.pz, 3)),
				["forward"] = new JArray(Math.Round(f.x, 4), Math.Round(f.y, 4), Math.Round(f.z, 4)),
				["fov"] = Math.Round(k.fov, 2),
				["roll"] = Math.Round(k.roll, 2),
				["dof"] = Math.Round(k.blur * 100f, 1),
				["focus"] = k.focus,
				["focus_distance"] = Math.Round(k.focusDistance, 2),
				["follow"] = k.lockOnCharIndex + 1
			};
		}

		private static int LowerBound(IReadOnlyList<CamKey> keys, long targetMs)
		{
			int lo = 0, hi = keys.Count;
			while (lo < hi)
			{
				int mid = lo + ((hi - lo) >> 1);
				if (keys[mid].timeMs < targetMs) lo = mid + 1;
				else hi = mid;
			}
			return lo;
		}

		private static void AddBoundaryConflict(JArray conflicts, long rtAbs, long existingAbs, long delta, long clockStartMs)
		{
			conflicts.Add(new JObject
			{
				["code"] = "BOUNDARY_SPACING_CONFLICT",
				["replacement_time_ms"] = rtAbs - clockStartMs,
				["existing_time_ms"] = existingAbs - clockStartMs,
				["delta_ms"] = delta,
				["min_spacing_ms"] = ReSekaiReplayTimeline.SameKeyframeMs + 1L
			});
		}

		private static void ValidateOptimisticLock(ReSekaiReplayTimeline timeline, JObject args, bool required)
		{
			string expectedTok = OptStr(args, "expected_version_token");
			if (required && expectedTok == null)
			{
				throw new ApiException(400, "INVALID_ARGUMENT", "写入（dry_run:false）必须提供 expected_version_token",
					new JObject { ["field"] = "expected_version_token" });
			}
			if (expectedTok != null && !string.Equals(expectedTok, timeline.VersionToken, StringComparison.Ordinal))
			{
				throw new ApiException(409, "REVISION_CONFLICT",
					$"关键帧版本令牌冲突（期望 {expectedTok}，当前 {timeline.VersionToken}）",
					new JObject { ["expected_version_token"] = expectedTok, ["current_version_token"] = timeline.VersionToken, ["current_revision"] = timeline.Revision });
			}
			if (HasValue(args["expected_revision"]))
			{
				int expectedRev = OptInt(args, "expected_revision", 0, int.MinValue, int.MaxValue);
				if (expectedRev != timeline.Revision)
				{
					throw new ApiException(409, "REVISION_CONFLICT",
						$"关键帧版本冲突（期望 revision={expectedRev}，当前 {timeline.Revision}）",
						new JObject { ["expected_revision"] = expectedRev, ["current_revision"] = timeline.Revision, ["current_version_token"] = timeline.VersionToken });
				}
			}
		}

		private static void ParseRangeMs(JToken token, out long startRel, out long endRel)
		{
			if (!(token is JArray arr) || arr.Count != 2 || arr[0].Type != JTokenType.Integer || arr[1].Type != JTokenType.Integer)
				throw new ApiException(400, "INVALID_RANGE", "range_ms 必须是长度为 2 的整数毫秒数组 [start_ms, end_ms]");
			startRel = (long)arr[0];
			endRel = (long)arr[1];
			if (endRel <= startRel)
				throw new ApiException(400, "INVALID_RANGE", $"range_ms 终点 ({endRel}) 必须大于起点 ({startRel})");
		}

		private static bool HasValue(JToken t) => t != null && t.Type != JTokenType.Null;

		private static bool? OptBool(JObject o, string key)
		{
			JToken t = o[key];
			if (!HasValue(t)) return null;
			if (t.Type != JTokenType.Boolean) throw new ApiException(400, "INVALID_ARGUMENT", $"{key} 必须是布尔值");
			return (bool)t;
		}

		private static string OptStr(JObject o, string key, string code = "INVALID_ARGUMENT")
		{
			JToken t = o[key];
			if (!HasValue(t)) return null;
			if (t.Type != JTokenType.String) throw new ApiException(400, code, $"{key} 必须是字符串");
			return (string)t;
		}

		private static int OptInt(JObject o, string key, int def, int min, int max, string code = "INVALID_ARGUMENT")
		{
			JToken t = o[key];
			if (!HasValue(t)) return def;
			if (t.Type != JTokenType.Integer) throw new ApiException(400, code, $"{key} 必须是整数");
			int v = (int)t;
			if (v < min || v > max) throw new ApiException(400, code, $"{key} 必须在 {min} 到 {max} 之间");
			return v;
		}

		public static bool TryReadFloat(JToken token, out float value)
		{
			value = 0f;
			if (token == null || (token.Type != JTokenType.Float && token.Type != JTokenType.Integer)) return false;
			double d = (double)token;
			if (double.IsNaN(d) || double.IsInfinity(d)) return false;
			value = (float)d;
			return !float.IsNaN(value) && !float.IsInfinity(value);
		}

		public static bool TryReadVec3(JToken token, out Vector3 vec)
		{
			vec = Vector3.zero;
			if (!(token is JArray arr) || arr.Count != 3) return false;
			if (!TryReadFloat(arr[0], out float x) || !TryReadFloat(arr[1], out float y) || !TryReadFloat(arr[2], out float z)) return false;
			vec = new Vector3(x, y, z);
			return true;
		}

		public static bool TryReadQuat(JToken token, out Quaternion q, out float magnitude)
		{
			q = Quaternion.identity;
			magnitude = 0f;
			if (!(token is JArray arr) || arr.Count != 4) return false;
			if (!TryReadFloat(arr[0], out float x) || !TryReadFloat(arr[1], out float y)
				|| !TryReadFloat(arr[2], out float z) || !TryReadFloat(arr[3], out float w)) return false;
			magnitude = Mathf.Sqrt(x * x + y * y + z * z + w * w);
			if (float.IsNaN(magnitude) || magnitude < 0.99f || magnitude > 1.01f) return false;
			q = new Quaternion(x, y, z, w);
			return true;
		}

		// ------------------------------------------------------------------ outside-range pose diff

		private static float NormalizeAngle(float deg) => Mathf.Repeat(deg + 180f, 360f) - 180f;

		private static Quaternion EffectiveCameraRotation(Quaternion rot, float roll)
		{
			Vector3 eu = rot.eulerAngles;
			return Quaternion.Euler(eu.x, eu.y, roll);
		}

		/// <summary>Double-precision geodesic angle between two quaternions in degrees, avoiding float32 acos underflow.</summary>
		public static double QuaternionAngleDegDouble(Quaternion a, Quaternion b)
		{
			double na = Math.Sqrt((double)a.x * a.x + (double)a.y * a.y + (double)a.z * a.z + (double)a.w * a.w);
			double nb = Math.Sqrt((double)b.x * b.x + (double)b.y * b.y + (double)b.z * b.z + (double)b.w * b.w);
			if (na < 1e-12 || nb < 1e-12) return 0.0;
			double ax = a.x / na, ay = a.y / na, az = a.z / na, aw = a.w / na;
			double bx = b.x / nb, by = b.y / nb, bz = b.z / nb, bw = b.w / nb;
			double rx = -ax * bw + aw * bx - ay * bz + az * by;
			double ry = -ay * bw + aw * by - az * bx + ax * bz;
			double rz = -az * bw + aw * bz - ax * by + ay * bx;
			double rw = aw * bw + ax * bx + ay * by + az * bz;
			return 2.0 * Math.Atan2(Math.Sqrt(rx * rx + ry * ry + rz * rz), Math.Abs(rw)) * (180.0 / Math.PI);
		}

		private static bool SameLens(ReSekaiLensPull a, ReSekaiLensPull b)
		{
			if (Mathf.Abs(a.From.Blur - b.From.Blur) > OutsideBlurEps) return false;
			if (a.From.Blur <= OutsideBlurEps) return true;   // all sharp: what is in focus does not show
			if (!a.From.SameFocus(b.From)) return false;
			bool pullA = a.Weight > 0f && !a.From.SameFocus(a.To), pullB = b.Weight > 0f && !b.From.SameFocus(b.To);
			return pullA == pullB && (!pullA || (a.To.SameFocus(b.To) && Mathf.Abs(a.Weight - b.Weight) <= OutsideBlurEps));
		}

		private static void EvaluateOutsideRangeDiff(
			IReadOnlyList<CamKey> before, IReadOnlyList<CamKey> after, long rangeStartAbs, long rangeEndAbs,
			long clockStartMs, long clockEndMs, out int changeCount, out long? firstChangedRelMs)
		{
			changeCount = 0;
			firstChangedRelMs = null;
			if (before == null || before.Count == 0) return;

			var outerTimes = new SortedSet<long>();
			void Collect(IReadOnlyList<CamKey> list) { for (int i = 0; i < list.Count; i++) { long t = list[i].timeMs; if (t < rangeStartAbs || t >= rangeEndAbs) outerTimes.Add(t); } }
			Collect(before);
			Collect(after);

			long leftAnchor = clockStartMs, rightAnchor = clockEndMs;
			var left = new List<long>();
			var right = new List<long>();
			foreach (long t in outerTimes) { if (t < rangeStartAbs) left.Add(t); else right.Add(t); }
			if (left.Count > 0) leftAnchor = left[Math.Max(0, left.Count - 2)];
			if (right.Count > 0) rightAnchor = right[Math.Min(right.Count - 1, 1)];

			var probes = new List<double>(128);
			void AddSpan(long s, long e, bool excludeEnd)
			{
				if (e <= s) return;
				var breaks = new List<long> { s };
				foreach (long t in outerTimes) { if (t > s && t < e) breaks.Add(t); }
				breaks.Add(e);
				for (int b = 0; b + 1 < breaks.Count; b++)
				{
					long bs = breaks[b], be = breaks[b + 1];
					double span = be - bs;
					// Interior 1/4, 1/2, 3/4 probes catch cubic/Hermite bends even inside sub-frame spans.
					probes.Add(bs + span * 0.25);
					probes.Add(bs + span * 0.5);
					probes.Add(bs + span * 0.75);
					double step = span > ReSekaiReplayTimeline.FrameMs * 600.0 ? span / 600.0 : ReSekaiReplayTimeline.FrameMs;
					for (double t = bs; t < be; t += step) probes.Add(t);
				}
				// Cover every global 60 Hz simulation frame inside the affected outer span.
				long kStart = (long)Math.Ceiling((s - clockStartMs) / ReSekaiReplayTimeline.FrameMs);
				for (long k = kStart; ; k++)
				{
					double gt = clockStartMs + k * ReSekaiReplayTimeline.FrameMs;
					if (excludeEnd ? gt >= e - 1e-4 : gt > e + 1e-4) break;
					if (gt >= s - 1e-4) probes.Add(gt);
				}
				if (!excludeEnd) probes.Add(e);
			}
			AddSpan(leftAnchor, rangeStartAbs, excludeEnd: true);
			AddSpan(rangeEndAbs, rightAnchor, excludeEnd: false);
			if (clockStartMs < rangeStartAbs) probes.Add(clockStartMs);
			if (clockEndMs >= rangeEndAbs) probes.Add(clockEndMs);
			probes.Sort();

			double prev = double.NegativeInfinity;
			for (int i = 0; i < probes.Count; i++)
			{
				double t = probes[i];
				if (t - prev < 1e-4 || (t >= rangeStartAbs && t < rangeEndAbs)) continue;
				prev = t;
				bool hasA = ReSekaiReplayTimeline.Evaluate(before, t, out Vector3 pa, out Quaternion qa, out float fa, out float ra, out int la, out ReSekaiLensPull lensA);
				bool hasB = ReSekaiReplayTimeline.Evaluate(after, t, out Vector3 pb, out Quaternion qb, out float fb, out float rb, out int lb, out ReSekaiLensPull lensB);
				bool changed = hasA != hasB || (hasA && (
					Vector3.Distance(pa, pb) > OutsidePosEps
					|| QuaternionAngleDegDouble(EffectiveCameraRotation(qa, ra), EffectiveCameraRotation(qb, rb)) > OutsideRotDegEps
					|| Mathf.Abs(fa - fb) > OutsideFovEps
					|| Mathf.Abs(Mathf.DeltaAngle(ra, rb)) > OutsideRollEps
					|| la != lb
					|| !SameLens(lensA, lensB)));
				if (changed)
				{
					changeCount++;
					if (!firstChangedRelMs.HasValue) firstChangedRelMs = (long)Math.Round(t - clockStartMs);
				}
			}
		}
	}
}
