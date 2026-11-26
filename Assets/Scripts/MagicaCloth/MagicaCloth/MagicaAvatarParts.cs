using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MagicaCloth
{
	[global::UnityEngine.HelpURLAttribute("https://magicasoft.jp/avatar-parts/")]
	[global::UnityEngine.AddComponentMenu("MagicaCloth/MagicaAvatarParts")]
	public class MagicaAvatarParts : BaseComponent, IDataVerify
	{
		private MagicaAvatar parentAvatar;

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> boneDict = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform>();

		private global::System.Collections.Generic.List<global::MagicaCloth.CoreComponent> magicaComponentList;

		public MagicaAvatar ParentAvatar
		{
			get
			{
				return parentAvatar;
			}
			set
			{
				parentAvatar = value;
			}
		}

		public bool HasParent => parentAvatar != null;

		public int PartsId => GetInstanceID();

		public override ComponentType GetComponentType()
		{
			return ComponentType.AvatarParts;
		}

		private void OnDestroy()
		{
			Dispose();
		}

		public void Dispose()
		{
			if (parentAvatar != null)
			{
				parentAvatar.DetachAvatarParts(gameObject);
				parentAvatar = null;
			}
		}

		public global::System.Collections.Generic.List<global::UnityEngine.Transform> CheckOverlappingTransform()
		{
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			global::System.Collections.Generic.List<global::UnityEngine.Transform> list = new global::System.Collections.Generic.List<global::UnityEngine.Transform>();
			global::UnityEngine.Transform[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.Transform>();
			global::UnityEngine.Transform transform = base.transform;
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

		public global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> GetBoneDict()
		{
			int count = boneDict.Count;
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> dictionary = boneDict;
			if (count <= 0)
			{
				dictionary.Clear();
				global::UnityEngine.Transform[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.Transform>();
				if (componentsInChildren.Length >= 1)
				{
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
						}
						if (num2 + 1 >= componentsInChildren.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					dictionary = boneDict;
				}
				else
				{
					dictionary = boneDict;
				}
			}
			return dictionary;
		}

		public global::System.Collections.Generic.List<global::MagicaCloth.CoreComponent> GetMagicaComponentList()
		{
			global::System.Collections.Generic.List<global::MagicaCloth.CoreComponent> list = magicaComponentList;
			if (list == null)
			{
				magicaComponentList = new global::System.Collections.Generic.List<global::MagicaCloth.CoreComponent>(GetComponentsInChildren<CoreComponent>());
				list = magicaComponentList;
			}
			return list;
		}

		public int GetVersion()
		{
			return 1;
		}

		public void CreateVerifyData()
		{
			throw new global::System.NotImplementedException();
		}

		public Define.Error VerifyData()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				return Define.Error.None;
			}
			return (CheckOverlappingTransform().Count > 0) ? Define.Error.OverlappingTransform : Define.Error.None;
		}

		public string GetInformation()
		{
			StaticStringBuilder.Clear();
			object[] array;
			if (global::UnityEngine.Application.isPlaying)
			{
				bool flag = parentAvatar;
				array = new object[1];
				if (flag)
				{
					string text;
					if ("Connection parent avatar:" != null)
					{
						if (!("Connection parent avatar:" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text = "Connection parent avatar:";
					}
					else
					{
						text = null;
					}
					array[0] = text;
					global::System.Text.StringBuilder stringBuilder = StaticStringBuilder.Append(array);
					global::System.Text.StringBuilder stringBuilder2 = StaticStringBuilder.AppendLine();
					array = new object[3];
					string text2;
					if ("    [" != null)
					{
						if (!("    [" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text2 = "    [";
					}
					else
					{
						text2 = null;
					}
					array[0] = text2;
					string text3 = parentAvatar.name;
					if (text3 != null && !(text3 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = text3;
					string text4;
					if ("]" != null)
					{
						if (!("]" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text4 = "]";
					}
					else
					{
						text4 = null;
					}
					array[2] = text4;
				}
				else
				{
					string text5;
					if ("No connection." != null)
					{
						if (!("No connection." is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text5 = "No connection.";
					}
					else
					{
						text5 = null;
					}
					array[0] = text5;
				}
			}
			else
			{
				global::System.Collections.Generic.List<global::UnityEngine.Transform> list = CheckOverlappingTransform();
				if (list.Count >= 1)
				{
					object[] array2 = new object[1];
					string text6;
					if ("There are duplicate game object names." != null)
					{
						if (!("There are duplicate game object names." is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text6 = "There are duplicate game object names.";
					}
					else
					{
						text6 = null;
					}
					array2[0] = text6;
					global::System.Text.StringBuilder stringBuilder3 = StaticStringBuilder.Append(array2);
					foreach (global::UnityEngine.Transform item in list)
					{
						global::System.Text.StringBuilder stringBuilder4 = StaticStringBuilder.AppendLine();
						object[] array3 = new object[2];
						string text7;
						if ("* " != null)
						{
							if (!("* " is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							text7 = "* ";
						}
						else
						{
							text7 = null;
						}
						array3[0] = text7;
						array3[1] = item.name;
						global::System.Text.StringBuilder stringBuilder5 = StaticStringBuilder.Append(array3);
					}
					return StaticStringBuilder.ToString();
				}
				array = new object[1];
				string text8;
				if ("No problem." != null)
				{
					if (!("No problem." is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text8 = "No problem.";
				}
				else
				{
					text8 = null;
				}
				array[0] = text8;
			}
			global::System.Text.StringBuilder stringBuilder6 = StaticStringBuilder.Append(array);
			return StaticStringBuilder.ToString();
		}
	}
}
