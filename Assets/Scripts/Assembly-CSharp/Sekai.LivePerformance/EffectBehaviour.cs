using System;
using Sekai.Core;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class EffectBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public enum ParentMode
		{
			Default,
			CutsceneCamera
		}

		[CustomLabel("親モード")]
		public ParentMode parentMode;

		[CustomLabel("ステージエフェクト")]
		public global::UnityEngine.GameObject prefab;

		[CustomLabel("キャラクター配置番号")]
		public int characterID = -1;

		[CustomLabel("始点固定")]
		public bool fixedStartingPoint;

		[CustomLabel("オフセット")]
		public global::UnityEngine.Vector3 offset;

		[CustomLabel("durationをclipに合わせる")]
		public bool isMatchedDuration;

		[CustomLabel("設定されたSeed値を使用する")]
		public bool isEnabledRandomSeed;

		private global::UnityEngine.GameObject go;

		private global::UnityEngine.ParticleSystem[] particleSystems;

		private global::UnityEngine.ParticleSystem rootParticle;

		private bool isIncludedLoop;

		private global::UnityEngine.Renderer[] renderers;

		private float playablePreTime;

		private global::UnityEngine.Transform parent;

		private bool hasParent;

		public global::System.Action OnDestroy { get; set; }

		public void SetEffectInstance(global::UnityEngine.GameObject instance)
		{
			go = instance;
			if (!(go != null))
			{
				return;
			}
			particleSystems = go.GetComponentsInChildren<global::UnityEngine.ParticleSystem>();
			renderers = go.GetComponentsInChildren<global::UnityEngine.Renderer>();
			global::UnityEngine.ParticleSystem[] array = particleSystems;
			if (array == null)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = array.Length;
				if (num >= num3)
				{
					break;
				}
				if ((uint)num >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				bool flag = isEnabledRandomSeed;
				global::UnityEngine.ParticleSystem particleSystem = array[(nint)num2];
				if (!flag)
				{
					if (!particleSystem.isPlaying)
					{
						particleSystem.randomSeed = 0u;
						if (num != 0)
						{
							goto IL_01fd;
						}
						rootParticle = particleSystem;
						rootParticle.Stop();
						goto IL_01fd;
					}
					particleSystem.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
					particleSystem.randomSeed = 0u;
					particleSystem.Play();
				}
				if (num == 0)
				{
					rootParticle = particleSystem;
					rootParticle.Stop();
				}
				IL_01fd:
				if (particleSystem.main.loop)
				{
					isIncludedLoop = true;
				}
				array = particleSystems;
				num++;
				num2++;
			}
			go.SetActive(value: true);
		}

		public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
		{
			base.OnPlayableDestroy(playable);
			OnDestroy?.Invoke();
			renderers = global::System.Array.Empty<global::UnityEngine.Renderer>();
		}

		public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
		{
			base.OnGraphStart(playable);
			if (go != null && !global::UnityEngine.Application.isPlaying)
			{
				SetParent(parentMode switch
				{
					ParentMode.Default => FindCharacterPositionNote(characterID), 
					ParentMode.CutsceneCamera => global::UnityEngine.GameObject.Find("LobbyCamera").transform, 
					_ => null, 
				});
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
			if (particleSystems != null && !isIncludedLoop && isMatchedDuration)
			{
				double duration = playable.GetDuration();
				global::UnityEngine.ParticleSystem[] array = particleSystems;
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					global::UnityEngine.ParticleSystem.MainModule main = array[(nint)num2].main;
					main.duration = (float)duration - (float)time;
					array = particleSystems;
					num++;
					num2++;
				}
			}
			if (hasParent && !fixedStartingPoint)
			{
				go.transform.SetParent(parent);
			}
			go.transform.localPosition = offset;
			go.transform.localRotation = global::UnityEngine.Quaternion.identity;
			if (renderers != null && !global::UnityEngine.Application.isPlaying)
			{
				global::UnityEngine.Renderer[] array2 = renderers;
				int num3 = 0;
				long num4 = 0L;
				while (num3 < array2.Length)
				{
					array2[(nint)num4].enabled = true;
					array2 = renderers;
					num3++;
					num4++;
				}
				playablePreTime = (float)time;
			}
			if (rootParticle != null && global::UnityEngine.Application.isPlaying)
			{
				if ((float)time > 0.1f)
				{
					rootParticle.Simulate((float)time, withChildren: true, restart: true);
				}
				rootParticle.Play();
			}
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPause(playable, info);
			if (go == null || playable.GetPlayState() != global::UnityEngine.Playables.PlayState.Paused)
			{
				return;
			}
			if (renderers != null && !global::UnityEngine.Application.isPlaying)
			{
				global::UnityEngine.Renderer[] array = renderers;
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					array[(nint)num2].enabled = false;
					array = renderers;
					num++;
					num2++;
				}
			}
			if (!(rootParticle != null))
			{
				return;
			}
			if (isIncludedLoop)
			{
				if (!isMatchedDuration)
				{
					rootParticle.Stop();
				}
				else
				{
					rootParticle.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
				}
			}
			else
			{
				rootParticle.Stop();
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			if (rootParticle != null && !global::UnityEngine.Application.isPlaying)
			{
				double time = playable.GetTime();
				float num = playablePreTime;
				global::UnityEngine.ParticleSystem particleSystem = rootParticle;
				float t;
				bool restart;
				if (num > 0f && (float)time - num > 0f)
				{
					t = (float)time - num;
					restart = false;
				}
				else
				{
					t = (float)time;
					restart = true;
				}
				particleSystem.Simulate(t, withChildren: true, restart);
				playablePreTime = (float)time;
			}
			if (hasParent)
			{
				if (!fixedStartingPoint)
				{
					base.ProcessFrame(playable, info, playerData);
					return;
				}
				global::UnityEngine.Transform transform = go.transform;
				global::UnityEngine.Vector3 position = go.transform.position;
				global::UnityEngine.Vector3 position2 = parent.position;
				float z;
				float y;
				float x;
				if ((float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y))) > 1E-05f)
				{
					float num2 = (position.x - position2.x) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					float num3 = (position.y - position2.y) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					z = (position.z - position2.z) / (float)global::System.Math.Sqrt((position.z - position2.z) * (position.z - position2.z) + ((position.x - position2.x) * (position.x - position2.x) + (position.y - position2.y) * (position.y - position2.y)));
					y = num3;
					x = num2;
				}
				else
				{
					x = global::UnityEngine.Vector3.zero.x;
					y = global::UnityEngine.Vector3.zero.y;
					z = global::UnityEngine.Vector3.zero.z;
				}
				transform.up = new global::UnityEngine.Vector3
				{
					x = x,
					y = y,
					z = z
				};
			}
			base.ProcessFrame(playable, info, playerData);
		}
	}
}
