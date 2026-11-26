using System;
using System.Collections.Generic;
using CP;
using ReSekai.Decompiler;
using Sekai.Live;
using Sekai.LivePerformance;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class FarBaseAvatar : global::UnityEngine.MonoBehaviour
	{
		private const int BASE_RENDER_QUEUE = 2004;

		private global::UnityEngine.Animator animator;

		private float animationOffset;

		private global::CP.PlayableAnimator playableAnimator;

		private global::UnityEngine.SkinnedMeshRenderer MeshRenderer;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterAvatarMotion> motionDict = new global::System.Collections.Generic.Dictionary<string, global::Sekai.MasterAvatarMotion>();

		public bool AdjustRhythm { get; private set; }

		public global::UnityEngine.Mesh BakedMesh { get; set; }

		public global::UnityEngine.Material Material { get; private set; }

		private void OnDestroy()
		{
			if (Material != null)
			{
				UnityEngine.Object.Destroy(Material);
			}
		}

		public void Setup(string bundleName, float animationOffset, int index)
		{
			global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadGameObject(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarBundleName(bundleName), "audience"), transform);
			this.animationOffset = animationOffset + animationOffset + -1f;
			SetupMesh(index);
			SetupAnimation();
		}

		public void SetupMesh(int index)
		{
			MeshRenderer = gameObject.GetComponentInChildren<global::UnityEngine.SkinnedMeshRenderer>();
			BakedMesh = new global::UnityEngine.Mesh();
			BakeMesh();
			Material = new global::UnityEngine.Material(MeshRenderer.sharedMaterial);
			Material.renderQueue = index + 2004;
			Material.enableInstancing = true;
			MeshRenderer.sharedMaterial = Material;
			MeshRenderer.enabled = false;
		}

		public void SetupAnimation()
		{
			animator = gameObject.GetComponentInChildren<global::UnityEngine.Animator>();
			playableAnimator = gameObject.AddComponent<global::CP.PlayableAnimator>();
			playableAnimator.Initialize("AvatarGraph", 1, global::CP.PlayableAnimator.InputPlayableUseType.Recycle, 8);
			PlayIdle();
			playableAnimator.FinalizeSetup(animator);
			playableAnimator.RegisterAnimationFinishCallBack(0, OnFinishMotion);
		}

		public void BakeMesh()
		{
			MeshRenderer.BakeMesh(BakedMesh);
		}

		public void PlayIdle()
		{
			var idle = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(1);
			if (idle != null)
			{
				ChangeMotion(idle, 0.1f);
			}
		}

		public void ChangeMotion(global::Sekai.MasterAvatarMotion motion, float fadeTime = 0f)
		{
			if (motion == null) return;
			motionDict[motion.assetbundleName] = motion;
			if (!playableAnimator.ExistsAnimation(motion.assetbundleName))
			{
				global::UnityEngine.AnimationClip animationClip = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.AnimationClip>(global::Sekai.AssetBundleNames.GetVirtualLiveAvatarMotionBundleName(), motion.assetbundleName);
				playableAnimator.RegisterAnimationClip(0, animationClip);
			}
			global::CP.PlayableAnimator.PlayableBlender playableBlender = playableAnimator.ChangeAnimation(0, motion.assetbundleName, fadeTime);
			playableAnimator.SetAnimationNormalizeTime(0, animationOffset * 0.05f);
		}

		public void StartAdjustRhythm()
		{
			AdjustRhythm = true;
		}

		public void UpdateRhythm(global::Sekai.Live.MusicScoreInfo info, AvatarEvent performanceEvent)
		{
			string currentAnimationName = this.playableAnimator.GetCurrentAnimationName(0);
			global::Sekai.MasterAvatarMotion masterAvatarMotion = motionDict[currentAnimationName];
			if (!AdjustRhythm)
			{
				return;
			}
			if (masterAvatarMotion == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (performanceEvent != null && masterAvatarMotion.syncMusicFlg)
			{
				global::CP.PlayableAnimator playableAnimator = this.playableAnimator;
				if (playableAnimator is null)
				{
					throw new global::System.NullReferenceException();
				}
				float num = animationOffset;
				float loopBars = performanceEvent.LoopBars;
				float offset = performanceEvent.Offset;
				int bar = performanceEvent.Bar;
				float barProgress = performanceEvent.BarProgress;
				playableAnimator.SetAnimationNormalizeTime(0, global::ReSekai.Decompiler.NativeImports.fmodf((loopBars + (info.barProgress + (float)info.bar + num * offset) - (barProgress + (float)bar)) / loopBars, 1f));
			}
		}

		public void UpdateRhythm(global::Sekai.Live.MusicScoreInfo info, global::Sekai.LivePerformance.AvatarBehaviour.EventData timelineEvent)
		{
			string currentAnimationName = this.playableAnimator.GetCurrentAnimationName(0);
			global::Sekai.MasterAvatarMotion masterAvatarMotion = motionDict[currentAnimationName];
			if (!AdjustRhythm)
			{
				return;
			}
			if (masterAvatarMotion == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (timelineEvent != null && masterAvatarMotion.syncMusicFlg)
			{
				global::CP.PlayableAnimator playableAnimator = this.playableAnimator;
				if (playableAnimator is null)
				{
					throw new global::System.NullReferenceException();
				}
				float num = animationOffset;
				float repeatCount = timelineEvent.repeatCount;
				float noise = timelineEvent.noise;
				playableAnimator.SetAnimationNormalizeTime(0, global::ReSekai.Decompiler.NativeImports.fmodf(repeatCount * (info.barProgress + (float)info.bar + num * noise), 1f));
			}
		}

		public void EndAdjustRhythm()
		{
			AdjustRhythm = false;
			PlayIdle();
		}

		private void OnFinishMotion(string motionName, int loopCount)
		{
			if (!playableAnimator.GetCurrentAnimationClip(0).isLooping)
			{
				PlayIdle();
			}
		}
	}
}
