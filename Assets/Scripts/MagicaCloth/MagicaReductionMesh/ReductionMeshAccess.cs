namespace MagicaReductionMesh
{
	public abstract class ReductionMeshAccess
	{
		protected ReductionMesh parent;

		protected MeshData MeshData => parent.MeshData;

		protected ReductionData ReductionData => parent.ReductionData;

		protected DebugData DebugData => parent.DebugData;

		public virtual void SetParent(ReductionMesh parent)
		{
			this.parent = parent;
		}
	}
}
