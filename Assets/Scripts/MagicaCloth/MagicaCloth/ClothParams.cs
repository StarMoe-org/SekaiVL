using System;
using System.Collections.Generic;
using UnityEngine;

namespace MagicaCloth
{
	[global::System.SerializableAttribute]
	public class ClothParams
	{
		public enum Algorithm
		{
			[global::UnityEngine.InspectorNameAttribute("Algorithm 1 (Old Style)")]
			Algorithm_1,
			[global::UnityEngine.InspectorNameAttribute("Algorithm 2")]
			Algorithm_2
		}

		public enum TeleportMode
		{
			Reset,
			Keep
		}

		public enum AdjustMode
		{
			Fixed,
			XYMove,
			XZMove,
			YZMove
		}

		public enum PenetrationMode
		{
			SurfacePenetration,
			ColliderPenetration
		}

		public enum PenetrationAxis
		{
			X,
			Y,
			Z,
			InverseX,
			InverseY,
			InverseZ
		}

		public enum ParamType
		{
			Radius,
			Mass,
			Gravity,
			Drag,
			MaxVelocity,
			WorldInfluence,
			ClampDistance,
			ClampPosition,
			ClampRotation,
			RestoreDistance,
			RestoreRotation,
			Spring,
			AdjustRotation,
			AirLine,
			TriangleBend,
			Volume,
			ColliderCollision,
			RotationInterpolation,
			DistanceDisable,
			ExternalForce,
			Penetration,
			Algorithm,
			BaseSkinning,
			Max
		}

		[global::UnityEngine.SerializeField]
		private Algorithm algorithm;

		[global::UnityEngine.SerializeField]
		private BezierParam radius = new BezierParam(0.02f, 0.02f, useEval: true, 0f, useCval: false);

		[global::UnityEngine.SerializeField]
		private BezierParam mass = new BezierParam(1f, 1f, useEval: true, 0f, useCval: false);

		[global::UnityEngine.SerializeField]
		private bool useGravity = true;

		[global::UnityEngine.SerializeField]
		private BezierParam gravity = new BezierParam(-9.8f, -9.8f, useEval: false, 0f, useCval: false);

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 gravityDirection;

		[global::UnityEngine.SerializeField]
		private bool useDrag;

		[global::UnityEngine.SerializeField]
		private BezierParam drag;

		[global::UnityEngine.SerializeField]
		private bool useMaxVelocity;

		[global::UnityEngine.SerializeField]
		private BezierParam maxVelocity;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform influenceTarget;

		[global::UnityEngine.SerializeField]
		private float maxMoveSpeed;

		[global::UnityEngine.SerializeField]
		private float maxRotationSpeed;

		[global::UnityEngine.SerializeField]
		private BezierParam worldMoveInfluence;

		[global::UnityEngine.SerializeField]
		private BezierParam worldRotationInfluence;

		[global::UnityEngine.SerializeField]
		private float massInfluence;

		[global::UnityEngine.SerializeField]
		private BezierParam depthInfluence;

		[global::UnityEngine.SerializeField]
		private float windInfluence;

		[global::UnityEngine.SerializeField]
		private float windRandomScale;

		[global::UnityEngine.SerializeField]
		private float windSynchronization;

		[global::UnityEngine.SerializeField]
		private bool useDistanceDisable;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform disableReferenceObject;

		[global::UnityEngine.SerializeField]
		private float disableDistance;

		[global::UnityEngine.SerializeField]
		private float disableFadeDistance;

		[global::UnityEngine.SerializeField]
		private bool useResetTeleport;

		[global::UnityEngine.SerializeField]
		private float teleportDistance;

		[global::UnityEngine.SerializeField]
		private float teleportRotation;

		[global::UnityEngine.SerializeField]
		private TeleportMode teleportMode;

		[global::UnityEngine.SerializeField]
		private float resetStabilizationTime;

		[global::UnityEngine.SerializeField]
		private bool useClampDistanceRatio;

		[global::UnityEngine.SerializeField]
		private float clampDistanceMinRatio;

		[global::UnityEngine.SerializeField]
		private float clampDistanceMaxRatio;

		[global::UnityEngine.SerializeField]
		private float clampDistanceVelocityInfluence;

		[global::UnityEngine.SerializeField]
		private bool useClampPositionLength;

		[global::UnityEngine.SerializeField]
		private BezierParam clampPositionLength;

