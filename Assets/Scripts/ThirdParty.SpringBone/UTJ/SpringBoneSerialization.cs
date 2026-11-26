using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UTJ.GameObjectExtensions;
using UTJ.StringQueueExtensions;
using UnityEngine;

namespace UTJ
{
	public static class SpringBoneSerialization
	{
		public class ExportSettings
		{
			public bool ExportSpringBones { get; set; }

			public bool ExportCollision { get; set; }

			public ExportSettings()
			{
				ExportSpringBones = true;
				ExportCollision = true;
			}
		}

		public class ParsedSpringBoneSetup
		{
			private global::System.Collections.Generic.IEnumerable<global::UTJ.SpringBoneSerialization.PivotSerializer> pivotRecords;

			private global::System.Collections.Generic.IEnumerable<global::UTJ.SpringBoneSerialization.SpringBoneSerializer> springBoneRecords;

			public global::System.Collections.Generic.IEnumerable<global::UTJ.DynamicsSetup.ParseMessage> Errors { get; set; }

			public static ParsedSpringBoneSetup ReadSpringBoneSetupFromText(global::UnityEngine.GameObject springBoneRoot, global::UnityEngine.GameObject colliderRoot, string recordText, global::System.Collections.Generic.IEnumerable<string> inputValidColliderNames)
			{
				global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> list;
				global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> sectionRecords;
				ParsedSpringBoneSetup parsedSpringBoneSetup;
				try
				{
					global::System.Collections.Generic.List<global::UTJ.TextRecordParsing.Record> sourceRecords = TextRecordParsing.ParseRecordsFromText(recordText);
					TextRecordParsing.Record versionRecord = null;
					int versionFromSetupRecords = DynamicsSetup.GetVersionFromSetupRecords(sourceRecords, out versionRecord);
					list = TextRecordParsing.GetSectionRecords(sourceRecords, "SpringBones");
					if (list == null || list.Count == 0)
					{
						list = (from item in TextRecordParsing.GetSectionRecords(sourceRecords, null)
							where item != versionRecord
							select item).ToList();
					}
					sectionRecords = TextRecordParsing.GetSectionRecords(sourceRecords, "Pivots");
				}
				catch (global::System.Exception ex)
				{
					global::UnityEngine.Debug.LogError("SpringBoneSetup: 元のテキストデータを読み込めませんでした！\n\n" + ex.ToString());
					parsedSpringBoneSetup = null;
					return parsedSpringBoneSetup;
				}
				global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage> list2 = new global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage>();
				global::System.Collections.Generic.IEnumerable<global::UTJ.SpringBoneSerialization.PivotSerializer> sourceRecords2 = SerializePivotRecords(sectionRecords, list2);
				global::System.Collections.Generic.IEnumerable<global::UTJ.SpringBoneSerialization.SpringBoneSerializer> sourceRecords3 = SerializeSpringBoneRecords(list, list2);
				global::System.Collections.Generic.List<string> list3 = (from item in springBoneRoot.GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true)
					select item.name).Distinct().ToList();
				global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.PivotSerializer> list4 = new global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.PivotSerializer>();
				bool flag = VerifyPivotRecords(sourceRecords2, list3, list4, list2);
				global::System.Collections.Generic.List<string> list5 = new global::System.Collections.Generic.List<string>(list3);
				list5.AddRange(list4.Select((PivotSerializer record) => record.name));
				global::System.Collections.Generic.List<string> list6 = new global::System.Collections.Generic.List<string>();
				list6.AddRange(from item in SpringColliderSetup.GetColliderTypes().SelectMany((global::System.Type type) => colliderRoot.GetComponentsInChildren(type, includeInactive: true))
					select item.name);
				if (inputValidColliderNames != null)
				{
					list6.AddRange(inputValidColliderNames);
				}
				global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.SpringBoneSerializer> validRecords = new global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.SpringBoneSerializer>();
				bool flag2 = VerifySpringBoneRecords(sourceRecords3, list3, list5, list6, validRecords, out var hasMissingColliders, list2);
				if (hasMissingColliders)
				{
					global::UnityEngine.Debug.LogWarning("スプリングボーンセットアップ：一部のコライダーが見つかりません");
				}
				parsedSpringBoneSetup = new ParsedSpringBoneSetup();
				parsedSpringBoneSetup.pivotRecords = list4;
				parsedSpringBoneSetup.springBoneRecords = validRecords;
				parsedSpringBoneSetup.Errors = list2;
				return parsedSpringBoneSetup;
			}

