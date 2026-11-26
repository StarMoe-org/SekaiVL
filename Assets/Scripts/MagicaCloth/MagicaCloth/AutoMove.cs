using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace MagicaCloth
{
	public class AutoMove : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 direction;

		[global::UnityEngine.SerializeField]
		private float length;

		[global::UnityEngine.RangeAttribute(0.1f, 10f)]
		[global::UnityEngine.SerializeField]
		private float interval;

		private global::UnityEngine.Vector3 startPosition;

		private float time;

		private void Start()
		{
			startPosition = transform.localPosition;
		}

		private void Update()
		{
			float num = time;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float num2 = interval;
			time = num + deltaTime;
			float num3 = global::ReSekai.Decompiler.NativeImports.fmodf(num + deltaTime, num2);
			float z = direction.z;
			float num4 = length;
			float x = direction.x;
			float y = direction.y;
			global::UnityEngine.Transform transform = base.transform;
			if (transform is null)
			{
				throw new global::System.NullReferenceException();
			}
			float sine = default;
			float cosine = default;
			global::ReSekai.Decompiler.NativeImports.sincosf(num3 / num2 * (float)3.141592653589793 + num3 / num2 * (float)3.141592653589793, ref sine, ref cosine);
			float z2 = startPosition.z;
			float x2 = startPosition.x;
			float y2 = startPosition.y;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x * sine * num4 + x2,
				y = y * sine * num4 + y2,
				z = num4 * (z * cosine) + z2
			};
		}

		public void OnMoveButton()
		{
			enabled = !enabled;
		}

		public AutoMove()
		{
			global::UnityEngine.Vector3 up = global::UnityEngine.Vector3.up;
			length = 0.5f;
			interval = 2f;
			direction = up;
		}
	}
}