		[global::UnityEngine.SerializeField]
		private float clampPositionRatioX;

		[global::UnityEngine.SerializeField]
		private float clampPositionRatioY;

		[global::UnityEngine.SerializeField]
		private float clampPositionRatioZ;

		[global::UnityEngine.SerializeField]
		private float clampPositionVelocityInfluence;

		[global::UnityEngine.SerializeField]
		private bool useClampRotation;

		[global::UnityEngine.SerializeField]
		private BezierParam clampRotationAngle;

		[global::UnityEngine.SerializeField]
		private BezierParam clampRotationAngle2;

		[global::UnityEngine.SerializeField]
		private float clampRotationVelocityLimit;

		[global::UnityEngine.SerializeField]
		private float clampRotationVelocityInfluence;

		[global::UnityEngine.SerializeField]
		private float restoreDistanceVelocityInfluence;

		[global::UnityEngine.SerializeField]
		private BezierParam structDistanceStiffness;

		[global::UnityEngine.SerializeField]
		private bool useBendDistance;

		[global::UnityEngine.SerializeField]
		private int bendDistanceMaxCount;

		[global::UnityEngine.SerializeField]
		private BezierParam bendDistanceStiffness;

		[global::UnityEngine.SerializeField]
		private bool useNearDistance;

		[global::UnityEngine.SerializeField]
		private int nearDistanceMaxCount;

		[global::UnityEngine.SerializeField]
		private float nearDistanceMaxDepth;

		[global::UnityEngine.SerializeField]
		private BezierParam nearDistanceLength;

		[global::UnityEngine.SerializeField]
		private BezierParam nearDistanceStiffness;

		[global::UnityEngine.SerializeField]
		private bool useRestoreRotation;

		[global::UnityEngine.SerializeField]
		private BezierParam restoreRotation;

		[global::UnityEngine.SerializeField]
		private BezierParam restoreRotation2;

		[global::UnityEngine.SerializeField]
		private float restoreRotationVelocityInfluence;

		[global::UnityEngine.SerializeField]
		private float restoreRotationVelocityInfluence2;

		[global::UnityEngine.SerializeField]
		private bool useSpring;

		[global::UnityEngine.SerializeField]
		private float springPower;

		[global::UnityEngine.SerializeField]
		private float springRadius;

		[global::UnityEngine.SerializeField]
		private float springScaleX;

		[global::UnityEngine.SerializeField]
		private float springScaleY;

		[global::UnityEngine.SerializeField]
		private float springScaleZ;

		[global::UnityEngine.SerializeField]
		private float springIntensity;

		[global::UnityEngine.SerializeField]
		private BezierParam springDirectionAtten;

		[global::UnityEngine.SerializeField]
		private BezierParam springDistanceAtten;

		[global::UnityEngine.SerializeField]
		private AdjustMode adjustMode;

		[global::UnityEngine.SerializeField]
		private float adjustRotationPower;

		[global::UnityEngine.SerializeField]
		private bool useTriangleBend;

		[global::UnityEngine.SerializeField]
		private BezierParam triangleBend;

		[global::UnityEngine.SerializeField]
		private BezierParam triangleBend2;

		[global::UnityEngine.SerializeField]
		internal bool useTwistCorrection;

		[global::UnityEngine.SerializeField]
		private float twistRecoveryPower;

		[global::UnityEngine.SerializeField]
		private bool useVolume;

		[global::UnityEngine.SerializeField]
		private float maxVolumeLength;

		[global::UnityEngine.SerializeField]
		private BezierParam volumeStretchStiffness;

		[global::UnityEngine.SerializeField]
		private BezierParam volumeShearStiffness;

		[global::UnityEngine.SerializeField]
		private bool useCollision;

		[global::UnityEngine.SerializeField]
		private float friction;

		[global::UnityEngine.SerializeField]
		private float staticFriction;

		[global::UnityEngine.SerializeField]
		private bool usePenetration;

		[global::UnityEngine.SerializeField]
		private PenetrationMode penetrationMode;

		[global::UnityEngine.SerializeField]
		private PenetrationAxis penetrationAxis;

		[global::UnityEngine.SerializeField]
		private float penetrationMaxDepth;

		[global::UnityEngine.SerializeField]
		private BezierParam penetrationConnectDistance;

		[global::UnityEngine.SerializeField]
		private BezierParam penetrationDistance;

