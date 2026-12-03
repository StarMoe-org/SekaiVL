using System;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	[global::UnityEngine.HelpURLAttribute("https://magicasoft.jp/magica-cloth-capsule-collider/")]
	[global::UnityEngine.AddComponentMenu("MagicaCloth/MagicaCapsuleCollider")]
	public class MagicaCapsuleCollider : ColliderComponent
	{
		public enum Axis
		{
			X,
			Y,
			Z
		}

		[global::UnityEngine.SerializeField]
		private Axis axis;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float length = 0.2f;

		[global::UnityEngine.RangeAttribute(0f, 0.5f)]
		[global::UnityEngine.SerializeField]
		private float startRadius = 0.1f;

		[global::UnityEngine.RangeAttribute(0f, 0.5f)]
		[global::UnityEngine.SerializeField]
		private float endRadius = 0.1f;

		public Axis AxisMode
		{
			get
			{
				return axis;
			}
			set
			{
				axis = value;
				ReserveDataUpdate();
			}
		}

		public float Length
		{
			get
			{
				return length;
			}
			set
			{
				length = value;
				ReserveDataUpdate();
			}
		}

		public float StartRadius
		{
			get
			{
				return startRadius;
			}
			set
			{
				startRadius = value;
				ReserveDataUpdate();
			}
		}

		public float EndRadius
		{
			get
			{
				return endRadius;
			}
			set
			{
				endRadius = value;
				ReserveDataUpdate();
			}
		}

		public override ComponentType GetComponentType()
		{
			return ComponentType.CapsuleCollider;
		}

		private void OnValidate()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				DataUpdate();
			}
		}

		internal override void DataUpdate()
		{
			foreach (ChunkData value2 in particleDict.Values)
			{
				if (value2.dataLength < 1)
				{
					continue;
				}
				int startIndex = value2.startIndex;
				int num = value2.dataLength;
				int num2 = startIndex;
				while (true)
				{
					float x = length;
					float y = startRadius;
					float z = endRadius;
					CreateSingleton<MagicaPhysicsManager>.Instance.Particle.SetRadius(num2, new global::Unity.Mathematics.float3
					{
						x = x,
						y = y,
						z = z
					});
					CreateSingleton<MagicaPhysicsManager>.Instance.Particle.SetLocalPos(num2, Center);
					PhysicsManagerParticleData.ParticleFlag value = CreateSingleton<MagicaPhysicsManager>.Instance.Particle.flagList[num2];
					value.SetFlag(64u, sw: false);
					value.SetFlag(128u, sw: false);
					value.SetFlag(256u, sw: false);
					value.SetFlag(axis switch
					{
						Axis.X => 64u, 
						Axis.Y => 128u, 
						_ => 256u, 
					}, sw: true);
					CreateSingleton<MagicaPhysicsManager>.Instance.Particle.flagList[num2] = value;
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
				}
			}
		}

		public override int GetDataHash()
		{
			int dataHash = base.GetDataHash();
			return axis.GetDataHash() + dataHash + length.GetDataHash() + startRadius.GetDataHash() + endRadius.GetDataHash();
		}

		protected override ChunkData CreateColliderParticleReal(int teamId)
		{
			Axis axis = this.axis;
			global::UnityEngine.Vector3 vector = Center;
			float x = length;
			float y = startRadius;
			float z = endRadius;
			ChunkData result = CreateParticle(axis switch
			{
				Axis.X => 50380882u, 
				Axis.Y => 50380946u, 
				_ => 50381074u, 
			}, teamId, 0f, new global::Unity.Mathematics.float3
			{
				x = x,
				y = y,
				z = z
			}, vector);
			if (result.IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.AddColliderParticle(teamId, result.startIndex);
			}
			return result;
		}

		private uint GetCapsuleFlag()
		{
			Axis axis = this.axis;
			if (axis != Axis.X)
			{
				return (axis != Axis.Y) ? 256u : 128u;
			}
			return 64u;
		}

		public global::UnityEngine.Vector3 GetLocalDir()
		{
			float x;
			float y;
			float z;
			switch (axis)
			{
			case Axis.X:
				x = global::UnityEngine.Vector3.right.x;
				y = global::UnityEngine.Vector3.right.y;
				z = global::UnityEngine.Vector3.right.z;
				break;
			default:
				x = global::UnityEngine.Vector3.forward.x;
				y = global::UnityEngine.Vector3.forward.y;
				z = global::UnityEngine.Vector3.forward.z;
				break;
			case Axis.Y:
				x = global::UnityEngine.Vector3.up.x;
				y = global::UnityEngine.Vector3.up.y;
				z = global::UnityEngine.Vector3.up.z;
				break;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public global::UnityEngine.Vector3 GetLocalUp()
		{
			float x;
			float y;
			float z;
			if (axis != Axis.Y)
			{
				x = global::UnityEngine.Vector3.up.x;
				y = global::UnityEngine.Vector3.up.y;
				z = global::UnityEngine.Vector3.up.z;
			}
			else
			{
				x = global::UnityEngine.Vector3.forward.x;
				y = global::UnityEngine.Vector3.forward.y;
				z = global::UnityEngine.Vector3.forward.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public float GetScale()
		{
			global::UnityEngine.Vector3 lossyScale = transform.lossyScale;
			float result;
			switch (axis)
			{
			case Axis.X:
				return lossyScale.x;
			case Axis.Y:
				result = lossyScale.y;
				break;
			default:
				result = lossyScale.z;
				break;
			}
			return result;
		}

		public override bool CalcNearPoint(global::UnityEngine.Vector3 pos, out global::UnityEngine.Vector3 p, out global::UnityEngine.Vector3 dir, out global::UnityEngine.Vector3 d, bool skinning)
		{
			dir = global::UnityEngine.Vector3.zero;
			global::UnityEngine.Vector3 localDir = GetLocalDir();
			float num = length;
			global::UnityEngine.Vector3 vector = transform.TransformPoint(Center);
			global::UnityEngine.Quaternion rotation = transform.rotation;
			float scale = GetScale();
			global::UnityEngine.Vector3 vector2 = rotation * new global::UnityEngine.Vector3
			{
				x = -(localDir.x * num * scale),
				y = -(localDir.y * num * scale),
				z = -(localDir.z * num * scale)
			};
			global::UnityEngine.Vector3 vector3 = rotation * new global::UnityEngine.Vector3
			{
				x = localDir.x * num * scale,
				y = localDir.y * num * scale,
				z = localDir.z * num * scale
			};
			float z2;
			float num2;
			float num3;
			float num4;
			float num5;
			float num6;
			if (skinning)
			{
				float x = vector2.x;
				float y = vector2.y;
				float z = vector2.z;
				float x2 = vector3.x;
				float y2 = vector3.y;
				z2 = vector3.z;
				num2 = y2;
				num3 = x2;
				num4 = z;
				num5 = y;
				num6 = x;
			}
			else
			{
				float num7 = startRadius;
				global::UnityEngine.Vector3 vector4 = rotation * new global::UnityEngine.Vector3
				{
					x = -(localDir.x * num * scale) - scale * (localDir.x * num7) * 0.5f,
					y = -(localDir.y * num * scale) - scale * (localDir.y * num7) * 0.5f,
					z = -(localDir.z * num * scale) - scale * (localDir.z * num7) * 0.5f
				};
				float num8 = endRadius;
				global::UnityEngine.Vector3 vector5 = rotation * new global::UnityEngine.Vector3
				{
					x = localDir.x * num * scale + scale * (localDir.x * num8) * 0.5f,
					y = localDir.y * num * scale + scale * (localDir.y * num8) * 0.5f,
					z = localDir.z * num * scale + scale * (localDir.z * num8) * 0.5f
				};
				float x3 = vector4.x;
				float y3 = vector4.y;
				float z3 = vector4.z;
				float x4 = vector5.x;
				float y4 = vector5.y;
				z2 = vector5.z;
				num2 = y4;
				num3 = x4;
				num4 = z3;
				num5 = y3;
				num6 = x3;
			}
			global::Unity.Mathematics.float3 float5 = pos;
			global::Unity.Mathematics.float3 float6 = new global::UnityEngine.Vector3
			{
				x = vector.x + num6,
				y = vector.y + num5,
				z = vector.z + num4
			};
			global::Unity.Mathematics.float3 float7 = new global::UnityEngine.Vector3
			{
				x = vector.x + num3,
				y = vector.y + num2,
				z = vector.z + z2
			};
			float num9 = ((float5.z - float6.z) * (float7.z - float6.z) + ((float5.x - float6.x) * (float7.x - float6.x) + (float5.y - float6.y) * (float7.y - float6.y))) / ((float7.z - float6.z) * (float7.z - float6.z) + ((float7.x - float6.x) * (float7.x - float6.x) + (float7.y - float6.y) * (float7.y - float6.y)));
			float num10 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num9) & 0x7FFFFFFF) <= 2139095040u && !(num9 > 1f)) ? num9 : 1f);
			float num11 = (((uint)(global::System.BitConverter.SingleToInt32Bits(num10) & 0x7FFFFFFF) <= 2139095040u && !(num10 < 0f)) ? num10 : 0f);
			if (!skinning && (num11 < 0.0001f || num11 > 0.9999f))
			{
				p = global::UnityEngine.Vector3.zero;
				d = global::UnityEngine.Vector3.zero;
				return false;
			}
			float num12 = startRadius;
			float num13 = endRadius;
			float num14 = vector.x + num6 + (vector.x + num3 - (vector.x + num6)) * num11;
			float num15 = vector.y + num5 + (vector.y + num2 - (vector.y + num5)) * num11;
			float num16 = vector.z + num4 + (vector.z + z2 - (vector.z + num4)) * num11;
			d = new global::UnityEngine.Vector3
			{
				x = num14,
				y = num15,
				z = num16
			};
			float num17 = scale * num12;
			float num22;
			if (!(num11 < 0f))
			{
				float num18 = 1f;
				float num19 = num11;
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				num22 = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : ((!(num19 < num18)) ? num18 : num19))))));
			}
			else
			{
				num22 = 0f;
			}
			float num23 = num17 + num22 * (scale * num13 - scale * num12);
			float num24 = pos.x - num14;
			float num25 = pos.y - num15;
			float num26 = pos.z - num16;
			float num27 = (float)global::System.Math.Sqrt(num26 * num26 + (num24 * num24 + num25 * num25));
			if (num27 < num23)
			{
				p = pos;
				if (num27 > 0f)
				{
					float x5;
					float y5;
					float z4;
					if (num27 > 1E-05f)
					{
						x5 = num24 / num27;
						y5 = num25 / num27;
						z4 = num26 / num27;
					}
					else
					{
						x5 = global::UnityEngine.Vector3.zero.x;
						y5 = global::UnityEngine.Vector3.zero.y;
						z4 = global::UnityEngine.Vector3.zero.z;
					}
					dir = new global::UnityEngine.Vector3
					{
						x = x5,
						y = y5,
						z = z4
					};
				}
			}
			else
			{
				float num28;
				float num29;
				float num30;
				if (num27 > 1E-05f)
				{
					num28 = num24 / num27;
					num29 = num25 / num27;
					num30 = num26 / num27;
				}
				else
				{
					num28 = global::UnityEngine.Vector3.zero.x;
					num29 = global::UnityEngine.Vector3.zero.y;
					num30 = global::UnityEngine.Vector3.zero.z;
				}
				dir = new global::UnityEngine.Vector3
				{
					x = num28,
					y = num29,
					z = num30
				};
				float x6 = d.x;
				float y6 = d.y;
				float z5 = d.z;
				p = new global::UnityEngine.Vector3
				{
					x = num23 * num28 + x6,
					y = num23 * num29 + y6,
					z = num23 * num30 + z5
				};
			}
			return true;
		}
	}
}