			public void BuildObjects(global::UnityEngine.GameObject springBoneRoot, global::UnityEngine.GameObject colliderRoot, global::System.Collections.Generic.IEnumerable<string> requiredBones)
			{
				PersistentSpringManagerProperties persistentSpringManagerProperties = PersistentSpringManagerProperties.Create(springBoneRoot.GetComponentInChildren<SpringManager>());
				SpringBoneSetup.DestroySpringManagersAndBones(springBoneRoot);
				if (requiredBones != null)
				{
					FilterBoneRecordsByRequiredBonesAndCreateUnrecordedBones(springBoneRoot, requiredBones);
				}
				global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> transforms = springBoneRoot.BuildNameToComponentMap<global::UnityEngine.Transform>(includeInactive: true);
				foreach (PivotSerializer pivotRecord in pivotRecords)
				{
					bool flag = BuildPivotFromSerializer(transforms, pivotRecord);
				}
				SpringBoneSetupMaps setupMaps = SpringBoneSetupMaps.Build(springBoneRoot, colliderRoot);
				foreach (SpringBoneSerializer springBoneRecord in springBoneRecords)
				{
					bool flag2 = BuildSpringBoneFromSerializer(setupMaps, springBoneRecord);
				}
				SpringManager springManager = springBoneRoot.AddComponent<SpringManager>();
				persistentSpringManagerProperties?.ApplyTo(springManager);
				SpringBoneSetup.FindAndAssignSpringBones(springManager);
			}

			private void FilterBoneRecordsByRequiredBonesAndCreateUnrecordedBones(global::UnityEngine.GameObject springBoneRoot, global::System.Collections.Generic.IEnumerable<string> requiredBones)
			{
				global::System.Collections.Generic.IEnumerable<global::UTJ.SpringBoneSerialization.SpringBoneSerializer> enumerable = springBoneRecords.Where((SpringBoneSerializer record) => global::System.Linq.Enumerable.Contains(source: requiredBones, value: record.baseData.boneName));
				foreach (global::UnityEngine.GameObject itemLocal2 in from boneName in global::System.Linq.Enumerable.Except(first: requiredBones, second: enumerable.Select((SpringBoneSerializer record) => record.baseData.boneName))
					select springBoneRoot.FindChildByName(boneName) into item
					where item != null
					select item.gameObject)
				{
					global::UnityEngine.GameObject gameObject = SpringBoneSetup.CreateSpringPivotNode(itemLocal2.AddComponent<SpringBone>());
				}
				foreach (SpringBoneSerializer item2 in springBoneRecords.Except(enumerable))
				{
					global::UnityEngine.Debug.LogWarning(item2.baseData.boneName + "\nボーンリストにないので作成しません");
				}
				springBoneRecords = enumerable;
			}
		}

		private class PersistentSpringManagerProperties
		{
			private bool automaticUpdates;

			private int simulationFrameRate;

			private float dynamicRatio;

			private global::UnityEngine.Vector3 gravity;

			private bool collideWithGround;

			private float groundHeight;

			private float bounce;

			private float friction;

			public static PersistentSpringManagerProperties Create(SpringManager sourceManager)
			{
				PersistentSpringManagerProperties persistentSpringManagerProperties;
				if (sourceManager == null)
				{
					persistentSpringManagerProperties = null;
				}
				else
				{
					persistentSpringManagerProperties = new PersistentSpringManagerProperties();
					persistentSpringManagerProperties.automaticUpdates = sourceManager.automaticUpdates;
					persistentSpringManagerProperties.simulationFrameRate = sourceManager.simulationFrameRate;
					persistentSpringManagerProperties.dynamicRatio = sourceManager.dynamicRatio;
					persistentSpringManagerProperties.gravity = sourceManager.gravity;
					persistentSpringManagerProperties.collideWithGround = sourceManager.collideWithGround;
					persistentSpringManagerProperties.groundHeight = sourceManager.groundHeight;
					float num = sourceManager.bounce;
					float num2 = sourceManager.friction;
					persistentSpringManagerProperties.bounce = num;
					persistentSpringManagerProperties.friction = num2;
				}
				return persistentSpringManagerProperties;
			}

