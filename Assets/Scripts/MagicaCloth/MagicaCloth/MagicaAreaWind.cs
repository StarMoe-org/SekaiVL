using System;
using UnityEngine;

namespace MagicaCloth
{
	[global::UnityEngine.AddComponentMenu("MagicaCloth/MagicaAreaWind")]
	public class MagicaAreaWind : WindComponent
	{
		[global::UnityEngine.SerializeField]
		private PhysicsManagerWindData.ShapeType shapeType;

		[global::UnityEngine.SerializeField]
		private bool isAddition;

		public PhysicsManagerWindData.ShapeType ShapeType
		{
			get
			{
				return shapeType;
			}
			set
			{
				RuntimeStatus runtimeStatus = status;
				shapeType = value;
				runtimeStatus.SetDirty();
			}
		}

		public bool Addition
		{
			get
			{
				return isAddition;
			}
			set
			{
				RuntimeStatus runtimeStatus = status;
				isAddition = value;
				runtimeStatus.SetDirty();
			}
		}

		public override ComponentType GetComponentType()
		{
			return ComponentType.AreaWind;
		}

		public override PhysicsManagerWindData.WindType GetWindType()
		{
			return PhysicsManagerWindData.WindType.Area;
		}

		public override PhysicsManagerWindData.ShapeType GetShapeType()
		{
			return shapeType;
		}

		public override PhysicsManagerWindData.DirectionType GetDirectionType()
		{
			if (shapeType != PhysicsManagerWindData.ShapeType.Box)
			{
				return directionType;
			}
			return PhysicsManagerWindData.DirectionType.OneDirection;
		}

		public override bool IsAddition()
		{
			return isAddition;
		}

		public override global::UnityEngine.Vector3 GetAreaSize()
		{
			float x;
			float y;
			float z;
			switch (shapeType)
			{
			case PhysicsManagerWindData.ShapeType.Box:
				x = areaSize.x;
				y = areaSize.y;
				z = areaSize.z;
				break;
			default:
				global::UnityEngine.Debug.LogError("Invalid wind shape type!");
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
				break;
			case PhysicsManagerWindData.ShapeType.Sphere:
				x = areaRadius;
				y = x;
				z = x;
				break;
			}
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public override float GetAreaVolume()
		{
			switch (shapeType)
			{
			case PhysicsManagerWindData.ShapeType.Box:
			{
				float x = areaSize.x;
				float y = areaSize.y;
				float z = areaSize.z;
				return (x + x) * (y + y) * (z + z);
			}
			default:
				global::UnityEngine.Debug.LogError("Invalid wind volume!");
				return 0f;
			case PhysicsManagerWindData.ShapeType.Sphere:
			{
				float num = areaRadius;
				return num * (num * (num * 1.3333334f)) * (float)3.141592653589793;
			}
			}
		}

		public override float GetAreaLength()
		{
			global::UnityEngine.Vector3 vector = GetAreaSize();
			if (shapeType == PhysicsManagerWindData.ShapeType.Sphere)
			{
				return vector.x;
			}
			return (float)global::System.Math.Sqrt(vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y));
		}

		protected override void ResetParams()
		{
			BezierParam bezierParam = attenuation;
			directionAngleY = 0f;
			directionType = PhysicsManagerWindData.DirectionType.OneDirection;
			directionAngleX = 0f;
			areaSize.y = 5f;
			areaSize.z = 5f;
			main = 5f;
			turbulence = 1f;
			frequency = 1f;
			areaSize.x = 5f;
			bezierParam.SetParam(1f, 1f, useEval: false);
		}
	}
}
