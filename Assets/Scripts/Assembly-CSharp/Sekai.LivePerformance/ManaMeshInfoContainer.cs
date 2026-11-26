using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.LivePerformance
{
	public class ManaMeshInfoContainer
	{
		private global::System.Collections.Generic.Dictionary<int, global::Sekai.LivePerformance.ManaMeshInfo> meshInfoMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.LivePerformance.ManaMeshInfo>();

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.LivePerformance.ManaMeshInfo> MeshInfoMap => meshInfoMap;

		public ManaMeshInfo GetMeshInfo(string targetMeshName, global::UnityEngine.Transform stageRoot)
		{
			global::UnityEngine.Transform transform = stageRoot.Find(targetMeshName);
			ManaMeshInfo manaMeshInfo;
			if (transform == null)
			{
				global::UnityEngine.Debug.LogWarning("[Sekai Mana Clip] Target Mesh Names に不正なメッシュ名が含まれています => " + targetMeshName);
				manaMeshInfo = null;
			}
			else
			{
				int instanceID = transform.GetInstanceID();
				if (meshInfoMap.TryGetValue(instanceID, out var value))
				{
					manaMeshInfo = value;
				}
				else
				{
					global::UnityEngine.Renderer component = transform.GetComponent<global::UnityEngine.Renderer>();
					global::UnityEngine.UI.Graphic component2 = transform.GetComponent<global::UnityEngine.UI.Graphic>();
					manaMeshInfo = new ManaMeshInfo(component.sharedMaterial);
					manaMeshInfo.Renderer = component;
					manaMeshInfo.Graphic = component2;
					meshInfoMap[instanceID] = manaMeshInfo;
				}
			}
			return manaMeshInfo;
		}
	}
}
