using System;
using UnityEngine;

namespace MagicaCloth
{
	public static class GizmoUtility
	{
		public static readonly global::UnityEngine.Color ColorDynamic = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorKinematic = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorInvalid = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.5f,
			b = 0.5f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorCollider = new global::UnityEngine.Color
		{
			g = 1f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorNonSelectedCollider = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.3f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorTriangle = new global::UnityEngine.Color
		{
			r = 1f,
			b = 1f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorStructLine = new global::UnityEngine.Color
		{
			g = 1f,
			b = 1f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorBendLine = new global::UnityEngine.Color
		{
			g = 0.5f,
			b = 1f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorNearLine = new global::UnityEngine.Color
		{
			r = 0.55f,
			g = 0.5f,
			b = 0.7f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorRotationLine = new global::UnityEngine.Color
		{
			r = 1f,
			g = 0.65f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorAdjustLine = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorAirLine = new global::UnityEngine.Color
		{
			r = 0.55f,
			g = 0.5f,
			b = 0.7f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorBasePosition = new global::UnityEngine.Color
		{
			r = 1f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorDirectionMoveLimit = new global::UnityEngine.Color
		{
			g = 1f,
			b = 1f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorPenetration = new global::UnityEngine.Color
		{
			r = 1f,
			g = 0.3f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorCollisionNormal = new global::UnityEngine.Color
		{
			r = 0.6f,
			g = 0.2f,
			b = 1f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorVelocity = new global::UnityEngine.Color
		{
			r = 1f,
			g = 0.6f,
			b = 0.2f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorSkinningBone = new global::UnityEngine.Color
		{
			r = 1f,
			g = 0.5f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorDeformerPoint = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorDeformerPointRange = new global::UnityEngine.Color
		{
			r = 0.5f,
			g = 0.2f,
			a = 1f
		};

		public static readonly global::UnityEngine.Color ColorWind = new global::UnityEngine.Color
		{
			r = 0.55f,
			g = 0.592f,
			b = 0.796f,
			a = 1f
		};

		public static void DrawWireCapsule(global::UnityEngine.Vector3 pos, global::UnityEngine.Quaternion rot, global::UnityEngine.Vector3 scl, global::UnityEngine.Vector3 ldir, global::UnityEngine.Vector3 lup, float length, float startRadius, float endRadius, bool resetMatrix = true)
		{
			global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.TRS(pos, rot, scl);
			global::UnityEngine.Gizmos.DrawWireSphere(new global::UnityEngine.Vector3
			{
				x = -(ldir.x * length),
				y = -(ldir.y * length),
				z = -(ldir.z * length)
			}, startRadius);
			global::UnityEngine.Gizmos.DrawWireSphere(new global::UnityEngine.Vector3
			{
				x = ldir.x * length,
				y = ldir.y * length,
				z = ldir.z * length
			}, endRadius);
			int num = -45;
			while (true)
			{
				global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.AngleAxis(num + 45, ldir);
				global::UnityEngine.Vector3 vector = quaternion * new global::UnityEngine.Vector3
				{
					x = lup.x * startRadius,
					y = lup.y * startRadius,
					z = lup.z * startRadius
				};
				global::UnityEngine.Vector3 vector2 = quaternion * new global::UnityEngine.Vector3
				{
					x = lup.x * endRadius,
					y = lup.y * endRadius,
					z = lup.z * endRadius
				};
				global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
				{
					x = vector.x - ldir.x * length,
					y = vector.y - ldir.y * length,
					z = vector.z - ldir.z * length
				}, new global::UnityEngine.Vector3
				{
					x = ldir.x * length + vector2.x,
					y = ldir.y * length + vector2.y,
					z = ldir.z * length + vector2.z
				});
				if ((uint)(num + 45) >= 315u)
				{
					break;
				}
				num += 45;
			}
			global::UnityEngine.Quaternion quaternion2 = global::UnityEngine.Quaternion.AngleAxis(45f, ldir);
			global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.TRS(pos, new global::UnityEngine.Quaternion
			{
				x = rot.y * quaternion2.z + (rot.w * quaternion2.x + rot.x * quaternion2.w) - rot.z * quaternion2.y,
				y = rot.z * quaternion2.x + (rot.w * quaternion2.y + rot.y * quaternion2.w) - rot.x * quaternion2.z,
				z = rot.x * quaternion2.y + (rot.w * quaternion2.z + rot.z * quaternion2.w) - rot.y * quaternion2.x,
				w = rot.w * quaternion2.w - rot.x * quaternion2.x - rot.y * quaternion2.y - rot.z * quaternion2.z
			}, scl);
			global::UnityEngine.Gizmos.DrawWireSphere(new global::UnityEngine.Vector3
			{
				x = -(ldir.x * length),
				y = -(ldir.y * length),
				z = -(ldir.z * length)
			}, startRadius);
			global::UnityEngine.Gizmos.DrawWireSphere(new global::UnityEngine.Vector3
			{
				x = ldir.x * length,
				y = ldir.y * length,
				z = ldir.z * length
			}, endRadius);
			if (resetMatrix)
			{
				global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.identity;
			}
		}

		public static void DrawWireSphere(global::UnityEngine.Vector3 pos, global::UnityEngine.Quaternion rot, global::UnityEngine.Vector3 scl, float radius, bool drawSphere, bool drawAxis, bool resetMatrix = true)
		{
			global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.TRS(pos, rot, scl);
			if (!drawSphere)
			{
				if (drawAxis)
				{
					goto IL_0076;
				}
			}
			else
			{
				global::UnityEngine.Gizmos.DrawWireSphere(global::UnityEngine.Vector3.zero, radius);
				if (drawAxis)
				{
					goto IL_0076;
				}
			}
			if (!resetMatrix)
			{
				return;
			}
			IL_02c8:
			global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.identity;
			return;
			IL_0076:
			global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
			{
				r = 1f,
				a = 1f
			};
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			float x = global::UnityEngine.Vector3.right.x;
			float y = global::UnityEngine.Vector3.right.y;
			float z = global::UnityEngine.Vector3.right.z;
			global::UnityEngine.Gizmos.DrawLine(zero, new global::UnityEngine.Vector3
			{
				x = x * 0.03f,
				y = y * 0.03f,
				z = z * 0.03f
			});
			global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
			{
				g = 1f,
				a = 1f
			};
			global::UnityEngine.Vector3 zero2 = global::UnityEngine.Vector3.zero;
			float x2 = global::UnityEngine.Vector3.up.x;
			float y2 = global::UnityEngine.Vector3.up.y;
			float z2 = global::UnityEngine.Vector3.up.z;
			global::UnityEngine.Gizmos.DrawLine(zero2, new global::UnityEngine.Vector3
			{
				x = x2 * 0.03f,
				y = y2 * 0.03f,
				z = z2 * 0.03f
			});
			global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
			{
				b = 1f,
				a = 1f
			};
			global::UnityEngine.Vector3 zero3 = global::UnityEngine.Vector3.zero;
			float x3 = global::UnityEngine.Vector3.forward.x;
			float y3 = global::UnityEngine.Vector3.forward.y;
			float z3 = global::UnityEngine.Vector3.forward.z;
			global::UnityEngine.Gizmos.DrawLine(zero3, new global::UnityEngine.Vector3
			{
				x = x3 * 0.03f,
				y = y3 * 0.03f,
				z = z3 * 0.03f
			});
			if (resetMatrix)
			{
				goto IL_02c8;
			}
		}

		public static void DrawWireCube(global::UnityEngine.Vector3 pos, global::UnityEngine.Quaternion rot, global::UnityEngine.Vector3 size, bool resetMatrix = true)
		{
			global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.TRS(pos, rot, global::UnityEngine.Vector3.one);
			global::UnityEngine.Gizmos.DrawWireCube(global::UnityEngine.Vector3.zero, size);
			if (resetMatrix)
			{
				global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.identity;
			}
		}

		public static void DrawWireCone(global::UnityEngine.Vector3 pos, global::UnityEngine.Quaternion rot, float length, float radius, int div = 8)
		{
			global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.TRS(pos, rot, global::UnityEngine.Vector3.one);
			float x = global::UnityEngine.Vector3.forward.x;
			float y = global::UnityEngine.Vector3.forward.y;
			float z = global::UnityEngine.Vector3.forward.z;
			float x2;
			float y2;
			float z2;
			if (div < 1)
			{
				x2 = x * length;
				y2 = y * length;
				z2 = z * length;
			}
			else
			{
				int num = 0;
				float x3 = x * length;
				float y3 = y * length;
				float z3 = z * length;
				global::UnityEngine.Vector3 vector;
				while (true)
				{
					vector = global::UnityEngine.Quaternion.AngleAxis((float)num / (float)div * 360f, global::UnityEngine.Vector3.forward) * global::UnityEngine.Vector3.right;
					global::UnityEngine.Gizmos.DrawLine(global::UnityEngine.Vector3.zero, new global::UnityEngine.Vector3
					{
						x = x * length + vector.x * radius,
						y = y * length + vector.y * radius,
						z = z * length + vector.z * radius
					});
					global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
					{
						x = x * length,
						y = y * length,
						z = z * length
					}, new global::UnityEngine.Vector3
					{
						x = x * length + vector.x * radius,
						y = y * length + vector.y * radius,
						z = z * length + vector.z * radius
					});
					if (num != 0)
					{
						global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
						{
							x = x3,
							y = y3,
							z = z3
						}, new global::UnityEngine.Vector3
						{
							x = x * length + vector.x * radius,
							y = y * length + vector.y * radius,
							z = z * length + vector.z * radius
						});
					}
					if (div + -1 == num)
					{
						break;
					}
					int num2 = num + 1;
					float num3 = x * length + vector.x * radius;
					float num4 = y * length + vector.y * radius;
					z3 = z * length + vector.z * radius;
					y3 = num4;
					x3 = num3;
					num = num2;
				}
				float num5 = x * length + vector.x * radius;
				float num6 = y * length + vector.y * radius;
				z2 = z * length + vector.z * radius;
				y2 = num6;
				x2 = num5;
			}
			float x4 = global::UnityEngine.Vector3.right.x;
			float y4 = global::UnityEngine.Vector3.right.y;
			float z4 = global::UnityEngine.Vector3.right.z;
			global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			}, new global::UnityEngine.Vector3
			{
				x = x * length + x4 * radius,
				y = y * length + y4 * radius,
				z = z * length + z4 * radius
			});
			global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.identity;
		}

		public static void DrawWireArrow(global::UnityEngine.Vector3 pos, global::UnityEngine.Quaternion rot, global::UnityEngine.Vector3 size, bool cross = false)
		{
			global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.TRS(pos, rot, size);
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[5];
			int num = array.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = new global::UnityEngine.Vector3
			{
				z = -1f
			};
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Vector3
			{
				y = 0.5f,
				z = -1f
			};
			if (2u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[2] = new global::UnityEngine.Vector3
			{
				y = 0.5f
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new global::UnityEngine.Vector3
			{
				y = 1f
			};
			if (4u >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[4] = new global::UnityEngine.Vector3
			{
				z = 1f
			};
			float y = rot.y;
			float w = rot.w;
			float x = rot.x;
			float z = rot.z;
			int num2 = 0;
			float num3 = z;
			float num4 = x;
			float num5 = w;
			float num6 = y;
			uint num7 = (uint)num;
			while (true)
			{
				if ((int)num7 + -1 >= 1)
				{
					long num8 = 1L;
					long num9 = 0L;
					while (true)
					{
						if ((uint)(num8 + -1L) >= num7)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num8 >= num7)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Gizmos.DrawLine(array[(nint)num9], array[(nint)(num9 + 1L)]);
						int num10 = array.Length;
						if (num8 >= num10 + -1)
						{
							break;
						}
						num8++;
						num7 = (uint)num10;
						num9++;
					}
				}
				global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.AngleAxis((!cross) ? 180f : 90f, global::UnityEngine.Vector3.forward);
				global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.TRS(pos, new global::UnityEngine.Quaternion
				{
					x = num6 * quaternion.z + (num5 * quaternion.x + num4 * quaternion.w) - num3 * quaternion.y,
					y = num3 * quaternion.x + (num5 * quaternion.y + num6 * quaternion.w) - num4 * quaternion.z,
					z = num4 * quaternion.y + (num5 * quaternion.z + num3 * quaternion.w) - num6 * quaternion.x,
					w = num5 * quaternion.w - num4 * quaternion.x - num6 * quaternion.y - num3 * quaternion.z
				}, size);
				if (num2 + 1 == ((!cross) ? 2 : 4))
				{
					break;
				}
				int num11 = array.Length;
				float num12 = num3 * quaternion.x + (num5 * quaternion.y + num6 * quaternion.w) - num4 * quaternion.z;
				float num13 = num5 * quaternion.w - num4 * quaternion.x - num6 * quaternion.y - num3 * quaternion.z;
				float num14 = num6 * quaternion.z + (num5 * quaternion.x + num4 * quaternion.w) - num3 * quaternion.y;
				float num15 = num4 * quaternion.y + (num5 * quaternion.z + num3 * quaternion.w) - num6 * quaternion.x;
				num2++;
				num3 = num15;
				num4 = num14;
				num5 = num13;
				num6 = num12;
				num7 = (uint)num11;
			}
			global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.identity;
		}

		public static void DrawAxis(global::UnityEngine.Vector3 pos, global::UnityEngine.Quaternion rot, float size, bool resetMatrix = true)
		{
			global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.TRS(pos, rot, global::UnityEngine.Vector3.one);
			global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
			{
				r = 1f,
				a = 1f
			};
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			float x = global::UnityEngine.Vector3.right.x;
			float y = global::UnityEngine.Vector3.right.y;
			float z = global::UnityEngine.Vector3.right.z;
			global::UnityEngine.Gizmos.DrawRay(zero, new global::UnityEngine.Vector3
			{
				x = x * size,
				y = y * size,
				z = z * size
			});
			global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
			{
				g = 1f,
				a = 1f
			};
			global::UnityEngine.Vector3 zero2 = global::UnityEngine.Vector3.zero;
			float x2 = global::UnityEngine.Vector3.up.x;
			float y2 = global::UnityEngine.Vector3.up.y;
			float z2 = global::UnityEngine.Vector3.up.z;
			global::UnityEngine.Gizmos.DrawRay(zero2, new global::UnityEngine.Vector3
			{
				x = x2 * size,
				y = y2 * size,
				z = z2 * size
			});
			global::UnityEngine.Gizmos.color = new global::UnityEngine.Color
			{
				b = 1f,
				a = 1f
			};
			global::UnityEngine.Vector3 zero3 = global::UnityEngine.Vector3.zero;
			float x3 = global::UnityEngine.Vector3.forward.x;
			float y3 = global::UnityEngine.Vector3.forward.y;
			float z3 = global::UnityEngine.Vector3.forward.z;
			global::UnityEngine.Gizmos.DrawRay(zero3, new global::UnityEngine.Vector3
			{
				x = x3 * size,
				y = y3 * size,
				z = z3 * size
			});
			if (resetMatrix)
			{
				global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.identity;
			}
		}

		public static void DrawBone(global::UnityEngine.Vector3 pos, global::UnityEngine.Vector3 tpos, float size)
		{
			global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.TRS(q: global::UnityEngine.Quaternion.FromToRotation(global::UnityEngine.Vector3.forward, new global::UnityEngine.Vector3
			{
				x = tpos.x - pos.x,
				y = tpos.y - pos.y,
				z = tpos.z - pos.z
			}), s: global::UnityEngine.Vector3.one, pos: pos);
			global::UnityEngine.Gizmos.color = ColorSkinningBone;
			global::UnityEngine.Gizmos.DrawWireSphere(global::UnityEngine.Vector3.zero, size);
			float x = global::UnityEngine.Vector3.forward.x;
			float y = global::UnityEngine.Vector3.forward.y;
			float z = global::UnityEngine.Vector3.forward.z;
			global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
			{
				x = size * 0.8f,
				y = size * 0.8f,
				z = size
			}, new global::UnityEngine.Vector3
			{
				x = (float)global::System.Math.Sqrt((tpos.z - pos.z) * (tpos.z - pos.z) + ((tpos.x - pos.x) * (tpos.x - pos.x) + (tpos.y - pos.y) * (tpos.y - pos.y))) * x,
				y = (float)global::System.Math.Sqrt((tpos.z - pos.z) * (tpos.z - pos.z) + ((tpos.x - pos.x) * (tpos.x - pos.x) + (tpos.y - pos.y) * (tpos.y - pos.y))) * y,
				z = (float)global::System.Math.Sqrt((tpos.z - pos.z) * (tpos.z - pos.z) + ((tpos.x - pos.x) * (tpos.x - pos.x) + (tpos.y - pos.y) * (tpos.y - pos.y))) * z
			});
			global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
			{
				x = size * 0.8f,
				y = -(size * 0.8f),
				z = size
			}, new global::UnityEngine.Vector3
			{
				x = (float)global::System.Math.Sqrt((tpos.z - pos.z) * (tpos.z - pos.z) + ((tpos.x - pos.x) * (tpos.x - pos.x) + (tpos.y - pos.y) * (tpos.y - pos.y))) * x,
				y = (float)global::System.Math.Sqrt((tpos.z - pos.z) * (tpos.z - pos.z) + ((tpos.x - pos.x) * (tpos.x - pos.x) + (tpos.y - pos.y) * (tpos.y - pos.y))) * y,
				z = (float)global::System.Math.Sqrt((tpos.z - pos.z) * (tpos.z - pos.z) + ((tpos.x - pos.x) * (tpos.x - pos.x) + (tpos.y - pos.y) * (tpos.y - pos.y))) * z
			});
			global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
			{
				x = -(size * 0.8f),
				y = -(size * 0.8f),
				z = size
			}, new global::UnityEngine.Vector3
			{
				x = (float)global::System.Math.Sqrt((tpos.z - pos.z) * (tpos.z - pos.z) + ((tpos.x - pos.x) * (tpos.x - pos.x) + (tpos.y - pos.y) * (tpos.y - pos.y))) * x,
				y = (float)global::System.Math.Sqrt((tpos.z - pos.z) * (tpos.z - pos.z) + ((tpos.x - pos.x) * (tpos.x - pos.x) + (tpos.y - pos.y) * (tpos.y - pos.y))) * y,
				z = (float)global::System.Math.Sqrt((tpos.z - pos.z) * (tpos.z - pos.z) + ((tpos.x - pos.x) * (tpos.x - pos.x) + (tpos.y - pos.y) * (tpos.y - pos.y))) * z
			});
			global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
			{
				x = -(size * 0.8f),
				y = size * 0.8f,
				z = size
			}, new global::UnityEngine.Vector3
			{
				x = (float)global::System.Math.Sqrt((tpos.z - pos.z) * (tpos.z - pos.z) + ((tpos.x - pos.x) * (tpos.x - pos.x) + (tpos.y - pos.y) * (tpos.y - pos.y))) * x,
				y = (float)global::System.Math.Sqrt((tpos.z - pos.z) * (tpos.z - pos.z) + ((tpos.x - pos.x) * (tpos.x - pos.x) + (tpos.y - pos.y) * (tpos.y - pos.y))) * y,
				z = (float)global::System.Math.Sqrt((tpos.z - pos.z) * (tpos.z - pos.z) + ((tpos.x - pos.x) * (tpos.x - pos.x) + (tpos.y - pos.y) * (tpos.y - pos.y))) * z
			});
			global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
			{
				x = size * 0.8f,
				y = size * 0.8f,
				z = size
			}, new global::UnityEngine.Vector3
			{
				x = size * 0.8f,
				y = -(size * 0.8f),
				z = size
			});
			global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
			{
				x = size * 0.8f,
				y = -(size * 0.8f),
				z = size
			}, new global::UnityEngine.Vector3
			{
				x = -(size * 0.8f),
				y = -(size * 0.8f),
				z = size
			});
			global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
			{
				x = -(size * 0.8f),
				y = -(size * 0.8f),
				z = size
			}, new global::UnityEngine.Vector3
			{
				x = -(size * 0.8f),
				y = size * 0.8f,
				z = size
			});
			global::UnityEngine.Gizmos.DrawLine(new global::UnityEngine.Vector3
			{
				x = -(size * 0.8f),
				y = size * 0.8f,
				z = size
			}, new global::UnityEngine.Vector3
			{
				x = size * 0.8f,
				y = size * 0.8f,
				z = size
			});
			global::UnityEngine.Gizmos.matrix = global::UnityEngine.Matrix4x4.identity;
		}
	}
}
