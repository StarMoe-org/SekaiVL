using System;
using System.Collections.Generic;
using System.Text;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	[global::UnityEngine.AddComponentMenu("MagicaCloth/MagicaBoneSpring")]
	[global::UnityEngine.HelpURLAttribute("https://magicasoft.jp/magica-cloth-bone-spring/")]
	public class MagicaBoneSpring : BaseCloth
	{
		private const int DATA_VERSION = 7;

		private const int ERR_DATA_VERSION = 3;

		[global::UnityEngine.SerializeField]
		private MeshData meshData;

		[global::UnityEngine.SerializeField]
		private int meshDataHash;

		[global::UnityEngine.SerializeField]
		private int meshDataVersion;

		[global::UnityEngine.SerializeField]
		private BoneClothTarget clothTarget = new BoneClothTarget();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Transform> useTransformList = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Vector3> useTransformPositionList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Quaternion> useTransformRotationList = new global::System.Collections.Generic.List<global::UnityEngine.Quaternion>();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Vector3> useTransformScaleList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();

		public BoneClothTarget ClothTarget => clothTarget;

		public MeshData MeshData => meshData;

		private int UseTransformCount => useTransformList.Count;

		public override ComponentType GetComponentType()
		{
			return ComponentType.BoneSpring;
		}

		public override int GetDataHash()
		{
			int num = base.GetDataHash();
			return meshData.GetDataHash() + num + clothTarget.GetDataHash() + useTransformList.GetDataHash() + useTransformPositionList.GetDataHash() + useTransformRotationList.GetDataHash() + useTransformScaleList.GetDataHash();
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

		protected override void ClothInit()
		{
			clothTarget.AddParentTransform();
			base.ClothInit();
			CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 16u, sw: true);
		}

		protected override void ClothDispose()
		{
			clothTarget.RemoveParentTransform();
			base.ClothDispose();
		}

		protected override void ClothActive()
		{
			base.ClothActive();
		}

		protected override uint UserFlag(int index)
		{
			return (!ClothData.IsFixedVertex(index)) ? 1458176u : 1470464u;
		}

		protected override global::UnityEngine.Transform UserTransform(int index)
		{
			return GetUseTransform(index);
		}

		protected override global::Unity.Mathematics.float3 UserTransformLocalPosition(int vindex)
		{
			int index = ClothData.useVertexList[vindex];
			return useTransformPositionList[index];
		}

		protected override global::Unity.Mathematics.quaternion UserTransformLocalRotation(int vindex)
		{
			int index = ClothData.useVertexList[vindex];
			return useTransformRotationList[index];
		}

		public override bool IsRequiresDeformer()
		{
			return false;
		}

		public override BaseMeshDeformer GetDeformer()
		{
			return null;
		}

		protected override MeshData GetMeshData()
		{
			return meshData;
		}

		protected override void WorkerInit()
		{
		}

		protected override void SetDeformerUseVertex(bool sw, BaseMeshDeformer deformer)
		{
		}

		protected override void ChangeUseUnityPhysics(bool sw)
		{
			base.ChangeUseUnityPhysics(sw);
			if (teamId >= 1)
			{
				clothTarget.ChangeUnityPhysicsCount(sw);
			}
		}

		protected override void OnChangeCalculation()
		{
			base.OnChangeCalculation();
			if (IsCalculate && CreateSingleton<MagicaPhysicsManager>.Instance.IsDelay)
			{
				clothTarget.ResetFuturePredictionParentTransform();
				CreateSingleton<MagicaPhysicsManager>.Instance.Particle.ResetFuturePredictionTransform(particleChunk);
			}
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.ChangeBoneFlag(teamId, CullingMode, IsCalculate);
			}
		}

		public global::System.Collections.Generic.List<global::UnityEngine.Transform> GetTransformList()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			int rootCount = clothTarget.RootCount;
			if (rootCount >= 1)
			{
				int num = 0;
				while (true)
				{
					global::UnityEngine.Transform root = clothTarget.GetRoot(num);
					if (root != null)
					{
						list.Add(root);
					}
					if (rootCount == num + 1)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		private global::UnityEngine.Transform GetUseTransform(int index)
		{
			int index2 = ClothData.useVertexList[index];
			return useTransformList[index2];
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
			MeshData meshData = this.meshData;
			int saveDataHash = meshData.SaveDataHash;
			int saveDataVersion = meshData.SaveDataVersion;
			meshDataHash = saveDataHash;
			meshDataVersion = saveDataVersion;
		}

		public override Define.Error VerifyData()
		{
			Define.Error error = base.VerifyData();
			if (error == Define.Error.None)
			{
				MeshData meshData = this.meshData;
				if (meshData == null)
				{
					error = Define.Error.MeshDataNull;
				}
				else
				{
					error = meshData.VerifyData();
					if (error == Define.Error.None)
					{
						if (meshDataHash == meshData.SaveDataHash)
						{
							if (meshDataVersion == meshData.SaveDataVersion)
							{
								if (useTransformList.Count != 0)
								{
									if (UseTransformCount == meshData.vertexCount)
									{
										if (clothTarget.RootCount == meshData.vertexCount)
										{
											global::System.Collections.Generic.List<global::UnityEngine.Vector3> list = useTransformPositionList;
											global::System.Collections.Generic.List<global::UnityEngine.Transform> list2 = useTransformList;
											int count = list.Count;
											if (count != list2.Count)
											{
												error = Define.Error.UseTransformCountMismatch;
											}
											else if (useTransformRotationList.Count != count)
											{
												error = Define.Error.UseTransformCountMismatch;
											}
											else if (useTransformScaleList.Count != count)
											{
												error = Define.Error.UseTransformCountMismatch;
											}
											else
											{
												using global::System.Collections.Generic.List<global::UnityEngine.Transform>.Enumerator enumerator = list2.GetEnumerator();
												while (true)
												{
													if (!enumerator.MoveNext())
													{
														error = Define.Error.None;
														break;
													}
													if (!(enumerator.Current == null))
													{
														continue;
													}
													error = Define.Error.UseTransformNull;
													break;
												}
											}
										}
										else
										{
											error = Define.Error.ClothTargetRootCountMismatch;
										}
									}
									else
									{
										error = Define.Error.UseTransformCountMismatch;
									}
								}
								else
								{
									error = Define.Error.UseTransformCountZero;
								}
							}
							else
							{
								error = Define.Error.MeshDataVersionMismatch;
							}
						}
						else
						{
							error = Define.Error.MeshDataHashMismatch;
						}
					}
				}
			}
			return error;
		}

		public override string GetInformation()
		{
			StaticStringBuilder.Clear();
			Define.Error error = VerifyData();
			object[] array5;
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
					if ("Transform: " != null)
					{
						if (!("Transform: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text2 = "Transform: ";
					}
					else
					{
						text2 = null;
					}
					array2[0] = text2;
					array2[1] = meshData.vertexCount;
					global::System.Text.StringBuilder stringBuilder4 = StaticStringBuilder.AppendLine(array2);
					object[] array3 = new object[2];
					string text3;
					if ("Clamp Position: " != null)
					{
						if (!("Clamp Position: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text3 = "Clamp Position: ";
					}
					else
					{
						text3 = null;
					}
					array3[0] = text3;
					array3[1] = (clothParams.UseClampPositionLength ? clothData.VertexUseCount : 0);
					global::System.Text.StringBuilder stringBuilder5 = StaticStringBuilder.AppendLine(array3);
					object[] array4 = new object[2];
					string text4;
					if ("Spring: " != null)
					{
						if (!("Spring: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text4 = "Spring: ";
					}
					else
					{
						text4 = null;
					}
					array4[0] = text4;
					array4[1] = (clothParams.UseSpring ? clothData.VertexUseCount : 0);
					global::System.Text.StringBuilder stringBuilder6 = StaticStringBuilder.AppendLine(array4);
					array5 = new object[2];
					string text5;
					if ("Adjust Rotation: " != null)
					{
						if (!("Adjust Rotation: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text5 = "Adjust Rotation: ";
					}
					else
					{
						text5 = null;
					}
					array5[0] = text5;
					object obj6 = clothData.VertexUseCount;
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
				}
				else
				{
					object[] array6 = new object[1];
					string text6;
					if ("This bone spring is in a state error!" != null)
					{
						if (!("This bone spring is in a state error!" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text6 = "This bone spring is in a state error!";
					}
					else
					{
						text6 = null;
					}
					array6[0] = text6;
					global::System.Text.StringBuilder stringBuilder7 = StaticStringBuilder.AppendLine(array6);
					bool isPlaying = global::UnityEngine.Application.isPlaying;
					object[] array7 = new object[1];
					string text7 = ((!isPlaying) ? "Please recreate the bone spring data." : "Execution stopped.");
					if (text7 == null)
					{
						text7 = null;
					}
					array7[0] = text7;
					global::System.Text.StringBuilder stringBuilder8 = StaticStringBuilder.AppendLine(array7);
					array5 = new object[1];
					string errorMessage = Define.GetErrorMessage(error);
					if (errorMessage != null)
					{
						if (!(errorMessage is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array5[0] = errorMessage;
					}
					else
					{
						array5[0] = errorMessage;
					}
				}
			}
			else
			{
				array5 = new object[1];
				string errorMessage2 = Define.GetErrorMessage(Define.Error.EmptyData);
				if (errorMessage2 != null)
				{
					if (!(errorMessage2 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array5[0] = errorMessage2;
				}
				else
				{
					array5[0] = errorMessage2;
				}
			}
			global::System.Text.StringBuilder stringBuilder9 = StaticStringBuilder.Append(array5);
			return StaticStringBuilder.ToString();
		}

		public override void ReplaceBone<T>(global::System.Collections.Generic.Dictionary<T, global::UnityEngine.Transform> boneReplaceDict)
		{
			base.ReplaceBone(boneReplaceDict);
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = useTransformList;
			for (int num = 0; num < list.Count; num++)
			{
				list[num] = MeshUtility.GetReplaceBone(list[num], boneReplaceDict);
				list = useTransformList;
			}
			clothTarget.ReplaceBone(boneReplaceDict);
		}

		public override global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> GetUsedBones()
		{
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> usedBones = base.GetUsedBones();
			usedBones.UnionWith(useTransformList);
			usedBones.UnionWith(clothTarget.GetUsedBones());
			return usedBones;
		}

		public override int GetEditorPositionNormalTangent(out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wtanList)
		{
			wposList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wnorList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wtanList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			foreach (global::UnityEngine.Transform transform in GetTransformList())
			{
				wposList.Add(transform.position);
				wnorList.Add(transform.TransformDirection(global::UnityEngine.Vector3.forward));
				global::UnityEngine.Vector3 item = transform.TransformDirection(global::UnityEngine.Vector3.up);
				wtanList.Add(item);
			}
			return wposList.Count;
		}

		public override global::System.Collections.Generic.List<int> GetEditorTriangleList()
		{
			global::System.Collections.Generic.List<int> result = new global::System.Collections.Generic.List<int>();
			MeshData meshData = this.meshData;
			if (meshData != null)
			{
				int[] triangleList = meshData.triangleList;
				if (triangleList == null)
				{
					return result;
				}
				result = new global::System.Collections.Generic.List<int>(triangleList);
			}
			return result;
		}

		public override global::System.Collections.Generic.List<int> GetEditorLineList()
		{
			global::System.Collections.Generic.List<int> result = new global::System.Collections.Generic.List<int>();
			MeshData meshData = this.meshData;
			if (meshData != null)
			{
				int[] lineList = meshData.lineList;
				if (lineList == null)
				{
					return result;
				}
				result = new global::System.Collections.Generic.List<int>(lineList);
			}
			return result;
		}

		public override global::System.Collections.Generic.List<int> GetSelectionList()
		{
			if (ClothSelection != null)
			{
				if (!(meshData != null))
				{
					return null;
				}
				return ClothSelection.GetSelectionData(meshData, null);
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
			else if (!(ClothData != null))
			{
				list = null;
			}
			else
			{
				list = new global::System.Collections.Generic.List<int>();
				foreach (int selectionDatum in ClothData.selectionData)
				{
					list.Add(((selectionDatum != 0) ? 1 : 0) & 1);
				}
			}
			return list;
		}

		public override global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject> GetAllShareDataObject()
		{
			global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject> allShareDataObject = base.GetAllShareDataObject();
			allShareDataObject.Add(meshData);
			return allShareDataObject;
		}

		public override ShareDataObject DuplicateShareDataObject(ShareDataObject source)
		{
			ShareDataObject shareDataObject = base.DuplicateShareDataObject(source);
			if (!(shareDataObject != null))
			{
				if (!(meshData == source))
				{
					return null;
				}
				meshData = ShareDataObject.Clone(meshData);
				shareDataObject = meshData;
			}
			return shareDataObject;
		}

		private void ResetParams()
		{
			ClothParams clothParams = base.clothParams;
			clothParams.AlgorithmType = ClothParams.Algorithm.Algorithm_2;
			clothParams.SetRadius(0.05f, 0.05f);
			base.clothParams.SetMass(1f, 1f, useEval: false);
			base.clothParams.SetGravity(sw: false, -5f, -5f);
			base.clothParams.SetDrag(sw: true, 0.03f, 0.03f);
			base.clothParams.SetMaxVelocity(sw: true);
			base.clothParams.SetWorldInfluence(2f, 0.5f, 1f);
			base.clothParams.SetTeleport(sw: false);
			base.clothParams.SetClampDistanceRatio(sw: false);
			base.clothParams.SetClampPositionLength(sw: true, 0.2f, 0.2f, 1f, 1f, 1f, 1f);
			base.clothParams.SetClampRotationAngle(sw: false);
			base.clothParams.SetRestoreDistance();
			base.clothParams.SetRestoreRotation(sw: false);
			base.clothParams.SetSpring(sw: true, 0.02f, 0.1f);
			base.clothParams.SetAdjustRotation(ClothParams.AdjustMode.Fixed, 3f);
			base.clothParams.SetTriangleBend(sw: false);
			base.clothParams.SetVolume(sw: false);
			base.clothParams.SetCollision(sw: false);
			base.clothParams.SetExternalForce(0.2f, 0f, 0f, 1f);
		}
	}
}
