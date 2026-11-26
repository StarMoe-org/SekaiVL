using System;
using System.Collections.Generic;
using System.Linq;
using UTJ.GameObjectExtensions;
using UnityEngine;

namespace UTJ
{
	public static class SpringBoneSetup
	{
		public static void DestroyUnityObject(UnityEngine.Object objectToDestroy)
		{
			UnityEngine.Object.DestroyImmediate(objectToDestroy);
		}

		public static void DestroySpringManagersAndBones(global::UnityEngine.GameObject rootObject)
		{
			DestroyPivotObjects(rootObject);
			SpringManager[] componentsInChildren = rootObject.GetComponentsInChildren<SpringManager>(includeInactive: true);
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					DestroyUnityObject(componentsInChildren[(nint)num]);
					if (num + 1L >= componentsInChildren.Length)
					{
						break;
					}
					num++;
				}
			}
			SpringBone[] componentsInChildren2 = rootObject.GetComponentsInChildren<SpringBone>(includeInactive: true);
			if (componentsInChildren2.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				DestroyUnityObject(componentsInChildren2[(nint)num2]);
				if (num2 + 1L >= componentsInChildren2.Length)
				{
					break;
				}
				num2++;
			}
		}

		public static void FindAndAssignSpringBones(SpringManager springManager, bool includeInactive = false)
		{
			if (springManager != null)
			{
				springManager.springBones = GetSpringBonesSortedByDepth(springManager.gameObject, includeInactive).ToArray();
			}
		}

		public static void AssignSpringBonesRecursively(global::UnityEngine.Transform rootObject)
		{
			if (rootObject.childCount == 0)
			{
				return;
			}
			if (rootObject.gameObject.GetComponent<SpringBone>() == null)
			{
				SpringBone springBone = rootObject.gameObject.AddComponent<SpringBone>();
			}
			if (rootObject.childCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				AssignSpringBonesRecursively(rootObject.GetChild(num));
				if (num + 1 >= rootObject.childCount)
				{
					break;
				}
				num++;
			}
		}

		public static global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, global::System.Collections.Generic.List<global::UTJ.SpringBone>> GetPivotToSpringBoneMap(global::UnityEngine.GameObject rootObject)
		{
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Transform> skinBones = rootObject.GetAllBones();
			global::System.Collections.Generic.IEnumerable<global::UTJ.SpringBone> enumerable = from bone in rootObject.GetComponentsInChildren<SpringBone>(includeInactive: true)
				where bone.pivotNode != null && !skinBones.Contains(bone.pivotNode)
				select bone;
			global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, global::System.Collections.Generic.List<global::UTJ.SpringBone>> dictionary = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, global::System.Collections.Generic.List<global::UTJ.SpringBone>>();
			foreach (SpringBone item in enumerable)
			{
				global::System.Collections.Generic.List<global::UTJ.SpringBone> list;
				global::System.Collections.Generic.List<global::UTJ.SpringBone> value2;
				if (dictionary.TryGetValue(item.pivotNode, out var value))
				{
					list = value;
					value2 = value;
				}
				else
				{
					list = new global::System.Collections.Generic.List<global::UTJ.SpringBone>();
					value2 = list;
				}
				list.Add(item);
				dictionary[item.pivotNode] = value2;
			}
			return dictionary;
		}

		public static void FixAllPivotNodePositions(global::UnityEngine.GameObject rootObject)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::UnityEngine.Transform, global::System.Collections.Generic.List<global::UTJ.SpringBone>> item in GetPivotToSpringBoneMap(rootObject))
			{
				float num = global::UnityEngine.Vector3.zero.x;
				float num2 = global::UnityEngine.Vector3.zero.y;
				float num3 = global::UnityEngine.Vector3.zero.z;
				foreach (SpringBone item2 in item.Value)
				{
					global::UnityEngine.Vector3 position = item2.transform.position;
					float num4 = num + position.x;
					float num5 = num2 + position.y;
					num3 += position.z;
					num2 = num5;
					num = num4;
				}
				int count = item.Value.Count;
				item.Key.position = new global::UnityEngine.Vector3
				{
					x = num / (float)count,
					y = num2 / (float)count,
					z = num3 / (float)count
				};
			}
		}

		public static global::UnityEngine.GameObject CreateSpringPivotNode(SpringBone springBone)
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject(springBone.name + "_Pivot");
			gameObject.transform.parent = springBone.transform.parent;
			gameObject.transform.rotation = GetPivotRotation(springBone);
			gameObject.transform.position = springBone.transform.position;
			SpringBonePivot springBonePivot = gameObject.AddComponent<SpringBonePivot>();
			global::UnityEngine.Transform pivotNode = springBone.pivotNode;
			if (pivotNode != null && IsPivotProbablySafeToDestroy(pivotNode, springBone.transform.root.gameObject.GetAllBones()))
			{
				DestroyUnityObject(pivotNode.gameObject);
			}
			springBone.pivotNode = gameObject.transform;
			AngleLimits yAngleLimits = springBone.yAngleLimits;
			float min = yAngleLimits.min;
			yAngleLimits.active = true;
			if (min > -0.5f && yAngleLimits.max < 0.5f)
			{
				yAngleLimits.min = -20f;
				yAngleLimits.max = 20f;
			}
			AngleLimits zAngleLimits = springBone.zAngleLimits;
			float min2 = zAngleLimits.min;
			zAngleLimits.active = true;
			if (min2 > -0.5f)
			{
				if (!(zAngleLimits.max < 0.5f))
				{
					return gameObject;
				}
				zAngleLimits.min = 0f;
				zAngleLimits.max = 20f;
			}
			return gameObject;
		}

		public static bool IsPivotProbablySafeToDestroy(global::UnityEngine.Transform pivot, global::System.Collections.Generic.IEnumerable<global::UnityEngine.Transform> skinBones)
		{
			if (!skinBones.Contains(pivot))
			{
				if (pivot.childCount > 0)
				{
					return false;
				}
				if (pivot.GetComponent<global::UnityEngine.Renderer>() != null)
				{
					return false;
				}
				if (pivot.GetComponent<SpringBonePivot>() != null)
				{
					return true;
				}
				return pivot.name.ToLowerInvariant().EndsWith("_pivot");
			}
			return false;
		}

		private static void DestroyPivotObjects(global::UnityEngine.GameObject rootObject)
		{
			if (rootObject == null)
			{
				return;
			}
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Transform> source = from springBone in rootObject.GetComponentsInChildren<SpringBone>(includeInactive: true)
				where springBone.pivotNode != null
				select springBone.pivotNode;
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Transform> skinBones = rootObject.GetAllBones();
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> list = (from pivot in source
				where IsPivotProbablySafeToDestroy(pivot, skinBones)
				select pivot.gameObject).ToList();
			int count = list.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				DestroyUnityObject(list[num]);
				if (count == num + 1)
				{
					break;
				}
				num++;
			}
		}

		private static bool IsPivotSideDirectionValid(global::UnityEngine.Vector3 lookDirection, global::UnityEngine.Vector3 sideDirection)
		{
			if (!(sideDirection.z * sideDirection.z + (sideDirection.x * sideDirection.x + sideDirection.y * sideDirection.y) >= 0.1f))
			{
				return false;
			}
			return global::System.Math.Abs(lookDirection.z * sideDirection.z + (lookDirection.x * sideDirection.x + lookDirection.y * sideDirection.y)) < 0.99f;
		}

		private static global::UnityEngine.Vector3 FindClosestMeshNormalToPoint(global::UnityEngine.Transform rootObject, global::UnityEngine.Vector3 sourcePoint)
		{
			global::System.Collections.Generic.IEnumerable<global::UnityEngine.Mesh> enumerable = from renderer in rootObject.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>(includeInactive: true)
				select renderer.sharedMesh into mesh
				where mesh != null && mesh.vertexCount > 0
				select mesh;
			float x = global::UnityEngine.Vector3.up.x;
			float y = global::UnityEngine.Vector3.up.y;
			float z = global::UnityEngine.Vector3.up.z;
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Mesh> enumerator = enumerable.GetEnumerator();
			float num = x;
			float num2 = y;
			float num3 = z;
			float num4 = 1000000f;
			float x2;
			float y2;
			float z2;
			try
			{
				while (true)
				{
					x2 = x;
					y2 = y;
					z2 = z;
					while (true)
					{
						x2 = num;
						y2 = num2;
						z2 = num3;
						if (!enumerator.MoveNext())
						{
							x2 = num;
							y2 = num2;
							z2 = num3;
							goto end_IL_0130;
						}
						x2 = num;
						y2 = num2;
						z2 = num3;
						global::UnityEngine.Mesh current = enumerator.Current;
						x2 = num;
						y2 = num2;
						z2 = num3;
						x2 = num;
						y2 = num2;
						z2 = num3;
						global::UnityEngine.Vector3[] vertices = current.vertices;
						x2 = num;
						y2 = num2;
						z2 = num3;
						global::UnityEngine.Vector3[] normals = current.normals;
						if (vertices == null || normals == null)
						{
							continue;
						}
						int num5 = vertices.Length;
						if (num5 != normals.Length)
						{
							continue;
						}
						long num14;
						int num15;
						if (num5 >= 1)
						{
							long num6 = 0L;
							int num7 = 0;
							int num8 = -1;
							float x3;
							float y3;
							float z3;
							while (true)
							{
								x3 = vertices[(nint)num6].x;
								y3 = vertices[(nint)num6].y;
								z3 = vertices[(nint)num6].z;
								if ((uint)num5 == num6 + 1L)
								{
									break;
								}
								long num9 = num6 + 1L;
								float num10 = ((!((x3 - sourcePoint.x) * (x3 - sourcePoint.x) + (y3 - sourcePoint.y) * (y3 - sourcePoint.y) + (z3 - sourcePoint.z) * (z3 - sourcePoint.z) < num4)) ? num4 : ((x3 - sourcePoint.x) * (x3 - sourcePoint.x) + (y3 - sourcePoint.y) * (y3 - sourcePoint.y) + (z3 - sourcePoint.z) * (z3 - sourcePoint.z)));
								int num11 = num7 + 1;
								num8 = ((!((x3 - sourcePoint.x) * (x3 - sourcePoint.x) + (y3 - sourcePoint.y) * (y3 - sourcePoint.y) + (z3 - sourcePoint.z) * (z3 - sourcePoint.z) < num4)) ? num8 : num7);
								num7 = num11;
								num4 = num10;
								num6 = num9;
							}
							int num12 = ((!((x3 - sourcePoint.x) * (x3 - sourcePoint.x) + (y3 - sourcePoint.y) * (y3 - sourcePoint.y) + (z3 - sourcePoint.z) * (z3 - sourcePoint.z) < num4)) ? num8 : num7);
							ulong num13 = ((!((x3 - sourcePoint.x) * (x3 - sourcePoint.x) + (y3 - sourcePoint.y) * (y3 - sourcePoint.y) + (z3 - sourcePoint.z) * (z3 - sourcePoint.z) < num4)) ? ((uint)num8) : ((uint)num7));
							num4 = ((!((x3 - sourcePoint.x) * (x3 - sourcePoint.x) + (y3 - sourcePoint.y) * (y3 - sourcePoint.y) + (z3 - sourcePoint.z) * (z3 - sourcePoint.z) < num4)) ? num4 : ((x3 - sourcePoint.x) * (x3 - sourcePoint.x) + (y3 - sourcePoint.y) * (y3 - sourcePoint.y) + (z3 - sourcePoint.z) * (z3 - sourcePoint.z)));
							num14 = (long)num13;
							num15 = num12;
						}
						else
						{
							num15 = -1;
							num14 = 4294967295L;
						}
						if (num15 != -1)
						{
							x2 = num;
							y2 = num2;
							z2 = num3;
							global::UnityEngine.Vector3[] normals2 = current.normals;
							x2 = num;
							y2 = num2;
							z2 = num3;
							x2 = num;
							y2 = num2;
							z2 = num3;
							num = normals2[(nint)num14].x;
							num2 = normals2[(nint)num14].y;
							num3 = normals2[(nint)num14].z;
						}
						break;
					}
					continue;
					end_IL_0130:
					break;
				}
			}
			finally
			{
				enumerator?.Dispose();
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			};
		}

		private static bool TryToGetPivotSideDirection(SpringBone springBone, global::UnityEngine.Vector3 lookDirection, out global::UnityEngine.Vector3 sideDirection)
		{
			sideDirection = global::UnityEngine.Vector3.up;
			global::UnityEngine.Vector3 vector = FindClosestMeshNormalToPoint(springBone.transform.root, springBone.transform.position);
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt((lookDirection.y * vector.x - lookDirection.x * vector.y) * (lookDirection.y * vector.x - lookDirection.x * vector.y) + ((lookDirection.z * vector.y - lookDirection.y * vector.z) * (lookDirection.z * vector.y - lookDirection.y * vector.z) + (lookDirection.x * vector.z - lookDirection.z * vector.x) * (lookDirection.x * vector.z - lookDirection.z * vector.x))) > 1E-05f)
			{
				float num = (lookDirection.x * vector.z - lookDirection.z * vector.x) / (float)global::System.Math.Sqrt((lookDirection.y * vector.x - lookDirection.x * vector.y) * (lookDirection.y * vector.x - lookDirection.x * vector.y) + ((lookDirection.z * vector.y - lookDirection.y * vector.z) * (lookDirection.z * vector.y - lookDirection.y * vector.z) + (lookDirection.x * vector.z - lookDirection.z * vector.x) * (lookDirection.x * vector.z - lookDirection.z * vector.x)));
				float num2 = (lookDirection.z * vector.y - lookDirection.y * vector.z) / (float)global::System.Math.Sqrt((lookDirection.y * vector.x - lookDirection.x * vector.y) * (lookDirection.y * vector.x - lookDirection.x * vector.y) + ((lookDirection.z * vector.y - lookDirection.y * vector.z) * (lookDirection.z * vector.y - lookDirection.y * vector.z) + (lookDirection.x * vector.z - lookDirection.z * vector.x) * (lookDirection.x * vector.z - lookDirection.z * vector.x)));
				num3 = (lookDirection.y * vector.x - lookDirection.x * vector.y) / (float)global::System.Math.Sqrt((lookDirection.y * vector.x - lookDirection.x * vector.y) * (lookDirection.y * vector.x - lookDirection.x * vector.y) + ((lookDirection.z * vector.y - lookDirection.y * vector.z) * (lookDirection.z * vector.y - lookDirection.y * vector.z) + (lookDirection.x * vector.z - lookDirection.z * vector.x) * (lookDirection.x * vector.z - lookDirection.z * vector.x)));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num4 = global::UnityEngine.Vector3.zero.x;
				num5 = global::UnityEngine.Vector3.zero.y;
				num3 = global::UnityEngine.Vector3.zero.z;
			}
			float z;
			float y;
			float x;
			if ((float)global::System.Math.Sqrt((lookDirection.x * num5 - lookDirection.y * num4) * (lookDirection.x * num5 - lookDirection.y * num4) + ((lookDirection.y * num3 - lookDirection.z * num5) * (lookDirection.y * num3 - lookDirection.z * num5) + (lookDirection.z * num4 - lookDirection.x * num3) * (lookDirection.z * num4 - lookDirection.x * num3))) > 1E-05f)
			{
				float num6 = (lookDirection.y * num3 - lookDirection.z * num5) / (float)global::System.Math.Sqrt((lookDirection.x * num5 - lookDirection.y * num4) * (lookDirection.x * num5 - lookDirection.y * num4) + ((lookDirection.y * num3 - lookDirection.z * num5) * (lookDirection.y * num3 - lookDirection.z * num5) + (lookDirection.z * num4 - lookDirection.x * num3) * (lookDirection.z * num4 - lookDirection.x * num3)));
				float num7 = (lookDirection.z * num4 - lookDirection.x * num3) / (float)global::System.Math.Sqrt((lookDirection.x * num5 - lookDirection.y * num4) * (lookDirection.x * num5 - lookDirection.y * num4) + ((lookDirection.y * num3 - lookDirection.z * num5) * (lookDirection.y * num3 - lookDirection.z * num5) + (lookDirection.z * num4 - lookDirection.x * num3) * (lookDirection.z * num4 - lookDirection.x * num3)));
				z = (lookDirection.x * num5 - lookDirection.y * num4) / (float)global::System.Math.Sqrt((lookDirection.x * num5 - lookDirection.y * num4) * (lookDirection.x * num5 - lookDirection.y * num4) + ((lookDirection.y * num3 - lookDirection.z * num5) * (lookDirection.y * num3 - lookDirection.z * num5) + (lookDirection.z * num4 - lookDirection.x * num3) * (lookDirection.z * num4 - lookDirection.x * num3)));
				y = num7;
				x = num6;
			}
			else
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			bool flag = IsPivotSideDirectionValid(lookDirection, new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			});
			if (flag)
			{
				sideDirection = new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
			}
			return flag;
		}

		private static global::UnityEngine.Quaternion GetPivotRotation(SpringBone springBone)
		{
			global::UnityEngine.Vector3 vector = springBone.ComputeChildPosition();
			global::UnityEngine.Vector3 position = springBone.transform.position;
			float num3;
			float num4;
			float num5;
			if ((float)global::System.Math.Sqrt((vector.z - position.z) * (vector.z - position.z) + ((vector.x - position.x) * (vector.x - position.x) + (vector.y - position.y) * (vector.y - position.y))) > 1E-05f)
			{
				float num = (vector.x - position.x) / (float)global::System.Math.Sqrt((vector.z - position.z) * (vector.z - position.z) + ((vector.x - position.x) * (vector.x - position.x) + (vector.y - position.y) * (vector.y - position.y)));
				float num2 = (vector.y - position.y) / (float)global::System.Math.Sqrt((vector.z - position.z) * (vector.z - position.z) + ((vector.x - position.x) * (vector.x - position.x) + (vector.y - position.y) * (vector.y - position.y)));
				num3 = (vector.z - position.z) / (float)global::System.Math.Sqrt((vector.z - position.z) * (vector.z - position.z) + ((vector.x - position.x) * (vector.x - position.x) + (vector.y - position.y) * (vector.y - position.y)));
				num4 = num2;
				num5 = num;
			}
			else
			{
				num5 = global::UnityEngine.Vector3.zero.x;
				num4 = global::UnityEngine.Vector3.zero.y;
				num3 = global::UnityEngine.Vector3.zero.z;
			}
			float num6;
			float num7;
			float num8;
			if (TryToGetPivotSideDirection(springBone, new global::UnityEngine.Vector3
			{
				x = num5,
				y = num4,
				z = num3
			}, out var sideDirection))
			{
				float z = sideDirection.z;
				float x = sideDirection.x;
				num6 = sideDirection.y;
				num7 = x;
				num8 = z;
			}
			else
			{
				global::UnityEngine.Vector3 position2 = springBone.transform.position;
				if ((float)global::System.Math.Sqrt(position2.z * position2.z + (position2.x * position2.x + 0f)) > 1E-05f)
				{
					float num9 = position2.x / (float)global::System.Math.Sqrt(position2.z * position2.z + (position2.x * position2.x + 0f));
					float num10 = 0f / (float)global::System.Math.Sqrt(position2.z * position2.z + (position2.x * position2.x + 0f));
					num8 = position2.z / (float)global::System.Math.Sqrt(position2.z * position2.z + (position2.x * position2.x + 0f));
					num6 = num10;
					num7 = num9;
				}
				else
				{
					num7 = global::UnityEngine.Vector3.zero.x;
					num6 = global::UnityEngine.Vector3.zero.y;
					num8 = global::UnityEngine.Vector3.zero.z;
				}
				if (!IsPivotSideDirectionValid(new global::UnityEngine.Vector3
				{
					x = num5,
					y = num4,
					z = num3
				}, new global::UnityEngine.Vector3
				{
					x = num7,
					y = num6,
					z = num8
				}))
				{
					num7 = global::UnityEngine.Vector3.up.x;
					global::UnityEngine.Vector3 up = global::UnityEngine.Vector3.up;
					num6 = global::UnityEngine.Vector3.up.y;
					num8 = global::UnityEngine.Vector3.up.z;
					if (!IsPivotSideDirectionValid(new global::UnityEngine.Vector3
					{
						x = num5,
						y = num4,
						z = num3
					}, up))
					{
						num7 = global::UnityEngine.Vector3.forward.x;
						num6 = global::UnityEngine.Vector3.forward.y;
						num8 = global::UnityEngine.Vector3.forward.z;
					}
				}
			}
			global::UnityEngine.Vector3 position3 = springBone.transform.position;
			if (position3.z * num8 + (num7 * position3.x + num6 * 0f) < 0f)
			{
				float num11 = -num6;
				float num12 = -num7;
				num8 = -num8;
				num7 = num12;
				num6 = num11;
			}
			float z2;
			float y;
			float x2;
			if ((float)global::System.Math.Sqrt((num5 * num6 - num4 * num7) * (num5 * num6 - num4 * num7) + ((num4 * num8 - num3 * num6) * (num4 * num8 - num3 * num6) + (num3 * num7 - num5 * num8) * (num3 * num7 - num5 * num8))) > 1E-05f)
			{
				float num13 = (num4 * num8 - num3 * num6) / (float)global::System.Math.Sqrt((num5 * num6 - num4 * num7) * (num5 * num6 - num4 * num7) + ((num4 * num8 - num3 * num6) * (num4 * num8 - num3 * num6) + (num3 * num7 - num5 * num8) * (num3 * num7 - num5 * num8)));
				float num14 = (num3 * num7 - num5 * num8) / (float)global::System.Math.Sqrt((num5 * num6 - num4 * num7) * (num5 * num6 - num4 * num7) + ((num4 * num8 - num3 * num6) * (num4 * num8 - num3 * num6) + (num3 * num7 - num5 * num8) * (num3 * num7 - num5 * num8)));
				z2 = (num5 * num6 - num4 * num7) / (float)global::System.Math.Sqrt((num5 * num6 - num4 * num7) * (num5 * num6 - num4 * num7) + ((num4 * num8 - num3 * num6) * (num4 * num8 - num3 * num6) + (num3 * num7 - num5 * num8) * (num3 * num7 - num5 * num8)));
				y = num14;
				x2 = num13;
			}
			else
			{
				x2 = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z2 = global::UnityEngine.Vector3.zero.z;
			}
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.LookRotation(new global::UnityEngine.Vector3
			{
				x = num5,
				y = num4,
				z = num3
			}, new global::UnityEngine.Vector3
			{
				x = x2,
				y = y,
				z = z2
			});
			global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.Euler(180f, 90f, 0f);
			return new global::UnityEngine.Quaternion
			{
				x = quaternion.y * quaternion2.z + (quaternion.w * quaternion2.x + quaternion.x * quaternion2.w) - quaternion.z * quaternion2.y,
				y = quaternion.z * quaternion2.x + (quaternion.w * quaternion2.y + quaternion.y * quaternion2.w) - quaternion.x * quaternion2.z,
				z = quaternion.x * quaternion2.y + (quaternion.w * quaternion2.z + quaternion.z * quaternion2.w) - quaternion.y * quaternion2.x,
				w = quaternion.w * quaternion2.w - quaternion.x * quaternion2.x - quaternion.y * quaternion2.y - quaternion.z * quaternion2.z
			};
		}

		private static global::System.Collections.Generic.List<global::UTJ.SpringBone> GetSpringBonesSortedByDepth(global::UnityEngine.GameObject rootObject, bool includeInactive)
		{
			var list = (from bone in rootObject.GetComponentsInChildren<SpringBone>(includeInactive)
				select new
				{
					bone = bone,
					depth = global::UTJ.GameObjectExtensions.GameObjectUtil.GetTransformDepth(bone.transform)
				}).ToList();
			list.Sort((a, b) => a.depth.CompareTo(b.depth));
			return list.Select(item => item.bone).ToList();
		}
	}
}
