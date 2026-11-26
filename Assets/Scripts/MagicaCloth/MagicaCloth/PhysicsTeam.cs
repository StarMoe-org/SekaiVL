using System;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public abstract class PhysicsTeam : CoreComponent
	{
		public enum TeamUpdateMode
		{
			Normal,
			UnityPhysics
		}

		public enum TeamCullingMode
		{
			Reset = 0,
			Pause = 10,
			Off = 100
		}

		public enum TeamSkinningMode
		{
			None,
			UserAnimation
		}

		[global::UnityEngine.SerializeField]
		protected PhysicsTeamData teamData = new PhysicsTeamData();

		[global::UnityEngine.SerializeField]
		private float userBlendWeight = 1f;

		[global::UnityEngine.SerializeField]
		private TeamUpdateMode updateMode;

		[global::UnityEngine.SerializeField]
		private TeamCullingMode cullingMode;

		[global::UnityEngine.SerializeField]
		private TeamSkinningMode skinningMode = TeamSkinningMode.UserAnimation;

		protected int teamId = -1;

		protected ChunkData particleChunk;

		protected global::UnityEngine.Transform influenceTarget;

		public int TeamId => teamId;

		public PhysicsTeamData TeamData => teamData;

		public ChunkData ParticleChunk => particleChunk;

		public global::UnityEngine.Transform InfluenceTarget
		{
			get
			{
				return influenceTarget;
			}
			set
			{
				influenceTarget = value;
			}
		}

		public float UserBlendWeight
		{
			get
			{
				return userBlendWeight;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				userBlendWeight = num4;
			}
		}

		public TeamUpdateMode UpdateMode
		{
			get
			{
				return updateMode;
			}
			protected set
			{
				updateMode = value;
			}
		}

		public TeamCullingMode CullingMode
		{
			get
			{
				return cullingMode;
			}
			set
			{
				cullingMode = value;
			}
		}

		public TeamSkinningMode SkinningMode
		{
			get
			{
				return skinningMode;
			}
			set
			{
				skinningMode = value;
			}
		}

		internal bool UseAnimatedPose => skinningMode == TeamSkinningMode.UserAnimation;

		public override int GetDataHash()
		{
			return teamData.GetDataHash();
		}

		protected override void OnInit()
		{
			int num = CreateSingleton<MagicaPhysicsManager>.Instance.Team.CreateTeam(this, 0u);
			PhysicsTeamData physicsTeamData = teamData;
			teamId = num;
			physicsTeamData.Init(num);
		}

		protected override void OnDispose()
		{
			int num = teamId;
			if ((uint)num >> 31 << 31 == 0)
			{
				teamData.Dispose(num);
				if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
				{
					CreateSingleton<MagicaPhysicsManager>.Instance.Team.RemoveTeam(teamId);
				}
			}
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnActive()
		{
			PhysicsManagerTeamData team = CreateSingleton<MagicaPhysicsManager>.Instance.Team;
			if (team == null)
			{
				throw new global::System.NullReferenceException();
			}
			int num = teamId;
			if ((uint)num >> 31 << 31 == 0)
			{
				team.SetFlag(num, 196609u, sw: true);
			}
		}

		protected override void OnInactive()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				PhysicsManagerTeamData team = CreateSingleton<MagicaPhysicsManager>.Instance.Team;
				if (team == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num = teamId;
				if ((uint)num >> 31 << 31 == 0)
				{
					team.SetFlag(num, 196609u, sw: false);
				}
			}
		}

		public bool IsActive()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				return CreateSingleton<MagicaPhysicsManager>.Instance.Team.IsActive(teamId);
			}
			return false;
		}

		public bool IsValid()
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				if (CreateSingleton<MagicaPhysicsManager>.Instance.Team == null)
				{
					throw new global::System.NullReferenceException();
				}
				return (uint)teamId >> 31 == 0;
			}
			return false;
		}

		public ChunkData CreateParticle(int team, int count, global::System.Func<int, uint> funcFlag, global::System.Func<int, global::Unity.Mathematics.float3> funcWpos, global::System.Func<int, global::Unity.Mathematics.quaternion> funcWrot, global::System.Func<int, float> funcDepth, global::System.Func<int, global::Unity.Mathematics.float3> funcRadius, global::System.Func<int, global::Unity.Mathematics.float3> funcTargetLocalPos)
		{
			return particleChunk = CreateSingleton<MagicaPhysicsManager>.Instance.Particle.CreateParticle(team, count, funcFlag, funcWpos, funcWrot, funcDepth, funcRadius, funcTargetLocalPos);
		}

		public void RemoveAllParticle()
		{
			CreateSingleton<MagicaPhysicsManager>.Instance.Particle.RemoveParticle(particleChunk);
			particleChunk.Clear();
		}

		public void EnableParticle(global::System.Func<int, global::UnityEngine.Transform> funcTarget, global::System.Func<int, global::Unity.Mathematics.float3> funcLpos, global::System.Func<int, global::Unity.Mathematics.quaternion> funcLrot)
		{
			CreateSingleton<MagicaPhysicsManager>.Instance.Particle.SetEnable(particleChunk, sw: true, funcTarget, funcLpos, funcLrot);
		}

		public void DisableParticle(global::System.Func<int, global::UnityEngine.Transform> funcTarget, global::System.Func<int, global::Unity.Mathematics.float3> funcLpos, global::System.Func<int, global::Unity.Mathematics.quaternion> funcLrot)
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Particle.SetEnable(particleChunk, sw: false, funcTarget, funcLpos, funcLrot);
			}
		}

		public override Define.Error VerifyData()
		{
			return base.VerifyData();
		}
	}
}
