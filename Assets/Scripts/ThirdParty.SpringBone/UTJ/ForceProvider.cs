using UnityEngine;

namespace UTJ
{
	public class ForceProvider : global::UnityEngine.MonoBehaviour
	{
		public virtual global::UnityEngine.Vector3 GetForceOnBone(SpringBone springBone)
		{
			return global::UnityEngine.Vector3.zero;
		}
	}
}
