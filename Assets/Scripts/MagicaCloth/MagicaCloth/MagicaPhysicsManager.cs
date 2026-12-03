using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.LowLevel;

namespace MagicaCloth
{
	[global::UnityEngine.HelpURLAttribute("https://magicasoft.jp/magica-cloth-physics-manager/")]
	public class MagicaPhysicsManager : CreateSingleton<MagicaPhysicsManager>
	{
		[global::UnityEngine.SerializeField]
		private UpdateTimeManager updateTime = new UpdateTimeManager();

		private PhysicsManagerParticleData particle = new PhysicsManagerParticleData();

		private PhysicsManagerBoneData bone = new PhysicsManagerBoneData();

		private PhysicsManagerMeshData mesh = new PhysicsManagerMeshData();

		private PhysicsManagerTeamData team = new PhysicsManagerTeamData();

		private PhysicsManagerWindData wind = new PhysicsManagerWindData();

		private PhysicsManagerComponent component = new PhysicsManagerComponent();

		private PhysicsManagerCompute compute = new PhysicsManagerCompute();

		public PhysicsManagerPreUpdateEvent OnPreUpdate = new PhysicsManagerPreUpdateEvent();

		public PhysicsManagerPostUpdateEvent OnPostUpdate = new PhysicsManagerPostUpdateEvent();

		private bool useDelay;

		private bool updatePlayerLoop;

		private bool isActive = true;

		public UpdateTimeManager.UpdateCount UpdatePerSeccond
		{
			get
			{
				return (UpdateTimeManager.UpdateCount)updateTime.UpdatePerSecond;
			}
			set
			{
				updateTime.SetUpdatePerSecond(value);
			}
		}

		public UpdateTimeManager.UpdateMode UpdateMode
		{
			get
			{
				return updateTime.GetUpdateMode();
			}
			set
			{
				updateTime.SetUpdateMode(value);
			}
		}

		public float FuturePredictionRate
		{
			get
			{
				return updateTime.FuturePredictionRate;
			}
			set
			{
				updateTime.FuturePredictionRate = value;
			}
		}

		public UpdateTimeManager UpdateTime => updateTime;

		public PhysicsManagerParticleData Particle
		{
			get
			{
				particle.SetParent(this);
				return particle;
			}
		}

		public PhysicsManagerBoneData Bone
		{
			get
			{
				bone.SetParent(this);
				return bone;
			}
		}

		public PhysicsManagerMeshData Mesh
		{
			get
			{
				mesh.SetParent(this);
				return mesh;
			}
		}

		public PhysicsManagerTeamData Team
		{
			get
			{
				team.SetParent(this);
				return team;
			}
		}

		public PhysicsManagerWindData Wind
		{
			get
			{
				wind.SetParent(this);
				return wind;
			}
		}

		public PhysicsManagerComponent Component
		{
			get
			{
				component.SetParent(this);
				return component;
			}
		}

		public PhysicsManagerCompute Compute
		{
			get
			{
				compute.SetParent(this);
				return compute;
			}
		}

		public bool IsDelay => useDelay;

		public bool IsActive
		{
			get
			{
				return isActive;
			}
			set
			{
				enabled = value;
			}
		}

