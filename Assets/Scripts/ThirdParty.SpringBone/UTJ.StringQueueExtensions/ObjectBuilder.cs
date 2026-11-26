using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace UTJ.StringQueueExtensions
{
	public static class ObjectBuilder
	{
		public static float DequeueFloat(this global::System.Collections.Generic.Queue<string> queue)
		{
			return float.Parse(queue.Dequeue());
		}

		public static int DequeueInt(this global::System.Collections.Generic.Queue<string> queue)
		{
			return int.Parse(queue.Dequeue());
		}

		public static global::UnityEngine.Vector3 DequeueVector3(this global::System.Collections.Generic.Queue<string> queue)
		{
			float x = float.Parse(queue.Dequeue());
			float y = float.Parse(queue.Dequeue());
			float z = float.Parse(queue.Dequeue());
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public static global::UnityEngine.Transform DequeueTransform(this global::System.Collections.Generic.Queue<string> queue, global::UnityEngine.GameObject gameObject)
		{
			string parentName = queue.Dequeue();
			global::UnityEngine.Transform transform;
			if (parentName.Length >= 1)
			{
				global::UnityEngine.Transform[] children = gameObject.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true);
				transform = (from item in UnityEngine.Object.FindObjectsOfType<global::UnityEngine.Transform>()
					where item.name == parentName && !children.Contains(item)
					select item).FirstOrDefault();
				if (transform == null)
				{
					global::UnityEngine.Debug.LogError("Valid parent not found: " + parentName);
				}
			}
			else
			{
				transform = null;
			}
			gameObject.transform.parent = transform;
			global::UnityEngine.Vector3 localPosition = queue.DequeueVector3();
			global::UnityEngine.Vector3 vector = queue.DequeueVector3();
			global::UnityEngine.Vector3 localScale = queue.DequeueVector3();
			gameObject.transform.localRotation = global::UnityEngine.Quaternion.Euler(vector.x, vector.y, vector.z);
			gameObject.transform.localScale = localScale;
			gameObject.transform.localPosition = localPosition;
			return gameObject.transform;
		}

		public static bool DequeueComponent(this global::System.Collections.Generic.Queue<string> queue, global::UnityEngine.Component component, global::UnityEngine.GameObject rootObject = null, global::System.Collections.Generic.IEnumerable<global::UTJ.TypedStringToValueMap> valueMaps = null)
		{
			global::System.Type type = component.GetType();
			try
			{
				queue.DequeueFields(type, component, rootObject, valueMaps);
			}
			catch (global::System.Exception ex)
			{
				string text;
				string text2;
				string text3;
				if (ex is global::System.InvalidOperationException)
				{
					text = type.ToString();
					text2 = ex.ToString();
					text3 = ":\nInsufficient data in source fields\n\n";
				}
				else
				{
					text = type.ToString();
					text2 = ex.ToString();
					text3 = "\n\n";
				}
				global::UnityEngine.Debug.LogError("Error dequeueing fields for " + text + text3 + text2);
				return false;
			}
			return true;
		}

		public static void DequeueFields(this global::System.Collections.Generic.Queue<string> queue, global::System.Type classType, object item, global::UnityEngine.GameObject rootObject = null, global::System.Collections.Generic.IEnumerable<global::UTJ.TypedStringToValueMap> valueMaps = null)
		{
			global::System.Reflection.FieldInfo[] fields = classType.GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
			if (fields.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::System.Reflection.FieldInfo fieldInfo = fields[(nint)num];
				fieldInfo.SetValue(item, queue.GetValueByType(fieldInfo.FieldType, rootObject, valueMaps));
				if (num2 + 1 >= fields.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public static void DequeueFields<T>(this global::System.Collections.Generic.Queue<string> queue, T item, string firstOptionalField = null) where T : class
		{
			queue.DequeueFields(typeof(T), item, firstOptionalField);
		}

		public static void DequeueFields(this global::System.Collections.Generic.Queue<string> queue, global::System.Type classType, object item, string firstOptionalField = null)
		{
			global::System.Reflection.FieldInfo[] fields = classType.GetFields(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
			int num = fields.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				int count = queue.Count;
				global::System.Reflection.FieldInfo fieldInfo = fields[(nint)num3];
				if (count == 0 && !string.IsNullOrEmpty(firstOptionalField) && fieldInfo.Name == firstOptionalField)
				{
					break;
				}
				fieldInfo.SetValue(item, queue.GetValueByType(fieldInfo.FieldType, null, null));
				num = fields.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		public static T DequeueObject<T>(this global::System.Collections.Generic.Queue<string> queue, string firstOptionalField = null) where T : class, new()
		{
			T val = new T();
			queue.DequeueFields(typeof(T), val, firstOptionalField);
			return val;
		}

		public static object DequeueObject(this global::System.Collections.Generic.Queue<string> queue, global::System.Type type, string firstOptionalField = null)
		{
			object obj = global::System.Activator.CreateInstance(type);
			queue.DequeueFields(type, obj, firstOptionalField);
			return obj;
		}

		private static object ParsePrimitiveType(global::System.Type type, string valueSource)
		{
			global::System.Reflection.MethodInfo methodInfo = (from method in type.GetMethods()
				where method.Name == "Parse" && method.IsStatic && method.GetParameters().Length == 1
				select method).FirstOrDefault();
			if (methodInfo != null)
			{
				object[] array = new object[1];
				if (valueSource != null)
				{
					array[0] = valueSource;
					return methodInfo.Invoke(null, array);
				}
				array[0] = valueSource;
				return methodInfo.Invoke(null, array);
			}
			global::UnityEngine.Debug.LogError("Parse not found: " + type.ToString());
			return null;
		}

		private static object ParseEnum(global::System.Type type, string valueSource)
		{
			object obj;
			try
			{
				obj = global::System.Enum.Parse(type, valueSource, ignoreCase: true);
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError("Enum value not found: " + type.ToString() + " : " + valueSource + "\n\n" + ex.ToString());
				return global::System.Enum.GetValues(type).GetValue(0);
			}
			if (obj == null)
			{
				return global::System.Enum.GetValues(type).GetValue(0);
			}
			return obj;
		}

		private static object GetValueByType(this global::System.Collections.Generic.Queue<string> queue, global::System.Type type, global::UnityEngine.GameObject rootObject, global::System.Collections.Generic.IEnumerable<global::UTJ.TypedStringToValueMap> valueMaps)
		{
			if (valueMaps != null)
			{
				global::UTJ.TypedStringToValueMap typedStringToValueMap = valueMaps.Where((global::UTJ.TypedStringToValueMap map) => map.Type == type).FirstOrDefault();
				if (typedStringToValueMap != null)
				{
					return typedStringToValueMap[queue.Dequeue()];
				}
			}
			bool isPrimitive = type.IsPrimitive;
			global::System.Type type2 = type;
			if (isPrimitive)
			{
				return ParsePrimitiveType(type2, queue.Dequeue());
			}
			bool isEnum = type2.IsEnum;
			global::System.Type type3 = type;
			if (isEnum)
			{
				return ParseEnum(type3, queue.Dequeue());
			}
			if (type3 == typeof(string))
			{
				return queue.Dequeue();
			}
			if (type == typeof(global::UnityEngine.GameObject))
			{
				global::UnityEngine.Component component = FindComponent(typeof(global::UnityEngine.Transform), rootObject, queue.Dequeue());
				if (!(component != null))
				{
					return null;
				}
				return component.gameObject;
			}
			bool flag = type.IsSubclassOf(typeof(global::UnityEngine.Component));
			global::System.Type type4 = type;
			if (flag)
			{
				return FindComponent(type4, rootObject, queue.Dequeue());
			}
			bool isArray = type4.IsArray;
			global::System.Type type5 = type;
			if (isArray)
			{
				return queue.BuildArray(type5.GetElementType(), rootObject, valueMaps);
			}
			object obj = global::System.Activator.CreateInstance(type5);
			queue.DequeueFields(type, obj, rootObject, valueMaps);
			return obj;
		}

		private static global::System.Array BuildArray(this global::System.Collections.Generic.Queue<string> queue, global::System.Type elementType, global::UnityEngine.GameObject rootObject, global::System.Collections.Generic.IEnumerable<global::UTJ.TypedStringToValueMap> valueMaps)
		{
			int num = int.Parse(queue.Dequeue());
			global::System.Array array = global::System.Array.CreateInstance(elementType, num);
			if (num >= 1)
			{
				int num2 = 0;
				while (true)
				{
					array.SetValue(queue.GetValueByType(elementType, rootObject, valueMaps), num2);
					if (num == num2 + 1)
					{
						break;
					}
					num2++;
				}
				return array;
			}
			return array;
		}

		private static global::UnityEngine.Component FindComponent(global::System.Type type, global::UnityEngine.GameObject root, string objectName)
		{
			global::UnityEngine.Component component = ((!(root == null)) ? root.GetComponentsInChildren(type, includeInactive: true) : (from item in UnityEngine.Object.FindObjectsOfType(type)
				select (item is not null) ? ((!(item is global::UnityEngine.Component)) ? null : (item as global::UnityEngine.Component)) : null into item
				where item != null
				select item)).FirstOrDefault((global::UnityEngine.Component child) => child.name == objectName);
			if (component == null)
			{
				global::UnityEngine.Debug.LogError("Component not found: " + objectName + "  Type: " + type.ToString());
			}
			return component;
		}
	}
}
