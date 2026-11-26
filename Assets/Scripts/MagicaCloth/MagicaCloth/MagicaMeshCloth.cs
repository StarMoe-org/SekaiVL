using System;
using System.Collections.Generic;
using System.Text;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	[global::UnityEngine.HelpURLAttribute("https://magicasoft.jp/magica-cloth-mesh-cloth/")]
	[global::UnityEngine.AddComponentMenu("MagicaCloth/MagicaMeshCloth", 100)]
	public class MagicaMeshCloth : BaseCloth
	{
		private const int DATA_VERSION = 7;

		private const int ERR_DATA_VERSION = 3;

		[global::UnityEngine.SerializeField]
		private MagicaVirtualDeformer virtualDeformer;

		[global::UnityEngine.SerializeField]
		private int virtualDeformerHash;

		[global::UnityEngine.SerializeField]
		private int virtualDeformerVersion;

		public VirtualMeshDeformer Deformer
		{
			get
			{
				if (virtualDeformer != null)
				{
					return virtualDeformer.Deformer;
				}
				return null;
			}
		}

		public override ComponentType GetComponentType()
		{
			return ComponentType.MeshCloth;
		}

		public override int GetDataHash()
		{
			int num = base.GetDataHash();
			return virtualDeformer.GetDataHash() + num;
		}

		protected override void Reset()
		{
			base.Reset();
			ResetParams();
		}

		protected override void OnValidate()
		{
			base.OnValidate();
		}

		protected override void OnInit()
		{
			base.OnInit();
		}

		protected override void OnActive()
		{
			base.OnActive();
		}

		protected override void OnInactive()
		{
			base.OnInactive();
		}

		protected override void OnDispose()
		{
			base.OnDispose();
		}

		protected override uint UserFlag(int index)
		{
			return 0u;
		}

		protected override global::UnityEngine.Transform UserTransform(int index)
		{
			return null;
		}

		protected override global::Unity.Mathematics.float3 UserTransformLocalPosition(int vindex)
		{
			return default;
		}

		protected override global::Unity.Mathematics.quaternion UserTransformLocalRotation(int vindex)
		{
			return global::Unity.Mathematics.quaternion.identity;
		}

		public override bool IsRequiresDeformer()
		{
			return true;
		}

		public override BaseMeshDeformer GetDeformer()
		{
			return Deformer;
		}

		protected override MeshData GetMeshData()
		{
			return Deformer.MeshData;
		}

		protected override void WorkerInit()
		{
			MeshParticleWorker meshParticleWorker = CreateSingleton<MagicaPhysicsManager>.Instance.Compute.MeshParticleWorker;
			PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.GetVirtualMeshInfo(Deformer.MeshIndex);
			ClothData clothData = ClothData;
			if (clothData.VertexUseCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::System.Collections.Generic.List<int> useVertexList = clothData.useVertexList;
				int startIndex = particleChunk.startIndex;
				int num2 = useVertexList[num];
				if ((uint)(num + startIndex) >> 31 << 31 == 0)
				{
					meshParticleWorker.Add(teamId, num2 + virtualMeshInfo.vertexChunk.startIndex, num + startIndex);
				}
				if (num + 1 >= clothData.VertexUseCount)
				{
					break;
				}
				num++;
			}
		}

		protected override void SetDeformerUseVertex(bool sw, BaseMeshDeformer deformer)
		{
			ClothData clothData = ClothData;
			if (clothData.VertexUseCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				if (!ClothData.IsInvalidVertex(num))
				{
					int vindex = clothData.useVertexList[num];
					bool flag = ClothData.IsMoveVertex(num);
					if (sw)
					{
						bool flag2 = deformer.AddUseVertex(vindex, !flag);
					}
					else
					{
						bool flag3 = deformer.RemoveUseVertex(vindex, !flag);
					}
				}
				if (num + 1 >= clothData.VertexUseCount)
				{
					break;
				}
				num++;
			}
		}

		protected override void ChangeUseUnityPhysics(bool sw)
		{
			base.ChangeUseUnityPhysics(sw);
			virtualDeformer?.SetUseUnityPhysics(sw);
		}

		public override int GetVersion()
		{
			return 7;
		}

		public override int GetErrorVersion()
		{
			return 3;
		}

		public override void CreateVerifyData()
		{
			base.CreateVerifyData();
			MagicaVirtualDeformer magicaVirtualDeformer = virtualDeformer;
			int saveDataHash = magicaVirtualDeformer.SaveDataHash;
			int saveDataVersion = magicaVirtualDeformer.SaveDataVersion;
			virtualDeformerHash = saveDataHash;
			virtualDeformerVersion = saveDataVersion;
		}

		public override Define.Error VerifyData()
		{
			Define.Error error = base.VerifyData();
			if (error == Define.Error.None)
			{
				if (ClothData == null)
				{
					error = Define.Error.ClothDataNull;
				}
				else if (virtualDeformer == null)
				{
					error = Define.Error.DeformerNull;
				}
				else
				{
					error = virtualDeformer.VerifyData();
					if (error != Define.Error.None)
					{
						return error;
					}
					MagicaVirtualDeformer magicaVirtualDeformer = virtualDeformer;
					error = ((virtualDeformerHash != magicaVirtualDeformer.SaveDataHash) ? Define.Error.DeformerHashMismatch : ((virtualDeformerVersion != magicaVirtualDeformer.SaveDataVersion) ? Define.Error.DeformerVersionMismatch : Define.Error.None));
				}
			}
			return error;
		}

		public override string GetInformation()
		{
			StaticStringBuilder.Clear();
			Define.Error error = VerifyData();
			object[] array12;
			global::System.Text.StringBuilder stringBuilder16;
			if (error != Define.Error.EmptyData)
			{
				if (error == Define.Error.None)
				{
					ClothData clothData = ClothData;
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
					global::System.Text.StringBuilder stringBuilder2 = StaticStringBuilder.AppendLine($"Visible: {IsVisible}");
					global::System.Text.StringBuilder stringBuilder3 = StaticStringBuilder.AppendLine($"Calculation:{IsCalculate}");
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
					array2[1] = clothData.VertexUseCount;
					global::System.Text.StringBuilder stringBuilder4 = StaticStringBuilder.AppendLine(array2);
					object[] array3 = new object[2];
					string text3;
					if ("Clamp Distance: " != null)
					{
						if (!("Clamp Distance: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text3 = "Clamp Distance: ";
					}
					else
					{
						text3 = null;
					}
					array3[0] = text3;
					array3[1] = clothData.ClampDistanceConstraintCount;
					global::System.Text.StringBuilder stringBuilder5 = StaticStringBuilder.AppendLine(array3);
					object[] array4 = new object[2];
					string text4;
					if ("Clamp Position: " != null)
					{
						if (!("Clamp Position: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text4 = "Clamp Position: ";
					}
					else
					{
						text4 = null;
					}
					array4[0] = text4;
					array4[1] = (clothParams.UseClampPositionLength ? clothData.VertexUseCount : 0);
					global::System.Text.StringBuilder stringBuilder6 = StaticStringBuilder.AppendLine(array4);
					object[] array5 = new object[4];
					string text5;
					if ("Clamp Rotation [" != null)
					{
						if (!("Clamp Rotation [" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text5 = "Clamp Rotation [";
					}
					else
					{
						text5 = null;
					}
					array5[0] = text5;
					array5[1] = clothData.clampRotationAlgorithm;
					string text6;
					if ("] : " != null)
					{
						if (!("] : " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text6 = "] : ";
					}
					else
					{
						text6 = null;
					}
					array5[2] = text6;
					array5[3] = clothData.GetClampRotationCount();
					global::System.Text.StringBuilder stringBuilder7 = StaticStringBuilder.AppendLine(array5);
					object[] array6 = new object[2];
					string text7;
					if ("Struct Distance: " != null)
					{
						if (!("Struct Distance: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text7 = "Struct Distance: ";
					}
					else
					{
						text7 = null;
					}
					array6[0] = text7;
					int structDistanceConstraintCount = clothData.StructDistanceConstraintCount;
					array6[1] = (int)((uint)((structDistanceConstraintCount < 0) ? (structDistanceConstraintCount + 1) : structDistanceConstraintCount) >> 1 << 1) >> 1;
					global::System.Text.StringBuilder stringBuilder8 = StaticStringBuilder.AppendLine(array6);
					object[] array7 = new object[2];
					string text8;
					if ("Bend Distance: " != null)
					{
						if (!("Bend Distance: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text8 = "Bend Distance: ";
					}
					else
					{
						text8 = null;
					}
					array7[0] = text8;
					int bendDistanceConstraintCount = clothData.BendDistanceConstraintCount;
					array7[1] = (int)((uint)((bendDistanceConstraintCount < 0) ? (bendDistanceConstraintCount + 1) : bendDistanceConstraintCount) >> 1 << 1) >> 1;
					global::System.Text.StringBuilder stringBuilder9 = StaticStringBuilder.AppendLine(array7);
					object[] array8 = new object[2];
					string text9;
					if ("Near Distance: " != null)
					{
						if (!("Near Distance: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text9 = "Near Distance: ";
					}
					else
					{
						text9 = null;
					}
					array8[0] = text9;
					int nearDistanceConstraintCount = clothData.NearDistanceConstraintCount;
					array8[1] = (int)((uint)((nearDistanceConstraintCount < 0) ? (nearDistanceConstraintCount + 1) : nearDistanceConstraintCount) >> 1 << 1) >> 1;
					global::System.Text.StringBuilder stringBuilder10 = StaticStringBuilder.AppendLine(array8);
					object[] array9 = new object[4];
					string text10;
					if ("Restore Rotation [" != null)
					{
						if (!("Restore Rotation [" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text10 = "Restore Rotation [";
					}
					else
					{
						text10 = null;
					}
					array9[0] = text10;
					array9[1] = clothData.restoreRotationAlgorithm;
					string text11;
					if ("] : " != null)
					{
						if (!("] : " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text11 = "] : ";
					}
					else
					{
						text11 = null;
					}
					array9[2] = text11;
					array9[3] = clothData.GetRestoreRotationCount();
					global::System.Text.StringBuilder stringBuilder11 = StaticStringBuilder.AppendLine(array9);
					object[] array10 = new object[4];
					string text12;
					if ("Triangle Bend [" != null)
					{
						if (!("Triangle Bend [" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text12 = "Triangle Bend [";
					}
					else
					{
						text12 = null;
					}
					array10[0] = text12;
					array10[1] = clothData.triangleBendAlgorithm;
					string text13;
					if ("] : " != null)
					{
						if (!("] : " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text13 = "] : ";
					}
					else
					{
						text13 = null;
					}
					array10[2] = text13;
					array10[3] = clothData.TriangleBendConstraintCount;
					global::System.Text.StringBuilder stringBuilder12 = StaticStringBuilder.AppendLine(array10);
					object[] array11 = new object[2];
					string text14;
					if ("Collider: " != null)
					{
						if (!("Collider: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text14 = "Collider: ";
					}
					else
					{
						text14 = null;
					}
					array11[0] = text14;
					array11[1] = teamData.ColliderCount;
					global::System.Text.StringBuilder stringBuilder13 = StaticStringBuilder.AppendLine(array11);
					array12 = new object[2];
					string text15;
					if ("Line Rotation: " != null)
					{
						if (!("Line Rotation: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text15 = "Line Rotation: ";
					}
					else
					{
						text15 = null;
					}
					array12[0] = text15;
					object obj16 = clothData.LineRotationWorkerCount;
					if (obj16 != null)
					{
						if (!(obj16 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array12[1] = obj16;
					}
					else
					{
						array12[1] = obj16;
					}
					stringBuilder16 = StaticStringBuilder.Append(array12);
					return StaticStringBuilder.ToString();
				}
				object[] array13 = new object[1];
				string text16;
				if ("This mesh cloth is in a state error!" != null)
				{
					if (!("This mesh cloth is in a state error!" is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text16 = "This mesh cloth is in a state error!";
				}
				else
				{
					text16 = null;
				}
				array13[0] = text16;
				global::System.Text.StringBuilder stringBuilder14 = StaticStringBuilder.AppendLine(array13);
				bool isPlaying = global::UnityEngine.Application.isPlaying;
				object[] array14 = new object[1];
				string text17 = ((!isPlaying) ? "Please recreate the cloth data." : "Execution stopped.");
				if (text17 == null)
				{
					text17 = null;
				}
				array14[0] = text17;
				global::System.Text.StringBuilder stringBuilder15 = StaticStringBuilder.AppendLine(array14);
				array12 = new object[1];
			}
			else
			{
				array12 = new object[1];
				error = Define.Error.EmptyData;
			}
			string errorMessage = Define.GetErrorMessage(error);
			if (array12 == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (errorMessage != null)
			{
				object obj19 = errorMessage;
				if (((!array12.GetType().GetElementType().IsInstanceOfType(obj19)) ? null : obj19) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array12[0] = errorMessage;
			}
			else
			{
				array12[0] = errorMessage;
			}
			stringBuilder16 = StaticStringBuilder.Append(array12);
			return StaticStringBuilder.ToString();
		}

		public bool IsValidPointSelect()
		{
			if (ClothSelection == null)
			{
				return false;
			}
			return Deformer.MeshData.ChildCount == ClothSelection.DeformerCount;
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

		public override global::System.Collections.Generic.List<int> GetSelectionList()
		{
			if (ClothSelection != null)
			{
				if (!(virtualDeformer != null))
				{
					return null;
				}
				if (!(Deformer.MeshData != null))
				{
					return null;
				}
				return ClothSelection.GetSelectionData(Deformer.MeshData, Deformer.GetRenderDeformerMeshList());
			}
			return null;
		}

		public override global::System.Collections.Generic.List<int> GetUseList()
		{
			global::System.Collections.Generic.List<int> list;
			if (!global::UnityEngine.Application.isPlaying)
			{
				list = null;
			}
			else
			{
				if (!(virtualDeformer != null))
				{
					return null;
				}
				if (Deformer != null)
				{
					PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.GetVirtualMeshInfo(Deformer.MeshIndex);
					FixedChunkNativeArray<byte> virtualVertexUseList = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.virtualVertexUseList;
					list = new global::System.Collections.Generic.List<int>();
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
				}
				else
				{
					list = null;
				}
			}
			return list;
		}

		public override global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject> GetAllShareDataObject()
		{
			global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject> allShareDataObject = base.GetAllShareDataObject();
			if (Deformer != null)
			{
				allShareDataObject.Add(Deformer.MeshData);
			}
			return allShareDataObject;
		}

		public override ShareDataObject DuplicateShareDataObject(ShareDataObject source)
		{
			ShareDataObject shareDataObject = base.DuplicateShareDataObject(source);
			if (!(shareDataObject != null))
			{
				if (!(Deformer.MeshData == source))
				{
					return null;
				}
				Deformer.MeshData = ShareDataObject.Clone(Deformer.MeshData);
				return Deformer.MeshData;
			}
			return shareDataObject;
		}

		private void ResetParams()
		{
			ClothParams clothParams = base.clothParams;
			clothParams.AlgorithmType = ClothParams.Algorithm.Algorithm_2;
			clothParams.SetRadius(0.02f, 0.02f);
			base.clothParams.SetMass(10f, 1f, useEval: true, -0.5f, useCval: true);
			base.clothParams.SetGravity(sw: true, -5f, -5f);
			base.clothParams.SetDrag(sw: true, 0.01f, 0.01f);
			base.clothParams.SetMaxVelocity(sw: true);
			base.clothParams.SetWorldInfluence(3f, 0.5f, 1f);
			base.clothParams.SetTeleport(sw: false);
			base.clothParams.SetClampDistanceRatio(sw: true, 0.5f, 1.05f, 0.1f);
			base.clothParams.SetClampPositionLength(sw: false, 0f, 0.4f);
			base.clothParams.SetClampRotationAngle(sw: false);
			base.clothParams.SetRestoreDistance();
			base.clothParams.SetRestoreRotation(sw: false, 0.03f, 0.005f);
			base.clothParams.SetSpring(sw: false);
			base.clothParams.SetAdjustRotation();
			base.clothParams.SetTriangleBend(sw: true);
			base.clothParams.SetVolume(sw: false);
			base.clothParams.SetCollision(sw: false);
			base.clothParams.SetExternalForce(0.3f, 1f, 0.7f, 0.6f);
		}
	}
}
