using System;
using Sekai.Timeline.Common;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.LivePerformance
{
	public class CharacterMonitorClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		[global::System.SerializableAttribute]
		public class CameraParamData
		{
			[global::UnityEngine.HeaderAttribute("カメラの位置オフセット")]
			public global::UnityEngine.Vector3 cameraOffset = new global::UnityEngine.Vector3
			{
				z = 10f
			};

			[global::UnityEngine.HeaderAttribute("注視点の位置オフセット")]
			public global::UnityEngine.Vector3 targetOffset;

			[global::UnityEngine.HeaderAttribute("視野角(ズーム)")]
			public float fov;

			[global::UnityEngine.HeaderAttribute("▼▼▼ 詳細設定 ▼▼▼▼▼▼▼▼▼")]
			[global::UnityEngine.HeaderAttribute("== 追従力 ==========")]
			public float followSpeedX = 15f;

			public float followSpeedY = 70f;

			public float followSpeedZ = 80f;

			[global::UnityEngine.HeaderAttribute("== 手ブレ ==========")]
			[global::UnityEngine.HeaderAttribute("振れ幅")]
			public float shakeAmount = 0.045f;

			[global::UnityEngine.HeaderAttribute("振動数")]
			public float shakeFrequency = 0.6f;

			[global::UnityEngine.HeaderAttribute("== 追従時の遊び ==========")]
			[global::UnityEngine.HeaderAttribute("カメラが近い時")]
			public float followBufferNear = 0.015f;

			[global::UnityEngine.HeaderAttribute("カメラが遠い時")]
			public float followBufferFar = 1f;

			[global::UnityEngine.HeaderAttribute("カメラが近い時")]
			[global::UnityEngine.HeaderAttribute("== 追従遅延 ==========")]
			public float cameraDelayNear = 0.1f;

			[global::UnityEngine.HeaderAttribute("カメラが遠い時")]
			public float cameraDelayFar = 0.2f;

			[global::UnityEngine.HeaderAttribute("== 遅延時のデッドゾーン ==========")]
			[global::UnityEngine.HeaderAttribute("カメラが近い時")]
			public float cameraDelayLimitDistanceNear = 0.12f;

			[global::UnityEngine.HeaderAttribute("カメラが遠い時")]
			public float cameraDelayLimitDistanceFar = 5f;

			[global::UnityEngine.HeaderAttribute("== 最大移動速度 ==========")]
			public float maxSpeed = float.PositiveInfinity;
		}

		[global::UnityEngine.HeaderAttribute("== キャラクタースロットID ==========")]
		[global::UnityEngine.SerializeField]
		public int CharacterId;

		[global::UnityEngine.SerializeField]
		public CameraParamData CameraData;

		[global::UnityEngine.HeaderAttribute("== 表示先のモニターID ==========")]
		[global::UnityEngine.SerializeField]
		public int[] MonitorVisible;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.HeaderAttribute("== モニターの明るさ(暗転制御) ==========")]
		[global::UnityEngine.SerializeField]
		public float Intensity = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("== 追従遅れを無効化 ==========")]
		public bool IsDisableDelayedFollow;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("== Headの位置検出をより正確化(OFFで4周年以前の挙動) ==========")]
		public bool IsHeadTracking;

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.Blending;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.EmptyPlayableBehaviour>.Create(graph);
		}

		public void Setup()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