			public void ApplyTo(SpringManager targetManager)
			{
				targetManager.automaticUpdates = automaticUpdates;
				targetManager.simulationFrameRate = simulationFrameRate;
				targetManager.dynamicRatio = dynamicRatio;
				targetManager.gravity = gravity;
				targetManager.collideWithGround = collideWithGround;
				targetManager.groundHeight = groundHeight;
				float num = bounce;
				float num2 = friction;
				targetManager.bounce = num;
				targetManager.friction = num2;
			}
		}

		private class SpringBoneSetupMaps
		{
			public global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> allChildren;

			public global::System.Collections.Generic.Dictionary<string, global::UTJ.SpringSphereCollider> sphereColliders;

			public global::System.Collections.Generic.Dictionary<string, global::UTJ.SpringCapsuleCollider> capsuleColliders;

			public global::System.Collections.Generic.Dictionary<string, global::UTJ.SpringPanelCollider> panelColliders;

			public static SpringBoneSetupMaps Build(global::UnityEngine.GameObject springBoneRoot, global::UnityEngine.GameObject colliderRoot)
			{
				SpringBoneSetupMaps springBoneSetupMaps = new SpringBoneSetupMaps();
				springBoneSetupMaps.allChildren = springBoneRoot.BuildNameToComponentMap<global::UnityEngine.Transform>(includeInactive: true);
				springBoneSetupMaps.sphereColliders = colliderRoot.BuildNameToComponentMap<SpringSphereCollider>(includeInactive: true);
				springBoneSetupMaps.capsuleColliders = colliderRoot.BuildNameToComponentMap<SpringCapsuleCollider>(includeInactive: true);
				springBoneSetupMaps.panelColliders = colliderRoot.BuildNameToComponentMap<SpringPanelCollider>(includeInactive: true);
				return springBoneSetupMaps;
			}
		}

		internal class PivotSerializer
		{
			public string name;

			public string parentName;

			public global::UnityEngine.Vector3 eulerAngles;
		}

		internal class AngleLimitSerializer
		{
			public bool enabled;

			public float min;

			public float max;
		}

		internal class LengthLimitSerializer
		{
			public string objectName;

			public float ratio;
		}

		internal class SpringBoneBaseSerializer
		{
			public string boneName;

			public float radius;

			public float stiffness;

			public float drag;

			public global::UnityEngine.Vector3 springForce;

			public float windInfluence;

			public string pivotName;

			public AngleLimitSerializer yAngleLimits;

			public AngleLimitSerializer zAngleLimits;

			public float angularStiffness;

			public LengthLimitSerializer[] lengthLimits;
		}

		internal class SpringBoneSerializer
		{
			public SpringBoneBaseSerializer baseData;

			public string[] colliderNames;
		}

		public static string BuildDynamicsSetupString(global::UnityEngine.GameObject rootObject, ExportSettings exportSettings = null)
		{
			ExportSettings exportSettings2 = ((exportSettings == null) ? new ExportSettings() : exportSettings);
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append("version,");
			global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append(4);
			global::System.Text.StringBuilder stringBuilder4 = stringBuilder.AppendLine();
			if (exportSettings2.ExportSpringBones)
			{
				global::System.Text.StringBuilder stringBuilder5 = stringBuilder.Append(BuildSpringBoneSetupString(rootObject));
			}
			if (exportSettings2.ExportCollision)
			{
				global::System.Text.StringBuilder stringBuilder6 = stringBuilder.Append(SpringColliderSerialization.BuildCollisionSetupString(rootObject));
			}
			return stringBuilder.ToString();
		}

