using System;
using UnityEngine;

namespace UTJ
{
	public class SpringSphereCollider : global::UnityEngine.MonoBehaviour
	{
		private static readonly global::UnityEngine.Vector3 DefaultSphereLocalOrigin = default;

		public float radius = 0.1f;

		public global::UnityEngine.Renderer linkedRenderer;

		private static Circle3 intersection;

		private global::UnityEngine.Matrix4x4 cachedWorldToLocalMatrix;

		private global::UnityEngine.Matrix4x4 cachedLocalToWorldMatrix;

		private global::UnityEngine.Matrix4x4 cachedWorldToLocalMatrixDirection;

		private global::UnityEngine.Matrix4x4 cachedLocalToWorldMatrixDirection;

		private global::UnityEngine.Transform cachedTransform;

		private global::UnityEngine.Vector3 cachedLossyScale;

		public void PreUpdate()
		{
			cachedTransform = base.transform;
			global::UnityEngine.Matrix4x4 worldToLocalMatrix = cachedTransform.worldToLocalMatrix;
			global::UnityEngine.Transform transform = cachedTransform;
			cachedWorldToLocalMatrix = worldToLocalMatrix;
			global::UnityEngine.Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
			global::UnityEngine.Transform transform2 = cachedTransform;
			cachedLocalToWorldMatrix = localToWorldMatrix;
			cachedLossyScale = transform2.lossyScale;
			cachedWorldToLocalMatrixDirection = cachedWorldToLocalMatrix;
			cachedWorldToLocalMatrixDirection.m30 = 0f;
			cachedWorldToLocalMatrixDirection.m31 = 0f;
			cachedWorldToLocalMatrixDirection.m32 = 0f;
			cachedWorldToLocalMatrixDirection = cachedWorldToLocalMatrixDirection.inverse.transpose;
			cachedLocalToWorldMatrixDirection = cachedLocalToWorldMatrix;
			cachedLocalToWorldMatrixDirection.m30 = 0f;
			cachedLocalToWorldMatrixDirection.m31 = 0f;
			cachedLocalToWorldMatrixDirection.m32 = 0f;
			cachedLocalToWorldMatrixDirection = cachedLocalToWorldMatrixDirection.inverse.transpose;
		}

