using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UTJ.GameObjectExtensions;
using UnityEngine;

namespace UTJ
{
	public static class SpringColliderSerialization
	{
		public class ParsedColliderSetup
		{
			private global::System.Collections.Generic.IEnumerable<global::UTJ.SpringColliderSerialization.IColliderSerializer> colliderRecords;

			private global::System.Collections.Generic.IEnumerable<global::UTJ.SpringColliderSerialization.TransformSerializer> dynamicsNullRecords;

			private global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> componentRecords;

			public global::System.Collections.Generic.IEnumerable<global::UTJ.DynamicsSetup.ParseMessage> Errors { get; set; }

			public static ParsedColliderSetup ReadColliderSetupFromText(global::UnityEngine.GameObject colliderRoot, string recordText)
			{
				global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> list;
				global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> sectionRecords;
				global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> sectionRecords2;
				ParsedColliderSetup parsedColliderSetup;
				try
				{
					global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> sourceRecords = TextRecordParsing.ParseRecordsFromText(recordText);
					int versionFromSetupRecords = DynamicsSetup.GetVersionFromSetupRecords(sourceRecords, out var versionRecord);
					list = TextRecordParsing.GetSectionRecords(sourceRecords, "Colliders");
					if (versionRecord == null)
					{
						while (true)
						{
							if (list != null)
							{
								if (list.Count == 0)
								{
									list = null;
									continue;
								}
								break;
							}
							list = TextRecordParsing.GetSectionRecords(sourceRecords, null);
							break;
						}
					}
					sectionRecords = TextRecordParsing.GetSectionRecords(sourceRecords, "DynamicsNulls");
					sectionRecords2 = TextRecordParsing.GetSectionRecords(sourceRecords, "Components");
				}
				catch (global::System.Exception ex)
				{
					global::UnityEngine.Debug.LogError("SpringColliderSetup: 元のテキストデータを読み込めませんでした！\n\n" + ex.ToString());
					parsedColliderSetup = null;
					return parsedColliderSetup;
				}
				global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage> list2 = new global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage>();
				global::System.Collections.Generic.IEnumerable<global::UTJ.SpringColliderSerialization.IColliderSerializer> enumerable = SerializeColliderRecords(list, list2);
				global::System.Collections.Generic.IEnumerable<global::UTJ.SpringColliderSerialization.TransformSerializer> sourceRecords2 = SerializeTransformRecords(sectionRecords, list2);
				global::System.Collections.Generic.List<string> list3 = (from item in colliderRoot.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true)
					select item.name).ToList();
				global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.TransformSerializer> list4 = new global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.TransformSerializer>();
				bool flag = VerifyTransformRecords(sourceRecords2, list3, list4, list2);
				list3.AddRange(list4.Select((TransformSerializer item) => item.name));
				global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.IColliderSerializer> validRecords = new global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.IColliderSerializer>();
				bool flag2 = VerifyColliderRecords(enumerable, colliderRoot, list3, validRecords, list2);
				parsedColliderSetup = new ParsedColliderSetup();
				parsedColliderSetup.colliderRecords = validRecords;
				parsedColliderSetup.dynamicsNullRecords = list4;
				parsedColliderSetup.componentRecords = sectionRecords2;
				parsedColliderSetup.Errors = list2;
				return parsedColliderSetup;
			}

			public void BuildObjects(global::UnityEngine.GameObject colliderRoot)
			{
				SpringColliderSetup.DestroySpringColliders(colliderRoot);
				BuildDynamicsNulls(colliderRoot.BuildNameToComponentMap<global::UnityEngine.Transform>(includeInactive: true), dynamicsNullRecords);
				global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> objectMap = colliderRoot.BuildNameToComponentMap<global::UnityEngine.Transform>(includeInactive: true);
				foreach (IColliderSerializer colliderRecord in colliderRecords)
				{
					bool flag = BuildColliderFromRecord(objectMap, colliderRecord);
				}
				BuildComponents(colliderRoot.BuildNameToComponentMap<global::UnityEngine.Transform>(includeInactive: true), componentRecords);
			}

