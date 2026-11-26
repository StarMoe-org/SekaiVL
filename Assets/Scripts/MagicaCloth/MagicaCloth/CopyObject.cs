using System.Collections;
using UnityEngine;

namespace MagicaCloth
{
	public class CopyObject : global::UnityEngine.MonoBehaviour
	{
		public int seed;

		public int count = 1;

		public float radius = 5f;

		public global::UnityEngine.GameObject prefab;

		public int delayFrame;

		private void Awake()
		{
		}

		private void Start()
		{
			StartCoroutine(CreateObject());
		}

		private global::System.Collections.IEnumerator CreateObject()
		{
			global::UnityEngine.Random.InitState(seed);
			int i = 0;
			int num = 0;
			while (num < count)
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate(prefab);
				global::UnityEngine.Vector2 insideUnitCircle = global::UnityEngine.Random.insideUnitCircle;
				float num2 = radius;
				global::UnityEngine.Transform transform = gameObject.transform;
				global::UnityEngine.Vector3 position = this.transform.position;
				transform.position = new global::UnityEngine.Vector3
				{
					x = insideUnitCircle.x * num2 + position.x,
					y = position.y + 0f,
					z = insideUnitCircle.y * num2 + position.z
				};
				if (delayFrame >= 1)
				{
					int j = 0;
					int num3 = 0;
					while (num3 < delayFrame)
					{
						yield return null;
						int num4 = j;
						j = num4 + 1;
						num3 = num4 + 1;
					}
				}
				int num5 = i;
				i = num5 + 1;
				num = num5 + 1;
			}
		}
	}
}
