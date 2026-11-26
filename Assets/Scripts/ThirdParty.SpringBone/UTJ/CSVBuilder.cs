using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace UTJ
{
	public class CSVBuilder
	{
		private global::System.Text.StringBuilder builder;

		private char separatorCharacter;

		private string currentSeparator;

		public CSVBuilder(char newSeparatorCharacter = ',')
		{
			builder = new global::System.Text.StringBuilder();
			separatorCharacter = newSeparatorCharacter;
			currentSeparator = "";
		}

		public void Append(string item)
		{
			global::System.Text.StringBuilder stringBuilder = builder.Append(currentSeparator);
			global::System.Text.StringBuilder stringBuilder2 = builder.Append(CSVUtilities.BuildCSVItem((item != null) ? item : ""));
			currentSeparator = separatorCharacter.ToString();
		}

		public void Append(global::UnityEngine.GameObject gameObject)
		{
			if (gameObject == null)
			{
				return;
			}
			Append(gameObject.name);
			global::UnityEngine.Component[] components = gameObject.GetComponents<global::UnityEngine.Component>();
			Append(components.Length.ToString());
			if (components.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Component component = components[(nint)num];
				Append(component.GetType().ToString());
				Append(component);
				if (num2 + 1 >= components.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Append(object item)
		{
			if (item == null)
			{
				return;
			}
			global::System.Type type = item.GetType();
			if (type == typeof(global::UnityEngine.Transform))
			{
				Append(item as global::UnityEngine.Transform);
			}
			else if (!type.IsPrimitive)
			{
				if (type.IsEnum)
				{
					InternalAppend(type, item);
					return;
				}
				global::System.Reflection.FieldInfo[] fields = type.GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
				if (fields.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::System.Reflection.FieldInfo fieldInfo = fields[(nint)num];
					InternalAppend(fieldInfo.FieldType, fieldInfo.GetValue(item));
					if (num2 + 1 >= fields.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				InternalAppend(type, item);
			}
		}

		public void Append(global::UnityEngine.Vector3 vector)
		{
			Append(vector.x);
			Append(vector.y);
			Append(vector.z);
		}

		public void Append(global::UnityEngine.Transform transform)
		{
			if (!(transform == null))
			{
				Append((!(transform.parent != null)) ? "" : transform.parent.name);
				Append(transform.localPosition);
				global::UnityEngine.Vector3 vector = transform.localRotation.eulerAngles;
				Append(vector);
				Append(transform.localScale);
			}
		}

		public void Append(global::System.Collections.Generic.IEnumerable<string> list)
		{
			foreach (string item in list)
			{
				Append(item);
			}
		}

		public void AppendLine()
		{
			global::System.Text.StringBuilder stringBuilder = builder.AppendLine();
			currentSeparator = "";
		}

		public void AppendLine(string item)
		{
			Append(item);
			AppendLine();
		}

		public void AppendLine(global::System.Collections.Generic.IEnumerable<string> list)
		{
			Append(list);
			AppendLine();
		}

		public override string ToString()
		{
			return builder.ToString();
		}

		private void InternalAppend(global::System.Type itemType, object item)
		{
			if (!itemType.IsPrimitive)
			{
				if (itemType.IsEnum)
				{
					Append(item.ToString());
					return;
				}
				if (itemType == typeof(string))
				{
					Append(item.ToString());
					return;
				}
				if (itemType.IsSubclassOf(typeof(UnityEngine.Object)))
				{
					UnityEngine.Object obj = ((item == null) ? null : (item as UnityEngine.Object));
					if (obj != null)
					{
						Append(obj.name);
					}
					else
					{
						Append("");
					}
					return;
				}
				if (itemType.IsArray)
				{
					if (item != null)
					{
						if (!(item is global::System.Array))
						{
							Append("0");
							return;
						}
						global::System.Array array = item as global::System.Array;
						if (itemType.GetArrayRank() < 2)
						{
							global::System.Collections.Generic.List<object> list = new global::System.Collections.Generic.List<object>();
							foreach (object item2 in array)
							{
								if (item2 != null)
								{
									list.Add(item2);
								}
							}
							Append(list.Count.ToString());
							using global::System.Collections.Generic.List<object>.Enumerator enumerator2 = list.GetEnumerator();
							while (enumerator2.MoveNext())
							{
								InternalAppend(item: enumerator2.Current, itemType: itemType.GetElementType());
							}
							return;
						}
						Append("0");
					}
					else
					{
						Append("0");
					}
					return;
				}
				global::System.Reflection.FieldInfo[] fields = itemType.GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
				if (fields.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::System.Reflection.FieldInfo fieldInfo = fields[(nint)num];
					InternalAppend(fieldInfo.FieldType, fieldInfo.GetValue(item));
					if (num2 + 1 >= fields.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			else
			{
				Append(item.ToString());
			}
		}
	}
}
