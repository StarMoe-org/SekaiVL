using System;
using System.Collections.Generic;

namespace MagicaReductionMesh
{
	public class PolygonLinkReduction
	{
		public class Point
		{
			public MeshData.ShareVertex shareVertex;

			public Point nearPoint;

			public float nearDist;
		}

		protected MeshData meshData;

		private float reductionLength;

		private global::System.Collections.Generic.List<global::MagicaReductionMesh.PolygonLinkReduction.Point> pointList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.PolygonLinkReduction.Point>();

		private global::System.Collections.Generic.Dictionary<global::MagicaReductionMesh.MeshData.ShareVertex, global::MagicaReductionMesh.PolygonLinkReduction.Point> pointDict = new global::System.Collections.Generic.Dictionary<global::MagicaReductionMesh.MeshData.ShareVertex, global::MagicaReductionMesh.PolygonLinkReduction.Point>();

		public int PointCount => pointList.Count;

		public PolygonLinkReduction(float length)
		{
			reductionLength = length;
		}

		public void Create(MeshData meshData)
		{
			this.meshData = meshData;
			foreach (MeshData.ShareVertex shareVertex in meshData.shareVertexList)
			{
				AddPoint(shareVertex);
			}
			SearchNearPointAll();
		}

		public void Reduction()
		{
			global::System.Collections.Generic.List<global::MagicaReductionMesh.PolygonLinkReduction.Point> list = new global::System.Collections.Generic.List<global::MagicaReductionMesh.PolygonLinkReduction.Point>();
			Point nearPointPair = GetNearPointPair();
			if (nearPointPair == null)
			{
				return;
			}
			do
			{
				Point nearPoint = nearPointPair.nearPoint;
				int count = list.Count;
				MeshData.ShareVertex shareVertex = nearPointPair.shareVertex;
				MeshData.ShareVertex shareVertex2 = nearPoint.shareVertex;
				list.Clear();
				foreach (MeshData.ShareVertex item in shareVertex.linkShareVertexSet)
				{
					list.Add(pointDict[item]);
				}
				foreach (MeshData.ShareVertex item2 in shareVertex2.linkShareVertexSet)
				{
					list.Add(pointDict[item2]);
				}
				list.Add(nearPointPair);
				foreach (Point item3 in list)
				{
					item3.nearPoint = null;
					item3.nearDist = 100000f;
				}
				Remove(nearPoint);
				meshData.CombineVertex(shareVertex, shareVertex2);
				foreach (Point item4 in list)
				{
					SearchNearPoint(item4);
				}
				nearPointPair = GetNearPointPair();
			}
			while (nearPointPair != null);
		}

		private void AddPoint(MeshData.ShareVertex sv)
		{
			Point point = new Point();
			global::System.Collections.Generic.List<global::MagicaReductionMesh.PolygonLinkReduction.Point> list = pointList;
			point.shareVertex = sv;
			list.Add(point);
			pointDict.Add(sv, point);
		}

		private Point GetPoint(MeshData.ShareVertex sv)
		{
			if (pointDict.ContainsKey(sv))
			{
				return pointDict[sv];
			}
			return null;
		}

		private void Remove(Point p)
		{
			bool flag = pointDict.Remove(p.shareVertex);
			pointList.Remove(p);
		}

		private void SearchNearPointAll()
		{
			foreach (Point point in pointList)
			{
				SearchNearPoint(point);
			}
		}

		private void SearchNearPoint(Point p)
		{
			p.nearPoint = null;
			MeshData.ShareVertex shareVertex = p.shareVertex;
			p.nearDist = 100000f;
			global::System.Collections.Generic.HashSet<global::MagicaReductionMesh.MeshData.ShareVertex> linkShareVertexSet = shareVertex.linkShareVertexSet;
			if (linkShareVertexSet == null)
			{
				throw new global::System.NullReferenceException();
			}
			float x = shareVertex.wpos.x;
			float y = shareVertex.wpos.y;
			float z = shareVertex.wpos.z;
			foreach (MeshData.ShareVertex item in linkShareVertexSet)
			{
				float x2 = item.wpos.x;
				float y2 = item.wpos.y;
				float z2 = item.wpos.z;
				float nearDist = p.nearDist;
				if ((float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))) < nearDist)
				{
					float num = reductionLength;
					if ((float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2))) <= num)
					{
						p.nearDist = (float)global::System.Math.Sqrt((z - z2) * (z - z2) + ((x - x2) * (x - x2) + (y - y2) * (y - y2)));
						p.nearPoint = pointDict[item];
					}
				}
			}
		}

		private Point GetNearPointPair()
		{
			global::System.Collections.Generic.List<global::MagicaReductionMesh.PolygonLinkReduction.Point>.Enumerator enumerator = pointList.GetEnumerator();
			float num = 10000f;
			Point result = null;
			try
			{
				while (enumerator.MoveNext())
				{
					Point current = enumerator.Current;
					if (current.nearPoint != null)
					{
						float nearDist = current.nearDist;
						if (nearDist < num)
						{
							num = nearDist;
							result = current;
						}
					}
				}
				return result;
			}
			finally
			{
				enumerator.Dispose();
			}
		}
	}
}
