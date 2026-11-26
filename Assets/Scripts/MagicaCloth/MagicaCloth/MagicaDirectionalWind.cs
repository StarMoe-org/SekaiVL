using UnityEngine;

namespace MagicaCloth
{
	[global::UnityEngine.AddComponentMenu("MagicaCloth/MagicaDirectionalWind")]
	[global::UnityEngine.HelpURLAttribute("https://magicasoft.jp/directional-wind/")]
	public class MagicaDirectionalWind : WindComponent
	{
		public override ComponentType GetComponentType()
		{
			return ComponentType.DirectionalWind;
		}

		public override PhysicsManagerWindData.WindType GetWindType()
		{
			return PhysicsManagerWindData.WindType.Direction;
		}

		public override PhysicsManagerWindData.ShapeType GetShapeType()
		{
			return PhysicsManagerWindData.ShapeType.Box;
		}

		public override PhysicsManagerWindData.DirectionType GetDirectionType()
		{
			return PhysicsManagerWindData.DirectionType.OneDirection;
		}

		public override bool IsAddition()
		{
			return false;
		}

		public override global::UnityEngine.Vector3 GetAreaSize()
		{
			return new global::UnityEngine.Vector3
			{
				x = float.MaxValue,
				y = float.MaxValue,
				z = float.MaxValue
			};
		}

		public override float GetAreaVolume()
		{
			return 100000000f;
		}

		public override float GetAreaLength()
		{
			return float.MaxValue;
		}

		protected override void ResetParams()
		{
			directionAngleX = 0f;
			directionAngleY = 0f;
			BezierParam bezierParam = attenuation;
			areaSize.y = float.MaxValue;
			areaSize.z = float.MaxValue;
			main = 5f;
			turbulence = 1f;
			frequency = 1f;
			areaSize.x = float.MaxValue;
			directionType = PhysicsManagerWindData.DirectionType.OneDirection;
			bezierParam.SetParam(1f, 1f, useEval: false);
		}
	}
}
