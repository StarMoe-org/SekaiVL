using System;
using System.Collections.Generic;
using Unity.Mathematics;

namespace MagicaCloth
{
	public class NearPointSearch : GridHash
	{
		private float radius;

		private global::System.Collections.Generic.Dictionary<int, int> nearDict = new global::System.Collections.Generic.Dictionary<int, int>();

		private global::System.Collections.Generic.Dictionary<int, float> distDict = new global::System.Collections.Generic.Dictionary<int, float>();

		private global::System.Collections.Generic.HashSet<uint> lockPairSet = new global::System.Collections.Generic.HashSet<uint>();

		public void Create(global::Unity.Mathematics.float3[] positionList, float radius)
		{
			base.Create(radius);
			this.radius = radius;
			int num = positionList.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			int num4 = 0;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				AddPoint(positionList[(nint)num2], num4);
				int num5 = positionList.Length;
				if (num2 + 1L >= num5)
				{
					break;
				}
				num2++;
				num3 = (uint)num5;
				num4++;
			}
		}

		public void SearchNearPointAll()
		{
			foreach (global::System.Collections.Generic.List<global::MagicaCloth.GridHash.Point> value in gridMap.Values)
			{
				foreach (Point item in value)
				{
					SearchNearPoint(item.id, item.pos);
				}
			}
		}

		public void SearchNearPoint(int id, global::Unity.Mathematics.float3 pos)
		{
			float num = gridSize;
			float num2 = radius;
			global::Unity.Mathematics.int3 gridPos = GridHash.GetGridPos(new global::Unity.Mathematics.float3
			{
				x = pos.x - num2,
				y = pos.y - num2,
				z = pos.z - num2
			}, num);
			float num3 = gridSize;
			float num4 = radius;
			global::Unity.Mathematics.int3 gridPos2 = GridHash.GetGridPos(new global::Unity.Mathematics.float3
			{
				x = pos.x + num4,
				y = pos.y + num4,
				z = pos.z + num4
			}, num3);
			global::System.Collections.Generic.Dictionary<int, int> dictionary;
			if (gridPos.x > gridPos2.x)
			{
				dictionary = nearDict;
			}
			else
			{
				int x = gridPos.x;
				float num5 = 100000f;
				int num6 = -1;
				bool flag = true;
				int num7 = x;
				while (true)
				{
					if (gridPos.y <= gridPos2.y)
					{
						int num8 = gridPos.y;
						while (true)
						{
							if (gridPos.z <= gridPos2.z)
							{
								int num9 = gridPos.z;
								while (true)
								{
									uint key = (uint)((num7 & 0x3FF) | ((num8 & 0x3FF) << 10) | ((num9 & 0x3FF) << 20));
									if (gridMap.ContainsKey(key))
									{
										foreach (Point item in gridMap[key])
										{
											if (item.id != id)
											{
												float x2 = item.pos.x;
												float y = item.pos.y;
												float z = item.pos.z;
												if ((float)global::System.Math.Sqrt((pos.z - z) * (pos.z - z) + ((pos.x - x2) * (pos.x - x2) + (pos.y - y) * (pos.y - y))) < num5)
												{
													num6 = item.id;
													float num10 = (float)global::System.Math.Sqrt((pos.z - z) * (pos.z - z) + ((pos.x - x2) * (pos.x - x2) + (pos.y - y) * (pos.y - y)));
													flag = (uint)num6 >> 31 != 0;
													num5 = num10;
												}
											}
										}
									}
									if (num9 + 1 > gridPos2.z)
									{
										break;
									}
									num9++;
								}
							}
							if (num8 + 1 > gridPos2.y)
							{
								break;
							}
							num8++;
						}
					}
					if (num7 + 1 > gridPos2.x)
					{
						break;
					}
					num7++;
				}
				dictionary = nearDict;
				if (!flag)
				{
					dictionary[id] = num6;
					distDict[id] = num5;
					return;
				}
			}
			if (dictionary.ContainsKey(id))
			{
				bool flag2 = nearDict.Remove(id);
				bool flag3 = distDict.Remove(id);
			}
		}

