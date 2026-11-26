using UnityEngine;
using UnityEngine.UI;

namespace Sekai.LivePerformance
{
	public class ManaMeshInfo
	{
		public global::UnityEngine.Renderer Renderer;

		public global::UnityEngine.UI.Graphic Graphic;

		public global::UnityEngine.Material OriginalMaterial;

		private bool isCopyMaterial;

		public ManaMeshInfo(global::UnityEngine.Material sourceMaterial, bool isCopy = false)
		{
			isCopyMaterial = isCopy;
			OriginalMaterial = (isCopy ? new global::UnityEngine.Material(sourceMaterial) : sourceMaterial);
		}

		public void Dispose()
		{
			if (isCopyMaterial && OriginalMaterial != null)
			{
				global::UnityEngine.Object.DestroyImmediate(OriginalMaterial);
				OriginalMaterial = null;
			}
		}
	}
}
