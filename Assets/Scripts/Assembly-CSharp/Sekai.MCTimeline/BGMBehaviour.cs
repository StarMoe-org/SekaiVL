using System;
using UnityEngine.Playables;

namespace Sekai.MCTimeline
{
	[global::System.SerializableAttribute]
	public class BGMBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public string BGMKey { get; set; }

		public float FadeInTime { get; set; }

		public float FadeOutTime { get; set; }
	}
}
