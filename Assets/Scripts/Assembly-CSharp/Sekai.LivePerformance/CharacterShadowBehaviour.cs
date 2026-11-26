using System;
using Sekai.Core;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.LivePerformance
{
	[global::System.SerializableAttribute]
	public class CharacterShadowBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public class Data
		{
			[CustomLabel("影の横幅")]
			public float width = 1f;

			[CustomLabel("影の縦幅")]
			public float height = 1f;

			[CustomLabel("影の乗算色")]
			public global::UnityEngine.Color color;

			[CustomLabel("影のマテリアル")]
			public global::UnityEngine.Material material;

			[CustomLabel("影の位置調整")]
			public bool isAdjustShadow;

			public Data()
			{
				color.r = 0f;
				color.g = 0f;
				color.b = 0f;
				color.a = 1f;
			}
		}

		public Data data = new Data();

		private global::Sekai.Core.CharacterShadowController targetShadowController;

		public void Setup(global::Sekai.Core.CharacterShadowController shadowController)
		{
			targetShadowController = shadowController;
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			base.OnBehaviourPlay(playable, info);
			targetShadowController?.SetDirectionalShadowMaterial(data.material);
		}
	}
}
