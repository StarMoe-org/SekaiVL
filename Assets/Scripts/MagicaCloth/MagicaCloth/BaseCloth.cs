using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public abstract class BaseCloth : PhysicsTeam
	{
		[global::UnityEngine.SerializeField]
		protected ClothParams clothParams = new ClothParams();

		[global::UnityEngine.SerializeField]
		protected global::System.Collections.Generic.List<int> clothParamDataHashList = new global::System.Collections.Generic.List<int>();

		[global::UnityEngine.SerializeField]
		private ClothData clothData;

		[global::UnityEngine.SerializeField]
		protected int clothDataHash;

		[global::UnityEngine.SerializeField]
		protected int clothDataVersion;

		[global::UnityEngine.SerializeField]
		private SelectionData clothSelection;

		[global::UnityEngine.SerializeField]
		private int clothSelectionHash;

		[global::UnityEngine.SerializeField]
		private int clothSelectionVersion;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.Renderer> cullRendererList = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();

		protected ClothSetup setup = new ClothSetup();

		private float oldBlendRatio = -1f;

		private TeamUpdateMode oldUpdateMode;

		private TeamCullingMode oldCullingMode;

		private bool oldUseAnimatedDistance;

		public float BlendWeight
		{
			get
			{
				return UserBlendWeight;
			}
			set
			{
				UserBlendWeight = value;
			}
		}

		public global::UnityEngine.Vector3 Gravity_GravityDirection
		{
			get
			{
				return clothParams.GravityDirection;
			}
			set
			{
				clothParams.GravityDirection = value;
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetGravityDirection(teamId, value);
				}
			}
		}

		public bool DistanceDisable_Active
		{
			get
			{
				return clothParams.UseDistanceDisable;
			}
			set
			{
				clothParams.UseDistanceDisable = value;
			}
		}

		public global::UnityEngine.Transform DistanceDisable_ReferenceObject
		{
			get
			{
				return clothParams.DisableReferenceObject;
			}
			set
			{
				clothParams.DisableReferenceObject = value;
			}
		}

		public float DistanceDisable_Distance
		{
			get
			{
				return clothParams.DisableDistance;
			}
			set
			{
				ClothParams clothParams = this.clothParams;
				float num = 0f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				clothParams.DisableDistance = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num2)) : ((!(value > num)) ? num : value))))));
			}
		}

		public float DistanceDisable_FadeDistance
		{
			get
			{
				return clothParams.DisableFadeDistance;
			}
			set
			{
				ClothParams clothParams = this.clothParams;
				float num = 0f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				clothParams.DisableFadeDistance = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num2)) : ((!(value > num)) ? num : value))))));
			}
		}

		public float ExternalForce_WindInfluence
		{
			get
			{
				return clothParams.WindInfluence;
			}
			set
			{
				this.clothParams.WindInfluence = value;
				if (IsValid())
				{
					PhysicsManagerTeamData team = CreateSingleton<MagicaPhysicsManager>.Instance.Team;
					ClothParams clothParams = this.clothParams;
					team.SetExternalForce(teamId, windRandomScale: clothParams.WindRandomScale, windSynchronization: clothParams.WindSynchronization, windInfluence: clothParams.WindInfluence, massInfluence: clothParams.MassInfluence);
				}
			}
		}

		public float ExternalForce_WindRandomScale
		{
			get
			{
				return clothParams.WindRandomScale;
			}
			set
			{
				this.clothParams.WindRandomScale = value;
				if (IsValid())
				{
					PhysicsManagerTeamData team = CreateSingleton<MagicaPhysicsManager>.Instance.Team;
					ClothParams clothParams = this.clothParams;
					team.SetExternalForce(teamId, windRandomScale: clothParams.WindRandomScale, windSynchronization: clothParams.WindSynchronization, windInfluence: clothParams.WindInfluence, massInfluence: clothParams.MassInfluence);
				}
			}
		}

		public float WorldInfluence_MaxMoveSpeed
		{
			get
			{
				return clothParams.MaxMoveSpeed;
			}
			set
			{
				ClothParams clothParams = this.clothParams;
				float num = 0f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				clothParams.MaxMoveSpeed = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num2)) : ((!(value > num)) ? num : value))))));
				if (IsValid())
				{
					PhysicsManagerTeamData team = CreateSingleton<MagicaPhysicsManager>.Instance.Team;
					ClothParams clothParams2 = this.clothParams;
					team.SetWorldInfluence(teamId, moveInfluence: clothParams2.GetWorldMoveInfluence(), rotInfluence: clothParams2.GetWorldRotationInfluence(), maxSpeed: clothParams2.MaxMoveSpeed, maxRotationSpeed: clothParams2.MaxRotationSpeed);
				}
			}
		}

		public bool WorldInfluence_ResetAfterTeleport
		{
			get
			{
				return clothParams.UseResetTeleport;
			}
			set
			{
				this.clothParams.UseResetTeleport = value;
				if (IsValid())
				{
					PhysicsManagerTeamData team = CreateSingleton<MagicaPhysicsManager>.Instance.Team;
					ClothParams clothParams = this.clothParams;
					team.SetAfterTeleport(teamId, teleportMode: clothParams.TeleportResetMode, teleportDistance: clothParams.TeleportDistance, teleportRotation: clothParams.TeleportRotation, resetTeleport: clothParams.UseResetTeleport);
				}
			}
		}

		public float WorldInfluence_TeleportDistance
		{
			get
			{
				return clothParams.TeleportDistance;
			}
			set
			{
				this.clothParams.TeleportDistance = value;
				if (IsValid())
				{
					PhysicsManagerTeamData team = CreateSingleton<MagicaPhysicsManager>.Instance.Team;
					ClothParams clothParams = this.clothParams;
					team.SetAfterTeleport(teamId, teleportMode: clothParams.TeleportResetMode, teleportDistance: clothParams.TeleportDistance, teleportRotation: clothParams.TeleportRotation, resetTeleport: clothParams.UseResetTeleport);
				}
			}
		}

		public float WorldInfluence_TeleportRotation
		{
			get
			{
				return clothParams.TeleportRotation;
			}
			set
			{
				this.clothParams.TeleportRotation = value;
				if (IsValid())
				{
					PhysicsManagerTeamData team = CreateSingleton<MagicaPhysicsManager>.Instance.Team;
					ClothParams clothParams = this.clothParams;
					team.SetAfterTeleport(teamId, teleportMode: clothParams.TeleportResetMode, teleportDistance: clothParams.TeleportDistance, teleportRotation: clothParams.TeleportRotation, resetTeleport: clothParams.UseResetTeleport);
				}
			}
		}

		public ClothParams.TeleportMode WorldInfluence_TeleportMode
		{
			get
			{
				return clothParams.TeleportResetMode;
			}
			set
			{
				this.clothParams.TeleportResetMode = value;
				if (IsValid())
				{
					PhysicsManagerTeamData team = CreateSingleton<MagicaPhysicsManager>.Instance.Team;
					ClothParams clothParams = this.clothParams;
					team.SetAfterTeleport(teamId, teleportMode: clothParams.TeleportResetMode, teleportDistance: clothParams.TeleportDistance, teleportRotation: clothParams.TeleportRotation, resetTeleport: clothParams.UseResetTeleport);
				}
			}
		}

		public float WorldInfluence_StabilizationTime
		{
			get
			{
				return clothParams.ResetStabilizationTime;
			}
			set
			{
				ClothParams clothParams = this.clothParams;
				float num = 0f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				clothParams.ResetStabilizationTime = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num2)) : ((!(value > num)) ? num : value))))));
				if (IsValid())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetStabilizationTime(teamId, this.clothParams.ResetStabilizationTime);
				}
			}
		}

		public bool ColliderCollision_Active
		{
			get
			{
				return clothParams.UseCollision;
			}
			set
			{
				ClothParams clothParams = this.clothParams;
				clothParams.SetCollision(value, clothParams.DynamicFriction, clothParams.StaticFriction);
				if (IsValid())
				{
					PhysicsManagerCompute compute = CreateSingleton<MagicaPhysicsManager>.Instance.Compute;
					ClothParams clothParams2 = this.clothParams;
					compute.Collision.ChangeParam(teamId, clothParams2.UseCollision);
				}
			}
		}

		public bool Penetration_Active
		{
			get
			{
				return clothParams.UsePenetration;
			}
			set
			{
				this.clothParams.UsePenetration = value;
				if (IsValid())
				{
					PhysicsManagerCompute compute = CreateSingleton<MagicaPhysicsManager>.Instance.Compute;
					ClothParams clothParams = this.clothParams;
					compute.Penetration.ChangeParam(teamId, maxDepth: clothParams.PenetrationMaxDepth, radius: clothParams.GetPenetrationRadius(), distance: clothParams.GetPenetrationDistance(), active: clothParams.UsePenetration);
				}
			}
		}

		public bool Spring_Active
		{
			get
			{
				return clothParams.UseSpring;
			}
			set
			{
				this.clothParams.UseSpring = value;
				if (IsValid())
				{
					PhysicsManagerCompute compute = CreateSingleton<MagicaPhysicsManager>.Instance.Compute;
					ClothParams clothParams = this.clothParams;
					compute.Spring.ChangeParam(teamId, clothParams.UseSpring, clothParams.GetSpringPower());
				}
			}
		}

		public float Spring_Power
		{
			get
			{
				return clothParams.SpringPowr;
			}
			set
			{
				this.clothParams.SpringPowr = value;
				if (IsValid())
				{
					PhysicsManagerCompute compute = CreateSingleton<MagicaPhysicsManager>.Instance.Compute;
					ClothParams clothParams = this.clothParams;
					compute.Spring.ChangeParam(teamId, clothParams.UseSpring, clothParams.GetSpringPower());
				}
			}
		}

		public ClothParams Params => clothParams;

		public ClothData ClothData
		{
			get
			{
				return clothData;
			}
			set
			{
				clothData = value;
			}
		}

		public SelectionData ClothSelection => clothSelection;

		public ClothSetup Setup => setup;

		public void ResetCloth()
		{
			ResetClothInternal(clothParams.TeleportResetMode, -1f);
		}

		public void ResetCloth(float resetStabilizationTime)
		{
			ClothParams.TeleportMode teleportResetMode = clothParams.TeleportResetMode;
			float num = 0f;
			uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(resetStabilizationTime);
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
			ResetClothInternal(teleportResetMode, (resetStabilizationTime == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num2)) : ((!(resetStabilizationTime > num)) ? num : resetStabilizationTime))))));
		}

		public void ResetCloth(ClothParams.TeleportMode teleportMode, float resetStabilizationTime = -1f)
		{
			ResetClothInternal(teleportMode, resetStabilizationTime);
		}

		public void SetTimeScale(float timeScale)
		{
			if (IsValid())
			{
				PhysicsManagerTeamData team = CreateSingleton<MagicaPhysicsManager>.Instance.Team;
				int num = teamId;
				float timeScale2;
				if (!(timeScale < 0f))
				{
					float num2 = 1f;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(timeScale);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					timeScale2 = ((timeScale == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(timeScale < num2)) ? num2 : timeScale))))));
				}
				else
				{
					timeScale2 = 0f;
				}
				team.SetTimeScale(num, timeScale2);
			}
		}

		public float GetTimeScale()
		{
			if (IsValid())
			{
				return CreateSingleton<MagicaPhysicsManager>.Instance.Team.GetTimeScale(teamId);
			}
			return 1f;
		}

		public void AddForce(global::UnityEngine.Vector3 force, PhysicsManagerTeamData.ForceMode mode)
		{
			if (IsValid() && IsActive())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetImpactForce(teamId, force, mode);
			}
		}

		public void AddCollider(ColliderComponent collider)
		{
			Init();
			if (IsValid() && (bool)collider && collider.CreateColliderParticle(teamId).IsValid())
			{
				teamData.AddCollider(collider);
			}
		}

		public void RemoveCollider(ColliderComponent collider)
		{
			if (IsValid() && (bool)collider)
			{
				collider.RemoveColliderParticle(teamId);
				teamData.RemoveCollider(collider);
			}
		}

		public void SetUpdateMode(TeamUpdateMode updateMode)
		{
			UpdateMode = updateMode;
		}

		public void SetCullingMode(TeamCullingMode cullingMode)
		{
			CullingMode = cullingMode;
		}

		public void Radius_SetRadius(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam radius = clothParams.GetRadius();
			float num = 0.001f;
			uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(startVal);
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
			float startVal2 = ((startVal == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num2)) : ((!(startVal > num)) ? num : startVal))))));
			float num4 = 0.001f;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(endVal);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			BezierParam bezierParam = radius.AutoSetup(startVal2, (endVal == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(endVal > num4)) ? num4 : endVal))))), curveVal);
			MagicaPhysicsManager instance = CreateSingleton<MagicaPhysicsManager>.Instance;
			if (particleChunk.dataLength < 1)
			{
				return;
			}
			int num7 = 0;
			while (true)
			{
				int startIndex = particleChunk.startIndex;
				float num8 = bezierParam.Evaluate(instance.Particle.depthList[num7 + startIndex]);
				instance.Particle.SetRadius(num7 + startIndex, new global::Unity.Mathematics.float3
				{
					x = num8,
					y = num8,
					z = num8
				});
				if (num7 + 1 >= particleChunk.dataLength)
				{
					break;
				}
				num7++;
			}
		}

		public void Mass_SetMass(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam mass = this.clothParams.GetMass();
			float num = 1f;
			uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(startVal);
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
			float startVal2 = ((startVal == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num2)) : ((!(startVal > num)) ? num : startVal))))));
			float num4 = 1f;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(endVal);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			BezierParam mass2 = mass.AutoSetup(startVal2, (endVal == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(endVal > num4)) ? num4 : endVal))))), curveVal);
			if (IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetMass(teamId, mass2);
				PhysicsManagerCompute compute = CreateSingleton<MagicaPhysicsManager>.Instance.Compute;
				ClothParams clothParams = this.clothParams;
				compute.RestoreDistance.ChangeParam(teamId, nearStiffness: clothParams.GetNearDistanceStiffness(), useNear: clothParams.UseNearDistance, bendStiffness: clothParams.GetBendDistanceStiffness(), useBend: clothParams.UseBendDistance, structStiffness: clothParams.GetStructDistanceStiffness(), velocityInfluence: clothParams.RestoreDistanceVelocityInfluence, mass: clothParams.GetMass());
			}
		}

		public void ClampPosition_SetPositionLength(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam clampPositionLength = this.clothParams.GetClampPositionLength();
			float num = 1f;
			uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(startVal);
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
			float startVal2 = ((startVal == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num2)) : ((!(startVal > num)) ? num : startVal))))));
			float num4 = 1f;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(endVal);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			BezierParam bezierParam = clampPositionLength.AutoSetup(startVal2, (endVal == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(endVal > num4)) ? num4 : endVal))))), curveVal);
			if (IsValid())
			{
				PhysicsManagerCompute compute = CreateSingleton<MagicaPhysicsManager>.Instance.Compute;
				ClothParams clothParams = this.clothParams;
				compute.ClampPosition.ChangeParam(teamId, clothParams.UseClampPositionLength, clothParams.GetClampPositionLength(), clothParams.ClampPositionAxisRatio, this.clothParams.ClampPositionVelocityInfluence);
			}
		}

		public void Gravity_SetGravity(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam gravity = clothParams.GetGravity().AutoSetup(startVal, endVal, curveVal);
			if (IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetGravity(teamId, gravity);
			}
		}

		public void Drag_SetDrag(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam drag = clothParams.GetDrag().AutoSetup(startVal, endVal, curveVal);
			if (IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetDrag(teamId, drag);
			}
		}

		public void ExternalForce_DepthInfluence(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam depthInfluence = clothParams.GetDepthInfluence().AutoSetup(startVal, endVal, curveVal);
			if (IsValid())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetDepthInfluence(teamId, depthInfluence);
			}
		}

		public void WorldInfluence_SetMovementInfluence(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam moveInfluence = this.clothParams.GetWorldMoveInfluence().AutoSetup(startVal, endVal, curveVal);
			if (IsValid())
			{
				PhysicsManagerTeamData team = CreateSingleton<MagicaPhysicsManager>.Instance.Team;
				ClothParams clothParams = this.clothParams;
				team.SetWorldInfluence(teamId, rotInfluence: clothParams.GetWorldRotationInfluence(), maxSpeed: clothParams.MaxMoveSpeed, maxRotationSpeed: clothParams.MaxRotationSpeed, moveInfluence: moveInfluence);
			}
		}

		public void WorldInfluence_SetRotationInfluence(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam rotInfluence = this.clothParams.GetWorldRotationInfluence().AutoSetup(startVal, endVal, curveVal);
			if (IsValid())
			{
				PhysicsManagerTeamData team = CreateSingleton<MagicaPhysicsManager>.Instance.Team;
				ClothParams clothParams = this.clothParams;
				team.SetWorldInfluence(teamId, moveInfluence: clothParams.GetWorldMoveInfluence(), maxSpeed: clothParams.MaxMoveSpeed, maxRotationSpeed: clothParams.MaxRotationSpeed, rotInfluence: rotInfluence);
			}
		}

		public void WorldInfluence_ReplaceInfluenceTarget(global::UnityEngine.Transform target)
		{
			bool isActive = status.IsActive;
			if (isActive)
			{
				setup.ClothInactive(this);
			}
			clothParams.SetInfluenceTarget(target);
			CreateSingleton<MagicaPhysicsManager>.Instance.Team.ResetWorldInfluenceTarget(teamId, (!target) ? transform : target);
			if (isActive)
			{
				setup.ClothActive(this, clothParams, clothData);
			}
		}

		public void Penetration_SetMovingRadius(float startVal, float endVal, float curveVal = 0f)
		{
			BezierParam penetrationRadius = this.clothParams.GetPenetrationRadius();
			float num = 0f;
			uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(startVal);
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
			float startVal2 = ((startVal == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num2)) : ((!(startVal > num)) ? num : startVal))))));
			float num4 = 0f;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(endVal);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			BezierParam bezierParam = penetrationRadius.AutoSetup(startVal2, (endVal == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(endVal > num4)) ? num4 : endVal))))), curveVal);
			if (IsValid())
			{
				PhysicsManagerCompute compute = CreateSingleton<MagicaPhysicsManager>.Instance.Compute;
				ClothParams clothParams = this.clothParams;
				compute.Penetration.ChangeParam(teamId, maxDepth: clothParams.PenetrationMaxDepth, radius: clothParams.GetPenetrationRadius(), distance: clothParams.GetPenetrationDistance(), active: clothParams.UsePenetration);
			}
		}

		public void ClearCullRendererList()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Renderer> list = cullRendererList;
			int count = list.Count;
			list.Clear();
		}

		public void AddCullRenderer(global::UnityEngine.Renderer r)
		{
			cullRendererList.Add(r);
		}

		public override int GetDataHash()
		{
			int num = base.GetDataHash();
			if (clothData != null)
			{
				num = clothData.GetDataHash() + num;
			}
			if (clothSelection != null)
			{
				num = clothSelection.GetDataHash() + num;
			}
			return num;
		}

		protected virtual void Reset()
		{
		}

		protected virtual void OnValidate()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				setup.ChangeData(this, clothParams, clothData);
			}
		}

		protected override void OnInit()
		{
			base.OnInit();
			BaseClothInit();
		}

		protected override void OnActive()
		{
			base.OnActive();
			EnableParticle(UserTransform, UserTransformLocalPosition, UserTransformLocalRotation);
			teamData.UpdateStatus();
			SetUseMesh(sw: true);
			ClothActive();
		}

		protected override void OnInactive()
		{
			base.OnInactive();
			DisableParticle(UserTransform, UserTransformLocalPosition, UserTransformLocalRotation);
			SetUseMesh(sw: false);
			ClothInactive();
		}

		protected override void OnDispose()
		{
			BaseClothDispose();
			base.OnDispose();
		}

		internal override void UpdateCullingMode(CoreComponent caller)
		{
			bool flag;
			int num;
			if (GetComponentType() == ComponentType.BoneCloth)
			{
				flag = true;
				num = 1;
			}
			else
			{
				ComponentType componentType = GetComponentType();
				bool flag2 = componentType == ComponentType.BoneSpring;
				num = ((componentType == ComponentType.BoneSpring) ? 1 : 0) & 1;
				flag = flag2;
			}
			TeamCullingMode teamCullingMode = CullingMode;
			if (flag && teamCullingMode != TeamCullingMode.Off && cullRendererList.Count == 0)
			{
				CullingMode = TeamCullingMode.Off;
			}
			CoreComponent coreComponent = GetDeformer()?.Parent;
			bool flag3;
			if (CullingMode == TeamCullingMode.Off)
			{
				flag3 = true;
			}
			else
			{
				if (IsActive())
				{
					if (num == 0)
					{
						flag3 = (bool)coreComponent && coreComponent.IsVisible;
					}
					else
					{
						global::System.Collections.Generic.List<global::UnityEngine.Renderer> list = cullRendererList;
						if (list.Count < 1)
						{
							flag3 = true;
							goto IL_0300;
						}
						using (global::System.Collections.Generic.List<global::UnityEngine.Renderer>.Enumerator enumerator = list.GetEnumerator())
						{
							global::UnityEngine.Renderer current;
							do
							{
								flag3 = enumerator.MoveNext();
								if (!flag3)
								{
									break;
								}
								current = enumerator.Current;
							}
							while (!current || !current.isVisible);
						}
					}
				}
				else
				{
					flag3 = false;
				}
			}
			IL_0300:
			RuntimeStatus runtimeStatus = status;
			IsVisible = flag3;
			TeamCullingMode teamCullingMode2 = CullingMode;
			bool isActive = runtimeStatus.IsActive;
			if (calculateValue != (((isActive && (flag3 || teamCullingMode2 == TeamCullingMode.Off)) ? 1 : 0) & 1))
			{
				calculateValue = ((isActive && (flag3 || teamCullingMode2 == TeamCullingMode.Off)) ? 1 : 0) & 1;
				OnChangeCalculation();
			}
			if ((bool)coreComponent && coreComponent != caller)
			{
				GetDeformer()?.Parent?.UpdateCullingMode(this);
			}
			return;
		}

		protected override void OnChangeCalculation()
		{
			CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 256u, !IsCalculate);
			if (IsCalculate)
			{
				if (CullingMode == TeamCullingMode.Reset)
				{
					ResetClothInternal(ClothParams.TeleportMode.Reset, -1f);
				}
				if (CreateSingleton<MagicaPhysicsManager>.Instance.IsDelay)
				{
					GetDeformer()?.ResetFuturePrediction();
				}
				if (CreateSingleton<MagicaPhysicsManager>.Instance.IsDelay)
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.ResetFuturePredictionCollidere(teamId);
				}
			}
		}

		public int GetCullRenderListCount()
		{
			return cullRendererList?.Count((global::UnityEngine.Renderer x) => x != null) ?? 0;
		}

		private void BaseClothInit()
		{
			if (IsRequiresDeformer())
			{
				BaseMeshDeformer deformer = GetDeformer();
				if (deformer == null)
				{
					status.SetInitError();
					return;
				}
				CoreComponent parent = deformer.Parent;
				status.LinkParentStatus(parent.Status);
				parent.Init();
				if (parent.Status.IsInitError)
				{
					status.SetInitError();
					return;
				}
			}
			if (VerifyData() != Define.Error.None)
			{
				status.SetInitError();
				return;
			}
			ClothInit();
			WorkerInit();
			SetUseVertex(sw: true);
			TeamUpdateMode teamUpdateMode = UpdateMode;
			TeamCullingMode teamCullingMode = CullingMode;
			oldUpdateMode = teamUpdateMode;
			oldCullingMode = teamCullingMode;
			bool useAnimatedPose = UseAnimatedPose;
			TeamUpdateMode teamUpdateMode2 = UpdateMode;
			oldUseAnimatedDistance = useAnimatedPose;
			if (teamUpdateMode2 == TeamUpdateMode.UnityPhysics)
			{
				SetUseUnityPhysics(sw: true);
			}
		}

		private void BaseClothDispose()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				BaseMeshDeformer deformer = GetDeformer();
				if (deformer != null)
				{
					CoreComponent parent = deformer.Parent;
					status.UnlinkParentStatus(parent.Status);
				}
				if (status.IsInitSuccess)
				{
					SetUseVertex(sw: false);
					setup.ClothDispose(this);
					ClothDispose();
				}
			}
		}

		protected virtual void ClothInit()
		{
			setup.ClothInit(this, GetMeshData(), clothData, clothParams, UserFlag);
		}

		protected virtual void ClothActive()
		{
			setup.ClothActive(this, clothParams, clothData);
			CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 8u, UseAnimatedPose);
		}

		protected virtual void ClothInactive()
		{
			setup.ClothInactive(this);
		}

		protected virtual void ClothDispose()
		{
		}

		protected abstract uint UserFlag(int vindex);

		protected abstract global::UnityEngine.Transform UserTransform(int vindex);

		protected abstract global::Unity.Mathematics.float3 UserTransformLocalPosition(int vindex);

		protected abstract global::Unity.Mathematics.quaternion UserTransformLocalRotation(int vindex);

		public abstract bool IsRequiresDeformer();

		public abstract BaseMeshDeformer GetDeformer();

		protected abstract MeshData GetMeshData();

		protected abstract void WorkerInit();

		private void SetUseMesh(bool sw)
		{
			if (!CreateSingleton<MagicaPhysicsManager>.IsInstance() || !status.IsInitSuccess)
			{
				return;
			}
			BaseMeshDeformer deformer = GetDeformer();
			if (deformer != null)
			{
				if (sw)
				{
					deformer.AddUseMesh(this);
				}
				else
				{
					deformer.RemoveUseMesh(this);
				}
			}
		}

		private void SetUseVertex(bool sw)
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				BaseMeshDeformer deformer = GetDeformer();
				if (deformer != null)
				{
					SetDeformerUseVertex(sw, deformer);
				}
			}
		}

		protected abstract void SetDeformerUseVertex(bool sw, BaseMeshDeformer deformer);

		internal void DeformerForEach(global::System.Action<global::MagicaCloth.BaseMeshDeformer> act)
		{
			BaseMeshDeformer deformer = GetDeformer();
			if (deformer != null)
			{
				act(deformer);
			}
		}

		public void UpdateBlend()
		{
			if (teamId < 1)
			{
				return;
			}
			ClothSetup clothSetup = setup;
			float num = UserBlendWeight;
			float distanceBlendRatio = clothSetup.DistanceBlendRatio;
			float num2 = oldBlendRatio;
			float num8;
			if (!(num * distanceBlendRatio < 0f))
			{
				float num3 = num * distanceBlendRatio;
				float num4 = 1f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
			}
			else
			{
				num8 = 0f;
			}
			if (num8 != num2)
			{
				PhysicsManagerTeamData team = CreateSingleton<MagicaPhysicsManager>.Instance.Team;
				int num9 = teamId;
				float blendRatio;
				if (!(num * distanceBlendRatio < 0f))
				{
					float num10 = num * distanceBlendRatio;
					float num11 = 1f;
					float num12 = num10;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					blendRatio = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
				}
				else
				{
					blendRatio = 0f;
				}
				team.SetBlendRatio(num9, blendRatio);
				float num20;
				if (!(num * distanceBlendRatio < 0f))
				{
					float num15 = num * distanceBlendRatio;
					float num16 = 1f;
					float num17 = num15;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
					num20 = ((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17))))));
				}
				else
				{
					num20 = 0f;
				}
				SetUserEnable(num20 >= 0.001f);
				float num26;
				if (!(num * distanceBlendRatio < 0f))
				{
					float num21 = num * distanceBlendRatio;
					float num22 = 1f;
					float num23 = num21;
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
					uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 < num22)) ? num22 : num23))))));
				}
				else
				{
					num26 = 0f;
				}
				oldBlendRatio = num26;
			}
			if (CullingMode != oldCullingMode)
			{
				UpdateCullingMode(this);
				oldCullingMode = CullingMode;
			}
			if (UpdateMode != oldUpdateMode)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetUpdateMode(updateMode: UpdateMode, teamId: teamId);
				SetUseUnityPhysics(UpdateMode == TeamUpdateMode.UnityPhysics);
				oldUpdateMode = UpdateMode;
			}
			bool useAnimatedPose = UseAnimatedPose;
			if (oldUseAnimatedDistance != useAnimatedPose)
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 8u, UseAnimatedPose);
				oldUseAnimatedDistance = UseAnimatedPose;
			}
		}

		public override void ReplaceBone<T>(global::System.Collections.Generic.Dictionary<T, global::UnityEngine.Transform> boneReplaceDict)
		{
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.ReplaceBone(boneReplaceDict);
			setup.ReplaceBone(this, clothParams, boneReplaceDict);
		}

		public override global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> GetUsedBones()
		{
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> usedBones = base.GetUsedBones();
			usedBones.UnionWith(setup.GetUsedBones(this, clothParams));
			return usedBones;
		}

		protected override void ChangeUseUnityPhysics(bool sw)
		{
			if (teamId >= 1)
			{
				setup.ChangeUseUnityPhysics(sw);
				CreateSingleton<MagicaPhysicsManager>.Instance.Team.ChangeUseUnityPhysics(teamId, sw);
			}
		}

		public override void CreateVerifyData()
		{
			base.CreateVerifyData();
			clothDataHash = ((clothData != null) ? clothData.SaveDataHash : 0);
			clothDataVersion = ((clothData != null) ? clothData.SaveDataVersion : 0);
			bool flag = clothSelection != null;
			SelectionData selectionData = clothSelection;
			clothSelectionHash = (flag ? selectionData.SaveDataHash : 0);
			int num = ((selectionData != null) ? clothSelection.SaveDataVersion : 0);
			global::System.Collections.Generic.List<int> list = clothParamDataHashList;
			clothSelectionVersion = num;
			list.Clear();
			int num2 = 0;
			while (true)
			{
				int paramHash = clothParams.GetParamHash(this, (ClothParams.ParamType)num2);
				clothParamDataHashList.Add(paramHash);
				if (num2 + 1 == 23)
				{
					break;
				}
				num2++;
			}
		}

		public override Define.Error VerifyData()
		{
			Define.Error error = base.VerifyData();
			if (error == Define.Error.None)
			{
				if (!(this.clothData != null))
				{
					goto IL_011e;
				}
				error = this.clothData.VerifyData();
				if (error == Define.Error.None)
				{
					ClothData clothData = this.clothData;
					if (clothDataHash == clothData.SaveDataHash)
					{
						if (clothDataVersion == clothData.SaveDataVersion)
						{
							goto IL_011e;
						}
						error = Define.Error.ClothDataVersionMismatch;
					}
					else
					{
						error = Define.Error.ClothDataHashMismatch;
					}
				}
			}
			return error;
			IL_011e:
			if (clothSelection != null)
			{
				error = clothSelection.VerifyData();
				if (error == Define.Error.None)
				{
					SelectionData selectionData = clothSelection;
					error = ((clothSelectionHash != selectionData.SaveDataHash) ? Define.Error.ClothSelectionHashMismatch : ((clothSelectionVersion != selectionData.SaveDataVersion) ? Define.Error.ClothSelectionVersionMismatch : Define.Error.None));
				}
			}
			else
			{
				error = Define.Error.None;
			}
			return error;
		}

		public bool HasChangedParam(ClothParams.ParamType ptype)
		{
			int count = clothParamDataHashList.Count;
			if (count != 0)
			{
				if (count > (int)ptype)
				{
					int paramHash = clothParams.GetParamHash(this, ptype);
					if (paramHash == 0)
					{
						return (byte)(paramHash & 0xFF) != 0;
					}
					return clothParamDataHashList[(int)ptype] != paramHash;
				}
				return true;
			}
			return false;
		}

		public Define.Error VerifyAlgorithmVersion()
		{
			if (this.clothData == null)
			{
				return Define.Error.None;
			}
			ClothData clothData = this.clothData;
			if (clothData.clampRotationAlgorithm == ClothParams.Algorithm.Algorithm_2)
			{
				if (clothData.restoreRotationAlgorithm != ClothParams.Algorithm.Algorithm_2)
				{
					return Define.Error.OldAlgorithm;
				}
				return (clothData.triangleBendAlgorithm != ClothParams.Algorithm.Algorithm_2) ? Define.Error.OldAlgorithm : Define.Error.None;
			}
			return Define.Error.OldAlgorithm;
		}

		public override bool UpgradeFormat()
		{
			ClothParams clothParams = this.clothParams;
			ClothParams.Algorithm algorithmType = clothParams.AlgorithmType;
			if (algorithmType == ClothParams.Algorithm.Algorithm_1)
			{
				clothParams.AlgorithmType = ClothParams.Algorithm.Algorithm_2;
				clothParams.ConvertToLatestAlgorithmParameter();
			}
			return algorithmType == ClothParams.Algorithm.Algorithm_1;
		}

		public override global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject> GetAllShareDataObject()
		{
			global::System.Collections.Generic.List<global::MagicaCloth.ShareDataObject> allShareDataObject = base.GetAllShareDataObject();
			allShareDataObject.Add(clothData);
			allShareDataObject.Add(clothSelection);
			return allShareDataObject;
		}

		public override ShareDataObject DuplicateShareDataObject(ShareDataObject source)
		{
			if (clothData == source)
			{
				clothData = ShareDataObject.Clone(clothData);
				return clothData;
			}
			if (!(clothSelection == source))
			{
				return null;
			}
			clothSelection = ShareDataObject.Clone(clothSelection);
			return clothSelection;
		}

		private void ResetClothInternal(ClothParams.TeleportMode teleportMode, float resetStabilizationTime)
		{
			if (IsValid())
			{
				switch (teleportMode)
				{
				case ClothParams.TeleportMode.Reset:
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 65536u, sw: true);
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 131072u, sw: true);
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 524288u, sw: false);
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.ResetStabilizationTime(teamId, resetStabilizationTime);
					break;
				case ClothParams.TeleportMode.Keep:
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 65536u, sw: false);
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 131072u, sw: false);
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.SetFlag(teamId, 524288u, sw: true);
					break;
				}
			}
		}
	}
}
