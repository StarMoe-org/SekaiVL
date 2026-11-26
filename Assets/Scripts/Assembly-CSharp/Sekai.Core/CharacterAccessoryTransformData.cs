using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core
{
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "CharacterAccessoryTransformData")]
	public class CharacterAccessoryTransformData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Rendering.SerializedDictionary<string, global::Sekai.Core.AccessoryTransform> _faceIdAccessoryTransformDict = new global::UnityEngine.Rendering.SerializedDictionary<string, global::Sekai.Core.AccessoryTransform>();

		public AccessoryTransform GetAccessoryTransformData(string faceId)
		{
			float z2;
			float y3;
			float x3;
			float z3;
			float y4;
			float x4;
			global::UnityEngine.Vector3 pos2;
			if (!_faceIdAccessoryTransformDict.IsNullOrEmpty() && _faceIdAccessoryTransformDict.ContainsKey(faceId))
			{
				AccessoryTransform accessoryTransform = _faceIdAccessoryTransformDict[faceId];
				global::UnityEngine.Vector3 pos = accessoryTransform.pos;
				float x = accessoryTransform.rot.x;
				float y = accessoryTransform.rot.y;
				float z = accessoryTransform.rot.z;
				float x2 = accessoryTransform.scale.x;
				float y2 = accessoryTransform.scale.y;
				z2 = accessoryTransform.scale.z;
				y3 = y2;
				x3 = x2;
				z3 = z;
				y4 = y;
				x4 = x;
				pos2 = pos;
			}
			else
			{
				x4 = global::UnityEngine.Vector3.zero.x;
				pos2 = global::UnityEngine.Vector3.zero;
				y4 = global::UnityEngine.Vector3.zero.y;
				z3 = global::UnityEngine.Vector3.zero.z;
				x3 = global::UnityEngine.Vector3.one.x;
				y3 = global::UnityEngine.Vector3.one.y;
				z2 = global::UnityEngine.Vector3.one.z;
			}
			return new AccessoryTransform
			{
				pos = pos2,
				rot = 
				{
					x = x4,
					y = y4,
					z = z3
				},
				scale = 
				{
					x = x3,
					y = y3,
					z = z2
				}
			};
		}

		public void SetTransformData(AccessoryTransform transformData, string faceId)
		{
			_faceIdAccessoryTransformDict[faceId] = transformData;
		}
	}
}
