using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class EffectController : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.Transform target;

		private global::UnityEngine.ParticleSystem particleSystem;

		private global::System.Threading.CancellationTokenSource cancellationTokenSource;

		public bool IsPlaying => particleSystem.IsAlive(withChildren: true);

		public void Setup()
		{
			particleSystem = GetComponentInChildren<global::UnityEngine.ParticleSystem>(includeInactive: true);
			Stop();
		}

		public void Play(float offset = 0f)
		{
			Stop();
			cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			Run(offset, cancellationTokenSource.Token).Forget();
		}

		public void Play(global::UnityEngine.Vector3 position, float offset = 0f)
		{
			Stop();
			transform.position = position;
			cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			Run(offset, cancellationTokenSource.Token).Forget();
		}

		public void Play(global::UnityEngine.Transform target, float offset = 0f)
		{
			Stop();
			this.target = target;
			cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			Run(offset, cancellationTokenSource.Token).Forget();
		}

		public void Play(float dulation, float offset = 0f)
		{
			Stop();
			cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			Run(dulation, offset, cancellationTokenSource.Token).Forget();
		}

		public void Play(global::UnityEngine.Vector3 position, float dulation, float offset = 0f)
		{
			Stop();
			transform.position = position;
			cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			Run(dulation, offset, cancellationTokenSource.Token).Forget();
		}

		public void Play(global::UnityEngine.Transform target, float dulation, float offset = 0f)
		{
			Stop();
			this.target = target;
			cancellationTokenSource = new global::System.Threading.CancellationTokenSource();
			Run(dulation, offset, cancellationTokenSource.Token).Forget();
		}

		public void Stop()
		{
			cancellationTokenSource?.Cancel();
			particleSystem.Stop(withChildren: true);
			particleSystem.Clear(withChildren: true);
			gameObject.SetActive(value: false);
			target = null;
		}

		private async global::Cysharp.Threading.Tasks.UniTask Run(float offset, global::System.Threading.CancellationToken cancellationToken)
		{
			if (offset > 0f)
			{
				particleSystem.Simulate(offset);
			}
			gameObject.SetActive(value: true);
			particleSystem.Play(withChildren: true);
			while (IsPlaying)
			{
				if (target != null)
				{
					transform.position = target.position;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			}
			Stop();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Run(float duration, float offset, global::System.Threading.CancellationToken cancellationToken)
		{
			if (offset > 0f)
			{
				particleSystem.Simulate(offset);
			}
			gameObject.SetActive(value: true);
			particleSystem?.Play(withChildren: true);
			while (duration > 0f)
			{
				if (target != null)
				{
					transform.position = target.position;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield(global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
				duration -= global::UnityEngine.Time.deltaTime;
			}
			particleSystem.Stop(withChildren: true);
			await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => IsPlaying, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationToken);
			Stop();
		}
	}
}