		[global::UnityEngine.SerializeField]
		private BezierParam penetrationRadius;

		[global::UnityEngine.SerializeField]
		private bool useLineAvarageRotation;

		[global::UnityEngine.SerializeField]
		private bool useFixedNonRotation;

		private global::System.Collections.Generic.HashSet<global::MagicaCloth.ClothParams.ParamType> changeSet;

		public Algorithm AlgorithmType
		{
			get
			{
				return algorithm;
			}
			set
			{
				algorithm = value;
			}
		}

		public bool UseGravity => useGravity;

		public global::UnityEngine.Vector3 GravityDirection
		{
			get
			{
				return gravityDirection;
			}
			set
			{
				gravityDirection = value;
			}
		}

		public bool UseDrag => useDrag;

		public bool UseMaxVelocity => useMaxVelocity;

		public float MassInfluence
		{
			get
			{
				return massInfluence;
			}
			set
			{
				massInfluence = value;
			}
		}

		public float WindInfluence
		{
			get
			{
				return windInfluence;
			}
			set
			{
				windInfluence = value;
			}
		}

		public float WindRandomScale
		{
			get
			{
				return windRandomScale;
			}
			set
			{
				windRandomScale = value;
			}
		}

		public float WindSynchronization
		{
			get
			{
				return windSynchronization;
			}
			set
			{
				windSynchronization = value;
			}
		}

		public float MaxMoveSpeed
		{
			get
			{
				return maxMoveSpeed;
			}
			set
			{
				maxMoveSpeed = value;
			}
		}

		public float MaxRotationSpeed
		{
			get
			{
				return maxRotationSpeed;
			}
			set
			{
				maxRotationSpeed = value;
			}
		}

		public bool UseResetTeleport
		{
			get
			{
				return useResetTeleport;
			}
			set
			{
				useResetTeleport = value;
			}
		}

		public float TeleportDistance
		{
			get
			{
				return teleportDistance;
			}
			set
			{
				teleportDistance = value;
			}
		}

		public float TeleportRotation
		{
			get
			{
				return teleportRotation;
			}
			set
			{
				teleportRotation = value;
			}
		}

		public TeleportMode TeleportResetMode
		{
			get
			{
				return teleportMode;
			}
			set
			{
				teleportMode = value;
			}
		}

		public float ResetStabilizationTime
		{
			get
			{
				return resetStabilizationTime;
			}
			set
			{
				resetStabilizationTime = value;
			}
		}

		public bool UseDistanceDisable
		{
			get
			{
				return useDistanceDisable;
			}
			set
			{
				useDistanceDisable = value;
			}
		}

		public global::UnityEngine.Transform DisableReferenceObject
		{
			get
			{
				return disableReferenceObject;
			}
			set
			{
				disableReferenceObject = value;
			}
		}

		public float DisableDistance
		{
			get
			{
				return disableDistance;
			}
			set
			{
				disableDistance = value;
			}
		}

		public float DisableFadeDistance
		{
			get
			{
				return disableFadeDistance;
			}
			set
			{
				disableFadeDistance = value;
			}
		}

		public bool UseClampDistanceRatio => useClampDistanceRatio;

		public float ClampDistanceMinRatio
		{
			get
			{
				if (useClampDistanceRatio)
				{
					return clampDistanceMinRatio;
				}
				return 0f;
			}
		}

		public float ClampDistanceMaxRatio
		{
			get
			{
				if (useClampDistanceRatio)
				{
					return clampDistanceMaxRatio;
				}
				return 0f;
			}
		}

		public float ClampDistanceVelocityInfluence
		{
			get
			{
				if (useClampDistanceRatio)
				{
					return clampDistanceVelocityInfluence;
				}
				return 1f;
			}
		}

		public bool UseClampPositionLength => useClampPositionLength;

		public global::UnityEngine.Vector3 ClampPositionAxisRatio
		{
			get
			{
				float x = clampPositionRatioX;
				float y = clampPositionRatioY;
				float z = clampPositionRatioZ;
				return new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
			}
		}

		public float ClampPositionVelocityInfluence
		{
			get
			{
				if (useClampPositionLength)
				{
					return clampPositionVelocityInfluence;
				}
				return 1f;
			}
		}

		public bool UseClampRotation => useClampRotation;

		public float ClampRotationVelocityInfluence
		{
			get
			{
				if (useClampRotation)
				{
					return clampRotationVelocityInfluence;
				}
				return 1f;
			}
		}

