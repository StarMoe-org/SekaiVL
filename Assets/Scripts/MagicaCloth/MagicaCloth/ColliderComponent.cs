using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public abstract class ColliderComponent : ParticleComponent
	{
		[global::UnityEngine.SerializeField]
		protected bool isGlobal;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 center;

		public global::UnityEngine.Vector3 Center
		{
			get
			{
				return center;
			}
			set
			{
				center = value;
				ReserveDataUpdate();
			}
		}

		protected override void OnInit()
		{
			if (isGlobal)
			{
				CreateColliderParticle(0);
			}
		}

		protected override void OnDispose()
		{
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			foreach (int key in particleDict.Keys)
			{
				list.Add(key);
			}
			foreach (int item in list)
			{
				RemoveColliderParticle(item);
			}
			base.OnDispose();
		}

		public override int GetDataHash()
		{
			return isGlobal.GetDataHash();
		}

		public abstract bool CalcNearPoint(global::UnityEngine.Vector3 pos, out global::UnityEngine.Vector3 p, out global::UnityEngine.Vector3 dir, out global::UnityEngine.Vector3 d, bool skinning);

		public global::UnityEngine.Vector3 CalcLocalPos(global::UnityEngine.Vector3 pos)
		{
			global::UnityEngine.Quaternion rotation = transform.rotation;
			global::UnityEngine.Vector3 position = transform.position;
			return global::UnityEngine.Quaternion.Inverse(rotation) * new global::UnityEngine.Vector3
			{
				x = pos.x - position.x,
				y = pos.y - position.y,
				z = pos.z - position.z
			};
		}

		public global::UnityEngine.Vector3 CalcLocalDir(global::UnityEngine.Vector3 dir)
		{
			return transform.InverseTransformDirection(dir);
		}

		public ChunkData CreateColliderParticle(int teamId)
		{
			ChunkData result = CreateColliderParticleReal(teamId);
			if (result.IsValid())
			{
				if (!status.IsActive)
				{
					return result;
				}
				EnableTeamParticle(teamId);
			}
			return result;
		}

		public void RemoveColliderParticle(int teamId)
		{
			if (!CreateSingleton<MagicaPhysicsManager>.IsInstance() || !particleDict.ContainsKey(teamId))
			{
				return;
			}
			ChunkData chunkData = particleDict[teamId];
			if (chunkData.dataLength >= 1)
			{
				int startIndex = chunkData.startIndex;
				int num = chunkData.dataLength;
				int num2 = startIndex;
				while (true)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.RemoveColliderParticle(teamId, num2);
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
				}
				RemoveTeamParticle(teamId);
			}
			else
			{
				RemoveTeamParticle(teamId);
			}
		}

		protected abstract ChunkData CreateColliderParticleReal(int teamId);
	}
}
