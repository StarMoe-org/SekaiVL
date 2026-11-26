using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class LockOnHitCollision : global::UnityEngine.MonoBehaviour
	{
		private float baseScale = 1f;

		public global::Sekai.Core.CharacterModel CharacterModel { get; private set; }

		public global::UnityEngine.SphereCollider SphereCollider { get; private set; }

		public static LockOnHitCollision Setup(global::Sekai.Core.CharacterModel characterModel)
		{
			global::UnityEngine.GameObject headJoint = characterModel.HeadJoint;
			global::UnityEngine.Vector3 lossyScale = headJoint.transform.lossyScale;
			global::UnityEngine.SphereCollider sphereCollider = headJoint.AddComponent<global::UnityEngine.SphereCollider>();
			float y = LockOnCameraConfig.ColliderOffset.y;
			float z = LockOnCameraConfig.ColliderOffset.z;
			float x = LockOnCameraConfig.ColliderOffset.x;
			sphereCollider.center = new global::UnityEngine.Vector3
			{
				x = 1f / lossyScale.y * x,
				y = 1f / lossyScale.y * y,
				z = 1f / lossyScale.y * z
			};
			LockOnHitCollision lockOnHitCollision = headJoint.AddComponent<LockOnHitCollision>();
			lockOnHitCollision.CharacterModel = characterModel;
			lockOnHitCollision.SphereCollider = sphereCollider;
			lockOnHitCollision.baseScale = 1f / lossyScale.y;
			lockOnHitCollision.UpdateSize(0f);
			return lockOnHitCollision;
		}

		public void Update()
		{
		}

		public void OnUpdateZoom(float rate)
		{
			UpdateSize(rate);
		}

		public void SetBaseScale(float scale)
		{
			baseScale = scale;
		}

		private void UpdateSize(float zoomRate)
		{
			if (!(SphereCollider == null))
			{
				global::UnityEngine.SphereCollider sphereCollider = SphereCollider;
				float num = baseScale;
				float colliderRadiusNear = LockOnCameraConfig.ColliderRadiusNear;
				sphereCollider.radius = num * (colliderRadiusNear + (LockOnCameraConfig.ColliderRadiusFar - colliderRadiusNear) * zoomRate);
			}
		}
	}
}