			public global::System.Collections.Generic.IEnumerable<string> GetColliderNames()
			{
				return colliderRecords.Select((IColliderSerializer item) => item.GetBaseInfo().transform.name);
			}
		}

		internal class TransformSerializer
		{
			public string name;

			public string parentName;

			public global::UnityEngine.Vector3 position;

			public global::UnityEngine.Vector3 eulerAngles;

			public global::UnityEngine.Vector3 scale;
		}

		internal class ColliderSerializerBaseInfo
		{
			public TransformSerializer transform;

			public string colliderType;
		}

		internal interface IColliderSerializer
		{
			ColliderSerializerBaseInfo GetBaseInfo();

			global::UnityEngine.Component BuildColliderComponent(global::UnityEngine.GameObject gameObject);

			string GetLinkedRendererName();
		}

		internal class SphereColliderSerializer : IColliderSerializer
		{
			public ColliderSerializerBaseInfo baseInfo;

			public float radius;

			public string linkedRenderer;

			public ColliderSerializerBaseInfo GetBaseInfo()
			{
				return baseInfo;
			}

			public global::UnityEngine.Component BuildColliderComponent(global::UnityEngine.GameObject gameObject)
			{
				SpringSphereCollider springSphereCollider = gameObject.AddComponent<SpringSphereCollider>();
				springSphereCollider.radius = radius;
				if (!string.IsNullOrEmpty(linkedRenderer))
				{
					springSphereCollider.linkedRenderer = TryToFindComponent<global::UnityEngine.Renderer>(gameObject, linkedRenderer);
				}
				return springSphereCollider;
			}

			public string GetLinkedRendererName()
			{
				return linkedRenderer;
			}
		}

		internal class CapsuleColliderSerializer : IColliderSerializer
		{
			public ColliderSerializerBaseInfo baseInfo;

			public float radius;

			public float height;

			public string linkedRenderer;

			public ColliderSerializerBaseInfo GetBaseInfo()
			{
				return baseInfo;
			}

			public global::UnityEngine.Component BuildColliderComponent(global::UnityEngine.GameObject gameObject)
			{
				SpringCapsuleCollider springCapsuleCollider = gameObject.AddComponent<SpringCapsuleCollider>();
				float num = radius;
				float num2 = height;
				springCapsuleCollider.radius = num;
				springCapsuleCollider.height = num2;
				if (!string.IsNullOrEmpty(linkedRenderer))
				{
					springCapsuleCollider.linkedRenderer = TryToFindComponent<global::UnityEngine.Renderer>(gameObject, linkedRenderer);
				}
				return springCapsuleCollider;
			}

			public string GetLinkedRendererName()
			{
				return linkedRenderer;
			}
		}

		internal class PanelColliderSerializer : IColliderSerializer
		{
			public ColliderSerializerBaseInfo baseInfo;

			public float width;

			public float height;

			public string linkedRenderer;

			public ColliderSerializerBaseInfo GetBaseInfo()
			{
				return baseInfo;
			}

			public global::UnityEngine.Component BuildColliderComponent(global::UnityEngine.GameObject gameObject)
			{
				SpringPanelCollider springPanelCollider = gameObject.AddComponent<SpringPanelCollider>();
				float num = width;
				float num2 = height;
				springPanelCollider.width = num;
				springPanelCollider.height = num2;
				if (!string.IsNullOrEmpty(linkedRenderer))
				{
					springPanelCollider.linkedRenderer = TryToFindComponent<global::UnityEngine.Renderer>(gameObject, linkedRenderer);
				}
				return springPanelCollider;
			}

			public string GetLinkedRendererName()
			{
				return linkedRenderer;
			}
		}

		private const string SphereColliderToken = "sp";

		private const string CapsuleColliderToken = "cp";

		private const string PanelColliderToken = "pa";

