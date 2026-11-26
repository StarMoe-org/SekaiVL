using System;
using ReSekai.Decompiler;
using UnityEngine;

namespace MagicaCloth
{
	public class AutoRotate : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 rotateAngle;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0.1f, 5f)]
		private float interval;

		private float time;

		private void Start()
		{
		}

		private void Update()
		{
			float num = time;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float num2 = interval;
			time = num + deltaTime;
			float num3 = global::ReSekai.Decompiler.NativeImports.fmodf(num + deltaTime, num2);
			float num4 = global::ReSekai.Decompiler.NativeImports.sinf(num3 / num2 * (float)3.141592653589793 + num3 / num2 * (float)3.141592653589793);
			global::UnityEngine.Transform transform = base.transform;
			float y = rotateAngle.y;
			float z = rotateAngle.z;
			float x = rotateAngle.x;
			transform.eulerAngles = new global::UnityEngine.Vector3
			{
				x = num4 * x,
				y = num4 * y,
				z = num4 * z
			};
		}

		public void OnMoveButton()
		{
			enabled = !enabled;
		}

		public AutoRotate()
		{
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			interval = 2f;
			rotateAngle = zero;
		}
	}
}
