using UnityEngine;

namespace Sekai.VirtualLive
{
	public class VirtualLiveSetting : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.TooltipAttribute("遠景アバターOffset(高さ)")]
		[global::UnityEngine.SerializeField]
		private float heightFarAvatarOffset;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("MVのキャラクターおよび楽器のOffset(奥行き)")]
		private float depthMusicVideoOffset;

		public float HeightFarAvatarOffset
		{
			get
			{
				return heightFarAvatarOffset;
			}
			set
			{
				heightFarAvatarOffset = value;
			}
		}

		public float DepthMusicVideoOffset
		{
			get
			{
				return depthMusicVideoOffset;
			}
			set
			{
				depthMusicVideoOffset = value;
			}
		}
	}
}
