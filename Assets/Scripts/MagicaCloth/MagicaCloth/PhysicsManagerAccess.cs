using System;

namespace MagicaCloth
{
	public abstract class PhysicsManagerAccess : global::System.IDisposable
	{
		protected MagicaPhysicsManager manager;

		public UpdateTimeManager UpdateTime => manager.UpdateTime;

		protected PhysicsManagerParticleData Particle => manager.Particle;

		protected PhysicsManagerBoneData Bone => manager.Bone;

		protected PhysicsManagerMeshData Mesh => manager.Mesh;

		protected PhysicsManagerTeamData Team => manager.Team;

		protected PhysicsManagerWindData Wind => manager.Wind;

		protected PhysicsManagerComponent Component => manager.Component;

		protected PhysicsManagerCompute Compute => manager.Compute;

		public void SetParent(MagicaPhysicsManager manager)
		{
			this.manager = manager;
		}

		public abstract void Create();

		public abstract void Dispose();
	}
}
