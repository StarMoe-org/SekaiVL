using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaReductionMesh
{
	public class NearPointReduction
	{
		public class Point
		{
			public MeshData.ShareVertex shareVertex;

			public global::UnityEngine.Vector3 pos;

			public global::UnityEngine.Vector3Int grid;

			public Point nearPoint;

			public float nearDist;
		}

		protected MeshData meshData;

		private global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point> pointList = new global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point>();

		protected global::System.Collections.Generic.Dictionary<global::UnityEngine.Vector3Int, global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point>> gridMap = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Vector3Int, global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point>>();

		protected float gridSize = 0.05f;

		private float searchRadius;

		private global::System.Collections.Generic.Dictionary<global::MagicaReductionMesh.NearPointReduction.Point, global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point>> nearPointDict = new global::System.Collections.Generic.Dictionary<global::MagicaReductionMesh.NearPointReduction.Point, global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point>>();

		public int PointCount => pointList.Count;

		public NearPointReduction(float radius = 0.05f)
		{
			gridSize = radius + radius;
			searchRadius = radius;
		}

		public void Create(MeshData meshData)
		{
			this.meshData = meshData;
			foreach (MeshData.ShareVertex shareVertex in meshData.shareVertexList)
			{
				Point point = AddPoint(shareVertex, shareVertex.wpos);
			}
			SearchNearPointAll();
		}

		public void Reduction()
		{
			global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point> list = new global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point>();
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
				if (nearPointDict.ContainsKey(nearPointPair))
				{
					list.AddRange(nearPointDict[nearPointPair]);
					bool flag = nearPointDict.Remove(nearPointPair);
				}
				if (nearPointDict.ContainsKey(nearPoint))
				{
					list.AddRange(nearPointDict[nearPoint]);
					bool flag2 = nearPointDict.Remove(nearPoint);
				}
				list.Add(nearPointPair);
				foreach (Point item in list)
				{
					item.nearPoint = null;
					item.nearDist = 100000f;
				}
				Remove(nearPoint);
				meshData.CombineVertex(shareVertex, shareVertex2);
				global::UnityEngine.Vector3 wpos = shareVertex.wpos;
				RemoveGrid(nearPointPair);
				nearPointPair.pos = wpos;
				AddGrid(nearPointPair);
				foreach (Point item2 in list)
				{
					SearchNearPoint(item2, searchRadius, null);
				}
				nearPointPair = GetNearPointPair();
			}
			while (nearPointPair != null);
		}

		private Point AddPoint(MeshData.ShareVertex sv, global::UnityEngine.Vector3 pos)
		{
			Point point = new Point();
			global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point> list = pointList;
			point.shareVertex = sv;
			point.pos = pos;
			list.Add(point);
			AddGrid(point);
			return point;
		}

		private void AddGrid(Point p)
		{
			float x = p.pos.x;
			float y = p.pos.y;
			float num = gridSize;
			float z = p.pos.z;
			long num2;
			if ((float)global::System.Math.Floor(y / num) == float.PositiveInfinity)
			{
				num2 = long.MinValue;
			}
			else
			{
				float num3 = (float)global::System.Math.Floor(y / num);
				num2 = (long)((ulong)(uint)((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) << 32);
			}
			uint num4 = (uint)(num2 & 0xFFFFFFFFL);
			long num5;
			if ((float)global::System.Math.Floor(x / num) == float.PositiveInfinity)
			{
				num5 = 2147483648L;
			}
			else
			{
				float num6 = (float)global::System.Math.Floor(x / num);
				num5 = (uint)((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			int x2 = (int)num4 | (int)(num5 & 0xFFFFFFFFL);
			long num7;
			if ((float)global::System.Math.Floor(y / num) == float.PositiveInfinity)
			{
				num7 = long.MinValue;
			}
			else
			{
				float num8 = (float)global::System.Math.Floor(y / num);
				num7 = (long)((ulong)(uint)((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0) << 32);
			}
			uint num9 = (uint)((ulong)num7 >> 32);
			long num10;
			if ((float)global::System.Math.Floor(x / num) == float.PositiveInfinity)
			{
				num10 = 2147483648L;
			}
			else
			{
				float num11 = (float)global::System.Math.Floor(x / num);
				num10 = (uint)((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
			}
			int y2 = (int)num9 | (int)((ulong)num10 >> 32);
			long num12;
			if ((float)global::System.Math.Floor(z / num) == float.PositiveInfinity)
			{
				num12 = 2147483648L;
			}
			else
			{
				float num13 = (float)global::System.Math.Floor(z / num);
				num12 = (uint)((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
			}
			p.grid = new global::UnityEngine.Vector3Int(x2, y2, (int)(num12 & 0xFFFFFFFFL));
			global::System.Collections.Generic.Dictionary<global::UnityEngine.Vector3Int, global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point>> dictionary = gridMap;
			long num14;
			if ((float)global::System.Math.Floor(y / num) == float.PositiveInfinity)
			{
				num14 = long.MinValue;
			}
			else
			{
				float num15 = (float)global::System.Math.Floor(y / num);
				num14 = (long)((ulong)(uint)((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0) << 32);
			}
			uint num16 = (uint)(num14 & 0xFFFFFFFFL);
			long num17;
			if ((float)global::System.Math.Floor(x / num) == float.PositiveInfinity)
			{
				num17 = 2147483648L;
			}
			else
			{
				float num18 = (float)global::System.Math.Floor(x / num);
				num17 = (uint)((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
			}
			int x3 = (int)num16 | (int)(num17 & 0xFFFFFFFFL);
			long num19;
			if ((float)global::System.Math.Floor(y / num) == float.PositiveInfinity)
			{
				num19 = long.MinValue;
			}
			else
			{
				float num20 = (float)global::System.Math.Floor(y / num);
				num19 = (long)((ulong)(uint)((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0) << 32);
			}
			uint num21 = (uint)((ulong)num19 >> 32);
			long num22;
			if ((float)global::System.Math.Floor(x / num) == float.PositiveInfinity)
			{
				num22 = 2147483648L;
			}
			else
			{
				float num23 = (float)global::System.Math.Floor(x / num);
				num22 = (uint)((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
			}
			int y3 = (int)num21 | (int)((ulong)num22 >> 32);
			long num24;
			if ((float)global::System.Math.Floor(z / num) == float.PositiveInfinity)
			{
				num24 = 2147483648L;
			}
			else
			{
				float num25 = (float)global::System.Math.Floor(z / num);
				num24 = (uint)((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0);
			}
			if (dictionary.ContainsKey(new global::UnityEngine.Vector3Int(x3, y3, (int)(num24 & 0xFFFFFFFFL))))
			{
				global::System.Collections.Generic.Dictionary<global::UnityEngine.Vector3Int, global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point>> dictionary2 = gridMap;
				long num26;
				if ((float)global::System.Math.Floor(y / num) == float.PositiveInfinity)
				{
					num26 = long.MinValue;
				}
				else
				{
					float num27 = (float)global::System.Math.Floor(y / num);
					num26 = (long)((ulong)(uint)((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0) << 32);
				}
				uint num28 = (uint)(num26 & 0xFFFFFFFFL);
				long num29;
				if ((float)global::System.Math.Floor(x / num) == float.PositiveInfinity)
				{
					num29 = 2147483648L;
				}
				else
				{
					float num30 = (float)global::System.Math.Floor(x / num);
					num29 = (uint)((num30 == num30) ? ((!(num30 < 2.1474836E+09f)) ? int.MaxValue : ((num30 > -2.1474836E+09f) ? ((int)num30) : int.MinValue)) : 0);
				}
				int x4 = (int)num28 | (int)(num29 & 0xFFFFFFFFL);
				long num31;
				if ((float)global::System.Math.Floor(y / num) == float.PositiveInfinity)
				{
					num31 = long.MinValue;
				}
				else
				{
					float num32 = (float)global::System.Math.Floor(y / num);
					num31 = (long)((ulong)(uint)((num32 == num32) ? ((!(num32 < 2.1474836E+09f)) ? int.MaxValue : ((num32 > -2.1474836E+09f) ? ((int)num32) : int.MinValue)) : 0) << 32);
				}
				uint num33 = (uint)((ulong)num31 >> 32);
				long num34;
				if ((float)global::System.Math.Floor(x / num) == float.PositiveInfinity)
				{
					num34 = 2147483648L;
				}
				else
				{
					float num35 = (float)global::System.Math.Floor(x / num);
					num34 = (uint)((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0);
				}
				int y4 = (int)num33 | (int)((ulong)num34 >> 32);
				long num36;
				if ((float)global::System.Math.Floor(z / num) == float.PositiveInfinity)
				{
					num36 = 2147483648L;
				}
				else
				{
					float num37 = (float)global::System.Math.Floor(z / num);
					num36 = (uint)((num37 == num37) ? ((!(num37 < 2.1474836E+09f)) ? int.MaxValue : ((num37 > -2.1474836E+09f) ? ((int)num37) : int.MinValue)) : 0);
				}
				dictionary2[new global::UnityEngine.Vector3Int(x4, y4, (int)(num36 & 0xFFFFFFFFL))].Add(p);
				return;
			}
			global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point> list = new global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point>();
			list.Add(p);
			global::System.Collections.Generic.Dictionary<global::UnityEngine.Vector3Int, global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point>> dictionary3 = gridMap;
			long num38;
			if ((float)global::System.Math.Floor(y / num) == float.PositiveInfinity)
			{
				num38 = long.MinValue;
			}
			else
			{
				float num39 = (float)global::System.Math.Floor(y / num);
				num38 = (long)((ulong)(uint)((num39 == num39) ? ((!(num39 < 2.1474836E+09f)) ? int.MaxValue : ((num39 > -2.1474836E+09f) ? ((int)num39) : int.MinValue)) : 0) << 32);
			}
			uint num40 = (uint)(num38 & 0xFFFFFFFFL);
			long num41;
			if ((float)global::System.Math.Floor(x / num) == float.PositiveInfinity)
			{
				num41 = 2147483648L;
			}
			else
			{
				float num42 = (float)global::System.Math.Floor(x / num);
				num41 = (uint)((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0);
			}
			int x5 = (int)num40 | (int)(num41 & 0xFFFFFFFFL);
			long num43;
			if ((float)global::System.Math.Floor(y / num) == float.PositiveInfinity)
			{
				num43 = long.MinValue;
			}
			else
			{
				float num44 = (float)global::System.Math.Floor(y / num);
				num43 = (long)((ulong)(uint)((num44 == num44) ? ((!(num44 < 2.1474836E+09f)) ? int.MaxValue : ((num44 > -2.1474836E+09f) ? ((int)num44) : int.MinValue)) : 0) << 32);
			}
			uint num45 = (uint)((ulong)num43 >> 32);
			long num46;
			if ((float)global::System.Math.Floor(x / num) == float.PositiveInfinity)
			{
				num46 = 2147483648L;
			}
			else
			{
				float num47 = (float)global::System.Math.Floor(x / num);
				num46 = (uint)((num47 == num47) ? ((!(num47 < 2.1474836E+09f)) ? int.MaxValue : ((num47 > -2.1474836E+09f) ? ((int)num47) : int.MinValue)) : 0);
			}
			int y5 = (int)num45 | (int)((ulong)num46 >> 32);
			long num48;
			if ((float)global::System.Math.Floor(z / num) == float.PositiveInfinity)
			{
				num48 = 2147483648L;
			}
			else
			{
				float num49 = (float)global::System.Math.Floor(z / num);
				num48 = (uint)((num49 == num49) ? ((!(num49 < 2.1474836E+09f)) ? int.MaxValue : ((num49 > -2.1474836E+09f) ? ((int)num49) : int.MinValue)) : 0);
			}
			dictionary3.Add(new global::UnityEngine.Vector3Int(x5, y5, (int)(num48 & 0xFFFFFFFFL)), list);
		}

		private void RemoveGrid(Point p)
		{
			global::System.Collections.Generic.Dictionary<global::UnityEngine.Vector3Int, global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point>> dictionary = gridMap;
			global::UnityEngine.Vector3Int grid = p.grid;
			if (dictionary.ContainsKey(grid))
			{
				global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point> list = gridMap[grid];
				bool flag = list.Remove(p);
				if (list.Count == 0)
				{
					bool flag2 = gridMap.Remove(grid);
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError("remove faild!");
			}
			p.grid = global::UnityEngine.Vector3Int.zero;
		}

		private void Move(Point p, global::UnityEngine.Vector3 newpos)
		{
			RemoveGrid(p);
			p.pos = newpos;
			AddGrid(p);
		}

		private void Remove(Point p)
		{
			RemoveGrid(p);
			pointList.Remove(p);
		}

		protected global::UnityEngine.Vector3Int GetGridPos(global::UnityEngine.Vector3 pos)
		{
			float num = gridSize;
			long num2;
			if ((float)global::System.Math.Floor(pos.y / num) == float.PositiveInfinity)
			{
				num2 = long.MinValue;
			}
			else
			{
				float num3 = (float)global::System.Math.Floor(pos.y / num);
				num2 = (long)((ulong)(uint)((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) << 32);
			}
			uint num4 = (uint)(num2 & 0xFFFFFFFFL);
			long num5;
			if ((float)global::System.Math.Floor(pos.x / num) == float.PositiveInfinity)
			{
				num5 = 2147483648L;
			}
			else
			{
				float num6 = (float)global::System.Math.Floor(pos.x / num);
				num5 = (uint)((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			int x = (int)num4 | (int)(num5 & 0xFFFFFFFFL);
			long num7;
			if ((float)global::System.Math.Floor(pos.y / num) == float.PositiveInfinity)
			{
				num7 = long.MinValue;
			}
			else
			{
				float num8 = (float)global::System.Math.Floor(pos.y / num);
				num7 = (long)((ulong)(uint)((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0) << 32);
			}
			uint num9 = (uint)((ulong)num7 >> 32);
			long num10;
			if ((float)global::System.Math.Floor(pos.x / num) == float.PositiveInfinity)
			{
				num10 = 2147483648L;
			}
			else
			{
				float num11 = (float)global::System.Math.Floor(pos.x / num);
				num10 = (uint)((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
			}
			int y = (int)num9 | (int)((ulong)num10 >> 32);
			long num12;
			if ((float)global::System.Math.Floor(pos.z / num) == float.PositiveInfinity)
			{
				num12 = 2147483648L;
			}
			else
			{
				float num13 = (float)global::System.Math.Floor(pos.z / num);
				num12 = (uint)((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
			}
			return new global::UnityEngine.Vector3Int(x, y, (int)(num12 & 0xFFFFFFFFL));
		}

		private void SearchNearPointAll()
		{
			nearPointDict.Clear();
			foreach (global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point> value in gridMap.Values)
			{
				foreach (Point item in value)
				{
					SearchNearPoint(item, searchRadius, null);
				}
			}
		}

		private void SearchNearPoint(Point p, float radius, Point ignorePoint)
		{
			Point nearPoint = p.nearPoint;
			if (nearPoint != null && nearPointDict.ContainsKey(nearPoint))
			{
				bool flag = nearPointDict[p.nearPoint].Remove(p);
			}
			float num = gridSize;
			int x = ((global::UnityEngine.Vector3Int)p.grid).x;
			int y = ((global::UnityEngine.Vector3Int)p.grid).y;
			int z = ((global::UnityEngine.Vector3Int)p.grid).z;
			int num2 = x;
			long num3;
			if (radius / num == float.PositiveInfinity)
			{
				num3 = 2147483649L;
			}
			else
			{
				float num4 = radius / num;
				num3 = (uint)(((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) + 1);
			}
			int num5 = num2 - (int)(num3 & 0xFFFFFFFFL);
			long num6;
			if (radius / num == float.PositiveInfinity)
			{
				num6 = 2147483649L;
			}
			else
			{
				float num7 = radius / num;
				num6 = (uint)(((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) + 1);
			}
			if (num5 <= (int)(num6 & 0xFFFFFFFFL) + x)
			{
				int num8 = x;
				long num9;
				if (radius / num == float.PositiveInfinity)
				{
					num9 = 2147483649L;
				}
				else
				{
					float num10 = radius / num;
					num9 = (uint)(((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0) + 1);
				}
				int num11 = num8 - (int)(num9 & 0xFFFFFFFFL);
				float num12 = 100000f;
				Point point = null;
				int num13 = num11;
				while (true)
				{
					int num14 = y;
					long num15;
					if (radius / num == float.PositiveInfinity)
					{
						num15 = 2147483649L;
					}
					else
					{
						float num16 = radius / num;
						num15 = (uint)(((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0) + 1);
					}
					int num17 = num14 - (int)(num15 & 0xFFFFFFFFL);
					int num18 = y;
					long num19;
					if (radius / num == float.PositiveInfinity)
					{
						num19 = 2147483649L;
					}
					else
					{
						float num20 = radius / num;
						num19 = (uint)(((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0) + 1);
					}
					if (num17 <= num18 + (int)(num19 & 0xFFFFFFFFL))
					{
						int num21 = y;
						long num22;
						if (radius / num == float.PositiveInfinity)
						{
							num22 = 2147483649L;
						}
						else
						{
							float num23 = radius / num;
							num22 = (uint)(((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0) + 1);
						}
						int num24 = num21 - (int)(num22 & 0xFFFFFFFFL);
						while (true)
						{
							int num25 = z;
							long num26;
							if (radius / num == float.PositiveInfinity)
							{
								num26 = 2147483649L;
							}
							else
							{
								float num27 = radius / num;
								num26 = (uint)(((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0) + 1);
							}
							int num28 = num25 - (int)(num26 & 0xFFFFFFFFL);
							int num29 = z;
							long num30;
							if (radius / num == float.PositiveInfinity)
							{
								num30 = 2147483649L;
							}
							else
							{
								float num31 = radius / num;
								num30 = (uint)(((num31 == num31) ? ((!(num31 < 2.1474836E+09f)) ? int.MaxValue : ((num31 > -2.1474836E+09f) ? ((int)num31) : int.MinValue)) : 0) + 1);
							}
							if (num28 <= num29 + (int)(num30 & 0xFFFFFFFFL))
							{
								int num32 = z;
								long num33;
								if (radius / num == float.PositiveInfinity)
								{
									num33 = 2147483649L;
								}
								else
								{
									float num34 = radius / num;
									num33 = (uint)(((num34 == num34) ? ((!(num34 < 2.1474836E+09f)) ? int.MaxValue : ((num34 > -2.1474836E+09f) ? ((int)num34) : int.MinValue)) : 0) + 1);
								}
								int num35 = num32 - (int)(num33 & 0xFFFFFFFFL);
								while (true)
								{
									if (gridMap.ContainsKey(new global::UnityEngine.Vector3Int(num13, num24, num35)))
									{
										foreach (Point item in gridMap[new global::UnityEngine.Vector3Int(num13, num24, num35)])
										{
											if (item != p && item != ignorePoint)
											{
												if (item == null)
												{
													throw new global::System.NullReferenceException();
												}
												float x2 = item.pos.x;
												float y2 = item.pos.y;
												float z2 = item.pos.z;
												float x3 = p.pos.x;
												float y3 = p.pos.y;
												float z3 = p.pos.z;
												Point point2 = ((!(!((float)global::System.Math.Sqrt((z2 - z3) * (z2 - z3) + ((x2 - x3) * (x2 - x3) + (y2 - y3) * (y2 - y3))) < num12) | !((float)global::System.Math.Sqrt((z2 - z3) * (z2 - z3) + ((x2 - x3) * (x2 - x3) + (y2 - y3) * (y2 - y3))) <= radius))) ? item : point);
												num12 = ((!(!((float)global::System.Math.Sqrt((z2 - z3) * (z2 - z3) + ((x2 - x3) * (x2 - x3) + (y2 - y3) * (y2 - y3))) < num12) | !((float)global::System.Math.Sqrt((z2 - z3) * (z2 - z3) + ((x2 - x3) * (x2 - x3) + (y2 - y3) * (y2 - y3))) <= radius))) ? ((float)global::System.Math.Sqrt((z2 - z3) * (z2 - z3) + ((x2 - x3) * (x2 - x3) + (y2 - y3) * (y2 - y3)))) : num12);
												point = point2;
											}
										}
									}
									int num36 = num35 + 1;
									int num37 = z;
									long num38;
									if (radius / num == float.PositiveInfinity)
									{
										num38 = 2147483649L;
									}
									else
									{
										float num39 = radius / num;
										num38 = (uint)(((num39 == num39) ? ((!(num39 < 2.1474836E+09f)) ? int.MaxValue : ((num39 > -2.1474836E+09f) ? ((int)num39) : int.MinValue)) : 0) + 1);
									}
									if (num36 > num37 + (int)(num38 & 0xFFFFFFFFL))
									{
										break;
									}
									num35++;
								}
							}
							int num40 = num24 + 1;
							int num41 = y;
							long num42;
							if (radius / num == float.PositiveInfinity)
							{
								num42 = 2147483649L;
							}
							else
							{
								float num43 = radius / num;
								num42 = (uint)(((num43 == num43) ? ((!(num43 < 2.1474836E+09f)) ? int.MaxValue : ((num43 > -2.1474836E+09f) ? ((int)num43) : int.MinValue)) : 0) + 1);
							}
							if (num40 > num41 + (int)(num42 & 0xFFFFFFFFL))
							{
								break;
							}
							num24++;
						}
					}
					int num44 = num13 + 1;
					long num45;
					if (radius / num == float.PositiveInfinity)
					{
						num45 = 2147483649L;
					}
					else
					{
						float num46 = radius / num;
						num45 = (uint)(((num46 == num46) ? ((!(num46 < 2.1474836E+09f)) ? int.MaxValue : ((num46 > -2.1474836E+09f) ? ((int)num46) : int.MinValue)) : 0) + 1);
					}
					if (num44 > (int)(num45 & 0xFFFFFFFFL) + x)
					{
						break;
					}
					num13++;
				}
				if (point == null)
				{
					p.nearPoint = null;
					p.nearDist = 100000f;
					return;
				}
				p.nearPoint = point;
				p.nearDist = num12;
				if (!nearPointDict.ContainsKey(point))
				{
					nearPointDict.Add(point, new global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point>());
				}
				nearPointDict[point].Add(p);
			}
			else
			{
				p.nearPoint = null;
				p.nearDist = 100000f;
			}
		}

		private Point GetNearPointPair()
		{
			global::System.Collections.Generic.List<global::MagicaReductionMesh.NearPointReduction.Point>.Enumerator enumerator = pointList.GetEnumerator();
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