		public float RestoreDistanceVelocityInfluence => restoreDistanceVelocityInfluence;

		public bool UseBendDistance => useBendDistance;

		public int BendDistanceMaxCount => bendDistanceMaxCount;

		public bool UseNearDistance => useNearDistance;

		public int NearDistanceMaxCount => nearDistanceMaxCount;

		public float NearDistanceMaxDepth => nearDistanceMaxDepth;

		public bool UseRestoreRotation => useRestoreRotation;

		public bool UseSpring
		{
			get
			{
				return useSpring;
			}
			set
			{
				useSpring = value;
			}
		}

		public float SpringPowr
		{
			get
			{
				return springPower;
			}
			set
			{
				springPower = value;
			}
		}

		public float SpringRadius => springRadius;

		public global::UnityEngine.Vector3 SpringRadiusScale
		{
			get
			{
				float x = springScaleX;
				float y = springScaleY;
				float z = springScaleZ;
				return new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
			}
		}

		public float SpringIntensity => springIntensity;

		public AdjustMode AdjustRotationMode => adjustMode;

		public global::UnityEngine.Vector3 AdjustRotationVector
		{
			get
			{
				float num = adjustRotationPower;
				float x = global::UnityEngine.Vector3.one.x;
				float y = global::UnityEngine.Vector3.one.y;
				float z = global::UnityEngine.Vector3.one.z;
				return new global::UnityEngine.Vector3
				{
					x = x * num,
					y = y * num,
					z = z * num
				};
			}
		}

		public bool UseTriangleBend => useTriangleBend;

		internal float TwistRecoveryPower => twistRecoveryPower;

		public bool UseVolume => useVolume;

		public bool UseCollision => useCollision;

		public float DynamicFriction => friction;

		public float StaticFriction => staticFriction;

		public bool UsePenetration
		{
			get
			{
				return usePenetration;
			}
			set
			{
				usePenetration = value;
			}
		}

		public float PenetrationMaxDepth => penetrationMaxDepth;

		public bool UseLineAvarageRotation => useLineAvarageRotation;

		public bool UseFixedNonRotation => useFixedNonRotation;

		public void SetChangeParam(ParamType ptype)
		{
			changeSet.Add(ptype);
		}

		public bool ChangedParam(ParamType ptype)
		{
			return changeSet.Contains(ptype);
		}

		public void ClearChangeParam()
		{
			changeSet.Clear();
		}

