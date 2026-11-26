using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UTJ.StringQueueExtensions;
using UnityEngine;

namespace UTJ
{
	public class SpringSetupComponentDefiners
	{
		public class ComponentDefiner
		{
			protected global::System.Type componentType;

			public ComponentDefiner(global::System.Type newType)
			{
				componentType = newType;
			}

			public bool TryToAppendDefinition(global::System.Text.StringBuilder builder, global::UnityEngine.GameObject rootObject)
			{
				global::UnityEngine.Component component = rootObject.GetComponent(componentType);
				bool flag = component != null;
				if (flag)
				{
					AppendDefinition(builder, component);
				}
				return flag;
			}

			public void AppendDefinition(global::System.Text.StringBuilder builder, global::UnityEngine.Component component)
			{
				AppendRecordItem(builder, GetTypeToken());
				AppendProperties(builder, component);
			}

			public global::UnityEngine.Component BuildFromDefinition(global::UnityEngine.GameObject owner, global::System.Collections.Generic.Queue<string> definitionItems)
			{
				if (!(definitionItems.Peek() != GetTypeToken()))
				{
					string text = definitionItems.Dequeue();
					try
					{
						global::UnityEngine.Component component = InternalBuildFromDefinition(owner, definitionItems);
					}
					catch (global::System.Exception ex)
					{
						global::UnityEngine.Debug.LogError(GetTypeToken() + " 読み込みエラー\n\n" + ex.ToString());
					}
				}
				return null;
			}

			protected virtual string GetTypeToken()
			{
				return componentType.ToString();
			}

			protected virtual void AppendProperties(global::System.Text.StringBuilder builder, global::UnityEngine.Component component)
			{
				global::System.Text.StringBuilder stringBuilder = builder.Append(string.Join(",", UnityComponentStringListBuilder.BuildBuilderStringList(component).ToArray()));
				builder.Append(",");
			}

			protected static void AppendRecordItem<T>(global::System.Text.StringBuilder builder, T item, char separator = ',')
			{
				global::System.Text.StringBuilder stringBuilder = builder.Append(item);
				builder.Append(separator);
			}

			protected static string GetComponentName(global::UnityEngine.Component component)
			{
				if (component != null)
				{
					return component.name;
				}
				return "";
			}

			protected virtual global::UnityEngine.Component InternalBuildFromDefinition(global::UnityEngine.GameObject owner, global::System.Collections.Generic.Queue<string> definitionItems)
			{
				global::UnityEngine.Component[] components = owner.GetComponents(componentType);
				global::UnityEngine.Component component = owner.AddComponent(componentType);
				if (definitionItems.DequeueComponent(component, owner.transform.root.gameObject))
				{
					if (components.Length >= 1)
					{
						long num = 0L;
						while (true)
						{
							UnityEngine.Object.DestroyImmediate(components[(nint)num]);
							if (num + 1L >= components.Length)
							{
								break;
							}
							num++;
						}
					}
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(component);
					component = null;
				}
				return component;
			}
		}

		public static global::System.Collections.Generic.IEnumerable<global::UTJ.SpringSetupComponentDefiners.ComponentDefiner> GetComponentDefiners()
		{
			return new ComponentDefiner[1]
			{
				new ComponentDefiner(typeof(HighLeg))
			};
		}
	}
}
