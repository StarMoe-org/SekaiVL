using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Sekai.Timeline.Common;
using UTJ;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public class SpringBoneControlMixerBehaviour : CharacterMixerBehaviour<SpringBoneControlClip>
	{
		private struct SpringOverrideValues
		{
			public bool OverrideStiffness;

			public float Stiffness;

			public bool OverrideDrag;

			public float Drag;

			public bool OverrideWindInfluence;

			public float Wind;
		}

		private static readonly float INVALIDATED_BEFORE_VALUE = -1f;

		private global::UTJ.SpringBone[] _hipOnlyBones;

		private OriginalSpringParams[] _hipOnlyOriginals;

		private global::UTJ.SpringBone[] _neckBones;

		private OriginalSpringParams[] _neckOriginals;

		private global::UnityEngine.Timeline.TimelineClip[] _clips;

		private global::UnityEngine.Playables.PlayableDirector _director;

		private OriginalSpringParams _beforeGlobalModeSpringParams;

		private OriginalSpringParams _beforeHipPartsModeSpringParams;

		private OriginalSpringParams _beforeNeckPartsModeSpringParams;

		public void UnbindInitialize(CharacterTrackAsset<SpringBoneControlClip>.State state)
		{
			base.state = state;
		}

		public void Initialize(CharacterTrackAsset<SpringBoneControlClip>.State state, global::UTJ.SpringManager hipSpringManager, OriginalSpringParams[] hipOriginals, global::UTJ.SpringManager neckSpringManager, OriginalSpringParams[] neckOriginals, global::UnityEngine.Timeline.TimelineClip[] clips, global::UnityEngine.Playables.PlayableDirector director)
		{
			base.state = state;
			_director = director;
			bool flag = _director == null;
			if (clips == null || flag)
			{
				return;
			}
			float iNVALIDATED_BEFORE_VALUE = INVALIDATED_BEFORE_VALUE;
			_beforeGlobalModeSpringParams.Stiffness = iNVALIDATED_BEFORE_VALUE;
			_beforeGlobalModeSpringParams.Drag = iNVALIDATED_BEFORE_VALUE;
			_beforeGlobalModeSpringParams.Wind = iNVALIDATED_BEFORE_VALUE;
			_beforeHipPartsModeSpringParams.Stiffness = iNVALIDATED_BEFORE_VALUE;
			_beforeHipPartsModeSpringParams.Drag = iNVALIDATED_BEFORE_VALUE;
			_beforeHipPartsModeSpringParams.Wind = iNVALIDATED_BEFORE_VALUE;
			_beforeNeckPartsModeSpringParams.Stiffness = iNVALIDATED_BEFORE_VALUE;
			_beforeNeckPartsModeSpringParams.Drag = iNVALIDATED_BEFORE_VALUE;
			_beforeNeckPartsModeSpringParams.Wind = iNVALIDATED_BEFORE_VALUE;
			CreateHipOnlyArrays(hipSpringManager, hipOriginals, CreateBoneHashSet(neckSpringManager));
			global::UTJ.SpringBone[] array = ((neckSpringManager != null) ? neckSpringManager.springBones : null);
			if (array == null)
			{
				array = global::System.Array.Empty<global::UTJ.SpringBone>();
			}
			_neckBones = array;
			_neckOriginals = ((neckOriginals == null) ? global::System.Array.Empty<OriginalSpringParams>() : neckOriginals);
			_clips = clips;
			int num = _clips.Length;
			global::Sekai.Timeline.Common.ReferenceFloatBlend[] array2 = new global::Sekai.Timeline.Common.ReferenceFloatBlend[num];
			global::Sekai.Timeline.Common.ReferenceFloatBlend[] array3 = new global::Sekai.Timeline.Common.ReferenceFloatBlend[num];
			global::Sekai.Timeline.Common.ReferenceFloatBlend[] array4 = new global::Sekai.Timeline.Common.ReferenceFloatBlend[num];
			global::Sekai.Timeline.Common.ReferenceFloatBlend[] array5 = new global::Sekai.Timeline.Common.ReferenceFloatBlend[num];
			global::Sekai.Timeline.Common.ReferenceFloatBlend[] array6 = new global::Sekai.Timeline.Common.ReferenceFloatBlend[num];
			global::Sekai.Timeline.Common.ReferenceFloatBlend[] array7 = new global::Sekai.Timeline.Common.ReferenceFloatBlend[num];
			global::Sekai.Timeline.Common.ReferenceFloatBlend[] array8 = new global::Sekai.Timeline.Common.ReferenceFloatBlend[num];
			global::Sekai.Timeline.Common.ReferenceFloatBlend[] array9 = new global::Sekai.Timeline.Common.ReferenceFloatBlend[num];
			global::Sekai.Timeline.Common.ReferenceFloatBlend[] array10 = new global::Sekai.Timeline.Common.ReferenceFloatBlend[num];
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					UnityEngine.Object asset = _clips[(nint)num2].asset;
					if (!(asset is SpringBoneControlClip))
					{
						throw new global::System.NullReferenceException();
					}
					SpringBoneControlClip springBoneControlClip = asset as SpringBoneControlClip;
					if (array2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Sekai.Timeline.Common.ReferenceFloatBlend stiffnessForce = springBoneControlClip.StiffnessForce;
					if (stiffnessForce == null || stiffnessForce is global::Sekai.Timeline.Common.ReferenceFloatBlend)
					{
						array2[(nint)num2] = stiffnessForce;
						if (array3 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::Sekai.Timeline.Common.ReferenceFloatBlend dragForce = springBoneControlClip.DragForce;
						if (dragForce == null || dragForce is global::Sekai.Timeline.Common.ReferenceFloatBlend)
						{
							array3[(nint)num2] = dragForce;
							if (array4 == null)
							{
								throw new global::System.NullReferenceException();
							}
							global::Sekai.Timeline.Common.ReferenceFloatBlend windInfluence = springBoneControlClip.WindInfluence;
							if (windInfluence == null || windInfluence is global::Sekai.Timeline.Common.ReferenceFloatBlend)
							{
								array4[(nint)num2] = windInfluence;
								if (array5 == null)
								{
									throw new global::System.NullReferenceException();
								}
								global::Sekai.Timeline.Common.ReferenceFloatBlend hipStiffnessForce = springBoneControlClip.HipStiffnessForce;
								if (hipStiffnessForce == null || hipStiffnessForce is global::Sekai.Timeline.Common.ReferenceFloatBlend)
								{
									array5[(nint)num2] = hipStiffnessForce;
									if (array6 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::Sekai.Timeline.Common.ReferenceFloatBlend hipDragForce = springBoneControlClip.HipDragForce;
									if (hipDragForce == null || hipDragForce is global::Sekai.Timeline.Common.ReferenceFloatBlend)
									{
										array6[(nint)num2] = hipDragForce;
										if (array7 == null)
										{
											throw new global::System.NullReferenceException();
										}
										global::Sekai.Timeline.Common.ReferenceFloatBlend hipWindInfluence = springBoneControlClip.HipWindInfluence;
										if (hipWindInfluence == null || hipWindInfluence is global::Sekai.Timeline.Common.ReferenceFloatBlend)
										{
											array7[(nint)num2] = hipWindInfluence;
											if (array8 == null)
											{
												throw new global::System.NullReferenceException();
											}
											global::Sekai.Timeline.Common.ReferenceFloatBlend neckStiffnessForce = springBoneControlClip.NeckStiffnessForce;
											if (neckStiffnessForce == null || neckStiffnessForce is global::Sekai.Timeline.Common.ReferenceFloatBlend)
											{
												array8[(nint)num2] = neckStiffnessForce;
												if (array9 == null)
												{
													throw new global::System.NullReferenceException();
												}
												global::Sekai.Timeline.Common.ReferenceFloatBlend neckDragForce = springBoneControlClip.NeckDragForce;
												if (neckDragForce == null || neckDragForce is global::Sekai.Timeline.Common.ReferenceFloatBlend)
												{
													array9[(nint)num2] = neckDragForce;
													if (array10 == null)
													{
														throw new global::System.NullReferenceException();
													}
													global::Sekai.Timeline.Common.ReferenceFloatBlend neckWindInfluence = springBoneControlClip.NeckWindInfluence;
													if (neckWindInfluence == null || neckWindInfluence is global::Sekai.Timeline.Common.ReferenceFloatBlend)
													{
														array10[(nint)num2] = neckWindInfluence;
														if (num == num3 + 1)
														{
															break;
														}
														num2 = (uint)(num3 + 1);
														num3++;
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
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			bool flag2 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(array2, clips);
			bool flag3 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(array3, clips);
			bool flag4 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(array4, clips);
			bool flag5 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(array5, clips);
			bool flag6 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(array6, clips);
			bool flag7 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(array7, clips);
			bool flag8 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(array8, clips);
			bool flag9 = global::Sekai.Timeline.Common.BlendBase<float>.Setup(array9, clips);
			global::Sekai.Timeline.Common.BlendBase<float>.Setup(array10, clips);
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			global::UnityEngine.Timeline.TimelineClip clip = GetClip(playable.GetTime());
			if (clip != null)
			{
				UnityEngine.Object asset = clip.asset;
				ProcessInsideClip((asset is null) ? null : (asset as SpringBoneControlClip));
			}
			else
			{
				ProcessOutsideClip();
			}
		}

		private void ProcessInsideClip(SpringBoneControlClip clip)
		{
			switch (clip.controlMode)
			{
			case SpringBoneControlMode.Global:
				ApplyGlobalOverrides(clip);
				break;
			case SpringBoneControlMode.Parts:
				ApplyPartsOverrides(clip);
				break;
			}
		}

		private void ProcessOutsideClip()
		{
			RestoreOriginalParams(_hipOnlyBones, _hipOnlyOriginals);
			RestoreOriginalParams(_neckBones, _neckOriginals);
			float iNVALIDATED_BEFORE_VALUE = INVALIDATED_BEFORE_VALUE;
			_beforeGlobalModeSpringParams.Stiffness = iNVALIDATED_BEFORE_VALUE;
			_beforeGlobalModeSpringParams.Drag = iNVALIDATED_BEFORE_VALUE;
			_beforeGlobalModeSpringParams.Wind = iNVALIDATED_BEFORE_VALUE;
			_beforeHipPartsModeSpringParams.Stiffness = iNVALIDATED_BEFORE_VALUE;
			_beforeHipPartsModeSpringParams.Drag = iNVALIDATED_BEFORE_VALUE;
			_beforeHipPartsModeSpringParams.Wind = iNVALIDATED_BEFORE_VALUE;
			_beforeNeckPartsModeSpringParams.Stiffness = iNVALIDATED_BEFORE_VALUE;
			_beforeNeckPartsModeSpringParams.Drag = iNVALIDATED_BEFORE_VALUE;
			_beforeNeckPartsModeSpringParams.Wind = iNVALIDATED_BEFORE_VALUE;
		}

		private void ApplyGlobalOverrides(SpringBoneControlClip clip)
		{
			if (!clip.overrideStiffnessForce && !clip.overrideDragForce && !clip.overrideWindInfluence)
			{
				RestoreOriginalParams(_hipOnlyBones, _hipOnlyOriginals);
				RestoreOriginalParams(_neckBones, _neckOriginals);
				float iNVALIDATED_BEFORE_VALUE = INVALIDATED_BEFORE_VALUE;
				_beforeGlobalModeSpringParams = new OriginalSpringParams
				{
					Stiffness = iNVALIDATED_BEFORE_VALUE,
					Drag = iNVALIDATED_BEFORE_VALUE,
					Wind = iNVALIDATED_BEFORE_VALUE
				};
				return;
			}
			double time = _director.time;
			global::Sekai.Timeline.Common.ReferenceFloatBlend stiffnessForce = clip.StiffnessForce;
			bool overrideStiffnessForce = clip.overrideStiffnessForce;
			float num = stiffnessForce.CalcBlend(time);
			global::Sekai.Timeline.Common.ReferenceFloatBlend dragForce = clip.DragForce;
			bool overrideDragForce = clip.overrideDragForce;
			float num2 = dragForce.CalcBlend(time);
			global::Sekai.Timeline.Common.ReferenceFloatBlend windInfluence = clip.WindInfluence;
			bool overrideWindInfluence = clip.overrideWindInfluence;
			float num3 = windInfluence.CalcBlend(time);
			if (overrideStiffnessForce)
			{
				if (!overrideDragForce)
				{
					goto IL_0222;
				}
			}
			else
			{
				float iNVALIDATED_BEFORE_VALUE2 = INVALIDATED_BEFORE_VALUE;
				_beforeGlobalModeSpringParams.Stiffness = iNVALIDATED_BEFORE_VALUE2;
				if (!overrideDragForce)
				{
					goto IL_0222;
				}
			}
			if (!overrideWindInfluence)
			{
				float iNVALIDATED_BEFORE_VALUE3 = INVALIDATED_BEFORE_VALUE;
				_beforeGlobalModeSpringParams.Wind = iNVALIDATED_BEFORE_VALUE3;
			}
			IL_02be:
			float stiffness = _beforeGlobalModeSpringParams.Stiffness;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			if (global::System.Math.Abs(stiffness - num) < ((!(((!(global::System.Math.Abs(num) > global::System.Math.Abs(stiffness))) ? global::System.Math.Abs(stiffness) : global::System.Math.Abs(num)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num) > global::System.Math.Abs(stiffness))) ? global::System.Math.Abs(stiffness) : global::System.Math.Abs(num)) * 1E-06f)))
			{
				float drag = _beforeGlobalModeSpringParams.Drag;
				if (global::System.Math.Abs(drag - num2) < ((!(((!(global::System.Math.Abs(num2) > global::System.Math.Abs(drag))) ? global::System.Math.Abs(drag) : global::System.Math.Abs(num2)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num2) > global::System.Math.Abs(drag))) ? global::System.Math.Abs(drag) : global::System.Math.Abs(num2)) * 1E-06f)))
				{
					float wind = _beforeGlobalModeSpringParams.Wind;
					if (global::System.Math.Abs(wind - num3) < ((!(((!(global::System.Math.Abs(num3) > global::System.Math.Abs(wind))) ? global::System.Math.Abs(wind) : global::System.Math.Abs(num3)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(num3) > global::System.Math.Abs(wind))) ? global::System.Math.Abs(wind) : global::System.Math.Abs(num3)) * 1E-06f)))
					{
						return;
					}
				}
			}
			SetSpringBoneParams(_hipOnlyBones, _hipOnlyOriginals, new SpringOverrideValues
			{
				OverrideStiffness = overrideStiffnessForce,
				Stiffness = num,
				OverrideDrag = overrideDragForce,
				Drag = num2,
				OverrideWindInfluence = overrideWindInfluence,
				Wind = num3
			});
			SetSpringBoneParams(_neckBones, _neckOriginals, new SpringOverrideValues
			{
				OverrideStiffness = overrideStiffnessForce,
				Stiffness = num,
				OverrideDrag = overrideDragForce,
				Drag = num2,
				OverrideWindInfluence = overrideWindInfluence,
				Wind = num3
			});
			if (overrideStiffnessForce)
			{
				_beforeGlobalModeSpringParams.Stiffness = num;
			}
			if (overrideDragForce)
			{
				_beforeGlobalModeSpringParams.Drag = num2;
			}
			if (overrideWindInfluence)
			{
				_beforeGlobalModeSpringParams.Wind = num3;
			}
			return;
			IL_0222:
			float iNVALIDATED_BEFORE_VALUE4 = INVALIDATED_BEFORE_VALUE;
			_beforeGlobalModeSpringParams.Drag = iNVALIDATED_BEFORE_VALUE4;
			if (!overrideWindInfluence)
			{
				float iNVALIDATED_BEFORE_VALUE3 = INVALIDATED_BEFORE_VALUE;
				_beforeGlobalModeSpringParams.Wind = iNVALIDATED_BEFORE_VALUE3;
			}
			goto IL_02be;
		}

		private void ApplyPartsOverrides(SpringBoneControlClip clip)
		{
			double time = _director.time;
			global::Sekai.Timeline.Common.ReferenceFloatBlend hipStiffnessForce = clip.HipStiffnessForce;
			bool overrideHipStiffnessForce = clip.overrideHipStiffnessForce;
			float stiffness = hipStiffnessForce.CalcBlend(time);
			global::Sekai.Timeline.Common.ReferenceFloatBlend hipDragForce = clip.HipDragForce;
			bool overrideHipDragForce = clip.overrideHipDragForce;
			float drag = hipDragForce.CalcBlend(time);
			global::Sekai.Timeline.Common.ReferenceFloatBlend hipWindInfluence = clip.HipWindInfluence;
			bool overrideHipWindInfluence = clip.overrideHipWindInfluence;
			float wind = hipWindInfluence.CalcBlend(time);
			UpdatePartsSpringBones(_hipOnlyBones, _hipOnlyOriginals, new SpringOverrideValues
			{
				OverrideStiffness = overrideHipStiffnessForce,
				Stiffness = stiffness,
				OverrideDrag = overrideHipDragForce,
				Drag = drag,
				OverrideWindInfluence = overrideHipWindInfluence,
				Wind = wind
			}, ref _beforeHipPartsModeSpringParams);
			global::Sekai.Timeline.Common.ReferenceFloatBlend neckStiffnessForce = clip.NeckStiffnessForce;
			bool overrideNeckStiffnessForce = clip.overrideNeckStiffnessForce;
			float stiffness2 = neckStiffnessForce.CalcBlend(time);
			global::Sekai.Timeline.Common.ReferenceFloatBlend neckDragForce = clip.NeckDragForce;
			bool overrideNeckDragForce = clip.overrideNeckDragForce;
			float drag2 = neckDragForce.CalcBlend(time);
			global::Sekai.Timeline.Common.ReferenceFloatBlend neckWindInfluence = clip.NeckWindInfluence;
			bool overrideNeckWindInfluence = clip.overrideNeckWindInfluence;
			float wind2 = neckWindInfluence.CalcBlend(time);
			UpdatePartsSpringBones(_neckBones, _neckOriginals, new SpringOverrideValues
			{
				OverrideStiffness = overrideNeckStiffnessForce,
				Stiffness = stiffness2,
				OverrideDrag = overrideNeckDragForce,
				Drag = drag2,
				OverrideWindInfluence = overrideNeckWindInfluence,
				Wind = wind2
			}, ref _beforeNeckPartsModeSpringParams);
		}

		private void UpdatePartsSpringBones(global::UTJ.SpringBone[] targetBones, OriginalSpringParams[] originals, SpringOverrideValues overrideValues, ref OriginalSpringParams beforeParams)
		{
			if (targetBones == null || targetBones.Length == 0)
			{
				return;
			}
			if (!overrideValues.OverrideStiffness)
			{
				if (!overrideValues.OverrideDrag && !overrideValues.OverrideWindInfluence)
				{
					RestoreOriginalParams(targetBones, originals);
					beforeParams.Wind = (beforeParams.Drag = (beforeParams.Stiffness = INVALIDATED_BEFORE_VALUE));
					return;
				}
				beforeParams.Stiffness = INVALIDATED_BEFORE_VALUE;
			}
			if (!overrideValues.OverrideDrag)
			{
				beforeParams.Drag = INVALIDATED_BEFORE_VALUE;
			}
			if (!overrideValues.OverrideWindInfluence)
			{
				beforeParams.Wind = INVALIDATED_BEFORE_VALUE;
			}
			float stiffness = beforeParams.Stiffness;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			if (global::System.Math.Abs(stiffness - overrideValues.Stiffness) < ((!(((!(global::System.Math.Abs(overrideValues.Stiffness) > global::System.Math.Abs(stiffness))) ? global::System.Math.Abs(stiffness) : global::System.Math.Abs(overrideValues.Stiffness)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(overrideValues.Stiffness) > global::System.Math.Abs(stiffness))) ? global::System.Math.Abs(stiffness) : global::System.Math.Abs(overrideValues.Stiffness)) * 1E-06f)))
			{
				float drag = beforeParams.Drag;
				if (global::System.Math.Abs(drag - overrideValues.Drag) < ((!(((!(global::System.Math.Abs(overrideValues.Drag) > global::System.Math.Abs(drag))) ? global::System.Math.Abs(drag) : global::System.Math.Abs(overrideValues.Drag)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(overrideValues.Drag) > global::System.Math.Abs(drag))) ? global::System.Math.Abs(drag) : global::System.Math.Abs(overrideValues.Drag)) * 1E-06f)))
				{
					float wind = beforeParams.Wind;
					if (global::System.Math.Abs(wind - overrideValues.Wind) < ((!(((!(global::System.Math.Abs(overrideValues.Wind) > global::System.Math.Abs(wind))) ? global::System.Math.Abs(wind) : global::System.Math.Abs(overrideValues.Wind)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(overrideValues.Wind) > global::System.Math.Abs(wind))) ? global::System.Math.Abs(wind) : global::System.Math.Abs(overrideValues.Wind)) * 1E-06f)))
					{
						return;
					}
				}
			}
			SetSpringBoneParams(targetBones, originals, overrideValues);
			if (overrideValues.OverrideStiffness)
			{
				beforeParams.Stiffness = overrideValues.Stiffness;
			}
			if (overrideValues.OverrideDrag)
			{
				beforeParams.Drag = overrideValues.Drag;
			}
			if (overrideValues.OverrideWindInfluence)
			{
				beforeParams.Wind = overrideValues.Wind;
			}
		}

		private void SetSpringBoneParams(global::UTJ.SpringBone[] targetBones, OriginalSpringParams[] originals, SpringOverrideValues overrideValues)
		{
			if (targetBones == null || originals == null)
			{
				return;
			}
			int num = targetBones.Length;
			if (num != originals.Length || num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				global::UTJ.SpringBone springBone = targetBones[(nint)num2];
				if (!(springBone == null))
				{
					float stiffness;
					if (!overrideValues.OverrideStiffness)
					{
						if ((uint)num2 >= (uint)originals.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (springBone is null)
						{
							throw new global::System.NullReferenceException();
						}
						stiffness = originals[num3].Stiffness;
					}
					else
					{
						stiffness = overrideValues.Stiffness;
					}
					springBone.stiffnessForce = stiffness;
					if (!overrideValues.OverrideDrag)
					{
						if ((uint)num2 >= (uint)originals.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						springBone.dragForce = originals[num3].Drag;
						if (!overrideValues.OverrideWindInfluence)
						{
							goto IL_024b;
						}
						springBone.windInfluence = overrideValues.Wind;
					}
					else
					{
						springBone.dragForce = overrideValues.Drag;
						if (!overrideValues.OverrideWindInfluence)
						{
							goto IL_024b;
						}
						springBone.windInfluence = overrideValues.Wind;
					}
				}
				IL_02b3:
				if (num2 + 1L >= targetBones.Length)
				{
					break;
				}
				num2++;
				num3++;
				continue;
				IL_024b:
				if ((uint)num2 >= (uint)originals.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				springBone.windInfluence = originals[num3].Wind;
				goto IL_02b3;
			}
		}

		private void RestoreOriginalParams(global::UTJ.SpringBone[] targetBones, OriginalSpringParams[] originals)
		{
			if (targetBones == null || originals == null)
			{
				return;
			}
			int num = targetBones.Length;
			if (num != originals.Length || num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				global::UTJ.SpringBone springBone = targetBones[(nint)num2];
				if (!(springBone == null))
				{
					if ((uint)num2 >= (uint)originals.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (springBone is null)
					{
						throw new global::System.NullReferenceException();
					}
					float stiffness = originals[(nint)num2].Stiffness;
					float drag = originals[(nint)num2].Drag;
					springBone.stiffnessForce = stiffness;
					springBone.dragForce = drag;
					springBone.windInfluence = originals[(nint)num2].Wind;
				}
				if (num2 + 1L >= targetBones.Length)
				{
					break;
				}
				num2++;
			}
		}

		private global::System.Collections.Generic.HashSet<global::UTJ.SpringBone> CreateBoneHashSet(global::UTJ.SpringManager springManager)
		{
			global::System.Collections.Generic.HashSet<global::UTJ.SpringBone> hashSet = new global::System.Collections.Generic.HashSet<global::UTJ.SpringBone>();
			if (!(springManager == null))
			{
				global::UTJ.SpringBone[] springBones = springManager.springBones;
				if (springBones == null)
				{
					return hashSet;
				}
				if (springBones.Length < 1)
				{
					return hashSet;
				}
				long num = 0L;
				while (true)
				{
					global::UTJ.SpringBone springBone = springBones[(nint)num];
					if (!(springBone == null))
					{
						bool flag = hashSet.Add(springBone);
					}
					if (num + 1L >= springBones.Length)
					{
						break;
					}
					num++;
				}
				return hashSet;
			}
			return hashSet;
		}

		private void CreateHipOnlyArrays(global::UTJ.SpringManager hipSpringManager, OriginalSpringParams[] hipOriginals, global::System.Collections.Generic.HashSet<global::UTJ.SpringBone> excludeBones)
		{
			if (!(hipSpringManager == null))
			{
				if (hipSpringManager is null)
				{
					throw new global::System.NullReferenceException();
				}
				if (hipOriginals != null)
				{
					global::UTJ.SpringBone[] springBones = hipSpringManager.springBones;
					if (springBones != null)
					{
						int num = springBones.Length;
						int num2 = hipOriginals.Length;
						global::System.Collections.Generic.List<global::UTJ.SpringBone> list = new global::System.Collections.Generic.List<global::UTJ.SpringBone>((num >= num2) ? num2 : num);
						global::System.Collections.Generic.List<global::Sekai.Core.Live.OriginalSpringParams> list2 = new global::System.Collections.Generic.List<global::Sekai.Core.Live.OriginalSpringParams>((num >= num2) ? num2 : num);
						if (((num >= num2) ? num2 : num) >= 1)
						{
							long num3 = 0L;
							while (true)
							{
								global::UTJ.SpringBone springBone = springBones[(nint)num3];
								if (!(springBone == null) && !excludeBones.Contains(springBone))
								{
									list.Add(springBone);
									if ((uint)num3 >= (uint)hipOriginals.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									if (list2 == null)
									{
										throw new global::System.NullReferenceException();
									}
									list2.Add(hipOriginals[(nint)num3]);
								}
								if (((num >= num2) ? ((uint)num2) : ((uint)num)) == num3 + 1L)
								{
									break;
								}
								num3++;
							}
						}
						_hipOnlyBones = list.ToArray();
						_hipOnlyOriginals = list2.ToArray();
						return;
					}
				}
			}
			_hipOnlyBones = global::System.Array.Empty<global::UTJ.SpringBone>();
			_hipOnlyOriginals = global::System.Array.Empty<OriginalSpringParams>();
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
	}
}