		public int GetParamHash(BaseCloth cloth, ParamType ptype)
		{
			int num;
			if ((uint)(ptype + -5) > 16u)
			{
				num = 0;
			}
			else
			{
				bool flag;
				switch (ptype + -5)
				{
				case ParamType.ClampPosition:
					num = 0;
					break;
				case ParamType.ClampRotation:
					num = 0;
					break;
				case ParamType.RestoreRotation:
					num = 0;
					break;
				case ParamType.AdjustRotation:
					num = 0;
					break;
				case ParamType.AirLine:
					num = 0;
					break;
				case ParamType.TriangleBend:
					num = 0;
					break;
				case ParamType.ColliderCollision:
					num = algorithm.GetDataHash();
					break;
				case ParamType.Volume:
				{
					bool flag2 = usePenetration;
					if (!flag2)
					{
						goto IL_0900;
					}
					int dataHash2 = flag2.GetDataHash();
					int dataHash3 = this.penetrationMode.GetDataHash();
					PenetrationMode penetrationMode = this.penetrationMode;
					if (penetrationMode != PenetrationMode.SurfacePenetration)
					{
						num = dataHash3 + dataHash2;
					}
					else
					{
						int dataHash4 = penetrationMaxDepth.GetDataHash();
						int dataHash5 = penetrationAxis.GetDataHash();
						penetrationMode = this.penetrationMode;
						num = dataHash4 + (dataHash3 + dataHash2) + dataHash5;
					}
					if (penetrationMode == PenetrationMode.ColliderPenetration)
					{
						num = penetrationMaxDepth.GetDataHash() + num + penetrationConnectDistance.GetDataHash() + cloth.TeamData.ColliderList.GetDataHash() + cloth.TeamData.PenetrationIgnoreColliderList.GetDataHash();
					}
					break;
				}
				case ParamType.Spring:
					if (!useCollision)
					{
						goto IL_0900;
					}
					return cloth.TeamData.ColliderList.GetDataHash();
				case ParamType.RestoreDistance:
				{
					if (!useTriangleBend)
					{
						goto IL_0900;
					}
					int dataHash8 = algorithm.GetDataHash();
					num = useTriangleBend.GetDataHash() + dataHash8 + useTwistCorrection.GetDataHash();
					break;
				}
				case ParamType.ClampDistance:
				{
					bool flag5 = useSpring;
					if (!flag5)
					{
						goto IL_0900;
					}
					int dataHash7 = flag5.GetDataHash();
					num = springRadius.GetDataHash() + dataHash7 + springScaleX.GetDataHash() + springScaleY.GetDataHash() + springScaleZ.GetDataHash() + springDirectionAtten.GetDataHash() + springDistanceAtten.GetDataHash() + springIntensity.GetDataHash();
					break;
				}
				case ParamType.WorldInfluence:
				{
					if (!useRestoreRotation)
					{
						goto IL_0900;
					}
					int dataHash = algorithm.GetDataHash();
					num = useRestoreRotation.GetDataHash() + dataHash;
					break;
				}
				case ParamType.MaxVelocity:
				{
					bool flag3 = useBendDistance;
					if (flag3)
					{
						int dataHash6 = flag3.GetDataHash();
						num = bendDistanceMaxCount.GetDataHash() + dataHash6;
					}
					else
					{
						num = 0;
					}
					bool flag4 = useNearDistance;
					if (flag4)
					{
						num = flag4.GetDataHash() + num + nearDistanceMaxCount.GetDataHash() + nearDistanceMaxDepth.GetDataHash();
					}
					break;
				}
				case ParamType.Drag:
				{
					if (!useClampRotation)
					{
						goto IL_0900;
					}
					int dataHash = algorithm.GetDataHash();
					num = useClampRotation.GetDataHash() + dataHash;
					break;
				}
				case ParamType.Gravity:
					flag = useClampPositionLength;
					if (flag)
					{
						goto IL_0894;
					}
					goto IL_0900;
				case ParamType.Mass:
					flag = useClampDistanceRatio;
					if (!flag)
					{
						goto IL_0900;
					}
					goto IL_0894;
				default:
					{
						if (!influenceTarget)
						{
							goto IL_0900;
						}
						return influenceTarget.GetDataHash();
					}
					IL_0894:
					num = flag.GetDataHash();
					break;
					IL_0900:
					num = 0;
					break;
				}
			}
			return num;
		}

		public void SetRadius(float sval, float eval)
		{
			radius.SetParam(sval, eval);
		}

		public float GetRadius(float depth)
		{
			return radius.Evaluate(depth);
		}

		public BezierParam GetRadius()
		{
			return radius;
		}

		public void SetMass(float sval, float eval, bool useEval = true, float cval = 0f, bool useCval = false)
		{
			mass.SetParam(sval, eval, useEval, cval, useCval);
		}

		public BezierParam GetMass()
		{
			return mass;
		}

		public void SetGravity(bool sw, float sval = -9.8f, float eval = -9.8f)
		{
			BezierParam bezierParam = gravity;
			useGravity = sw;
			bezierParam.SetParam(sval, eval);
		}

		public BezierParam GetGravity()
		{
			if (useGravity)
			{
				return gravity;
			}
			return new BezierParam(0f);
		}

		public void SetDrag(bool sw, float sval = 0.015f, float eval = 0.015f)
		{
			BezierParam bezierParam = drag;
			useDrag = sw;
			bezierParam.SetParam(sval, eval);
		}

		public BezierParam GetDrag()
		{
			if (useDrag)
			{
				return drag;
			}
			return new BezierParam(0f);
		}

		public void SetMaxVelocity(bool sw, float sval = 3f, float eval = 3f)
		{
			BezierParam bezierParam = maxVelocity;
			useMaxVelocity = sw;
			bezierParam.SetParam(sval, eval);
		}

		public BezierParam GetMaxVelocity()
		{
			if (useMaxVelocity)
			{
				return maxVelocity;
			}
			return new BezierParam(1000f);
		}

		public void SetExternalForce(float massInfluence, float windInfluence, float windRandomScale, float windSynchronization)
		{
			this.massInfluence = massInfluence;
			this.windInfluence = windInfluence;
			this.windRandomScale = windRandomScale;
			this.windSynchronization = windSynchronization;
		}

