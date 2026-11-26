using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaReductionMesh
{
	public class ReductionMesh
	{
		public enum ReductionWeightMode
		{
			Distance,
			Average,
			DistanceAverage
		}

		private MeshData meshData = new MeshData();

		private ReductionData reductionData = new ReductionData();

		private DebugData debugData = new DebugData();

		public ReductionWeightMode WeightMode { get; set; }

		public MeshData MeshData
		{
			get
			{
				meshData.SetParent(this);
				return meshData;
			}
		}

		public ReductionData ReductionData
		{
			get
			{
				reductionData.SetParent(this);
				return reductionData;
			}
		}

		public DebugData DebugData
		{
			get
			{
				debugData.SetParent(this);
				return debugData;
			}
		}

		public int AddMesh(bool isSkinning, global::UnityEngine.Mesh mesh, global::System.Collections.Generic.List<global::UnityEngine.Transform> bones, global::UnityEngine.Matrix4x4[] bindPoseList, global::UnityEngine.BoneWeight[] boneWeightList)
		{
			meshData.SetParent(this);
			return meshData.AddMesh(isSkinning, mesh, bones, bindPoseList, boneWeightList);
		}

		public int AddMesh(global::UnityEngine.Renderer ren)
		{
			if (ren == null)
			{
				global::UnityEngine.Debug.LogError("Renderer is NUll!");
				return -1;
			}
			if (ren is null)
			{
				throw new global::System.NullReferenceException();
			}
			MeshData meshData;
			global::UnityEngine.Mesh sharedMesh;
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list;
			global::UnityEngine.Matrix4x4[] bindPoseList;
			global::UnityEngine.BoneWeight[] boneWeightList;
			bool isSkinning;
			if (ren is global::UnityEngine.SkinnedMeshRenderer)
			{
				global::UnityEngine.SkinnedMeshRenderer skinnedMeshRenderer = ren as global::UnityEngine.SkinnedMeshRenderer;
				this.meshData.SetParent(this);
				meshData = this.meshData;
				sharedMesh = skinnedMeshRenderer.sharedMesh;
				list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>(skinnedMeshRenderer.bones);
				bindPoseList = skinnedMeshRenderer.sharedMesh.bindposes;
				boneWeightList = skinnedMeshRenderer.sharedMesh.boneWeights;
				isSkinning = true;
			}
			else
			{
				global::UnityEngine.MeshFilter component = ren.GetComponent<global::UnityEngine.MeshFilter>();
				list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
				list.Add(ren.transform);
				this.meshData.SetParent(this);
				meshData = this.meshData;
				sharedMesh = component.sharedMesh;
				isSkinning = false;
				bindPoseList = null;
				boneWeightList = null;
			}
			return meshData.AddMesh(isSkinning, sharedMesh, list, bindPoseList, boneWeightList);
		}

		public int AddMesh(global::UnityEngine.Transform root, global::System.Collections.Generic.List<global::UnityEngine.Vector3> posList, global::System.Collections.Generic.List<global::UnityEngine.Vector3> norList = null, global::System.Collections.Generic.List<global::UnityEngine.Vector4> tanList = null, global::System.Collections.Generic.List<global::UnityEngine.Vector2> uvList = null, global::System.Collections.Generic.List<int> triangleList = null)
		{
			meshData.SetParent(this);
			return meshData.AddMesh(root, posList, norList, tanList, uvList, triangleList);
		}

		public void Reduction(float zeroRadius, float radius, float polygonLength, bool createTetra)
		{
			if (zeroRadius > 0f)
			{
				reductionData.SetParent(this);
				reductionData.ReductionZeroDistance(zeroRadius);
			}
			if (radius > 0f)
			{
				reductionData.SetParent(this);
				reductionData.ReductionRadius(radius);
			}
			if (polygonLength > 0f)
			{
				reductionData.SetParent(this);
				reductionData.ReductionPolygonLink(polygonLength);
			}
			meshData.SetParent(this);
			meshData.UpdateMeshData(createTetra);
			reductionData.SetParent(this);
			reductionData.ReductionBone();
		}

		public FinalData GetFinalData(global::UnityEngine.Transform root)
		{
			meshData.SetParent(this);
			return meshData.GetFinalData(root);
		}
	}
}
