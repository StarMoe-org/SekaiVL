using System.Collections.Generic;
using UnityEngine;

namespace MagicaReductionMesh
{
	public class ReductionData : ReductionMeshAccess
	{
		public void ReductionZeroDistance(float radius = 0.0001f)
		{
			NearPointReduction nearPointReduction = new NearPointReduction(radius);
			nearPointReduction.Create(MeshData);
			nearPointReduction.Reduction();
		}

		public void ReductionRadius(float radius)
		{
			NearPointReduction nearPointReduction = new NearPointReduction(radius);
			nearPointReduction.Create(MeshData);
			nearPointReduction.Reduction();
		}

		public void ReductionPolygonLink(float length)
		{
			PolygonLinkReduction polygonLinkReduction = new PolygonLinkReduction(length);
			polygonLinkReduction.Create(MeshData);
			polygonLinkReduction.Reduction();
		}

		public void ReductionBone()
		{
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> hashSet = new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>();
			foreach (MeshData.ShareVertex shareVertex in MeshData.shareVertexList)
			{
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData> boneWeightList = shareVertex.boneWeightList;
				if (0 >= boneWeightList.Count)
				{
					continue;
				}
				int num = 0;
				while (true)
				{
					MeshData.WeightData weightData = boneWeightList[num];
					if (weightData.boneWeight > 0f)
					{
						bool flag = hashSet.Add(MeshData.boneList[weightData.boneIndex]);
					}
					boneWeightList = shareVertex.boneWeightList;
					if (num + 1 >= boneWeightList.Count)
					{
						break;
					}
					num++;
				}
			}
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>(hashSet);
			foreach (MeshData.ShareVertex shareVertex2 in MeshData.shareVertexList)
			{
				global::System.Collections.Generic.List<global::MagicaReductionMesh.MeshData.WeightData> boneWeightList2 = shareVertex2.boneWeightList;
				if (0 >= boneWeightList2.Count)
				{
					continue;
				}
				int num2 = 0;
				while (true)
				{
					MeshData.WeightData weightData2 = boneWeightList2[num2];
					if (weightData2.boneWeight > 0f)
					{
						weightData2.boneIndex = list.IndexOf(MeshData.boneList[weightData2.boneIndex]);
					}
					boneWeightList2 = shareVertex2.boneWeightList;
					if (num2 + 1 >= boneWeightList2.Count)
					{
						break;
					}
					num2++;
				}
			}
			MeshData.boneList = list;
		}
	}
}
