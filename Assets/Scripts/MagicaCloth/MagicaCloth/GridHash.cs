using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class GridHash
	{
		public class Point
		{
			public int id;

			public global::Unity.Mathematics.float3 pos;
		}

		protected global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::MagicaCloth.GridHash.Point>> gridMap;

		protected float gridSize = 0.1f;

		public virtual void Create(float gridSize = 0.1f)
		{
			gridMap = new global::System.Collections.Generic.Dictionary<uint, global::System.Collections.Generic.List<global::MagicaCloth.GridHash.Point>>();
			this.gridSize = gridSize;
		}

		public virtual void AddPoint(global::Unity.Mathematics.float3 pos, int id)
		{
			Point point = new Point();
			point.id = id;
			point.pos = pos;
			global::Unity.Mathematics.int3 gridPos = GetGridPos(pos, gridSize);
			if (gridMap.ContainsKey((uint)((gridPos.x & 0x3FF) | ((gridPos.y & 0x3FF) << 10) | ((gridPos.z & 0x3FF) << 20))))
			{
				gridMap[(uint)((gridPos.x & 0x3FF) | ((gridPos.y & 0x3FF) << 10) | ((gridPos.z & 0x3FF) << 20))].Add(point);
				return;
			}
			global::System.Collections.Generic.List<global::MagicaCloth.GridHash.Point> list = new global::System.Collections.Generic.List<global::MagicaCloth.GridHash.Point>();
			list.Add(point);
			gridMap.Add((uint)((gridPos.x & 0x3FF) | ((gridPos.y & 0x3FF) << 10) | ((gridPos.z & 0x3FF) << 20)), list);
		}

		public virtual void Remove(global::Unity.Mathematics.float3 pos, int id)
		{
			global::Unity.Mathematics.int3 gridPos = GetGridPos(pos, gridSize);
			if (gridMap.ContainsKey((uint)((gridPos.x & 0x3FF) | ((gridPos.y & 0x3FF) << 10) | ((gridPos.z & 0x3FF) << 20))))
			{
				global::System.Collections.Generic.List<global::MagicaCloth.GridHash.Point> list = gridMap[(uint)((gridPos.x & 0x3FF) | ((gridPos.y & 0x3FF) << 10) | ((gridPos.z & 0x3FF) << 20))];
				if (list.Count < 1)
				{
					return;
				}
				int num = 0;
				while (list[num].id != id)
				{
					if (num + 1 >= list.Count)
					{
						return;
					}
					num++;
				}
				list.RemoveAt(num);
			}
			else
			{
				global::UnityEngine.Debug.LogError("remove faild!");
			}
		}

		public void Clear()
		{
			gridMap.Clear();
		}

		public static global::Unity.Mathematics.int3 GetGridPos(global::Unity.Mathematics.float3 pos, float gridSize)
		{
			global::Unity.Mathematics.float3 float5 = global::Unity.Mathematics.math.floor(new global::Unity.Mathematics.float3
			{
				x = pos.x / gridSize,
				y = pos.y / gridSize,
				z = pos.z / gridSize
			});
			global::Unity.Mathematics.int3 result = default;
			long num;
			if (float5.y == float.PositiveInfinity)
			{
				num = long.MinValue;
			}
			else
			{
				float y = float5.y;
				num = (long)((ulong)(uint)((y == y) ? ((!(y < 2.1474836E+09f)) ? int.MaxValue : ((y > -2.1474836E+09f) ? ((int)y) : int.MinValue)) : 0) << 32);
			}
			uint num2 = (uint)(num & 0xFFFFFFFFL);
			long num3;
			if (float5.x == float.PositiveInfinity)
			{
				num3 = 2147483648L;
			}
			else
			{
				float x = float5.x;
				num3 = (uint)((x == x) ? ((!(x < 2.1474836E+09f)) ? int.MaxValue : ((x > -2.1474836E+09f) ? ((int)x) : int.MinValue)) : 0);
			}
			result.x = (int)num2 | (int)(num3 & 0xFFFFFFFFL);
			long num4;
			if (float5.y == float.PositiveInfinity)
			{
				num4 = long.MinValue;
			}
			else
			{
				float y2 = float5.y;
				num4 = (long)((ulong)(uint)((y2 == y2) ? ((!(y2 < 2.1474836E+09f)) ? int.MaxValue : ((y2 > -2.1474836E+09f) ? ((int)y2) : int.MinValue)) : 0) << 32);
			}
			uint num5 = (uint)((ulong)num4 >> 32);
			long num6;
			if (float5.x == float.PositiveInfinity)
			{
				num6 = 2147483648L;
			}
			else
			{
				float x2 = float5.x;
				num6 = (uint)((x2 == x2) ? ((!(x2 < 2.1474836E+09f)) ? int.MaxValue : ((x2 > -2.1474836E+09f) ? ((int)x2) : int.MinValue)) : 0);
			}
			result.y = (int)num5 | (int)((ulong)num6 >> 32);
			long num7;
			if (float5.z == float.PositiveInfinity)
			{
				num7 = 2147483648L;
			}
			else
			{
				float z = float5.z;
				num7 = (uint)((z == z) ? ((!(z < 2.1474836E+09f)) ? int.MaxValue : ((z > -2.1474836E+09f) ? ((int)z) : int.MinValue)) : 0);
			}
			result.z = (int)(num7 & 0xFFFFFFFFL);
			return result;
		}

		public static uint GetGridHash(global::Unity.Mathematics.int3 pos)
		{
			return (uint)((pos.x & 0x3FF) | ((pos.y & 0x3FF) << 10) | ((pos.z & 0x3FF) << 20));
		}

		public static uint GetGridHash(global::Unity.Mathematics.float3 pos, float gridSize)
		{
			global::Unity.Mathematics.int3 gridPos = GetGridPos(pos, gridSize);
			return (uint)((gridPos.x & 0x3FF) | ((gridPos.y & 0x3FF) << 10) | ((gridPos.z & 0x3FF) << 20));
		}
	}
}
