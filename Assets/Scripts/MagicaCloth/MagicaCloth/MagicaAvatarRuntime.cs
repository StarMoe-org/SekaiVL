using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	public class MagicaAvatarRuntime : MagicaAvatarAccess
	{
		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> boneDict = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform>();

		private global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, int> boneReferenceDict = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, int>();

		private global::System.Collections.Generic.List<global::MagicaCloth.MagicaAvatarParts> avatarPartsList = new global::System.Collections.Generic.List<global::MagicaCloth.MagicaAvatarParts>();

		private global::System.Collections.Generic.List<global::MagicaCloth.ColliderComponent> colliderList = new global::System.Collections.Generic.List<global::MagicaCloth.ColliderComponent>();

		public int AvatarPartsCount => avatarPartsList.Count;

		public override void Create()
		{
			CreateBoneDict();
			CreateColliderList();
		}

		public override void Dispose()
		{
		}

		public override void Active()
		{
		}

		public override void Inactive()
		{
		}

		public MagicaAvatarParts GetAvatarParts(int index)
		{
			return avatarPartsList[index];
		}

		private void CreateBoneDict()
		{
			global::UnityEngine.Transform[] componentsInChildren = owner.GetComponentsInChildren<global::UnityEngine.Transform>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Transform transform = componentsInChildren[(nint)num];
				if (boneDict.ContainsKey(transform.name))
				{
					global::UnityEngine.Debug.LogWarning($"{Define.GetErrorMessage(Define.Error.OverlappingTransform)} [{transform.name}]");
				}
				else
				{
					boneDict.Add(transform.name, transform);
					boneReferenceDict.Add(transform, 1);
				}
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void CreateColliderList()
		{
			ColliderComponent[] componentsInChildren = owner.GetComponentsInChildren<ColliderComponent>();
			if (componentsInChildren != null && componentsInChildren.Length != 0)
			{
				colliderList.AddRange(componentsInChildren);
			}
		}

		public int GetColliderCount()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				return colliderList.Count;
			}
			return owner.GetComponentsInChildren<ColliderComponent>().Length;
		}

		public global::System.Collections.Generic.List<global::UnityEngine.Transform> CheckOverlappingTransform()
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			global::UnityEngine.Transform[] componentsInChildren = owner.GetComponentsInChildren<global::UnityEngine.Transform>();
			global::UnityEngine.Transform transform = owner.transform;
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					global::UnityEngine.Transform transform2 = componentsInChildren[(nint)num];
					if (!(transform2 == transform))
					{
						if (hashSet.Contains(transform2.name))
						{
							list.Add(transform2);
						}
						else
						{
							bool flag = hashSet.Add(transform2.name);
						}
					}
					if (num + 1L >= componentsInChildren.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		public int AddAvatarParts(MagicaAvatarParts parts)
		{
			if (parts == null)
			{
				return 0;
			}
			if (!parts.HasParent)
			{
				if (!parts.gameObject.activeSelf)
				{
					parts.gameObject.SetActive(value: true);
				}
				owner.Init();
				global::UnityEngine.SkinnedMeshRenderer[] componentsInChildren = parts.GetComponentsInChildren<global::UnityEngine.SkinnedMeshRenderer>();
				global::System.Collections.Generic.List<global::MagicaCloth.CoreComponent> magicaComponentList = parts.GetMagicaComponentList();
				global::UnityEngine.Transform transform = owner.transform;
				global::UnityEngine.Transform transform2 = parts.transform;
				parts.transform.SetParent(transform, worldPositionStays: false);
				parts.transform.localPosition = global::UnityEngine.Vector3.zero;
				parts.transform.localRotation = global::UnityEngine.Quaternion.identity;
				parts.ParentAvatar = owner;
				avatarPartsList.Add(parts);
				global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> dictionary = parts.GetBoneDict();
				foreach (global::UnityEngine.Transform value in dictionary.Values)
				{
					if (value != transform2)
					{
						AddBone(transform, transform2, value);
					}
				}
				foreach (global::UnityEngine.Transform value2 in dictionary.Values)
				{
					if (value2 != transform2)
					{
						global::UnityEngine.Transform key = boneDict[value2.name];
						global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, int> dictionary2 = boneReferenceDict;
						dictionary2[key] += 1;
					}
				}
				global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, global::UnityEngine.Transform> dictionary3 = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, global::UnityEngine.Transform>();
				foreach (global::UnityEngine.Transform value3 in dictionary.Values)
				{
					if (value3 != transform2)
					{
						dictionary3.Add(value3, boneDict[value3.name]);
					}
					else
					{
						dictionary3.Add(value3, transform);
					}
				}
				global::System.Collections.Generic.List<global::MagicaCloth.CoreComponent>.Enumerator enumerator4;
				if (componentsInChildren.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						ReplaceSkinMeshRenderer(componentsInChildren[(nint)num], dictionary3);
						if (num + 1L >= componentsInChildren.Length)
						{
							break;
						}
						num++;
					}
					enumerator4 = magicaComponentList.GetEnumerator();
				}
				else
				{
					enumerator4 = magicaComponentList.GetEnumerator();
				}
				try
				{
					while (enumerator4.MoveNext())
					{
						ReplaceMagicaComponent(enumerator4.Current, dictionary3);
					}
				}
				finally
				{
					enumerator4.Dispose();
				}
				if (colliderList.Count >= 1)
				{
					foreach (CoreComponent item in magicaComponentList)
					{
						BaseCloth baseCloth = ((item is null || !(item is BaseCloth)) ? null : (item as BaseCloth));
						if (!baseCloth || !baseCloth.TeamData.MergeAvatarCollider)
						{
							continue;
						}
						baseCloth.Init();
						foreach (ColliderComponent collider in colliderList)
						{
							baseCloth.AddCollider(collider);
						}
					}
				}
				parts.gameObject.SetActive(value: false);
				MagicaAvatar magicaAvatar = owner;
				magicaAvatar.OnAttachParts.Invoke(magicaAvatar, parts);
			}
			return parts.GetInstanceID();
		}

		private void AddBone(global::UnityEngine.Transform root, global::UnityEngine.Transform croot, global::UnityEngine.Transform bone)
		{
			if (boneDict.ContainsKey(bone.name))
			{
				return;
			}
			global::UnityEngine.Transform transform = bone.parent;
			global::UnityEngine.Transform transform2 = bone;
			global::UnityEngine.Transform parent;
			while (true)
			{
				if (!transform)
				{
					parent = root;
					break;
				}
				if (!(transform != croot))
				{
					parent = root;
					break;
				}
				if (!boneDict.ContainsKey(transform.name))
				{
					global::UnityEngine.Transform parent2 = transform.parent;
					transform2 = transform;
					transform = parent2;
					continue;
				}
				parent = boneDict[transform.name];
				break;
			}
			transform2.SetParent(parent, worldPositionStays: false);
			global::UnityEngine.Transform[] componentsInChildren = transform2.GetComponentsInChildren<global::UnityEngine.Transform>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Transform transform3 = componentsInChildren[(nint)num];
				if (boneDict.ContainsKey(transform3.name))
				{
					global::UnityEngine.Debug.LogWarning($"{Define.GetErrorMessage(Define.Error.AddOverlappingTransform)} [{transform3.name}]");
				}
				else
				{
					boneDict.Add(transform3.name, transform3);
					boneReferenceDict.Add(transform3, 0);
				}
				if (num2 + 1 >= componentsInChildren.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void ReplaceSkinMeshRenderer(global::UnityEngine.SkinnedMeshRenderer skinRenderer, global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, global::UnityEngine.Transform> boneReplaceDict)
		{
			skinRenderer.rootBone = MeshUtility.GetReplaceBone(skinRenderer.rootBone, boneReplaceDict);
			global::UnityEngine.Transform[] bones = skinRenderer.bones;
			if (bones.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					global::UnityEngine.Transform replaceBone = MeshUtility.GetReplaceBone(bones[(nint)num], boneReplaceDict);
					if (replaceBone is not null)
					{
						object obj = replaceBone;
						if (((!bones.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					bones[(nint)num] = replaceBone;
					if (num + 1L >= bones.Length)
					{
						break;
					}
					num++;
				}
				skinRenderer.bones = bones;
			}
			else
			{
				skinRenderer.bones = bones;
			}
		}

		private void ReplaceMagicaComponent(CoreComponent comp, global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, global::UnityEngine.Transform> boneReplaceDict)
		{
			comp.ChangeAvatar(boneReplaceDict);
		}

		public void RemoveAvatarParts(MagicaAvatarParts parts)
		{
			if (parts == null || !avatarPartsList.Contains(parts))
			{
				return;
			}
			parts.ParentAvatar = null;
			bool flag = avatarPartsList.Remove(parts);
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			global::UnityEngine.Transform transform = parts.transform;
			foreach (global::UnityEngine.Transform value in parts.GetBoneDict().Values)
			{
				if (!(value == null) && value != transform)
				{
					global::UnityEngine.Transform transform2 = boneDict[value.name];
					global::System.Collections.Generic.Dictionary<global::UnityEngine.Transform, int> dictionary = boneReferenceDict;
					dictionary[transform2] += -1;
					if (boneReferenceDict[transform2] == 0)
					{
						bool flag2 = boneReferenceDict.Remove(transform2);
						bool flag3 = boneDict.Remove(transform2.name);
						list.Add(transform2);
					}
				}
			}
			foreach (global::UnityEngine.Transform item in list)
			{
				if ((bool)item)
				{
					UnityEngine.Object.Destroy(item.gameObject);
				}
			}
			if (colliderList.Count >= 1)
			{
				foreach (CoreComponent magicaComponent in parts.GetMagicaComponentList())
				{
					BaseCloth baseCloth = ((magicaComponent is null || !(magicaComponent is BaseCloth)) ? null : (magicaComponent as BaseCloth));
					if (!baseCloth)
					{
						continue;
					}
					foreach (ColliderComponent collider in colliderList)
					{
						baseCloth.RemoveCollider(collider);
					}
				}
			}
			UnityEngine.Object.Destroy(parts.gameObject);
			MagicaAvatar magicaAvatar = owner;
			magicaAvatar.OnDetachParts.Invoke(magicaAvatar);
		}

		public void RemoveAvatarParts(int partsId)
		{
			RemoveAvatarParts(avatarPartsList.Find((MagicaAvatarParts p) => p.GetInstanceID() == partsId));
		}
	}
}
