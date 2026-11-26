using CP;
using UnityEngine;

namespace Sekai.Core
{
	public class BaseController : global::UnityEngine.MonoBehaviour
	{
		private bool isPause;

		private bool isQuitting;

		private bool isExit;

		private void OnApplicationQuit()
		{
			isQuitting = global::UnityEngine.Application.isEditor;
		}

		private void Awake()
		{
			OnAwake();
		}

		private void LateUpdate()
		{
			OnUpdate();
		}

		private void Destroy()
		{
			if (!isQuitting)
			{
				Exit();
			}
		}

		public void Exit()
		{
			if (!isExit)
			{
				isExit = true;
				OnExit();
			}
		}

		public void CancelExit()
		{
			isExit = false;
		}

		public virtual void OnRenderGUI()
		{
		}

		protected virtual void OnApplicationFocus(bool hasFocus)
		{
			if (isPause != !hasFocus)
			{
				isPause = !hasFocus;
				OnSystemPause(!hasFocus);
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (isPause != pauseStatus)
			{
				isPause = pauseStatus;
				OnSystemPause(pauseStatus);
			}
		}

		protected virtual void OnSystemPause(bool pause)
		{
		}

		protected virtual void OnAwake()
		{
		}

		protected virtual void OnUpdate()
		{
		}

		protected virtual void OnExit()
		{
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}
	}
}
