using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MagicaCloth
{
	public class DressUpControl : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class AvatarPartsGroup
		{
			public string groupName;

			public global::System.Collections.Generic.List<global::UnityEngine.GameObject> partsPrefabList = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();

			[global::System.NonSerializedAttribute]
			public int id;

			[global::System.NonSerializedAttribute]
			public int handle;

			[global::System.NonSerializedAttribute]
			public int index;
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject partsItemPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.VerticalLayoutGroup verticalLayoutGroup;

		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.SerializeField]
		private MagicaAvatar avatar;

		[global::UnityEngine.SerializeField]
		public global::System.Collections.Generic.List<global::MagicaCloth.DressUpControl.AvatarPartsGroup> avatarPartsGroupList = new global::System.Collections.Generic.List<global::MagicaCloth.DressUpControl.AvatarPartsGroup>();

		private void Start()
		{
			Init();
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
			avatar = null;
			partsItemPrefab = null;
			verticalLayoutGroup = null;
		}

		private void Init()
		{
			global::System.Collections.Generic.List<global::MagicaCloth.DressUpControl.AvatarPartsGroup> list = avatarPartsGroupList;
			for (int num = 0; num < list.Count; num++)
			{
				AvatarPartsGroup avatarPartsGroup = list[num];
				avatarPartsGroup.id = num;
				global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(partsItemPrefab);
				gameObject.GetComponent<UIPartsItem>().Init(avatarPartsGroup.groupName, num, (int id, int dir) =>
				{
					ChangeParts(id, dir);
				});
				gameObject.transform.SetParent(verticalLayoutGroup.transform);
				gameObject.transform.localScale = global::UnityEngine.Vector3.one;
				ChangeParts(num, 0);
				list = avatarPartsGroupList;
			}
		}

		private void ChangeParts(int id, int dir)
		{
			AvatarPartsGroup avatarPartsGroup = avatarPartsGroupList[id];
			int handle = avatarPartsGroup.handle;
			if (handle != 0)
			{
				avatar.DetachAvatarParts(handle);
				avatarPartsGroup.handle = 0;
			}
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> partsPrefabList = avatarPartsGroup.partsPrefabList;
			int index = avatarPartsGroup.index;
			int count = partsPrefabList.Count;
			avatarPartsGroup.index = ((index + dir >= 0) ? (-((index + dir >= count) ? count : 0)) : count) + (index + dir);
			avatarPartsGroup.handle = avatar.AttachAvatarParts(partsPrefabList[((index + dir >= 0) ? (-((index + dir >= count) ? count : 0)) : count) + (index + dir)]);
		}

		public void Clear()
		{
			foreach (AvatarPartsGroup avatarPartsGroup in avatarPartsGroupList)
			{
				int handle = avatarPartsGroup.handle;
				if (handle != 0)
				{
					avatar.DetachAvatarParts(handle);
					avatarPartsGroup.handle = 0;
				}
			}
		}
	}
}