		private static AngleLimitSerializer AngleLimitsToSerializer(AngleLimits sourceLimits)
		{
			AngleLimitSerializer angleLimitSerializer = new AngleLimitSerializer();
			angleLimitSerializer.enabled = sourceLimits.active;
			float min = sourceLimits.min;
			float max = sourceLimits.max;
			angleLimitSerializer.min = min;
			angleLimitSerializer.max = max;
			return angleLimitSerializer;
		}

		private static SpringBoneBaseSerializer SpringBoneToBaseSerializer(SpringBone sourceBone)
		{
			SpringBoneBaseSerializer springBoneBaseSerializer = new SpringBoneBaseSerializer();
			springBoneBaseSerializer.boneName = sourceBone.name;
			springBoneBaseSerializer.radius = sourceBone.radius;
			float stiffnessForce = sourceBone.stiffnessForce;
			float dragForce = sourceBone.dragForce;
			springBoneBaseSerializer.stiffness = stiffnessForce;
			springBoneBaseSerializer.drag = dragForce;
			springBoneBaseSerializer.springForce = sourceBone.springForce;
			springBoneBaseSerializer.windInfluence = sourceBone.windInfluence;
			springBoneBaseSerializer.pivotName = ((!(sourceBone.pivotNode != null)) ? "" : sourceBone.pivotNode.name);
			springBoneBaseSerializer.yAngleLimits = AngleLimitsToSerializer(sourceBone.yAngleLimits);
			springBoneBaseSerializer.zAngleLimits = AngleLimitsToSerializer(sourceBone.zAngleLimits);
			springBoneBaseSerializer.angularStiffness = sourceBone.angularStiffness;
			springBoneBaseSerializer.lengthLimits = (from item in sourceBone.lengthLimitTargets
				where item != null
				select new LengthLimitSerializer
				{
					objectName = item.name,
					ratio = 1.01f
				}).ToArray();
			return springBoneBaseSerializer;
		}

		private static PivotSerializer PivotToSerializer(global::UnityEngine.Transform sourcePivot)
		{
			PivotSerializer pivotSerializer = new PivotSerializer();
			pivotSerializer.name = sourcePivot.name;
			pivotSerializer.parentName = ((!(sourcePivot.parent != null)) ? "" : sourcePivot.parent.name);
			pivotSerializer.eulerAngles = sourcePivot.localEulerAngles;
			return pivotSerializer;
		}

		private static void AppendSpringBones(CSVBuilder builder, global::System.Collections.Generic.IEnumerable<global::UTJ.SpringBone> springBones)
		{
			if (!springBones.Any())
			{
				return;
			}
			string[] list = new string[20]
			{
				"// bone", "radius", "stiffnessForce", "dragForce", "springForce x", "springForce y", "springForce z", "wind influence", "pivot node", "use y angle limit",
				"y angle min", "y angle max", "use z angle limit", "z angle min", "z angle max", "angle stiffness", "length limit count", "length limit target", "length limit ratio x N", "collider x N"
			};
			builder.AppendLine();
			builder.Append("[SpringBones]");
			builder.AppendLine();
			builder.Append(list);
			builder.AppendLine();
			foreach (SpringBone springBone in springBones)
			{
				builder.Append(SpringBoneToBaseSerializer(springBone));
				global::System.Collections.Generic.List<string> list2 = new global::System.Collections.Generic.List<string>();
				list2.AddRange(from item in springBone.sphereColliders
					where item != null
					select item.name);
				list2.AddRange(from item in springBone.capsuleColliders
					where item != null
					select item.name);
				list2.AddRange(from item in springBone.panelColliders
					where item != null
					select item.name);
				builder.Append(list2.Distinct());
				builder.AppendLine();
			}
		}

		private static void AppendPivots(CSVBuilder builder, global::System.Collections.Generic.IEnumerable<global::UTJ.SpringBone> springBones)
		{
			global::System.Collections.Generic.IEnumerable<global::UTJ.SpringBoneSerialization.PivotSerializer> enumerable = from pivot in (from bone in springBones
					where bone.pivotNode != null && bone.pivotNode != bone.transform.parent && bone.pivotNode.parent != null
					select bone.pivotNode).Distinct()
				select PivotToSerializer(pivot);
			if (!enumerable.Any())
			{
				return;
			}
			string[] list = new string[5] { "// PivotName", "ParentName", "local rotation x", "y", "z" };
			builder.AppendLine();
			builder.Append("[Pivots]");
			builder.AppendLine();
			builder.Append(list);
			builder.AppendLine();
			foreach (PivotSerializer item in enumerable)
			{
				builder.Append(item);
				builder.AppendLine();
			}
		}

