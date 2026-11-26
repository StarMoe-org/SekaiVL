using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MagicaCloth
{
	[global::System.SerializableAttribute]
	public class RenderMeshDeformer : BaseMeshDeformer, IBoneReplace
	{
		public enum RecalculateMode
		{
			None,
			UpdateNormalPerFrame,
			UpdateNormalAndTangentPerFrame
		}

		public enum BoundsMode
		{
			None,
			ExpandedAtInitialization
		}

		private const int DATA_VERSION = 2;

		[global::UnityEngine.SerializeField]
		private RecalculateMode normalAndTangentUpdateMode = RecalculateMode.UpdateNormalPerFrame;

		[global::UnityEngine.SerializeField]
		private BoundsMode boundsUpdateMode;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Mesh sharedMesh;

		[global::UnityEngine.SerializeField]
		private int meshOptimize;

		private global::UnityEngine.Renderer renderer;

		private global::UnityEngine.MeshFilter meshFilter;

		private global::UnityEngine.SkinnedMeshRenderer skinMeshRenderer;

		private global::UnityEngine.Transform[] originalBones;

		private global::UnityEngine.Transform[] boneList;

		private global::UnityEngine.Mesh cloneMesh;

		private global::UnityEngine.GraphicsBuffer vertexBuffer;

		private bool oldUse;

		private bool IsWriteMeshNormal;

		private bool IsWriteMeshTangent;

		private bool IsChangePosition { get; set; }

		private bool IsChangeNormalTangent { get; set; }

		private bool IsChangeBoneWeights { get; set; }

		internal bool IsWriteSkip { get; set; }

		internal bool IsWriteMeshPosition { get; private set; }

		internal bool IsWriteMeshBoneWeight { get; private set; }

		public global::UnityEngine.Mesh SharedMesh => sharedMesh;

		public bool IsRendererVisible
		{
			get
			{
				if ((bool)renderer)
				{
					return renderer.isVisible;
				}
				return false;
			}
		}

		internal bool HasNormal => (uint)(normalAndTangentUpdateMode + -1) < 2u;

		public override int GetDataHash()
		{
			int num = base.GetDataHash();
			int num2 = sharedMesh.GetDataHash();
			int num3 = meshOptimize;
			if (num3 == 0)
			{
				return num2 + num;
			}
			return num3.GetDataHash() + (num2 + num);
		}

		public void OnValidate()
		{
			if (global::UnityEngine.Application.isPlaying && status.IsActive)
			{
				SetRecalculateNormalAndTangentMode();
			}
		}

		protected override void OnInit()
		{
			base.OnInit();
			if (status.IsInitError)
			{
				return;
			}
			if (!(TargetObject == null))
			{
				this.renderer = TargetObject.GetComponent<global::UnityEngine.Renderer>();
				if (this.renderer == null)
				{
					status.SetInitError();
					return;
				}
				if (MeshData.VerifyData() != Define.Error.None)
				{
					status.SetInitError();
					return;
				}
				VertexCount = MeshData.vertexCount;
				int triangleCount = MeshData.triangleCount;
				cloneMesh = null;
				TriangleCount = triangleCount;
				global::UnityEngine.Renderer renderer = this.renderer;
				if (renderer is not null && renderer is global::UnityEngine.SkinnedMeshRenderer)
				{
					global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = (skinMeshRenderer = renderer as global::UnityEngine.SkinnedMeshRenderer);
					originalBones = skinnedMeshRenderer.bones;
					global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>(originalBones);
					list.Add(skinnedMeshRenderer.rootBone);
					boneList = list.ToArray();
					cloneMesh = UnityEngine.Object.Instantiate(sharedMesh);
					global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>(sharedMesh.bindposes);
					list2.Add(global::UnityEngine.Matrix4x4.identity);
					cloneMesh.bindposes = list2.ToArray();
				}
				else
				{
					cloneMesh = UnityEngine.Object.Instantiate(sharedMesh);
					meshFilter = TargetObject.GetComponent<global::UnityEngine.MeshFilter>();
				}
				BoundsMode boundsMode = boundsUpdateMode;
				oldUse = false;
				if (boundsMode == BoundsMode.ExpandedAtInitialization)
				{
					float z;
					float num;
					float num2;
					global::UnityEngine.Vector3 center2;
					if ((bool)skinMeshRenderer)
					{
						global::UnityEngine.Bounds localBounds = skinMeshRenderer.localBounds;
						global::UnityEngine.Vector3 center = localBounds.center;
						float x = localBounds.extents.x;
						float y = localBounds.extents.y;
						z = localBounds.extents.z;
						num = y;
						num2 = x;
						center2 = center;
					}
					else
					{
						global::UnityEngine.Bounds bounds = sharedMesh.bounds;
						global::UnityEngine.Vector3 center3 = bounds.center;
						float x2 = bounds.extents.x;
						float y2 = bounds.extents.y;
						z = bounds.extents.z;
						num = y2;
						num2 = x2;
						center2 = center3;
					}
					global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer2 = skinMeshRenderer;
					float x3 = global::UnityEngine.Vector3.one.x;
					float y3 = global::UnityEngine.Vector3.one.y;
					float z2 = global::UnityEngine.Vector3.one.z;
					if ((bool)skinnedMeshRenderer2)
					{
						global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer3 = skinMeshRenderer;
						if (skinnedMeshRenderer3 is null)
						{
							throw new global::System.NullReferenceException();
						}
						skinnedMeshRenderer3.localBounds = new global::UnityEngine.Bounds
						{
							center = center2,
							extents = new global::UnityEngine.Vector3
							{
								x = (((!(((!(num2 > num)) ? num : num2) > z)) ? z : ((!(num2 > num)) ? num : num2)) + ((!(((!(num2 > num)) ? num : num2) > z)) ? z : ((!(num2 > num)) ? num : num2))) * x3,
								y = (((!(((!(num2 > num)) ? num : num2) > z)) ? z : ((!(num2 > num)) ? num : num2)) + ((!(((!(num2 > num)) ? num : num2) > z)) ? z : ((!(num2 > num)) ? num : num2))) * y3,
								z = (((!(((!(num2 > num)) ? num : num2) > z)) ? z : ((!(num2 > num)) ? num : num2)) + ((!(((!(num2 > num)) ? num : num2) > z)) ? z : ((!(num2 > num)) ? num : num2))) * z2
							}
						};
					}
					else
					{
						global::UnityEngine.Mesh mesh = cloneMesh;
						if (mesh is null)
						{
							throw new global::System.NullReferenceException();
						}
						mesh.bounds = new global::UnityEngine.Bounds
						{
							center = center2,
							extents = new global::UnityEngine.Vector3
							{
								x = (((!(((!(num2 > num)) ? num : num2) > z)) ? z : ((!(num2 > num)) ? num : num2)) + ((!(((!(num2 > num)) ? num : num2) > z)) ? z : ((!(num2 > num)) ? num : num2))) * x3,
								y = (((!(((!(num2 > num)) ? num : num2) > z)) ? z : ((!(num2 > num)) ? num : num2)) + ((!(((!(num2 > num)) ? num : num2) > z)) ? z : ((!(num2 > num)) ? num : num2))) * y3,
								z = (((!(((!(num2 > num)) ? num : num2) > z)) ? z : ((!(num2 > num)) ? num : num2)) + ((!(((!(num2 > num)) ? num : num2) > z)) ? z : ((!(num2 > num)) ? num : num2))) * z2
							}
						};
					}
				}
				int instanceID = sharedMesh.GetInstanceID();
				bool flag = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.IsEmptySharedRenderMesh(instanceID);
				MeshIndex = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.AddRenderMesh(instanceID, MeshData.isSkinning, MeshData.baseScale, MeshData.vertexCount, IsSkinning ? (boneList.Length + -1) : 0, IsSkinning ? sharedMesh.GetAllBoneWeights().Length : 0);
				if (flag)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetRenderSharedMeshData(MeshIndex, IsSkinning, sharedMesh.vertices, sharedMesh.normals, sharedMesh.tangents, sharedMesh.GetBonesPerVertex(), sharedMesh.GetAllBoneWeights());
				}
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.UpdateMeshState(MeshIndex);
				SetRecalculateNormalAndTangentMode();
			}
			else
			{
				status.SetInitError();
			}
		}

		protected override void OnActive()
		{
			if (status.IsInitSuccess)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetRenderMeshActive(MeshIndex, sw: true);
				global::UnityEngine.Transform rendererTransform = ((!skinMeshRenderer) ? TargetObject.transform : skinMeshRenderer.rootBone);
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.AddRenderMeshBone(MeshIndex, rendererTransform);
			}
		}

		protected override void OnInactive()
		{
			if (status.IsInitSuccess && CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.RemoveRenderMeshBone(MeshIndex);
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetRenderMeshActive(MeshIndex, sw: false);
			}
			global::UnityEngine.GraphicsBuffer graphicsBuffer = vertexBuffer;
			if (graphicsBuffer != null)
			{
				graphicsBuffer.Dispose();
				vertexBuffer = null;
			}
		}

		public override void Dispose()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.RemoveRenderMesh(MeshIndex);
			}
			vertexBuffer?.Dispose();
			if ((bool)cloneMesh)
			{
				UnityEngine.Object.Destroy(cloneMesh);
			}
			base.Dispose();
		}

		private void SetRecalculateNormalAndTangentMode()
		{
			RecalculateMode recalculateMode = normalAndTangentUpdateMode;
			CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetRenderMeshFlag(MeshIndex, 8u, (uint)(recalculateMode + -1) < 2u);
			CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetRenderMeshFlag(MeshIndex, 16u, recalculateMode == RecalculateMode.UpdateNormalAndTangentPerFrame);
		}

		public override void ChangeUseUnityPhysics(bool sw)
		{
			if (status.IsInitSuccess)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.ChangeRenderMeshUseUnityPhysics(MeshIndex, sw);
			}
		}

		public void ChangeCalculation(bool sw)
		{
			if (status.IsInitSuccess)
			{
				PhysicsManagerMeshData mesh = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh;
				if (mesh == null)
				{
					throw new global::System.NullReferenceException();
				}
				mesh.SetRenderMeshFlag(MeshIndex, 32u, !sw);
			}
		}

		public override bool IsMeshUse()
		{
			if (status.IsInitSuccess)
			{
				return CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.IsUseRenderMesh(MeshIndex);
			}
			return false;
		}

		public override bool IsActiveMesh()
		{
			if (status.IsInitSuccess)
			{
				return CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.IsActiveRenderMesh(MeshIndex);
			}
			return false;
		}

		public override void AddUseMesh(object parent)
		{
			VirtualMeshDeformer virtualMeshDeformer = ((parent == null) ? null : (parent as VirtualMeshDeformer));
			if (status.IsInitSuccess)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.AddUseRenderMesh(MeshIndex);
				IsChangePosition = true;
				IsChangeNormalTangent = true;
				IsChangeBoneWeights = true;
				int meshIndex = virtualMeshDeformer.MeshIndex;
				PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.virtualMeshInfoList[meshIndex];
				PhysicsManagerMeshData.SharedVirtualMeshInfo sharedVirtualMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.sharedVirtualMeshInfoList[virtualMeshInfo.sharedVirtualMeshIndex];
				int renderMeshDeformerIndex = virtualMeshDeformer.GetRenderMeshDeformerIndex(this);
				int index = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.sharedChildMeshIdToSharedVirtualMeshIndexDict[(long)sharedVirtualMeshInfo.uid << renderMeshDeformerIndex + 16];
				PhysicsManagerMeshData.SharedChildMeshInfo sharedChildMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.sharedChildMeshInfoList[index];
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.LinkRenderMesh(MeshIndex, sharedChildMeshInfo.vertexChunk.startIndex, sharedChildMeshInfo.weightChunk.startIndex, virtualMeshInfo.vertexChunk.startIndex, sharedVirtualMeshInfo.vertexChunk.startIndex);
			}
		}

		public override void RemoveUseMesh(object parent)
		{
			VirtualMeshDeformer virtualMeshDeformer = ((parent == null) ? null : (parent as VirtualMeshDeformer));
			if (status.IsInitSuccess)
			{
				int meshIndex = virtualMeshDeformer.MeshIndex;
				PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.virtualMeshInfoList[meshIndex];
				PhysicsManagerMeshData.SharedVirtualMeshInfo sharedVirtualMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.sharedVirtualMeshInfoList[virtualMeshInfo.sharedVirtualMeshIndex];
				int renderMeshDeformerIndex = virtualMeshDeformer.GetRenderMeshDeformerIndex(this);
				int index = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.sharedChildMeshIdToSharedVirtualMeshIndexDict[(long)sharedVirtualMeshInfo.uid << renderMeshDeformerIndex + 16];
				PhysicsManagerMeshData.SharedChildMeshInfo sharedChildMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.sharedChildMeshInfoList[index];
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.UnlinkRenderMesh(MeshIndex, sharedChildMeshInfo.vertexChunk.startIndex, sharedChildMeshInfo.weightChunk.startIndex, virtualMeshInfo.vertexChunk.startIndex, sharedVirtualMeshInfo.vertexChunk.startIndex);
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.RemoveUseRenderMesh(MeshIndex);
				IsChangePosition = true;
				IsChangeNormalTangent = true;
				IsChangeBoneWeights = true;
			}
		}

		internal override void MeshCalculation(int bufferIndex)
		{
			IsWriteMeshPosition = false;
			IsWriteMeshBoneWeight = false;
			IsWriteMeshNormal = false;
			IsWriteMeshTangent = false;
			bool flag = IsMeshUse();
			int num;
			bool flag2;
			int num2;
			bool flag3;
			if (!Parent.IsCalculate && status.IsActive)
			{
				CoreComponent coreComponent = Parent;
				if (coreComponent is not null && coreComponent is MagicaRenderDeformer)
				{
					PhysicsTeam.TeamCullingMode cullModeCash = (coreComponent as MagicaRenderDeformer).cullModeCash;
					PhysicsTeam.TeamCullingMode? teamCullingMode = null;
					teamCullingMode = cullModeCash;
					if (teamCullingMode.HasValue)
					{
						if (teamCullingMode.GetValueOrDefault() == PhysicsTeam.TeamCullingMode.Reset)
						{
							num = 0;
							flag2 = false;
							num2 = 0;
							flag3 = false;
							goto IL_032c;
						}
						if (teamCullingMode == PhysicsTeam.TeamCullingMode.Pause)
						{
							return;
						}
					}
				}
			}
			if (!flag)
			{
				num = 0;
				flag2 = false;
				num2 = 0;
				flag3 = false;
			}
			else if (bufferIndex == 1 && !CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.renderMeshStateDict[MeshIndex].IsFlag(256u))
			{
				num = 0;
				flag2 = false;
				num2 = 0;
				flag3 = false;
			}
			else if (IsWriteSkip)
			{
				IsWriteSkip = false;
				num = 0;
				flag2 = false;
				num2 = 1;
				flag3 = false;
			}
			else
			{
				num = 1;
				flag2 = true;
				num2 = 1;
				flag3 = true;
			}
			IL_032c:
			if ((oldUse ? 1 : 0) != num)
			{
				if ((bool)meshFilter)
				{
					meshFilter.mesh = ((num == 0) ? sharedMesh : cloneMesh);
				}
				else if ((bool)skinMeshRenderer)
				{
					skinMeshRenderer.sharedMesh = ((num == 0) ? sharedMesh : cloneMesh);
					skinMeshRenderer.bones = ((num == 0) ? originalBones : boneList);
				}
				oldUse = flag2;
				if (num != 0)
				{
					IsChangePosition = true;
					IsChangeNormalTangent = true;
					IsChangeBoneWeights = true;
				}
				else
				{
					global::UnityEngine.GraphicsBuffer graphicsBuffer = vertexBuffer;
					if (graphicsBuffer != null)
					{
						graphicsBuffer.Dispose();
						vertexBuffer = null;
					}
				}
			}
			if (num2 == 0)
			{
				return;
			}
			RecalculateMode recalculateMode = normalAndTangentUpdateMode;
			if (recalculateMode != RecalculateMode.UpdateNormalAndTangentPerFrame && IsChangeNormalTangent && (uint)(recalculateMode + -1) >= 2u)
			{
				global::UnityEngine.Mesh mesh = sharedMesh;
				cloneMesh.normals = mesh.normals;
				global::UnityEngine.Mesh mesh2 = sharedMesh;
				cloneMesh.tangents = mesh2.tangents;
				IsChangeNormalTangent = false;
			}
			if (flag3 || IsChangePosition)
			{
				IsWriteMeshPosition = true;
				if ((uint)(recalculateMode + -1) <= 1u)
				{
					IsWriteMeshNormal = true;
				}
				if (recalculateMode == RecalculateMode.UpdateNormalAndTangentPerFrame)
				{
					IsWriteMeshTangent = true;
				}
				IsChangePosition = false;
				if (num != 0 && IsSkinning && IsChangeBoneWeights)
				{
					IsWriteMeshBoneWeight = true;
					IsChangeBoneWeights = false;
				}
			}
		}

		internal override void NormalWriting(int bufferIndex)
		{
			if (IsWriteMeshPosition)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.CopyToRenderMeshLocalPositionData(mesh: cloneMesh, renderMeshIndex: MeshIndex, bufferIndex: bufferIndex);
				if (IsWriteMeshNormal || IsWriteMeshTangent)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.CopyToRenderMeshLocalNormalTangentData(tangent: IsWriteMeshTangent, normal: IsWriteMeshNormal, mesh: cloneMesh, renderMeshIndex: MeshIndex, bufferIndex: bufferIndex);
				}
			}
			if (!IsWriteMeshBoneWeight)
			{
				return;
			}
			CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.CopyToRenderMeshBoneWeightData(sharedMesh: sharedMesh, mesh: cloneMesh, renderMeshIndex: MeshIndex, bufferIndex: bufferIndex);
			global::UnityEngine.GraphicsBuffer graphicsBuffer = vertexBuffer;
			if (graphicsBuffer != null)
			{
				graphicsBuffer.Release();
				global::UnityEngine.GraphicsBuffer graphicsBuffer2 = vertexBuffer;
				if (graphicsBuffer2 == null)
				{
					vertexBuffer = null;
					return;
				}
				graphicsBuffer2.Dispose();
			}
			vertexBuffer = null;
		}

		public void ChangeNormalTangentUpdateMode()
		{
			IsChangeNormalTangent = true;
		}

		public void ReplaceBone<T>(global::System.Collections.Generic.Dictionary<T, global::UnityEngine.Transform> boneReplaceDict) where T : class
		{
			global::UnityEngine.Transform[] array = originalBones;
			if (array != null)
			{
				for (long num = 0L; num < array.Length; num++)
				{
					global::UnityEngine.Transform replaceBone = MeshUtility.GetReplaceBone(array[(nint)num], boneReplaceDict);
					if (replaceBone is not null)
					{
						object obj = replaceBone;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array[(nint)num] = replaceBone;
					array = originalBones;
				}
			}
			global::UnityEngine.Transform[] array2 = boneList;
			if (array2 == null)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				if (num2 >= array2.Length)
				{
					return;
				}
				global::UnityEngine.Transform replaceBone2 = MeshUtility.GetReplaceBone(array2[(nint)num2], boneReplaceDict);
				if (replaceBone2 is not null)
				{
					object obj2 = replaceBone2;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						break;
					}
				}
				array2[(nint)num2] = replaceBone2;
				array2 = boneList;
				num2++;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		public global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> GetUsedBones()
		{
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> hashSet = new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>();
			global::UnityEngine.Transform[] array = originalBones;
			if (array != null)
			{
				int num = array.Length;
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (hashSet == null)
						{
							throw new global::System.NullReferenceException();
						}
						bool flag = hashSet.Add(array[(nint)num2]);
						int num4 = array.Length;
						if (num2 + 1L >= num4)
						{
							break;
						}
						num2++;
						num3 = (uint)num4;
					}
				}
			}
			global::UnityEngine.Transform[] array2 = boneList;
			if (array2 != null)
			{
				int num5 = array2.Length;
				if (num5 < 1)
				{
					return hashSet;
				}
				long num6 = 0L;
				uint num7 = (uint)num5;
				while (true)
				{
					if ((uint)num6 >= num7)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (hashSet == null)
					{
						throw new global::System.NullReferenceException();
					}
					bool flag2 = hashSet.Add(array2[(nint)num6]);
					int num8 = array2.Length;
					if (num6 + 1L >= num8)
					{
						break;
					}
					num6++;
					num7 = (uint)num8;
				}
				return hashSet;
			}
			return hashSet;
		}

		public override int GetEditorPositionNormalTangent(out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wtanList)
		{
			wposList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wnorList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wtanList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			if (global::UnityEngine.Application.isPlaying)
			{
				if (!status.IsDispose)
				{
					if (!IsMeshUse())
					{
						return 0;
					}
					if (TargetObject == null)
					{
						return 0;
					}
					global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[VertexCount];
					global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[VertexCount];
					global::UnityEngine.Vector3[] array3 = new global::UnityEngine.Vector3[VertexCount];
					global::UnityEngine.Transform target = ((!skinMeshRenderer) ? TargetObject.transform : skinMeshRenderer.rootBone);
					CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.CopyToRenderMeshWorldData(MeshIndex, target, array, array2, array3);
					wposList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(array);
					wnorList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(array2);
					wtanList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(array3);
					return VertexCount;
				}
				return 0;
			}
			if (TargetObject == null)
			{
				return 0;
			}
			bool flag = MeshUtility.CalcMeshWorldPositionNormalTangent(TargetObject.GetComponent<global::UnityEngine.Renderer>(), sharedMesh, out wposList, out wnorList, out wtanList);
			return wposList.Count;
		}

		public override global::System.Collections.Generic.List<int> GetEditorTriangleList()
		{
			if ((bool)sharedMesh)
			{
				return new global::System.Collections.Generic.List<int>(sharedMesh.triangles);
			}
			return null;
		}

		public override global::System.Collections.Generic.List<int> GetEditorLineList()
		{
			return null;
		}

		public global::System.Collections.Generic.List<int> GetEditorUseList()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				if (!IsMeshUse())
				{
					return null;
				}
				return CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.GetVertexUseList(MeshIndex);
			}
			return null;
		}

		public override int GetVersion()
		{
			return 2;
		}

		public override Define.Error VerifyData()
		{
			Define.Error error = base.VerifyData();
			if (error == Define.Error.None)
			{
				if (sharedMesh == null)
				{
					error = Define.Error.SharedMeshNull;
				}
				else if (sharedMesh.isReadable)
				{
					global::UnityEngine.Mesh targetSharedMesh = GetTargetSharedMesh();
					error = ((!(MeshData != null)) ? ((sharedMesh.vertexCount >= 65536) ? Define.Error.MeshVertexCount65535Over : Define.Error.None) : ((targetSharedMesh != null) ? ((MeshData.vertexCount != targetSharedMesh.vertexCount) ? Define.Error.SharedMeshDifferentVertexCount : ((sharedMesh.vertexCount >= 65536) ? Define.Error.MeshVertexCount65535Over : Define.Error.None)) : ((sharedMesh.vertexCount >= 65536) ? Define.Error.MeshVertexCount65535Over : Define.Error.None)));
				}
				else
				{
					error = Define.Error.SharedMeshCannotRead;
				}
			}
			return error;
		}

		private global::UnityEngine.Mesh GetTargetSharedMesh()
		{
			if (!(TargetObject == null))
			{
				global::UnityEngine.Renderer component = TargetObject.GetComponent<global::UnityEngine.Renderer>();
				if (component == null)
				{
					return null;
				}
				if (component is not null && component is global::UnityEngine.SkinnedMeshRenderer)
				{
					return (component as global::UnityEngine.SkinnedMeshRenderer).sharedMesh;
				}
				meshFilter = TargetObject.GetComponent<global::UnityEngine.MeshFilter>();
				return meshFilter.sharedMesh;
			}
			return null;
		}

		public override string GetInformation()
		{
			StaticStringBuilder.Clear();
			Define.Error error = VerifyData();
			object[] array5;
			global::System.Text.StringBuilder stringBuilder9;
			if (error != Define.Error.EmptyData)
			{
				if (error == Define.Error.None)
				{
					object[] array = new object[2];
					string text;
					if ("Active: " != null)
					{
						if (!("Active: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text = "Active: ";
					}
					else
					{
						text = null;
					}
					array[0] = text;
					array[1] = status.IsActive;
					global::System.Text.StringBuilder stringBuilder = StaticStringBuilder.AppendLine(array);
					global::System.Text.StringBuilder stringBuilder2 = StaticStringBuilder.AppendLine($"Visible: {Parent.IsVisible}");
					global::System.Text.StringBuilder stringBuilder3 = StaticStringBuilder.AppendLine($"Calculation:{Parent.IsCalculate}");
					object[] array2 = new object[2];
					string text2;
					if ("Skinning: " != null)
					{
						if (!("Skinning: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text2 = "Skinning: ";
					}
					else
					{
						text2 = null;
					}
					array2[0] = text2;
					array2[1] = MeshData.isSkinning;
					global::System.Text.StringBuilder stringBuilder4 = StaticStringBuilder.AppendLine(array2);
					object[] array3 = new object[2];
					string text3;
					if ("Vertex: " != null)
					{
						if (!("Vertex: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text3 = "Vertex: ";
					}
					else
					{
						text3 = null;
					}
					array3[0] = text3;
					array3[1] = MeshData.vertexCount;
					global::System.Text.StringBuilder stringBuilder5 = StaticStringBuilder.AppendLine(array3);
					object[] array4 = new object[2];
					string text4;
					if ("Triangle: " != null)
					{
						if (!("Triangle: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text4 = "Triangle: ";
					}
					else
					{
						text4 = null;
					}
					array4[0] = text4;
					array4[1] = MeshData.triangleCount;
					global::System.Text.StringBuilder stringBuilder6 = StaticStringBuilder.AppendLine(array4);
					array5 = new object[2];
					string text5;
					if ("Bone: " != null)
					{
						if (!("Bone: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text5 = "Bone: ";
					}
					else
					{
						text5 = null;
					}
					array5[0] = text5;
					object obj6 = MeshData.boneCount;
					if (obj6 != null)
					{
						if (!(obj6 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array5[1] = obj6;
					}
					else
					{
						array5[1] = obj6;
					}
					stringBuilder9 = StaticStringBuilder.Append(array5);
					return StaticStringBuilder.ToString();
				}
				object[] array6 = new object[1];
				string text6;
				if ("This mesh data is Invalid!" != null)
				{
					if (!("This mesh data is Invalid!" is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text6 = "This mesh data is Invalid!";
				}
				else
				{
					text6 = null;
				}
				array6[0] = text6;
				global::System.Text.StringBuilder stringBuilder7 = StaticStringBuilder.AppendLine(array6);
				bool isPlaying = global::UnityEngine.Application.isPlaying;
				object[] array7 = new object[1];
				string text7 = ((!isPlaying) ? "Please create the mesh data." : "Execution stopped.");
				if (text7 == null)
				{
					text7 = null;
				}
				array7[0] = text7;
				global::System.Text.StringBuilder stringBuilder8 = StaticStringBuilder.AppendLine(array7);
				array5 = new object[1];
			}
			else
			{
				array5 = new object[1];
				error = Define.Error.EmptyData;
			}
			string errorMessage = Define.GetErrorMessage(error);
			if (array5 == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (errorMessage != null)
			{
				object obj9 = errorMessage;
				if (((!array5.GetType().GetElementType().IsInstanceOfType(obj9)) ? null : obj9) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array5[0] = errorMessage;
			}
			else
			{
				array5[0] = errorMessage;
			}
			stringBuilder9 = StaticStringBuilder.Append(array5);
			return StaticStringBuilder.ToString();
		}
	}
}
