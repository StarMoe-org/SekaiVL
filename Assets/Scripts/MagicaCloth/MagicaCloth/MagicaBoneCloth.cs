using System;
using System.Collections.Generic;
using System.Text;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	[global::UnityEngine.HelpURLAttribute("https://magicasoft.jp/magica-cloth-bone-cloth/")]
	[global::UnityEngine.AddComponentMenu("MagicaCloth/MagicaBoneCloth")]
	public class MagicaBoneCloth : BaseCloth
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
			return ComponentType.BoneCloth;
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

		public override bool IsRequiresDeformer()
		{
			return false;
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
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> hashSet = new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>();
			int rootCount = clothTarget.RootCount;
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list;
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>.Enumerator enumerator;
			if (rootCount >= 1)
			{
				int num = 0;
				while (true)
				{
					global::UnityEngine.Transform root = clothTarget.GetRoot(num);
					if (root != null)
					{
						global::UnityEngine.Transform[] componentsInChildren = root.GetComponentsInChildren<global::UnityEngine.Transform>();
						int num2 = componentsInChildren.Length;
						if (num2 >= 1)
						{
							long num3 = 0L;
							uint num4 = (uint)num2;
							while (true)
							{
								if ((uint)num3 >= num4)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if (hashSet == null)
								{
									throw new global::System.NullReferenceException();
								}
								bool flag = hashSet.Add(componentsInChildren[(nint)num3]);
								int num5 = componentsInChildren.Length;
								if (num3 + 1L >= num5)
								{
									break;
								}
								num3++;
								num4 = (uint)num5;
							}
						}
					}
					if (num + 1 == rootCount)
					{
						break;
					}
					num++;
				}
				list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
				enumerator = hashSet.GetEnumerator();
			}
			else
			{
				list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
				enumerator = hashSet.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					list.Add(enumerator.Current);
				}
				return list;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private global::UnityEngine.Transform GetUseTransform(int index)
		{
			int index2 = ClothData.useVertexList[index];
			return useTransformList[index2];
		}

		public global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Transform>>> GetTransformGrid(out int maxLevel)
		{
			maxLevel = 0;
			global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Transform>>> list = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Transform>>>();
			int rootCount = clothTarget.RootCount;
			if (rootCount >= 1)
			{
				int num = 0;
				while (true)
				{
					global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Transform>> list2 = new global::System.Collections.Generic.List<global::System.Collections.Generic.List<global::UnityEngine.Transform>>();
					global::UnityEngine.Transform root = clothTarget.GetRoot(num);
					if (root != null)
					{
						global::System.Collections.Generic.Queue<global::UnityEngine.Transform> queue = new global::System.Collections.Generic.Queue<global::UnityEngine.Transform>();
						global::System.Collections.Generic.Queue<int> queue2 = new global::System.Collections.Generic.Queue<int>();
						queue.Enqueue(root);
						queue2.Enqueue(0);
						if (queue.Count >= 1)
						{
							do
							{
								global::UnityEngine.Transform transform = queue.Dequeue();
								int num2 = queue2.Dequeue();
								if (list2.Count <= num2)
								{
									list2.Add(new global::System.Collections.Generic.List<global::UnityEngine.Transform>());
								}
								list2[num2].Add(transform);
								int num3 = maxLevel;
								maxLevel = ((num3 <= num2 + 1) ? (num2 + 1) : num3);
								if (transform.childCount < 1)
								{
									continue;
								}
								int num4 = 0;
								while (true)
								{
									queue.Enqueue(transform.GetChild(num4));
									queue2.Enqueue(num2 + 1);
									if (num4 + 1 >= transform.childCount)
									{
										break;
									}
									num4++;
								}
							}
							while (queue.Count > 0);
						}
					}
					list.Add(list2);
					if (num + 1 == rootCount)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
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
				if (ClothData == null)
				{
					error = Define.Error.ClothDataNull;
				}
				else if (this.meshData == null)
				{
					error = Define.Error.MeshDataNull;
				}
				else
				{
					error = this.meshData.VerifyData();
					if (error == Define.Error.None)
					{
						MeshData meshData = this.meshData;
						if (meshDataHash == meshData.SaveDataHash)
						{
							if (meshDataVersion == meshData.SaveDataVersion)
							{
								if (useTransformList.Count != 0)
								{
									if (UseTransformCount == this.meshData.vertexCount)
									{
										using global::System.Collections.Generic.List<global::UnityEngine.Transform>.Enumerator enumerator = useTransformList.GetEnumerator();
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
			object[] array16;
			global::System.Text.StringBuilder stringBuilder21;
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
					array3[1] = meshData.lineCount;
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
					array4[1] = meshData.triangleCount;
					global::System.Text.StringBuilder stringBuilder6 = StaticStringBuilder.AppendLine(array4);
					object[] array5 = new object[2];
					string text5;
					if ("Clamp Distance: " != null)
					{
						if (!("Clamp Distance: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text5 = "Clamp Distance: ";
					}
					else
					{
						text5 = null;
					}
					array5[0] = text5;
					array5[1] = clothData.ClampDistanceConstraintCount;
					global::System.Text.StringBuilder stringBuilder7 = StaticStringBuilder.AppendLine(array5);
					object[] array6 = new object[2];
					string text6;
					if ("Clamp Position: " != null)
					{
						if (!("Clamp Position: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text6 = "Clamp Position: ";
					}
					else
					{
						text6 = null;
					}
					array6[0] = text6;
					array6[1] = (clothParams.UseClampPositionLength ? clothData.VertexUseCount : 0);
					global::System.Text.StringBuilder stringBuilder8 = StaticStringBuilder.AppendLine(array6);
					object[] array7 = new object[4];
					string text7;
					if ("Clamp Rotation [" != null)
					{
						if (!("Clamp Rotation [" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text7 = "Clamp Rotation [";
					}
					else
					{
						text7 = null;
					}
					array7[0] = text7;
					array7[1] = clothData.clampRotationAlgorithm;
					string text8;
					if ("] : " != null)
					{
						if (!("] : " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text8 = "] : ";
					}
					else
					{
						text8 = null;
					}
					array7[2] = text8;
					array7[3] = clothData.GetClampRotationCount();
					global::System.Text.StringBuilder stringBuilder9 = StaticStringBuilder.AppendLine(array7);
					object[] array8 = new object[2];
					string text9;
					if ("Struct Distance: " != null)
					{
						if (!("Struct Distance: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text9 = "Struct Distance: ";
					}
					else
					{
						text9 = null;
					}
					array8[0] = text9;
					int structDistanceConstraintCount = clothData.StructDistanceConstraintCount;
					array8[1] = (int)((uint)((structDistanceConstraintCount < 0) ? (structDistanceConstraintCount + 1) : structDistanceConstraintCount) >> 1 << 1) >> 1;
					global::System.Text.StringBuilder stringBuilder10 = StaticStringBuilder.AppendLine(array8);
					object[] array9 = new object[2];
					string text10;
					if ("Bend Distance: " != null)
					{
						if (!("Bend Distance: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text10 = "Bend Distance: ";
					}
					else
					{
						text10 = null;
					}
					array9[0] = text10;
					int bendDistanceConstraintCount = clothData.BendDistanceConstraintCount;
					array9[1] = (int)((uint)((bendDistanceConstraintCount < 0) ? (bendDistanceConstraintCount + 1) : bendDistanceConstraintCount) >> 1 << 1) >> 1;
					global::System.Text.StringBuilder stringBuilder11 = StaticStringBuilder.AppendLine(array9);
					object[] array10 = new object[2];
					string text11;
					if ("Near Distance: " != null)
					{
						if (!("Near Distance: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text11 = "Near Distance: ";
					}
					else
					{
						text11 = null;
					}
					array10[0] = text11;
					int nearDistanceConstraintCount = clothData.NearDistanceConstraintCount;
					array10[1] = (int)((uint)((nearDistanceConstraintCount < 0) ? (nearDistanceConstraintCount + 1) : nearDistanceConstraintCount) >> 1 << 1) >> 1;
					global::System.Text.StringBuilder stringBuilder12 = StaticStringBuilder.AppendLine(array10);
					object[] array11 = new object[4];
					string text12;
					if ("Restore Rotation [" != null)
					{
						if (!("Restore Rotation [" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text12 = "Restore Rotation [";
					}
					else
					{
						text12 = null;
					}
					array11[0] = text12;
					array11[1] = clothData.restoreRotationAlgorithm;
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
					array11[2] = text13;
					array11[3] = clothData.GetRestoreRotationCount();
					global::System.Text.StringBuilder stringBuilder13 = StaticStringBuilder.AppendLine(array11);
					object[] array12 = new object[4];
					string text14;
					if ("Triangle Bend [" != null)
					{
						if (!("Triangle Bend [" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text14 = "Triangle Bend [";
					}
					else
					{
						text14 = null;
					}
					array12[0] = text14;
					array12[1] = clothData.triangleBendAlgorithm;
					string text15;
					if ("] : " != null)
					{
						if (!("] : " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text15 = "] : ";
					}
					else
					{
						text15 = null;
					}
					array12[2] = text15;
					array12[3] = clothData.TriangleBendConstraintCount;
					global::System.Text.StringBuilder stringBuilder14 = StaticStringBuilder.AppendLine(array12);
					object[] array13 = new object[1];
					string text16;
					if ("Rotation Interpolation: " != null)
					{
						if (!("Rotation Interpolation: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text16 = "Rotation Interpolation: ";
					}
					else
					{
						text16 = null;
					}
					array13[0] = text16;
					global::System.Text.StringBuilder stringBuilder15 = StaticStringBuilder.Append(array13);
					if (clothData.LineRotationWorkerCount >= 1)
					{
						object[] array14 = new object[1];
						string text17;
						if ("Line " != null)
						{
							if (!("Line " is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							text17 = "Line ";
						}
						else
						{
							text17 = null;
						}
						array14[0] = text17;
						global::System.Text.StringBuilder stringBuilder16 = StaticStringBuilder.Append(array14);
					}
					if (clothData.TriangleRotationWorkerCount >= 1)
					{
						object[] array15 = new object[1];
						string text18;
						if ("Triangle " != null)
						{
							if (!("Triangle " is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							text18 = "Triangle ";
						}
						else
						{
							text18 = null;
						}
						array15[0] = text18;
						global::System.Text.StringBuilder stringBuilder17 = StaticStringBuilder.Append(array15);
					}
					global::System.Text.StringBuilder stringBuilder18 = StaticStringBuilder.AppendLine();
					array16 = new object[2];
					string text19;
					if ("Collider: " != null)
					{
						if (!("Collider: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text19 = "Collider: ";
					}
					else
					{
						text19 = null;
					}
					array16[0] = text19;
					object obj20 = teamData.ColliderCount;
					if (obj20 != null)
					{
						if (!(obj20 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array16[1] = obj20;
					}
					else
					{
						array16[1] = obj20;
					}
					stringBuilder21 = StaticStringBuilder.Append(array16);
					return StaticStringBuilder.ToString();
				}
				object[] array17 = new object[1];
				string text20;
				if ("This bone cloth is in a state error!" != null)
				{
					if (!("This bone cloth is in a state error!" is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text20 = "This bone cloth is in a state error!";
				}
				else
				{
					text20 = null;
				}
				array17[0] = text20;
				global::System.Text.StringBuilder stringBuilder19 = StaticStringBuilder.AppendLine(array17);
				bool isPlaying = global::UnityEngine.Application.isPlaying;
				object[] array18 = new object[1];
				string text21 = ((!isPlaying) ? "Please recreate the bone cloth data." : "Execution stopped.");
				if (text21 == null)
				{
					text21 = null;
				}
				array18[0] = text21;
				global::System.Text.StringBuilder stringBuilder20 = StaticStringBuilder.AppendLine(array18);
				array16 = new object[1];
			}
			else
			{
				array16 = new object[1];
				error = Define.Error.EmptyData;
			}
			string errorMessage = Define.GetErrorMessage(error);
			if (array16 == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (errorMessage != null)
			{
				object obj23 = errorMessage;
				if (((!array16.GetType().GetElementType().IsInstanceOfType(obj23)) ? null : obj23) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array16[0] = errorMessage;
			}
			else
			{
				array16[0] = errorMessage;
			}
			stringBuilder21 = StaticStringBuilder.Append(array16);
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
			return null;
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
			base.clothParams.SetMass(10f, 1f, useEval: true, -0.5f, useCval: true);
			base.clothParams.SetGravity(sw: true, -5f, -5f);
			base.clothParams.SetDrag(sw: true, 0.01f, 0.01f);
			base.clothParams.SetMaxVelocity(sw: true);
			base.clothParams.SetWorldInfluence(3f, 0.5f, 1f);
			base.clothParams.SetTeleport(sw: false);
			base.clothParams.SetClampDistanceRatio(sw: true, 0.7f, 1.05f, 0.1f);
			base.clothParams.SetClampPositionLength(sw: false, 0f, 0.4f);
			base.clothParams.SetClampRotationAngle(sw: false);
			base.clothParams.SetRestoreDistance();
			base.clothParams.SetRestoreRotation(sw: false, 0.03f, 0.005f);
			base.clothParams.SetSpring(sw: false);
			base.clothParams.SetAdjustRotation();
			base.clothParams.SetTriangleBend(sw: true, 0.7f, 0.7f);
			base.clothParams.SetVolume(sw: false);
			base.clothParams.SetCollision(sw: false);
			base.clothParams.SetExternalForce(0.3f, 1f, 0.7f, 0.6f);
		}
	}
}
