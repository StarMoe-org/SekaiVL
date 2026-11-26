using UnityEngine;

namespace UTJ
{
	public class ForceVolume : ForceProvider
	{
		public float strength = 0.01f;

		public override global::UnityEngine.Vector3 GetForceOnBone(SpringBone springBone)
		{
			float num = strength;
			global::UnityEngine.Vector3 forward = transform.forward;
			return new global::UnityEngine.Vector3
			{
				x = num * forward.x,
				y = num * forward.y,
				z = num * forward.z
			};
		}

		private void OnDrawGizmos()
		{
			global::UnityEngine.Vector3 position = transform.position;
			float num = strength;
			global::UnityEngine.Vector3 forward = transform.forward;
			GizmoUtil.DrawArrow(position, new global::UnityEngine.Vector3
			{
				x = position.x + num * 10f * forward.x,
				y = position.y + num * 10f * forward.y,
				z = position.z + num * 10f * forward.z
			}, new global::UnityEngine.Color
			{
				r = 0.5f,
				g = 0.5f,
				b = 0.5f,
				a = 1f
			}, 0.1f);
		}
	}
}
