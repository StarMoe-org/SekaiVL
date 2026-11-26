using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;

namespace Sekai.Extensions
{
	public static class ComponentExtensions
	{
		public static T CopyTo<T>(this T self, global::UnityEngine.GameObject target) where T : global::UnityEngine.Component
		{
			global::System.Type type = self.GetType();
			T componentOrAdd = target.GetComponentOrAdd<T>(type);
			global::System.Reflection.FieldInfo[] fields = type.GetFields();
			if (fields.Length >= 1)
			{
				for (int i = 0; i < fields.Length; i++)
				{
					global::System.Reflection.FieldInfo fieldInfo = fields[i];
					if (!fieldInfo.IsStatic)
					{
						fieldInfo.SetValue(componentOrAdd, fieldInfo.GetValue(self));
					}
				}
			}
			bool flag = true;
			if (self is global::UnityEngine.UI.Image image && image != null && image.sprite != null && image.sprite.texture != null)
			{
				flag = global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsCrunchFormat(image.sprite.texture.format) && image.sprite.texture.isReadable;
			}
			global::System.Reflection.PropertyInfo[] properties = type.GetProperties();
			for (int i = 0; i < properties.Length; i++)
			{
				global::System.Reflection.PropertyInfo propertyInfo = properties[i];
				if (propertyInfo.CanWrite && propertyInfo.CanRead && propertyInfo.Name != "name" && (flag || propertyInfo.Name != "alphaHitTestMinimumThreshold") && propertyInfo.Name != "eventAlphaThreshold")
				{
					try
					{
						propertyInfo.SetValue(componentOrAdd, propertyInfo.GetValue(self, null), null);
					}
					catch (global::System.Exception)
					{
					}
				}
			}
			return componentOrAdd;
		}

		public static T CopyFrom<T>(this T self, T other) where T : global::UnityEngine.Component
		{
			if (!(other == null))
			{
				if (self == null)
				{
					global::UnityEngine.Debug.LogError("self or other is null.");
					return null;
				}
				return other.CopyTo(self.gameObject);
			}
			global::UnityEngine.Debug.LogError("self or other is null.");
			return null;
		}

		public static T AddComponent<T>(this global::UnityEngine.GameObject self, T other) where T : global::UnityEngine.Component
		{
			T val = self.AddComponent<T>();
			if (val == null)
			{
				global::UnityEngine.Debug.LogError("failed add component.");
				return null;
			}
			return val.CopyFrom(other);
		}
	}
}
