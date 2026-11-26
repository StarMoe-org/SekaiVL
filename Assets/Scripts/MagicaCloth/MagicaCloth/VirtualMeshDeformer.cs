using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MagicaCloth
{
	[global::System.SerializableAttribute]
	public class VirtualMeshDeformer : BaseMeshDeformer, IBoneReplace
	{
		private const int DATA_VERSION = 1;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::MagicaCloth.MagicaRenderDeformer> renderDeformerList = new global::System.Collections.Generic.List<global::MagicaCloth.MagicaRenderDeformer>();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<int> renderDeformerHashList = new global::System.Collections.Generic.List<int>();

		[global::UnityEngine.SerializeField]
		private int renderDeformerVersion;

		[global::UnityEngine.RangeAttribute(0f, 0.3f)]
		[global::UnityEngine.SerializeField]
		private float mergeVertexDistance = 0.001f;

		[global::UnityEngine.RangeAttribute(0f, 0.3f)]
		[global::UnityEngine.SerializeField]
		private float mergeTriangleDistance;

		[global::UnityEngine.RangeAttribute(10f, 90f)]
		[global::UnityEngine.SerializeField]
		private float sameSurfaceAngle = 80f;

		[global::UnityEngine.SerializeField]
		private bool useSkinning = true;

		[global::UnityEngine.RangeAttribute(1f, 4f)]
		[global::UnityEngine.SerializeField]
		private int maxWeightCount = 4;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(1f, 5f)]
		private float weightPow = 3f;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Transform> boneList = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();

		private global::System.Collections.Generic.List<int> sharedChildMeshIndexList = new global::System.Collections.Generic.List<int>();

		public float MergeVertexDistance => mergeVertexDistance;

		public float MergeTriangleDistance => mergeTriangleDistance;

		public float SameSurfaceAngle => sameSurfaceAngle;

		public int MaxWeightCount
		{
			get
			{
				if (useSkinning)
				{
					if (mergeVertexDistance <= 0.001f)
					{
						if (!(mergeTriangleDistance <= 0.001f))
						{
							return maxWeightCount;
						}
						return 1;
					}
					return maxWeightCount;
				}
				return 1;
			}
		}

		public float WeightPow => weightPow;

		public int RenderDeformerCount => renderDeformerList.Count;

		public override int GetDataHash()
		{
			int num = base.GetDataHash();
			return RenderDeformerCount.GetDataHash() + num + renderDeformerList.GetDataHash() + BoneCount.GetDataHash() + boneList.GetDataHash();
		}

		protected override void OnInit()
		{
			base.OnInit();
			if (status.IsInitError)
			{
				return;
			}
			if (!(MeshData == null))
			{
				if (MeshData.VerifyData() != Define.Error.None)
				{
					status.SetInitError();
					return;
				}
				MeshData meshData = MeshData;
				for (int num = 0; num < meshData.ChildCount; num++)
				{
					if (renderDeformerList[num] == null)
					{
						status.SetInitError();
						return;
					}
					MagicaRenderDeformer magicaRenderDeformer = renderDeformerList[num];
					if (magicaRenderDeformer == null)
					{
						status.SetInitError();
						return;
					}
					magicaRenderDeformer.Init();
					if (magicaRenderDeformer.Deformer.Status.IsInitError)
					{
						status.SetInitError();
						return;
					}
					meshData = MeshData;
				}
				VertexCount = MeshData.vertexCount;
				TriangleCount = MeshData.triangleCount;
				int vertexToTriangleIndexCount = ((MeshData.vertexToTriangleIndexList != null) ? MeshData.vertexToTriangleIndexList.Length : 0);
				int saveDataHash = MeshData.SaveDataHash;
				bool flag = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.IsEmptySharedVirtualMesh(saveDataHash);
				PhysicsManagerMeshData mesh = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh;
				int vertexCount = MeshData.vertexCount;
				int weightCount = MeshData.vertexWeightList?.Length ?? 0;
				int boneCount = MeshData.boneCount;
				MeshData meshData2 = MeshData;
				MeshIndex = mesh.AddVirtualMesh(saveDataHash, vertexCount, weightCount, boneCount, meshData2.triangleCount, vertexToTriangleIndexCount, TargetObject.transform);
				SkinningVertexCount = MeshData.vertexCount;
				if (flag)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetSharedVirtualMeshData(MeshIndex, MeshData.vertexInfoList, MeshData.vertexWeightList, MeshData.uvList, MeshData.triangleList, MeshData.vertexToTriangleInfoList, MeshData.vertexToTriangleIndexList);
				}
				MeshData meshData3 = MeshData;
				for (int num2 = 0; num2 < meshData3.ChildCount; num2++)
				{
					MeshData.ChildData childData = MeshData.childDataList[num2];
					bool flag2 = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.IsEmptySharedChildMesh((long)saveDataHash << num2 + 16);
					int num3 = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.AddSharedChildMesh((long)saveDataHash << num2 + 16, MeshIndex, childData.vertexCount, childData.vertexWeightList.Length);
					if (flag2)
					{
						CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetSharedChildMeshData(num3, childData.vertexInfoList, childData.vertexWeightList);
					}
					sharedChildMeshIndexList.Add(num3);
					meshData3 = MeshData;
				}
			}
			else
			{
				status.SetInitError();
			}
		}

		public override void Dispose()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				if (!CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.ExistsVirtualMesh(MeshIndex))
				{
					base.Dispose();
					return;
				}
				foreach (int sharedChildMeshIndex in sharedChildMeshIndexList)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.RemoveSharedChildMesh(sharedChildMeshIndex);
				}
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.RemoveVirtualMesh(MeshIndex);
			}
			base.Dispose();
		}

		protected override void OnActive()
		{
			if (status.IsInitSuccess)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.AddVirtualMeshBone(boneList: boneList, virtualMeshIndex: MeshIndex);
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetVirtualMeshActive(MeshIndex, sw: true);
			}
		}

		protected override void OnInactive()
		{
			if (status.IsInitSuccess && CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.SetVirtualMeshActive(MeshIndex, sw: false);
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.RemoveVirtualMeshBone(MeshIndex);
			}
		}

		internal override void MeshCalculation(int bufferIndex)
		{
		}

		internal override void NormalWriting(int bufferIndex)
		{
		}

		public void ReplaceBone<T>(global::System.Collections.Generic.Dictionary<T, global::UnityEngine.Transform> boneReplaceDict) where T : class
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = boneList;
			for (int num = 0; num < list.Count; num++)
			{
				list[num] = MeshUtility.GetReplaceBone(list[num], boneReplaceDict);
				list = boneList;
			}
		}

		public global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> GetUsedBones()
		{
			return new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>(boneList);
		}

		public BaseMeshDeformer GetDeformer()
		{
			return this;
		}

		public MagicaRenderDeformer GetRenderDeformer(int index)
		{
			return renderDeformerList[index];
		}

		public int GetRenderMeshDeformerIndex(RenderMeshDeformer deformer)
		{
			return renderDeformerList.FindIndex((MagicaRenderDeformer d) => d.Deformer == deformer);
		}

		public global::System.Collections.Generic.List<global::MagicaCloth.MeshData> GetRenderDeformerMeshList()
		{
			global::System.Collections.Generic.List<global::MagicaCloth.MeshData> list = new global::System.Collections.Generic.List<global::MagicaCloth.MeshData>();
			global::System.Collections.Generic.List<global::MagicaCloth.MagicaRenderDeformer> list2 = renderDeformerList;
			for (int num = 0; num < list2.Count; num++)
			{
				list.Add((list2[num] != null) ? renderDeformerList[num].Deformer.MeshData : null);
				list2 = renderDeformerList;
			}
			return list;
		}

		public override bool IsMeshUse()
		{
			if (status.IsInitSuccess)
			{
				return CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.IsUseVirtualMesh(MeshIndex);
			}
			return false;
		}

		public override bool IsActiveMesh()
		{
			if (status.IsInitSuccess)
			{
				return CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.IsActiveVirtualMesh(MeshIndex);
			}
			return false;
		}

		public override void AddUseMesh(object parent)
		{
			if (status.IsInitSuccess)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.AddUseVirtualMesh(MeshIndex);
				global::System.Collections.Generic.List<global::MagicaCloth.MagicaRenderDeformer> list = renderDeformerList;
				for (int num = 0; num < list.Count; num++)
				{
					list[num].Deformer.AddUseMesh(this);
					list = renderDeformerList;
				}
			}
		}

		public override void RemoveUseMesh(object parent)
		{
			if (status.IsInitSuccess)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.RemoveUseVirtualMesh(MeshIndex);
				global::System.Collections.Generic.List<global::MagicaCloth.MagicaRenderDeformer> list = renderDeformerList;
				for (int num = 0; num < list.Count; num++)
				{
					list[num].Deformer.RemoveUseMesh(this);
					list = renderDeformerList;
				}
			}
		}

		public override bool AddUseVertex(int vindex, bool fix)
		{
			if (status.IsInitSuccess)
			{
				return CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.AddUseVirtualVertex(MeshIndex, vindex, fix);
			}
			return false;
		}

		public override bool RemoveUseVertex(int vindex, bool fix)
		{
			if (status.IsInitSuccess)
			{
				return CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.RemoveUseVirtualVertex(MeshIndex, vindex, fix);
			}
			return false;
		}

		public override void ResetFuturePrediction()
		{
			CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.ResetFuturePredictionVirtualMeshBone(MeshIndex);
		}

		public override void ChangeUseUnityPhysics(bool sw)
		{
			if (status.IsInitSuccess)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.ChangeVirtualMeshUseUnityPhysics(MeshIndex, sw);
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
				mesh.SetVirtualMeshFlag(MeshIndex, 32u, !sw);
			}
		}

		public override int GetEditorPositionNormalTangent(out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wtanList)
		{
			wposList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wnorList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wtanList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			if (global::UnityEngine.Application.isPlaying)
			{
				if (IsMeshUse())
				{
					global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[VertexCount];
					global::UnityEngine.Vector3[] array2 = new global::UnityEngine.Vector3[VertexCount];
					global::UnityEngine.Vector3[] array3 = new global::UnityEngine.Vector3[VertexCount];
					CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.CopyToVirtualMeshWorldData(MeshIndex, array, array2, array3);
					wposList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(array);
					wnorList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(array2);
					wtanList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>(array3);
					return VertexCount;
				}
				return 0;
			}
			if (MeshData == null)
			{
				return 0;
			}
			if (TargetObject == null)
			{
				return 0;
			}
			if (boneList.Count == 0)
			{
				return 0;
			}
			bool flag = MeshUtility.CalcMeshWorldPositionNormalTangent(MeshData, boneList, out wposList, out wnorList, out wtanList);
			return MeshData.vertexCount;
		}

		public override global::System.Collections.Generic.List<int> GetEditorTriangleList()
		{
			if (MeshData != null)
			{
				if (MeshData.triangleList == null)
				{
					return null;
				}
				return new global::System.Collections.Generic.List<int>(MeshData.triangleList);
			}
			return null;
		}

		public override global::System.Collections.Generic.List<int> GetEditorLineList()
		{
			if (MeshData != null)
			{
				if (MeshData.lineList == null)
				{
					return null;
				}
				return new global::System.Collections.Generic.List<int>(MeshData.lineList);
			}
			return null;
		}

		public override int GetVersion()
		{
			return 1;
		}

		public override void CreateVerifyData()
		{
			dataHash = GetDataHash();
			int version = GetVersion();
			global::System.Collections.Generic.List<int> list = renderDeformerHashList;
			dataVersion = version;
			list.Clear();
			global::System.Collections.Generic.List<global::MagicaCloth.MagicaRenderDeformer> list2 = renderDeformerList;
			renderDeformerVersion = 0;
			foreach (MagicaRenderDeformer item in list2)
			{
				global::System.Collections.Generic.List<int> list3 = renderDeformerHashList;
				if (list3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				list3.Add(item.SaveDataHash);
				renderDeformerVersion = item.SaveDataVersion;
			}
		}

		public override Define.Error VerifyData()
		{
			Define.Error error = base.VerifyData();
			if (error == Define.Error.None)
			{
				global::System.Collections.Generic.List<global::MagicaCloth.MagicaRenderDeformer> list = renderDeformerList;
				if (list.Count != 0)
				{
					foreach (MagicaRenderDeformer item in list)
					{
						if (item == null)
						{
							error = Define.Error.DeformerNull;
						}
						else
						{
							error = item.VerifyData();
							if (error == Define.Error.None)
							{
								continue;
							}
						}
						return error;
					}
					global::System.Collections.Generic.List<int> list2 = renderDeformerHashList;
					global::System.Collections.Generic.List<global::MagicaCloth.MagicaRenderDeformer> list3 = renderDeformerList;
					int count = list2.Count;
					if (count == list3.Count)
					{
						if (count < 1)
						{
							goto IL_028d;
						}
						int num = 0;
						while (true)
						{
							MagicaRenderDeformer magicaRenderDeformer = renderDeformerList[num];
							global::System.Collections.Generic.List<int> list4 = renderDeformerHashList;
							if (magicaRenderDeformer.SaveDataHash != list4[num])
							{
								break;
							}
							if (magicaRenderDeformer.SaveDataVersion != renderDeformerVersion)
							{
								error = Define.Error.DeformerVersionMismatch;
								return error;
							}
							if (num + 1 >= renderDeformerHashList.Count)
							{
								goto IL_028d;
							}
							num++;
						}
						error = Define.Error.DeformerHashMismatch;
					}
					else
					{
						error = Define.Error.DeformerCountMismatch;
					}
				}
				else
				{
					error = Define.Error.DeformerCountZero;
				}
			}
			return error;
			IL_028d:
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list5 = boneList;
			if (list5.Count != 0)
			{
				foreach (global::UnityEngine.Transform item2 in list5)
				{
					if (!(item2 == null))
					{
						continue;
					}
					error = Define.Error.BoneListNull;
					return error;
				}
				error = ((renderDeformerList.Count != MeshData.ChildCount) ? Define.Error.DeformerCountMismatch : Define.Error.None);
			}
			else
			{
				error = Define.Error.BoneListZero;
			}
			return error;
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
					if ("Vertex: " != null)
					{
						if (!("Vertex: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text2 = "Vertex: ";
					}
					else
					{
						text2 = null;
					}
					array2[0] = text2;
					array2[1] = MeshData.vertexCount;
					global::System.Text.StringBuilder stringBuilder4 = StaticStringBuilder.AppendLine(array2);
					object[] array3 = new object[2];
					string text3;
					if ("Line: " != null)
					{
						if (!("Line: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text3 = "Line: ";
					}
					else
					{
						text3 = null;
					}
					array3[0] = text3;
					array3[1] = MeshData.lineCount;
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
				string text7 = ((!isPlaying) ? "Please recreate the mesh data." : "Execution stopped.");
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
