using System;
using JetBrains.Annotations;
using UTJ;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class CharacterHeightOverrideMixerBehaviour : CharacterMixerBehaviour<CharacterHeightOverrideClip>
	{
		private static readonly float INVALIDATED_BEFORE_VALUE = -1f;

		private global::Sekai.Core.CharacterModel targetCharacterModel;

		private global::UnityEngine.Vector3 originalScale;

		private global::UnityEngine.Animations.ParentConstraint[] parentConstraints;

		private global::UnityEngine.Vector3[][] originalTranslationOffsets;

		private global::UTJ.SpringBone[] springBones;

		private global::UnityEngine.Timeline.TimelineClip[] _clips;

		private float _beforeHeight = INVALIDATED_BEFORE_VALUE;

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			RefreshBindingIfChanged((playerData == null) ? null : (playerData as global::Sekai.Core.CharacterModel));
			global::UnityEngine.Timeline.TimelineClip clip = GetClip(playable.GetTime());
			if (clip != null)
			{
				UnityEngine.Object asset = clip.asset;
				ProcessInsideClip((asset is null) ? null : (asset as CharacterHeightOverrideClip));
			}
			else
			{
				ProcessOutsideClip();
			}
		}

		private void RefreshBindingIfChanged(global::Sekai.Core.CharacterModel currentModel)
		{
			if (!(currentModel == targetCharacterModel) && !(currentModel == null))
			{
				RestoreHeightOverride();
				CacheOriginalState(currentModel);
				_beforeHeight = INVALIDATED_BEFORE_VALUE;
			}
		}

		private void ProcessInsideClip(CharacterHeightOverrideClip clip)
		{
			if (!(targetCharacterModel == null) && !(clip == null))
			{
				float height = clip.Height;
				float x = originalScale.x;
				float beforeHeight = _beforeHeight;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (!(global::System.Math.Abs(beforeHeight - height) < ((!(((!(global::System.Math.Abs(height) > global::System.Math.Abs(beforeHeight))) ? global::System.Math.Abs(beforeHeight) : global::System.Math.Abs(height)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(height) > global::System.Math.Abs(beforeHeight))) ? global::System.Math.Abs(beforeHeight) : global::System.Math.Abs(height)) * 1E-06f))))
				{
					global::UnityEngine.Transform positionNote = targetCharacterModel.PositionNote;
					float y = originalScale.y;
					float z = originalScale.z;
					float x2 = originalScale.x;
					global::UnityEngine.Vector3 localScale = default;
					float num = 1.5f;
					float num2 = x;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					localScale.x = height / ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 & num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : ((!(num2 > num)) ? num : num2)))))) * x2;
					float num5 = 1.5f;
					float num6 = x;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					localScale.y = height / ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num8)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : ((!(num6 > num5)) ? num5 : num6)))))) * y;
					float num9 = 1.5f;
					float num10 = x;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					localScale.z = height / ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10)))))) * z;
					positionNote.localScale = localScale;
					float num13 = 1.5f;
					float num14 = x;
					uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
					ApplyConstraintOffsets(height / ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num16)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : ((!(num14 > num13)) ? num13 : num14)))))));
					float num17 = 1.5f;
					float num18 = x;
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					ScaleSpringBones(height / ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 & num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num20)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num19)) : ((!(num18 > num17)) ? num17 : num18)))))));
					_beforeHeight = height;
				}
			}
		}

		private void ProcessOutsideClip()
		{
			if (!(targetCharacterModel == null))
			{
				RestoreHeightOverride();
				_beforeHeight = INVALIDATED_BEFORE_VALUE;
			}
		}

		private void RestoreHeightOverride()
		{
			if (!(targetCharacterModel == null))
			{
				float beforeHeight = _beforeHeight;
				float iNVALIDATED_BEFORE_VALUE = INVALIDATED_BEFORE_VALUE;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (!(global::System.Math.Abs(iNVALIDATED_BEFORE_VALUE - beforeHeight) < ((!(((!(global::System.Math.Abs(beforeHeight) > global::System.Math.Abs(iNVALIDATED_BEFORE_VALUE))) ? global::System.Math.Abs(iNVALIDATED_BEFORE_VALUE) : global::System.Math.Abs(beforeHeight)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(beforeHeight) > global::System.Math.Abs(iNVALIDATED_BEFORE_VALUE))) ? global::System.Math.Abs(iNVALIDATED_BEFORE_VALUE) : global::System.Math.Abs(beforeHeight)) * 1E-06f))))
				{
					targetCharacterModel.PositionNote.localScale = originalScale;
					RestoreConstraintOffsets();
					ScaleSpringBones(1f);
				}
			}
		}

		public void Initialize(CharacterTrackAsset<CharacterHeightOverrideClip>.State state, global::Sekai.Core.CharacterModel characterModel, global::UnityEngine.Timeline.TimelineClip[] clips)
		{
			base.state = state;
			_clips = clips;
			CacheOriginalState(characterModel);
		}

		private void CacheOriginalState(global::Sekai.Core.CharacterModel characterModel)
		{
			targetCharacterModel = characterModel;
			if (characterModel == null)
			{
				parentConstraints = global::System.Array.Empty<global::UnityEngine.Animations.ParentConstraint>();
				originalTranslationOffsets = global::System.Array.Empty<global::UnityEngine.Vector3[]>();
				springBones = global::System.Array.Empty<global::UTJ.SpringBone>();
				return;
			}
			originalScale = characterModel.PositionNote.localScale;
			parentConstraints = characterModel.GetComponentsInChildren<global::UnityEngine.Animations.ParentConstraint>(includeInactive: true);
			originalTranslationOffsets = new global::UnityEngine.Vector3[parentConstraints.Length][];
			global::UnityEngine.Animations.ParentConstraint[] array = parentConstraints;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				global::UnityEngine.Animations.ParentConstraint parentConstraint = array[(nint)num2];
				originalTranslationOffsets[(nint)num2] = new global::UnityEngine.Vector3[parentConstraint.sourceCount];
				if (parentConstraint.sourceCount >= 1)
				{
					int num3 = 0;
					long num4 = 0L;
					while (true)
					{
						originalTranslationOffsets[(nint)num2][(nint)num4] = parentConstraint.GetTranslationOffset(num3);
						if (num4 + 1L >= parentConstraint.sourceCount)
						{
							break;
						}
						num3++;
						num4++;
					}
				}
				array = parentConstraints;
				num2 = (uint)(num + 1);
				num++;
			}
			springBones = characterModel.GetComponentsInChildren<global::UTJ.SpringBone>(includeInactive: true);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private global::UnityEngine.Timeline.TimelineClip GetClip(double time)
		{
			global::UnityEngine.Timeline.TimelineClip[] clips = _clips;
			global::UnityEngine.Timeline.TimelineClip timelineClip;
			if (clips != null)
			{
				int num = clips.Length;
				if (num < 1)
				{
					timelineClip = null;
				}
				else
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						timelineClip = clips[(nint)num2];
						if (timelineClip.start <= time)
						{
							if (timelineClip.end > time)
							{
								break;
							}
							num = clips.Length;
						}
						if (num3 + 1 < num)
						{
							num2++;
							num3++;
							continue;
						}
						timelineClip = null;
						break;
					}
				}
			}
			else
			{
				timelineClip = null;
			}
			return timelineClip;
		}

		private void ApplyConstraintOffsets(float scaleRatio)
		{
			global::UnityEngine.Animations.ParentConstraint[] array = parentConstraints;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				global::UnityEngine.Animations.ParentConstraint parentConstraint = array[(nint)num2];
				if (parentConstraint.sourceCount >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						global::UnityEngine.Vector3[] array2 = originalTranslationOffsets[(nint)num2];
						float x = array2[(nint)num3].x;
						float y = array2[(nint)num3].y;
						float z = array2[(nint)num3].z;
						parentConstraint.SetTranslationOffset(num4, new global::UnityEngine.Vector3
						{
							x = x * scaleRatio,
							y = y * scaleRatio,
							z = z * scaleRatio
						});
						if (num3 + 1L >= parentConstraint.sourceCount)
						{
							break;
						}
						num3++;
						num4++;
					}
				}
				array = parentConstraints;
				num2 = (uint)(num + 1);
				num++;
			}
		}

		private void RestoreConstraintOffsets()
		{
			global::UnityEngine.Animations.ParentConstraint[] array = parentConstraints;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				global::UnityEngine.Animations.ParentConstraint parentConstraint = array[(nint)num2];
				if (parentConstraint.sourceCount >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						parentConstraint.SetTranslationOffset(num4, originalTranslationOffsets[(nint)num2][(nint)num3]);
						if (num3 + 1L >= parentConstraint.sourceCount)
						{
							break;
						}
						num3++;
						num4++;
					}
				}
				array = parentConstraints;
				num2 = (uint)(num + 1);
				num++;
			}
		}

		private void ScaleSpringBones(float ratio)
		{
			global::UTJ.SpringBone[] array = springBones;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].SetSpringLengthScale(ratio);
				array = springBones;
				num++;
				num2++;
			}
		}
	}
}