		private static string BuildSpringBoneSetupString(global::UnityEngine.GameObject rootObject)
		{
			CSVBuilder cSVBuilder = new CSVBuilder();
			SpringBone[] componentsInChildren = rootObject.GetComponentsInChildren<SpringBone>(includeInactive: true);
			AppendSpringBones(cSVBuilder, componentsInChildren);
			AppendPivots(cSVBuilder, componentsInChildren);
			return cSVBuilder.ToString();
		}

		private static global::System.Collections.Generic.IEnumerable<global::UTJ.SpringBoneSerialization.PivotSerializer> SerializePivotRecords(global::System.Collections.Generic.IEnumerable<global::UTJ.TextRecordParsing.Record> sourceRecords, global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage> errorRecords)
		{
			global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.PivotSerializer> list = new global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.PivotSerializer>(sourceRecords.Count());
			foreach (TextRecordParsing.Record sourceRecord in sourceRecords)
			{
				global::System.Collections.Generic.List<string> sourceItems = (global::System.Collections.Generic.List<string>)sourceRecord.Items;
				DynamicsSetup.ParseMessage error = null;
				PivotSerializer pivotSerializer = DynamicsSetup.SerializeObjectFromStrings<PivotSerializer>(sourceItems, null, ref error);
				if (pivotSerializer != null)
				{
					list.Add(pivotSerializer);
				}
				else
				{
					errorRecords.Add(error);
				}
			}
			return list;
		}

		private static global::System.Collections.Generic.IEnumerable<global::UTJ.SpringBoneSerialization.SpringBoneSerializer> SerializeSpringBoneRecords(global::System.Collections.Generic.IEnumerable<global::UTJ.TextRecordParsing.Record> sourceRecords, global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage> errorRecords)
		{
			global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.SpringBoneSerializer> list = new global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.SpringBoneSerializer>(sourceRecords.Count());
			foreach (TextRecordParsing.Record sourceRecord in sourceRecords)
			{
				global::System.Collections.Generic.Queue<string> queue = sourceRecord.ToQueue();
				SpringBoneBaseSerializer springBoneBaseSerializer;
				DynamicsSetup.ParseMessage item;
				try
				{
					springBoneBaseSerializer = queue.DequeueObject<SpringBoneBaseSerializer>();
				}
				catch (global::System.Exception ex)
				{
					item = new DynamicsSetup.ParseMessage("Error building SpringBoneBaseSerializer", (global::System.Collections.Generic.List<string>)sourceRecord.Items, ex.ToString());
					goto IL_0199;
				}
				if (springBoneBaseSerializer == null)
				{
					item = null;
				}
				else
				{
					global::System.Collections.Generic.IEnumerable<string> source = new global::System.Collections.Generic.List<string>(queue).Where((string text) => text.Length > 0);
					SpringBoneSerializer springBoneSerializer = new SpringBoneSerializer();
					springBoneSerializer.baseData = springBoneBaseSerializer;
					springBoneSerializer.colliderNames = source.ToArray();
					list.Add(springBoneSerializer);
					continue;
				}
				IL_0199:
				errorRecords.Add(item);
			}
			return list;
		}

