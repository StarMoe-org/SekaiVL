using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaReductionMesh
{
	[global::System.SerializableAttribute]
	public class FinalData
	{
		[global::System.SerializableAttribute]
		public class MeshIndexData
		{
			public global::System.Collections.Generic.List<uint> meshIndexPackList = new global::System.Collections.Generic.List<uint>();
		}

		[global::System.SerializableAttribute]
		public class MeshInfo
		{
			public int meshIndex;

			public global::UnityEngine.Mesh mesh;

			public global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();

			public global::System.Collections.Generic.List<global::UnityEngine.Vector3> normals = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();

			public global::System.Collections.Generic.List<global::UnityEngine.Vector4> tangents = new global::System.Collections.Generic.List<global::UnityEngine.Vector4>();

			public global::System.Collections.Generic.List<global::UnityEngine.BoneWeight> boneWeights = new global::System.Collections.Generic.List<global::UnityEngine.BoneWeight>();

			public global::System.Collections.Generic.List<int> parents = new global::System.Collections.Generic.List<int>();

			public int VertexCount => vertices.Count;
		}

		public global::System.Collections.Generic.List<global::UnityEngine.Vector3> vertices = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();

		public global::System.Collections.Generic.List<global::UnityEngine.Vector3> normals = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();

		public global::System.Collections.Generic.List<global::UnityEngine.Vector4> tangents = new global::System.Collections.Generic.List<global::UnityEngine.Vector4>();

		public global::System.Collections.Generic.List<global::UnityEngine.Vector2> uvs = new global::System.Collections.Generic.List<global::UnityEngine.Vector2>();

		public global::System.Collections.Generic.List<global::UnityEngine.BoneWeight> boneWeights = new global::System.Collections.Generic.List<global::UnityEngine.BoneWeight>();

		public global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> bindPoses = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>();

		public global::System.Collections.Generic.List<global::UnityEngine.Transform> bones = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();

		public global::System.Collections.Generic.List<int> lines = new global::System.Collections.Generic.List<int>();

		public global::System.Collections.Generic.List<int> triangles = new global::System.Collections.Generic.List<int>();

		public global::System.Collections.Generic.List<int> tetras = new global::System.Collections.Generic.List<int>();

		public global::System.Collections.Generic.List<float> tetraSizes = new global::System.Collections.Generic.List<float>();

		public global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4> vertexBindPoses = new global::System.Collections.Generic.List<global::UnityEngine.Matrix4x4>();

		public global::System.Collections.Generic.List<global::MagicaReductionMesh.FinalData.MeshIndexData> vertexToMeshIndexList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.FinalData.MeshIndexData>();

		public global::System.Collections.Generic.List<int> vertexToTriangleCountList = new global::System.Collections.Generic.List<int>();

		public global::System.Collections.Generic.List<int> vertexToTriangleStartList = new global::System.Collections.Generic.List<int>();

		public global::System.Collections.Generic.List<int> vertexToTriangleIndexList = new global::System.Collections.Generic.List<int>();

		public global::System.Collections.Generic.List<global::MagicaReductionMesh.FinalData.MeshInfo> meshList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.FinalData.MeshInfo>();

		public bool IsValid => vertices.Count > 0;

		public int VertexCount => vertices.Count;

		public int LineCount
		{
			get
			{
				int count = lines.Count;
				return (int)((uint)((count < 0) ? (count + 1) : count) >> 1 << 1) >> 1;
			}
		}

		public int TriangleCount
		{
			get
			{
				int count = triangles.Count;
				return (int)((ulong)(count * 1431655766L) >> 32) + (int)((ulong)(count * 1431655766L) >> 63);
			}
		}

		public int TetraCount
		{
			get
			{
				int count = tetras.Count;
				return (int)((uint)((count >= 0) ? count : (count + 3)) >> 2 << 2) >> 2;
			}
		}

		public int BoneCount => bones.Count;

		public bool IsSkinning => true;

		public int MeshCount => meshList.Count;
	}
}