		public static string BuildCollisionSetupString(global::UnityEngine.GameObject colliderRoot)
		{
			CSVBuilder cSVBuilder = new CSVBuilder();
			AppendColliders(cSVBuilder, colliderRoot);
			AppendDynamicsNulls(cSVBuilder, colliderRoot);
			return cSVBuilder.ToString() + BuildComponentDefinitionString(colliderRoot);
		}

		private static void AppendColliders(CSVBuilder builder, global::UnityEngine.GameObject colliderRoot)
		{
			global::System.Collections.Generic.IEnumerable<global::UTJ.SpringColliderSerialization.SphereColliderSerializer> enumerable = from item in colliderRoot.GetComponentsInChildren<SpringSphereCollider>(includeInactive: true)
				select SphereColliderToSerializer(item);
			global::System.Collections.Generic.IEnumerable<global::UTJ.SpringColliderSerialization.CapsuleColliderSerializer> enumerable2 = from item in colliderRoot.GetComponentsInChildren<SpringCapsuleCollider>(includeInactive: true)
				select CapsuleColliderToSerializer(item);
			global::System.Collections.Generic.IEnumerable<global::UTJ.SpringColliderSerialization.PanelColliderSerializer> enumerable3 = from item in colliderRoot.GetComponentsInChildren<SpringPanelCollider>(includeInactive: true)
				select PanelColliderToSerializer(item);
			if (!enumerable.Any() && !enumerable2.Any() && !enumerable3.Any())
			{
				return;
			}
			string[][] array = new string[4][]
			{
				new string[13]
				{
					"// ColliderName", "ParentName", "pos x", "y", "z", "rot x", "y", "z", "scale x", "y",
					"z", "ColliderType", "Parameters"
				},
				new string[14]
				{
					"//", "", "", "", "", "", "", "", "", "",
					"", "Sp (Sphere)", "radius", "linkedRenderer"
				},
				new string[15]
				{
					"//", "", "", "", "", "", "", "", "", "",
					"", "Cp (Capsule)", "radius", "height", "linkedRenderer"
				},
				new string[15]
				{
					"//", "", "", "", "", "", "", "", "", "",
					"", "Pa (Panel)", "width", "height", "linkedRenderer"
				}
			};
			builder.AppendLine();
			builder.Append("[Colliders]");
			builder.AppendLine();
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					builder.Append(array[(nint)num]);
					builder.AppendLine();
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
			}
			foreach (SphereColliderSerializer itemLocal2 in enumerable)
			{
				builder.Append(itemLocal2);
				builder.AppendLine();
			}
			foreach (CapsuleColliderSerializer item2 in enumerable2)
			{
				builder.Append(item2);
				builder.AppendLine();
			}
			foreach (PanelColliderSerializer item3 in enumerable3)
			{
				builder.Append(item3);
				builder.AppendLine();
			}
		}

		private static string GetComponentName(global::UnityEngine.Component component)
		{
			if (component != null)
			{
				return component.name;
			}
			return "";
		}

		private static TransformSerializer TransformToSerializer(global::UnityEngine.Transform sourceTransform)
		{
			TransformSerializer transformSerializer = new TransformSerializer();
			transformSerializer.name = sourceTransform.name;
			transformSerializer.parentName = GetComponentName(sourceTransform.parent);
			transformSerializer.position = sourceTransform.localPosition;
			transformSerializer.eulerAngles = sourceTransform.localEulerAngles;
			transformSerializer.scale = sourceTransform.localScale;
			return transformSerializer;
		}

		private static ColliderSerializerBaseInfo TransformToColliderSerializerBaseInfo(global::UnityEngine.Transform sourceTransform, string colliderType)
		{
			ColliderSerializerBaseInfo colliderSerializerBaseInfo = new ColliderSerializerBaseInfo();
			colliderSerializerBaseInfo.transform = TransformToSerializer(sourceTransform);
			colliderSerializerBaseInfo.colliderType = colliderType;
			return colliderSerializerBaseInfo;
		}

		private static SphereColliderSerializer SphereColliderToSerializer(SpringSphereCollider sourceCollider)
		{
			SphereColliderSerializer sphereColliderSerializer = new SphereColliderSerializer();
			sphereColliderSerializer.baseInfo = TransformToColliderSerializerBaseInfo(sourceCollider.transform, "sp");
			sphereColliderSerializer.radius = sourceCollider.radius;
			sphereColliderSerializer.linkedRenderer = GetComponentName(sourceCollider.linkedRenderer);
			return sphereColliderSerializer;
		}

		private static CapsuleColliderSerializer CapsuleColliderToSerializer(SpringCapsuleCollider sourceCollider)
		{
			CapsuleColliderSerializer capsuleColliderSerializer = new CapsuleColliderSerializer();
			capsuleColliderSerializer.baseInfo = TransformToColliderSerializerBaseInfo(sourceCollider.transform, "cp");
			float radius = sourceCollider.radius;
			float height = sourceCollider.height;
			capsuleColliderSerializer.radius = radius;
			capsuleColliderSerializer.height = height;
			capsuleColliderSerializer.linkedRenderer = GetComponentName(sourceCollider.linkedRenderer);
			return capsuleColliderSerializer;
		}

		private static PanelColliderSerializer PanelColliderToSerializer(SpringPanelCollider sourceCollider)
		{
			PanelColliderSerializer panelColliderSerializer = new PanelColliderSerializer();
			panelColliderSerializer.baseInfo = TransformToColliderSerializerBaseInfo(sourceCollider.transform, "pa");
			float width = sourceCollider.width;
			float height = sourceCollider.height;
			panelColliderSerializer.width = width;
			panelColliderSerializer.height = height;
			panelColliderSerializer.linkedRenderer = GetComponentName(sourceCollider.linkedRenderer);
			return panelColliderSerializer;
		}

		private static void AppendDynamicsNulls(CSVBuilder builder, global::UnityEngine.GameObject rootObject)
		{
			global::System.Collections.Generic.IEnumerable<global::UTJ.SpringColliderSerialization.TransformSerializer> enumerable = from item in rootObject.GetComponentsInChildren<DynamicsNull>(includeInactive: true)
				select TransformToSerializer(item.transform);
			if (!enumerable.Any())
			{
				return;
			}
			builder.AppendLine();
			builder.Append("[DynamicsNulls]");
			builder.AppendLine();
			foreach (TransformSerializer itemLocal2 in enumerable)
			{
				builder.Append(itemLocal2);
				builder.AppendLine();
			}
		}

		private static string BuildComponentDefinitionString(global::UnityEngine.GameObject colliderRoot)
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append("\n");
			global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append("[Components]");
			global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append("\n");
			global::System.Collections.Generic.IEnumerable<global::UTJ.SpringSetupComponentDefiners.ComponentDefiner> componentDefiners = SpringSetupComponentDefiners.GetComponentDefiners();
			global::UnityEngine.Transform[] componentsInChildren = colliderRoot.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true);
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				bool flag = false;
				bool flag2 = default;
				global::System.Exception ex2;
				while (true)
				{
					global::UnityEngine.Transform transform = componentsInChildren[(nint)num];
					global::System.Text.StringBuilder stringBuilder5 = new global::System.Text.StringBuilder();
					global::System.Collections.Generic.IEnumerator<global::UTJ.SpringSetupComponentDefiners.ComponentDefiner> enumerator = componentDefiners.GetEnumerator();
					bool flag3;
					try
					{
						flag2 = false;
						flag3 = false;
						while (true)
						{
							flag2 = flag3;
							if (!enumerator.MoveNext())
							{
								break;
							}
							flag2 = flag3;
							SpringSetupComponentDefiners.ComponentDefiner current = enumerator.Current;
							flag2 = false;
							flag2 = flag3;
							global::UnityEngine.GameObject gameObject = transform.gameObject;
							flag2 = flag3;
							flag2 = flag3;
							bool flag4 = current.TryToAppendDefinition(stringBuilder5, gameObject);
							flag3 = flag3 || flag4;
						}
					}
					catch (global::System.Exception ex)
					{
						ex2 = ex;
						if (enumerator == null)
						{
							goto IL_0216;
						}
						goto IL_0207;
					}
					if (enumerator != null)
					{
						ex2 = null;
						flag2 = flag3;
						goto IL_0207;
					}
					ex2 = null;
					flag2 = flag3;
					IL_0216:
					if (ex2 != null)
					{
						break;
					}
					if (flag2)
					{
						AppendRecordItem(stringBuilder, transform.name);
						AppendRecordItem(stringBuilder, stringBuilder5.ToString());
						global::System.Text.StringBuilder stringBuilder6 = stringBuilder.Append("\n");
						flag = true;
					}
					if (num + 1L < componentsInChildren.Length)
					{
						num++;
						continue;
					}
					if (!flag)
					{
						return "";
					}
					return stringBuilder.ToString();
					IL_0207:
					enumerator.Dispose();
					goto IL_0216;
				}
				throw ex2;
			}
			return "";
		}

		private static void AppendRecordItem<T>(global::System.Text.StringBuilder builder, T item, char separator = ',')
		{
			global::System.Text.StringBuilder stringBuilder = builder.Append(item);
			builder.Append(separator);
		}

		private static global::UnityEngine.Transform CreateNewGameObject(global::UnityEngine.Transform parent, string name)
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject(name);
			if (gameObject == null)
			{
				global::UnityEngine.Debug.LogError("新しいオブジェクトを作成できませんでした: " + name);
				return null;
			}
			gameObject.transform.parent = parent;
			return gameObject.transform;
		}

		private static global::UnityEngine.Transform GetChildByName(global::UnityEngine.Transform parent, string name)
		{
			return (from index in global::System.Linq.Enumerable.Range(0, parent.childCount)
				select parent.GetChild(index) into child
				where child.name == name
				select child).FirstOrDefault();
		}

		private static T TryToFindComponent<T>(global::UnityEngine.GameObject gameObject, string name) where T : global::UnityEngine.Component
		{
			if (name.Length >= 1)
			{
				return gameObject.transform.root.gameObject.FindChildComponentByName<T>(name);
			}
			return null;
		}

		private static global::System.Collections.Generic.IEnumerable<global::UTJ.SpringColliderSerialization.IColliderSerializer> SerializeColliderRecords(global::System.Collections.Generic.IEnumerable<global::UTJ.TextRecordParsing.Record> sourceRecords, global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage> errorRecords)
		{
			global::System.Collections.Generic.Dictionary<string, global::System.Type> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Type>();
			dictionary.Add("sp", typeof(SphereColliderSerializer));
			dictionary.Add("cp", typeof(CapsuleColliderSerializer));
			dictionary.Add("pa", typeof(PanelColliderSerializer));
			global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.IColliderSerializer> list = new global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.IColliderSerializer>(sourceRecords.Count());
			foreach (TextRecordParsing.Record sourceRecord in sourceRecords)
			{
				global::System.Collections.Generic.List<string> sourceItems = (global::System.Collections.Generic.List<string>)sourceRecord.Items;
				DynamicsSetup.ParseMessage error = null;
				ColliderSerializerBaseInfo colliderSerializerBaseInfo = DynamicsSetup.SerializeObjectFromStrings<ColliderSerializerBaseInfo>(sourceItems, null, ref error);
				if (colliderSerializerBaseInfo != null)
				{
					if (dictionary.TryGetValue(colliderSerializerBaseInfo.colliderType, out var value))
					{
						if (DynamicsSetup.SerializeObjectFromStrings(sourceItems: (global::System.Collections.Generic.List<string>)sourceRecord.Items, type: value, firstOptionalField: "linkedRenderer", error: ref error) is IColliderSerializer item)
						{
							list.Add(item);
							continue;
						}
					}
					else
					{
						error = new DynamicsSetup.ParseMessage("Invalid collider type: " + colliderSerializerBaseInfo.colliderType, (global::System.Collections.Generic.List<string>)sourceRecord.Items);
					}
				}
				errorRecords.Add(error);
			}
			return list;
		}

		private static global::System.Collections.Generic.IEnumerable<global::UTJ.SpringColliderSerialization.TransformSerializer> SerializeTransformRecords(global::System.Collections.Generic.IEnumerable<global::UTJ.TextRecordParsing.Record> sourceRecords, global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage> errorRecords)
		{
			global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.TransformSerializer> list = new global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.TransformSerializer>(sourceRecords.Count());
			foreach (TextRecordParsing.Record sourceRecord in sourceRecords)
			{
				global::System.Collections.Generic.List<string> sourceItems = (global::System.Collections.Generic.List<string>)sourceRecord.Items;
				DynamicsSetup.ParseMessage error = null;
				TransformSerializer transformSerializer = DynamicsSetup.SerializeObjectFromStrings<TransformSerializer>(sourceItems, null, ref error);
				if (transformSerializer != null)
				{
					list.Add(transformSerializer);
				}
				else
				{
					errorRecords.Add(error);
				}
			}
			return list;
		}

		private static bool VerifyTransformRecord(TransformSerializer transformSerializer, global::System.Collections.Generic.IEnumerable<string> validParentNames, out DynamicsSetup.ParseMessage error)
		{
			error = null;
			string name = transformSerializer.name;
			if (name.Length == 0)
			{
				error = new DynamicsSetup.ParseMessage("コライダー名が指定されていないものがあります");
			}
			string parentName = transformSerializer.parentName;
			if (parentName.Length != 0)
			{
				if (!validParentNames.Contains(parentName))
				{
					error = new DynamicsSetup.ParseMessage(name + " : 親が見つかりません: " + parentName);
				}
			}
			else
			{
				error = new DynamicsSetup.ParseMessage(name + " : 親名が指定されていません");
			}
			return error == null;
		}

		private static bool VerifyTransformRecords(global::System.Collections.Generic.IEnumerable<global::UTJ.SpringColliderSerialization.TransformSerializer> sourceRecords, global::System.Collections.Generic.IEnumerable<string> validParentNames, global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.TransformSerializer> validRecords, global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage> errors)
		{
			global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.TransformSerializer> list = new global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.TransformSerializer>(sourceRecords.Count());
			foreach (TransformSerializer sourceRecord in sourceRecords)
			{
				DynamicsSetup.ParseMessage item;
				if (VerifyTransformRecord(sourceRecord, validParentNames, out var error))
				{
					bool flag = list.Any((TransformSerializer transformSerializer3) =>
					{
						TransformSerializer transformSerializer2 = sourceRecord;
						return transformSerializer3.name == transformSerializer2.name;
					});
					TransformSerializer transformSerializer = sourceRecord;
					if (!flag)
					{
						list.Add(transformSerializer);
						continue;
					}
					item = new DynamicsSetup.ParseMessage(transformSerializer.name + " : 名前が重複します");
				}
				else
				{
					item = error;
				}
				errors.Add(item);
			}
			validRecords.AddRange(list);
			return sourceRecords.Count() == list.Count;
		}

		private static bool VerifyColliderRecords(global::System.Collections.Generic.IEnumerable<global::UTJ.SpringColliderSerialization.IColliderSerializer> colliderRecords, global::UnityEngine.GameObject rootObject, global::System.Collections.Generic.IEnumerable<string> validParentNames, global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.IColliderSerializer> validRecords, global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage> errors)
		{
			global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.IColliderSerializer> list = new global::System.Collections.Generic.List<global::UTJ.SpringColliderSerialization.IColliderSerializer>(colliderRecords.Count());
			foreach (IColliderSerializer colliderRecord in colliderRecords)
			{
				string objectName = colliderRecord.GetBaseInfo().transform.name;
				bool flag = VerifyTransformRecord(colliderRecord.GetBaseInfo().transform, validParentNames, out var error);
				string linkedRendererName = colliderRecord.GetLinkedRendererName();
				DynamicsSetup.ParseMessage item;
				if (string.IsNullOrEmpty(linkedRendererName))
				{
					item = error;
				}
				else if (!(rootObject.FindChildComponentByName<global::UnityEngine.Renderer>(linkedRendererName) == null))
				{
					item = error;
				}
				else
				{
					item = new DynamicsSetup.ParseMessage(objectName + " : linkedRendererが見つかりません: " + linkedRendererName);
					flag = false;
				}
				if (list.Any((IColliderSerializer colliderSerializer) => colliderSerializer.GetBaseInfo().transform.name == objectName))
				{
					item = new DynamicsSetup.ParseMessage(objectName + " : 名前が重複します");
				}
				else if (flag)
				{
					list.Add(colliderRecord);
					continue;
				}
				errors.Add(item);
			}
			validRecords.AddRange(list);
			return colliderRecords.Count() == list.Count;
		}

		private static global::UnityEngine.GameObject BuildTransformFromRecord(global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> objectMap, TransformSerializer serializer)
		{
			if (objectMap.TryGetValue(serializer.parentName, out var value))
			{
				global::UnityEngine.Transform transform = GetChildByName(value, serializer.name);
				if (transform == null)
				{
					transform = CreateNewGameObject(value, serializer.name);
					if (transform == null)
					{
						return null;
					}
				}
				transform.localScale = serializer.scale;
				transform.localEulerAngles = serializer.eulerAngles;
				transform.localPosition = serializer.position;
				return transform.gameObject;
			}
			global::UnityEngine.Debug.LogError("親が見つかりませんでした: " + serializer.parentName);
			return null;
		}

		private static bool BuildColliderFromRecord(global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> objectMap, IColliderSerializer colliderSerializer)
		{
			global::UnityEngine.GameObject gameObject = BuildTransformFromRecord(objectMap, colliderSerializer.GetBaseInfo().transform);
			bool flag = gameObject != null;
			if (flag)
			{
				global::UnityEngine.Component component = colliderSerializer.BuildColliderComponent(gameObject);
			}
			return flag;
		}

		private static void BuildDynamicsNulls(global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> objectMap, global::System.Collections.Generic.IEnumerable<global::UTJ.SpringColliderSerialization.TransformSerializer> records)
		{
			foreach (global::UnityEngine.Transform value in objectMap.Values)
			{
				DynamicsNull[] components = value.gameObject.GetComponents<DynamicsNull>();
				if (components.Length < 2)
				{
					continue;
				}
				long num = 5L;
				while (true)
				{
					UnityEngine.Object.DestroyImmediate(components[(nint)(num + -4L)]);
					if (num + -3L >= components.Length)
					{
						break;
					}
					num++;
				}
			}
			foreach (TransformSerializer record in records)
			{
				global::UnityEngine.GameObject gameObject = BuildTransformFromRecord(objectMap, record);
				if (gameObject != null && gameObject.GetComponent<DynamicsNull>() == null)
				{
					DynamicsNull dynamicsNull = gameObject.AddComponent<DynamicsNull>();
				}
			}
		}

		private static void BuildComponents(global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> objectMap, global::System.Collections.Generic.IEnumerable<global::UTJ.TextRecordParsing.Record> records)
		{
			global::System.Collections.Generic.IEnumerable<global::UTJ.SpringSetupComponentDefiners.ComponentDefiner> componentDefiners = SpringSetupComponentDefiners.GetComponentDefiners();
			foreach (TextRecordParsing.Record record in records)
			{
				if (!objectMap.TryGetValue(record.GetString(0), out var value))
				{
					continue;
				}
				global::UnityEngine.GameObject gameObject = value.gameObject;
				global::System.Collections.Generic.Queue<string> definitionItems = new global::System.Collections.Generic.Queue<string>(((global::System.Collections.Generic.List<string>)record.Items).Skip(1));
				foreach (SpringSetupComponentDefiners.ComponentDefiner item in componentDefiners)
				{
					global::UnityEngine.Component component = item.BuildFromDefinition(gameObject, definitionItems);
				}
			}
		}
	}
}