		public BezierParam GetDepthInfluence()
		{
			return depthInfluence;
		}

		public void SetWorldInfluence(float maxspeed, float moveval, float rotval)
		{
			BezierParam bezierParam = worldMoveInfluence;
			maxMoveSpeed = maxspeed;
			bezierParam.SetParam(moveval, moveval, useEval: false);
			worldRotationInfluence.SetParam(rotval, rotval, useEval: false);
		}

		public BezierParam GetWorldMoveInfluence()
		{
			return worldMoveInfluence;
		}

		public BezierParam GetWorldRotationInfluence()
		{
			return worldRotationInfluence;
		}

		public global::UnityEngine.Transform GetInfluenceTarget()
		{
			return influenceTarget;
		}

		public void SetInfluenceTarget(global::UnityEngine.Transform t)
		{
			influenceTarget = t;
		}

		public void SetTeleport(bool sw, float distance = 0.2f, float rotation = 45f, TeleportMode mode = TeleportMode.Reset)
		{
			teleportDistance = distance;
			teleportRotation = rotation;
			useResetTeleport = sw;
			teleportMode = mode;
		}

		public void SetDistanceDisable(bool sw, float distance = 20f, float fadeDistance = 5f, global::UnityEngine.Transform referenceObject = null)
		{
			disableReferenceObject = referenceObject;
			useDistanceDisable = sw;
			disableDistance = distance;
			disableFadeDistance = fadeDistance;
		}

		public void SetClampDistanceRatio(bool sw, float minval = 0.1f, float maxval = 1.05f, float influence = 0.2f)
		{
			clampDistanceMinRatio = minval;
			clampDistanceMaxRatio = maxval;
			useClampDistanceRatio = sw;
			clampDistanceVelocityInfluence = influence;
		}

		public void SetClampPositionLength(bool sw, float sval = 0.03f, float eval = 0.2f, float ratioX = 1f, float ratioY = 1f, float ratioZ = 1f, float influence = 0.2f)
		{
			BezierParam bezierParam = clampPositionLength;
			useClampPositionLength = sw;
			bezierParam.SetParam(sval, eval);
			clampPositionRatioX = ratioX;
			clampPositionRatioY = ratioY;
			clampPositionRatioZ = ratioZ;
			clampPositionVelocityInfluence = influence;
		}

		public BezierParam GetClampPositionLength()
		{
			return clampPositionLength;
		}

		public void SetClampRotationAngle(bool sw, float sval = 0f, float eval = 180f, float influence = 0.2f)
		{
			BezierParam bezierParam = clampRotationAngle;
			useClampRotation = sw;
			bezierParam.SetParam(sval, eval);
			clampRotationAngle2.SetParam(sval, eval);
			clampRotationVelocityInfluence = influence;
		}

		public BezierParam GetClampRotationAngle(Algorithm algo)
		{
			return (algo != Algorithm.Algorithm_2) ? clampRotationAngle : clampRotationAngle2;
		}

		public float GetClampRotationVelocityLimit(Algorithm algo)
		{
			if (useClampRotation)
			{
				if (algo == Algorithm.Algorithm_2)
				{
					return 1f;
				}
				return clampRotationVelocityLimit;
			}
			return 0f;
		}

		public void SetRestoreDistance(float influence = 1f, float structStiffness = 1f)
		{
			BezierParam bezierParam = structDistanceStiffness;
			restoreDistanceVelocityInfluence = influence;
			bezierParam.SetParam(structStiffness, structStiffness, useEval: false);
		}

		public BezierParam GetStructDistanceStiffness()
		{
			return structDistanceStiffness;
		}

		public BezierParam GetBendDistanceStiffness()
		{
			return bendDistanceStiffness;
		}

		public BezierParam GetNearDistanceLength()
		{
			return nearDistanceLength;
		}

		public BezierParam GetNearDistanceStiffness()
		{
			return nearDistanceStiffness;
		}

		public void SetRestoreRotation(bool sw, float sval = 0.02f, float eval = 0.001f, float influence = 0.3f)
		{
			BezierParam bezierParam = restoreRotation;
			useRestoreRotation = sw;
			bezierParam.SetParam(sval, eval);
			restoreRotation2.SetParam(sval, eval);
			restoreRotationVelocityInfluence = influence;
			restoreRotationVelocityInfluence2 = influence;
		}

