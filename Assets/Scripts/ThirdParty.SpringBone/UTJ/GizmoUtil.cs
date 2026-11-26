using UnityEngine;

namespace UTJ
{
	public class GizmoUtil
	{
		public static void DrawArrow(global::UnityEngine.Vector3 origin, global::UnityEngine.Vector3 destination, global::UnityEngine.Color color, float headRatio = 0.05f)
		{
			global::UnityEngine.Gizmos.color = color;
			global::UnityEngine.Gizmos.DrawLine(origin, destination);
			global::UnityEngine.Gizmos.DrawLine(destination, new global::UnityEngine.Vector3
			{
				x = destination.x - (destination.x - origin.x) * headRatio + (destination.y - origin.y) * (headRatio * 0.5f),
				y = destination.y - (destination.y - origin.y) * headRatio + (destination.z - origin.z) * (headRatio * 0.5f),
				z = destination.z - (destination.z - origin.z) * headRatio + (destination.x - origin.x) * (headRatio * 0.5f)
			});
			global::UnityEngine.Gizmos.DrawLine(destination, new global::UnityEngine.Vector3
			{
				x = destination.x - (destination.x - origin.x) * headRatio - (destination.y - origin.y) * (headRatio * 0.5f),
				y = destination.y - (destination.y - origin.y) * headRatio - (destination.z - origin.z) * (headRatio * 0.5f),
				z = destination.z - (destination.z - origin.z) * headRatio - (destination.x - origin.x) * (headRatio * 0.5f)
			});
		}

		public static void DrawTransform(global::UnityEngine.Transform transform, float drawScale, float headRatio = 0.05f)
		{
			if (transform != null)
			{
				DrawTransform(transform.position, transform.right, transform.up, transform.forward, drawScale, headRatio);
			}
		}

		public static void DrawTransform(global::UnityEngine.Vector3 origin, global::UnityEngine.Transform orientation, float drawScale, float headRatio = 0.05f)
		{
			if (orientation != null)
			{
				DrawTransform(origin, orientation.right, orientation.up, orientation.forward, drawScale, headRatio);
			}
		}

		public static void DrawTransform(global::UnityEngine.Vector3 origin, global::UnityEngine.Vector3 right, global::UnityEngine.Vector3 up, global::UnityEngine.Vector3 forward, float drawScale, float headRatio = 0.05f)
		{
			DrawArrow(origin, new global::UnityEngine.Vector3
			{
				x = origin.x + right.x * drawScale,
				y = origin.y + right.y * drawScale,
				z = origin.z + right.z * drawScale
			}, new global::UnityEngine.Color
			{
				r = 1f,
				a = 1f
			}, headRatio);
			DrawArrow(origin, new global::UnityEngine.Vector3
			{
				x = origin.x + up.x * drawScale,
				y = origin.y + up.y * drawScale,
				z = origin.z + up.z * drawScale
			}, new global::UnityEngine.Color
			{
				g = 1f,
				a = 1f
			}, headRatio);
			DrawArrow(origin, new global::UnityEngine.Vector3
			{
				x = origin.x + forward.x * drawScale,
				y = origin.y + forward.y * drawScale,
				z = origin.z + forward.z * drawScale
			}, new global::UnityEngine.Color
			{
				g = 0.9f,
				b = 1f,
				a = 1f
			}, headRatio);
		}
	}
}
