using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	[global::UnityEngine.HelpURLAttribute("https://magicasoft.jp/magica-cloth-render-deformer/")]
	[global::UnityEngine.AddComponentMenu("MagicaCloth/MagicaRenderDeformer")]
	public class MagicaRenderDeformer : CoreComponent
	{
		private const int DATA_VERSION = 2;

		private const int ERR_DATA_VERSION = 0;

		[global::UnityEngine.SerializeField]
		private RenderMeshDeformer deformer = new RenderMeshDeformer();

		[global::UnityEngine.SerializeField]
		private int deformerHash;

		[global::UnityEngine.SerializeField]
		private int deformerVersion;

		internal PhysicsTeam.TeamCullingMode cullModeCash { get; private set; } = (PhysicsTeam.TeamCullingMode)(-1);

		public RenderMeshDeformer Deformer
		{
			get
			{
				deformer.Parent = this;
				return deformer;
			}
		}

		public override ComponentType GetComponentType()
		{
			return ComponentType.RenderDeformer;
		}

		public override int GetDataHash()
		{
			return Deformer.GetDataHash();
		}

		private void OnValidate()
		{
			Deformer.OnValidate();
		}

		protected override void OnInit()
		{
			Deformer.Init();
		}

		protected override void OnDispose()
		{
			Deformer.Dispose();
		}

		protected override void OnUpdate()
		{
			Deformer.Update();
		}

		protected override void OnActive()
		{
			Deformer.OnEnable();
		}

		protected override void OnInactive()
		{
			Deformer.OnDisable();
		}

		protected void OnBecameVisible()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				UpdateCullingMode(this);
			}
		}

		protected void OnBecameInvisible()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				UpdateCullingMode(this);
			}
		}

		internal override void UpdateCullingMode(CoreComponent caller)
		{
			RuntimeStatus runtimeStatus = status;
			cullModeCash = PhysicsTeam.TeamCullingMode.Reset;
			foreach (RuntimeStatus item in runtimeStatus.parentStatusSet)
			{
				if (item == null)
				{
					continue;
				}
				object obj = item.OwnerFunc();
				MagicaVirtualDeformer magicaVirtualDeformer = ((obj == null || !(obj is MagicaVirtualDeformer)) ? null : (obj as MagicaVirtualDeformer));
				if (magicaVirtualDeformer != null)
				{
					PhysicsTeam.TeamCullingMode teamCullingMode = magicaVirtualDeformer.cullModeCash;
					if (teamCullingMode > cullModeCash)
					{
						cullModeCash = teamCullingMode;
					}
				}
			}
			PhysicsTeam.TeamCullingMode teamCullingMode2 = cullModeCash;
			bool flag;
			if (teamCullingMode2 == PhysicsTeam.TeamCullingMode.Off)
			{
				flag = true;
			}
			else
			{
				flag = Deformer.IsRendererVisible;
				teamCullingMode2 = cullModeCash;
			}
			int num = calculateValue;
			IsVisible = flag;
			if (num != (((flag || teamCullingMode2 == PhysicsTeam.TeamCullingMode.Off) ? 1 : 0) & 1))
			{
				calculateValue = ((flag || teamCullingMode2 == PhysicsTeam.TeamCullingMode.Off) ? 1 : 0) & 1;
				OnChangeCalculation();
			}
			foreach (RuntimeStatus item2 in status.parentStatusSet)
			{
				CoreComponent coreComponent;
				if (item2 != null)
				{
					object obj2 = item2.OwnerFunc();
					if (obj2 != null && obj2 is CoreComponent)
					{
						coreComponent = obj2 as CoreComponent;
						goto IL_0386;
					}
				}
				coreComponent = null;
				IL_0386:
				if ((bool)coreComponent && coreComponent != caller)
				{
					coreComponent.UpdateCullingMode(this);
				}
			}
		}

		protected override void OnChangeCalculation()
		{
			Deformer.ChangeCalculation(IsCalculate);
			if (IsCalculate && CreateSingleton<MagicaPhysicsManager>.Instance.IsDelay && cullModeCash == PhysicsTeam.TeamCullingMode.Reset)
			{
				Deformer.IsWriteSkip = true;
			}
		}

		public override int GetVersion()
		{
			return 2;
		}

		public override int GetErrorVersion()
		{
			return 0;
		}

		public override void CreateVerifyData()
		{
			base.CreateVerifyData();
			deformerHash = Deformer.SaveDataHash;
			deformerVersion = Deformer.SaveDataVersion;
		}

		public override Define.Error VerifyData()
		{
			Define.Error error = base.VerifyData();
			if (error == Define.Error.None)
			{
				if (Deformer != null)
				{
					error = Deformer.VerifyData();
					if (error != Define.Error.None)
					{
						return error;
					}
					error = ((deformerHash != Deformer.SaveDataHash) ? Define.Error.DeformerHashMismatch : ((deformerVersion != Deformer.SaveDataVersion) ? Define.Error.DeformerVersionMismatch : Define.Error.None));
				}
				else
				{
					error = Define.Error.DeformerNull;
				}
			}
			return error;
		}

		public override string GetInformation()
		{
			if (Deformer != null)
			{
				return Deformer.GetInformation();
			}
			return base.GetInformation();
		}

		public override void ReplaceBone<T>(global::System.Collections.Generic.Dictionary<T, global::UnityEngine.Transform> boneReplaceDict)
		{
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.ReplaceBone(boneReplaceDict);
			Deformer.ReplaceBone(boneReplaceDict);
		}

		public override global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> GetUsedBones()
		{
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> usedBones = base.GetUsedBones();
			usedBones.UnionWith(Deformer.GetUsedBones());
			return usedBones;
		}

		protected override void ChangeUseUnityPhysics(bool sw)
		{
			Deformer.ChangeUseUnityPhysics(sw);
		}

		public override int GetEditorPositionNormalTangent(out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wtanList)
		{
			return Deformer.GetEditorPositionNormalTangent(out wposList, out wnorList, out wtanList);
		}

		public override global::System.Collections.Generic.List<int> GetEditorTriangleList()
		{
			return Deformer.GetEditorTriangleList();
		}

		public override global::System.Collections.Generic.List<int> GetEditorLineList()
		{
			return Deformer.GetEditorLineList();
		}

		public override global::System.Collections.Generic.List<int> GetUseList()
		{
			return Deformer.GetEditorUseList();
		}

		public override global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject> GetAllShareDataObject()
		{
			global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject> allShareDataObject = base.GetAllShareDataObject();
			allShareDataObject.Add(Deformer.MeshData);
			return allShareDataObject;
		}

		public override ShareDataObject DuplicateShareDataObject(ShareDataObject source)
		{
			if (Deformer.MeshData == source)
			{
				Deformer.MeshData = ShareDataObject.Clone(Deformer.MeshData);
				return Deformer.MeshData;
			}
			return null;
		}
	}
}
