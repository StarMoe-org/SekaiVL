using Unity.Jobs;
using UnityEngine;

namespace MagicaCloth
{
	public abstract class PhysicsManagerConstraint
	{
		[global::UnityEngine.RangeAttribute(1f, 4f)]
		public int iteration = 1;

		public MagicaPhysicsManager Manager { get; set; }

		public void Init(MagicaPhysicsManager manager)
		{
			Manager = manager;
			Create();
		}

		public abstract void Create();

		public abstract void RemoveTeam(int teamId);

		public abstract void Release();

		public virtual int GetIterationCount()
		{
			return iteration;
		}

		public abstract global::Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, global::Unity.Jobs.JobHandle jobHandle);
	}
}
