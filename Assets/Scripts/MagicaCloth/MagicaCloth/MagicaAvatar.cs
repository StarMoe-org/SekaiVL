using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MagicaCloth
{
	[global::UnityEngine.HelpURLAttribute("https://magicasoft.jp/avatar/")]
	[global::UnityEngine.AddComponentMenu("MagicaCloth/MagicaAvatar")]
	public class MagicaAvatar : CoreComponent
	{
		private const int DATA_VERSION = 1;

		[global::UnityEngine.SerializeField]
		private bool dataReset;

		private MagicaAvatarRuntime runtime = new MagicaAvatarRuntime();

		public AvatarPartsAttachEvent OnAttachParts = new AvatarPartsAttachEvent();

		public AvatarPartsDetachEvent OnDetachParts = new AvatarPartsDetachEvent();

		public bool DataReset
		{
			get
			{
				return dataReset;
			}
			set
			{
				dataReset = value;
			}
		}

		public MagicaAvatarRuntime Runtime
		{
			get
			{
				runtime.SetParent(this);
				return runtime;
			}
		}

		public int AttachAvatarParts(global::UnityEngine.GameObject avatarPartsPrefab, global::System.Action<global::UnityEngine.GameObject> instanceAction = null)
		{
			global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(avatarPartsPrefab);
			instanceAction?.Invoke(gameObject);
			return Runtime.AddAvatarParts(gameObject.GetComponent<MagicaAvatarParts>());
		}

		public void DetachAvatarParts(int partsId)
		{
			Runtime.RemoveAvatarParts(partsId);
		}

		public void DetachAvatarParts(global::UnityEngine.GameObject avatarPartsObject)
		{
			Runtime.RemoveAvatarParts(avatarPartsObject.GetComponent<MagicaAvatarParts>());
		}

		public void DetachAvatarParts(MagicaAvatarParts parts)
		{
			Runtime.RemoveAvatarParts(parts);
		}

		public override ComponentType GetComponentType()
		{
			return ComponentType.Avatar;
		}

		public override int GetDataHash()
		{
			return 0;
		}

		private void Reset()
		{
			dataReset = true;
		}

		private void OnValidate()
		{
		}

		protected override void OnInit()
		{
			Runtime.Create();
		}

		protected override void OnDispose()
		{
			Runtime.Dispose();
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnActive()
		{
			Runtime.Active();
		}

		protected override void OnInactive()
		{
			Runtime.Inactive();
		}

		public override int GetVersion()
		{
			return 1;
		}

		public override int GetErrorVersion()
		{
			return 0;
		}

		public override void CreateVerifyData()
		{
			dataHash = GetDataHash();
			dataVersion = GetVersion();
		}

		public override Define.Error VerifyData()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				return Define.Error.None;
			}
			return (Runtime.CheckOverlappingTransform().Count > 0) ? Define.Error.OverlappingTransform : Define.Error.None;
		}

		public override string GetInformation()
		{
			StaticStringBuilder.Clear();
			bool isPlaying = global::UnityEngine.Application.isPlaying;
			MagicaAvatarRuntime magicaAvatarRuntime = Runtime;
			object[] array;
			if (isPlaying)
			{
				int avatarPartsCount = magicaAvatarRuntime.AvatarPartsCount;
				array = new object[1];
				if (avatarPartsCount >= 1)
				{
					string text;
					if ("Connection avatar parts:" != null)
					{
						if (!("Connection avatar parts:" is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text = "Connection avatar parts:";
					}
					else
					{
						text = null;
					}
					array[0] = text;
					global::System.Text.StringBuilder stringBuilder = StaticStringBuilder.Append(array);
					int avatarPartsCount2 = Runtime.AvatarPartsCount;
					if (avatarPartsCount2 < 1)
					{
						return StaticStringBuilder.ToString();
					}
					int num = 0;
					while (true)
					{
						global::System.Text.StringBuilder stringBuilder2 = StaticStringBuilder.AppendLine();
						object[] array2 = new object[3];
						string text2;
						if ("    [" != null)
						{
							if (!("    [" is object))
							{
								break;
							}
							text2 = "    [";
						}
						else
						{
							text2 = null;
						}
						array2[0] = text2;
						array2[1] = Runtime.GetAvatarParts(num).name;
						string text3;
						if ("]" != null)
						{
							if (!("]" is object))
							{
								break;
							}
							text3 = "]";
						}
						else
						{
							text3 = null;
						}
						array2[2] = text3;
						global::System.Text.StringBuilder stringBuilder3 = StaticStringBuilder.Append(array2);
						if (avatarPartsCount2 == num + 1)
						{
							return StaticStringBuilder.ToString();
						}
						num++;
					}
					throw new global::System.ArrayTypeMismatchException();
				}
				string text4;
				if ("No avatar parts connected." != null)
				{
					if (!("No avatar parts connected." is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text4 = "No avatar parts connected.";
				}
				else
				{
					text4 = null;
				}
				array[0] = text4;
			}
			else
			{
				global::System.Collections.Generic.List<global::UnityEngine.Transform> list = magicaAvatarRuntime.CheckOverlappingTransform();
				if (list.Count >= 1)
				{
					object[] array3 = new object[1];
					string text5;
					if ("There are duplicate game object names." != null)
					{
						if (!("There are duplicate game object names." is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text5 = "There are duplicate game object names.";
					}
					else
					{
						text5 = null;
					}
					array3[0] = text5;
					global::System.Text.StringBuilder stringBuilder4 = StaticStringBuilder.Append(array3);
					foreach (global::UnityEngine.Transform item in list)
					{
						global::System.Text.StringBuilder stringBuilder5 = StaticStringBuilder.AppendLine();
						object[] array4 = new object[2];
						string text6;
						if ("* " != null)
						{
							if (!("* " is object))
							{
								throw new global::System.ArrayTypeMismatchException();
							}
							text6 = "* ";
						}
						else
						{
							text6 = null;
						}
						array4[0] = text6;
						array4[1] = item.name;
						global::System.Text.StringBuilder stringBuilder6 = StaticStringBuilder.Append(array4);
					}
				}
				else
				{
					object[] array5 = new object[1];
					string text7;
					if ("No problem." != null)
					{
						if (!("No problem." is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						text7 = "No problem.";
					}
					else
					{
						text7 = null;
					}
					array5[0] = text7;
					global::System.Text.StringBuilder stringBuilder7 = StaticStringBuilder.Append(array5);
				}
				global::System.Text.StringBuilder stringBuilder8 = StaticStringBuilder.AppendLine();
				array = new object[2];
				string text8;
				if ("Collider : " != null)
				{
					if (!("Collider : " is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text8 = "Collider : ";
				}
				else
				{
					text8 = null;
				}
				array[0] = text8;
				object obj9 = Runtime.GetColliderCount();
				if (obj9 != null)
				{
					if (!(obj9 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[1] = obj9;
				}
				else
				{
					array[1] = obj9;
				}
			}
			global::System.Text.StringBuilder stringBuilder9 = StaticStringBuilder.Append(array);
			return StaticStringBuilder.ToString();
		}

		public override global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject> GetAllShareDataObject()
		{
			return base.GetAllShareDataObject();
		}

		public override ShareDataObject DuplicateShareDataObject(ShareDataObject source)
		{
			return null;
		}
	}
}