		public SpringBone.CollisionStatus CheckForCollisionAndReact(global::UnityEngine.Vector3 headPosition, ref global::UnityEngine.Vector3 tailPosition, float tailRadius, ref global::UnityEngine.Vector3 hitNormal)
		{
			global::UnityEngine.Vector3 localHeadPosition = cachedWorldToLocalMatrix.MultiplyPoint3x4(headPosition);
			global::UnityEngine.Vector3 point = tailPosition;
			global::UnityEngine.Vector3 localTailPosition = cachedWorldToLocalMatrix.MultiplyPoint3x4(point);
			global::UnityEngine.Vector3 vector = cachedWorldToLocalMatrixDirection.MultiplyVector(new global::UnityEngine.Vector3
			{
				x = tailRadius
			});
			float x = cachedLossyScale.x;
			float num = radius;
			SpringBone.CollisionStatus collisionStatus = CheckForCollisionAndReact(sphereLocalOrigin: DefaultSphereLocalOrigin, localHeadPosition: localHeadPosition, localTailPosition: ref localTailPosition, localTailRadius: (float)global::System.Math.Sqrt(vector.z / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * tailRadius * (vector.z / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * tailRadius) + (vector.x / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * tailRadius * (vector.x / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * tailRadius) + vector.y / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * tailRadius * (vector.y / (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) * tailRadius))), sphereRadius: x * num);
			if (collisionStatus != SpringBone.CollisionStatus.NoCollision)
			{
				tailPosition = cachedLocalToWorldMatrix.MultiplyPoint3x4(localTailPosition);
				global::UnityEngine.Vector3 vector2 = cachedLocalToWorldMatrixDirection.MultiplyVector(new global::UnityEngine.Vector3
				{
					x = localTailPosition.x / (float)global::System.Math.Sqrt(localTailPosition.x * localTailPosition.x + localTailPosition.y * localTailPosition.y + localTailPosition.z * localTailPosition.z),
					y = localTailPosition.y / (float)global::System.Math.Sqrt(localTailPosition.x * localTailPosition.x + localTailPosition.y * localTailPosition.y + localTailPosition.z * localTailPosition.z),
					z = localTailPosition.z / (float)global::System.Math.Sqrt(localTailPosition.x * localTailPosition.x + localTailPosition.y * localTailPosition.y + localTailPosition.z * localTailPosition.z)
				});
				hitNormal = new global::UnityEngine.Vector3
				{
					x = vector2.x / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)),
					y = vector2.y / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y)),
					z = vector2.z / (float)global::System.Math.Sqrt(vector2.z * vector2.z + (vector2.x * vector2.x + vector2.y * vector2.y))
				};
			}
			return collisionStatus;
		}

		public static SpringBone.CollisionStatus CheckForCollisionAndReact(global::UnityEngine.Vector3 localHeadPosition, ref global::UnityEngine.Vector3 localTailPosition, float localTailRadius, global::UnityEngine.Vector3 sphereLocalOrigin, float sphereRadius)
		{
			float x = localTailPosition.x;
			float y = localTailPosition.y;
			float z = localTailPosition.z;
			if (!((x - sphereLocalOrigin.x) * (x - sphereLocalOrigin.x) + (y - sphereLocalOrigin.y) * (y - sphereLocalOrigin.y) + (z - sphereLocalOrigin.z) * (z - sphereLocalOrigin.z) >= (localTailRadius + sphereRadius) * (localTailRadius + sphereRadius)))
			{
				if (!((localHeadPosition.z - sphereLocalOrigin.z) * (localHeadPosition.z - sphereLocalOrigin.z) + ((localHeadPosition.x - sphereLocalOrigin.x) * (localHeadPosition.x - sphereLocalOrigin.x) + (localHeadPosition.y - sphereLocalOrigin.y) * (localHeadPosition.y - sphereLocalOrigin.y)) <= sphereRadius * sphereRadius))
				{
					if (ComputeIntersection(localHeadPosition, (float)global::System.Math.Sqrt((x - localHeadPosition.x) * (x - localHeadPosition.x) + (y - localHeadPosition.y) * (y - localHeadPosition.y) + (z - localHeadPosition.z) * (z - localHeadPosition.z)), sphereLocalOrigin, localTailRadius + sphereRadius, ref intersection))
					{
						localTailPosition = ComputeNewTailPosition(intersection, localTailPosition);
					}
					return SpringBone.CollisionStatus.TailCollision;
				}
				localTailPosition = new global::UnityEngine.Vector3
				{
					x = sphereLocalOrigin.x + (localTailRadius + sphereRadius) * ((x - sphereLocalOrigin.x) / (float)global::System.Math.Sqrt((x - sphereLocalOrigin.x) * (x - sphereLocalOrigin.x) + (y - sphereLocalOrigin.y) * (y - sphereLocalOrigin.y) + (z - sphereLocalOrigin.z) * (z - sphereLocalOrigin.z))),
					y = sphereLocalOrigin.y + (localTailRadius + sphereRadius) * ((y - sphereLocalOrigin.y) / (float)global::System.Math.Sqrt((x - sphereLocalOrigin.x) * (x - sphereLocalOrigin.x) + (y - sphereLocalOrigin.y) * (y - sphereLocalOrigin.y) + (z - sphereLocalOrigin.z) * (z - sphereLocalOrigin.z))),
					z = sphereLocalOrigin.z + (localTailRadius + sphereRadius) * ((z - sphereLocalOrigin.z) / (float)global::System.Math.Sqrt((x - sphereLocalOrigin.x) * (x - sphereLocalOrigin.x) + (y - sphereLocalOrigin.y) * (y - sphereLocalOrigin.y) + (z - sphereLocalOrigin.z) * (z - sphereLocalOrigin.z)))
				};
				return SpringBone.CollisionStatus.HeadIsEmbedded;
			}
			return SpringBone.CollisionStatus.NoCollision;
		}

		public static bool ComputeIntersection(global::UnityEngine.Vector3 originA, float radiusA, global::UnityEngine.Vector3 originB, float radiusB, ref Circle3 intersection)
		{
			if (!((float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))) <= 0f))
			{
				intersection = new Circle3
				{
					origin = 
					{
						x = originA.x + (radiusA * radiusA + ((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)) - radiusB * radiusB)) * (0.5f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)))) * ((originB.x - originA.x) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))))),
						y = originA.y + (radiusA * radiusA + ((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)) - radiusB * radiusB)) * (0.5f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)))) * ((originB.y - originA.y) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))))),
						z = originA.z + (radiusA * radiusA + ((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)) - radiusB * radiusB)) * (0.5f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)))) * ((originB.z - originA.z) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)))))
					},
					upVector = 
					{
						x = (originB.x - originA.x) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)))),
						y = (originB.y - originA.y) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)))),
						z = (originB.z - originA.z) * (1f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))))
					},
					radius = 0.5f / (float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))) * (float)global::System.Math.Sqrt(radiusA * radiusA * (((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))) * 4f) - (radiusA * radiusA + ((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)) - radiusB * radiusB)) * (radiusA * radiusA + ((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y)) - radiusB * radiusB)))
				};
			}
			return !((float)global::System.Math.Sqrt((originB.z - originA.z) * (originB.z - originA.z) + ((originB.x - originA.x) * (originB.x - originA.x) + (originB.y - originA.y) * (originB.y - originA.y))) <= 0f);
		}

		public static global::UnityEngine.Vector3 ComputeNewTailPosition(Circle3 intersection, global::UnityEngine.Vector3 tailPosition)
		{
			return new global::UnityEngine.Vector3
			{
				x = intersection.origin.x + (tailPosition.x - (intersection.origin.x + intersection.upVector.x * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) / (float)global::System.Math.Sqrt((tailPosition.z - (intersection.origin.z + intersection.upVector.z * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) * (tailPosition.z - (intersection.origin.z + intersection.upVector.z * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) + ((tailPosition.x - (intersection.origin.x + intersection.upVector.x * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) * (tailPosition.x - (intersection.origin.x + intersection.upVector.x * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) + (tailPosition.y - (intersection.origin.y + intersection.upVector.y * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) * (tailPosition.y - (intersection.origin.y + intersection.upVector.y * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))))) * intersection.radius,
				y = intersection.origin.y + (tailPosition.y - (intersection.origin.y + intersection.upVector.y * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) / (float)global::System.Math.Sqrt((tailPosition.z - (intersection.origin.z + intersection.upVector.z * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) * (tailPosition.z - (intersection.origin.z + intersection.upVector.z * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) + ((tailPosition.x - (intersection.origin.x + intersection.upVector.x * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) * (tailPosition.x - (intersection.origin.x + intersection.upVector.x * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) + (tailPosition.y - (intersection.origin.y + intersection.upVector.y * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) * (tailPosition.y - (intersection.origin.y + intersection.upVector.y * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))))) * intersection.radius,
				z = intersection.origin.z + (tailPosition.z - (intersection.origin.z + intersection.upVector.z * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) / (float)global::System.Math.Sqrt((tailPosition.z - (intersection.origin.z + intersection.upVector.z * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) * (tailPosition.z - (intersection.origin.z + intersection.upVector.z * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) + ((tailPosition.x - (intersection.origin.x + intersection.upVector.x * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) * (tailPosition.x - (intersection.origin.x + intersection.upVector.x * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) + (tailPosition.y - (intersection.origin.y + intersection.upVector.y * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))) * (tailPosition.y - (intersection.origin.y + intersection.upVector.y * ((tailPosition.z - intersection.origin.z) * intersection.upVector.z + ((tailPosition.x - intersection.origin.x) * intersection.upVector.x + (tailPosition.y - intersection.origin.y) * intersection.upVector.y)))))) * intersection.radius
			};
		}
	}
}
