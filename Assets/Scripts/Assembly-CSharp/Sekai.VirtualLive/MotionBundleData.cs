using System;
using UnityEngine;

namespace Sekai.VirtualLive
{
	[global::System.SerializableAttribute]
	public class MotionBundleData
	{
		[global::UnityEngine.SerializeField]
		private int index;

		[global::UnityEngine.SerializeField]
		private string motionName;

		[global::UnityEngine.SerializeField]
		private float length;

		[global::UnityEngine.SerializeField]
		private float fadeTime = 0.5f;

		public int Index
		{
			get
			{
				return index;
			}
			set
			{
				index = value;
			}
		}

		public string MotionName
		{
			get
			{
				return motionName;
			}
			set
			{
				motionName = value;
			}
		}

		public float Length
		{
			get
			{
				return length;
			}
			set
			{
				length = value;
			}
		}

		public float FadeTime
		{
			get
			{
				return fadeTime;
			}
			set
			{
				fadeTime = value;
			}
		}
	}
}
