using System;
using System.Collections.Generic;
using Sekai.Core;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class UberObjectBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[CustomLabel("プレハブ")]
		public global::UnityEngine.GameObject prefab;

		[CustomLabel("キャラクター配置番号")]
		public int characterID = -1;

		[CustomLabel("オフセット")]
		public global::UnityEngine.Vector3 offset;

		[CustomLabel("durationをclipに合わせる")]
		public bool isMatchedDutation;

		private global::UnityEngine.GameObject go;

		private global::UnityEngine.Animator animator;

		private global::UnityEngine.ParticleSystem[] particleSystems;

		private global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> rootParticles;

		private bool isIncludedLoop;

		private global::System.Collections.Generic.List<global::UnityEngine.Renderer> renderers;

		private global::System.Collections.Generic.List<global::UnityEngine.Renderer> particleRenderers;

		private float playablePreTime;

		private global::UnityEngine.Transform parent;

		private bool hasParent;

		public global::System.Action OnDestroy { get; set; }

		public void SetUberObjectInstance(global::UnityEngine.GameObject instance)
		{
			go = instance;
			if (go == null)
			{
				return;
			}
			particleSystems = go.GetComponentsInChildren<global::UnityEngine.ParticleSystem>();
			rootParticles = new global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem>();
			global::UnityEngine.ParticleSystem[] array = particleSystems;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.ParticleSystem particleSystem = array[(nint)num];
					particleSystem.randomSeed = 0u;
					global::UnityEngine.Transform transform = particleSystem.transform.parent;
					if (transform == null || transform.GetComponent<global::UnityEngine.ParticleSystem>() == null)
					{
						rootParticles.Add(particleSystem);
						particleSystem.Stop();
					}
					if (particleSystem.loop)
					{
						isIncludedLoop = true;
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			renderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
			particleRenderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
			global::UnityEngine.Renderer[] componentsInChildren = go.GetComponentsInChildren<global::UnityEngine.Renderer>();
			if (componentsInChildren.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num3];
					((!(renderer.GetComponent<global::UnityEngine.ParticleSystem>() != null)) ? renderers : particleRenderers).Add(renderer);
					if (num4 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			animator = go.GetComponentInChildren<global::UnityEngine.Animator>();
			if (animator != null)
			{
				animator.enabled = false;
			}
			go.SetActive(value: true);
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableDestroy(playable);
			OnDestroy?.Invoke();
			global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> list = rootParticles;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
			}
			rootParticles = null;
			global::System.Collections.Generic.List<global::UnityEngine.Renderer> list2 = renderers;
			if (list2 != null)
			{
				int count2 = list2.Count;
				list2.Clear();
			}
			renderers = null;
			global::System.Collections.Generic.List<global::UnityEngine.Renderer> list3 = particleRenderers;
			if (list3 != null)
			{
				int count3 = list3.Count;
				list3.Clear();
			}
			particleRenderers = null;
		}

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStart(playable);
			if (!(go == null))
			{
				SetParent(FindCharacterPositionNote(characterID));
			}
		}

		private global::UnityEngine.Transform FindCharacterPositionNote(int id)
		{
			if ((uint)id >> 31 << 31 == 0)
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.Find("Character" + (int)id);
				if (gameObject == null)
				{
					return null;
				}
				global::Sekai.Core.CharacterModel component = gameObject.GetComponent<global::Sekai.Core.CharacterModel>();
				if (component == null)
				{
					return null;
				}
				return component.PositionNote;
			}
			return null;
		}

		public void SetParent(global::UnityEngine.Transform parent)
		{
			if (!(parent == null))
			{
				this.parent = parent;
				hasParent = true;
			}
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			if (go == null)
			{
				return;
			}
			double time = playable.GetTime();
			float time2 = (float)time;
			bool flag = isIncludedLoop;
			playablePreTime = (float)time;
			if (!flag && isMatchedDutation)
			{
				double duration = playable.GetDuration();
				global::UnityEngine.ParticleSystem[] array = particleSystems;
				float num = time2;
				int num2 = 0;
				long num3 = 0L;
				while (num2 < array.Length)
				{
					global::UnityEngine.ParticleSystem.MainModule main = array[(nint)num3].main;
					main.duration = (float)duration - num;
					array = particleSystems;
					num2++;
					num3++;
				}
			}
			if (hasParent)
			{
				go.transform.SetParent(parent);
			}
			go.transform.localPosition = offset;
			go.transform.localRotation = global::UnityEngine.Quaternion.identity;
			global::System.Collections.Generic.List<global::UnityEngine.Renderer> list;
			if (global::UnityEngine.Application.isPlaying)
			{
				if (time2 > 0.1f)
				{
					rootParticles.ForEach((global::UnityEngine.ParticleSystem rootParticle) =>
					{
						rootParticle.Simulate(time2, withChildren: true, restart: true);
					});
				}
				rootParticles.ForEach((global::UnityEngine.ParticleSystem rootParticle) =>
				{
					rootParticle.Play();
				});
				list = renderers;
			}
			else
			{
				particleRenderers.ForEach((global::UnityEngine.Renderer renderer) =>
				{
					renderer.enabled = true;
				});
				list = renderers;
			}
			list.ForEach((global::UnityEngine.Renderer renderer) =>
			{
				renderer.enabled = true;
			});
			if (animator != null)
			{
				animator.enabled = true;
				animator.PlayInFixedTime(0, 0, time2);
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			if (go == null || playable.GetPlayState() != global::UnityEngine.Playables.PlayState.Paused)
			{
				return;
			}
			if (!global::UnityEngine.Application.isPlaying)
			{
				particleRenderers.ForEach((global::UnityEngine.Renderer renderer) =>
				{
					renderer.enabled = false;
				});
			}
			global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> list;
			global::System.Action<global::UnityEngine.ParticleSystem> action;
			if (isIncludedLoop && isMatchedDutation)
			{
				list = rootParticles;
				action = (global::UnityEngine.ParticleSystem rootParticle) =>
				{
					rootParticle.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
				};
			}
			else
			{
				list = rootParticles;
				action = (global::UnityEngine.ParticleSystem rootParticle) =>
				{
					rootParticle.Stop();
				};
			}
			list.ForEach(action);
			renderers.ForEach((global::UnityEngine.Renderer renderer) =>
			{
				renderer.enabled = false;
			});
			if (animator != null)
			{
				animator.enabled = false;
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				base.ProcessFrame(playable, info, playerData);
				return;
			}
			double time = playable.GetTime();
			float playableTime = (float)time;
			float num = playablePreTime;
			float deltaTime = (float)time - num;
			global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> list = rootParticles;
			if (num > 0f && (float)time - num > 0f)
			{
				list.ForEach((global::UnityEngine.ParticleSystem rootParticle) =>
				{
					rootParticle.Simulate(deltaTime, withChildren: true, restart: false);
				});
				this.animator?.Update(deltaTime);
			}
			else
			{
				list.ForEach((global::UnityEngine.ParticleSystem rootParticle) =>
				{
					rootParticle.Simulate(playableTime, withChildren: true, restart: true);
				});
				global::UnityEngine.Animator animator = this.animator;
				if (animator is null)
				{
					playablePreTime = playableTime;
					base.ProcessFrame(playable, info, playerData);
					return;
				}
				animator.PlayInFixedTime(0, 0, playableTime);
				global::UnityEngine.Animator animator2 = this.animator;
				if (animator2 is null)
				{
					playablePreTime = playableTime;
					base.ProcessFrame(playable, info, playerData);
					return;
				}
				animator2.Update(playableTime);
			}
			playablePreTime = playableTime;
			base.ProcessFrame(playable, info, playerData);
		}
	}
}
