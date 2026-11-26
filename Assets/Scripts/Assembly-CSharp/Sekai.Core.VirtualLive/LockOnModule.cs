using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class LockOnModule
	{
		public struct TargetDescription
		{
			public global::Sekai.Core.CharacterModel characterModel;
		}

		private struct TargetParam
		{
			public global::System.WeakReference<global::Sekai.Core.CharacterModel> characterModel;

			public int? characterId;

			public global::Sekai.UnitType? characterUnitType;
		}

		public enum ChangeTargetType
		{
			Default,
			CameraIn,
			ReSpawn,
			CostumeSwitch
		}

		public struct CameraCheckJointSetting
		{
			public string name;

			public global::UnityEngine.Vector3 offset;
		}

		private struct CameraCheckJointParam
		{
			public global::UnityEngine.Transform transforml;

			public CameraCheckJointSetting setting;
		}

		public enum LOCK_ON_DISABLE_BIT_FLAG
		{
			LOADING = 1,
			STREAMING_PAUSE
		}

		private enum State
		{
			Idel,
			LockOn,
			LockOnCameraOut,
			LockOnModelLost,
			LockOnStageOut
		}

		public enum ClearTargetType
		{
			ModelLost,
			CharacterTap,
			CancelButton,
			StageOut,
			LockOnObject
		}

		private static readonly CameraCheckJointSetting[] CameraOutCheckJointSettingList;

		private static readonly CameraCheckJointSetting[] CameraInCheckJointSettingList;

		public static CameraCheckJointSetting[] AppendCameraOutCheckJointSettingList;

		public global::System.Action<global::Sekai.Core.VirtualLive.LockOnModule.ChangeTargetType, int, global::Sekai.UnitType> OnChangeTarget;

		public global::System.Action OnSetSameTarget;

		public global::System.Action OnSetTarget;

		public global::System.Action OnCameraOutTarget;

		public global::System.Action OnCameraInTarget;

		public global::System.Action<global::Sekai.Core.VirtualLive.LockOnModule.ClearTargetType> OnLostTarget;

		public global::System.Action OnStartLockOn;

		public global::System.Action OnEndLockOn;

		public global::System.Action OnLockOnModelUnSpawn;

		public global::System.Action<int, global::Sekai.UnitType> OnLockOnModelReSpawn;

		public global::System.Action OnForceLockOnCenter;

		public global::UnityEngine.Camera camera;

		private TargetParam targetParam;

		private global::UnityEngine.Quaternion prevRotation;

		private bool isClearTargetRequest;

		private ClearTargetType requestClearTargetType;

		private float cameraInOutChangeWaitTime;

		private float cameraInOutCheckWaitTime;

		private State state;

		private bool isCameraInWhenUnSpawn;

		public bool IsSkipVisibleCheckWhenNearToTarget;

		public float SkipVisibleCheckDistance;

		public global::System.Func<global::Sekai.Core.CharacterModel, bool> ExternalIsTargetVisible;

		public global::System.Func<global::Sekai.Core.CharacterModel, global::Sekai.Core.CharacterModel> ExternalGetAlternativeTarget;

		private global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.LockOnModule.CameraCheckJointParam> CameraOutCheckJointParamList;

		private global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.LockOnModule.CameraCheckJointParam> CameraInCheckJointParamList;

		private LOCK_ON_DISABLE_BIT_FLAG lockOnDisableBitFlag;

		public bool IsLockOnDisableFlag => lockOnDisableBitFlag != 0;

		public global::Sekai.SekaiGlobalSpotLight GlobalSpotLight { private get; set; }

		public void Update()
		{
			if (isClearTargetRequest)
			{
				if (this.state != State.Idel)
				{
					ClearTargetImpl(requestClearTargetType);
				}
				isClearTargetRequest = false;
			}
			State state = this.state;
			if ((uint)(state + -1) > 3u)
			{
				return;
			}
			float num4;
			global::Sekai.Core.CharacterModel target4;
			switch (state + -1)
			{
			case State.LockOnModelLost:
			{
				if (!targetParam.characterModel.TryGetTarget(out var target5))
				{
					break;
				}
				if (!IsStageOut(target5))
				{
					prevRotation = ((!LockOnCameraConfig.IsHeadOffset) ? target5.transform : target5.HeadJoint.transform).rotation;
					if (LockOnCameraConfig.IsReSpawnForceReLockOnOnlyPrevCameraIn && !isCameraInWhenUnSpawn)
					{
						global::System.Action<int, global::Sekai.UnitType> onLockOnModelReSpawn = OnLockOnModelReSpawn;
						this.state = State.LockOnCameraOut;
						onLockOnModelReSpawn?.Invoke(targetParam.characterId.Value, targetParam.characterUnitType.Value);
						OnCameraOutTarget?.Invoke();
					}
					else
					{
						OnChangeTarget?.Invoke(ChangeTargetType.ReSpawn, targetParam.characterId.Value, targetParam.characterUnitType.Value);
						this.state = State.LockOn;
					}
				}
				return;
			}
			case State.LockOnCameraOut:
				num4 = cameraInOutCheckWaitTime;
				if (num4 > 0f)
				{
					goto IL_0653;
				}
				return;
			case State.LockOn:
			{
				if (targetParam.characterModel.TryGetTarget(out var target2))
				{
					if (TryClearIfCharacterIdMismatch(target2))
					{
						return;
					}
					if (IsStageOut(target2))
					{
						goto IL_0b6b;
					}
					num4 = cameraInOutCheckWaitTime;
					if (num4 > 0f)
					{
						goto IL_0653;
					}
					global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.LockOnModule.CameraCheckJointParam> cameraInCheckJointParamList = CameraInCheckJointParamList;
					float cameraInCheckViewPortSizeX = LockOnCameraConfig.CameraInCheckViewPortSizeX;
					float cameraInCheckViewPortSizeY = LockOnCameraConfig.CameraInCheckViewPortSizeY;
					if (!IsTargetVisible(new global::UnityEngine.Rect(0.5f - cameraInCheckViewPortSizeX * 0.5f, 0.5f - cameraInCheckViewPortSizeY * 0.5f, cameraInCheckViewPortSizeX, cameraInCheckViewPortSizeY), cameraInCheckJointParamList))
					{
						cameraInOutChangeWaitTime = 0f;
						return;
					}
					float num5 = cameraInOutChangeWaitTime;
					float deltaTime3 = global::UnityEngine.Time.deltaTime;
					cameraInOutChangeWaitTime = num5 + deltaTime3;
					if (!(num5 + deltaTime3 >= LockOnCameraConfig.CameraInWaitTime))
					{
						return;
					}
					if (!targetParam.characterModel.TryGetTarget(out var target3))
					{
						break;
					}
					global::UnityEngine.Quaternion rotation = ((!LockOnCameraConfig.IsHeadOffset) ? target3.transform : target3.HeadJoint.transform).rotation;
					global::System.Action<global::Sekai.Core.VirtualLive.LockOnModule.ChangeTargetType, int, global::Sekai.UnitType> onChangeTarget = OnChangeTarget;
					prevRotation = rotation;
					onChangeTarget?.Invoke(ChangeTargetType.CameraIn, targetParam.characterId.Value, targetParam.characterUnitType.Value);
					OnCameraInTarget?.Invoke();
					this.state = State.LockOn;
					cameraInOutCheckWaitTime = LockOnCameraConfig.StartInterpolationTime + LockOnCameraConfig.CameraOutInterval;
					cameraInOutChangeWaitTime = 0f;
					return;
				}
				if (this.state != State.Idel)
				{
					ClearTargetImpl(ClearTargetType.ModelLost);
				}
				targetParam.characterModel = null;
				this.state = State.Idel;
				return;
			}
			default:
				{
					if (!targetParam.characterModel.TryGetTarget(out var target))
					{
						break;
					}
					if (TryClearIfCharacterIdMismatch(target))
					{
						return;
					}
					if (IsStageOut(target))
					{
						goto IL_0b6b;
					}
					if (LockOnCameraConfig.IsCameraOutReLockOn)
					{
						float num = cameraInOutCheckWaitTime;
						if (num > 0f)
						{
							cameraInOutCheckWaitTime = num - global::UnityEngine.Time.deltaTime;
						}
						else
						{
							float cameraOutCheckViewPortSizeX = LockOnCameraConfig.CameraOutCheckViewPortSizeX;
							float cameraOutCheckViewPortSizeY = LockOnCameraConfig.CameraOutCheckViewPortSizeY;
							if (IsTargetVisible(list: CameraOutCheckJointParamList, rect: new global::UnityEngine.Rect(0.5f - cameraOutCheckViewPortSizeX * 0.5f, 0.5f - cameraOutCheckViewPortSizeY * 0.5f, cameraOutCheckViewPortSizeX, cameraOutCheckViewPortSizeY)))
							{
								goto IL_0a61;
							}
							float num2 = cameraInOutChangeWaitTime;
							float deltaTime = global::UnityEngine.Time.deltaTime;
							cameraInOutChangeWaitTime = num2 + deltaTime;
							if (num2 + deltaTime >= LockOnCameraConfig.CameraOutWaitTime)
							{
								global::System.Action onCameraOutTarget = OnCameraOutTarget;
								this.state = State.LockOnCameraOut;
								onCameraOutTarget?.Invoke();
								OnLostTarget?.Invoke(ClearTargetType.ModelLost);
								cameraInOutCheckWaitTime = LockOnCameraConfig.EndInterpolationTimeLost + LockOnCameraConfig.CameraOutReLockOnInterval;
								cameraInOutChangeWaitTime = 0f;
								return;
							}
						}
					}
					else
					{
						float cameraOutCheckViewPortSizeX2 = LockOnCameraConfig.CameraOutCheckViewPortSizeX;
						float cameraOutCheckViewPortSizeY2 = LockOnCameraConfig.CameraOutCheckViewPortSizeY;
						if (IsTargetVisible(list: CameraOutCheckJointParamList, rect: new global::UnityEngine.Rect(0.5f - cameraOutCheckViewPortSizeX2 * 0.5f, 0.5f - cameraOutCheckViewPortSizeY2 * 0.5f, cameraOutCheckViewPortSizeX2, cameraOutCheckViewPortSizeY2)))
						{
							goto IL_0a61;
						}
						float num3 = cameraInOutChangeWaitTime;
						float deltaTime2 = global::UnityEngine.Time.deltaTime;
						cameraInOutChangeWaitTime = num3 + deltaTime2;
						if (num3 + deltaTime2 >= LockOnCameraConfig.CameraOutWaitTime)
						{
							if (this.state == State.Idel)
							{
								cameraInOutChangeWaitTime = 0f;
								return;
							}
							ClearTargetImpl(ClearTargetType.ModelLost);
							cameraInOutChangeWaitTime = 0f;
							return;
						}
					}
					goto IL_0a72;
				}
				IL_0a61:
				cameraInOutChangeWaitTime = 0f;
				goto IL_0a72;
				IL_0653:
				cameraInOutCheckWaitTime = num4 - global::UnityEngine.Time.deltaTime;
				return;
				IL_0a72:
				if (!targetParam.characterModel.TryGetTarget(out target4))
				{
					break;
				}
				prevRotation = global::UnityEngine.Quaternion.Slerp(prevRotation, ((!LockOnCameraConfig.IsHeadOffset) ? target4.transform : target4.HeadJoint.transform).rotation, LockOnCameraConfig.TargetRotationDelay);
				return;
				IL_0b6b:
				if (this.state != State.Idel)
				{
					ClearTargetImpl(ClearTargetType.StageOut);
				}
				return;
			}
			if (this.state != State.Idel)
			{
				ClearTargetImpl(ClearTargetType.ModelLost);
			}
		}

		public void SetTarget(TargetDescription desc)
		{
			if (!(desc.characterModel == null))
			{
				if (state == State.Idel)
				{
					OnStartLockOn?.Invoke();
				}
				global::System.WeakReference<global::Sekai.Core.CharacterModel> characterModel = targetParam.characterModel;
				if (characterModel != null && characterModel.TryGetTarget(out var target) && target == desc.characterModel)
				{
					OnSetSameTarget?.Invoke();
				}
				else
				{
					SetupNewTarget(desc);
					OnChangeTarget?.Invoke(ChangeTargetType.Default, targetParam.characterId.Value, targetParam.characterUnitType.Value);
				}
				state = State.LockOn;
			}
		}

		private void SetupNewTarget(TargetDescription desc)
		{
			global::System.WeakReference<global::Sekai.Core.CharacterModel> characterModel = new global::System.WeakReference<global::Sekai.Core.CharacterModel>(desc.characterModel);
			targetParam.characterModel = characterModel;
			int characterDataId = desc.characterModel.CharacterDataId;
			int? num = null;
			num = characterDataId;
			targetParam.characterId = num;
			global::Sekai.UnitType unitType = desc.characterModel.UnitType;
			global::Sekai.UnitType? unitType2 = null;
			unitType2 = unitType;
			targetParam.characterUnitType = unitType2;
			CameraInCheckJointParamList = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.LockOnModule.CameraCheckJointParam>();
			CameraOutCheckJointParamList = new global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.LockOnModule.CameraCheckJointParam>();
			global::UnityEngine.SkinnedMeshRenderer bodyRenderer = desc.characterModel.BodyRenderer;
			if ((bool)bodyRenderer)
			{
				CameraCheckJointSetting[] cameraOutCheckJointSettingList = CameraOutCheckJointSettingList;
				if (cameraOutCheckJointSettingList.Length >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						if ((uint)num2 >= (uint)cameraOutCheckJointSettingList.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						CameraCheckJointSetting setting = cameraOutCheckJointSettingList[(nint)num2];
						global::UnityEngine.Transform transform = global::System.Array.Find(bodyRenderer.bones, (global::UnityEngine.Transform p) => p.name == setting.name);
						if (transform != null)
						{
							global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.LockOnModule.CameraCheckJointParam> cameraOutCheckJointParamList = CameraOutCheckJointParamList;
							CameraCheckJointSetting cameraCheckJointSetting = setting;
							cameraOutCheckJointParamList.Add(new CameraCheckJointParam
							{
								transforml = transform,
								setting = 
								{
									name = cameraCheckJointSetting.name,
									offset = 
									{
										x = cameraCheckJointSetting.offset.x,
										y = cameraCheckJointSetting.offset.y,
										z = cameraCheckJointSetting.offset.z
									}
								}
							});
						}
						if (num2 + 1L >= cameraOutCheckJointSettingList.Length)
						{
							break;
						}
						num2++;
					}
				}
				if (AppendCameraOutCheckJointSettingList != null)
				{
					CameraCheckJointSetting[] appendCameraOutCheckJointSettingList = AppendCameraOutCheckJointSettingList;
					if (appendCameraOutCheckJointSettingList.Length >= 1)
					{
						long num3 = 0L;
						while (true)
						{
							if ((uint)num3 >= (uint)appendCameraOutCheckJointSettingList.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							CameraCheckJointSetting setting2 = appendCameraOutCheckJointSettingList[(nint)num3];
							global::UnityEngine.Transform transform2 = global::System.Array.Find(bodyRenderer.bones, (global::UnityEngine.Transform p) => p.name == setting2.name);
							if (transform2 != null)
							{
								global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.LockOnModule.CameraCheckJointParam> cameraOutCheckJointParamList2 = CameraOutCheckJointParamList;
								CameraCheckJointSetting cameraCheckJointSetting2 = setting2;
								cameraOutCheckJointParamList2.Add(new CameraCheckJointParam
								{
									transforml = transform2,
									setting = 
									{
										name = cameraCheckJointSetting2.name,
										offset = 
										{
											x = cameraCheckJointSetting2.offset.x,
											y = cameraCheckJointSetting2.offset.y,
											z = cameraCheckJointSetting2.offset.z
										}
									}
								});
							}
							if (num3 + 1L >= appendCameraOutCheckJointSettingList.Length)
							{
								break;
							}
							num3++;
						}
					}
				}
				CameraCheckJointSetting[] cameraInCheckJointSettingList = CameraInCheckJointSettingList;
				if (cameraInCheckJointSettingList.Length >= 1)
				{
					long num4 = 0L;
					while (true)
					{
						if ((uint)num4 >= (uint)cameraInCheckJointSettingList.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						CameraCheckJointSetting setting3 = cameraInCheckJointSettingList[(nint)num4];
						global::UnityEngine.Transform transform3 = global::System.Array.Find(bodyRenderer.bones, (global::UnityEngine.Transform p) => p.name == setting3.name);
						if (transform3 != null)
						{
							global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.LockOnModule.CameraCheckJointParam> cameraInCheckJointParamList = CameraInCheckJointParamList;
							CameraCheckJointSetting cameraCheckJointSetting3 = setting3;
							cameraInCheckJointParamList.Add(new CameraCheckJointParam
							{
								transforml = transform3,
								setting = 
								{
									name = cameraCheckJointSetting3.name,
									offset = 
									{
										x = cameraCheckJointSetting3.offset.x,
										y = cameraCheckJointSetting3.offset.y,
										z = cameraCheckJointSetting3.offset.z
									}
								}
							});
						}
						if (num4 + 1L >= cameraInCheckJointSettingList.Length)
						{
							break;
						}
						num4++;
					}
				}
			}
			prevRotation = ((!LockOnCameraConfig.IsHeadOffset) ? desc.characterModel.transform : desc.characterModel.HeadJoint.transform).rotation;
			cameraInOutChangeWaitTime = 0f;
			cameraInOutCheckWaitTime = LockOnCameraConfig.StartInterpolationTime + LockOnCameraConfig.CameraOutInterval;
		}

		private bool TryClearIfCharacterIdMismatch(global::Sekai.Core.CharacterModel model)
		{
			if (((int?)targetParam.characterId).HasValue)
			{
				if (model.CharacterDataId == targetParam.characterId.Value)
				{
					return false;
				}
				if (state != State.Idel)
				{
					ClearTargetImpl(ClearTargetType.ModelLost);
				}
				return true;
			}
			return false;
		}

		public bool ClearTarget(ClearTargetType type)
		{
			State state = this.state;
			if (state != State.Idel)
			{
				ClearTargetImpl(type);
			}
			return state != State.Idel;
		}

		public bool TryClearTarget(global::Sekai.Core.CharacterModel characterModel, ClearTargetType type)
		{
			global::System.WeakReference<global::Sekai.Core.CharacterModel> characterModel2 = targetParam.characterModel;
			if (characterModel2 == null)
			{
				return false;
			}
			if (characterModel2.TryGetTarget(out var target))
			{
				if (!(target == characterModel))
				{
					return false;
				}
				ClearTargetImpl(type);
				return true;
			}
			return false;
		}

		private void ClearTargetImpl(ClearTargetType type)
		{
			switch (type)
			{
			case ClearTargetType.StageOut:
			{
				State state2 = this.state;
				if ((uint)(state2 + -1) <= 1u)
				{
					isCameraInWhenUnSpawn = state2 == State.LockOn;
					float endInterpolationTimeLost2 = LockOnCameraConfig.EndInterpolationTimeLost;
					float cameraOutReLockOnInterval2 = LockOnCameraConfig.CameraOutReLockOnInterval;
					global::System.Action<global::Sekai.Core.VirtualLive.LockOnModule.ClearTargetType> onLostTarget2 = OnLostTarget;
					cameraInOutChangeWaitTime = 0f;
					cameraInOutCheckWaitTime = endInterpolationTimeLost2 + cameraOutReLockOnInterval2;
					onLostTarget2?.Invoke(ClearTargetType.ModelLost);
					OnLockOnModelUnSpawn?.Invoke();
					this.state = State.LockOnStageOut;
				}
				break;
			}
			default:
				OnEndLockOn?.Invoke();
				targetParam = default;
				OnLostTarget?.Invoke(type);
				isCameraInWhenUnSpawn = false;
				this.state = State.Idel;
				break;
			case ClearTargetType.ModelLost:
			{
				State state = this.state;
				switch (state)
				{
				case State.LockOnModelLost:
					break;
				case State.LockOnStageOut:
					targetParam.characterModel = null;
					this.state = State.LockOnModelLost;
					break;
				default:
				{
					isCameraInWhenUnSpawn = state == State.LockOn;
					float endInterpolationTimeLost = LockOnCameraConfig.EndInterpolationTimeLost;
					float cameraOutReLockOnInterval = LockOnCameraConfig.CameraOutReLockOnInterval;
					targetParam.characterModel = null;
					cameraInOutChangeWaitTime = 0f;
					cameraInOutCheckWaitTime = endInterpolationTimeLost + cameraOutReLockOnInterval;
					global::System.Action<global::Sekai.Core.VirtualLive.LockOnModule.ClearTargetType> onLostTarget = OnLostTarget;
					this.state = State.LockOnModelLost;
					onLostTarget?.Invoke(ClearTargetType.ModelLost);
					OnLockOnModelUnSpawn?.Invoke();
					break;
				}
				}
				break;
			}
			}
		}

		public bool GetTargetPosition(float zoomRate, out global::UnityEngine.Vector3 pos)
		{
			global::System.WeakReference<global::Sekai.Core.CharacterModel> characterModel = targetParam.characterModel;
			float x;
			float y;
			float z;
			bool result;
			if (characterModel != null)
			{
				if (!characterModel.TryGetTarget(out var target))
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
					result = false;
				}
				else
				{
					float x2 = LockOnCameraConfig.CameraTargetOffsetNear.x;
					float y2 = LockOnCameraConfig.CameraTargetOffsetNear.y;
					float z2 = LockOnCameraConfig.CameraTargetOffsetNear.z;
					float x3 = LockOnCameraConfig.CameraTargetOffsetFar.x;
					float y3 = LockOnCameraConfig.CameraTargetOffsetFar.y;
					float z3 = LockOnCameraConfig.CameraTargetOffsetFar.z;
					if (LockOnCameraConfig.IsHeadOffset && LockOnCameraConfig.IsHeadOffsetYOff)
					{
						global::UnityEngine.Vector3 vector = prevRotation * new global::UnityEngine.Vector3
						{
							x = x2 + (x3 - x2) * zoomRate,
							z = z2 + (z3 - z2) * zoomRate
						};
						global::UnityEngine.Vector3 position = target.HeadJoint.transform.position;
						float num = vector.x + position.x;
						float num2 = y2 + (y3 - y2) * zoomRate + position.y;
						float num3 = vector.z + position.z;
						result = true;
						z = num3;
						y = num2;
						x = num;
					}
					else
					{
						global::UnityEngine.Vector3 vector2 = prevRotation * new global::UnityEngine.Vector3
						{
							x = x2 + (x3 - x2) * zoomRate,
							y = y2 + (y3 - y2) * zoomRate,
							z = z2 + (z3 - z2) * zoomRate
						};
						global::UnityEngine.Vector3 position2 = target.HeadJoint.transform.position;
						float num4 = vector2.x + position2.x;
						float num5 = vector2.y + position2.y;
						float num6 = vector2.z + position2.z;
						result = true;
						z = num6;
						y = num5;
						x = num4;
					}
				}
			}
			else
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
				result = false;
			}
			pos = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
			return result;
		}

		public bool HasTarget()
		{
			global::System.WeakReference<global::Sekai.Core.CharacterModel> characterModel = targetParam.characterModel;
			if (characterModel != null)
			{
				if (!characterModel.TryGetTarget(out var _))
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public void RequestClearTarget(ClearTargetType type)
		{
			isClearTargetRequest = true;
			requestClearTargetType = type;
		}

		private bool IsTargetVisible(global::UnityEngine.Rect rect, global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.LockOnModule.CameraCheckJointParam> list)
		{
			if (ExternalIsTargetVisible != null && targetParam.characterModel.TryGetTarget(out var target) && !ExternalIsTargetVisible(target))
			{
				return TrySwitchToAlternativeTarget(target);
			}
			bool flag = camera == null;
			if (list == null)
			{
				return true;
			}
			if (flag)
			{
				return true;
			}
			if (targetParam.characterModel.TryGetTarget(out var target2))
			{
				global::UnityEngine.Vector3 position = target2.Hip.transform.position;
				global::UnityEngine.Vector3 position2 = camera.transform.position;
				if (IsSkipVisibleCheckWhenNearToTarget)
				{
					float skipVisibleCheckDistance = SkipVisibleCheckDistance;
					if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) < skipVisibleCheckDistance)
					{
						return true;
					}
				}
				float num3;
				float num4;
				float num5;
				if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 1E-05f)
				{
					float num = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					float num2 = (position.y - position2.y) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					num3 = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					num4 = num2;
					num5 = num;
				}
				else
				{
					num5 = global::UnityEngine.Vector3.zero.x;
					num4 = global::UnityEngine.Vector3.zero.y;
					num3 = global::UnityEngine.Vector3.zero.z;
				}
				if (num5 * num5 + num4 * num4 + num3 * num3 == 0f)
				{
					return false;
				}
				global::UnityEngine.Vector3 forward = camera.transform.forward;
				if (num3 * forward.z + (num5 * forward.x + num4 * forward.y) < 0f)
				{
					return false;
				}
				global::System.Collections.Generic.List<global::Sekai.Core.VirtualLive.LockOnModule.CameraCheckJointParam>.Enumerator enumerator = list.GetEnumerator();
				bool flag2;
				int num6;
				while (true)
				{
					global::UnityEngine.Vector3 vector2;
					try
					{
						flag2 = enumerator.MoveNext();
						if (flag2)
						{
							global::UnityEngine.Vector3 position3 = enumerator.Current.transforml.position;
							global::UnityEngine.Vector3 vector = enumerator.Current.transforml.rotation * enumerator.Current.setting.offset;
							vector2 = camera.WorldToViewportPoint(new global::UnityEngine.Vector3
							{
								x = position3.x + vector.x,
								y = position3.y + vector.y,
								z = position3.z + vector.z
							});
							goto IL_0735;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							flag2 = false;
							num6 = 0;
							break;
						}
						throw;
					}
					num6 = 12;
					IL_0803:
					enumerator.Dispose();
					break;
					IL_0735:
					if (!(vector2.y < rect.y + rect.height) || !(vector2.y >= rect.y) || !(vector2.x >= rect.x) || !(vector2.x < rect.x + rect.width))
					{
						continue;
					}
					num6 = 11;
					goto IL_0803;
				}
				return flag2 && num6 == 11;
			}
			return false;
		}

		private bool TrySwitchToAlternativeTarget(global::Sekai.Core.CharacterModel currentModel)
		{
			global::System.Func<global::Sekai.Core.CharacterModel, global::Sekai.Core.CharacterModel> externalGetAlternativeTarget = ExternalGetAlternativeTarget;
			if (externalGetAlternativeTarget != null)
			{
				global::Sekai.Core.CharacterModel characterModel = externalGetAlternativeTarget(currentModel);
				if (characterModel == null)
				{
					return false;
				}
				if (characterModel == currentModel)
				{
					return false;
				}
				int characterDataId = characterModel.CharacterDataId;
				int characterDataId2 = currentModel.CharacterDataId;
				State state = this.state;
				global::UnityEngine.Quaternion quaternion = prevRotation;
				float num = cameraInOutChangeWaitTime;
				float num2 = cameraInOutCheckWaitTime;
				SetupNewTarget(new TargetDescription
				{
					characterModel = characterModel
				});
				if (state == State.LockOn && characterDataId == characterDataId2)
				{
					prevRotation = quaternion;
				}
				if (state == State.LockOnCameraOut)
				{
					cameraInOutChangeWaitTime = num;
					cameraInOutCheckWaitTime = num2;
				}
				else
				{
					global::System.Action<global::Sekai.Core.VirtualLive.LockOnModule.ChangeTargetType, int, global::Sekai.UnitType> onChangeTarget = OnChangeTarget;
					if (onChangeTarget != null)
					{
						onChangeTarget(arg2: targetParam.characterId.Value, arg3: targetParam.characterUnitType.Value, arg1: (state == State.LockOn && characterDataId == characterDataId2) ? ChangeTargetType.CostumeSwitch : ChangeTargetType.ReSpawn);
					}
				}
				return true;
			}
			return false;
		}

		public bool CheckAndSwapTargetIfSameCharacter(TargetDescription desc)
		{
			if (state == State.LockOnModelLost)
			{
				if (!IsSameCharacter(desc.characterModel))
				{
					return false;
				}
				if (IsStageOut(desc.characterModel))
				{
					SetupNewTarget(desc);
					state = State.LockOnStageOut;
					return true;
				}
				if (LockOnCameraConfig.IsReSpawnForceReLockOnOnlyPrevCameraIn && !isCameraInWhenUnSpawn)
				{
					SetupNewTarget(desc);
					global::System.Action<int, global::Sekai.UnitType> onLockOnModelReSpawn = OnLockOnModelReSpawn;
					state = State.LockOnCameraOut;
					onLockOnModelReSpawn?.Invoke(targetParam.characterId.Value, targetParam.characterUnitType.Value);
					global::System.Action onCameraOutTarget = OnCameraOutTarget;
					if (onCameraOutTarget == null)
					{
						return true;
					}
					onCameraOutTarget();
					return true;
				}
				SetupNewTarget(desc);
				OnChangeTarget?.Invoke(ChangeTargetType.ReSpawn, targetParam.characterId.Value, targetParam.characterUnitType.Value);
				state = State.LockOn;
				return true;
			}
			return false;
		}

		private bool IsSameCharacter(global::Sekai.Core.CharacterModel characterModel)
		{
			if (((int?)targetParam.characterId).HasValue)
			{
				return targetParam.characterId.Value == characterModel.CharacterDataId;
			}
			return false;
		}

		public bool IsTargeting(global::Sekai.Core.CharacterModel characterModel)
		{
			if (!(characterModel == null))
			{
				global::System.WeakReference<global::Sekai.Core.CharacterModel> characterModel2 = targetParam.characterModel;
				if (characterModel2 == null)
				{
					return false;
				}
				if (!characterModel2.TryGetTarget(out var target))
				{
					return false;
				}
				return target == characterModel;
			}
			return false;
		}

		public bool IsLockOnMode()
		{
			return state != State.Idel;
		}

		public bool IsStageOut(global::Sekai.Core.CharacterModel characterModel)
		{
			if (lockOnDisableBitFlag != 0)
			{
				return true;
			}
			if (GlobalSpotLight == null)
			{
				return false;
			}
			return !GlobalSpotLight.CheckInsideOnHorizontal(characterModel.gameObject.transform.position);
		}

		public bool ForceLockOnCenter()
		{
			if ((uint)(state + -1) <= 1u)
			{
				if (!targetParam.characterModel.TryGetTarget(out var target))
				{
					return false;
				}
				state = State.LockOn;
				prevRotation = ((!LockOnCameraConfig.IsHeadOffset) ? target.transform : target.HeadJoint.transform).rotation;
				cameraInOutChangeWaitTime = 0f;
				float startInterpolationTime = LockOnCameraConfig.StartInterpolationTime;
				float cameraOutInterval = LockOnCameraConfig.CameraOutInterval;
				global::System.Action onForceLockOnCenter = OnForceLockOnCenter;
				cameraInOutCheckWaitTime = startInterpolationTime + cameraOutInterval;
				onForceLockOnCenter?.Invoke();
				return true;
			}
			return false;
		}

		public void SetLockOnDisableFlag(LOCK_ON_DISABLE_BIT_FLAG type, bool flag)
		{
			LOCK_ON_DISABLE_BIT_FLAG lOCK_ON_DISABLE_BIT_FLAG = lockOnDisableBitFlag;
			lockOnDisableBitFlag = ((!flag) ? (lOCK_ON_DISABLE_BIT_FLAG & ~type) : (lOCK_ON_DISABLE_BIT_FLAG | type));
		}

		public LockOnModule()
		{
			global::UnityEngine.Quaternion identity = global::UnityEngine.Quaternion.identity;
			SkipVisibleCheckDistance = 5f;
			prevRotation = identity;
		}

		static LockOnModule()
		{
			CameraCheckJointSetting[] array = new CameraCheckJointSetting[6];
			if (array.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = new CameraCheckJointSetting
			{
				name = "Right_Toe"
			};
			if (1u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new CameraCheckJointSetting
			{
				name = "Left_Toe"
			};
			if (2u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[2] = new CameraCheckJointSetting
			{
				name = "Hip"
			};
			if (3u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new CameraCheckJointSetting
			{
				name = "Head",
				offset = 
				{
					y = 0.4f
				}
			};
			if (4u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[4] = new CameraCheckJointSetting
			{
				name = "Right_Wrist"
			};
			if (5u >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[5] = new CameraCheckJointSetting
			{
				name = "Left_Wrist"
			};
			CameraOutCheckJointSettingList = array;
			CameraCheckJointSetting[] array2 = new CameraCheckJointSetting[2];
			if (array2.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[0] = new CameraCheckJointSetting
			{
				name = "Head",
				offset = 
				{
					y = 0.4f
				}
			};
			if (1u >= (uint)array2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array2[1] = new CameraCheckJointSetting
			{
				name = "Chest"
			};
			CameraInCheckJointSettingList = array2;
			AppendCameraOutCheckJointSettingList = null;
		}
	}
}
