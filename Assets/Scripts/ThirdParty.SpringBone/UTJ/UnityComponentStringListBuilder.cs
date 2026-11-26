using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace UTJ
{
	public static class UnityComponentStringListBuilder
	{
		public static void BuildBuilderStringList(object sourceObject, global::System.Collections.Generic.List<string> outputStrings, global::System.Collections.Generic.IEnumerable<global::UTJ.TypedStringToValueMap> valueMaps = null)
		{
			global::System.Type type = sourceObject.GetType();
			if (type.IsSubclassOf(typeof(global::UnityEngine.Component)))
			{
				ConvertFieldsToStrings(sourceObject, type, valueMaps, outputStrings);
			}
			else
			{
				ConvertObjectToStrings(sourceObject, type, valueMaps, outputStrings);
			}
		}

		public static global::System.Collections.Generic.IEnumerable<string> BuildBuilderStringList(object sourceObject, global::System.Collections.Generic.IEnumerable<global::UTJ.TypedStringToValueMap> valueMaps = null)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			BuildBuilderStringList(sourceObject, list, valueMaps);
			return list;
		}

		public static global::System.Collections.Generic.IEnumerable<string> BuildBuilderStringList(object sourceObject, TypedStringToValueMap valueMap)
		{
			TypedStringToValueMap[] array = new TypedStringToValueMap[1];
			if (valueMap != null)
			{
				array[0] = valueMap;
				return BuildBuilderStringList(sourceObject, array);
			}
			array[0] = valueMap;
			return BuildBuilderStringList(sourceObject, array);
		}

		private static void ConvertFieldsToStrings(object sourceObject, global::System.Type type, global::System.Collections.Generic.IEnumerable<global::UTJ.TypedStringToValueMap> valueMaps, global::System.Collections.Generic.List<string> outputStrings)
		{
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
				ConvertObjectToStrings(fieldInfo.GetValue(sourceObject), fieldInfo.FieldType, valueMaps, outputStrings);
				if (num2 + 1 >= fields.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private static void ConvertObjectToStrings(object sourceObject, global::System.Type type, global::System.Collections.Generic.IEnumerable<global::UTJ.TypedStringToValueMap> valueMaps, global::System.Collections.Generic.List<string> outputStrings)
		{
			if (valueMaps != null)
			{
				TypedStringToValueMap typedStringToValueMap = valueMaps.Where((TypedStringToValueMap map) => map.Type == type).FirstOrDefault();
				if (typedStringToValueMap != null)
				{
					outputStrings.Add(typedStringToValueMap.GetKey(sourceObject));
					return;
				}
			}
			if (type.IsArray)
			{
				if (sourceObject != null)
				{
					global::System.Reflection.MethodInfo[] methods = type.GetMethods(global::System.Reflection.BindingFlags.Instance | global::System.Reflection.BindingFlags.Public);
					object obj = methods.Where((global::System.Reflection.MethodInfo method) => method.Name == "GetLength").First().Invoke(sourceObject, new object[1] { 0 });
					if (obj == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num = (int)obj;
					global::System.Reflection.MethodInfo methodInfo = methods.Where((global::System.Reflection.MethodInfo method) => method.Name == "GetValue" && method.GetParameters().Count() == 1 && method.GetParameters()[0].ParameterType == typeof(int)).First();
					global::System.Collections.Generic.List<object> list = new global::System.Collections.Generic.List<object>(num);
					if (num >= 1)
					{
						int num2 = 0;
						while (true)
						{
							object obj2 = methodInfo.Invoke(sourceObject, new object[1] { num2 });
							if (obj2 != null)
							{
								list.Add(obj2);
							}
							if (num == num2 + 1)
							{
								break;
							}
							num2++;
						}
					}
					outputStrings.Add(list.Count.ToString());
					global::System.Type elementType = type.GetElementType();
					{
						foreach (object item in list)
						{
							ConvertObjectToStrings(item, elementType, valueMaps, outputStrings);
						}
						return;
					}
				}
				outputStrings.Add(0.ToString());
			}
			else if (sourceObject != null)
			{
				if (!type.IsPrimitive)
				{
					if (!type.IsEnum)
					{
						if (type == typeof(string))
						{
							if (outputStrings == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (!(sourceObject is string))
							{
								throw new global::System.InvalidCastException();
							}
							outputStrings.Add(sourceObject as string);
							return;
						}
						UnityEngine.Object obj3;
						if (type == typeof(global::UnityEngine.GameObject))
						{
							obj3 = sourceObject as global::UnityEngine.GameObject;
						}
						else
						{
							if (!type.IsSubclassOf(typeof(global::UnityEngine.Component)))
							{
								ConvertFieldsToStrings(sourceObject, type, valueMaps, outputStrings);
								return;
							}
							obj3 = sourceObject as global::UnityEngine.Component;
						}
						outputStrings.Add((!(obj3 != null)) ? "" : obj3.name);
					}
					else
					{
						outputStrings.Add(sourceObject.ToString());
					}
				}
				else
				{
					outputStrings.Add(sourceObject.ToString());
				}
			}
			else
			{
				outputStrings.Add("");
			}
		}
	}
}
