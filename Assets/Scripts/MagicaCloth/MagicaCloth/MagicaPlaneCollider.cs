using System;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	[global::UnityEngine.AddComponentMenu("MagicaCloth/MagicaPlaneCollider")]
	[global::UnityEngine.HelpURLAttribute("https://magicasoft.jp/magica-cloth-plane-collider/")]
	public class MagicaPlaneCollider : ColliderComponent
	{
		public override ComponentType GetComponentType()
		{
			return ComponentType.PlaneCollider;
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

		protected override ChunkData CreateColliderParticleReal(int teamId)
		{
			ChunkData result = CreateParticle(localPos: Center, flag: 33615922u, teamId: teamId, depth: 0f, radius: new global::Unity.Mathematics.float3
			{
				x = 1f,
				y = 1f,
				z = 1f
			});
			if (result.IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.AddColliderParticle(teamId, result.startIndex);
			}
			return result;
		}

		public override bool CalcNearPoint(global::UnityEngine.Vector3 pos, out global::UnityEngine.Vector3 p, out global::UnityEngine.Vector3 dir, out global::UnityEngine.Vector3 d, bool skinning)
		{
			dir = global::UnityEngine.Vector3.zero;
			global::UnityEngine.Vector3 vector = transform.TransformPoint(Center);
			global::UnityEngine.Vector3 up = transform.up;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			float num;
			float num2;
			float num3;
			if (up.z * up.z + (up.x * up.x + up.y * up.y) < epsilon)
			{
				num = global::UnityEngine.Vector3.zero.x;
				num2 = global::UnityEngine.Vector3.zero.y;
				num3 = global::UnityEngine.Vector3.zero.z;
			}
			else
			{
				float num4 = up.x * ((pos.z - vector.z) * up.z + ((pos.x - vector.x) * up.x + (pos.y - vector.y) * up.y)) / (up.z * up.z + (up.x * up.x + up.y * up.y));
				float num5 = up.y * ((pos.z - vector.z) * up.z + ((pos.x - vector.x) * up.x + (pos.y - vector.y) * up.y)) / (up.z * up.z + (up.x * up.x + up.y * up.y));
				num3 = up.z * ((pos.z - vector.z) * up.z + ((pos.x - vector.x) * up.x + (pos.y - vector.y) * up.y)) / (up.z * up.z + (up.x * up.x + up.y * up.y));
				num2 = num5;
				num = num4;
			}
			p = new global::UnityEngine.Vector3
			{
				x = pos.x - num,
				y = pos.y - num2,
				z = pos.z - num3
			};
			d = p;
			float z;
			float y;
			float x;
			if ((float)global::System.Math.Sqrt(num3 * num3 + (num * num + num2 * num2)) > 1E-05f)
			{
				float num6 = num / (float)global::System.Math.Sqrt(num3 * num3 + (num * num + num2 * num2));
				float num7 = num2 / (float)global::System.Math.Sqrt(num3 * num3 + (num * num + num2 * num2));
				z = num3 / (float)global::System.Math.Sqrt(num3 * num3 + (num * num + num2 * num2));
				y = num7;
				x = num6;
			}
			else
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			dir = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
			return (pos.z - vector.z) * num3 + ((pos.x - vector.x) * num + (pos.y - vector.y) * num2) <= 0f;
		}
	}
}
