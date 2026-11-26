using System;
using System.Collections.Generic;
using System.Text;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	[global::UnityEngine.AddComponentMenu("MagicaCloth/MagicaMeshSpring", 100)]
	[global::UnityEngine.HelpURLAttribute("https://magicasoft.jp/magica-cloth-mesh-spring/")]
	public class MagicaMeshSpring : BaseCloth
	{
		public enum Axis
		{
			X,
			Y,
			Z,
			InverseX,
			InverseY,
			InverseZ
		}

		private const int DATA_VERSION = 7;

		private const int ERR_DATA_VERSION = 3;

		[global::UnityEngine.SerializeField]
		private MagicaVirtualDeformer virtualDeformer;

		[global::UnityEngine.SerializeField]
		private int virtualDeformerHash;

		[global::UnityEngine.SerializeField]
		private int virtualDeformerVersion;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform centerTransform;

		[global::UnityEngine.SerializeField]
		private Axis directionAxis;

		[global::UnityEngine.SerializeField]
		private SpringData springData;

		[global::UnityEngine.SerializeField]
		private int springDataHash;

		[global::UnityEngine.SerializeField]
		private int springDataVersion;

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

		public SpringData SpringData => springData;

		public int UseVertexCount
		{
			get
			{
				if (!(springData == null))
				{
					SpringData.DeformerData deformerData = springData.deformerData;
					if (deformerData == null)
					{
						return 0;
					}
					return deformerData.useVertexIndexList?.Length ?? 0;
				}
				return 0;
			}
		}

		public global::UnityEngine.Transform CenterTransform
		{
			get
			{
				return centerTransform;
			}
			set
			{
				centerTransform = value;
			}
		}

		public Axis DirectionAxis
		{
			get
			{
				return directionAxis;
			}
			set
			{
				directionAxis = value;
			}
		}

		public global::UnityEngine.Vector3 CenterTransformDirection
		{
			get
			{
				global::UnityEngine.Transform transform = centerTransform;
				float x = global::UnityEngine.Vector3.forward.x;
				float y = global::UnityEngine.Vector3.forward.y;
				float z = global::UnityEngine.Vector3.forward.z;
				if ((bool)transform)
				{
					Axis axis = directionAxis;
					if ((uint)axis > 5u)
					{
						return new global::UnityEngine.Vector3
						{
							x = x,
							y = y,
							z = z
						};
					}
					float z2;
					float num;
					float num2;
					switch (axis)
					{
					case Axis.InverseZ:
					{
						global::UnityEngine.Vector3 forward = centerTransform.forward;
						float x4 = forward.x;
						float y4 = forward.y;
						z2 = forward.z;
						num = y4;
						num2 = x4;
						break;
					}
					case Axis.InverseY:
					{
						global::UnityEngine.Vector3 up = centerTransform.up;
						float x3 = up.x;
						float y3 = up.y;
						z2 = up.z;
						num = y3;
						num2 = x3;
						break;
					}
					case Axis.InverseX:
					{
						global::UnityEngine.Vector3 right = centerTransform.right;
						float x2 = right.x;
						float y2 = right.y;
						z2 = right.z;
						num = y2;
						num2 = x2;
						break;
					}
					case Axis.Z:
						return centerTransform.forward;
					case Axis.Y:
						return centerTransform.up;
					default:
						return centerTransform.right;
					}
					float num3 = -num2;
					float num4 = -num;
					z = -z2;
					y = num4;
					x = num3;
				}
				return new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
			}
		}

		public override ComponentType GetComponentType()
		{
			return ComponentType.MeshSpring;
		}

		public override int GetDataHash()
		{
			int num = base.GetDataHash();
			return virtualDeformer.GetDataHash() + num + centerTransform.GetDataHash() + springData.GetDataHash();
		}

		public SpringData.DeformerData GetDeformerData()
		{
			return springData.deformerData;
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
			ClothData clothData = ShareDataObject.CreateShareData<ClothData>("ClothData_work");
			clothData.selectionData.Add(1);
			clothData.vertexFlagLevelList.Add(0u);
			clothData.vertexDepthList.Add(0f);
			clothData.rootList.Add(0);
			clothData.useVertexList.Add(0);
			global::UnityEngine.Vector3 initScale = springData.initScale;
			clothData.SaveDataHash = 1;
			clothData.initScale = initScale;
			clothData.SaveDataVersion = clothData.GetVersion();
			clothData.clampRotationAlgorithm = ClothParams.Algorithm.Algorithm_2;
			clothData.triangleBendAlgorithm = ClothParams.Algorithm.Algorithm_2;
			clothData.restoreRotationAlgorithm = ClothParams.Algorithm.Algorithm_2;
			ClothData = clothData;
			int saveDataHash = clothData.SaveDataHash;
			int saveDataVersion = clothData.SaveDataVersion;
			clothDataHash = saveDataHash;
			clothDataVersion = saveDataVersion;
			base.ClothInit();
			CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 16u, sw: true);
		}

		protected override void ClothActive()
		{
			base.ClothActive();
		}

		protected override uint UserFlag(int index)
		{
			return 24576u;
		}

		protected override global::UnityEngine.Transform UserTransform(int index)
		{
			return centerTransform;
		}

		protected override global::Unity.Mathematics.float3 UserTransformLocalPosition(int vindex)
		{
			return centerTransform.localPosition;
		}

		protected override global::Unity.Mathematics.quaternion UserTransformLocalRotation(int vindex)
		{
			return centerTransform.localRotation;
		}

		public override bool IsRequiresDeformer()
		{
			return true;
		}

		public override BaseMeshDeformer GetDeformer()
		{
			if ((bool)virtualDeformer)
			{
				return virtualDeformer.Deformer;
			}
			return null;
		}

		protected override MeshData GetMeshData()
		{
			return null;
		}

		protected override void WorkerInit()
		{
			int startIndex = particleChunk.startIndex;
			SpringMeshWorker springMeshWorker = CreateSingleton<MagicaPhysicsManager>.Instance.Compute.SpringMeshWorker;
			BaseMeshDeformer deformer = GetDeformer();
			deformer.Init();
			SpringData.DeformerData deformerData = springData.deformerData;
			PhysicsManagerMeshData.VirtualMeshInfo virtualMeshInfo = CreateSingleton<MagicaPhysicsManager>.Instance.Mesh.GetVirtualMeshInfo(deformer.MeshIndex);
			int[] useVertexIndexList = deformerData.useVertexIndexList;
			if (useVertexIndexList == null)
			{
				return;
			}
			long num = 8L;
			while (num + -8L < useVertexIndexList.Length)
			{
				if ((uint)(num + -8L) >= (uint)useVertexIndexList.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float[] weightList = deformerData.weightList;
				if ((uint)(num + -8L) >= (uint)weightList.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (springMeshWorker == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num2 = useVertexIndexList[(nint)(num + -8L)];
				springMeshWorker.Add(teamId, weight: weightList[(nint)(num + -8L)], vertexIndex: num2 + virtualMeshInfo.vertexChunk.startIndex, particleIndex: startIndex);
				useVertexIndexList = deformerData.useVertexIndexList;
				if (useVertexIndexList == null)
				{
					break;
				}
				num++;
			}
		}

		protected override void SetDeformerUseVertex(bool sw, BaseMeshDeformer deformer)
		{
			SpringData.DeformerData deformerData = springData.deformerData;
			int[] useVertexIndexList = deformerData.useVertexIndexList;
			if (useVertexIndexList == null)
			{
				return;
			}
			int num = useVertexIndexList.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)useVertexIndexList.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (deformer == null)
				{
					throw new global::System.NullReferenceException();
				}
				int vindex = useVertexIndexList[(nint)num2];
				if (sw)
				{
					bool flag = deformer.AddUseVertex(vindex, fix: false);
					if ((uint)num == num2 + 1L)
					{
						break;
					}
				}
				else
				{
					bool flag2 = deformer.RemoveUseVertex(vindex, fix: false);
					if ((uint)num == num2 + 1L)
					{
						break;
					}
				}
				useVertexIndexList = deformerData.useVertexIndexList;
				num2++;
			}
		}

		protected override void ChangeUseUnityPhysics(bool sw)
		{
			base.ChangeUseUnityPhysics(sw);
			virtualDeformer?.SetUseUnityPhysics(sw);
		}

		protected override void OnChangeCalculation()
		{
			base.OnChangeCalculation();
			if (IsCalculate && CreateSingleton<MagicaPhysicsManager>.Instance.IsDelay)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Particle.ResetFuturePredictionTransform(particleChunk);
			}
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
			SpringData springData = this.springData;
			virtualDeformerHash = saveDataHash;
			virtualDeformerVersion = saveDataVersion;
			int saveDataHash2 = springData.SaveDataHash;
			int saveDataVersion2 = springData.SaveDataVersion;
			springDataHash = saveDataHash2;
			springDataVersion = saveDataVersion2;
		}

		public override Define.Error VerifyData()
		{
			Define.Error error = base.VerifyData();
			if (error == Define.Error.None)
			{
				if (virtualDeformer == null)
				{
					error = Define.Error.DeformerNull;
				}
				else
				{
					error = virtualDeformer.VerifyData();
					if (error == Define.Error.None)
					{
						MagicaVirtualDeformer magicaVirtualDeformer = virtualDeformer;
						if (virtualDeformerHash == magicaVirtualDeformer.SaveDataHash)
						{
							if (virtualDeformerVersion == magicaVirtualDeformer.SaveDataVersion)
							{
								if (centerTransform == null)
								{
									error = Define.Error.CenterTransformNull;
								}
								else
								{
									SpringData springData = this.springData;
									if (springData == null)
									{
										error = Define.Error.SpringDataNull;
									}
									else
									{
										error = springData.VerifyData();
										if (error == Define.Error.None)
										{
											error = ((springDataHash != springData.SaveDataHash) ? Define.Error.SpringDataHashMismatch : ((springDataVersion != springData.SaveDataVersion) ? Define.Error.SpringDataVersionMismatch : Define.Error.None));
										}
									}
								}
							}
							else
							{
								error = Define.Error.DeformerVersionMismatch;
							}
						}
						else
						{
							error = Define.Error.DeformerHashMismatch;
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
			object[] array2;
			global::System.Text.StringBuilder stringBuilder6;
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
					global::System.Text.StringBuilder stringBuilder2 = StaticStringBuilder.AppendLine($"Visible: {IsVisible}");
					global::System.Text.StringBuilder stringBuilder3 = StaticStringBuilder.AppendLine($"Calculation:{IsCalculate}");
					array2 = new object[2];
					string text2;
					if ("Use Deformer Vertex: " != null)
					{
						if (!("Use Deformer Vertex: " is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text2 = "Use Deformer Vertex: ";
					}
					else
					{
						text2 = null;
					}
					array2[0] = text2;
					object obj3 = UseVertexCount;
					if (obj3 != null)
					{
						if (!(obj3 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array2[1] = obj3;
					}
					else
					{
						array2[1] = obj3;
					}
					stringBuilder6 = StaticStringBuilder.Append(array2);
					return StaticStringBuilder.ToString();
				}
				object[] array3 = new object[1];
				string text3;
				if ("This mesh spring is in a state error!" != null)
				{
					if (!("This mesh spring is in a state error!" is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text3 = "This mesh spring is in a state error!";
				}
				else
				{
					text3 = null;
				}
				array3[0] = text3;
				global::System.Text.StringBuilder stringBuilder4 = StaticStringBuilder.AppendLine(array3);
				bool isPlaying = global::UnityEngine.Application.isPlaying;
				object[] array4 = new object[1];
				string text4 = ((!isPlaying) ? "Please recreate the mesh spring data." : "Execution stopped.");
				if (text4 == null)
				{
					text4 = null;
				}
				array4[0] = text4;
				global::System.Text.StringBuilder stringBuilder5 = StaticStringBuilder.AppendLine(array4);
				array2 = new object[1];
			}
			else
			{
				array2 = new object[1];
				error = Define.Error.EmptyData;
			}
			string errorMessage = Define.GetErrorMessage(error);
			if (array2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (errorMessage != null)
			{
				object obj6 = errorMessage;
				if (((!array2.GetType().GetElementType().IsInstanceOfType(obj6)) ? null : obj6) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array2[0] = errorMessage;
			}
			else
			{
				array2[0] = errorMessage;
			}
			stringBuilder6 = StaticStringBuilder.Append(array2);
			return StaticStringBuilder.ToString();
		}

		public void VerifyDeformer()
		{
		}

		public override void ReplaceBone<T>(global::System.Collections.Generic.Dictionary<T, global::UnityEngine.Transform> boneReplaceDict)
		{
			if ((bool)centerTransform)
			{
				centerTransform = MeshUtility.GetReplaceBone(centerTransform, boneReplaceDict);
			}
		}

		public override global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> GetUsedBones()
		{
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> usedBones = base.GetUsedBones();
			bool flag = usedBones.Add(centerTransform);
			return usedBones;
		}

		public override int GetEditorPositionNormalTangent(out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wtanList)
		{
			wposList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wnorList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			wtanList = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
			global::UnityEngine.Transform transform = centerTransform;
			if (transform == null)
			{
				return 0;
			}
			wposList.Add(transform.position);
			wnorList.Add(transform.forward);
			global::UnityEngine.Vector3 up = transform.up;
			wtanList.Add(up);
			return 1;
		}

		public override global::System.Collections.Generic.List<int> GetEditorTriangleList()
		{
			return null;
		}

		public override global::System.Collections.Generic.List<int> GetEditorLineList()
		{
			return null;
		}

		public override global::System.Collections.Generic.List<int> GetSelectionList()
		{
			return null;
		}

		public override global::System.Collections.Generic.List<int> GetUseList()
		{
			return null;
		}

		public override global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject> GetAllShareDataObject()
		{
			global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject> allShareDataObject = base.GetAllShareDataObject();
			allShareDataObject.Add(springData);
			return allShareDataObject;
		}

		public override ShareDataObject DuplicateShareDataObject(ShareDataObject source)
		{
			ShareDataObject shareDataObject = base.DuplicateShareDataObject(source);
			if (!(shareDataObject != null))
			{
				if (!(springData == source))
				{
					return null;
				}
				springData = ShareDataObject.Clone(springData);
				shareDataObject = springData;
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
			base.clothParams.SetDrag(sw: true, 0.01f, 0.01f);
			base.clothParams.SetMaxVelocity(sw: true);
			base.clothParams.SetWorldInfluence(2f, 0.5f, 1f);
			base.clothParams.SetTeleport(sw: false);
			base.clothParams.SetClampDistanceRatio(sw: false);
			base.clothParams.SetClampPositionLength(sw: true, 0.1f, 0.1f);
			base.clothParams.SetClampRotationAngle(sw: false);
			base.clothParams.SetRestoreDistance();
			base.clothParams.SetRestoreRotation(sw: false);
			base.clothParams.SetSpring(sw: true, 0.02f, 0.14f);
			base.clothParams.SetSpringDirectionAtten(1f, 0f, 0.6f);
			base.clothParams.SetSpringDistanceAtten(1f, 0f, 0.4f);
			base.clothParams.SetAdjustRotation(ClothParams.AdjustMode.Fixed, 5f);
			base.clothParams.SetTriangleBend(sw: false);
			base.clothParams.SetVolume(sw: false);
			base.clothParams.SetCollision(sw: false);
			base.clothParams.SetExternalForce(0.2f, 0f, 0f, 1f);
		}
	}
}
