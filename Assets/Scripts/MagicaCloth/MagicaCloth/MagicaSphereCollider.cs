using System;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	[global::UnityEngine.HelpURLAttribute("https://magicasoft.jp/magica-cloth-sphere-collider/")]
	[global::UnityEngine.AddComponentMenu("MagicaCloth/MagicaSphereCollider")]
	public class MagicaSphereCollider : ColliderComponent
	{
		[global::UnityEngine.RangeAttribute(0.001f, 0.5f)]
		[global::UnityEngine.SerializeField]
		private float radius = 0.05f;

		public float Radius
		{
			get
			{
				return radius;
			}
			set
			{
				radius = value;
				ReserveDataUpdate();
			}
		}

		public override ComponentType GetComponentType()
		{
			return ComponentType.SphereCollider;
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
			foreach (ChunkData value in particleDict.Values)
			{
				if (value.dataLength < 1)
				{
					continue;
				}
				int startIndex = value.startIndex;
				int num = value.dataLength;
				int num2 = startIndex;
				while (true)
				{
					PhysicsManagerParticleData particle = CreateSingleton<MagicaPhysicsManager>.Instance.Particle;
					float num3 = radius;
					particle.SetRadius(num2, new global::Unity.Mathematics.float3
					{
						x = num3,
						y = num3,
						z = num3
					});
					CreateSingleton<MagicaPhysicsManager>.Instance.Particle.SetLocalPos(num2, Center);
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
			return radius.GetDataHash() + dataHash;
		}

		protected override ChunkData CreateColliderParticleReal(int teamId)
		{
			global::UnityEngine.Vector3 vector = Center;
			float num = radius;
			ChunkData result = CreateParticle(50380818u, teamId, 0f, new global::Unity.Mathematics.float3
			{
				x = num,
				y = num,
				z = num
			}, vector);
			if (result.IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.AddColliderParticle(teamId, result.startIndex);
			}
			return result;
		}

		public float GetScale()
		{
			return transform.lossyScale.x;
		}

		public override bool CalcNearPoint(global::UnityEngine.Vector3 pos, out global::UnityEngine.Vector3 p, out global::UnityEngine.Vector3 dir, out global::UnityEngine.Vector3 d, bool skinning)
		{
			dir = global::UnityEngine.Vector3.zero;
			float scale = GetScale();
			global::UnityEngine.Vector3 vector = (d = transform.TransformPoint(Center));
			float num = radius;
			if (!((float)global::System.Math.Sqrt((pos.z - vector.z) * (pos.z - vector.z) + ((pos.x - vector.x) * (pos.x - vector.x) + (pos.y - vector.y) * (pos.y - vector.y))) <= scale * num))
			{
				float num4;
				float num5;
				float num6;
				if ((float)global::System.Math.Sqrt((pos.z - vector.z) * (pos.z - vector.z) + ((pos.x - vector.x) * (pos.x - vector.x) + (pos.y - vector.y) * (pos.y - vector.y))) > 1E-05f)
				{
					float num2 = (pos.x - vector.x) / (float)global::System.Math.Sqrt((pos.z - vector.z) * (pos.z - vector.z) + ((pos.x - vector.x) * (pos.x - vector.x) + (pos.y - vector.y) * (pos.y - vector.y)));
					float num3 = (pos.y - vector.y) / (float)global::System.Math.Sqrt((pos.z - vector.z) * (pos.z - vector.z) + ((pos.x - vector.x) * (pos.x - vector.x) + (pos.y - vector.y) * (pos.y - vector.y)));
					num4 = (pos.z - vector.z) / (float)global::System.Math.Sqrt((pos.z - vector.z) * (pos.z - vector.z) + ((pos.x - vector.x) * (pos.x - vector.x) + (pos.y - vector.y) * (pos.y - vector.y)));
					num5 = num3;
					num6 = num2;
				}
				else
				{
					num6 = global::UnityEngine.Vector3.zero.x;
					num5 = global::UnityEngine.Vector3.zero.y;
					num4 = global::UnityEngine.Vector3.zero.z;
				}
				dir = new global::UnityEngine.Vector3
				{
					x = num6,
					y = num5,
					z = num4
				};
				float num7 = radius;
				float x = d.x;
				float y = d.y;
				float z = d.z;
				p = new global::UnityEngine.Vector3
				{
					x = x + num6 * num7,
					y = y + num5 * num7,
					z = z + num4 * num7
				};
			}
			else
			{
				p = pos;
				if ((float)global::System.Math.Sqrt((pos.z - vector.z) * (pos.z - vector.z) + ((pos.x - vector.x) * (pos.x - vector.x) + (pos.y - vector.y) * (pos.y - vector.y))) > 0f)
				{
					float z2;
					float y2;
					float x2;
					if ((float)global::System.Math.Sqrt((pos.z - vector.z) * (pos.z - vector.z) + ((pos.x - vector.x) * (pos.x - vector.x) + (pos.y - vector.y) * (pos.y - vector.y))) > 1E-05f)
					{
						float num8 = (pos.x - vector.x) / (float)global::System.Math.Sqrt((pos.z - vector.z) * (pos.z - vector.z) + ((pos.x - vector.x) * (pos.x - vector.x) + (pos.y - vector.y) * (pos.y - vector.y)));
						float num9 = (pos.y - vector.y) / (float)global::System.Math.Sqrt((pos.z - vector.z) * (pos.z - vector.z) + ((pos.x - vector.x) * (pos.x - vector.x) + (pos.y - vector.y) * (pos.y - vector.y)));
						z2 = (pos.z - vector.z) / (float)global::System.Math.Sqrt((pos.z - vector.z) * (pos.z - vector.z) + ((pos.x - vector.x) * (pos.x - vector.x) + (pos.y - vector.y) * (pos.y - vector.y)));
						y2 = num9;
						x2 = num8;
					}
					else
					{
						x2 = global::UnityEngine.Vector3.zero.x;
						y2 = global::UnityEngine.Vector3.zero.y;
						z2 = global::UnityEngine.Vector3.zero.z;
					}
					dir = new global::UnityEngine.Vector3
					{
						x = x2,
						y = y2,
						z = z2
					};
				}
			}
			return true;
		}
	}
}
