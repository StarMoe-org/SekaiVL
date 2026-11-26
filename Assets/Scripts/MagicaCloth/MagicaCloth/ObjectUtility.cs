using UnityEngine;
using UnityEngine.Rendering;

namespace MagicaCloth
{
	public static class ObjectUtility
	{
		public static global::UnityEngine.GameObject[] PlaceRandomCubes(int count, global::UnityEngine.Vector3 center, float radius)
		{
			global::UnityEngine.GameObject[] array = new global::UnityEngine.GameObject[count];
			global::UnityEngine.GameObject gameObject = MakeStrippedCube();
			long num = 0L;
			while ((uint)(count & ~((int)((uint)count >> 31 << 31) >> 31)) != num)
			{
				global::UnityEngine.GameObject gameObject2 = global::UnityEngine.Object.Instantiate(gameObject);
				global::UnityEngine.Transform transform = gameObject2.transform;
				global::UnityEngine.Vector3 insideUnitSphere = global::UnityEngine.Random.insideUnitSphere;
				transform.position = new global::UnityEngine.Vector3
				{
					x = center.x + insideUnitSphere.x * radius,
					y = center.y + insideUnitSphere.y * radius,
					z = center.z + insideUnitSphere.z * radius
				};
				array[(nint)num] = gameObject2;
				num++;
			}
			global::UnityEngine.Object.Destroy(gameObject);
			return array;
		}

		public static global::UnityEngine.GameObject[] PlaceRandomCubes(int count)
		{
			return PlaceRandomCubes(count, global::UnityEngine.Vector3.zero, 0f);
		}

		public static global::UnityEngine.GameObject MakeStrippedCube()
		{
			global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.CreatePrimitive(global::UnityEngine.PrimitiveType.Cube);
			global::UnityEngine.MeshRenderer component = gameObject.GetComponent<global::UnityEngine.MeshRenderer>();
			component.shadowCastingMode = global::UnityEngine.Rendering.ShadowCastingMode.Off;
			component.receiveShadows = false;
			gameObject.GetComponent<global::UnityEngine.Collider>().enabled = false;
			return gameObject;
		}

		public static global::UnityEngine.GameObject[] PlaceRandomGameObject(int count, global::UnityEngine.Vector3 center, float radius, global::UnityEngine.GameObject prefab)
		{
			global::UnityEngine.GameObject[] array = new global::UnityEngine.GameObject[count];
			if (count >= 1)
			{
				long num = 0L;
				while (true)
				{
					global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate(prefab);
					global::UnityEngine.Transform transform = gameObject.transform;
					global::UnityEngine.Vector3 insideUnitSphere = global::UnityEngine.Random.insideUnitSphere;
					transform.position = new global::UnityEngine.Vector3
					{
						x = center.x + insideUnitSphere.x * radius,
						y = center.y + insideUnitSphere.y * radius,
						z = center.z + insideUnitSphere.z * radius
					};
					array[(nint)num] = gameObject;
					if ((uint)count == num + 1L)
					{
						break;
					}
					num++;
				}
				return array;
			}
			return array;
		}
	}
}