		public BezierParam GetRestoreRotationPower(Algorithm algo)
		{
			return (algo != Algorithm.Algorithm_2) ? restoreRotation : restoreRotation2;
		}

		public float GetRestoreRotationVelocityInfluence(Algorithm algo)
		{
			float num = restoreRotationVelocityInfluence2;
			float num2 = restoreRotationVelocityInfluence;
			return (algo != Algorithm.Algorithm_2) ? num2 : num;
		}

		public void SetSpring(bool sw, float power = 0f, float r = 0f, float sclx = 1f, float scly = 1f, float sclz = 1f, float intensity = 1f)
		{
			springPower = power;
			springRadius = r;
			springScaleX = sclx;
			springScaleY = scly;
			springScaleZ = sclz;
			useSpring = sw;
			springIntensity = intensity;
		}

		public void SetSpringDirectionAtten(float sval, float eval, float cval)
		{
			springDirectionAtten.SetParam(sval, eval, useEval: true, cval, useCval: true);
		}

		public void SetSpringDistanceAtten(float sval, float eval, float cval)
		{
			springDistanceAtten.SetParam(sval, eval, useEval: true, cval, useCval: true);
		}

		public float GetSpringPower()
		{
			if (useSpring)
			{
				return springPower;
			}
			return 0f;
		}

		public float GetSpringDirectionAtten(float ratio)
		{
			return springDirectionAtten.Evaluate(ratio);
		}

		public float GetSpringDistanceAtten(float ratio)
		{
			return springDistanceAtten.Evaluate(ratio);
		}

		public void SetAdjustRotation(AdjustMode amode = AdjustMode.Fixed, float power = 0f)
		{
			adjustMode = amode;
			adjustRotationPower = power;
		}

		public void SetTriangleBend(bool sw, float sval = 1f, float eval = 1f)
		{
			BezierParam bezierParam = triangleBend;
			useTriangleBend = sw;
			bezierParam.SetParam(sval, eval);
			triangleBend2.SetParam(sval, eval);
		}

		public BezierParam GetTriangleBendStiffness(Algorithm algo)
		{
			return (algo != Algorithm.Algorithm_2) ? triangleBend : triangleBend2;
		}

		internal bool GetUseTwistCorrection(Algorithm algo)
		{
			if (algo == Algorithm.Algorithm_2)
			{
				return useTwistCorrection;
			}
			return false;
		}

		public void SetVolume(bool sw, float maxLength = 0.05f, float stiffness = 0.5f, float shear = 0.5f)
		{
			BezierParam bezierParam = volumeShearStiffness;
			useVolume = sw;
			maxVolumeLength = maxLength;
			bezierParam.SetParam(stiffness, stiffness, useEval: false);
			volumeShearStiffness.SetParam(shear, shear, useEval: false);
		}

		public float GetMaxVolumeLength()
		{
			if (useVolume)
			{
				return maxVolumeLength;
			}
			return 0f;
		}

		public BezierParam GetVolumeStretchStiffness()
		{
			return volumeStretchStiffness;
		}

		public BezierParam GetVolumeShearStiffness()
		{
			return volumeShearStiffness;
		}

		public void SetCollision(bool sw, float dynamicFriction = 0.1f, float staticFriction = 0.03f)
		{
			friction = dynamicFriction;
			useCollision = sw;
			this.staticFriction = staticFriction;
		}

		public PenetrationMode GetPenetrationMode()
		{
			return penetrationMode;
		}

		public PenetrationAxis GetPenetrationAxis()
		{
			return penetrationAxis;
		}

		public BezierParam GetPenetrationConnectDistance()
		{
			return penetrationConnectDistance;
		}

		public BezierParam GetPenetrationRadius()
		{
			return penetrationRadius;
		}

		public BezierParam GetPenetrationDistance()
		{
			return penetrationDistance;
		}

		public void ConvertToLatestAlgorithmParameter()
		{
			clampRotationAngle2 = clampRotationAngle.Clone();
			restoreRotation2 = restoreRotation.Clone();
			float num = restoreRotationVelocityInfluence;
			BezierParam bezierParam = triangleBend;
			restoreRotationVelocityInfluence2 = num;
			triangleBend2 = bezierParam.Clone();
		}

