using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class AvatarCameraRoot : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform pivot;

		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Vector3 positionOffset;

		private global::UnityEngine.Transform heightRoot;

		private bool pivotIsNull;

		private bool heightRootIsNull;

		public global::UnityEngine.Transform Transform => transform;

		public global::UnityEngine.Transform HeightRoot
		{
			get
			{
				return heightRoot;
			}
			set
			{
				heightRoot = value;
				heightRootIsNull = heightRoot == null;
				CalcTransform();
			}
		}

		public bool IsFollowHeight { get; set; } = true;

		public global::UnityEngine.Vector3 DefaultPositionOffset { get; private set; }

		private void Awake()
		{
			DefaultPositionOffset = positionOffset;
		}

		private void Start()
		{
			bool flag = pivot == null;
			global::UnityEngine.Transform transform = heightRoot;
			pivotIsNull = flag;
			heightRootIsNull = transform == null;
		}

		private void Update()
		{
			CalcTransform();
		}

		private void CalcTransform()
		{
			if (!pivotIsNull)
			{
				global::UnityEngine.Vector3 position = pivot.position;
				float num = (IsFollowHeight ? ((!heightRootIsNull) ? heightRoot.position.y : position.y) : position.y);
				float x = positionOffset.x;
				float y = positionOffset.y;
				float z = positionOffset.z;
				transform.position = new global::UnityEngine.Vector3
				{
					x = position.x + x,
					y = num + y,
					z = position.z + z
				};
				transform.rotation = pivot.rotation;
			}
		}
	}
}
