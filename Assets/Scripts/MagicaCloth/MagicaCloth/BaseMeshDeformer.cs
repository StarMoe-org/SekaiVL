using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	[global::System.SerializableAttribute]
	public abstract class BaseMeshDeformer : IEditorMesh, IDataVerify, IDataHash
	{
		[global::UnityEngine.SerializeField]
		private MeshData meshData;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject targetObject;

		[global::UnityEngine.SerializeField]
		protected int dataHash;

		[global::UnityEngine.SerializeField]
		protected int dataVersion;

		protected RuntimeStatus status = new RuntimeStatus();

		private CoreComponent parent;

		public CoreComponent Parent
		{
			get
			{
				return parent;
			}
			set
			{
				parent = value;
			}
		}

		public virtual MeshData MeshData
		{
			get
			{
				return meshData;
			}
			set
			{
				meshData = value;
			}
		}

		public global::UnityEngine.GameObject TargetObject
		{
			get
			{
				return targetObject;
			}
			set
			{
				targetObject = value;
			}
		}

		public RuntimeStatus Status => status;

		public int MeshIndex { get; protected set; } = -1;

		public int VertexCount { get; protected set; }

		public int SkinningVertexCount { get; protected set; }

		public int TriangleCount { get; protected set; }

		public bool IsSkinning
		{
			get
			{
				if (MeshData != null)
				{
					return MeshData.isSkinning;
				}
				return false;
			}
		}

		public int BoneCount
		{
			get
			{
				if (MeshData != null)
				{
					if (MeshData.isSkinning)
					{
						return MeshData.boneCount;
					}
					return 1;
				}
				return 0;
			}
		}

		public int SaveDataHash => dataHash;

		public int SaveDataVersion => dataVersion;

		public virtual void Init()
		{
			status.UpdateStatusAction = OnUpdateStatus;
			status.OwnerFunc = () => parent;
			RuntimeStatus runtimeStatus = status;
			if (!runtimeStatus.IsInitComplete && !runtimeStatus.IsInitStart)
			{
				runtimeStatus.SetInitStart();
				OnInit();
				Define.Error error = VerifyData();
				RuntimeStatus runtimeStatus2 = status;
				if (error != Define.Error.None)
				{
					runtimeStatus2.SetInitError();
					return;
				}
				runtimeStatus2.SetInitComplete();
				status.UpdateStatus();
			}
		}

		protected virtual void OnInit()
		{
			MeshIndex = -1;
			CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.AddMesh(this);
		}

		public virtual void Dispose()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.RemoveMesh(this);
			}
			status.SetDispose();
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

		public virtual void Update()
		{
			Define.Error error = VerifyData();
			bool flag = status.SetRuntimeError(error != Define.Error.None);
			status.UpdateStatus();
		}

		internal abstract void MeshCalculation(int bufferIndex);

		internal abstract void NormalWriting(int bufferIndex);

		protected void OnUpdateStatus()
		{
			if (status.IsActive)
			{
				OnActive();
			}
			else
			{
				OnInactive();
			}
		}

		protected virtual void OnActive()
		{
		}

		protected virtual void OnInactive()
		{
		}

		public virtual bool IsMeshUse()
		{
			return false;
		}

		public virtual bool IsActiveMesh()
		{
			return false;
		}

		public virtual void AddUseMesh(object parent)
		{
		}

		public virtual void RemoveUseMesh(object parent)
		{
		}

		public virtual bool AddUseVertex(int vindex, bool fix)
		{
			return false;
		}

		public virtual bool RemoveUseVertex(int vindex, bool fix)
		{
			return false;
		}

		public virtual void ResetFuturePrediction()
		{
		}

		public virtual void ChangeUseUnityPhysics(bool sw)
		{
		}

		public virtual int GetDataHash()
		{
			int num = ((MeshData != null) ? MeshData.GetDataHash() : 0);
			if ((bool)targetObject)
			{
				num = targetObject.GetDataHash() + num;
			}
			return num;
		}

		public abstract int GetVersion();

		public virtual Define.Error VerifyData()
		{
			if (dataVersion != 0)
			{
				if (dataHash != 0)
				{
					if (MeshData == null)
					{
						return Define.Error.MeshDataNull;
					}
					if (targetObject == null)
					{
						return Define.Error.TargetObjectNull;
					}
					return MeshData.VerifyData();
				}
				return Define.Error.InvalidDataHash;
			}
			return Define.Error.EmptyData;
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

		public abstract int GetEditorPositionNormalTangent(out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wtanList);

		public abstract global::System.Collections.Generic.List<int> GetEditorTriangleList();

		public abstract global::System.Collections.Generic.List<int> GetEditorLineList();
	}
}
