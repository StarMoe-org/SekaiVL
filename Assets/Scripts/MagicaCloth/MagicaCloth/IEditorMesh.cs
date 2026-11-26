using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public interface IEditorMesh
	{
		int GetEditorPositionNormalTangent(out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wposList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wnorList, out global::System.Collections.Generic.List<global::UnityEngine.Vector3> wtanList);

		global::System.Collections.Generic.List<int> GetEditorTriangleList();

		global::System.Collections.Generic.List<int> GetEditorLineList();
	}
}
