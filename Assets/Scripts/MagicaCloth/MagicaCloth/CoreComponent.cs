using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public abstract class CoreComponent : BaseComponent, IShareDataObject, IDataVerify, IEditorMesh, IEditorCloth, IDataHash, IBoneReplace
	{
		[global::UnityEngine.SerializeField]
		protected int dataHash;

		[global::UnityEngine.SerializeField]
		protected int dataVersion;

		protected RuntimeStatus status = new RuntimeStatus();

		private int useUnityPhysicsCount;

		private bool nowUseUnityPhysics;

		protected internal int calculateValue = -1;

		public RuntimeStatus Status => status;

		public bool IsVisible { get; protected set; }

		public bool IsCalculate => calculateValue == 1;

		public int SaveDataHash => dataHash;

		public int SaveDataVersion => dataVersion;

		public global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> GetUsedComponentBones()
		{
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> dictionary = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform>();
			foreach (global::UnityEngine.Transform usedBone in GetUsedBones())
			{
				if (!usedBone)
				{
					continue;
				}
				if (dictionary.ContainsKey(usedBone.name))
				{
					if (dictionary[usedBone.name] != usedBone)
					{
						global::UnityEngine.Debug.LogWarning("The bone name is duplicated!:" + usedBone.name);
					}
				}
				else
				{
					dictionary.Add(usedBone.name, usedBone);
				}
			}
			return dictionary;
		}

		public global::System.Collections.Generic.List<string> GetUsedComponentBoneNames()
		{
			return new global::System.Collections.Generic.List<string>(GetUsedComponentBones().Keys);
		}

		public void ReplaceComponentBone(global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, global::UnityEngine.Transform> boneReplaceDict)
		{
			ChangeAvatar(boneReplaceDict);
		}

		public void ReplaceComponentBone(global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> boneReplaceDict)
		{
			ChangeAvatar(boneReplaceDict);
		}

		public abstract int GetDataHash();

		protected virtual void Start()
		{
			Init();
		}

		public virtual void OnEnable()
		{
			bool flag = status.SetEnable(sw: true);
			status.UpdateStatus();
		}

		public virtual void OnDisable()
		{
			bool flag = status.SetEnable(sw: false);
			status.UpdateStatus();
		}

		protected virtual void OnDestroy()
		{
			RuntimeStatus runtimeStatus = status;
			if (!runtimeStatus.IsDispose)
			{
				runtimeStatus.SetDispose();
				OnDispose();
				if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Component.RemoveComponent(this);
				}
			}
		}

		public void Init()
		{
			status.UpdateStatusAction = OnUpdateStatus;
			status.DisconnectedAction = OnDisconnectedStatus;
			status.OwnerFunc = () => this;
			RuntimeStatus runtimeStatus = status;
			if (runtimeStatus.IsInitComplete || runtimeStatus.IsInitStart)
			{
				return;
			}
			runtimeStatus.SetInitStart();
			CreateSingleton<MagicaPhysicsManager>.Instance.Component.AddComponent(this);
			if (VerifyData() != Define.Error.None)
			{
				status.SetInitError();
				return;
			}
			OnInit();
			if (!status.IsInitError)
			{
				status.SetInitComplete();
				status.UpdateStatus();
			}
		}

		protected abstract void OnInit();

		protected abstract void OnDispose();

		protected abstract void OnUpdate();

		protected abstract void OnActive();

		protected abstract void OnInactive();

		protected virtual void OnUpdateStatus()
		{
			if (status.IsActive)
			{
				OnActive();
				if (!nowUseUnityPhysics)
				{
					if (useUnityPhysicsCount < 1)
					{
						UpdateCullingMode(this);
						return;
					}
					nowUseUnityPhysics = true;
					ChangeUseUnityPhysics(sw: true);
				}
				UpdateCullingMode(this);
			}
			else
			{
				if (nowUseUnityPhysics)
				{
					nowUseUnityPhysics = false;
					ChangeUseUnityPhysics(sw: false);
				}
				calculateValue = 0;
				OnInactive();
			}
		}

		protected virtual void OnDisconnectedStatus()
		{
			OnDestroy();
		}

		public void SetUseUnityPhysics(bool sw)
		{
			int num = useUnityPhysicsCount;
			RuntimeStatus runtimeStatus = status;
			useUnityPhysicsCount = num + (sw ? 1 : (-1));
			if (runtimeStatus.IsActive)
			{
				int num2 = useUnityPhysicsCount;
				if (nowUseUnityPhysics != num2 > 0)
				{
					nowUseUnityPhysics = num2 > 0;
					ChangeUseUnityPhysics(num2 > 0);
				}
			}
		}

		private void ActiveUseUnityPhysics()
		{
			if (!nowUseUnityPhysics && useUnityPhysicsCount >= 1)
			{
				nowUseUnityPhysics = true;
				ChangeUseUnityPhysics(sw: true);
			}
		}

		private void InactiveUseUnityPhysics()
		{
			if (nowUseUnityPhysics)
			{
				nowUseUnityPhysics = false;
				ChangeUseUnityPhysics(sw: false);
			}
		}

		protected virtual void ChangeUseUnityPhysics(bool sw)
		{
		}

		protected bool IsUseUnityPhysics()
		{
			return useUnityPhysicsCount > 0;
		}

		public virtual global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject> GetAllShareDataObject()
		{
			return new global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject>();
		}

		public abstract ShareDataObject DuplicateShareDataObject(ShareDataObject source);

		protected internal void SetUserEnable(bool sw)
		{
			if (status.SetUserEnable(sw))
			{
				status.UpdateStatus();
			}
		}

		internal virtual void UpdateCullingMode(CoreComponent Caller)
		{
		}

		protected virtual void OnChangeCalculation()
		{
		}

		public abstract int GetVersion();

		public abstract int GetErrorVersion();

		public virtual Define.Error VerifyData()
		{
			int num = dataVersion;
			if (num != 0)
			{
				if (dataHash != 0)
				{
					if (num > 0)
					{
						if (GetErrorVersion() < 1)
						{
							return (dataVersion > GetVersion()) ? Define.Error.HigherDataVersion : Define.Error.None;
						}
						if (dataVersion > GetErrorVersion())
						{
							return (dataVersion > GetVersion()) ? Define.Error.HigherDataVersion : Define.Error.None;
						}
						return Define.Error.TooOldDataVersion;
					}
					return (dataVersion > GetVersion()) ? Define.Error.HigherDataVersion : Define.Error.None;
				}
				return Define.Error.InvalidDataHash;
			}
			return Define.Error.EmptyData;
		}

		public Define.Error VerifyDataVersion()
		{
			int num = dataVersion;
			if (num != 0)
			{
				return (num != GetVersion()) ? Define.Error.OldDataVersion : Define.Error.None;
			}
			return Define.Error.None;
		}

		public bool IsOldDataVertion()
		{
			return dataVersion != GetVersion();
		}

		public virtual void CreateVerifyData()
		{
			dataHash = GetDataHash();
			dataVersion = GetVersion();
		}

		public virtual string GetInformation()
		{
			return "No information.";
		}

		public virtual bool UpgradeFormat()
		{
			return false;
		}

		public void ChangeAvatar<T>(global::System.Collections.Generic.Dictionary<T, global::UnityEngine.Transform> boneReplaceDict) where T : class
		{
			bool isActive = status.IsActive;
			if (isActive)
			{
				bool flag = status.SetEnable(sw: false);
				bool flag2 = status.UpdateStatus();
			}
			ReplaceBone(boneReplaceDict);
			if (isActive)
			{
				bool flag3 = status.SetEnable(sw: true);
				status.UpdateStatus();
			}
		}

		public virtual void ReplaceBone<T>(global::System.Collections.Generic.Dictionary<T, global::UnityEngine.Transform> boneReplaceDict) where T : class
		{
		}

		public virtual global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> GetUsedBones()
		{
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> hashSet = new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>();
			bool flag = hashSet.Add(transform);
			return hashSet;
		}

		public virtual int GetEditorPositionNormalTangent(out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wtanList)
		{
			throw new global::System.NotImplementedException();
		}

		public virtual global::System.Collections.Generic.List<int> GetEditorTriangleList()
		{
			throw new global::System.NotImplementedException();
		}

		public virtual global::System.Collections.Generic.List<int> GetEditorLineList()
		{
			throw new global::System.NotImplementedException();
		}

		public virtual global::System.Collections.Generic.List<int> GetSelectionList()
		{
			return null;
		}

		public virtual global::System.Collections.Generic.List<int> GetUseList()
		{
			return null;
		}
	}
}
