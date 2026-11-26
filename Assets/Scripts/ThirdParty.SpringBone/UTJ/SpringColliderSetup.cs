using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UTJ
{
	public static class SpringColliderSetup
	{
		public static global::System.Collections.Generic.IEnumerable<global::System.Type> GetColliderTypes()
		{
			global::System.Type[] array = new global::System.Type[3]
			{
				typeof(SpringSphereCollider),
				typeof(SpringCapsuleCollider),
				null
			};
			global::System.Type typeFromHandle = typeof(SpringPanelCollider);
			if (typeFromHandle is not null)
			{
				array[2] = typeFromHandle;
				return array;
			}
			array[2] = typeFromHandle;
			return array;
		}

		public static void DestroySpringColliders(global::UnityEngine.GameObject colliderRoot)
		{
			DestroyComponentsOfType<SpringSphereCollider>(colliderRoot);
			DestroyComponentsOfType<SpringCapsuleCollider>(colliderRoot);
			DestroyComponentsOfType<SpringPanelCollider>(colliderRoot);
			SpringBone[] componentsInChildren = colliderRoot.GetComponentsInChildren<SpringBone>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				SpringBone springBone = componentsInChildren[(nint)num];
				springBone.sphereColliders = springBone.sphereColliders.Where((SpringSphereCollider collider) => collider != null).ToArray();
				springBone.capsuleColliders = springBone.capsuleColliders.Where((SpringCapsuleCollider collider) => collider != null).ToArray();
				springBone.panelColliders = springBone.panelColliders.Where((SpringPanelCollider collider) => collider != null).ToArray();
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private static void DestroyComponentsOfType<T>(global::UnityEngine.GameObject rootObject) where T : global::UnityEngine.Component
		{
			T[] componentsInChildren = rootObject.GetComponentsInChildren<T>(includeInactive: true);
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				DestroyUnityObject(componentsInChildren[(nint)num]);
				if (num + 1L >= componentsInChildren.Length)
				{
					break;
				}
				num++;
			}
		}

		private static void DestroyUnityObject(UnityEngine.Object objectToDestroy)
		{
			UnityEngine.Object.DestroyImmediate(objectToDestroy);
		}
	}
}
