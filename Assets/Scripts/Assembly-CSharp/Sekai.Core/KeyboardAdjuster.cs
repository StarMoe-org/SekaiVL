using ReSekai.Decompiler;
using UnityEngine;

namespace Sekai.Core
{
	public class KeyboardAdjuster : global::UnityEngine.MonoBehaviour
	{
		private const string KEYBOARD_BOTTOM_PARTS_KEYWORD = "bottom";

		public void AdjustHeelOffset(float heelOffset)
		{
			global::UnityEngine.Vector3 localPosition = transform.localPosition;
			float y;
			float x2;
			if (transform.name.Contains("bottom"))
			{
				float num = global::ReSekai.Decompiler.NativeImports.expf(heelOffset * -50f);
				float x = localPosition.x;
				y = 0.03f / (num + 1f) + localPosition.y;
				x2 = x;
			}
			else
			{
				float num2 = localPosition.x + heelOffset;
				y = localPosition.y;
				x2 = num2;
			}
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y,
				z = localPosition.z
			};
		}
	}
}
