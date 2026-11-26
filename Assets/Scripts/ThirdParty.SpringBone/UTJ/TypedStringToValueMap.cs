using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UTJ
{
	public class TypedStringToValueMap
	{
		private global::System.Collections.Generic.Dictionary<string, object> map;

		public global::System.Type Type { get; private set; }

		public object DefaultValue { get; private set; }

		public object this[string key]
		{
			get
			{
				object result;
				if (map.TryGetValue(key, out var value))
				{
					result = value;
				}
				else
				{
					result = DefaultValue;
					global::UnityEngine.Debug.LogError("Value not found: " + key);
				}
				return result;
			}
		}

		public TypedStringToValueMap(global::System.Type inputType, global::System.Collections.Generic.Dictionary<string, object> inputMap, object inputDefaultValue)
		{
			Type = inputType;
			map = inputMap;
			DefaultValue = inputDefaultValue;
		}

		public static TypedStringToValueMap Create<T>(global::System.Collections.Generic.Dictionary<string, T> inputMap, T inputDefaultValue)
		{
			return new TypedStringToValueMap(inputMap: ((global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, T>>)inputMap).ToDictionary((global::System.Func<global::System.Collections.Generic.KeyValuePair<string, T>, string>)((global::System.Collections.Generic.KeyValuePair<string, T> item) => item.Key), (global::System.Func<global::System.Collections.Generic.KeyValuePair<string, T>, object>)((global::System.Collections.Generic.KeyValuePair<string, T> item) => item.Value)), inputType: typeof(T), inputDefaultValue: inputDefaultValue);
		}

		public static TypedStringToValueMap Create<T>(global::System.Collections.Generic.Dictionary<string, T> inputMap)
		{
			T val = default;
			return new TypedStringToValueMap(inputMap: ((global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, T>>)inputMap).ToDictionary((global::System.Func<global::System.Collections.Generic.KeyValuePair<string, T>, string>)((global::System.Collections.Generic.KeyValuePair<string, T> item) => item.Key), (global::System.Func<global::System.Collections.Generic.KeyValuePair<string, T>, object>)((global::System.Collections.Generic.KeyValuePair<string, T> item) => item.Value)), inputType: typeof(T), inputDefaultValue: default(T));
		}

		public string GetKey(object value)
		{
			string text = (from item in map
				where value == item.Value
				select item.Key).FirstOrDefault();
			return (text != null) ? text : "";
		}
	}
}