		private static bool VerifyPivotRecords(global::System.Collections.Generic.IEnumerable<global::UTJ.SpringBoneSerialization.PivotSerializer> sourceRecords, global::System.Collections.Generic.IEnumerable<string> validParentNames, global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.PivotSerializer> validRecords, global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage> errors)
		{
			global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.PivotSerializer> list = new global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.PivotSerializer>(sourceRecords.Count());
			foreach (PivotSerializer sourceRecord in sourceRecords)
			{
				DynamicsSetup.ParseMessage parseMessage = ((sourceRecord.name.Length == 0) ? new DynamicsSetup.ParseMessage("名前が指定されていない基点オブジェクトがあります") : null);
				string parentName = sourceRecord.parentName;
				if (parentName.Length != 0)
				{
					if (!validParentNames.Contains(parentName))
					{
						parseMessage = new DynamicsSetup.ParseMessage(sourceRecord.name + " : 親が見つかりません: " + parentName);
					}
				}
				else
				{
					parseMessage = new DynamicsSetup.ParseMessage(sourceRecord.name + " : 親名が指定されていません");
				}
				if (parseMessage != null)
				{
					errors.Add(parseMessage);
				}
				else
				{
					list.Add(sourceRecord);
				}
			}
			validRecords.AddRange(list);
			return sourceRecords.Count() == list.Count();
		}

		private static bool VerifySpringBoneRecords(global::System.Collections.Generic.IEnumerable<global::UTJ.SpringBoneSerialization.SpringBoneSerializer> sourceRecords, global::System.Collections.Generic.IEnumerable<string> validBoneNames, global::System.Collections.Generic.IEnumerable<string> validPivotNames, global::System.Collections.Generic.IEnumerable<string> validColliderNames, global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.SpringBoneSerializer> validRecords, out bool hasMissingColliders, global::System.Collections.Generic.List<global::UTJ.DynamicsSetup.ParseMessage> errors)
		{
			hasMissingColliders = false;
			global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.SpringBoneSerializer> list = new global::System.Collections.Generic.List<global::UTJ.SpringBoneSerialization.SpringBoneSerializer>(sourceRecords.Count());
			global::System.Func<string, bool> func2 = default;
			foreach (SpringBoneSerializer sourceRecord in sourceRecords)
			{
				SpringBoneBaseSerializer baseData = sourceRecord.baseData;
				string boneName = baseData.boneName;
				DynamicsSetup.ParseMessage parseMessage = ((boneName.Length == 0) ? new DynamicsSetup.ParseMessage("名前が指定されていない基点オブジェクトがあります") : ((!validBoneNames.Contains(boneName)) ? new DynamicsSetup.ParseMessage(baseData.boneName + " : オブジェくトが見つかりません") : null));
				string pivotName = baseData.pivotName;
				if (pivotName.Length != 0)
				{
					if (!validPivotNames.Contains(pivotName))
					{
						parseMessage = new DynamicsSetup.ParseMessage(baseData.boneName + " : 基点オブジェクトが見つかりません: " + pivotName);
					}
				}
				else
				{
					parseMessage = new DynamicsSetup.ParseMessage(baseData.boneName + " : 基点名が指定されていません");
				}
				global::System.Func<string, bool> func = func2;
				string[] colliderNames = sourceRecord.colliderNames;
				if (func == null)
				{
					func = (func2 = (string name) => !validColliderNames.Contains(name));
				}
				global::System.Collections.Generic.IEnumerable<string> source = colliderNames.Where(func);
				if (source.Any())
				{
					hasMissingColliders = true;
					global::UnityEngine.Debug.LogWarning(baseData.boneName + " : コライダーが見つかりません:\n" + string.Join(" ", source.ToArray()));
				}
				if (parseMessage != null)
				{
					errors.Add(parseMessage);
				}
				else
				{
					list.Add(sourceRecord);
				}
			}
			validRecords.AddRange(list);
			return sourceRecords.Count() == list.Count();
		}

		private static AngleLimits BuildAngleLimitsFromSerializer(AngleLimitSerializer serializer)
		{
			AngleLimits angleLimits = new AngleLimits();
			angleLimits.active = serializer.enabled;
			float min = serializer.min;
			float max = serializer.max;
			angleLimits.min = min;
			angleLimits.max = max;
			return angleLimits;
		}

		private static global::UnityEngine.Transform FindChildByName(global::UnityEngine.Transform parent, string name)
		{
			global::UnityEngine.Transform transform;
			if (parent.childCount >= 1)
			{
				int num = 0;
				while (true)
				{
					transform = parent.GetChild(num);
					if (transform.name.ToLowerInvariant() == name.ToLowerInvariant())
					{
						break;
					}
					if (num + 1 < parent.childCount)
					{
						num++;
						continue;
					}
					transform = null;
					break;
				}
			}
			else
			{
				transform = null;
			}
			return transform;
		}

