using ReSekai;
using Sekai.Core.VirtualLive;
using UnityEngine;

namespace Sekai.VLPlayer
{
	/// <summary>The live's front view (VirtualLiveController.FrontView): hands the stage fades to the shared ReSekaiFrontView.</summary>
	public class VLFrontViewBridge : BaseFrontView
	{
		public ReSekaiFrontView View;

		public override void Fade(Color color, float duration, float offset = 0f)
		{
			if (View != null) View.Fade(color, duration, offset);
		}
	}
}
