using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class AvatarMap : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Vector3[] AvatarPositions;

		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Vector3 CenterPosition;
	}
}