		private static bool BuildPivotFromSerializer(global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> transforms, PivotSerializer serializer)
		{
			bool flag = transforms.TryGetValue(serializer.parentName, out var value);
			if (flag)
			{
				global::UnityEngine.Transform transform = FindChildByName(value, serializer.name);
				if (transform == null)
				{
					transform = new global::UnityEngine.GameObject(serializer.name, typeof(SpringBonePivot)).transform;
					transform.parent = value;
				}
				transform.localScale = global::UnityEngine.Vector3.one;
				transform.localEulerAngles = serializer.eulerAngles;
				transform.localPosition = global::UnityEngine.Vector3.zero;
			}
			return flag;
		}

		private static bool BuildSpringBoneFromSerializer(SpringBoneSetupMaps setupMaps, SpringBoneSerializer serializer)
		{
			SpringBoneBaseSerializer baseData = serializer.baseData;
			bool flag = setupMaps.allChildren.TryGetValue(baseData.boneName, out var value);
			if (flag)
			{
				SpringBone springBone = value.gameObject.AddComponent<SpringBone>();
				float stiffness = baseData.stiffness;
				float drag = baseData.drag;
				springBone.stiffnessForce = stiffness;
				springBone.dragForce = drag;
				springBone.springForce = baseData.springForce;
				springBone.windInfluence = baseData.windInfluence;
				springBone.angularStiffness = baseData.angularStiffness;
				springBone.yAngleLimits = BuildAngleLimitsFromSerializer(baseData.yAngleLimits);
				springBone.zAngleLimits = BuildAngleLimitsFromSerializer(baseData.zAngleLimits);
				springBone.radius = baseData.radius;
				string pivotName = baseData.pivotName;
				global::UnityEngine.Transform transform;
				global::UnityEngine.Transform transform2;
				if (pivotName.Length >= 1)
				{
					if (setupMaps.allChildren.TryGetValue(pivotName, out var value2))
					{
						transform = value2;
						transform2 = value2;
					}
					else
					{
						global::UnityEngine.Debug.LogError("Pivotオブジェクトが見つかりません: " + pivotName);
						transform = null;
						transform2 = null;
					}
				}
				else
				{
					transform = null;
					transform2 = null;
				}
				bool flag2 = transform == null;
				global::UnityEngine.Transform transform3 = springBone.transform;
				if (flag2)
				{
					transform2 = transform3.parent;
					if (transform2 is null)
					{
						transform2 = springBone.transform;
					}
				}
				else
				{
					global::System.Collections.Generic.IEnumerable<global::UnityEngine.Transform> allBones = transform3.root.gameObject.GetAllBones();
					if ((bool)transform2.GetComponent<SpringBonePivot>() && SpringBoneSetup.IsPivotProbablySafeToDestroy(transform2, allBones))
					{
						transform2.position = springBone.transform.position;
					}
				}
				springBone.pivotNode = transform2;
				springBone.lengthLimitTargets = (from lengthLimit in baseData.lengthLimits
					where setupMaps.allChildren.ContainsKey(lengthLimit.objectName)
					select setupMaps.allChildren[lengthLimit.objectName]).ToArray();
				springBone.sphereColliders = (from name in serializer.colliderNames
					where setupMaps.sphereColliders.ContainsKey(name)
					select setupMaps.sphereColliders[name]).ToArray();
				springBone.capsuleColliders = (from name in serializer.colliderNames
					where setupMaps.capsuleColliders.ContainsKey(name)
					select setupMaps.capsuleColliders[name]).ToArray();
				springBone.panelColliders = (from name in serializer.colliderNames
					where setupMaps.panelColliders.ContainsKey(name)
					select setupMaps.panelColliders[name]).ToArray();
			}
			else
			{
				global::UnityEngine.Debug.LogError("ボーンが見つかりません: " + baseData.boneName);
			}
			return flag;
		}
	}
}
