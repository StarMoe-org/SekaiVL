using Sekai.Timeline.Common;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class SpringBoneControlClip : CharacterClip
	{
		private static readonly float DEFAULT_STIFFNESS_FORCE = 0.01f;

		private static readonly float DEFAULT_DRAG_FORCE = 0.4f;

		private static readonly float DEFAULT_WIND_INFLUENCE = 1f;

		[global::UnityEngine.HeaderAttribute("Control Mode")]
		public SpringBoneControlMode controlMode;

		[global::UnityEngine.HeaderAttribute("Stiffness Force (硬さ)")]
		public bool overrideStiffnessForce;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 5000f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _stiffnessForce = new global::Sekai.Timeline.Common.ReferenceFloatBlend(DEFAULT_STIFFNESS_FORCE);

		[global::UnityEngine.HeaderAttribute("Drag Force (空気抵抗)")]
		public bool overrideDragForce;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _dragForce = new global::Sekai.Timeline.Common.ReferenceFloatBlend(DEFAULT_DRAG_FORCE);

		[global::UnityEngine.HeaderAttribute("Wind Influence (風の影響)")]
		public bool overrideWindInfluence;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _windInfluence = new global::Sekai.Timeline.Common.ReferenceFloatBlend(DEFAULT_WIND_INFLUENCE);

		[global::UnityEngine.HeaderAttribute("Hip - Stiffness Force (硬さ)")]
		public bool overrideHipStiffnessForce;

		[global::UnityEngine.RangeAttribute(0f, 5000f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _hipStiffnessForce = new global::Sekai.Timeline.Common.ReferenceFloatBlend(DEFAULT_STIFFNESS_FORCE);

		[global::UnityEngine.HeaderAttribute("Hip - Drag Force (空気抵抗)")]
		public bool overrideHipDragForce;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _hipDragForce = new global::Sekai.Timeline.Common.ReferenceFloatBlend(DEFAULT_DRAG_FORCE);

		[global::UnityEngine.HeaderAttribute("Hip - Wind Influence (風の影響)")]
		public bool overrideHipWindInfluence;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _hipWindInfluence = new global::Sekai.Timeline.Common.ReferenceFloatBlend(DEFAULT_WIND_INFLUENCE);

		[global::UnityEngine.HeaderAttribute("Neck - Stiffness Force (硬さ)")]
		public bool overrideNeckStiffnessForce;

		[global::UnityEngine.RangeAttribute(0f, 5000f)]
		[global::UnityEngine.SerializeField]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _neckStiffnessForce = new global::Sekai.Timeline.Common.ReferenceFloatBlend(DEFAULT_STIFFNESS_FORCE);

		[global::UnityEngine.HeaderAttribute("Neck - Drag Force (空気抵抗)")]
		public bool overrideNeckDragForce;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _neckDragForce = new global::Sekai.Timeline.Common.ReferenceFloatBlend(DEFAULT_DRAG_FORCE);

		[global::UnityEngine.HeaderAttribute("Neck - Wind Influence (風の影響)")]
		public bool overrideNeckWindInfluence;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private global::Sekai.Timeline.Common.ReferenceFloatBlend _neckWindInfluence = new global::Sekai.Timeline.Common.ReferenceFloatBlend(DEFAULT_WIND_INFLUENCE);

		public global::Sekai.Timeline.Common.ReferenceFloatBlend StiffnessForce => _stiffnessForce;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend DragForce => _dragForce;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend WindInfluence => _windInfluence;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend HipStiffnessForce => _hipStiffnessForce;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend HipDragForce => _hipDragForce;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend HipWindInfluence => _hipWindInfluence;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend NeckStiffnessForce => _neckStiffnessForce;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend NeckDragForce => _neckDragForce;

		public global::Sekai.Timeline.Common.ReferenceFloatBlend NeckWindInfluence => _neckWindInfluence;
	}
}