		public void SetGlobalTimeScale(float timeScale)
		{
			UpdateTimeManager updateTimeManager = updateTime;
			float timeScale2;
			if (!(timeScale < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(timeScale);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				timeScale2 = ((timeScale == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(timeScale < num)) ? num : timeScale))))));
			}
			else
			{
				timeScale2 = 0f;
			}
			updateTimeManager.TimeScale = timeScale2;
		}

		public float GetGlobalTimeScale()
		{
			return updateTime.TimeScale;
		}

		protected override void Awake()
		{
			base.Awake();
		}

		protected override void InitSingleton()
		{
			Component.Create();
			Particle.Create();
			Bone.Create();
			Mesh.Create();
			Team.Create();
			Wind.Create();
			Compute.Create();
		}

		protected override void DuplicateDetection(MagicaPhysicsManager duplicate)
		{
			UpdateTimeManager updateTimeManager = duplicate.updateTime;
			UpdateTimeManager updateTimeManager2 = updateTime;
			if (updateTimeManager2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			UpdateTimeManager.UpdateCount updatePerSecond = (UpdateTimeManager.UpdateCount)updateTimeManager.UpdatePerSecond;
			UpdateTimeManager.UpdateMode updateMode = updateTimeManager.GetUpdateMode();
			updateTimeManager2.SetUpdatePerSecond(updatePerSecond);
			updateTimeManager2.SetUpdateMode(updateMode);
			updateTimeManager2.FuturePredictionRate = updateTimeManager.FuturePredictionRate;
		}

		public void ForceRefresh()
		{
			Component.UpdateComponentStatus();
		}

		protected void OnEnable()
		{
			if (!isActive)
			{
				isActive = true;
				Component.UpdateComponentStatus();
			}
		}

		protected void OnDisable()
		{
			if (isActive)
			{
				isActive = false;
				Component.UpdateComponentStatus();
			}
		}

		private void Update()
		{
			if (!updatePlayerLoop)
			{
				InitCustomGameLoop();
				updatePlayerLoop = true;
			}
		}

		private void FixedUpdate()
		{
			if (isActive)
			{
				updateTime.AddFixedUpdateCount();
			}
		}

		protected override void OnDestroy()
		{
			Compute.Dispose();
			Wind.Dispose();
			Team.Dispose();
			Mesh.Dispose();
			Bone.Dispose();
			Particle.Dispose();
			Component.Dispose();
			base.OnDestroy();
		}

		private void AfterEarlyUpdate()
		{
			Team.EarlyUpdateTeamAlways();
		}

		private void AfterFixedUpdate()
		{
			if (Team.ActiveTeamCount >= 1 && Team.PhysicsUpdateCount >= 1)
			{
				Compute.InitJob();
				Compute.UpdateRestoreBone(PhysicsTeam.TeamUpdateMode.UnityPhysics);
				Compute.CompleteJob();
			}
		}

		private void AfterUpdate()
		{
			if (Team.ActiveTeamCount >= 1 && Team.NormalUpdateCount >= 1)
			{
				Compute.InitJob();
				Compute.UpdateRestoreBone(PhysicsTeam.TeamUpdateMode.Normal);
				Compute.CompleteJob();
			}
		}

		private void BeforeLateUpdate()
		{
			if (updateTime.GetUpdateLocation() == UpdateTimeManager.UpdateLocation.BeforeLateUpdate)
			{
				DefaultUpdate();
			}
		}

		private void AfterLateUpdate()
		{
			if (updateTime.GetUpdateLocation() == UpdateTimeManager.UpdateLocation.AfterLateUpdate)
			{
				DefaultUpdate();
			}
		}

		private void DefaultUpdate()
		{
			UpdateTimeManager updateTimeManager = updateTime;
			if (useDelay != updateTimeManager.IsDelay)
			{
				if (!useDelay)
				{
					Compute.UpdateSwapBuffer();
					Compute.UpdateSyncBuffer();
				}
				useDelay = updateTime.IsDelay;
			}
			Component.DataUpdateParticleComponent();
			if (!useDelay)
			{
				OnPreUpdate.Invoke();
				Compute.UpdateTeamAlways();
				Compute.InitJob();
				Compute.UpdateReadBone();
				Compute.UpdateStartSimulation(updateTime);
				Compute.UpdateWriteBone();
				Compute.MeshCalculation();
				Compute.UpdateCompleteSimulation();
				Compute.NormalWritingMesh();
				OnPostUpdate.Invoke();
			}
		}

		private void PostLateUpdate()
		{
			if (useDelay)
			{
				OnPreUpdate.Invoke();
				Compute.UpdateTeamAlways();
				Compute.InitJob();
				Compute.UpdateReadWriteBone();
				Compute.UpdateStartSimulation(updateTime);
				Compute.ScheduleJob();
				Compute.MeshCalculation();
				Compute.NormalWritingMesh();
			}
		}

		private void AfterRendering()
		{
			if (useDelay)
			{
				Compute.UpdateCompleteSimulation();
				Compute.UpdateSwapBuffer();
				Compute.UpdateSyncBuffer();
				OnPostUpdate.Invoke();
			}
			updateTime.ResetFixedUpdateCount();
		}

		[global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Init()
		{
			CreateSingleton<MagicaPhysicsManager>.InitMember();
		}

		[global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute]
		public static void InitCustomGameLoop()
		{
			global::UnityEngine.LowLevel.PlayerLoopSystem playerLoop = global::UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop();
			if (!CheckRegist(ref playerLoop))
			{
				SetCustomGameLoop(ref playerLoop);
				global::UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(playerLoop);
			}
		}

		public static void SetCustomGameLoop(ref global::UnityEngine.LowLevel.PlayerLoopSystem playerLoop)
		{
			global::System.Type typeFromHandle = typeof(MagicaPhysicsManager);
			global::UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction updateDelegate = () =>
			{
				if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.AfterEarlyUpdate();
				}
			};
			global::System.Type typeFromHandle2 = typeof(MagicaPhysicsManager);
			global::UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction updateDelegate2 = () =>
			{
				if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.AfterFixedUpdate();
				}
			};
			global::System.Type typeFromHandle3 = typeof(MagicaPhysicsManager);
			global::UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction updateDelegate3 = () =>
			{
				if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.AfterUpdate();
				}
			};
			global::System.Type typeFromHandle4 = typeof(MagicaPhysicsManager);
			global::UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction updateDelegate4 = () =>
			{
				if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.BeforeLateUpdate();
				}
			};
			global::System.Type typeFromHandle5 = typeof(MagicaPhysicsManager);
			global::UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction updateDelegate5 = () =>
			{
				if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.AfterLateUpdate();
				}
			};
			global::System.Type typeFromHandle6 = typeof(MagicaPhysicsManager);
			global::UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction updateDelegate6 = () =>
			{
				if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.PostLateUpdate();
				}
			};
			global::System.Type typeFromHandle7 = typeof(MagicaPhysicsManager);
			global::UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction updateDelegate7 = () =>
			{
				if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.AfterRendering();
				}
			};
			int num = global::System.Array.FindIndex(playerLoop.subSystemList, (global::UnityEngine.LowLevel.PlayerLoopSystem s) => s.type.Name == "EarlyUpdate");
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList = playerLoop.subSystemList;
			if ((uint)num >= (uint)subSystemList.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::System.Type type = subSystemList[num].type;
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList2 = subSystemList[num].subSystemList;
			global::UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction updateDelegate8 = subSystemList[num].updateDelegate;
			global::System.IntPtr updateFunction = subSystemList[num].updateFunction;
			global::System.IntPtr loopConditionFunction = subSystemList[num].loopConditionFunction;
			global::System.Collections.Generic.List<global::UnityEngine.LowLevel.PlayerLoopSystem> list = new global::System.Collections.Generic.List<global::UnityEngine.LowLevel.PlayerLoopSystem>(subSystemList2);
			list.Add(new global::UnityEngine.LowLevel.PlayerLoopSystem
			{
				type = typeFromHandle,
				updateDelegate = updateDelegate
			});
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList3 = list.ToArray();
			playerLoop.subSystemList[num] = new global::UnityEngine.LowLevel.PlayerLoopSystem
			{
				type = type,
				subSystemList = subSystemList3,
				updateDelegate = updateDelegate8,
				updateFunction = updateFunction,
				loopConditionFunction = loopConditionFunction
			};
			int num2 = global::System.Array.FindIndex(playerLoop.subSystemList, (global::UnityEngine.LowLevel.PlayerLoopSystem s) => s.type.Name == "FixedUpdate");
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList4 = playerLoop.subSystemList;
			if ((uint)num2 >= (uint)subSystemList4.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::System.Type type2 = subSystemList4[num2].type;
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList5 = subSystemList4[num2].subSystemList;
			global::UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction updateDelegate9 = subSystemList4[num2].updateDelegate;
			global::System.IntPtr updateFunction2 = subSystemList4[num2].updateFunction;
			global::System.IntPtr loopConditionFunction2 = subSystemList4[num2].loopConditionFunction;
			global::System.Collections.Generic.List<global::UnityEngine.LowLevel.PlayerLoopSystem> list2 = new global::System.Collections.Generic.List<global::UnityEngine.LowLevel.PlayerLoopSystem>(subSystemList5);
			list2.Insert(list2.FindIndex((global::UnityEngine.LowLevel.PlayerLoopSystem h) => h.type.Name.Contains("ScriptRunBehaviourFixedUpdate")) + 1, new global::UnityEngine.LowLevel.PlayerLoopSystem
			{
				type = typeFromHandle2,
				updateDelegate = updateDelegate2
			});
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList6 = list2.ToArray();
			playerLoop.subSystemList[num2] = new global::UnityEngine.LowLevel.PlayerLoopSystem
			{
				type = type2,
				subSystemList = subSystemList6,
				updateDelegate = updateDelegate9,
				updateFunction = updateFunction2,
				loopConditionFunction = loopConditionFunction2
			};
			int num3 = global::System.Array.FindIndex(playerLoop.subSystemList, (global::UnityEngine.LowLevel.PlayerLoopSystem s) => s.type.Name == "Update");
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList7 = playerLoop.subSystemList;
			if ((uint)num3 >= (uint)subSystemList7.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::System.Type type3 = subSystemList7[num3].type;
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList8 = subSystemList7[num3].subSystemList;
			global::UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction updateDelegate10 = subSystemList7[num3].updateDelegate;
			global::System.IntPtr updateFunction3 = subSystemList7[num3].updateFunction;
			global::System.IntPtr loopConditionFunction3 = subSystemList7[num3].loopConditionFunction;
			global::System.Collections.Generic.List<global::UnityEngine.LowLevel.PlayerLoopSystem> list3 = new global::System.Collections.Generic.List<global::UnityEngine.LowLevel.PlayerLoopSystem>(subSystemList8);
			list3.Insert(list3.FindIndex((global::UnityEngine.LowLevel.PlayerLoopSystem h) => h.type.Name.Contains("ScriptRunDelayedDynamicFrameRate")) + 1, new global::UnityEngine.LowLevel.PlayerLoopSystem
			{
				type = typeFromHandle3,
				updateDelegate = updateDelegate3
			});
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList9 = list3.ToArray();
			playerLoop.subSystemList[num3] = new global::UnityEngine.LowLevel.PlayerLoopSystem
			{
				type = type3,
				subSystemList = subSystemList9,
				updateDelegate = updateDelegate10,
				updateFunction = updateFunction3,
				loopConditionFunction = loopConditionFunction3
			};
			int num4 = global::System.Array.FindIndex(playerLoop.subSystemList, (global::UnityEngine.LowLevel.PlayerLoopSystem s) => s.type.Name == "PreLateUpdate");
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList10 = playerLoop.subSystemList;
			if ((uint)num4 >= (uint)subSystemList10.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::System.Type type4 = subSystemList10[num4].type;
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList11 = subSystemList10[num4].subSystemList;
			global::UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction updateDelegate11 = subSystemList10[num4].updateDelegate;
			global::System.IntPtr updateFunction4 = subSystemList10[num4].updateFunction;
			global::System.IntPtr loopConditionFunction4 = subSystemList10[num4].loopConditionFunction;
			global::System.Collections.Generic.List<global::UnityEngine.LowLevel.PlayerLoopSystem> list4 = new global::System.Collections.Generic.List<global::UnityEngine.LowLevel.PlayerLoopSystem>(subSystemList11);
			int num5 = list4.FindIndex((global::UnityEngine.LowLevel.PlayerLoopSystem h) => h.type.Name.Contains("ScriptRunBehaviourLateUpdate"));
			list4.Insert(num5, new global::UnityEngine.LowLevel.PlayerLoopSystem
			{
				type = typeFromHandle4,
				updateDelegate = updateDelegate4
			});
			list4.Insert(num5 + 2, new global::UnityEngine.LowLevel.PlayerLoopSystem
			{
				type = typeFromHandle5,
				updateDelegate = updateDelegate5
			});
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList12 = list4.ToArray();
			playerLoop.subSystemList[num4] = new global::UnityEngine.LowLevel.PlayerLoopSystem
			{
				type = type4,
				subSystemList = subSystemList12,
				updateDelegate = updateDelegate11,
				updateFunction = updateFunction4,
				loopConditionFunction = loopConditionFunction4
			};
			int num6 = global::System.Array.FindIndex(playerLoop.subSystemList, (global::UnityEngine.LowLevel.PlayerLoopSystem s) => s.type.Name == "PostLateUpdate");
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList13 = playerLoop.subSystemList;
			if ((uint)num6 >= (uint)subSystemList13.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::System.Type type5 = subSystemList13[num6].type;
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList14 = subSystemList13[num6].subSystemList;
			global::UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction updateDelegate12 = subSystemList13[num6].updateDelegate;
			global::System.IntPtr updateFunction5 = subSystemList13[num6].updateFunction;
			global::System.IntPtr loopConditionFunction5 = subSystemList13[num6].loopConditionFunction;
			global::System.Collections.Generic.List<global::UnityEngine.LowLevel.PlayerLoopSystem> list5 = new global::System.Collections.Generic.List<global::UnityEngine.LowLevel.PlayerLoopSystem>(subSystemList14);
			list5.Insert(list5.FindIndex((global::UnityEngine.LowLevel.PlayerLoopSystem h) => h.type.Name.Contains("ScriptRunDelayedDynamicFrameRate")) + 1, new global::UnityEngine.LowLevel.PlayerLoopSystem
			{
				type = typeFromHandle6,
				updateDelegate = updateDelegate6
			});
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList15 = list5.ToArray();
			playerLoop.subSystemList[num6] = new global::UnityEngine.LowLevel.PlayerLoopSystem
			{
				type = type5,
				subSystemList = subSystemList15,
				updateDelegate = updateDelegate12,
				updateFunction = updateFunction5,
				loopConditionFunction = loopConditionFunction5
			};
			int num7 = global::System.Array.FindIndex(playerLoop.subSystemList, (global::UnityEngine.LowLevel.PlayerLoopSystem s) => s.type.Name == "PostLateUpdate");
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList16 = playerLoop.subSystemList;
			if ((uint)num7 >= (uint)subSystemList16.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::System.Type type6 = subSystemList16[num7].type;
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList17 = subSystemList16[num7].subSystemList;
			global::UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction updateDelegate13 = subSystemList16[num7].updateDelegate;
			global::System.IntPtr updateFunction6 = subSystemList16[num7].updateFunction;
			global::System.IntPtr loopConditionFunction6 = subSystemList16[num7].loopConditionFunction;
			global::System.Collections.Generic.List<global::UnityEngine.LowLevel.PlayerLoopSystem> list6 = new global::System.Collections.Generic.List<global::UnityEngine.LowLevel.PlayerLoopSystem>(subSystemList17);
			list6.Insert(list6.FindIndex((global::UnityEngine.LowLevel.PlayerLoopSystem h) => h.type.Name.Contains("FinishFrameRendering")) + 1, new global::UnityEngine.LowLevel.PlayerLoopSystem
			{
				type = typeFromHandle7,
				updateDelegate = updateDelegate7
			});
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList18 = list6.ToArray();
			playerLoop.subSystemList[num7] = new global::UnityEngine.LowLevel.PlayerLoopSystem
			{
				type = type6,
				subSystemList = subSystemList18,
				updateDelegate = updateDelegate13,
				updateFunction = updateFunction6,
				loopConditionFunction = loopConditionFunction6
			};
		}

		private static bool CheckRegist(ref global::UnityEngine.LowLevel.PlayerLoopSystem playerLoop)
		{
			global::System.Type t = typeof(MagicaPhysicsManager);
			global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList = playerLoop.subSystemList;
			int num = subSystemList.Length;
			if (num < 1)
			{
				return num > 0;
			}
			bool result = num > 0;
			long num2 = 0L;
			int num3;
			while (true)
			{
				global::UnityEngine.LowLevel.PlayerLoopSystem[] subSystemList2 = subSystemList[(nint)num2].subSystemList;
				if (subSystemList2 != null && subSystemList2.Any((global::UnityEngine.LowLevel.PlayerLoopSystem x) =>
				{
					global::System.Type type = t;
					return x.type == type;
				}))
				{
					return result;
				}
				num3 = subSystemList.Length;
				if (num2 + 1L >= num3)
				{
					break;
				}
				long num4 = num2 + 1L;
				result = num2 + 1L < num3;
				num2 = num4;
			}
			return num2 + 1L < num3;
		}
	}
}
