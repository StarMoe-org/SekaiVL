using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.LivePerformance
{
	[global::UnityEngine.ExecuteAlways]
	public class ActivationTrackBindSetup : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class ActivationTrackInfo
		{
			public string trackName;
			public global::UnityEngine.GameObject bindObject;
		}

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.LivePerformance.ActivationTrackBindSetup.ActivationTrackInfo> _activationTrackInfos;
	}
}
