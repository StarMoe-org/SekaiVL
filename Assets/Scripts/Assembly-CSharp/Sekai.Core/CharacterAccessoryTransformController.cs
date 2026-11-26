using System;
using UnityEngine;

namespace Sekai.Core
{
	public class CharacterAccessoryTransformController : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.GameObject _targetAccessoryObj;

		[global::UnityEngine.SerializeField]
		private CharacterAccessoryTransformData _characterAccessoryTransformData;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private string _faceId = string.Empty;

		public void ApplyCharacterAccessoryTransformData(string faceId)
		{
			if (!(_characterAccessoryTransformData == null))
			{
				_targetAccessoryObj = gameObject;
				_faceId = faceId;
				AccessoryTransform accessoryTransformData = _characterAccessoryTransformData.GetAccessoryTransformData(_faceId);
				SetTransform(accessoryTransformData.pos, accessoryTransformData.rot, accessoryTransformData.scale);
			}
		}

		private void SetTransform(global::UnityEngine.Vector3 pos, global::UnityEngine.Vector3 rot, global::UnityEngine.Vector3 scale)
		{
			if (_targetAccessoryObj != null)
			{
				gameObject.transform.localPosition = pos;
				gameObject.transform.localRotation = global::UnityEngine.Quaternion.Euler(rot.x, rot.y, rot.z);
				gameObject.transform.localScale = new global::UnityEngine.Vector3
				{
					x = global::System.Math.Abs(scale.x),
					y = global::System.Math.Abs(scale.y),
					z = global::System.Math.Abs(scale.z)
				};
			}
		}
	}
}
