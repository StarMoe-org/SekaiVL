using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	[global::UnityEngine.AddComponentMenu("MagicaCloth/MagicaVirtualDeformer")]
	[global::UnityEngine.HelpURLAttribute("https://magicasoft.jp/magica-cloth-virtual-deformer/")]
	public class MagicaVirtualDeformer : CoreComponent
	{
		private const int DATA_VERSION = 2;

		private const int ERR_DATA_VERSION = 0;

		[global::UnityEngine.SerializeField]
		private VirtualMeshDeformer deformer = new VirtualMeshDeformer();

		[global::UnityEngine.SerializeField]
		private int deformerHash;

		[global::UnityEngine.SerializeField]
		private int deformerVersion;

		internal PhysicsTeam.TeamCullingMode cullModeCash { get; private set; } = (PhysicsTeam.TeamCullingMode)(-1);

		public VirtualMeshDeformer Deformer
		{
			get
			{
				deformer.Parent = this;
				return deformer;
			}
		}

		public override ComponentType GetComponentType()
		{
			return ComponentType.VirtualDeformer;
		}

		public override int GetDataHash()
		{
			return Deformer.GetDataHash();
		}

		private void OnValidate()
		{
		}

		protected override void OnInit()
		{
			LinkRenderDeformerStatus(sw: true);
			Deformer.Init();
		}

		protected override void OnDispose()
		{
			Deformer.Dispose();
			LinkRenderDeformerStatus(sw: false);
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

		private void LinkRenderDeformerStatus(bool sw)
		{
			int renderDeformerCount = Deformer.RenderDeformerCount;
			if (renderDeformerCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				MagicaRenderDeformer renderDeformer = Deformer.GetRenderDeformer(num);
				if (renderDeformer != null)
				{
					RuntimeStatus runtimeStatus = renderDeformer.Status;
					RuntimeStatus parent = status;
					if (sw)
					{
						runtimeStatus.LinkParentStatus(parent);
					}
					else
					{
						runtimeStatus.UnlinkParentStatus(parent);
					}
				}
				if (renderDeformerCount == num + 1)
				{
					break;
				}
				num++;
			}
		}

		protected override void ChangeUseUnityPhysics(bool sw)
		{
			Deformer.ChangeUseUnityPhysics(sw);
			VirtualMeshDeformer virtualMeshDeformer = Deformer;
			for (int num = 0; num < virtualMeshDeformer.RenderDeformerCount; num++)
			{
				Deformer.GetRenderDeformer(num)?.SetUseUnityPhysics(sw);
				virtualMeshDeformer = Deformer;
			}
		}

		internal override void UpdateCullingMode(CoreComponent caller)
		{
			RuntimeStatus runtimeStatus = status;
			cullModeCash = PhysicsTeam.TeamCullingMode.Reset;
			foreach (RuntimeStatus item in runtimeStatus.childStatusSet)
			{
				if (item == null)
				{
					continue;
				}
				object obj = item.OwnerFunc();
				BaseCloth baseCloth = ((obj == null || !(obj is BaseCloth)) ? null : (obj as BaseCloth));
				if (baseCloth != null)
				{
					PhysicsTeam.TeamCullingMode cullingMode = baseCloth.CullingMode;
					if (cullingMode > cullModeCash)
					{
						cullModeCash = cullingMode;
					}
				}
			}
			PhysicsTeam.TeamCullingMode teamCullingMode = cullModeCash;
			bool isVisible;
			int num;
			if (teamCullingMode == PhysicsTeam.TeamCullingMode.Off)
			{
				isVisible = true;
				num = 1;
			}
			else
			{
				VirtualMeshDeformer virtualMeshDeformer = Deformer;
				int num2 = 0;
				while (true)
				{
					int renderDeformerCount = virtualMeshDeformer.RenderDeformerCount;
					if (num2 < renderDeformerCount)
					{
						MagicaRenderDeformer renderDeformer = Deformer.GetRenderDeformer(num2);
						if ((bool)renderDeformer && renderDeformer.IsVisible)
						{
							teamCullingMode = cullModeCash;
							bool flag = num2 < renderDeformerCount;
							num = ((num2 < renderDeformerCount) ? 1 : 0) & 1;
							isVisible = flag;
							break;
						}
						virtualMeshDeformer = Deformer;
						num2++;
						continue;
					}
					teamCullingMode = cullModeCash;
					bool flag2 = num2 < renderDeformerCount;
					num = ((num2 < renderDeformerCount) ? 1 : 0) & 1;
					isVisible = flag2;
					break;
				}
			}
			int num3 = calculateValue;
			IsVisible = isVisible;
			if (num3 != (num | (((teamCullingMode == PhysicsTeam.TeamCullingMode.Off) ? 1 : 0) & 1)))
			{
				calculateValue = num | (((teamCullingMode == PhysicsTeam.TeamCullingMode.Off) ? 1 : 0) & 1);
				OnChangeCalculation();
			}
			foreach (RuntimeStatus item2 in status.childStatusSet)
			{
				CoreComponent coreComponent;
				if (item2 != null)
				{
					object obj2 = item2.OwnerFunc();
					if (obj2 != null && obj2 is CoreComponent)
					{
						coreComponent = obj2 as CoreComponent;
						goto IL_0494;
					}
				}
				coreComponent = null;
				IL_0494:
				if ((bool)coreComponent && coreComponent != caller)
				{
					coreComponent.UpdateCullingMode(this);
				}
			}
		}

		protected override void OnChangeCalculation()
		{
			Deformer.ChangeCalculation(IsCalculate);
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
				VirtualMeshDeformer virtualMeshDeformer = Deformer;
				if (virtualMeshDeformer != null)
				{
					error = virtualMeshDeformer.VerifyData();
					if (error != Define.Error.None)
					{
						return error;
					}
					error = ((deformerHash != virtualMeshDeformer.SaveDataHash) ? Define.Error.DeformerHashMismatch : ((deformerVersion != virtualMeshDeformer.SaveDataVersion) ? Define.Error.DeformerVersionMismatch : Define.Error.None));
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
			if (!global::UnityEngine.Application.isPlaying)
			{
				return null;
			}
			PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.GetVirtualMeshInfo(Deformer.MeshIndex);
			FixedChunkNativeArray<byte> virtualVertexUseList = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.virtualVertexUseList;
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			if (virtualMeshInfo.vertexChunk.dataLength < 1)
			{
				return list;
			}
			int startIndex = virtualMeshInfo.vertexChunk.startIndex;
			int num = virtualMeshInfo.vertexChunk.dataLength;
			int num2 = startIndex;
			while (true)
			{
				list.Add(virtualVertexUseList[num2]);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
			return list;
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
