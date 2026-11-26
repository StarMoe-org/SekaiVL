using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Sekai.LivePerformance
{
	public class ScreenChangeEffectInstanceData
	{
		private global::UnityEngine.GameObject _effectInstance;

		private global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> _particleSystems;

		private global::UnityEngine.ParticleSystem _rootParticleSystem;

		private global::System.Collections.Generic.List<global::UnityEngine.Renderer> renderers;

		public global::UnityEngine.GameObject EffectInstance => _effectInstance;

		public global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> ParticleSystems => _particleSystems;

		public global::UnityEngine.ParticleSystem RootParticleSystem => _rootParticleSystem;

		public global::System.Collections.Generic.List<global::UnityEngine.Renderer> Renderers => renderers;

		public void SetInstance(global::UnityEngine.GameObject effectInstance)
		{
			_effectInstance = effectInstance;
			if (effectInstance == null)
			{
				return;
			}
			_particleSystems = effectInstance.GetComponentsInChildren<global::UnityEngine.ParticleSystem>().ToList();
			global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> particleSystems = _particleSystems;
			if (particleSystems != null && particleSystems.Count != 0)
			{
				renderers = effectInstance.GetComponentsInChildren<global::UnityEngine.Renderer>().ToList();
				global::System.Collections.Generic.List<global::UnityEngine.Renderer> list = renderers;
				if (list != null && list.Count != 0)
				{
					_rootParticleSystem = _particleSystems[0];
				}
			}
		}

		public void DestroyInstance()
		{
			if (!(_effectInstance == null))
			{
				global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> particleSystems = _particleSystems;
				if (particleSystems != null)
				{
					int count = particleSystems.Count;
					particleSystems.Clear();
				}
				global::System.Collections.Generic.List<global::UnityEngine.Renderer> list = renderers;
				if (list != null)
				{
					int count2 = list.Count;
					list.Clear();
				}
				global::UnityEngine.Object.Destroy(_effectInstance);
				_effectInstance = null;
			}
		}
	}
}
