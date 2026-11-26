using System.Collections.Generic;
using UnityEngine;

namespace Sekai.VirtualLive
{
	public class PerformerMotionBundleData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private string assetName = "";

		[global::UnityEngine.SerializeField]
		private bool isUseMotionOut;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.VirtualLive.MotionBundleData> motionBundleDatas;

		public string AssetName
		{
			get
			{
				return assetName;
			}
			set
			{
				assetName = value;
			}
		}

		public bool IsUseMotionOut
		{
			get
			{
				return isUseMotionOut;
			}
			set
			{
				isUseMotionOut = value;
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.VirtualLive.MotionBundleData> MotionBundleDatas
		{
			get
			{
				return motionBundleDatas;
			}
			set
			{
				motionBundleDatas = value;
			}
		}
	}
}
