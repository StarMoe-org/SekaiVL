using System;
using System.Collections.Generic;
using UTJ.GameObjectExtensions;
using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Sekai.Ik
{
	public static class IKUtility
	{
		public struct LookAtIKSetupDescription
		{
			public float? lookAtLimitX;

			public float? lookAtLimitY;
		}

		private const float LOOK_AT_LIMIT_Y = 45f;

		private const float LOOK_AT_LIMIT_X = 45f;

		public static bool SetupCharacterLookAtIK(global::UnityEngine.GameObject modelTop, in LookAtIKSetupDescription desc)
		{
			global::UnityEngine.Transform transform = modelTop.transform.Find("Body");
			if ((bool)transform)
			{
				global::UnityEngine.SkinnedMeshRenderer component = transform.GetComponent<global::UnityEngine.SkinnedMeshRenderer>();
				if (!component)
				{
					return false;
				}
				if (!global::System.Array.Find(component.bones, (global::UnityEngine.Transform p) => p.name == "Head"))
				{
					return false;
				}
				if (!global::System.Array.Find(component.bones, (global::UnityEngine.Transform p) => p.name == "Chest"))
				{
					return false;
				}
				global::UnityEngine.Animations.Rigging.RigBuilder rigBuilder = modelTop.AddComponent<global::UnityEngine.Animations.Rigging.RigBuilder>();
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("Rig");
				gameObject.transform.SetParent(modelTop.transform);
				global::UnityEngine.Animations.Rigging.Rig rig = gameObject.AddComponent<global::UnityEngine.Animations.Rigging.Rig>();
				global::UnityEngine.GameObject gameObject2 = new global::UnityEngine.GameObject("LookAtIK");
				gameObject2.transform.SetParent(gameObject.transform);
				global::UnityEngine.Animations.Rigging.MultiAimConstraint multiAimConstraint = gameObject2.AddComponent<global::UnityEngine.Animations.Rigging.MultiAimConstraint>();
				global::UnityEngine.GameObject gameObject3 = new global::UnityEngine.GameObject("LookAtTarget");
				gameObject3.transform.SetParent(gameObject2.transform);
				return SetupCharacterLookAtIKCore(modelTop, in desc, rigBuilder, rig, multiAimConstraint, gameObject3, modelTop.AddComponent<LookAtCore>());
			}
			return false;
		}

		public static bool SetupCharacterLookAtIKCore(global::UnityEngine.GameObject modelTop, in LookAtIKSetupDescription desc, global::UnityEngine.Animations.Rigging.RigBuilder rigBuilder, global::UnityEngine.Animations.Rigging.Rig rig, global::UnityEngine.Animations.Rigging.MultiAimConstraint multiAimConstraint, global::UnityEngine.GameObject lookAtTargetObject, LookAtCore lookAtCore)
		{
			global::UnityEngine.Transform transform = modelTop.transform.Find("Body");
			if ((bool)transform)
			{
				global::UnityEngine.SkinnedMeshRenderer component = transform.GetComponent<global::UnityEngine.SkinnedMeshRenderer>();
				if (!component)
				{
					return false;
				}
				global::UnityEngine.Transform transform2 = global::System.Array.Find(component.bones, (global::UnityEngine.Transform p) => p.name == "Head");
				if (!transform2)
				{
					return false;
				}
				global::UnityEngine.Transform transform3 = global::System.Array.Find(component.bones, (global::UnityEngine.Transform p) => p.name == "Chest");
				if (!transform3)
				{
					return false;
				}
				rigBuilder.layers.Add(new global::UnityEngine.Animations.Rigging.RigLayer(rig));
				multiAimConstraint.weight = 0f;
				multiAimConstraint.data.aimAxis = global::UnityEngine.Animations.Rigging.MultiAimConstraintData.Axis.Z;
				multiAimConstraint.data.upAxis = global::UnityEngine.Animations.Rigging.MultiAimConstraintData.Axis.X_NEG;
				multiAimConstraint.data.constrainedObject = transform2;
				float num = ((!desc.lookAtLimitX.HasValue) ? 45f : desc.lookAtLimitX.Value);
				float y = ((!desc.lookAtLimitY.HasValue) ? 45f : desc.lookAtLimitY.Value);
				multiAimConstraint.data.limits = new global::UnityEngine.Vector2
				{
					x = -num,
					y = y
				};
				multiAimConstraint.data.constrainedXAxis = true;
				multiAimConstraint.data.constrainedYAxis = true;
				multiAimConstraint.data.constrainedZAxis = true;
				global::UnityEngine.Transform transform4 = lookAtTargetObject.transform;
				global::UnityEngine.Animations.Rigging.WeightedTransformArray sourceObjects = new global::UnityEngine.Animations.Rigging.WeightedTransformArray
				{
					new global::UnityEngine.Animations.Rigging.WeightedTransform
					{
						transform = transform4,
						weight = 1f
					}
				};
				multiAimConstraint.data.sourceObjects = sourceObjects;
				bool flag = rigBuilder.Build();
				global::UnityEngine.GameObject gameObject = transform2.gameObject;
				global::UnityEngine.GameObject gameObject2 = transform3.gameObject;
				lookAtCore.Setup(new LookAtCore.SetupDescription
				{
					lookSrcObject = lookAtTargetObject,
					headObject = gameObject,
					chestObject = gameObject2,
					parentObject = modelTop,
					multiAimConstraint = multiAimConstraint
				});
				return true;
			}
			return false;
		}

		public static bool ReSetupCharacterLookAtIK(global::UnityEngine.GameObject modelTop, in LookAtIKSetupDescription desc)
		{
			global::UnityEngine.Animations.Rigging.RigBuilder component = modelTop.GetComponent<global::UnityEngine.Animations.Rigging.RigBuilder>();
			foreach (global::UnityEngine.Animations.Rigging.RigLayer layer in component.layers)
			{
				layer.Reset();
			}
			global::System.Collections.Generic.List<global::UnityEngine.Animations.Rigging.RigLayer> layers = component.layers;
			int count = layers.Count;
			layers.Clear();
			global::UnityEngine.Transform transform = modelTop.FindChildByName("Rig");
			global::UnityEngine.Animations.Rigging.Rig component2 = transform.GetComponent<global::UnityEngine.Animations.Rigging.Rig>();
			global::UnityEngine.Transform transform2 = transform.gameObject.FindChildByName("LookAtIK");
			return SetupCharacterLookAtIKCore(modelTop, in desc, component, component2, transform2.GetComponent<global::UnityEngine.Animations.Rigging.MultiAimConstraint>(), transform2.gameObject.FindChildByName("LookAtTarget").gameObject, modelTop.GetComponent<LookAtCore>());
		}
	}
}
