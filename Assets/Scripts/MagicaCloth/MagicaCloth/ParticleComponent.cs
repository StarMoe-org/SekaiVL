using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public abstract class ParticleComponent : BaseComponent, IDataHash
	{
		protected global::System.Collections.Generic.Dictionary<int, global::MagicaCloth.ChunkData> particleDict = new global::System.Collections.Generic.Dictionary<int, global::MagicaCloth.ChunkData>();

		protected RuntimeStatus status = new RuntimeStatus();

		public RuntimeStatus Status => status;

		public int CenterParticleIndex
		{
			get
			{
				if (particleDict.ContainsKey(0))
				{
					return particleDict[0].startIndex;
				}
				return -1;
			}
		}

		public abstract int GetDataHash();

		protected virtual void Start()
		{
			Init();
		}

		public virtual void OnEnable()
		{
			bool flag = status.SetEnable(sw: true);
			status.UpdateStatus();
		}

		public virtual void OnDisable()
		{
			bool flag = status.SetEnable(sw: false);
			status.UpdateStatus();
		}

		protected virtual void OnDestroy()
		{
			OnDispose();
			status.SetDispose();
		}

		private void Init()
		{
			status.UpdateStatusAction = OnUpdateStatus;
			status.OwnerFunc = () => this;
			RuntimeStatus runtimeStatus = status;
			if (runtimeStatus.IsInitComplete || runtimeStatus.IsInitStart)
			{
				return;
			}
			runtimeStatus.SetInitStart();
			if (VerifyData())
			{
				OnInit();
				if (!status.IsInitError)
				{
					status.SetInitComplete();
					status.UpdateStatus();
				}
			}
			else
			{
				status.SetInitError();
			}
		}

		protected void OnUpdateStatus()
		{
			if (status.IsActive)
			{
				OnActive();
			}
			else
			{
				OnInactive();
			}
		}

		public virtual bool VerifyData()
		{
			return true;
		}

		protected virtual void OnInit()
		{
		}

		protected virtual void OnDispose()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				RemoveParticle();
			}
		}

		protected virtual void OnUpdate()
		{
		}

		protected virtual void OnActive()
		{
			EnableParticle();
		}

		protected virtual void OnInactive()
		{
			DisableParticle();
		}

		protected void EnableParticle()
		{
			foreach (int key in particleDict.Keys)
			{
				EnableTeamParticle(key);
			}
		}

		protected void DisableParticle()
		{
			if (!CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				return;
			}
			foreach (int key in particleDict.Keys)
			{
				DisableTeamParticle(key);
			}
		}

		protected void EnableTeamParticle(int teamId)
		{
			ChunkData c = particleDict[teamId];
			CreateSingleton<MagicaPhysicsManager>.Instance.Particle.SetEnable(c, sw: true, UserTransform, UserTransformLocalPosition, UserTransformLocalRotation);
		}

		protected void DisableTeamParticle(int teamId)
		{
			ChunkData c = particleDict[teamId];
			CreateSingleton<MagicaPhysicsManager>.Instance.Particle.SetEnable(c, sw: false, UserTransform, UserTransformLocalPosition, UserTransformLocalRotation);
		}

		protected void ReserveDataUpdate()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Component.ReserveDataUpdateParticleComponent(this);
			}
		}

		internal virtual void DataUpdate()
		{
		}

		internal void UpdateStatus()
		{
			status.UpdateStatus();
		}

		protected internal ChunkData CreateParticle(uint flag, int teamId, float depth, global::Unity.Mathematics.float3 radius, global::Unity.Mathematics.float3 localPos)
		{
			int chunkNo;
			int startIndex;
			int dataLength;
			int useLength;
			if (particleDict.ContainsKey(teamId))
			{
				chunkNo = 0;
				startIndex = 0;
				dataLength = 0;
				useLength = 0;
			}
			else
			{
				bool flag2 = CreateSingleton<MagicaPhysicsManager>.Instance.Team.IsFlag(teamId, 128u);
				global::UnityEngine.Transform transform = base.transform;
				ChunkData value = CreateSingleton<MagicaPhysicsManager>.Instance.Particle.CreateParticle((!flag2) ? flag : (flag | 0x80000), teamId, transform.position, transform.rotation, depth, radius, localPos);
				particleDict.Add(teamId, value);
				DisableTeamParticle(teamId);
				int chunkNo2 = value.chunkNo;
				int startIndex2 = value.startIndex;
				int dataLength2 = value.dataLength;
				useLength = value.useLength;
				dataLength = dataLength2;
				startIndex = startIndex2;
				chunkNo = chunkNo2;
			}
			return new ChunkData
			{
				chunkNo = chunkNo,
				startIndex = startIndex,
				dataLength = dataLength,
				useLength = useLength
			};
		}

		protected void RemoveTeamParticle(int teamId)
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				DisableTeamParticle(teamId);
				ChunkData c = particleDict[teamId];
				CreateSingleton<MagicaPhysicsManager>.Instance.Particle.RemoveParticle(c);
				particleDict.Remove(teamId);
			}
		}

		protected void RemoveParticle()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				foreach (int key in particleDict.Keys)
				{
					RemoveTeamParticle(key);
				}
			}
			particleDict.Clear();
		}

		protected global::UnityEngine.Transform UserTransform(int vindex)
		{
			return transform;
		}

		protected global::Unity.Mathematics.float3 UserTransformLocalPosition(int vindex)
		{
			return transform.localPosition;
		}

		protected global::Unity.Mathematics.quaternion UserTransformLocalRotation(int vindex)
		{
			return transform.localRotation;
		}
	}
}
