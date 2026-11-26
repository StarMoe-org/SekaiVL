using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace MagicaCloth
{
	public class ClothSetup
	{
		private int teamBoneIndex = -1;

		private float distanceBlendRatio = 1f;

		public float DistanceBlendRatio
		{
			get
			{
				return distanceBlendRatio;
			}
			set
			{
				distanceBlendRatio = value;
			}
		}

		public void ClothInit(PhysicsTeam team, MeshData meshData, ClothData clothData, ClothParams param, global::System.Func<int, uint> funcUserFlag)
		{
			MagicaPhysicsManager instance = CreateSingleton<MagicaPhysicsManager>.Instance;
			PhysicsManagerCompute compute = instance.Compute;
			instance.Team.SetMass(team.TeamId, param.GetMass());
			instance.Team.SetGravity(team.TeamId, param.GetGravity());
			instance.Team.SetGravityDirection(team.TeamId, param.GravityDirection);
			instance.Team.SetDrag(team.TeamId, param.GetDrag());
			instance.Team.SetMaxVelocity(team.TeamId, param.GetMaxVelocity());
			instance.Team.SetDepthInfluence(team.TeamId, param.GetDepthInfluence());
			PhysicsManagerTeamData team2 = instance.Team;
			ClothParams clothParams = param;
			team2.SetFriction(team.TeamId, staticFriction: clothParams.StaticFriction, dynamicFriction: clothParams.DynamicFriction);
			PhysicsManagerTeamData team3 = instance.Team;
			ClothParams clothParams2 = param;
			team3.SetExternalForce(team.TeamId, windRandomScale: clothParams2.WindRandomScale, windSynchronization: clothParams2.WindSynchronization, windInfluence: clothParams2.WindInfluence, massInfluence: clothParams2.MassInfluence);
			PhysicsManagerTeamData team4 = instance.Team;
			ClothParams clothParams3 = param;
			team4.SetWorldInfluence(teamId: team.TeamId, maxSpeed: clothParams3.MaxMoveSpeed, maxRotatinSpeed: clothParams3.MaxRotationSpeed, moveInfluence: clothParams3.GetWorldMoveInfluence(), rotInfluence: clothParams3.GetWorldRotationInfluence(), teleportDistance: clothParams3.TeleportDistance, teleportRotation: clothParams3.TeleportRotation, resetStabilizationTime: clothParams3.ResetStabilizationTime, teleportMode: clothParams3.TeleportResetMode, clampRotation: clothParams3.GetClampRotationAngle(clothData.clampRotationAlgorithm), resetTeleport: clothParams3.UseResetTeleport, useClampRotation: clothParams3.UseClampRotation);
			int vertexUseCount = clothData.VertexUseCount;
			ChunkData chunk = team.CreateParticle(team.TeamId, clothData.useVertexList.Count, (int i) =>
			{
				int num14 = ((clothData.IsFixedVertex(i) || clothData.IsExtendVertex(i)) ? 1 : 0);
				uint num15 = funcUserFlag?.Invoke(i) ?? 0;
				return (clothData.IsFlag(i, 131072u) ? (((num14 != 0) ? (num15 | 0x1000002) : num15) | 0x400) : ((num14 != 0) ? (num15 | 0x1000002) : num15)) | 0x2000000;
			}, null, null, (int i) => clothData.vertexDepthList[i], (int i) =>
			{
				float depth = clothData.vertexDepthList[i];
				float radius = param.GetRadius(depth);
				return new global::Unity.Mathematics.float3
				{
					x = radius,
					y = radius,
					z = radius
				};
			}, null);
			instance.Team.SetParticleChunk(team.TeamId, chunk);
			ClothParams clothParams4 = param;
			if (clothParams4.UseSpring)
			{
				int num = compute.Spring.AddGroup(team.TeamId, active: true, clothParams4.GetSpringPower());
				PhysicsManagerTeamData.TeamData teamData = instance.Team.teamDataList[team.TeamId];
				instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
				{
					particleChunk = teamData.particleChunk,
					colliderChunk = teamData.colliderChunk,
					skinningBoneChunk = teamData.skinningBoneChunk,
					flag = teamData.flag,
					dynamicFriction = teamData.dynamicFriction,
					staticFriction = teamData.staticFriction,
					selfCollisionRange = teamData.selfCollisionRange,
					boneIndex = teamData.boneIndex,
					initScale = teamData.initScale,
					scaleRatio = teamData.scaleRatio,
					scaleDirection = teamData.scaleDirection,
					quaternionScale = teamData.quaternionScale,
					time = teamData.time,
					oldTime = teamData.oldTime,
					addTime = teamData.addTime,
					timeScale = teamData.timeScale,
					nowTime = teamData.nowTime,
					startTime = teamData.startTime,
					updateCount = teamData.updateCount,
					blendRatio = teamData.blendRatio,
					externalForce = teamData.externalForce,
					forceMassInfluence = teamData.forceMassInfluence,
					forceWindInfluence = teamData.forceWindInfluence,
					forceWindRandomScale = teamData.forceWindRandomScale,
					forceWindSynchronization = teamData.forceWindSynchronization,
					velocityWeight = teamData.velocityWeight,
					velocityRecoverySpeed = teamData.velocityRecoverySpeed,
					gravityDirection = teamData.gravityDirection,
					forceMode = teamData.forceMode,
					impactForce = teamData.impactForce,
					calcCount = teamData.calcCount,
					restoreDistanceGroupIndex = teamData.restoreDistanceGroupIndex,
					triangleBendGroupIndex = teamData.triangleBendGroupIndex,
					clampDistanceGroupIndex = teamData.clampDistanceGroupIndex,
					clampDistance2GroupIndex = teamData.clampDistance2GroupIndex,
					clampPositionGroupIndex = teamData.clampPositionGroupIndex,
					clampRotationGroupIndex = teamData.clampRotationGroupIndex,
					restoreRotationGroupIndex = teamData.restoreRotationGroupIndex,
					adjustRotationGroupIndex = teamData.adjustRotationGroupIndex,
					springGroupIndex = (short)(ushort)(num & 0xFFFF),
					volumeGroupIndex = teamData.volumeGroupIndex,
					airLineGroupIndex = teamData.airLineGroupIndex,
					lineWorkerGroupIndex = teamData.lineWorkerGroupIndex,
					triangleWorkerGroupIndex = teamData.triangleWorkerGroupIndex,
					selfCollisionGroupIndex = teamData.selfCollisionGroupIndex,
					edgeCollisionGroupIndex = teamData.edgeCollisionGroupIndex,
					penetrationGroupIndex = teamData.penetrationGroupIndex,
					baseSkinningGroupIndex = teamData.baseSkinningGroupIndex,
					twistGroupIndex = teamData.twistGroupIndex,
					compositeRotationGroupIndex = teamData.compositeRotationGroupIndex
				};
				clothParams4 = param;
			}
			if (clothParams4.UseClampPositionLength)
			{
				int num2 = compute.ClampPosition.AddGroup(team.TeamId, active: true, clothParams4.GetClampPositionLength(), clothParams4.ClampPositionAxisRatio, param.ClampPositionVelocityInfluence);
				PhysicsManagerTeamData.TeamData teamData2 = instance.Team.teamDataList[team.TeamId];
				instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
				{
					particleChunk = teamData2.particleChunk,
					colliderChunk = teamData2.colliderChunk,
					skinningBoneChunk = teamData2.skinningBoneChunk,
					flag = teamData2.flag,
					dynamicFriction = teamData2.dynamicFriction,
					staticFriction = teamData2.staticFriction,
					selfCollisionRange = teamData2.selfCollisionRange,
					boneIndex = teamData2.boneIndex,
					initScale = teamData2.initScale,
					scaleRatio = teamData2.scaleRatio,
					scaleDirection = teamData2.scaleDirection,
					quaternionScale = teamData2.quaternionScale,
					time = teamData2.time,
					oldTime = teamData2.oldTime,
					addTime = teamData2.addTime,
					timeScale = teamData2.timeScale,
					nowTime = teamData2.nowTime,
					startTime = teamData2.startTime,
					updateCount = teamData2.updateCount,
					blendRatio = teamData2.blendRatio,
					externalForce = teamData2.externalForce,
					forceMassInfluence = teamData2.forceMassInfluence,
					forceWindInfluence = teamData2.forceWindInfluence,
					forceWindRandomScale = teamData2.forceWindRandomScale,
					forceWindSynchronization = teamData2.forceWindSynchronization,
					velocityWeight = teamData2.velocityWeight,
					velocityRecoverySpeed = teamData2.velocityRecoverySpeed,
					gravityDirection = teamData2.gravityDirection,
					forceMode = teamData2.forceMode,
					impactForce = teamData2.impactForce,
					calcCount = teamData2.calcCount,
					restoreDistanceGroupIndex = teamData2.restoreDistanceGroupIndex,
					triangleBendGroupIndex = teamData2.triangleBendGroupIndex,
					clampDistanceGroupIndex = teamData2.clampDistanceGroupIndex,
					clampDistance2GroupIndex = teamData2.clampDistance2GroupIndex,
					clampPositionGroupIndex = (short)(ushort)(num2 & 0xFFFF),
					clampRotationGroupIndex = teamData2.clampRotationGroupIndex,
					restoreRotationGroupIndex = teamData2.restoreRotationGroupIndex,
					adjustRotationGroupIndex = teamData2.adjustRotationGroupIndex,
					springGroupIndex = teamData2.springGroupIndex,
					volumeGroupIndex = teamData2.volumeGroupIndex,
					airLineGroupIndex = teamData2.airLineGroupIndex,
					lineWorkerGroupIndex = teamData2.lineWorkerGroupIndex,
					triangleWorkerGroupIndex = teamData2.triangleWorkerGroupIndex,
					selfCollisionGroupIndex = teamData2.selfCollisionGroupIndex,
					edgeCollisionGroupIndex = teamData2.edgeCollisionGroupIndex,
					penetrationGroupIndex = teamData2.penetrationGroupIndex,
					baseSkinningGroupIndex = teamData2.baseSkinningGroupIndex,
					twistGroupIndex = teamData2.twistGroupIndex,
					compositeRotationGroupIndex = teamData2.compositeRotationGroupIndex
				};
				clothParams4 = param;
			}
			if (clothParams4.UseClampDistanceRatio && clothData.ClampDistanceConstraintCount >= 1)
			{
				ClothParams clothParams5 = param;
				ClampDistanceConstraint clampDistance = compute.ClampDistance;
				int teamId = team.TeamId;
				bool useClampDistanceRatio = clothParams5.UseClampDistanceRatio;
				float clampDistanceMinRatio = clothParams5.ClampDistanceMinRatio;
				float clampDistanceMaxRatio = param.ClampDistanceMaxRatio;
				float clampDistanceVelocityInfluence = param.ClampDistanceVelocityInfluence;
				ClothData clothData2 = clothData;
				int num3 = clampDistance.AddGroup(teamId, useClampDistanceRatio, clampDistanceMinRatio, clampDistanceMaxRatio, clampDistanceVelocityInfluence, clothData2.rootDistanceDataList, clothData2.rootDistanceReferenceList);
				PhysicsManagerTeamData.TeamData teamData3 = instance.Team.teamDataList[team.TeamId];
				instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
				{
					particleChunk = teamData3.particleChunk,
					colliderChunk = teamData3.colliderChunk,
					skinningBoneChunk = teamData3.skinningBoneChunk,
					flag = teamData3.flag,
					dynamicFriction = teamData3.dynamicFriction,
					staticFriction = teamData3.staticFriction,
					selfCollisionRange = teamData3.selfCollisionRange,
					boneIndex = teamData3.boneIndex,
					initScale = teamData3.initScale,
					scaleRatio = teamData3.scaleRatio,
					scaleDirection = teamData3.scaleDirection,
					quaternionScale = teamData3.quaternionScale,
					time = teamData3.time,
					oldTime = teamData3.oldTime,
					addTime = teamData3.addTime,
					timeScale = teamData3.timeScale,
					nowTime = teamData3.nowTime,
					startTime = teamData3.startTime,
					updateCount = teamData3.updateCount,
					blendRatio = teamData3.blendRatio,
					externalForce = teamData3.externalForce,
					forceMassInfluence = teamData3.forceMassInfluence,
					forceWindInfluence = teamData3.forceWindInfluence,
					forceWindRandomScale = teamData3.forceWindRandomScale,
					forceWindSynchronization = teamData3.forceWindSynchronization,
					velocityWeight = teamData3.velocityWeight,
					velocityRecoverySpeed = teamData3.velocityRecoverySpeed,
					gravityDirection = teamData3.gravityDirection,
					forceMode = teamData3.forceMode,
					impactForce = teamData3.impactForce,
					calcCount = teamData3.calcCount,
					restoreDistanceGroupIndex = teamData3.restoreDistanceGroupIndex,
					triangleBendGroupIndex = teamData3.triangleBendGroupIndex,
					clampDistanceGroupIndex = (short)(ushort)(num3 & 0xFFFF),
					clampDistance2GroupIndex = teamData3.clampDistance2GroupIndex,
					clampPositionGroupIndex = teamData3.clampPositionGroupIndex,
					clampRotationGroupIndex = teamData3.clampRotationGroupIndex,
					restoreRotationGroupIndex = teamData3.restoreRotationGroupIndex,
					adjustRotationGroupIndex = teamData3.adjustRotationGroupIndex,
					springGroupIndex = teamData3.springGroupIndex,
					volumeGroupIndex = teamData3.volumeGroupIndex,
					airLineGroupIndex = teamData3.airLineGroupIndex,
					lineWorkerGroupIndex = teamData3.lineWorkerGroupIndex,
					triangleWorkerGroupIndex = teamData3.triangleWorkerGroupIndex,
					selfCollisionGroupIndex = teamData3.selfCollisionGroupIndex,
					edgeCollisionGroupIndex = teamData3.edgeCollisionGroupIndex,
					penetrationGroupIndex = teamData3.penetrationGroupIndex,
					baseSkinningGroupIndex = teamData3.baseSkinningGroupIndex,
					twistGroupIndex = teamData3.twistGroupIndex,
					compositeRotationGroupIndex = teamData3.compositeRotationGroupIndex
				};
			}
			if (clothData.StructDistanceConstraintCount > 0 || clothData.BendDistanceConstraintCount > 0 || clothData.NearDistanceConstraintCount >= 1)
			{
				ClothParams clothParams6 = param;
				ClothData clothData3 = clothData;
				int num4 = compute.RestoreDistance.AddGroup(team.TeamId, clothParams6.GetMass(), clothParams6.RestoreDistanceVelocityInfluence, clothParams6.GetStructDistanceStiffness(), nearDataArray: clothData3.nearDistanceDataList, nearRefDataArray: clothData3.nearDistanceReferenceList, nearStiffness: clothParams6.GetNearDistanceStiffness(), useNear: clothParams6.UseNearDistance, bendDataArray: clothData3.bendDistanceDataList, bendRefDataArray: clothData3.bendDistanceReferenceList, bendStiffness: clothParams6.GetBendDistanceStiffness(), useBend: clothParams6.UseBendDistance, structDataArray: clothData3.structDistanceDataList, structRefDataArray: clothData3.structDistanceReferenceList);
				PhysicsManagerTeamData.TeamData teamData4 = instance.Team.teamDataList[team.TeamId];
				instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
				{
					particleChunk = teamData4.particleChunk,
					colliderChunk = teamData4.colliderChunk,
					skinningBoneChunk = teamData4.skinningBoneChunk,
					flag = teamData4.flag,
					dynamicFriction = teamData4.dynamicFriction,
					staticFriction = teamData4.staticFriction,
					selfCollisionRange = teamData4.selfCollisionRange,
					boneIndex = teamData4.boneIndex,
					initScale = teamData4.initScale,
					scaleRatio = teamData4.scaleRatio,
					scaleDirection = teamData4.scaleDirection,
					quaternionScale = teamData4.quaternionScale,
					time = teamData4.time,
					oldTime = teamData4.oldTime,
					addTime = teamData4.addTime,
					timeScale = teamData4.timeScale,
					nowTime = teamData4.nowTime,
					startTime = teamData4.startTime,
					updateCount = teamData4.updateCount,
					blendRatio = teamData4.blendRatio,
					externalForce = teamData4.externalForce,
					forceMassInfluence = teamData4.forceMassInfluence,
					forceWindInfluence = teamData4.forceWindInfluence,
					forceWindRandomScale = teamData4.forceWindRandomScale,
					forceWindSynchronization = teamData4.forceWindSynchronization,
					velocityWeight = teamData4.velocityWeight,
					velocityRecoverySpeed = teamData4.velocityRecoverySpeed,
					gravityDirection = teamData4.gravityDirection,
					forceMode = teamData4.forceMode,
					impactForce = teamData4.impactForce,
					calcCount = teamData4.calcCount,
					restoreDistanceGroupIndex = (short)(ushort)(num4 & 0xFFFF),
					triangleBendGroupIndex = teamData4.triangleBendGroupIndex,
					clampDistanceGroupIndex = teamData4.clampDistanceGroupIndex,
					clampDistance2GroupIndex = teamData4.clampDistance2GroupIndex,
					clampPositionGroupIndex = teamData4.clampPositionGroupIndex,
					clampRotationGroupIndex = teamData4.clampRotationGroupIndex,
					restoreRotationGroupIndex = teamData4.restoreRotationGroupIndex,
					adjustRotationGroupIndex = teamData4.adjustRotationGroupIndex,
					springGroupIndex = teamData4.springGroupIndex,
					volumeGroupIndex = teamData4.volumeGroupIndex,
					airLineGroupIndex = teamData4.airLineGroupIndex,
					lineWorkerGroupIndex = teamData4.lineWorkerGroupIndex,
					triangleWorkerGroupIndex = teamData4.triangleWorkerGroupIndex,
					selfCollisionGroupIndex = teamData4.selfCollisionGroupIndex,
					edgeCollisionGroupIndex = teamData4.edgeCollisionGroupIndex,
					penetrationGroupIndex = teamData4.penetrationGroupIndex,
					baseSkinningGroupIndex = teamData4.baseSkinningGroupIndex,
					twistGroupIndex = teamData4.twistGroupIndex,
					compositeRotationGroupIndex = teamData4.compositeRotationGroupIndex
				};
			}
			ClothData clothData4 = clothData;
			if (clothData4.restoreRotationAlgorithm == ClothParams.Algorithm.Algorithm_1 && param.UseRestoreRotation && clothData4.RestoreRotationConstraintCount >= 1)
			{
				ClothParams clothParams7 = param;
				ClothParams.Algorithm restoreRotationAlgorithm = clothData.restoreRotationAlgorithm;
				RestoreRotationConstraint restoreRotation = compute.RestoreRotation;
				int teamId2 = team.TeamId;
				bool useRestoreRotation = clothParams7.UseRestoreRotation;
				BezierParam restoreRotationPower = clothParams7.GetRestoreRotationPower(restoreRotationAlgorithm);
				ClothData clothData5 = clothData;
				float restoreRotationVelocityInfluence = param.GetRestoreRotationVelocityInfluence(clothData5.restoreRotationAlgorithm);
				ClothData clothData6 = clothData;
				int num5 = restoreRotation.AddGroup(teamId2, useRestoreRotation, restoreRotationPower, restoreRotationVelocityInfluence, clothData6.restoreRotationDataList, clothData6.restoreRotationReferenceList);
				PhysicsManagerTeamData.TeamData teamData5 = instance.Team.teamDataList[team.TeamId];
				instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
				{
					particleChunk = teamData5.particleChunk,
					colliderChunk = teamData5.colliderChunk,
					skinningBoneChunk = teamData5.skinningBoneChunk,
					flag = teamData5.flag,
					dynamicFriction = teamData5.dynamicFriction,
					staticFriction = teamData5.staticFriction,
					selfCollisionRange = teamData5.selfCollisionRange,
					boneIndex = teamData5.boneIndex,
					initScale = teamData5.initScale,
					scaleRatio = teamData5.scaleRatio,
					scaleDirection = teamData5.scaleDirection,
					quaternionScale = teamData5.quaternionScale,
					time = teamData5.time,
					oldTime = teamData5.oldTime,
					addTime = teamData5.addTime,
					timeScale = teamData5.timeScale,
					nowTime = teamData5.nowTime,
					startTime = teamData5.startTime,
					updateCount = teamData5.updateCount,
					blendRatio = teamData5.blendRatio,
					externalForce = teamData5.externalForce,
					forceMassInfluence = teamData5.forceMassInfluence,
					forceWindInfluence = teamData5.forceWindInfluence,
					forceWindRandomScale = teamData5.forceWindRandomScale,
					forceWindSynchronization = teamData5.forceWindSynchronization,
					velocityWeight = teamData5.velocityWeight,
					velocityRecoverySpeed = teamData5.velocityRecoverySpeed,
					gravityDirection = teamData5.gravityDirection,
					forceMode = teamData5.forceMode,
					impactForce = teamData5.impactForce,
					calcCount = teamData5.calcCount,
					restoreDistanceGroupIndex = teamData5.restoreDistanceGroupIndex,
					triangleBendGroupIndex = teamData5.triangleBendGroupIndex,
					clampDistanceGroupIndex = teamData5.clampDistanceGroupIndex,
					clampDistance2GroupIndex = teamData5.clampDistance2GroupIndex,
					clampPositionGroupIndex = teamData5.clampPositionGroupIndex,
					clampRotationGroupIndex = teamData5.clampRotationGroupIndex,
					restoreRotationGroupIndex = (short)(ushort)(num5 & 0xFFFF),
					adjustRotationGroupIndex = teamData5.adjustRotationGroupIndex,
					springGroupIndex = teamData5.springGroupIndex,
					volumeGroupIndex = teamData5.volumeGroupIndex,
					airLineGroupIndex = teamData5.airLineGroupIndex,
					lineWorkerGroupIndex = teamData5.lineWorkerGroupIndex,
					triangleWorkerGroupIndex = teamData5.triangleWorkerGroupIndex,
					selfCollisionGroupIndex = teamData5.selfCollisionGroupIndex,
					edgeCollisionGroupIndex = teamData5.edgeCollisionGroupIndex,
					penetrationGroupIndex = teamData5.penetrationGroupIndex,
					baseSkinningGroupIndex = teamData5.baseSkinningGroupIndex,
					twistGroupIndex = teamData5.twistGroupIndex,
					compositeRotationGroupIndex = teamData5.compositeRotationGroupIndex
				};
			}
			if (clothData.clampRotationAlgorithm == ClothParams.Algorithm.Algorithm_1)
			{
				ClothParams clothParams8 = param;
				if (clothParams8.UseClampRotation)
				{
					ClampRotationConstraint clampRotation = compute.ClampRotation;
					int teamId3 = team.TeamId;
					BezierParam clampRotationAngle = clothParams8.GetClampRotationAngle(ClothParams.Algorithm.Algorithm_1);
					float clampRotationVelocityInfluence = param.ClampRotationVelocityInfluence;
					ClothData clothData7 = clothData;
					int num6 = clampRotation.AddGroup(teamId3, active: true, clampRotationAngle, clampRotationVelocityInfluence, clothData7.clampRotationDataList, clothData7.clampRotationRootInfoList);
					PhysicsManagerTeamData.TeamData teamData6 = instance.Team.teamDataList[team.TeamId];
					instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
					{
						particleChunk = teamData6.particleChunk,
						colliderChunk = teamData6.colliderChunk,
						skinningBoneChunk = teamData6.skinningBoneChunk,
						flag = teamData6.flag,
						dynamicFriction = teamData6.dynamicFriction,
						staticFriction = teamData6.staticFriction,
						selfCollisionRange = teamData6.selfCollisionRange,
						boneIndex = teamData6.boneIndex,
						initScale = teamData6.initScale,
						scaleRatio = teamData6.scaleRatio,
						scaleDirection = teamData6.scaleDirection,
						quaternionScale = teamData6.quaternionScale,
						time = teamData6.time,
						oldTime = teamData6.oldTime,
						addTime = teamData6.addTime,
						timeScale = teamData6.timeScale,
						nowTime = teamData6.nowTime,
						startTime = teamData6.startTime,
						updateCount = teamData6.updateCount,
						blendRatio = teamData6.blendRatio,
						externalForce = teamData6.externalForce,
						forceMassInfluence = teamData6.forceMassInfluence,
						forceWindInfluence = teamData6.forceWindInfluence,
						forceWindRandomScale = teamData6.forceWindRandomScale,
						forceWindSynchronization = teamData6.forceWindSynchronization,
						velocityWeight = teamData6.velocityWeight,
						velocityRecoverySpeed = teamData6.velocityRecoverySpeed,
						gravityDirection = teamData6.gravityDirection,
						forceMode = teamData6.forceMode,
						impactForce = teamData6.impactForce,
						calcCount = teamData6.calcCount,
						restoreDistanceGroupIndex = teamData6.restoreDistanceGroupIndex,
						triangleBendGroupIndex = teamData6.triangleBendGroupIndex,
						clampDistanceGroupIndex = teamData6.clampDistanceGroupIndex,
						clampDistance2GroupIndex = teamData6.clampDistance2GroupIndex,
						clampPositionGroupIndex = teamData6.clampPositionGroupIndex,
						clampRotationGroupIndex = (short)(ushort)(num6 & 0xFFFF),
						restoreRotationGroupIndex = teamData6.restoreRotationGroupIndex,
						adjustRotationGroupIndex = teamData6.adjustRotationGroupIndex,
						springGroupIndex = teamData6.springGroupIndex,
						volumeGroupIndex = teamData6.volumeGroupIndex,
						airLineGroupIndex = teamData6.airLineGroupIndex,
						lineWorkerGroupIndex = teamData6.lineWorkerGroupIndex,
						triangleWorkerGroupIndex = teamData6.triangleWorkerGroupIndex,
						selfCollisionGroupIndex = teamData6.selfCollisionGroupIndex,
						edgeCollisionGroupIndex = teamData6.edgeCollisionGroupIndex,
						penetrationGroupIndex = teamData6.penetrationGroupIndex,
						baseSkinningGroupIndex = teamData6.baseSkinningGroupIndex,
						twistGroupIndex = teamData6.twistGroupIndex,
						compositeRotationGroupIndex = teamData6.compositeRotationGroupIndex
					};
				}
			}
			ClothParams clothParams9 = param;
			if ((clothParams9.UseClampRotation || clothParams9.UseRestoreRotation) && clothData.CompositeRotationCount >= 1)
			{
				ClothParams clothParams10 = param;
				CompositeRotationConstraint compositeRotation = compute.CompositeRotation;
				int teamId4 = team.TeamId;
				bool useClampRotation = clothParams10.UseClampRotation;
				BezierParam clampRotationAngle2 = clothParams10.GetClampRotationAngle(ClothParams.Algorithm.Algorithm_2);
				ClothParams clothParams11 = param;
				bool useRestoreRotation2 = clothParams11.UseRestoreRotation;
				BezierParam restoreRotationPower2 = clothParams11.GetRestoreRotationPower(ClothParams.Algorithm.Algorithm_2);
				float restoreRotationVelocityInfluence2 = param.GetRestoreRotationVelocityInfluence(ClothParams.Algorithm.Algorithm_2);
				ClothData clothData8 = clothData;
				int num7 = compositeRotation.AddGroup(teamId4, useClampRotation, clampRotationAngle2, useRestoreRotation2, restoreRotationPower2, restoreRotationVelocityInfluence2, clothData8.compositeRotationDataList, clothData8.compositeRotationRootInfoList);
				PhysicsManagerTeamData.TeamData teamData7 = instance.Team.teamDataList[team.TeamId];
				instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
				{
					particleChunk = teamData7.particleChunk,
					colliderChunk = teamData7.colliderChunk,
					skinningBoneChunk = teamData7.skinningBoneChunk,
					flag = teamData7.flag,
					dynamicFriction = teamData7.dynamicFriction,
					staticFriction = teamData7.staticFriction,
					selfCollisionRange = teamData7.selfCollisionRange,
					boneIndex = teamData7.boneIndex,
					initScale = teamData7.initScale,
					scaleRatio = teamData7.scaleRatio,
					scaleDirection = teamData7.scaleDirection,
					quaternionScale = teamData7.quaternionScale,
					time = teamData7.time,
					oldTime = teamData7.oldTime,
					addTime = teamData7.addTime,
					timeScale = teamData7.timeScale,
					nowTime = teamData7.nowTime,
					startTime = teamData7.startTime,
					updateCount = teamData7.updateCount,
					blendRatio = teamData7.blendRatio,
					externalForce = teamData7.externalForce,
					forceMassInfluence = teamData7.forceMassInfluence,
					forceWindInfluence = teamData7.forceWindInfluence,
					forceWindRandomScale = teamData7.forceWindRandomScale,
					forceWindSynchronization = teamData7.forceWindSynchronization,
					velocityWeight = teamData7.velocityWeight,
					velocityRecoverySpeed = teamData7.velocityRecoverySpeed,
					gravityDirection = teamData7.gravityDirection,
					forceMode = teamData7.forceMode,
					impactForce = teamData7.impactForce,
					calcCount = teamData7.calcCount,
					restoreDistanceGroupIndex = teamData7.restoreDistanceGroupIndex,
					triangleBendGroupIndex = teamData7.triangleBendGroupIndex,
					clampDistanceGroupIndex = teamData7.clampDistanceGroupIndex,
					clampDistance2GroupIndex = teamData7.clampDistance2GroupIndex,
					clampPositionGroupIndex = teamData7.clampPositionGroupIndex,
					clampRotationGroupIndex = teamData7.clampRotationGroupIndex,
					restoreRotationGroupIndex = teamData7.restoreRotationGroupIndex,
					adjustRotationGroupIndex = teamData7.adjustRotationGroupIndex,
					springGroupIndex = teamData7.springGroupIndex,
					volumeGroupIndex = teamData7.volumeGroupIndex,
					airLineGroupIndex = teamData7.airLineGroupIndex,
					lineWorkerGroupIndex = teamData7.lineWorkerGroupIndex,
					triangleWorkerGroupIndex = teamData7.triangleWorkerGroupIndex,
					selfCollisionGroupIndex = teamData7.selfCollisionGroupIndex,
					edgeCollisionGroupIndex = teamData7.edgeCollisionGroupIndex,
					penetrationGroupIndex = teamData7.penetrationGroupIndex,
					baseSkinningGroupIndex = teamData7.baseSkinningGroupIndex,
					twistGroupIndex = teamData7.twistGroupIndex,
					compositeRotationGroupIndex = (short)(ushort)(num7 & 0xFFFF)
				};
			}
			if (clothData.TwistConstraintCount >= 1 && clothData.triangleBendAlgorithm == ClothParams.Algorithm.Algorithm_2)
			{
				ClothParams clothParams12 = param;
				TwistConstraint twist = compute.Twist;
				bool useTriangleBend = clothParams12.UseTriangleBend;
				int teamId5 = team.TeamId;
				bool active;
				if (useTriangleBend)
				{
					active = clothParams12.GetUseTwistCorrection(ClothParams.Algorithm.Algorithm_2);
					clothParams12 = param;
				}
				else
				{
					active = false;
				}
				ClothData clothData9 = clothData;
				int num8 = twist.AddGroup(teamId5, active, clothParams12.TwistRecoveryPower, clothData9.twistDataList, clothData9.twistReferenceList);
				PhysicsManagerTeamData.TeamData teamData8 = instance.Team.teamDataList[team.TeamId];
				instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
				{
					particleChunk = teamData8.particleChunk,
					colliderChunk = teamData8.colliderChunk,
					skinningBoneChunk = teamData8.skinningBoneChunk,
					flag = teamData8.flag,
					dynamicFriction = teamData8.dynamicFriction,
					staticFriction = teamData8.staticFriction,
					selfCollisionRange = teamData8.selfCollisionRange,
					boneIndex = teamData8.boneIndex,
					initScale = teamData8.initScale,
					scaleRatio = teamData8.scaleRatio,
					scaleDirection = teamData8.scaleDirection,
					quaternionScale = teamData8.quaternionScale,
					time = teamData8.time,
					oldTime = teamData8.oldTime,
					addTime = teamData8.addTime,
					timeScale = teamData8.timeScale,
					nowTime = teamData8.nowTime,
					startTime = teamData8.startTime,
					updateCount = teamData8.updateCount,
					blendRatio = teamData8.blendRatio,
					externalForce = teamData8.externalForce,
					forceMassInfluence = teamData8.forceMassInfluence,
					forceWindInfluence = teamData8.forceWindInfluence,
					forceWindRandomScale = teamData8.forceWindRandomScale,
					forceWindSynchronization = teamData8.forceWindSynchronization,
					velocityWeight = teamData8.velocityWeight,
					velocityRecoverySpeed = teamData8.velocityRecoverySpeed,
					gravityDirection = teamData8.gravityDirection,
					forceMode = teamData8.forceMode,
					impactForce = teamData8.impactForce,
					calcCount = teamData8.calcCount,
					restoreDistanceGroupIndex = teamData8.restoreDistanceGroupIndex,
					triangleBendGroupIndex = teamData8.triangleBendGroupIndex,
					clampDistanceGroupIndex = teamData8.clampDistanceGroupIndex,
					clampDistance2GroupIndex = teamData8.clampDistance2GroupIndex,
					clampPositionGroupIndex = teamData8.clampPositionGroupIndex,
					clampRotationGroupIndex = teamData8.clampRotationGroupIndex,
					restoreRotationGroupIndex = teamData8.restoreRotationGroupIndex,
					adjustRotationGroupIndex = teamData8.adjustRotationGroupIndex,
					springGroupIndex = teamData8.springGroupIndex,
					volumeGroupIndex = teamData8.volumeGroupIndex,
					airLineGroupIndex = teamData8.airLineGroupIndex,
					lineWorkerGroupIndex = teamData8.lineWorkerGroupIndex,
					triangleWorkerGroupIndex = teamData8.triangleWorkerGroupIndex,
					selfCollisionGroupIndex = teamData8.selfCollisionGroupIndex,
					edgeCollisionGroupIndex = teamData8.edgeCollisionGroupIndex,
					penetrationGroupIndex = teamData8.penetrationGroupIndex,
					baseSkinningGroupIndex = teamData8.baseSkinningGroupIndex,
					twistGroupIndex = (short)(ushort)(num8 & 0xFFFF),
					compositeRotationGroupIndex = teamData8.compositeRotationGroupIndex
				};
			}
			if (param.UseTriangleBend && clothData.TriangleBendConstraintCount >= 1)
			{
				ClothParams clothParams13 = param;
				ClothParams.Algorithm triangleBendAlgorithm = clothData.triangleBendAlgorithm;
				TriangleBendConstraint triangleBend = compute.TriangleBend;
				int teamId6 = team.TeamId;
				bool useTriangleBend2 = clothParams13.UseTriangleBend;
				BezierParam triangleBendStiffness = clothParams13.GetTriangleBendStiffness(triangleBendAlgorithm);
				ClothData clothData10 = clothData;
				int num9 = triangleBend.AddGroup(teamId6, useTriangleBend2, triangleBendAlgorithm, triangleBendStiffness, clothData10.triangleBendDataList, clothData10.triangleBendReferenceList, clothData10.triangleBendWriteBufferCount);
				PhysicsManagerTeamData.TeamData teamData9 = instance.Team.teamDataList[team.TeamId];
				instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
				{
					particleChunk = teamData9.particleChunk,
					colliderChunk = teamData9.colliderChunk,
					skinningBoneChunk = teamData9.skinningBoneChunk,
					flag = teamData9.flag,
					dynamicFriction = teamData9.dynamicFriction,
					staticFriction = teamData9.staticFriction,
					selfCollisionRange = teamData9.selfCollisionRange,
					boneIndex = teamData9.boneIndex,
					initScale = teamData9.initScale,
					scaleRatio = teamData9.scaleRatio,
					scaleDirection = teamData9.scaleDirection,
					quaternionScale = teamData9.quaternionScale,
					time = teamData9.time,
					oldTime = teamData9.oldTime,
					addTime = teamData9.addTime,
					timeScale = teamData9.timeScale,
					nowTime = teamData9.nowTime,
					startTime = teamData9.startTime,
					updateCount = teamData9.updateCount,
					blendRatio = teamData9.blendRatio,
					externalForce = teamData9.externalForce,
					forceMassInfluence = teamData9.forceMassInfluence,
					forceWindInfluence = teamData9.forceWindInfluence,
					forceWindRandomScale = teamData9.forceWindRandomScale,
					forceWindSynchronization = teamData9.forceWindSynchronization,
					velocityWeight = teamData9.velocityWeight,
					velocityRecoverySpeed = teamData9.velocityRecoverySpeed,
					gravityDirection = teamData9.gravityDirection,
					forceMode = teamData9.forceMode,
					impactForce = teamData9.impactForce,
					calcCount = teamData9.calcCount,
					restoreDistanceGroupIndex = teamData9.restoreDistanceGroupIndex,
					triangleBendGroupIndex = (short)(ushort)(num9 & 0xFFFF),
					clampDistanceGroupIndex = teamData9.clampDistanceGroupIndex,
					clampDistance2GroupIndex = teamData9.clampDistance2GroupIndex,
					clampPositionGroupIndex = teamData9.clampPositionGroupIndex,
					clampRotationGroupIndex = teamData9.clampRotationGroupIndex,
					restoreRotationGroupIndex = teamData9.restoreRotationGroupIndex,
					adjustRotationGroupIndex = teamData9.adjustRotationGroupIndex,
					springGroupIndex = teamData9.springGroupIndex,
					volumeGroupIndex = teamData9.volumeGroupIndex,
					airLineGroupIndex = teamData9.airLineGroupIndex,
					lineWorkerGroupIndex = teamData9.lineWorkerGroupIndex,
					triangleWorkerGroupIndex = teamData9.triangleWorkerGroupIndex,
					selfCollisionGroupIndex = teamData9.selfCollisionGroupIndex,
					edgeCollisionGroupIndex = teamData9.edgeCollisionGroupIndex,
					penetrationGroupIndex = teamData9.penetrationGroupIndex,
					baseSkinningGroupIndex = teamData9.baseSkinningGroupIndex,
					twistGroupIndex = teamData9.twistGroupIndex,
					compositeRotationGroupIndex = teamData9.compositeRotationGroupIndex
				};
			}
			ClothParams clothParams14 = param;
			if (clothParams14.UseCollision)
			{
				PhysicsManagerTeamData.TeamData teamData10 = instance.Team.teamDataList[team.TeamId];
				bool useCollision = param.UseCollision;
				instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
				{
					particleChunk = teamData10.particleChunk,
					colliderChunk = teamData10.colliderChunk,
					skinningBoneChunk = teamData10.skinningBoneChunk,
					flag = ((teamData10.flag & 0x1F) | (teamData10.flag >> 6 << 6) | ((useCollision ? 1u : 0u) << 5)),
					dynamicFriction = teamData10.dynamicFriction,
					staticFriction = teamData10.staticFriction,
					selfCollisionRange = teamData10.selfCollisionRange,
					boneIndex = teamData10.boneIndex,
					initScale = teamData10.initScale,
					scaleRatio = teamData10.scaleRatio,
					scaleDirection = teamData10.scaleDirection,
					quaternionScale = teamData10.quaternionScale,
					time = teamData10.time,
					oldTime = teamData10.oldTime,
					addTime = teamData10.addTime,
					timeScale = teamData10.timeScale,
					nowTime = teamData10.nowTime,
					startTime = teamData10.startTime,
					updateCount = teamData10.updateCount,
					blendRatio = teamData10.blendRatio,
					externalForce = teamData10.externalForce,
					forceMassInfluence = teamData10.forceMassInfluence,
					forceWindInfluence = teamData10.forceWindInfluence,
					forceWindRandomScale = teamData10.forceWindRandomScale,
					forceWindSynchronization = teamData10.forceWindSynchronization,
					velocityWeight = teamData10.velocityWeight,
					velocityRecoverySpeed = teamData10.velocityRecoverySpeed,
					gravityDirection = teamData10.gravityDirection,
					forceMode = teamData10.forceMode,
					impactForce = teamData10.impactForce,
					calcCount = teamData10.calcCount,
					restoreDistanceGroupIndex = teamData10.restoreDistanceGroupIndex,
					triangleBendGroupIndex = teamData10.triangleBendGroupIndex,
					clampDistanceGroupIndex = teamData10.clampDistanceGroupIndex,
					clampDistance2GroupIndex = teamData10.clampDistance2GroupIndex,
					clampPositionGroupIndex = teamData10.clampPositionGroupIndex,
					clampRotationGroupIndex = teamData10.clampRotationGroupIndex,
					restoreRotationGroupIndex = teamData10.restoreRotationGroupIndex,
					adjustRotationGroupIndex = teamData10.adjustRotationGroupIndex,
					springGroupIndex = teamData10.springGroupIndex,
					volumeGroupIndex = teamData10.volumeGroupIndex,
					airLineGroupIndex = teamData10.airLineGroupIndex,
					lineWorkerGroupIndex = teamData10.lineWorkerGroupIndex,
					triangleWorkerGroupIndex = teamData10.triangleWorkerGroupIndex,
					selfCollisionGroupIndex = teamData10.selfCollisionGroupIndex,
					edgeCollisionGroupIndex = teamData10.edgeCollisionGroupIndex,
					penetrationGroupIndex = teamData10.penetrationGroupIndex,
					baseSkinningGroupIndex = teamData10.baseSkinningGroupIndex,
					twistGroupIndex = teamData10.twistGroupIndex,
					compositeRotationGroupIndex = teamData10.compositeRotationGroupIndex
				};
				clothParams14 = param;
			}
			if (clothParams14.UsePenetration && clothData.PenetrationCount >= 1)
			{
				ClothParams clothParams15 = param;
				ClothData clothData11 = clothData;
				PenetrationConstraint penetration = compute.Penetration;
				bool usePenetration = clothParams15.UsePenetration;
				int num10 = penetration.AddGroup(team.TeamId, refDataArray: clothData11.penetrationReferenceList, bonePenetrationDataArray: clothData11.penetrationDirectionDataList, moveLimitDataList: clothData11.penetrationDataList, maxDepth: clothParams15.PenetrationMaxDepth, radius: clothParams15.GetPenetrationRadius(), distance: clothParams15.GetPenetrationDistance(), active: usePenetration, mode: clothData11.penetrationMode);
				PhysicsManagerTeamData.TeamData teamData11 = instance.Team.teamDataList[team.TeamId];
				instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
				{
					particleChunk = teamData11.particleChunk,
					colliderChunk = teamData11.colliderChunk,
					skinningBoneChunk = teamData11.skinningBoneChunk,
					flag = teamData11.flag,
					dynamicFriction = teamData11.dynamicFriction,
					staticFriction = teamData11.staticFriction,
					selfCollisionRange = teamData11.selfCollisionRange,
					boneIndex = teamData11.boneIndex,
					initScale = teamData11.initScale,
					scaleRatio = teamData11.scaleRatio,
					scaleDirection = teamData11.scaleDirection,
					quaternionScale = teamData11.quaternionScale,
					time = teamData11.time,
					oldTime = teamData11.oldTime,
					addTime = teamData11.addTime,
					timeScale = teamData11.timeScale,
					nowTime = teamData11.nowTime,
					startTime = teamData11.startTime,
					updateCount = teamData11.updateCount,
					blendRatio = teamData11.blendRatio,
					externalForce = teamData11.externalForce,
					forceMassInfluence = teamData11.forceMassInfluence,
					forceWindInfluence = teamData11.forceWindInfluence,
					forceWindRandomScale = teamData11.forceWindRandomScale,
					forceWindSynchronization = teamData11.forceWindSynchronization,
					velocityWeight = teamData11.velocityWeight,
					velocityRecoverySpeed = teamData11.velocityRecoverySpeed,
					gravityDirection = teamData11.gravityDirection,
					forceMode = teamData11.forceMode,
					impactForce = teamData11.impactForce,
					calcCount = teamData11.calcCount,
					restoreDistanceGroupIndex = teamData11.restoreDistanceGroupIndex,
					triangleBendGroupIndex = teamData11.triangleBendGroupIndex,
					clampDistanceGroupIndex = teamData11.clampDistanceGroupIndex,
					clampDistance2GroupIndex = teamData11.clampDistance2GroupIndex,
					clampPositionGroupIndex = teamData11.clampPositionGroupIndex,
					clampRotationGroupIndex = teamData11.clampRotationGroupIndex,
					restoreRotationGroupIndex = teamData11.restoreRotationGroupIndex,
					adjustRotationGroupIndex = teamData11.adjustRotationGroupIndex,
					springGroupIndex = teamData11.springGroupIndex,
					volumeGroupIndex = teamData11.volumeGroupIndex,
					airLineGroupIndex = teamData11.airLineGroupIndex,
					lineWorkerGroupIndex = teamData11.lineWorkerGroupIndex,
					triangleWorkerGroupIndex = teamData11.triangleWorkerGroupIndex,
					selfCollisionGroupIndex = teamData11.selfCollisionGroupIndex,
					edgeCollisionGroupIndex = teamData11.edgeCollisionGroupIndex,
					penetrationGroupIndex = (short)(ushort)(num10 & 0xFFFF),
					baseSkinningGroupIndex = teamData11.baseSkinningGroupIndex,
					twistGroupIndex = teamData11.twistGroupIndex,
					compositeRotationGroupIndex = teamData11.compositeRotationGroupIndex
				};
			}
			bool flag = team is MagicaBoneSpring;
			if (!flag || !flag)
			{
				bool flag2 = team is MagicaMeshSpring;
				if (!flag2 || !flag2)
				{
					goto IL_4314;
				}
			}
			ClothParams clothParams16 = param;
			int num11 = compute.AdjustRotationWorker.AddGroup(team.TeamId, active: true, (int)clothParams16.AdjustRotationMode, clothParams16.AdjustRotationVector, clothData.adjustRotationDataList);
			PhysicsManagerTeamData.TeamData teamData12 = instance.Team.teamDataList[team.TeamId];
			instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
			{
				particleChunk = teamData12.particleChunk,
				colliderChunk = teamData12.colliderChunk,
				skinningBoneChunk = teamData12.skinningBoneChunk,
				flag = teamData12.flag,
				dynamicFriction = teamData12.dynamicFriction,
				staticFriction = teamData12.staticFriction,
				selfCollisionRange = teamData12.selfCollisionRange,
				boneIndex = teamData12.boneIndex,
				initScale = teamData12.initScale,
				scaleRatio = teamData12.scaleRatio,
				scaleDirection = teamData12.scaleDirection,
				quaternionScale = teamData12.quaternionScale,
				time = teamData12.time,
				oldTime = teamData12.oldTime,
				addTime = teamData12.addTime,
				timeScale = teamData12.timeScale,
				nowTime = teamData12.nowTime,
				startTime = teamData12.startTime,
				updateCount = teamData12.updateCount,
				blendRatio = teamData12.blendRatio,
				externalForce = teamData12.externalForce,
				forceMassInfluence = teamData12.forceMassInfluence,
				forceWindInfluence = teamData12.forceWindInfluence,
				forceWindRandomScale = teamData12.forceWindRandomScale,
				forceWindSynchronization = teamData12.forceWindSynchronization,
				velocityWeight = teamData12.velocityWeight,
				velocityRecoverySpeed = teamData12.velocityRecoverySpeed,
				gravityDirection = teamData12.gravityDirection,
				forceMode = teamData12.forceMode,
				impactForce = teamData12.impactForce,
				calcCount = teamData12.calcCount,
				restoreDistanceGroupIndex = teamData12.restoreDistanceGroupIndex,
				triangleBendGroupIndex = teamData12.triangleBendGroupIndex,
				clampDistanceGroupIndex = teamData12.clampDistanceGroupIndex,
				clampDistance2GroupIndex = teamData12.clampDistance2GroupIndex,
				clampPositionGroupIndex = teamData12.clampPositionGroupIndex,
				clampRotationGroupIndex = teamData12.clampRotationGroupIndex,
				restoreRotationGroupIndex = teamData12.restoreRotationGroupIndex,
				adjustRotationGroupIndex = (short)(ushort)(num11 & 0xFFFF),
				springGroupIndex = teamData12.springGroupIndex,
				volumeGroupIndex = teamData12.volumeGroupIndex,
				airLineGroupIndex = teamData12.airLineGroupIndex,
				lineWorkerGroupIndex = teamData12.lineWorkerGroupIndex,
				triangleWorkerGroupIndex = teamData12.triangleWorkerGroupIndex,
				selfCollisionGroupIndex = teamData12.selfCollisionGroupIndex,
				edgeCollisionGroupIndex = teamData12.edgeCollisionGroupIndex,
				penetrationGroupIndex = teamData12.penetrationGroupIndex,
				baseSkinningGroupIndex = teamData12.baseSkinningGroupIndex,
				twistGroupIndex = teamData12.twistGroupIndex,
				compositeRotationGroupIndex = teamData12.compositeRotationGroupIndex
			};
			IL_4314:
			ClothData clothData12 = clothData;
			LineWorker.LineRotationData[] lineRotationDataList = clothData12.lineRotationDataList;
			if (lineRotationDataList != null && lineRotationDataList.Length != 0)
			{
				ClothParams clothParams17 = param;
				int num12 = compute.LineWorker.AddGroup(team.TeamId, rootInfoArray: clothData12.lineRotationRootInfoList, avarage: clothParams17.UseLineAvarageRotation, dataArray: lineRotationDataList);
				PhysicsManagerTeamData.TeamData teamData13 = instance.Team.teamDataList[team.TeamId];
				instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
				{
					particleChunk = teamData13.particleChunk,
					colliderChunk = teamData13.colliderChunk,
					skinningBoneChunk = teamData13.skinningBoneChunk,
					flag = teamData13.flag,
					dynamicFriction = teamData13.dynamicFriction,
					staticFriction = teamData13.staticFriction,
					selfCollisionRange = teamData13.selfCollisionRange,
					boneIndex = teamData13.boneIndex,
					initScale = teamData13.initScale,
					scaleRatio = teamData13.scaleRatio,
					scaleDirection = teamData13.scaleDirection,
					quaternionScale = teamData13.quaternionScale,
					time = teamData13.time,
					oldTime = teamData13.oldTime,
					addTime = teamData13.addTime,
					timeScale = teamData13.timeScale,
					nowTime = teamData13.nowTime,
					startTime = teamData13.startTime,
					updateCount = teamData13.updateCount,
					blendRatio = teamData13.blendRatio,
					externalForce = teamData13.externalForce,
					forceMassInfluence = teamData13.forceMassInfluence,
					forceWindInfluence = teamData13.forceWindInfluence,
					forceWindRandomScale = teamData13.forceWindRandomScale,
					forceWindSynchronization = teamData13.forceWindSynchronization,
					velocityWeight = teamData13.velocityWeight,
					velocityRecoverySpeed = teamData13.velocityRecoverySpeed,
					gravityDirection = teamData13.gravityDirection,
					forceMode = teamData13.forceMode,
					impactForce = teamData13.impactForce,
					calcCount = teamData13.calcCount,
					restoreDistanceGroupIndex = teamData13.restoreDistanceGroupIndex,
					triangleBendGroupIndex = teamData13.triangleBendGroupIndex,
					clampDistanceGroupIndex = teamData13.clampDistanceGroupIndex,
					clampDistance2GroupIndex = teamData13.clampDistance2GroupIndex,
					clampPositionGroupIndex = teamData13.clampPositionGroupIndex,
					clampRotationGroupIndex = teamData13.clampRotationGroupIndex,
					restoreRotationGroupIndex = teamData13.restoreRotationGroupIndex,
					adjustRotationGroupIndex = teamData13.adjustRotationGroupIndex,
					springGroupIndex = teamData13.springGroupIndex,
					volumeGroupIndex = teamData13.volumeGroupIndex,
					airLineGroupIndex = teamData13.airLineGroupIndex,
					lineWorkerGroupIndex = (short)(ushort)(num12 & 0xFFFF),
					triangleWorkerGroupIndex = teamData13.triangleWorkerGroupIndex,
					selfCollisionGroupIndex = teamData13.selfCollisionGroupIndex,
					edgeCollisionGroupIndex = teamData13.edgeCollisionGroupIndex,
					penetrationGroupIndex = teamData13.penetrationGroupIndex,
					baseSkinningGroupIndex = teamData13.baseSkinningGroupIndex,
					twistGroupIndex = teamData13.twistGroupIndex,
					compositeRotationGroupIndex = teamData13.compositeRotationGroupIndex
				};
				clothData12 = clothData;
			}
			TriangleWorker.TriangleRotationData[] triangleRotationDataList = clothData12.triangleRotationDataList;
			if (triangleRotationDataList != null && triangleRotationDataList.Length != 0)
			{
				int num13 = compute.TriangleWorker.AddGroup(indexArray: clothData12.triangleRotationIndexList, teamId: team.TeamId, dataArray: triangleRotationDataList);
				PhysicsManagerTeamData.TeamData teamData14 = instance.Team.teamDataList[team.TeamId];
				instance.Team.teamDataList[team.TeamId] = new PhysicsManagerTeamData.TeamData
				{
					particleChunk = teamData14.particleChunk,
					colliderChunk = teamData14.colliderChunk,
					skinningBoneChunk = teamData14.skinningBoneChunk,
					flag = teamData14.flag,
					dynamicFriction = teamData14.dynamicFriction,
					staticFriction = teamData14.staticFriction,
					selfCollisionRange = teamData14.selfCollisionRange,
					boneIndex = teamData14.boneIndex,
					initScale = teamData14.initScale,
					scaleRatio = teamData14.scaleRatio,
					scaleDirection = teamData14.scaleDirection,
					quaternionScale = teamData14.quaternionScale,
					time = teamData14.time,
					oldTime = teamData14.oldTime,
					addTime = teamData14.addTime,
					timeScale = teamData14.timeScale,
					nowTime = teamData14.nowTime,
					startTime = teamData14.startTime,
					updateCount = teamData14.updateCount,
					blendRatio = teamData14.blendRatio,
					externalForce = teamData14.externalForce,
					forceMassInfluence = teamData14.forceMassInfluence,
					forceWindInfluence = teamData14.forceWindInfluence,
					forceWindRandomScale = teamData14.forceWindRandomScale,
					forceWindSynchronization = teamData14.forceWindSynchronization,
					velocityWeight = teamData14.velocityWeight,
					velocityRecoverySpeed = teamData14.velocityRecoverySpeed,
					gravityDirection = teamData14.gravityDirection,
					forceMode = teamData14.forceMode,
					impactForce = teamData14.impactForce,
					calcCount = teamData14.calcCount,
					restoreDistanceGroupIndex = teamData14.restoreDistanceGroupIndex,
					triangleBendGroupIndex = teamData14.triangleBendGroupIndex,
					clampDistanceGroupIndex = teamData14.clampDistanceGroupIndex,
					clampDistance2GroupIndex = teamData14.clampDistance2GroupIndex,
					clampPositionGroupIndex = teamData14.clampPositionGroupIndex,
					clampRotationGroupIndex = teamData14.clampRotationGroupIndex,
					restoreRotationGroupIndex = teamData14.restoreRotationGroupIndex,
					adjustRotationGroupIndex = teamData14.adjustRotationGroupIndex,
					springGroupIndex = teamData14.springGroupIndex,
					volumeGroupIndex = teamData14.volumeGroupIndex,
					airLineGroupIndex = teamData14.airLineGroupIndex,
					lineWorkerGroupIndex = teamData14.lineWorkerGroupIndex,
					triangleWorkerGroupIndex = (short)(ushort)(num13 & 0xFFFF),
					selfCollisionGroupIndex = teamData14.selfCollisionGroupIndex,
					edgeCollisionGroupIndex = teamData14.edgeCollisionGroupIndex,
					penetrationGroupIndex = teamData14.penetrationGroupIndex,
					baseSkinningGroupIndex = teamData14.baseSkinningGroupIndex,
					twistGroupIndex = teamData14.twistGroupIndex,
					compositeRotationGroupIndex = teamData14.compositeRotationGroupIndex
				};
			}
			instance.Team.SetFlag(team.TeamId, 4u, param.UseFixedNonRotation);
		}

		public void ClothDispose(PhysicsTeam team)
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				CreateSingleton<MagicaPhysicsManager>.Instance.Compute.RemoveTeam(team.TeamId);
				team.RemoveAllParticle();
			}
		}

		public void ClothActive(PhysicsTeam team, ClothParams param, ClothData clothData)
		{
			MagicaPhysicsManager instance = CreateSingleton<MagicaPhysicsManager>.Instance;
			global::UnityEngine.Transform transform = ((!param.GetInfluenceTarget()) ? team.transform : param.GetInfluenceTarget());
			teamBoneIndex = instance.Bone.AddBone(transform);
			instance.Team.SetBoneIndex(team.TeamId, teamBoneIndex, clothData.initScale);
			team.InfluenceTarget = transform;
		}

		public void ClothInactive(PhysicsTeam team)
		{
			if (CreateSingleton<MagicaPhysicsManager>.IsInstance())
			{
				MagicaPhysicsManager instance = CreateSingleton<MagicaPhysicsManager>.Instance;
				bool flag = instance.Bone.RemoveBone(teamBoneIndex);
				instance.Team.SetBoneIndex(team.TeamId, -1, global::UnityEngine.Vector3.zero);
				instance.Team.RemoveSkinningBoneIndex(team.TeamId);
			}
		}

		internal void ReplaceBone<T>(PhysicsTeam team, ClothParams param, global::System.Collections.Generic.Dictionary<T, global::UnityEngine.Transform> boneReplaceDict) where T : class
		{
			global::UnityEngine.Transform influenceTarget = param.GetInfluenceTarget();
			if ((bool)influenceTarget)
			{
				param.SetInfluenceTarget(MeshUtility.GetReplaceBone(influenceTarget, boneReplaceDict));
			}
		}

		internal global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> GetUsedBones(PhysicsTeam team, ClothParams param)
		{
			global::System.Collections.Generic.HashSet<global::UnityEngine.Transform> hashSet = new global::System.Collections.Generic.HashSet<global::UnityEngine.Transform>();
			bool flag = hashSet.Add(param.GetInfluenceTarget());
			return hashSet;
		}

		public void ChangeUseUnityPhysics(bool sw)
		{
			CreateSingleton<MagicaPhysicsManager>.Instance.Bone.ChangeUnityPhysicsCount(teamBoneIndex, sw);
		}

		public void ChangeData(PhysicsTeam team, ClothParams param, ClothData clothData)
		{
			if (!global::UnityEngine.Application.isPlaying || !CreateSingleton<MagicaPhysicsManager>.IsInstance() || team == null)
			{
				return;
			}
			MagicaPhysicsManager instance = CreateSingleton<MagicaPhysicsManager>.Instance;
			PhysicsManagerCompute compute = instance.Compute;
			if (param.ChangedParam(ClothParams.ParamType.Radius) && team.ParticleChunk.dataLength >= 1)
			{
				int num = 0;
				while (true)
				{
					int startIndex = team.ParticleChunk.startIndex;
					float radius = param.GetRadius(instance.Particle.depthList[num + startIndex]);
					instance.Particle.SetRadius(num + startIndex, new global::Unity.Mathematics.float3
					{
						x = radius,
						y = radius,
						z = radius
					});
					if (num + 1 >= team.ParticleChunk.dataLength)
					{
						break;
					}
					num++;
				}
			}
			int num2;
			if (param.ChangedParam(ClothParams.ParamType.Mass))
			{
				instance.Team.SetMass(mass: param.GetMass(), teamId: team.TeamId);
				num2 = 1;
			}
			else
			{
				num2 = 0;
			}
			if (param.ChangedParam(ClothParams.ParamType.Gravity))
			{
				instance.Team.SetGravity(team.TeamId, param.GetGravity());
				instance.Team.SetGravityDirection(team.TeamId, param.GravityDirection);
			}
			if (param.ChangedParam(ClothParams.ParamType.Drag))
			{
				instance.Team.SetDrag(team.TeamId, param.GetDrag());
			}
			if (param.ChangedParam(ClothParams.ParamType.MaxVelocity))
			{
				instance.Team.SetMaxVelocity(team.TeamId, param.GetMaxVelocity());
			}
			if (param.ChangedParam(ClothParams.ParamType.ExternalForce))
			{
				instance.Team.SetExternalForce(windRandomScale: param.WindRandomScale, windSynchronization: param.WindSynchronization, windInfluence: param.WindInfluence, massInfluence: param.MassInfluence, teamId: team.TeamId);
				instance.Team.SetDepthInfluence(depthInfluence: param.GetDepthInfluence(), teamId: team.TeamId);
			}
			if (param.ChangedParam(ClothParams.ParamType.ColliderCollision))
			{
				instance.Team.SetFriction(staticFriction: param.StaticFriction, dynamicFriction: param.DynamicFriction, teamId: team.TeamId);
			}
			if (param.ChangedParam(ClothParams.ParamType.WorldInfluence))
			{
				instance.Team.SetWorldInfluence(teamId: team.TeamId, maxSpeed: param.MaxMoveSpeed, maxRotatinSpeed: param.MaxRotationSpeed, moveInfluence: param.GetWorldMoveInfluence(), rotInfluence: param.GetWorldRotationInfluence(), teleportDistance: param.TeleportDistance, teleportRotation: param.TeleportRotation, resetStabilizationTime: param.ResetStabilizationTime, teleportMode: param.TeleportResetMode, clampRotation: param.GetClampRotationAngle(clothData.clampRotationAlgorithm), resetTeleport: param.UseResetTeleport, useClampRotation: param.UseClampRotation);
			}
			if ((num2 | (param.ChangedParam(ClothParams.ParamType.RestoreDistance) ? 1 : 0)) != 0)
			{
				compute.RestoreDistance.ChangeParam(nearStiffness: param.GetNearDistanceStiffness(), useNear: param.UseNearDistance, bendStiffness: param.GetBendDistanceStiffness(), useBend: param.UseBendDistance, structStiffness: param.GetStructDistanceStiffness(), velocityInfluence: param.RestoreDistanceVelocityInfluence, mass: param.GetMass(), teamId: team.TeamId);
			}
			if (param.ChangedParam(ClothParams.ParamType.TriangleBend))
			{
				ClothParams.Algorithm triangleBendAlgorithm = clothData.triangleBendAlgorithm;
				compute.TriangleBend.ChangeParam(team.TeamId, param.UseTriangleBend, param.GetTriangleBendStiffness(triangleBendAlgorithm));
				compute.Twist.ChangeParam(team.TeamId, param.UseTriangleBend && param.GetUseTwistCorrection(clothData.triangleBendAlgorithm), param.TwistRecoveryPower);
			}
			if (param.ChangedParam(ClothParams.ParamType.ClampDistance))
			{
				compute.ClampDistance.ChangeParam(team.TeamId, param.UseClampDistanceRatio, param.ClampDistanceMinRatio, param.ClampDistanceMaxRatio, param.ClampDistanceVelocityInfluence);
			}
			if (param.ChangedParam(ClothParams.ParamType.ClampPosition))
			{
				compute.ClampPosition.ChangeParam(team.TeamId, param.UseClampPositionLength, param.GetClampPositionLength(), param.ClampPositionAxisRatio, param.ClampPositionVelocityInfluence);
			}
			if (param.ChangedParam(ClothParams.ParamType.RestoreRotation))
			{
				switch (clothData.clampRotationAlgorithm)
				{
				case ClothParams.Algorithm.Algorithm_1:
				{
					ClothParams.Algorithm restoreRotationAlgorithm = clothData.restoreRotationAlgorithm;
					compute.RestoreRotation.ChangeParam(team.TeamId, param.UseRestoreRotation, param.GetRestoreRotationPower(restoreRotationAlgorithm), param.GetRestoreRotationVelocityInfluence(clothData.restoreRotationAlgorithm));
					break;
				}
				case ClothParams.Algorithm.Algorithm_2:
					compute.CompositeRotation.ChangeParam(team.TeamId, param.UseClampRotation, param.GetClampRotationAngle(ClothParams.Algorithm.Algorithm_2), param.UseRestoreRotation, param.GetRestoreRotationPower(ClothParams.Algorithm.Algorithm_2), param.GetRestoreRotationVelocityInfluence(ClothParams.Algorithm.Algorithm_2));
					break;
				}
			}
			if (param.ChangedParam(ClothParams.ParamType.ClampRotation))
			{
				ClothParams.Algorithm clampRotationAlgorithm = clothData.clampRotationAlgorithm;
				PhysicsManagerTeamData team2;
				switch (clampRotationAlgorithm)
				{
				case ClothParams.Algorithm.Algorithm_1:
					compute.ClampRotation.ChangeParam(team.TeamId, param.UseClampRotation, param.GetClampRotationAngle(ClothParams.Algorithm.Algorithm_1), param.ClampRotationVelocityInfluence);
					team2 = instance.Team;
					break;
				default:
					team2 = instance.Team;
					break;
				case ClothParams.Algorithm.Algorithm_2:
					compute.CompositeRotation.ChangeParam(team.TeamId, param.UseClampRotation, param.GetClampRotationAngle(ClothParams.Algorithm.Algorithm_2), param.UseRestoreRotation, param.GetRestoreRotationPower(ClothParams.Algorithm.Algorithm_2), param.GetRestoreRotationVelocityInfluence(ClothParams.Algorithm.Algorithm_2));
					team2 = instance.Team;
					break;
				}
				team2.SetClampRotation(team.TeamId, param.UseClampRotation, param.GetClampRotationAngle(clampRotationAlgorithm));
			}
			if (param.ChangedParam(ClothParams.ParamType.AdjustRotation))
			{
				compute.AdjustRotationWorker.ChangeParam(team.TeamId, active: true, (int)param.AdjustRotationMode, param.AdjustRotationVector);
			}
			if (param.ChangedParam(ClothParams.ParamType.ColliderCollision))
			{
				compute.Collision.ChangeParam(useCollision: param.UseCollision, teamId: team.TeamId);
			}
			if (param.ChangedParam(ClothParams.ParamType.Spring))
			{
				compute.Spring.ChangeParam(team.TeamId, param.UseSpring, param.GetSpringPower());
			}
			if (param.ChangedParam(ClothParams.ParamType.RotationInterpolation))
			{
				compute.LineWorker.ChangeParam(avarage: param.UseLineAvarageRotation, teamId: team.TeamId);
				instance.Team.SetFlag(sw: param.UseFixedNonRotation, teamId: team.TeamId, flag: 4u);
			}
			if (param.ChangedParam(ClothParams.ParamType.Penetration))
			{
				compute.Penetration.ChangeParam(maxDepth: param.PenetrationMaxDepth, radius: param.GetPenetrationRadius(), distance: param.GetPenetrationDistance(), active: param.UsePenetration, teamId: team.TeamId);
			}
			param.ClearChangeParam();
		}
	}
}
