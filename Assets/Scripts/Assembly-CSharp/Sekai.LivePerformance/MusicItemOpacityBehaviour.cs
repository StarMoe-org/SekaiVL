using System;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class MusicItemOpacityBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public class Data
		{
			[CustomLabel("MusicItemの不透明度")]
			public float opacity = 1f;
		}

		public Data data = new Data();
	}
}
