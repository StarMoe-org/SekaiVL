using System;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class MovieFadeBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public class Data
		{
			[CustomLabel("動画のフェード")]
			public float movieFade;
		}

		public Data data = new Data();
	}
}