		public void SearchNearPoint(global::Unity.Mathematics.float3 pos, float r)
		{
			global::Unity.Mathematics.int3 int5 = GridHash.GetGridPos(gridSize: gridSize, pos: new global::Unity.Mathematics.float3
			{
				x = pos.x - r,
				y = pos.y - r,
				z = pos.z - r
			});
			global::Unity.Mathematics.int3 int6 = GridHash.GetGridPos(gridSize: gridSize, pos: new global::Unity.Mathematics.float3
			{
				x = pos.x + r,
				y = pos.y + r,
				z = pos.z + r
			});
			if (int5.x > int6.x)
			{
				return;
			}
			int num = int5.x;
			while (true)
			{
				if (int5.y <= int6.y)
				{
					int num2 = int5.y;
					while (true)
					{
						if (int5.z <= int6.z)
						{
							int num3 = int5.z;
							while (true)
							{
								uint key = (uint)((num & 0x3FF) | ((num2 & 0x3FF) << 10) | ((num3 & 0x3FF) << 20));
								if (gridMap.ContainsKey(key))
								{
									foreach (Point item in gridMap[key])
									{
										SearchNearPoint(item.id, item.pos);
									}
								}
								if (num3 + 1 > int6.z)
								{
									break;
								}
								num3++;
							}
						}
						if (num2 + 1 > int6.y)
						{
							break;
						}
						num2++;
					}
				}
				if (num + 1 > int6.x)
				{
					break;
				}
				num++;
			}
		}

		public override void AddPoint(global::Unity.Mathematics.float3 pos, int id)
		{
			base.AddPoint(pos, id);
		}

		public override void Remove(global::Unity.Mathematics.float3 pos, int id)
		{
			base.Remove(pos, id);
			if (nearDict.ContainsKey(id))
			{
				bool flag = nearDict.Remove(id);
				distDict.Remove(id);
			}
		}

		public void AddLockPair(int id1, int id2)
		{
			lockPairSet.Add((uint)((id1 <= id2) ? ((id2 & 0xFFFF) | ((id1 & 0xFFFF) << 16)) : ((id1 & 0xFFFF) | ((id2 & 0xFFFF) << 16))));
		}

		public bool GetNearPointPair(out int id1, out int id2)
		{
			global::System.Collections.Generic.Dictionary<int, int>.Enumerator enumerator = nearDict.GetEnumerator();
			float num = 100000f;
			int num2 = -1;
			int num3 = -1;
			bool flag = true;
			bool flag2 = true;
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.KeyValuePair<int, int> current = enumerator.Current;
					if (current.Value != -1 && !lockPairSet.Contains((uint)(((current.Key <= current.Value) ? current.Value : current.Key) & 0xFFFF) | ((uint)((current.Key <= current.Value) ? ((current.Key & 0xFFFF) << 16) : ((current.Value & 0xFFFF) << 16)) >> 16 << 16)))
					{
						float num4 = distDict[current.Key];
						if (num4 < num && !(num4 > radius))
						{
							int key = current.Key;
							int value = current.Value;
							byte b = (byte)((uint)current.Key >> 31);
							flag2 = (byte)((uint)current.Value >> 31) != 0;
							flag = b != 0;
							num3 = value;
							num2 = key;
							num = num4;
						}
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			id1 = (((num2 | num3) < 0) ? (-1) : num2);
			id2 = (((num2 | num3) < 0) ? (-1) : num3);
			return !flag && !flag2;
		}

		public override string ToString()
		{
			global::System.Collections.Generic.Dictionary<int, int>.Enumerator enumerator = nearDict.GetEnumerator();
			string text = "";
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.KeyValuePair<int, int> current = enumerator.Current;
					text += $"[{current.Key}] -> {current.Value} {distDict[current.Key]}\n";
				}
				return text;
			}
			finally
			{
				enumerator.Dispose();
			}
		}
	}
}