		public ClothParams()
		{
			gravityDirection.z = 0f;
			useDrag = true;
			gravityDirection.x = 0f;
			gravityDirection.y = 1f;
			drag = new BezierParam(0.02f, 0.02f, useEval: true, 0f, useCval: false);
			useMaxVelocity = true;
			maxVelocity = new BezierParam(3f, 3f, useEval: false, 0f, useCval: false);
			maxMoveSpeed = 3f;
			maxRotationSpeed = 720f;
			worldMoveInfluence = new BezierParam(0.5f, 0.5f, useEval: false, 0f, useCval: false);
			worldRotationInfluence = new BezierParam(1f, 1f, useEval: false, 0f, useCval: false);
			massInfluence = 0.3f;
			depthInfluence = new BezierParam(0.1f, 1f, useEval: true, 0.5f, useCval: true);
			windInfluence = 1f;
			windRandomScale = 0.7f;
			teleportDistance = 0.2f;
			teleportRotation = 45f;
			disableDistance = 20f;
			disableFadeDistance = 5f;
			useClampDistanceRatio = true;
			windSynchronization = 0.6f;
			resetStabilizationTime = 0.1f;
			clampDistanceMinRatio = 0.7f;
			clampDistanceMaxRatio = 1.05f;
			clampDistanceVelocityInfluence = 0.1f;
			clampPositionLength = new BezierParam(0.03f, 0.2f, useEval: true, 0f, useCval: false);
			clampPositionRatioX = 1f;
			clampPositionRatioY = 1f;
			clampPositionRatioZ = 1f;
			clampPositionVelocityInfluence = 0.2f;
			clampRotationAngle = new BezierParam(0f, 45f, useEval: true, 0f, useCval: false);
			clampRotationAngle2 = new BezierParam(0f, 45f, useEval: true, 0f, useCval: false);
			restoreDistanceVelocityInfluence = 1f;
			clampRotationVelocityLimit = 1f;
			clampRotationVelocityInfluence = 0.2f;
			structDistanceStiffness = new BezierParam(1f, 1f, useEval: false, 0f, useCval: false);
			bendDistanceMaxCount = 2;
			bendDistanceStiffness = new BezierParam(0.5f, 0.5f, useEval: false, 0f, useCval: false);
			nearDistanceMaxCount = 3;
			nearDistanceMaxDepth = 1f;
			nearDistanceLength = new BezierParam(0.1f, 0.1f, useEval: true, 0f, useCval: false);
			nearDistanceStiffness = new BezierParam(0.3f, 0.3f, useEval: false, 0f, useCval: false);
			restoreRotation = new BezierParam(0.05f, 0.005f, useEval: true, 0f, useCval: false);
			restoreRotation2 = new BezierParam(0.05f, 0.005f, useEval: true, 0f, useCval: false);
			restoreRotationVelocityInfluence = 0.2f;
			restoreRotationVelocityInfluence2 = 0.2f;
			springPower = 0.017f;
			springRadius = 0.1f;
			springScaleX = 1f;
			springScaleY = 1f;
			springScaleZ = 1f;
			springIntensity = 1f;
			springDirectionAtten = new BezierParam(1f, 0f, useEval: true, 0.234f, useCval: true);
			springDistanceAtten = new BezierParam(1f, 0f, useEval: true, 0.395f, useCval: true);
			adjustRotationPower = 5f;
			triangleBend = new BezierParam(1f, 1f, useEval: true, 0f, useCval: false);
			triangleBend2 = new BezierParam(1f, 1f, useEval: true, 0f, useCval: false);
			twistRecoveryPower = 0.2f;
			maxVolumeLength = 0.1f;
			volumeStretchStiffness = new BezierParam(0.5f, 0.5f, useEval: true, 0f, useCval: false);
			volumeShearStiffness = new BezierParam(0.5f, 0.5f, useEval: true, 0f, useCval: false);
			friction = 0.1f;
			staticFriction = 0.03f;
			penetrationAxis = PenetrationAxis.InverseZ;
			penetrationMaxDepth = 1f;
			penetrationConnectDistance = new BezierParam(0.1f, 0.2f, useEval: true, 0f, useCval: false);
			penetrationDistance = new BezierParam(0.02f, 0.05f, useEval: true, 0f, useCval: false);
			penetrationRadius = new BezierParam(0.3f, 1f, useEval: true, 0f, useCval: false);
			useLineAvarageRotation = true;
			changeSet = new global::System.Collections.Generic.HashSet<global::MagicaCloth.ClothParams.ParamType>();
		}
	}
}
