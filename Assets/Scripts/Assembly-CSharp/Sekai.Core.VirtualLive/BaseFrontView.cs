using UnityEngine;

namespace Sekai.Core.VirtualLive
{
	public class BaseFrontView : global::UnityEngine.MonoBehaviour
	{
		protected VirtualLiveController controller;

		protected float uiAlpha;

		public virtual void Setup(VirtualLiveController controller)
		{
			this.controller = controller;
			uiAlpha = 1f;
		}

		public virtual void SetActiveCountDown(IState state, bool active)
		{
		}

		public virtual void UpdateCountDown(long timeMs)
		{
		}

		public virtual void Fade(global::UnityEngine.Color color, float duration, float offset = 0f)
		{
		}

		public virtual void Back()
		{
		}

		public float GetAlpha()
		{
			return uiAlpha;
		}

		public virtual void SetAlpha(float alpha)
		{
			uiAlpha = alpha;
		}
	}
}
